using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game2
{
    // ==================== VOICE ENGINE (CMD 119 - PTT & PRIVATE LIVE) ====================
#if UNITY_WEBGL
    internal static class Microphone
    {
        public static string[] devices => new string[0];
        public static bool IsRecording(string d) => false;
        public static void GetDeviceCaps(string d, out int minF, out int maxF) { minF = 0; maxF = 0; }
        public static UnityEngine.AudioClip Start(string d, bool loop, int sec, int freq) => null;
        public static void End(string d) { }
        public static int GetPosition(string d) => 0;
    }
#endif

    public static class ZeusVoiceHud
    {
        private class CachedClip
        {
            public string sender;
            public int rate;
            public byte[] pcm8;
        }

        public static bool liveSpeakerOn = true;
        public static bool liveMicOn = false;

        private static bool pttHolding = false;
        private static sbyte pttChannel = 0;
        private static string pttTarget = "";
        private static long pttStartMs = 0;
        private static long pttFailCooldownUntil = 0;

        // Recording state (8kHz mono 8-bit PCM)
        private const int SAMPLE_RATE = 8000;
        private const int MAX_PTT_MS = 5800;
        private static AudioClip recClip;
        private static string micDevice = null;
        private static int lastSentPos = 0;
        private static long lastChunkMs = 0;

        // Playback AudioSource & Cache
        private static GameObject audioHost;
        private static AudioSource audioSrc;
        private static string activeSpeaker = "";
        private static long speakerUntilMs = 0;
        public static int playingVoiceId = -1;
        public static long playingUntilMs = 0;
        private static readonly Dictionary<int, CachedClip> voiceCache = new Dictionary<int, CachedClip>();
        private static readonly List<int> voiceCacheOrder = new List<int>();

#if UNITY_ANDROID && !UNITY_EDITOR
        private static AndroidJavaObject GetAndroidActivity()
        {
            try
            {
                using (AndroidJavaClass up = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                {
                    return up.GetStatic<AndroidJavaObject>("currentActivity");
                }
            }
            catch (Exception) { return null; }
        }

        private static float[] Pcm16ShortsToFloats(short[] pcm16)
        {
            if (pcm16 == null || pcm16.Length == 0) return null;
            float[] samples = new float[pcm16.Length];
            for (int i = 0; i < pcm16.Length; i++)
            {
                samples[i] = pcm16[i] / 32768f;
            }
            return samples;
        }
#endif

        public static bool IsPttHolding() { return pttHolding; }
        public static int GetPttElapsedSec()
        {
            if (!pttHolding) return 0;
            long ms = mSystem.currentTimeMillis() - pttStartMs;
            if (ms < 0) ms = 0;
            return (int)(ms / 1000) + 1;
        }

        private static bool IsActiveTab()
        {
            return TabManagement.tab == TabType.Tab2;
        }

        private static void EnsureLoaded()
        {
            if (audioHost == null)
            {
                audioHost = GameObject.Find("ZeusVoicePlayer_2");
                if (audioHost == null)
                {
                    audioHost = new GameObject("ZeusVoicePlayer_2");
                    UnityEngine.Object.DontDestroyOnLoad(audioHost);
                }
                if (UnityEngine.Object.FindObjectOfType<AudioListener>() == null)
                {
                    audioHost.AddComponent<AudioListener>();
                }
                audioSrc = audioHost.GetComponent<AudioSource>();
                if (audioSrc == null) audioSrc = audioHost.AddComponent<AudioSource>();
                audioSrc.ignoreListenerVolume = true;
                audioSrc.ignoreListenerPause = true;
                audioSrc.volume = 1.0f;
                audioSrc.spatialBlend = 0f;
                audioSrc.playOnAwake = false;
            }
        }

        private static void StopNativeOrUnityMic()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using (AndroidJavaClass rec = new AndroidJavaClass("com.zeus.bg.ZeusMicRecorder"))
                {
                    rec.CallStatic("cancel");
                }
            }
            catch (Exception) { }
#else
            try { if (Microphone.IsRecording(micDevice)) Microphone.End(micDevice); } catch (Exception) { }
            recClip = null;
#endif
        }

        public static void StopAllOnTabSwitch()
        {
            if (pttHolding || liveMicOn)
            {
                StopNativeOrUnityMic();
            }
            pttHolding = false;
            liveMicOn = false;
            recClip = null;
            playingVoiceId = -1;
            if (audioSrc != null)
            {
                try { audioSrc.Stop(); } catch (Exception) { }
            }
        }

        private static bool EnsureMicPermission()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                bool unityPerm = UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.Microphone);
                AndroidJavaObject act = GetAndroidActivity();
                bool nativePerm = unityPerm;
                if (act != null)
                {
                    using (AndroidJavaClass rec = new AndroidJavaClass("com.zeus.bg.ZeusMicRecorder"))
                    {
                        nativePerm = rec.CallStatic<bool>("hasPermission", act);
                    }
                }
                if (!unityPerm && !nativePerm)
                {
                    UnityEngine.Android.Permission.RequestUserPermission(UnityEngine.Android.Permission.Microphone);
                    GameScr.info1.addInfo("Hãy bấm Cho phép quyền Mic (hoặc bật trong Cài đặt)!", 0);
                    return false;
                }
                return true;
            }
            catch (Exception)
            {
                return true;
            }
#elif UNITY_IOS && !UNITY_EDITOR
            if (!Application.HasUserAuthorization(UserAuthorization.Microphone))
            {
                Application.RequestUserAuthorization(UserAuthorization.Microphone);
                GameScr.info1.addInfo("Hãy bấm Cho phép quyền Mic trên iOS rồi thử lại!", 0);
                return false;
            }
            if (Microphone.devices == null || Microphone.devices.Length == 0)
            {
                GameScr.info1.addInfo("Không tìm thấy Micro trên thiết bị!", 0);
                return false;
            }
            micDevice = null;
            return true;
#else
            if (Microphone.devices == null || Microphone.devices.Length == 0)
            {
                GameScr.info1.addInfo("Không tìm thấy Micro trên thiết bị!", 0);
                return false;
            }
            micDevice = null;
            return true;
#endif
        }

        private static bool StartRec(bool loop)
        {
            if (!EnsureMicPermission()) return false;
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                AndroidJavaObject act = GetAndroidActivity();
                using (AndroidJavaClass rec = new AndroidJavaClass("com.zeus.bg.ZeusMicRecorder"))
                {
                    bool ok = rec.CallStatic<bool>("start", act);
                    if (!ok)
                    {
                        string err = rec.CallStatic<string>("getLastError");
                        if (err == "NO_PERM" || err == "SEC_EXC")
                        {
                            UnityEngine.Android.Permission.RequestUserPermission("android.permission.RECORD_AUDIO");
                            GameScr.info1.addInfo("Android chưa mở quyền Micro (" + err + ")!", 0);
                        }
                        else
                        {
                            GameScr.info1.addInfo("Không mở được AudioRecord (" + err + ")!", 0);
                        }
                        return false;
                    }
                    lastSentPos = 0;
                    lastChunkMs = mSystem.currentTimeMillis();
                    return true;
                }
            }
            catch (Exception)
            {
                GameScr.info1.addInfo("Lỗi gọi AudioRecord Android!", 0);
                return false;
            }
#else
            try
            {
                if (Microphone.IsRecording(micDevice)) Microphone.End(micDevice);
                int minF, maxF;
                Microphone.GetDeviceCaps(micDevice, out minF, out maxF);
                int targetRate = 44100;
                int recRate = (minF == 0 && maxF == 0) ? targetRate : System.Math.Max(minF, System.Math.Min(targetRate, maxF > 0 ? maxF : targetRate));
                recClip = Microphone.Start(micDevice, loop, 6, recRate);
                if (recClip == null && Microphone.devices != null && Microphone.devices.Length > 0)
                {
                    micDevice = Microphone.devices[0];
                    Microphone.GetDeviceCaps(micDevice, out minF, out maxF);
                    recRate = (minF == 0 && maxF == 0) ? targetRate : System.Math.Max(minF, System.Math.Min(targetRate, maxF > 0 ? maxF : targetRate));
                    recClip = Microphone.Start(micDevice, loop, 6, recRate);
                }
                if (recClip == null)
                {
                    GameScr.info1.addInfo("Không thể mở Micro, hãy kiểm tra quyền ứng dụng!", 0);
                    return false;
                }
                lastSentPos = 0;
                lastChunkMs = mSystem.currentTimeMillis();
                return true;
            }
            catch (Exception)
            {
                GameScr.info1.addInfo("Lỗi khởi tạo Micro!", 0);
                return false;
            }
#endif
        }

        public static void BeginPtt(sbyte channel, string targetName)
        {
            if (!IsActiveTab()) return;
            long now = mSystem.currentTimeMillis();
            if (now < pttFailCooldownUntil) return;
            if (channel == 2 && string.IsNullOrEmpty(targetName))
            {
                pttFailCooldownUntil = now + 1200;
                GameScr.info1.addInfo("Hãy chọn một người bạn ở tab Bạn Bè trước!", 0);
                return;
            }
            if (liveMicOn)
            {
                liveMicOn = false;
                StopNativeOrUnityMic();
            }
            if (!StartRec(false))
            {
                pttHolding = false;
                pttFailCooldownUntil = now + 1200;
                return;
            }
            pttChannel = channel;
            pttTarget = targetName ?? "";
            pttStartMs = now;
            pttHolding = true;
        }

        public static void FinishPtt()
        {
            if (!pttHolding) return;
            pttHolding = false;
            bool sent = false;
#if UNITY_ANDROID && !UNITY_EDITOR
            int sampleLen = 0;
            int minSamples = 2000;
            try
            {
                using (AndroidJavaClass rec = new AndroidJavaClass("com.zeus.bg.ZeusMicRecorder"))
                {
                    int rate = rec.CallStatic<int>("getActiveRate");
                    if (rate <= 0) rate = 16000;
                    minSamples = rate / 6;
                    short[] pcm16 = rec.CallStatic<short[]>("stopAndTakePcm16");
                    sampleLen = (pcm16 != null) ? pcm16.Length : 0;
                    if (sampleLen >= minSamples)
                    {
                        float[] mono = Pcm16ShortsToFloats(pcm16);
                        sent = SendVoiceBytes((sbyte)10, pttChannel, pttTarget, mono, rate);
                    }
                }
            }
            catch (Exception) { StopNativeOrUnityMic(); }
            if (!sent)
            {
                if (sampleLen == 0)
                    GameScr.info1.addInfo("Micro không có dữ liệu (0 mẫu), hãy giữ lâu hơn!", 0);
                else if (sampleLen < minSamples)
                    GameScr.info1.addInfo("Giữ nút Mic lâu hơn một chút rồi mới thả!", 0);
                else
                    GameScr.info1.addInfo("Không nghe thấy tiếng từ Micro, hãy nói gần hơn!", 0);
            }
#else
            if (recClip == null) return;
            int pos = 0;
            int minSamples = 1600;
            try
            {
                pos = Microphone.GetPosition(micDevice);
                int actualRate = recClip.frequency > 0 ? recClip.frequency : 44100;
                int ch = recClip.channels > 0 ? recClip.channels : 1;
                bool wasRec = Microphone.IsRecording(micDevice);
                if (pos <= 0 && !wasRec && (mSystem.currentTimeMillis() - pttStartMs >= 4500))
                {
                    pos = recClip.samples;
                }
                minSamples = actualRate / 6;
                float[] mono = null;
                if (pos >= minSamples)
                {
                    int count = System.Math.Min(pos, recClip.samples);
                    float[] raw = new float[count * ch];
                    recClip.GetData(raw, 0);
                    if (ch == 1) mono = raw;
                    else
                    {
                        mono = new float[count];
                        for (int i = 0; i < count; i++) mono[i] = raw[i * ch];
                    }
                }
                try { Microphone.End(micDevice); } catch (Exception) { }
                if (mono != null)
                {
                    sent = SendVoiceBytes((sbyte)10, pttChannel, pttTarget, mono, actualRate);
                }
            }
            catch (Exception)
            {
                try { Microphone.End(micDevice); } catch (Exception) { }
            }
            recClip = null;
            if (!sent)
            {
                if (pos <= 0)
                    GameScr.info1.addInfo("Micro chưa thu được tín hiệu, kiểm tra quyền Mic!", 0);
                else if (pos < minSamples)
                    GameScr.info1.addInfo("Giữ nút Mic lâu hơn một chút rồi mới thả!", 0);
                else
                    GameScr.info1.addInfo("Không nghe thấy tiếng từ Micro, hãy nói gần hơn!", 0);
            }
#endif
        }

        public static void TogglePrivateLiveMic(string targetName)
        {
            if (!IsActiveTab()) return;
            if (!liveMicOn)
            {
                if (string.IsNullOrEmpty(targetName))
                {
                    GameScr.info1.addInfo("Hãy chọn một người bạn ở tab Bạn Bè để bật Mic Live!", 0);
                    return;
                }
                if (StartRec(true))
                {
                    liveMicOn = true;
                    GameScr.info1.addInfo("Đã bật Mic Live (Chat Riêng với " + targetName + ")!", 0);
                }
            }
            else
            {
                liveMicOn = false;
                StopNativeOrUnityMic();
                GameScr.info1.addInfo("Đã tắt Mic Live!", 0);
            }
        }

        public static void TogglePrivateLiveSpeaker()
        {
            liveSpeakerOn = !liveSpeakerOn;
            if (!liveSpeakerOn && audioSrc != null)
            {
                try { audioSrc.Stop(); } catch (Exception) { }
            }
            GameScr.info1.addInfo(liveSpeakerOn ? "Đã bật Loa Live (Chat Riêng)!" : "Đã tắt Loa Live (Chat Riêng)!", 0);
        }

        private static bool SendVoiceBytes(sbyte subCmd, sbyte channel, string targetName, float[] samples, int actualRate)
        {
            if (samples == null || samples.Length < 400) return false;
            float peak = 0f;
            for (int i = 0; i < samples.Length; i++)
            {
                float a = System.Math.Abs(samples[i]);
                if (a > peak) peak = a;
            }
            if (peak < 0.0003f) return false;

            if (actualRate < 4000) actualRate = SAMPLE_RATE;
            int step = System.Math.Max(1, actualRate / 8000);
            int sendRate = actualRate / step;
            while (sendRate > 16000) { step++; sendRate = actualRate / step; }
            int outLen = samples.Length / step;
            if (outLen > 40000) outLen = 40000;
            if (outLen <= 0) return false;

            float gain = (peak < 0.35f) ? System.Math.Min(6.0f, 0.7f / peak) : 1.4f;
            byte[] pcm8 = new byte[outLen];
            for (int i = 0; i < outLen; i++)
            {
                float v = samples[i * step] * gain;
                if (v > 1f) v = 1f;
                if (v < -1f) v = -1f;
                pcm8[i] = (byte)((v * 0.5f + 0.5f) * 255f);
            }

            Message m = null;
            try
            {
                m = new Message((sbyte)119);
                m.writer().writeByte(subCmd);
                if (subCmd == 10)
                {
                    m.writer().writeByte(channel);
                }
                m.writer().writeUTF(targetName ?? "");
                m.writer().writeShort((short)sendRate);
                m.writer().writeShort((short)pcm8.Length);
                for (int i = 0; i < pcm8.Length; i++) m.writer().writeByte((sbyte)pcm8[i]);
                Session_ME.gI().sendMessage(m);
                return true;
            }
            catch (Exception) { return false; }
            finally { if (m != null) m.cleanup(); }
        }

        public static void RequestOrPlayVoice(int voiceId)
        {
            if (!IsActiveTab() || voiceId <= 0) return;
            CachedClip c;
            if (voiceCache.TryGetValue(voiceId, out c) && c != null && c.pcm8 != null)
            {
                PlayVoiceClip(voiceId, c.sender, c.rate, c.pcm8);
                return;
            }
            Message m = null;
            try
            {
                m = new Message((sbyte)119);
                m.writer().writeByte((sbyte)11);
                m.writer().writeInt(voiceId);
                Session_ME.gI().sendMessage(m);
            }
            catch (Exception) { }
            finally { if (m != null) m.cleanup(); }
        }

        public static void PlayVoiceClip(int voiceId, string sender, int rate, byte[] pcm8)
        {
            if (!IsActiveTab() || pcm8 == null || pcm8.Length == 0) return;
            EnsureLoaded();
            if (!voiceCache.ContainsKey(voiceId))
            {
                CachedClip cc = new CachedClip();
                cc.sender = sender;
                cc.rate = rate;
                cc.pcm8 = pcm8;
                voiceCache[voiceId] = cc;
                voiceCacheOrder.Add(voiceId);
                if (voiceCacheOrder.Count > 20)
                {
                    int oldId = voiceCacheOrder[0];
                    voiceCacheOrder.RemoveAt(0);
                    voiceCache.Remove(oldId);
                }
            }
            PlayPcmInternal(voiceId, sender, rate, pcm8);
        }

        public static void PlayIncomingLiveVoice(string sender, int rate, byte[] pcm8)
        {
            if (!IsActiveTab() || !liveSpeakerOn || pcm8 == null || pcm8.Length == 0) return;
            EnsureLoaded();
            PlayPcmInternal(-1, "[RIÊNG] " + sender, rate, pcm8);
        }

        private static void PlayPcmInternal(int voiceId, string sender, int rate, byte[] pcm8)
        {
            try
            {
                if (rate < 4000 || rate > 48000) rate = SAMPLE_RATE;
                float[] samples = new float[pcm8.Length];
                for (int i = 0; i < pcm8.Length; i++)
                {
                    samples[i] = ((pcm8[i] & 0xFF) / 255f - 0.5f) * 2f;
                }
                AudioClip clip = AudioClip.Create("v_" + mSystem.currentTimeMillis(), samples.Length, 1, rate, false);
                clip.SetData(samples, 0);
                if (voiceId > 0)
                {
                    audioSrc.Stop();
                    audioSrc.clip = clip;
                    audioSrc.Play();
                    playingVoiceId = voiceId;
                    long durMs = (long)((double)samples.Length * 1000.0 / (double)rate) + 250;
                    playingUntilMs = mSystem.currentTimeMillis() + durMs;
                }
                else
                {
                    audioSrc.PlayOneShot(clip);
                }
                activeSpeaker = sender;
                speakerUntilMs = mSystem.currentTimeMillis() + 2200;
            }
            catch (Exception) { }
        }

        public static void Update()
        {
            if (!IsActiveTab())
            {
                if (pttHolding || liveMicOn) StopAllOnTabSwitch();
                return;
            }
            EnsureLoaded();
            long now = mSystem.currentTimeMillis();

            if (playingVoiceId > 0 && now >= playingUntilMs)
            {
                playingVoiceId = -1;
            }

            if (pttHolding && (now - pttStartMs >= MAX_PTT_MS))
            {
                FinishPtt();
                return;
            }

#if UNITY_ANDROID && !UNITY_EDITOR
            if (liveMicOn)
            {
                string pm = ZeusSocialScr.GetCurrentPmTarget();
                if (string.IsNullOrEmpty(pm))
                {
                    liveMicOn = false;
                    StopNativeOrUnityMic();
                    return;
                }
                if (now - lastChunkMs >= 700)
                {
                    lastChunkMs = now;
                    try
                    {
                        using (AndroidJavaClass rec = new AndroidJavaClass("com.zeus.bg.ZeusMicRecorder"))
                        {
                            short[] pcm16 = rec.CallStatic<short[]>("pollLivePcm16");
                            if (pcm16 != null && pcm16.Length >= 800)
                            {
                                int rate = rec.CallStatic<int>("getActiveRate");
                                float[] chunk = Pcm16ShortsToFloats(pcm16);
                                SendVoiceBytes((sbyte)12, (sbyte)2, pm, chunk, rate > 0 ? rate : 16000);
                            }
                        }
                    }
                    catch (Exception) { }
                }
            }
#else
            if (liveMicOn && recClip != null && Microphone.IsRecording(micDevice))
            {
                string pm = ZeusSocialScr.GetCurrentPmTarget();
                if (string.IsNullOrEmpty(pm))
                {
                    liveMicOn = false;
                    StopNativeOrUnityMic();
                    return;
                }
                if (now - lastChunkMs >= 700)
                {
                    lastChunkMs = now;
                    int pos = Microphone.GetPosition(micDevice);
                    int total = recClip.samples;
                    int actualRate = recClip.frequency > 0 ? recClip.frequency : SAMPLE_RATE;
                    int diff = (pos >= lastSentPos) ? (pos - lastSentPos) : (total - lastSentPos + pos);
                    if (diff >= actualRate / 5 && diff <= total)
                    {
                        int ch = recClip.channels > 0 ? recClip.channels : 1;
                        float[] rawChunk = new float[diff * ch];
                        if (pos >= lastSentPos)
                        {
                            recClip.GetData(rawChunk, lastSentPos);
                        }
                        else
                        {
                            int part1 = total - lastSentPos;
                            float[] a = new float[part1 * ch];
                            float[] b = new float[pos * ch];
                            recClip.GetData(a, lastSentPos);
                            if (pos > 0) recClip.GetData(b, 0);
                            Array.Copy(a, 0, rawChunk, 0, part1 * ch);
                            if (pos > 0) Array.Copy(b, 0, rawChunk, part1 * ch, pos * ch);
                        }
                        float[] chunk;
                        if (ch == 1) chunk = rawChunk;
                        else
                        {
                            chunk = new float[diff];
                            for (int i = 0; i < diff; i++) chunk[i] = rawChunk[i * ch];
                        }
                        lastSentPos = pos;
                        SendVoiceBytes((sbyte)12, (sbyte)2, pm, chunk, actualRate);
                    }
                }
            }
#endif
        }

        public static void Paint(mGraphics g)
        {
            if (!IsActiveTab()) return;
            long now = mSystem.currentTimeMillis();
            if (now < speakerUntilMs && !string.IsNullOrEmpty(activeSpeaker))
            {
                int bx = GameCanvas.w / 2 - 80;
                ZeusUI.DrawHudBox(g, bx, 6, 160, 18, 0x00F0FF);
                mFont.tahoma_7b_yellow.drawString(g, "🔊 " + activeSpeaker + " đang nói...", GameCanvas.w / 2, 10, mFont.CENTER);
            }
            else if (liveMicOn)
            {
                int bx = GameCanvas.w / 2 - 84;
                ZeusUI.DrawHudBox(g, bx, 6, 168, 18, 0xFF3B30);
                mFont.tahoma_7b_white.drawString(g, "● MIC LIVE: " + ZeusSocialScr.GetCurrentPmTarget(), GameCanvas.w / 2, 10, mFont.CENTER);
            }
        }
    }

    // ==================== 5-TAB SOCIAL & CHAT + VOICE HUB (119) ====================
    public class ZeusSocialScr : mScreen, IChatable
    {
        public class FriendRow { public string name; public bool online; public string mapName; }

        private static ZeusSocialScr _instance;
        public static string GetCurrentPmTarget() { return (_instance != null && _instance.pmTarget != null) ? _instance.pmTarget : ""; }
        public static ZeusSocialScr gI()
        {
            if (_instance == null) _instance = new ZeusSocialScr();
            return _instance;
        }

        // UI tabs: 0=Khu Vực (srv 4), 1=Thế Giới (srv 0), 2=Bang Hội (srv 1), 3=Chat Riêng (srv 2), 4=Bạn Bè (srv 3)
        private static readonly sbyte[] UI_TO_SRV_TAB = new sbyte[5] { 4, 0, 1, 2, 3 };
        private static readonly sbyte[] UI_TO_VOICE_CH = new sbyte[5] { 0, 3, 1, 2, -1 };

        private int curUiTab = 0;
        private List<string>[] chatLogs = new List<string>[5]
        {
            new List<string>(), // 0: Thế Giới
            new List<string>(), // 1: Bang Hội
            new List<string>(), // 2: Chat Riêng
            new List<string>(), // 3: unused (Friends)
            new List<string>()  // 4: Khu Vực
        };
        private List<FriendRow> friends = new List<FriendRow>();
        private string pmTarget = "";
        private int scrollY = 0;
        private int maxScrollY = 0;
        private bool dragging = false;
        private int lastDragY = 0;
        private int dragAccum = 0;

        public static void open()
        {
            ZeusUI.Load();
            sendSync(UI_TO_SRV_TAB[gI().curUiTab]);
            gI().switchToMe();
        }

        private static void sendSync(sbyte srvTab)
        {
            Message m = null;
            try
            {
                m = new Message((sbyte)119);
                m.writer().writeByte((sbyte)0);
                m.writer().writeByte(srvTab);
                Session_ME.gI().sendMessage(m);
            }
            catch (Exception) { }
            finally { if (m != null) m.cleanup(); }
        }

        private static void sendChat(sbyte srvTab, string target, string text)
        {
            Message m = null;
            try
            {
                m = new Message((sbyte)119);
                m.writer().writeByte((sbyte)1);
                m.writer().writeByte(srvTab);
                m.writer().writeUTF(target ?? "");
                m.writer().writeUTF(text ?? "");
                Session_ME.gI().sendMessage(m);
            }
            catch (Exception) { }
            finally { if (m != null) m.cleanup(); }
        }

        public static void handleMessage(Message msg)
        {
            try
            {
                ZeusSocialScr s = gI();
                sbyte sub = msg.reader().readByte();
                if (sub == 0)
                {
                    int tab = msg.reader().readByte();
                    int cnt = msg.reader().readUnsignedByte();
                    if (tab == 3)
                    {
                        s.friends.Clear();
                        for (int i = 0; i < cnt; i++)
                        {
                            FriendRow fr = new FriendRow();
                            fr.name = msg.reader().readUTF();
                            fr.online = msg.reader().readBoolean();
                            fr.mapName = msg.reader().readUTF();
                            s.friends.Add(fr);
                        }
                    }
                    else if (tab >= 0 && tab < s.chatLogs.Length && tab != 3)
                    {
                        s.chatLogs[tab].Clear();
                        for (int i = 0; i < cnt; i++) s.chatLogs[tab].Add(msg.reader().readUTF());
                    }
                }
                else if (sub == 1)
                {
                    int tab = msg.reader().readByte();
                    string line = msg.reader().readUTF();
                    if (tab >= 0 && tab < s.chatLogs.Length && tab != 3)
                    {
                        s.chatLogs[tab].Add(line);
                        while (s.chatLogs[tab].Count > 30) s.chatLogs[tab].RemoveAt(0);
                    }
                }
                else if (sub == 11)
                {
                    int voiceId = msg.reader().readInt();
                    string sender = msg.reader().readUTF();
                    int rate = msg.reader().readShort() & 0xFFFF;
                    int len = msg.reader().readUnsignedShort();
                    if (len > 0 && len <= 48000)
                    {
                        byte[] data = new byte[len];
                        for (int i = 0; i < len; i++) data[i] = (byte)msg.reader().readByte();
                        ZeusVoiceHud.PlayVoiceClip(voiceId, sender, rate, data);
                    }
                }
                else if (sub == 12)
                {
                    string sender = msg.reader().readUTF();
                    int rate = msg.reader().readShort() & 0xFFFF;
                    int len = msg.reader().readUnsignedShort();
                    if (len > 0 && len <= 48000)
                    {
                        byte[] data = new byte[len];
                        for (int i = 0; i < len; i++) data[i] = (byte)msg.reader().readByte();
                        ZeusVoiceHud.PlayIncomingLiveVoice(sender, rate, data);
                    }
                }
            }
            catch (Exception) { }
        }

        private static bool TryParseVoiceLine(string line, out int voiceId, out int durSec, out string label)
        {
            voiceId = -1;
            durSec = 1;
            label = "";
            if (string.IsNullOrEmpty(line) || !line.StartsWith("@VOICE~")) return false;
            string[] parts = line.Split('~');
            if (parts.Length < 4) return false;
            if (!int.TryParse(parts[1], out voiceId)) return false;
            int.TryParse(parts[2], out durSec);
            if (durSec <= 0) durSec = 1;
            label = parts[3];
            return true;
        }

        public void onChatFromMe(string text, string to)
        {
            ChatTextField.gI().isShow = false;
            if (!string.IsNullOrEmpty(text))
            {
                sendChat(UI_TO_SRV_TAB[curUiTab], pmTarget, text.Trim());
            }
        }
        public void onCancelChat() { ChatTextField.gI().isShow = false; }

        public override void update()
        {
            GameScr.gI().update();
            if (ChatTextField.gI().isShow) { ChatTextField.gI().update(); return; }

            int pw = 440, ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;

            // Xử lý nhấn giữ nút GIỮ MIC (PTT) trong khung Chat
            if (curUiTab < 4)
            {
                int micX = (curUiTab == 3) ? (px + 134) : (px + 162);
                int micW = (curUiTab == 3) ? 84 : 116;
                int micY = py + 198;
                if (GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(micX, micY, micW, 23))
                {
                    if (!ZeusVoiceHud.IsPttHolding())
                    {
                        ZeusVoiceHud.BeginPtt(UI_TO_VOICE_CH[curUiTab], pmTarget);
                    }
                    GameCanvas.isPointerClick = false;
                }
                else if (ZeusVoiceHud.IsPttHolding() && !GameCanvas.isPointerDown)
                {
                    ZeusVoiceHud.FinishPtt();
                    GameCanvas.clearAllPointerEvent();
                }
            }

            // Kéo cuộn khung tin nhắn
            int lx = px + 52, ly = py + 70, lw = 338, lh = 122;
            if (GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(lx, ly, lw, lh))
            {
                if (!dragging) { dragging = true; lastDragY = GameCanvas.py; dragAccum = 0; }
                else
                {
                    int dy = GameCanvas.py - lastDragY;
                    if (System.Math.Abs(dy) >= 1)
                    {
                        scrollY = System.Math.Max(0, System.Math.Min(maxScrollY, scrollY - dy));
                        dragAccum += System.Math.Abs(dy);
                        lastDragY = GameCanvas.py;
                    }
                }
            }
            else dragging = false;
        }

        public override void paint(mGraphics g)
        {
            GameScr.gI().paint(g);
            int pw = 440, ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;
            ZeusUI.DrawDragonFrame(g, false, px, py, "CỘNG ĐỒNG • CHAT & VOICE", "NRONATS");

            string[] tNames = new string[] { "Khu Vực", "Thế Giới", "Bang Hội", "Chat Riêng", "Bạn Bè" };
            for (int i = 0; i < 5; i++)
            {
                ZeusUI.DrawDragonBtn(g, px + 52 + i * 68, py + 47, 66, 19, curUiTab == i ? 1 : 0, tNames[i]);
            }

            int lx = px + 52, ly = py + 70, lw = 338, lh = 122;
            ZeusUI.DrawParchmentBox(g, lx, ly, lw, lh);

            if (curUiTab == 4) // Bạn Bè
            {
                if (friends.Count == 0)
                {
                    if (ZeusUI.imgRadarEmpty != null) g.drawImage(ZeusUI.imgRadarEmpty, lx + lw / 2 - 38, ly + 18);
                    mFont.tahoma_7b_dark.drawString(g, "Danh sách bạn bè đang trống.", lx + lw / 2, ly + 74, mFont.CENTER);
                }
                else
                {
                    int totalH = friends.Count * 24 + 6;
                    maxScrollY = System.Math.Max(0, totalH - (lh - 8));
                    g.setClip(lx + 4, ly + 4, lw - 10, lh - 8);
                    for (int i = 0; i < friends.Count; i++)
                    {
                        int ry = ly + 6 + i * 24 - scrollY;
                        if (ry < ly - 24 || ry > ly + lh) continue;
                        FriendRow fr = friends[i];
                        g.setColor(0xC99945); g.fillRect(lx + 7, ry, lw - 20, 20);
                        g.setColor(0xFFF6DF); g.fillRect(lx + 8, ry + 1, lw - 22, 18);
                        mFont.tahoma_7b_dark.drawString(g, fr.name, lx + 14, ry + 5, mFont.LEFT);
                        mFont.tahoma_7.drawString(g, fr.online ? ("Online: " + fr.mapName) : "Ngoại tuyến", lx + 142, ry + 5, mFont.LEFT);
                        ZeusUI.DrawDragonBtn(g, lx + lw - 62, ry + 2, 46, 16, fr.online ? 2 : 3, "Nhắn");
                    }
                    g.setClip(0, 0, GameCanvas.w, GameCanvas.h);
                }
            }
            else
            {
                sbyte srvTab = UI_TO_SRV_TAB[curUiTab];
                List<string> logs = chatLogs[srvTab];
                if (logs.Count == 0)
                {
                    if (ZeusUI.imgRadarEmpty != null) g.drawImage(ZeusUI.imgRadarEmpty, lx + lw / 2 - 38, ly + 14);
                    mFont.tahoma_7b_dark.drawString(g, "Chưa có tin nhắn nào.", lx + lw / 2, ly + 68, mFont.CENTER);
                    string hint = (curUiTab == 0) ? "Giữ nút GIỮ MIC để nói (10 lần/ngày, cách 1 phút)."
                                : (curUiTab == 1 ? "Giữ nút GIỮ MIC để nói (3 lần/ngày, cách 10 phút)."
                                : (curUiTab == 3 ? "Chat Riêng có thể bật MIC LIVE & LOA nói trực tiếp."
                                : "Bấm NHẮN TIN hoặc giữ GIỮ MIC để gửi tin thoại."));
                    mFont.tahoma_7.drawString(g, hint, lx + lw / 2, ly + 84, mFont.CENTER);
                }
                else
                {
                    int rowH = 19;
                    int totalH = logs.Count * rowH + 8;
                    maxScrollY = System.Math.Max(0, totalH - (lh - 8));
                    g.setClip(lx + 5, ly + 5, lw - 12, lh - 10);
                    for (int i = 0; i < logs.Count; i++)
                    {
                        int ry = ly + 6 + i * rowH - scrollY;
                        if (ry < ly - rowH || ry > ly + lh) continue;
                        int vid, dur;
                        string vLabel;
                        if (TryParseVoiceLine(logs[i], out vid, out dur, out vLabel))
                        {
                            bool isPlaying = (ZeusVoiceHud.playingVoiceId == vid);
                            g.setColor(isPlaying ? 0x0F766E : 0x1E3A5F);
                            g.fillRect(lx + 8, ry, lw - 24, 16);
                            g.setColor(isPlaying ? 0x2DD4BF : 0x60A5FA);
                            g.drawRect(lx + 8, ry, lw - 24, 16);
                            string txt = vLabel + (isPlaying ? "  🔊 Đang phát..." : ("  ▶ Bấm nghe (" + dur + "s)"));
                            mFont.tahoma_7b_yellow.drawString(g, txt, lx + 14, ry + 3, mFont.LEFT);
                        }
                        else
                        {
                            mFont.tahoma_7.drawString(g, logs[i], lx + 10, ry + 3, mFont.LEFT);
                        }
                    }
                    g.setClip(0, 0, GameCanvas.w, GameCanvas.h);
                }
            }

            // Hàng nút điều khiển phía dưới
            if (curUiTab < 3) // Khu Vực / Thế Giới / Bang Hội
            {
                ZeusUI.DrawDragonBtn(g, px + 52, py + 198, 104, 23, 1, "NHẮN TIN");
                string micLbl = ZeusVoiceHud.IsPttHolding() ? ("ĐANG THU (" + ZeusVoiceHud.GetPttElapsedSec() + "s)") : "GIỮ MIC";
                ZeusUI.DrawDragonBtn(g, px + 162, py + 198, 116, 23, ZeusVoiceHud.IsPttHolding() ? 2 : 0, micLbl);
                ZeusUI.DrawDragonBtn(g, px + 284, py + 198, 106, 23, 0, "LÀM MỚI");
            }
            else if (curUiTab == 3) // Chat Riêng (có thêm MIC LIVE & LOA)
            {
                string btnLbl = !string.IsNullOrEmpty(pmTarget) ? ("NHẮN " + pmTarget) : "NHẮN";
                if (btnLbl.Length > 10) btnLbl = btnLbl.Substring(0, 9) + "..";
                ZeusUI.DrawDragonBtn(g, px + 52, py + 198, 78, 23, 1, btnLbl);
                string micLbl = ZeusVoiceHud.IsPttHolding() ? ("THU (" + ZeusVoiceHud.GetPttElapsedSec() + "s)") : "GIỮ MIC";
                ZeusUI.DrawDragonBtn(g, px + 134, py + 198, 84, 23, ZeusVoiceHud.IsPttHolding() ? 2 : 0, micLbl);
                ZeusUI.DrawDragonBtn(g, px + 222, py + 198, 82, 23, ZeusVoiceHud.liveMicOn ? 2 : 0, ZeusVoiceHud.liveMicOn ? "LIVE: BẬT" : "MIC LIVE");
                ZeusUI.DrawDragonBtn(g, px + 308, py + 198, 82, 23, ZeusVoiceHud.liveSpeakerOn ? 1 : 3, ZeusVoiceHud.liveSpeakerOn ? "LOA: BẬT" : "LOA: TẮT");
            }
            else
            {
                mFont.tahoma_7b_yellow.drawString(g, "Bấm vào tên bạn bè để mở Chat Riêng & Voice Live!", px + pw / 2, py + 204, mFont.CENTER);
            }

            if (ChatTextField.gI().isShow) ChatTextField.gI().paint(g);
            if (GameScr.info1 != null) GameScr.info1.paint(g);
        }

        public override void updateKey()
        {
            if (ChatTextField.gI().isShow) { ChatTextField.gI().updateKey(); return; }
            if (!ZeusUI.IsTap()) return;

            int pw = 440, ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;

            // Đóng màn hình
            if (GameCanvas.isPointerHoldIn(px + 378, py + 8, 50, 50))
            {
                GameCanvas.isPointerJustRelease = false;
                if (ZeusVoiceHud.IsPttHolding()) ZeusVoiceHud.FinishPtt();
                GameScr.gI().switchToMe();
                return;
            }

            // Chuyển 5 tab
            for (int i = 0; i < 5; i++)
            {
                if (GameCanvas.isPointerHoldIn(px + 52 + i * 68, py + 47, 66, 19))
                {
                    GameCanvas.isPointerJustRelease = false;
                    curUiTab = i;
                    scrollY = 0;
                    sendSync(UI_TO_SRV_TAB[i]);
                    return;
                }
            }

            // Click danh sách Bạn Bè
            if (curUiTab == 4 && GameCanvas.isPointerHoldIn(px + 52, py + 70, 338, 122) && dragAccum < 6)
            {
                int idx = (GameCanvas.py - (py + 76) + scrollY) / 24;
                if (idx >= 0 && idx < friends.Count)
                {
                    GameCanvas.isPointerJustRelease = false;
                    pmTarget = friends[idx].name;
                    curUiTab = 3;
                    scrollY = 0;
                    sendSync(2);
                    return;
                }
            }

            // Click vào dòng tin nhắn thoại @VOICE~ để nghe!
            if (curUiTab < 4 && GameCanvas.isPointerHoldIn(px + 52, py + 70, 338, 122) && dragAccum < 6)
            {
                sbyte srvTab = UI_TO_SRV_TAB[curUiTab];
                List<string> logs = chatLogs[srvTab];
                int idx = (GameCanvas.py - (py + 76) + scrollY) / 19;
                if (idx >= 0 && idx < logs.Count)
                {
                    int vid, dur;
                    string vLabel;
                    if (TryParseVoiceLine(logs[idx], out vid, out dur, out vLabel))
                    {
                        GameCanvas.isPointerJustRelease = false;
                        ZeusVoiceHud.RequestOrPlayVoice(vid);
                        return;
                    }
                }
            }

            // Nút hàng dưới
            if (curUiTab < 3)
            {
                if (GameCanvas.isPointerHoldIn(px + 52, py + 198, 104, 23))
                {
                    GameCanvas.isPointerJustRelease = false;
                    ChatTextField.gI().strChat = "Gửi tin nhắn";
                    ChatTextField.gI().tfChat.name = "Nhập nội dung...";
                    ChatTextField.gI().startChat2(this, string.Empty);
                    return;
                }
                if (GameCanvas.isPointerHoldIn(px + 284, py + 198, 106, 23))
                {
                    GameCanvas.isPointerJustRelease = false;
                    sendSync(UI_TO_SRV_TAB[curUiTab]);
                    return;
                }
            }
            else if (curUiTab == 3)
            {
                if (GameCanvas.isPointerHoldIn(px + 52, py + 198, 78, 23))
                {
                    GameCanvas.isPointerJustRelease = false;
                    ChatTextField.gI().strChat = "Gửi tin nhắn";
                    ChatTextField.gI().tfChat.name = !string.IsNullOrEmpty(pmTarget) ? ("Nhắn cho " + pmTarget) : "Nhập nội dung...";
                    ChatTextField.gI().startChat2(this, string.Empty);
                    return;
                }
                if (GameCanvas.isPointerHoldIn(px + 222, py + 198, 82, 23))
                {
                    GameCanvas.isPointerJustRelease = false;
                    ZeusVoiceHud.TogglePrivateLiveMic(pmTarget);
                    return;
                }
                if (GameCanvas.isPointerHoldIn(px + 308, py + 198, 82, 23))
                {
                    GameCanvas.isPointerJustRelease = false;
                    ZeusVoiceHud.TogglePrivateLiveSpeaker();
                    return;
                }
            }
        }
    }
}

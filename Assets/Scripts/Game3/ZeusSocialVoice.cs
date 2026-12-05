using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game3
{
    // ==================== LIVE VOICE ENGINE & DUAL-MODE HUD (119) ====================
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
        private static Image imgMicOff, imgMicLive, imgMicRec, imgSpkOn, imgSpkMute;
        private static bool assetsLoaded;

        public static bool speakerEnabled = true;
        public static bool liveMicOn = false;
        public static sbyte voiceChannel = 0; // 0=KHU, 1=BANG, 3=TG, 2=RIENG
        private static bool pttHolding = false;
        private static bool pointerOnMic = false;
        private static long micDownMs = 0;

        // Recording state (8kHz mono 8-bit PCM)
        private const int SAMPLE_RATE = 8000;
        private static AudioClip recClip;
        private static string micDevice = null;
        private static int lastSentPos = 0;
        private static long lastChunkMs = 0;

        // Playback AudioSource
        private static GameObject audioHost;
        private static AudioSource audioSrc;
        private static string activeSpeaker = "";
        private static long speakerUntilMs = 0;

        private static void EnsureLoaded()
        {
            if (!assetsLoaded)
            {
                assetsLoaded = true;
                imgMicOff = GameCanvas.loadImage("/ZeusUI/hud_mic_off.png");
                imgMicLive = GameCanvas.loadImage("/ZeusUI/hud_mic_live.png");
                imgMicRec = GameCanvas.loadImage("/ZeusUI/hud_mic_rec.png");
                imgSpkOn = GameCanvas.loadImage("/ZeusUI/hud_spk_on.png");
                imgSpkMute = GameCanvas.loadImage("/ZeusUI/hud_spk_mute.png");
            }
            if (audioHost == null)
            {
                audioHost = new GameObject("ZeusVoicePlayer");
                UnityEngine.Object.DontDestroyOnLoad(audioHost);
                if (UnityEngine.Object.FindObjectOfType<AudioListener>() == null) audioHost.AddComponent<AudioListener>();
                audioSrc = audioHost.AddComponent<AudioSource>();
                audioSrc.ignoreListenerVolume = true;
                audioSrc.ignoreListenerPause = true;
                audioSrc.volume = 1.0f;
                audioSrc.spatialBlend = 0f;
                audioSrc.playOnAwake = false;
            }
        }

        private static bool EnsureMicPermission()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.Microphone))
            {
                UnityEngine.Android.Permission.RequestUserPermission(UnityEngine.Android.Permission.Microphone);
                GameScr.info1.addInfo("Hãy bấm Cho phép quyền Mic rồi thử lại!", 0);
                return false;
            }
#elif UNITY_IOS && !UNITY_EDITOR
            if (!Application.HasUserAuthorization(UserAuthorization.Microphone))
            {
                Application.RequestUserAuthorization(UserAuthorization.Microphone);
                GameScr.info1.addInfo("Hãy bấm Cho phép quyền Mic trên iOS rồi thử lại!", 0);
                return false;
            }
#endif
            if (Microphone.devices == null || Microphone.devices.Length == 0)
            {
                GameScr.info1.addInfo("Không tìm thấy Micro trên thiết bị!", 0);
                return false;
            }
            micDevice = Microphone.devices[0];
            return true;
        }

        private static void StartRec(bool loop)
        {
            if (!EnsureMicPermission()) { liveMicOn = false; pttHolding = false; return; }
            try
            {
                if (Microphone.IsRecording(micDevice)) Microphone.End(micDevice);
                int minF, maxF; Microphone.GetDeviceCaps(micDevice, out minF, out maxF);
                int recRate = (minF == 0 && maxF == 0) ? 16000 : System.Math.Max(minF, System.Math.Min(16000, maxF > 0 ? maxF : 16000));
                recClip = Microphone.Start(micDevice, loop, 6, recRate);
                if (recClip == null && micDevice != null)
                {
                    micDevice = null;
                    recClip = Microphone.Start(null, loop, 6, recRate);
                }
                if (recClip == null)
                {
                    liveMicOn = false; pttHolding = false;
                    GameScr.info1.addInfo("Không thể mở Micro, hãy kiểm tra quyền ứng dụng!", 0);
                    return;
                }
                lastSentPos = 0;
                lastChunkMs = mSystem.currentTimeMillis();
            }
            catch (Exception)
            {
                liveMicOn = false; pttHolding = false;
                GameScr.info1.addInfo("Lỗi khởi tạo Micro!", 0);
            }
        }

        private static void StopRecAndSend(sbyte channel, string targetName)
        {
            if (recClip == null) return;
            try
            {
                int pos = Microphone.GetPosition(micDevice);
                int actualRate = recClip.frequency > 0 ? recClip.frequency : SAMPLE_RATE;
                Microphone.End(micDevice);
                if (pos > actualRate / 10)
                {
                    int count = System.Math.Min(pos, recClip.samples);
                    float[] samples = new float[count];
                    recClip.GetData(samples, 0);
                    SendVoiceBytes(channel, targetName, samples, actualRate);
                }
            }
            catch (Exception) { }
            recClip = null;
        }

        private static void SendVoiceBytes(sbyte channel, string targetName, float[] samples, int actualRate)
        {
            if (samples == null || samples.Length < 400) return;
            float peak = 0f;
            for (int i = 0; i < samples.Length; i++)
            {
                float a = System.Math.Abs(samples[i]);
                if (a > peak) peak = a;
            }
            if (peak < 0.002f) return;

            if (actualRate < 4000) actualRate = SAMPLE_RATE;
            int step = System.Math.Max(1, actualRate / 8000);
            int sendRate = actualRate / step;
            while (sendRate > 16000) { step++; sendRate = actualRate / step; }
            int outLen = samples.Length / step;
            if (outLen > 40000) outLen = 40000;
            if (outLen <= 0) return;

            float gain = (peak < 0.35f) ? System.Math.Min(3.5f, 0.7f / peak) : 1.4f;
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
                m.writer().writeByte(10);
                m.writer().writeByte(channel);
                m.writer().writeUTF(targetName ?? "");
                m.writer().writeShort((short)sendRate);
                m.writer().writeShort((short)pcm8.Length);
                for (int i = 0; i < pcm8.Length; i++) m.writer().writeByte((sbyte)pcm8[i]);
                Session_ME.gI().sendMessage(m);
            }
            catch (Exception) { }
            finally { if (m != null) m.cleanup(); }
        }

        public static void PlayIncomingVoice(string sender, int rate, byte[] pcm8)
        {
            if (!speakerEnabled || pcm8 == null || pcm8.Length == 0) return;
            EnsureLoaded();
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
                audioSrc.PlayOneShot(clip);
                activeSpeaker = sender;
                speakerUntilMs = mSystem.currentTimeMillis() + 2200;
            }
            catch (Exception) { }
        }

        public static void Update()
        {
            EnsureLoaded();
            long now = mSystem.currentTimeMillis();

            if (liveMicOn && recClip != null && Microphone.IsRecording(micDevice))
            {
                if (now - lastChunkMs >= 700)
                {
                    lastChunkMs = now;
                    int pos = Microphone.GetPosition(micDevice);
                    int total = recClip.samples;
                    int actualRate = recClip.frequency > 0 ? recClip.frequency : SAMPLE_RATE;
                    int diff = (pos >= lastSentPos) ? (pos - lastSentPos) : (total - lastSentPos + pos);
                    if (diff >= actualRate / 5 && diff <= total)
                    {
                        float[] chunk = new float[diff];
                        if (pos >= lastSentPos)
                        {
                            recClip.GetData(chunk, lastSentPos);
                        }
                        else
                        {
                            int part1 = total - lastSentPos;
                            float[] a = new float[part1];
                            float[] b = new float[pos];
                            recClip.GetData(a, lastSentPos);
                            if (pos > 0) recClip.GetData(b, 0);
                            Array.Copy(a, 0, chunk, 0, part1);
                            if (pos > 0) Array.Copy(b, 0, chunk, part1, pos);
                        }
                        lastSentPos = pos;
                        SendVoiceBytes(voiceChannel, ZeusSocialScr.GetCurrentPmTarget(), chunk, actualRate);
                    }
                }
            }

            if (GameCanvas.panel.isShow || ChatTextField.gI().isShow || ChatPopup.currChatPopup != null) return;

            int chX = GameCanvas.w - 150;
            int micX = GameCanvas.w - 110;
            int spkX = GameCanvas.w - 72;
            int topY = 8;

            if (GameCanvas.isPointerJustRelease && GameCanvas.isPointerHoldIn(chX - 4, topY - 4, 42, 26))
            {
                GameCanvas.clearAllPointerEvent();
                if (voiceChannel == 0) voiceChannel = 1;
                else if (voiceChannel == 1) voiceChannel = 3;
                else if (voiceChannel == 3) voiceChannel = 2;
                else voiceChannel = 0;
                string chName = (voiceChannel == 0) ? "KHU VỰC" : (voiceChannel == 1 ? "BANG HỘI" : (voiceChannel == 3 ? "THẾ GIỚI" : ("RIÊNG (" + (string.IsNullOrEmpty(ZeusSocialScr.GetCurrentPmTarget()) ? "chưa chọn bạn" : ZeusSocialScr.GetCurrentPmTarget()) + ")")));
                GameScr.info1.addInfo("Kênh Voice: " + chName, 0);
                return;
            }

            if (GameCanvas.isPointerJustRelease && GameCanvas.isPointerHoldIn(spkX - 4, topY - 4, 42, 26))
            {
                GameCanvas.clearAllPointerEvent();
                speakerEnabled = !speakerEnabled;
                if (!speakerEnabled && audioSrc != null) audioSrc.Stop();
                GameScr.info1.addInfo(speakerEnabled ? "Đã bật Loa Voice!" : "Đã tắt Loa Voice!", 0);
                return;
            }

            if (GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(micX - 4, topY - 4, 42, 26))
            {
                if (!pointerOnMic)
                {
                    pointerOnMic = true;
                    micDownMs = now;
                }
                else if (!pttHolding && !liveMicOn && (now - micDownMs >= 350))
                {
                    pttHolding = true;
                    StartRec(false);
                    if (pttHolding) GameScr.info1.addInfo("Đang thu âm (thả ra để gửi)...", 0);
                }
                GameCanvas.isPointerClick = false;
            }
            else if (pointerOnMic && !GameCanvas.isPointerDown)
            {
                pointerOnMic = false;
                GameCanvas.clearAllPointerEvent();
                if (pttHolding)
                {
                    pttHolding = false;
                    StopRecAndSend(voiceChannel, ZeusSocialScr.GetCurrentPmTarget());
                    GameScr.info1.addInfo("Đã gửi tin nhắn thoại!", 0);
                }
                else if (now - micDownMs < 350)
                {
                    liveMicOn = !liveMicOn;
                    if (liveMicOn)
                    {
                        StartRec(true);
                        if (liveMicOn) GameScr.info1.addInfo("Đã bật Mic trực tiếp!", 0);
                    }
                    else
                    {
                        if (Microphone.IsRecording(micDevice)) Microphone.End(micDevice);
                        recClip = null;
                        GameScr.info1.addInfo("Đã tắt Mic!", 0);
                    }
                }
            }
        }

        public static void Paint(mGraphics g)
        {
            EnsureLoaded();
            int micX = GameCanvas.w - 110;
            int micY = 8;
            int spkX = GameCanvas.w - 72;
            int spkY = 8;

            int chX = GameCanvas.w - 150;
            int chY = 8;
            string chLbl = (voiceChannel == 0) ? "KHU" : (voiceChannel == 1 ? "BANG" : (voiceChannel == 3 ? "TG" : "RIÊNG"));
            int chBg = (voiceChannel == 0) ? 0x1E3A5F : (voiceChannel == 1 ? 0x166534 : (voiceChannel == 3 ? 0x9A3412 : 0x6B21A8));
            ZeusHudTheme.DrawTopPill(g, chX, chY, 36, 18, chLbl, false);
            string mLbl = pttHolding ? "REC" : (liveMicOn ? "LIVE" : "MIC");
            ZeusHudTheme.DrawTopPill(g, micX, micY, 34, 18, mLbl, pttHolding || liveMicOn);
            ZeusHudTheme.DrawTopPill(g, spkX, spkY, 34, 18, speakerEnabled ? "LOA" : "TẮT", !speakerEnabled);

            if (mSystem.currentTimeMillis() < speakerUntilMs && !string.IsNullOrEmpty(activeSpeaker))
            {
                int bx = GameCanvas.w / 2 - 72;
                ZeusUI.DrawHudBox(g, bx, 6, 144, 18, 0x00F0FF);
                mFont.tahoma_7b_yellow.drawString(g, "🔊 " + activeSpeaker + " đang nói...", GameCanvas.w / 2, 10, mFont.CENTER);
            }
        }
    }

    // ==================== 4-TAB SOCIAL & CHAT HUB (119) ====================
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

        private int curTab = 0; // 0=Thế Giới, 1=Bang Hội, 2=Chat Riêng, 3=Bạn Bè
        private List<string>[] chatLogs = new List<string>[3] { new List<string>(), new List<string>(), new List<string>() };
        private List<FriendRow> friends = new List<FriendRow>();
        private string pmTarget = "";
        private int scrollY = 0;
        private int maxScrollY = 0;
        private bool dragging = false;
        private int lastDragY = 0;

        public static void open()
        {
            ZeusUI.Load();
            sendSync((sbyte)gI().curTab);
            gI().switchToMe();
        }

        private static void sendSync(sbyte tab)
        {
            Message m = null;
            try { m = new Message((sbyte)119); m.writer().writeByte(0); m.writer().writeByte(tab); Session_ME.gI().sendMessage(m); }
            catch (Exception) { }
            finally { if (m != null) m.cleanup(); }
        }

        private static void sendChat(sbyte tab, string target, string text)
        {
            Message m = null;
            try
            {
                m = new Message((sbyte)119);
                m.writer().writeByte(1);
                m.writer().writeByte(tab);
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
                    else if (tab >= 0 && tab <= 2)
                    {
                        s.chatLogs[tab].Clear();
                        for (int i = 0; i < cnt; i++) s.chatLogs[tab].Add(msg.reader().readUTF());
                    }
                }
                else if (sub == 1)
                {
                    int tab = msg.reader().readByte();
                    string line = msg.reader().readUTF();
                    if (tab >= 0 && tab <= 2)
                    {
                        s.chatLogs[tab].Add(line);
                        while (s.chatLogs[tab].Count > 30) s.chatLogs[tab].RemoveAt(0);
                    }
                }
                else if (sub == 10)
                {
                    sbyte vch = msg.reader().readByte();
                    string chTag = (vch == 1) ? "[BANG] " : (vch == 3 ? "[TG] " : (vch == 2 ? "[RIÊNG] " : ""));
                    string sender = chTag + msg.reader().readUTF();
                    int rate = msg.reader().readShort() & 0xFFFF;
                    int len = msg.reader().readUnsignedShort();
                    if (len > 0 && len <= 48000)
                    {
                        byte[] data = new byte[len];
                        for (int i = 0; i < len; i++) data[i] = (byte)msg.reader().readByte();
                        ZeusVoiceHud.PlayIncomingVoice(sender, rate, data);
                    }
                }
            }
            catch (Exception) { }
        }

        public void onChatFromMe(string text, string to)
        {
            ChatTextField.gI().isShow = false;
            if (!string.IsNullOrEmpty(text)) sendChat((sbyte)curTab, pmTarget, text.Trim());
        }
        public void onCancelChat() { ChatTextField.gI().isShow = false; }

        public override void update()
        {
            GameScr.gI().update();
            if (ChatTextField.gI().isShow) { ChatTextField.gI().update(); return; }
            int pw = 440, ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;
            int lx = px + 40, ly = py + 72, lw = 360, lh = 114;
            if (GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(lx, ly, lw, lh))
            {
                if (!dragging) { dragging = true; lastDragY = GameCanvas.py; }
                else
                {
                    int dy = GameCanvas.py - lastDragY;
                    if (System.Math.Abs(dy) >= 1)
                    {
                        scrollY = System.Math.Max(0, System.Math.Min(maxScrollY, scrollY - dy));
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

            string[] tNames = new string[] { "Thế Giới", "Bang Hội", "Chat Riêng", "Bạn Bè" };
            for (int i = 0; i < 4; i++)
            {
                ZeusUI.DrawDragonBtn(g, px + 52 + i * 85, py + 47, 82, 19, curTab == i ? 1 : 0, tNames[i]);
            }

            int lx = px + 52, ly = py + 70, lw = 338, lh = 122;
            ZeusUI.DrawParchmentBox(g, lx, ly, lw, lh);

            if (curTab == 3)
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
                List<string> logs = chatLogs[curTab];
                if (logs.Count == 0)
                {
                    if (ZeusUI.imgRadarEmpty != null) g.drawImage(ZeusUI.imgRadarEmpty, lx + lw / 2 - 38, ly + 16);
                    mFont.tahoma_7b_dark.drawString(g, "Chưa có tin nhắn nào.", lx + lw / 2, ly + 72, mFont.CENTER);
                    mFont.tahoma_7.drawString(g, "Bấm NHẮN TIN bên dưới để bắt đầu.", lx + lw / 2, ly + 86, mFont.CENTER);
                }
                else
                {
                    int totalH = logs.Count * 15 + 8;
                    maxScrollY = System.Math.Max(0, totalH - (lh - 8));
                    g.setClip(lx + 5, ly + 5, lw - 12, lh - 10);
                    for (int i = 0; i < logs.Count; i++)
                    {
                        int ry = ly + 7 + i * 15 - scrollY;
                        if (ry < ly - 15 || ry > ly + lh) continue;
                        mFont.tahoma_7.drawString(g, logs[i], lx + 10, ry, mFont.LEFT);
                    }
                    g.setClip(0, 0, GameCanvas.w, GameCanvas.h);
                }
            }

            if (curTab < 3)
            {
                string btnLbl = (curTab == 2 && !string.IsNullOrEmpty(pmTarget)) ? ("NHẮN " + pmTarget) : "NHẮN TIN";
                if (btnLbl.Length > 14) btnLbl = btnLbl.Substring(0, 13) + "..";
                ZeusUI.DrawDragonBtn(g, px + 88, py + 198, 124, 23, 1, btnLbl);
                ZeusUI.DrawDragonBtn(g, px + 228, py + 198, 124, 23, 0, "LÀM MỚI");
            }
            else
            {
                mFont.tahoma_7b_yellow.drawString(g, "Bấm vào tên bạn bè để mở Chat Riêng ngay!", px + pw / 2, py + 204, mFont.CENTER);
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

            if (GameCanvas.isPointerHoldIn(px + 378, py + 8, 50, 50)) { GameCanvas.isPointerJustRelease = false; GameScr.gI().switchToMe(); return; }

            for (int i = 0; i < 4; i++)
            {
                if (GameCanvas.isPointerHoldIn(px + 52 + i * 85, py + 47, 82, 19))
                {
                    GameCanvas.isPointerJustRelease = false;
                    curTab = i; scrollY = 0;
                    sendSync((sbyte)i);
                    return;
                }
            }

            if (curTab == 3 && GameCanvas.isPointerHoldIn(px + 52, py + 70, 338, 122))
            {
                int idx = (GameCanvas.py - (py + 76) + scrollY) / 24;
                if (idx >= 0 && idx < friends.Count)
                {
                    GameCanvas.isPointerJustRelease = false;
                    pmTarget = friends[idx].name;
                    curTab = 2; scrollY = 0;
                    sendSync(2);
                    return;
                }
            }

            if (curTab < 3)
            {
                if (GameCanvas.isPointerHoldIn(px + 88, py + 198, 124, 23))
                {
                    GameCanvas.isPointerJustRelease = false;
                    ChatTextField.gI().strChat = "Gửi tin nhắn";
                    ChatTextField.gI().tfChat.name = (curTab == 2 && !string.IsNullOrEmpty(pmTarget)) ? ("Nhắn cho " + pmTarget) : "Nhập nội dung...";
                    ChatTextField.gI().startChat2(this, string.Empty);
                    return;
                }
                if (GameCanvas.isPointerHoldIn(px + 228, py + 198, 124, 23))
                {
                    GameCanvas.isPointerJustRelease = false;
                    sendSync((sbyte)curTab);
                    return;
                }
            }
        }
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game3
{
    // ==================== VOICE ENGINE (CMD 119 - PTT & PRIVATE LIVE) ====================
    public static class ZeusVoiceHud
    {
        private class CachedClip
        {
            public string sender;
            public int rate;
            public byte[] pcm8;
        }

        public static bool liveSpeakerOn = true;
        public static bool liveMicOn;
        public static int playingVoiceId = -1;
        public static long playingUntilMs;
        private static readonly ZeusVoiceAudio audio = new ZeusVoiceAudio("ZeusVoicePlayer_3");
        private static readonly Dictionary<int, CachedClip> voiceCache = new Dictionary<int, CachedClip>();
        private static readonly List<int> voiceCacheOrder = new List<int>();
        private static bool pttHolding, waitRelease;
        private static sbyte pttChannel;
        private static string pttTarget = "", liveTarget = "", activeSpeaker = "";
        private static long pttStartMs, lastChunkMs, lastDataMs, lastSoundMs, speakerUntilMs;
        private static bool silentWarning, speakerIsLive;
        private const int MAX_PTT_MS = 5800;
        internal const sbyte LOCAL_TEST = -1;

        private static bool IsActiveTab() { return TabManagement.tab == TabType.Tab3; }
        public static bool IsPttHolding() { return pttHolding; }
        public static int GetPttElapsedSec()
        {
            return pttHolding ? (int)(System.Math.Max(0L, mSystem.currentTimeMillis() - pttStartMs) / 1000) + 1 : 0;
        }

        private static void Info(string text)
        {
            if (GameScr.info1 != null) GameScr.info1.addInfo(text, 0);
        }

        public static void StopAllOnTabSwitch()
        {
            audio.StopAll();
            waitRelease = GameCanvas.isPointerDown;
            pttHolding = liveMicOn = false;
            liveTarget = activeSpeaker = "";
            playingVoiceId = -1;
            playingUntilMs = speakerUntilMs = 0;
            voiceCache.Clear();
            voiceCacheOrder.Clear();
        }

        private static bool StartRec(bool loop)
        {
            try
            {
                string reason = audio.Start(loop);
                if (reason == null) return true;
                Info(reason);
            }
            catch (Exception ex)
            {
                audio.Cancel();
                Debug.LogWarning("[ZeusVoice] start: " + ex);
                Info("Không khởi động được mic. Kiểm tra quyền ghi âm.");
            }
            return false;
        }

        public static void BeginPtt(sbyte channel, string targetName)
        {
            if (!IsActiveTab() || waitRelease || pttHolding) return;
            waitRelease = true;
            if (channel == 2 && string.IsNullOrEmpty(targetName))
            {
                Info("Hãy chọn người nhận ở tab Bạn Bè trước.");
                return;
            }
            if (liveMicOn) StopLiveMic("Đã tắt Mic Live để thu âm.");
            if (!StartRec(false)) return;
            pttChannel = channel;
            pttTarget = channel == 2 ? targetName : "";
            pttStartMs = mSystem.currentTimeMillis();
            pttHolding = true;
        }

        public static void FinishPtt()
        {
            if (!pttHolding) return;
            pttHolding = false;
            float[] samples;
            try { samples = audio.Read(true); }
            catch (Exception ex)
            {
                Debug.LogWarning("[ZeusVoice] read: " + ex);
                Info("Mic bị gián đoạn khi thu. Hãy thử lại.");
                return;
            }
            if (samples == null || samples.Length < audio.CaptureRate / 6)
            {
                Info("Chưa đủ dữ liệu mic. Giữ nút và nói ít nhất 1 giây.");
                return;
            }
            byte[] pcm = ZeusVoiceAudio.Encode(samples, audio.CaptureRate);
            if (pcm == null)
            {
                Info("Mic chỉ thu được im lặng. Kiểm tra công tắc mic và quyền ghi âm.");
                return;
            }
            if (pttChannel == LOCAL_TEST)
            {
                PlayPcmInternal(0, "Thử mic", ZeusVoiceAudio.Rate, pcm);
                return;
            }
            if (!SendVoiceBytes(10, pttChannel, pttTarget, pcm))
                Info("Đã thu âm nhưng không gửi được. Kiểm tra kết nối game.");
        }

        private static void StopLiveMic(string message)
        {
            liveMicOn = false;
            liveTarget = "";
            audio.Cancel();
            Info(message);
        }

        public static void TogglePrivateLiveMic(string targetName)
        {
            if (!IsActiveTab() || pttHolding) return;
            if (liveMicOn) { StopLiveMic("Đã tắt Mic Live."); return; }
            if (string.IsNullOrEmpty(targetName)) { Info("Chọn người nhận ở tab Bạn Bè trước."); return; }
            if (!Session_ME.gI().isConnected()) { Info("Chưa kết nối máy chủ."); return; }
            if (!StartRec(true)) return;
            liveMicOn = true;
            liveTarget = targetName;
            lastChunkMs = lastDataMs = lastSoundMs = mSystem.currentTimeMillis();
            silentWarning = false;
            Info("Đã bật Mic Live với " + targetName + ".");
        }

        public static void TogglePrivateLiveSpeaker()
        {
            liveSpeakerOn = !liveSpeakerOn;
            if (!liveSpeakerOn)
            {
                audio.StopLive();
                if (speakerIsLive) speakerUntilMs = 0;
            }
            Info(liveSpeakerOn ? "Đã bật Loa Live." : "Đã tắt Loa Live.");
        }

        private static bool SendVoiceBytes(sbyte subCmd, sbyte channel, string targetName, byte[] pcm)
        {
            if (!Session_ME.gI().isConnected() || pcm == null || pcm.Length == 0 || pcm.Length > 48000) return false;
            if (System.Text.Encoding.UTF8.GetByteCount(targetName ?? "") + pcm.Length + 8 > 50000) return false;
            Message m = new Message((sbyte)119);
            try
            {
                var w = m.writer();
                w.writeByte(subCmd);
                if (subCmd == 10) w.writeByte(channel);
                w.writeUTF(targetName ?? "");
                w.writeShort(ZeusVoiceAudio.Rate);
                w.writeUnsignedShort((ushort)pcm.Length);
                w.writeUnsignedByte(pcm);
                Session_ME.gI().sendMessage(m);
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[ZeusVoice] send: " + ex);
                return false;
            }
            finally { m.cleanup(); }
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
            catch (Exception ex) { Debug.LogWarning("[ZeusVoice] request: " + ex); Info("Không tải được tin thoại."); }
            finally { if (m != null) m.cleanup(); }
        }

        public static void PlayVoiceClip(int voiceId, string sender, int rate, byte[] pcm8)
        {
            if (!IsActiveTab() || pcm8 == null || pcm8.Length == 0) return;
            if (voiceId <= 0 || rate < 4000 || rate > 48000 || pcm8.Length > 48000) return;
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
            PlayPcmInternal(-1, "[RIÊNG] " + sender, rate, pcm8);
        }

        private static void PlayPcmInternal(int voiceId, string sender, int rate, byte[] pcm8)
        {
            try
            {
                audio.Play(voiceId < 0, rate, pcm8);
                long now = mSystem.currentTimeMillis();
                long duration = (long)pcm8.Length * 1000 / rate;
                if (voiceId >= 0)
                {
                    playingVoiceId = voiceId == 0 ? -1 : voiceId;
                    playingUntilMs = now + duration;
                }
                activeSpeaker = sender;
                speakerIsLive = voiceId < 0;
                speakerUntilMs = now + duration + (speakerIsLive ? 500 : 0);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[ZeusVoice] playback: " + ex);
                Info("Không phát được âm thanh. Kiểm tra thiết bị đầu ra.");
            }
        }

        // Dialogs can suspend GameScr.update while the Android recorder stays open.
        // Cancel interrupted captures instead of sending stale audio on return.
        public static void CheckCapture()
        {
            if (!pttHolding && !liveMicOn) return;
            bool local = pttHolding && pttChannel == LOCAL_TEST;
            if (!IsActiveTab() || (!local && !Session_ME.gI().isConnected()) ||
                (pttHolding && !(GameCanvas.currentScreen is ZeusSocialScr)) ||
                (liveMicOn && mSystem.currentTimeMillis() - lastChunkMs > 2000))
            {
                StopAllOnTabSwitch();
            }
        }

        public static void Update()
        {
            if (!GameCanvas.isPointerDown) waitRelease = false;
            if (!IsActiveTab())
            {
                if (pttHolding || liveMicOn || playingVoiceId > 0) StopAllOnTabSwitch();
                return;
            }
            long now = mSystem.currentTimeMillis();
            if (playingVoiceId > 0 && now >= playingUntilMs) playingVoiceId = -1;
            if (pttHolding && now - pttStartMs >= MAX_PTT_MS) FinishPtt();
            if (!liveMicOn) return;
            if (liveTarget != ZeusSocialScr.GetCurrentPmTarget() || !Session_ME.gI().isConnected())
            {
                StopLiveMic("Đã tắt Mic Live do đổi người nhận hoặc mất kết nối.");
                return;
            }
            if (now - lastChunkMs < 220) return;
            lastChunkMs = now;
            try
            {
                float[] chunk = audio.Read(false);
                if (chunk == null)
                {
                    if (now - lastDataMs > 3000) StopLiveMic("Mic không trả dữ liệu. Hãy bật lại mic.");
                    return;
                }
                lastDataMs = now;
                byte[] pcm = ZeusVoiceAudio.Encode(chunk, audio.CaptureRate);
                if (pcm == null)
                {
                    if (!silentWarning && now - lastSoundMs >= 3000)
                    {
                        Info("Mic Live chỉ thu được im lặng. Kiểm tra quyền mic nếu đang nói.");
                        silentWarning = true;
                    }
                    return;
                }
                lastSoundMs = now;
                silentWarning = false;
                if (!SendVoiceBytes(12, 2, liveTarget, pcm))
                    StopLiveMic("Không gửi được âm thanh Live. Kiểm tra kết nối.");
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[ZeusVoice] live: " + ex);
                StopLiveMic("Thu âm Live bị gián đoạn. Hãy bật lại mic.");
            }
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
        private static readonly sbyte[] UI_TO_VOICE_CH = new sbyte[5] { 0, 3, 1, 2, ZeusVoiceHud.LOCAL_TEST };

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
                    if (len > 0 && len <= 48000 && len <= msg.reader().available())
                    {
                        byte[] data = new byte[len];
                        for (int i = 0; i < len; i++) data[i] = msg.reader().readUnsignedByte();
                        ZeusVoiceHud.PlayVoiceClip(voiceId, sender, rate, data);
                    }
                }
                else if (sub == 12)
                {
                    string sender = msg.reader().readUTF();
                    int rate = msg.reader().readShort() & 0xFFFF;
                    int len = msg.reader().readUnsignedShort();
                    if (len > 0 && len <= 48000 && len <= msg.reader().available())
                    {
                        byte[] data = new byte[len];
                        for (int i = 0; i < len; i++) data[i] = msg.reader().readUnsignedByte();
                        ZeusVoiceHud.PlayIncomingLiveVoice(sender, rate, data);
                    }
                }
            }
            catch (Exception ex) { Debug.LogWarning("[ZeusVoice] receive: " + ex); }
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
            {
                int micX = (curUiTab == 3) ? (px + 134) : (px + 162);
                int micW = (curUiTab == 3) ? 84 : 116;
                if (curUiTab == 4) { micX = px + 270; micW = 120; }
                int micY = py + 198;
                if (GameCanvas.isPointerDown && GameCanvas.pxFirst >= micX && GameCanvas.pxFirst <= micX + micW
                    && GameCanvas.pyFirst >= micY && GameCanvas.pyFirst <= micY + 23
                    && GameCanvas.isPointerHoldIn(micX, micY, micW, 23))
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
                mFont.tahoma_7.drawString(g, "Giữ để thu, thả để nghe tại máy.", px + 54, py + 204, mFont.LEFT);
                ZeusUI.DrawDragonBtn(g, px + 270, py + 198, 120, 23, ZeusVoiceHud.IsPttHolding() ? 2 : 0,
                    ZeusVoiceHud.IsPttHolding() ? "THẢ ĐỂ NGHE" : "THỬ MIC / LOA");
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
                    if (ZeusVoiceHud.liveMicOn && pmTarget != friends[idx].name)
                        ZeusVoiceHud.TogglePrivateLiveMic(pmTarget);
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

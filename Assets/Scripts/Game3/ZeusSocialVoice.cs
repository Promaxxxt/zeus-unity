using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game3
{
    // ==================== LIVE VOICE ENGINE & DUAL-MODE HUD (119) ====================
    public static class ZeusVoiceHud
    {
        private static Image imgMicOff, imgMicLive, imgMicRec, imgSpkOn, imgSpkMute;
        private static bool assetsLoaded;

        public static bool speakerEnabled = true;
        public static bool liveMicOn = false;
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
                audioSrc = audioHost.AddComponent<AudioSource>();
                audioSrc.volume = 1.0f;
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
                recClip = Microphone.Start(micDevice, loop, 6, SAMPLE_RATE);
                lastSentPos = 0;
                lastChunkMs = mSystem.currentTimeMillis();
            }
            catch (Exception) { liveMicOn = false; pttHolding = false; }
        }

        private static void StopRecAndSend(sbyte channel, string targetName)
        {
            if (recClip == null || string.IsNullOrEmpty(micDevice)) return;
            try
            {
                int pos = Microphone.GetPosition(micDevice);
                Microphone.End(micDevice);
                if (pos > 800) // > 0.1s
                {
                    int count = System.Math.Min(pos, SAMPLE_RATE * 6);
                    float[] samples = new float[count];
                    recClip.GetData(samples, 0);
                    SendVoiceBytes(channel, targetName, samples);
                }
            }
            catch (Exception) { }
            recClip = null;
        }

        private static void SendVoiceBytes(sbyte channel, string targetName, float[] samples)
        {
            if (samples == null || samples.Length < 400) return;
            // Check simple noise gate so silent live-mic chunks don't waste bandwidth
            float peak = 0f;
            for (int i = 0; i < samples.Length; i++)
            {
                float a = System.Math.Abs(samples[i]);
                if (a > peak) peak = a;
            }
            if (peak < 0.015f) return;

            byte[] pcm8 = new byte[samples.Length];
            for (int i = 0; i < samples.Length; i++)
            {
                float v = samples[i];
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
                m.writer().writeShort((short)SAMPLE_RATE);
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

            // Stream chunks every 700ms when Live Open-Mic is ON
            if (liveMicOn && recClip != null && !string.IsNullOrEmpty(micDevice) && Microphone.IsRecording(micDevice))
            {
                if (now - lastChunkMs >= 700)
                {
                    lastChunkMs = now;
                    int pos = Microphone.GetPosition(micDevice);
                    int total = recClip.samples;
                    int diff = (pos >= lastSentPos) ? (pos - lastSentPos) : (total - lastSentPos + pos);
                    if (diff >= 1600 && diff <= total)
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
                        SendVoiceBytes(0, "", chunk);
                    }
                }
            }

            // Dual-mode Smart Mic button input (top-right next to Chat button)
            int micX = GameCanvas.w - 110;
            int micY = 8;
            int spkX = GameCanvas.w - 72;
            int spkY = 8;

            if (GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(micX, micY, 34, 18))
            {
                if (!pointerOnMic)
                {
                    pointerOnMic = true;
                    micDownMs = now;
                }
                else if (!pttHolding && !liveMicOn && (now - micDownMs >= 350))
                {
                    // Held >= 0.35s -> Push-to-Talk (Bộ đàm)!
                    pttHolding = true;
                    StartRec(false);
                }
            }
            else if (pointerOnMic && !GameCanvas.isPointerDown)
            {
                pointerOnMic = false;
                if (pttHolding)
                {
                    pttHolding = false;
                    StopRecAndSend(0, "");
                }
                else if (now - micDownMs < 350)
                {
                    // Quick Tap -> Toggle Live Open-Mic!
                    liveMicOn = !liveMicOn;
                    if (liveMicOn) StartRec(true);
                    else if (!string.IsNullOrEmpty(micDevice) && Microphone.IsRecording(micDevice)) Microphone.End(micDevice);
                }
            }

            // Speaker Mute toggle
            if (GameCanvas.isPointerJustRelease && GameCanvas.isPointerHoldIn(spkX, spkY, 34, 18))
            {
                GameCanvas.isPointerJustRelease = false;
                speakerEnabled = !speakerEnabled;
            }
        }

        public static void Paint(mGraphics g)
        {
            EnsureLoaded();
            int micX = GameCanvas.w - 110;
            int micY = 8;
            int spkX = GameCanvas.w - 72;
            int spkY = 8;

            Image mImg = pttHolding ? imgMicRec : (liveMicOn ? imgMicLive : imgMicOff);
            string mLbl = pttHolding ? "REC" : (liveMicOn ? "LIVE" : "MIC");
            ZeusUI.DrawBtn(g, mImg, micX, micY, 34, 18, mLbl);

            Image sImg = speakerEnabled ? imgSpkOn : imgSpkMute;
            ZeusUI.DrawBtn(g, sImg, spkX, spkY, 34, 18, speakerEnabled ? "LOA" : "TẮT");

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
                    msg.reader().readByte(); // channel
                    string sender = msg.reader().readUTF();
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
            ZeusUI.DrawPanelBg(g, ZeusUI.bgBangTin, px, py, pw, ph);

            mFont.tahoma_7b_yellow.drawString(g, "CỘNG ĐỒNG • CHAT & VOICE", px + pw / 2, py + 20, mFont.CENTER);

            string[] tNames = new string[] { "Thế Giới", "Bang Hội", "Chat Riêng", "Bạn Bè" };
            for (int i = 0; i < 4; i++)
            {
                int tx = px + 40 + i * 91;
                g.setColor(curTab == i ? 0xD35400 : 0x16243B);
                g.fillRect(tx, py + 45, 86, 21);
                g.setColor(curTab == i ? 0xF1C40F : 0x3B5275);
                g.drawRect(tx, py + 45, 86, 21);
                mFont.tahoma_7b_white.drawString(g, tNames[i], tx + 43, py + 50, mFont.CENTER);
            }

            int lx = px + 40, ly = py + 72, lw = 360, lh = 114;
            ZeusUI.DrawHudBox(g, lx, ly, lw, lh, 0xD4AF37);

            if (curTab == 3)
            {
                if (friends.Count == 0)
                    mFont.tahoma_7_white.drawString(g, "Danh sách bạn bè đang trống.", lx + lw / 2, ly + 48, mFont.CENTER);
                else
                {
                    int totalH = friends.Count * 24 + 6;
                    maxScrollY = System.Math.Max(0, totalH - (lh - 8));
                    g.setClip(lx + 3, ly + 3, lw - 10, lh - 6);
                    for (int i = 0; i < friends.Count; i++)
                    {
                        int ry = ly + 5 + i * 24 - scrollY;
                        if (ry < ly - 24 || ry > ly + lh) continue;
                        FriendRow fr = friends[i];
                        g.setColor(0x111C30); g.fillRect(lx + 6, ry, lw - 18, 20);
                        g.setColor(fr.online ? 0x2ECC71 : 0x4A698A); g.drawRect(lx + 6, ry, lw - 18, 20);
                        mFont.tahoma_7b_yellow.drawString(g, fr.name, lx + 14, ry + 4, mFont.LEFT);
                        mFont.tahoma_7_white.drawString(g, fr.online ? ("Online: " + fr.mapName) : "Ngoại tuyến", lx + 160, ry + 4, mFont.LEFT);
                        mFont.tahoma_7b_white.drawString(g, "[Nhắn]", lx + lw - 18, ry + 4, mFont.RIGHT);
                    }
                    g.setClip(0, 0, GameCanvas.w, GameCanvas.h);
                }
            }
            else
            {
                List<string> logs = chatLogs[curTab];
                if (logs.Count == 0)
                    mFont.tahoma_7_white.drawString(g, "Chưa có tin nhắn nào. Bấm NHẮN TIN bên dưới!", lx + lw / 2, ly + 48, mFont.CENTER);
                else
                {
                    int totalH = logs.Count * 15 + 8;
                    maxScrollY = System.Math.Max(0, totalH - (lh - 8));
                    g.setClip(lx + 4, ly + 4, lw - 10, lh - 8);
                    for (int i = 0; i < logs.Count; i++)
                    {
                        int ry = ly + 6 + i * 15 - scrollY;
                        if (ry < ly - 15 || ry > ly + lh) continue;
                        mFont.tahoma_7_white.drawString(g, logs[i], lx + 8, ry, mFont.LEFT);
                    }
                    g.setClip(0, 0, GameCanvas.w, GameCanvas.h);
                }
            }

            if (curTab < 3)
            {
                string btnLbl = (curTab == 2 && !string.IsNullOrEmpty(pmTarget)) ? ("NHẮN " + pmTarget) : "NHẮN TIN";
                if (btnLbl.Length > 14) btnLbl = btnLbl.Substring(0, 13) + "..";
                ZeusUI.DrawBtn(g, ZeusUI.btnGold, px + 88, py + 195, 112, 24, btnLbl);
                ZeusUI.DrawBtn(g, ZeusUI.btnBlue, px + 240, py + 195, 68, 18, "LÀM MỚI");
            }
            else
            {
                mFont.tahoma_7_white.drawString(g, "Bấm vào tên bạn bè để mở Chat Riêng ngay!", px + pw / 2, py + 201, mFont.CENTER);
            }

            if (ChatTextField.gI().isShow) ChatTextField.gI().paint(g);
        }

        public override void updateKey()
        { if (ChatPopup.serverChatPopUp != null) { ChatPopup.serverChatPopUp.updateKey(); if (GameCanvas.isPointerJustRelease) { if (ChatPopup.serverChatPopUp.cmdNextLine != null) ChatPopup.serverChatPopUp.cmdNextLine.performAction(); else ChatPopup.serverChatPopUp = null; GameCanvas.isPointerJustRelease = false; } return; } if (ChatPopup.currChatPopup != null) { ChatPopup.currChatPopup.updateKey(); if (GameCanvas.isPointerJustRelease) { if (ChatPopup.currChatPopup.cmdNextLine != null) ChatPopup.currChatPopup.cmdNextLine.performAction(); else ChatPopup.currChatPopup = null; GameCanvas.isPointerJustRelease = false; } return; }
            if (ChatTextField.gI().isShow) { ChatTextField.gI().updateKey(); return; }
            if (!GameCanvas.isPointerJustRelease || System.Math.Abs(GameCanvas.px - GameCanvas.pxFirst) > 12 || System.Math.Abs(GameCanvas.py - GameCanvas.pyFirst) > 12) return;
            int pw = 440, ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;

            if (GameCanvas.isPointerHoldIn(px + pw - 34, py + 4, 32, 32)) { GameCanvas.isPointerJustRelease = false; GameScr.gI().switchToMe(); return; }

            for (int i = 0; i < 4; i++)
            {
                if (GameCanvas.isPointerHoldIn(px + 40 + i * 91, py + 45, 86, 21))
                {
                    GameCanvas.isPointerJustRelease = false;
                    curTab = i; scrollY = 0;
                    sendSync((sbyte)i);
                    return;
                }
            }

            if (curTab == 3 && GameCanvas.isPointerHoldIn(px + 40, py + 72, 360, 114))
            {
                int idx = (GameCanvas.py - (py + 77) + scrollY) / 24;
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
                if (GameCanvas.isPointerHoldIn(px + 88, py + 195, 112, 26))
                {
                    GameCanvas.isPointerJustRelease = false;
                    ChatTextField.gI().strChat = "Gửi tin nhắn";
                    ChatTextField.gI().tfChat.name = (curTab == 2 && !string.IsNullOrEmpty(pmTarget)) ? ("Nhắn cho " + pmTarget) : "Nhập nội dung...";
                    ChatTextField.gI().startChat2(this, string.Empty);
                    return;
                }
                if (GameCanvas.isPointerHoldIn(px + 240, py + 195, 68, 20))
                {
                    GameCanvas.isPointerJustRelease = false;
                    sendSync((sbyte)curTab);
                    return;
                }
            }
        }
    }
}

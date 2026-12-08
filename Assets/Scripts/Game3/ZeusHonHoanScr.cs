using System;
using System.Collections.Generic;
using System.Text;

namespace Game3
{
    public class ZeusHonHoanScr : mScreen
    {
        private static ZeusHonHoanScr _instance;
        public static ZeusHonHoanScr gI()
        {
            if (_instance == null) _instance = new ZeusHonHoanScr();
            return _instance;
        }

        public static bool myEnabled = false;
        public static int[] myRings = new int[9];
        public static int myManh = 0;
        public static int myPhoi = 0;
        public static long myGold = 0L;
        public static int myRuby = 0;
        public static long cd3EndMs = 0L;
        public static long cd6EndMs = 0L;
        public static long cd9EndMs = 0L;
        public static long buff6EndMs = 0L;

        public static string[] ringNames = new string[9] {
            "Vòng 1", "Vòng 2", "Vòng 3", "Vòng 4", "Vòng 5", "Vòng 6", "Vòng 7", "Vòng 8", "Vòng 9"
        };
        public static string[] ringDetails = new string[9] {
            "Đang tải...", "Đang tải...", "Đang tải...", "Đang tải...", "Đang tải...",
            "Đang tải...", "Đang tải...", "Đang tải...", "Đang tải..."
        };

        private static readonly string[] ROMAN = { "I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX" };
        private int sel = 0;
        private int scrollY = 0;

        public static void open()
        {
            ZeusUI.Load();
            sendAction(0, 0);
            gI().scrollY = 0;
            gI().switchToMe();
        }

        public static void sendAction(sbyte sub, sbyte val)
        {
            try
            {
                Message m = new Message((sbyte)126);
                m.writer().writeByte(sub);
                if (sub == 2 || sub == 3)
                {
                    m.writer().writeByte(val);
                }
                Session_ME.gI().sendMessage(m);
                m.cleanup();
            }
            catch (Exception) { }
        }

        public static void onMessage(Message msg)
        {
            try
            {
                sbyte sub = msg.reader().readByte();
                if (sub == 0)
                {
                    myEnabled = msg.reader().readByte() != 0;
                    for (int i = 0; i < 9; i++) myRings[i] = msg.reader().readByte();
                    myManh = msg.reader().readInt();
                    myPhoi = msg.reader().readInt();
                    myGold = msg.reader().readLong();
                    myRuby = msg.reader().readInt();
                    for (int i = 0; i < 9; i++)
                    {
                        ringNames[i] = msg.reader().readUTF();
                        ringDetails[i] = msg.reader().readUTF();
                    }
                    return;
                }
                if (sub == 1)
                {
                    int charId = msg.reader().readInt();
                    bool en = msg.reader().readByte() != 0;
                    int[] tiers = new int[9];
                    for (int i = 0; i < 9; i++) tiers[i] = msg.reader().readByte();
                    bool popAnim = msg.reader().readByte() != 0;
                    ZeusHonHoanVfx.SetPlayerRings(charId, en, tiers, popAnim);
                    return;
                }
                if (sub == 2)
                {
                    long now = mSystem.currentTimeMillis();
                    int c3 = msg.reader().readInt();
                    int c6 = msg.reader().readInt();
                    int c9 = msg.reader().readInt();
                    int b6 = msg.reader().readInt();
                    cd3EndMs = (c3 > 0) ? (now + (long)c3 * 1000L) : 0L;
                    cd6EndMs = (c6 > 0) ? (now + (long)c6 * 1000L) : 0L;
                    cd9EndMs = (c9 > 0) ? (now + (long)c9 * 1000L) : 0L;
                    buff6EndMs = (b6 > 0) ? (now + (long)b6 * 1000L) : 0L;
                    return;
                }
                if (sub == 3)
                {
                    int oid = msg.reader().readInt();
                    int slot = msg.reader().readByte();
                    int tier = msg.reader().readByte();
                    int tx = msg.reader().readShort();
                    int ty = msg.reader().readShort();
                    ZeusHonHoanVfx.SpawnSkillVfx(oid, slot, tier, tx, ty);
                    return;
                }
            }
            catch (Exception) { }
        }

        private static bool IsActiveSlot(int idx)
        {
            return idx == 2 || idx == 5 || idx == 8;
        }

        private static int CountUnlocked()
        {
            int c = 0;
            for (int i = 0; i < 9; i++) if (myRings[i] > 0) c++;
            return c;
        }

        private static List<string> WrapLines(string text, int maxW, mFont fnt)
        {
            List<string> res = new List<string>();
            if (string.IsNullOrEmpty(text)) return res;
            string[] paras = text.Split(new[] { '\n' }, StringSplitOptions.None);
            foreach (string para in paras)
            {
                string[] words = para.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                StringBuilder cur = new StringBuilder();
                foreach (string w in words)
                {
                    string test = cur.Length == 0 ? w : cur.ToString() + " " + w;
                    if (fnt.getWidth(test) <= maxW)
                    {
                        if (cur.Length > 0) cur.Append(' ');
                        cur.Append(w);
                    }
                    else
                    {
                        if (cur.Length > 0) { res.Add(cur.ToString()); cur.Clear(); }
                        cur.Append(w);
                    }
                }
                if (cur.Length > 0) res.Add(cur.ToString());
            }
            return res;
        }

        public override void paint(mGraphics g)
        {
            GameScr.gI().paint(g);
            int pw = 440, ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;

            string stTxt = myEnabled ? "ĐANG BẬT" : "ĐANG TẮT";
            string sub = "Đã mở: " + CountUnlocked() + "/9 • " + stTxt + " • Mảnh: " + myManh + " • Phôi: " + myPhoi;
            ZeusUI.DrawDragonFrame(g, false, px, py, "HỒN HOÀN NRONATS", sub);

            // Cot trai: Luoi 3x3 hien du ca 9 Vong Hon Hoan
            int gx = px + 42, gy = py + 48;
            int cw = 42, ch = 48, gapX = 4, gapY = 4;
            for (int i = 0; i < 9; i++)
            {
                int col = i % 3;
                int row = i / 3;
                int cx = gx + col * (cw + gapX);
                int cy = gy + row * (ch + gapY);
                int tier = myRings[i];
                bool isSel = (i == sel);
                bool isAct = IsActiveSlot(i);

                ZeusUI.DrawDragonBtn(g, cx, cy, cw, ch, isSel ? 1 : (tier > 0 ? 2 : 0), "");

                // Ve vong mau tuong ung bac nien han
                if (tier > 0)
                {
                    Image rImg = ZeusHonHoanVfx.GetTex("ring_" + tier);
                    if (rImg != null)
                        g.drawImageScale(rImg, cx + 5, cy + 14, 32, 12, 0);
                }
                else
                {
                    g.setColor(0x4B5563, 0.7f);
                    g.drawRect(cx + 8, cy + 16, 26, 8);
                }

                // So vong La Ma + nhan BD / CD
                mFont.tahoma_7b_white.drawString(g, ROMAN[i], cx + cw / 2, cy + 2, mFont.CENTER);
                string tag = isAct ? "CĐ" : "BĐ";
                mFont tagF = isAct ? mFont.tahoma_7b_yellow : mFont.tahoma_7_green;
                tagF.drawString(g, tag + (tier > 0 ? (" B" + tier) : ""), cx + cw / 2, cy + 32, mFont.CENTER);
            }

            // Nut Bat / Tat Hon Hoan ngay duoi luoi 3x3
            int tby = gy + 3 * (ch + gapY) + 2;
            int tbw = 3 * cw + 2 * gapX;
            ZeusUI.DrawDragonBtn(g, gx, tby, tbw, 22, myEnabled ? 1 : 2, myEnabled ? "TẮT HỒN HOÀN" : "BẬT HỒN HOÀN");

            // Cot phai: Thong tin chi tiet vong dang chon
            int rx = px + 182, ry = py + 48, rw = 216, rh = 148;
            ZeusUI.DrawParchmentBox(g, rx, ry, rw, rh);

            int selTier = myRings[sel];
            if (selTier > 0)
            {
                Image rSel = ZeusHonHoanVfx.GetTex("ring_" + selTier);
                if (rSel != null) g.drawImageScale(rSel, rx + 6, ry + 7, 34, 13, 0);
            }
            mFont.tahoma_7b_red.drawString(g, ringNames[sel].ToUpper(), rx + 44, ry + 6, mFont.LEFT);
            string kind = IsActiveSlot(sel) ? "Hồn Kỹ Chủ Động (Bấm trên HUD)" : "Kỹ Năng Bị Động (Tự kích hoạt)";
            mFont.tahoma_7b_dark.drawString(g, kind, rx + 44, ry + 17, mFont.LEFT);
            g.setColor(0xC99945);
            g.fillRect(rx + 6, ry + 30, rw - 12, 1);

            List<string> lines = WrapLines(ringDetails[sel], rw - 18, mFont.tahoma_7b_dark);
            int maxScroll = System.Math.Max(0, lines.Count * 11 - (rh - 38));
            if (scrollY > maxScroll) scrollY = maxScroll;
            if (scrollY < 0) scrollY = 0;

            g.setClip(rx + 6, ry + 33, rw - 12, rh - 37);
            for (int k = 0; k < lines.Count; k++)
            {
                int yy = ry + 34 + k * 11 - scrollY;
                mFont lf = (lines[k].StartsWith("[") || lines[k].StartsWith("ĐỘT PHÁ") || lines[k].StartsWith("ĐÃ ĐẠT"))
                    ? mFont.tahoma_7b_red : mFont.tahoma_7b_dark;
                lf.drawString(g, lines[k], rx + 8, yy, mFont.LEFT);
            }
            g.reset();

            if (maxScroll > 0)
            {
                ZeusUI.DrawDragonBtn(g, rx + rw - 20, ry + 34, 15, 14, 0, "^");
                ZeusUI.DrawDragonBtn(g, rx + rw - 20, ry + rh - 18, 15, 14, 0, "v");
            }

            // Nut Mo khoa / Dot pha nien han
            int by = py + 200;
            string upLbl = (selTier == 0) ? "MỞ KHÓA VÒNG " + (sel + 1)
                : ((selTier < 6) ? "ĐỘT PHÁ LÊN BẬC " + (selTier + 1) : "ĐÃ ĐẠT THẦN CẤP MAX");
            int upStyle = (selTier < 6) ? 1 : 0;
            ZeusUI.DrawDragonBtn(g, rx, by, rw, 22, upStyle, upLbl);
        }

        public override void updateKey()
        {
            if (ChatPopup.serverChatPopUp != null)
            {
                ChatPopup.serverChatPopUp.updateKey();
                if (GameCanvas.isPointerJustRelease)
                {
                    if (ChatPopup.serverChatPopUp.cmdNextLine != null) ChatPopup.serverChatPopUp.cmdNextLine.performAction();
                    else ChatPopup.serverChatPopUp = null;
                    GameCanvas.isPointerJustRelease = false;
                }
                return;
            }
            if (ChatPopup.currChatPopup != null)
            {
                ChatPopup.currChatPopup.updateKey();
                if (GameCanvas.isPointerJustRelease)
                {
                    if (ChatPopup.currChatPopup.cmdNextLine != null) ChatPopup.currChatPopup.cmdNextLine.performAction();
                    else ChatPopup.currChatPopup = null;
                    GameCanvas.isPointerJustRelease = false;
                }
                return;
            }
            if (!ZeusUI.IsTap()) return;

            int pw = 440, ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;

            // Nut X dong
            if (GameCanvas.isPointerHoldIn(px + 378, py + 8, 50, 50))
            {
                GameCanvas.clearAllPointerEvent();
                GameScr.gI().switchToMe();
                return;
            }

            // Chon 1 trong 9 vong (luoi 3x3)
            int gx = px + 42, gy = py + 48;
            int cw = 42, ch = 48, gapX = 4, gapY = 4;
            for (int i = 0; i < 9; i++)
            {
                int col = i % 3;
                int row = i / 3;
                int cx = gx + col * (cw + gapX);
                int cy = gy + row * (ch + gapY);
                if (GameCanvas.isPointerHoldIn(cx, cy, cw, ch))
                {
                    sel = i;
                    scrollY = 0;
                    GameCanvas.clearAllPointerEvent();
                    return;
                }
            }

            // Nut Bat / Tat Hon Hoan
            int tby = gy + 3 * (ch + gapY) + 2;
            int tbw = 3 * cw + 2 * gapX;
            if (GameCanvas.isPointerHoldIn(gx, tby, tbw, 22))
            {
                sendAction(1, 0);
                GameCanvas.clearAllPointerEvent();
                return;
            }

            // Cuon chi tiet
            int rx = px + 182, ry = py + 48, rw = 216, rh = 148;
            if (GameCanvas.isPointerHoldIn(rx + rw - 24, ry + 30, 22, 22))
            {
                scrollY = System.Math.Max(0, scrollY - 33);
                GameCanvas.clearAllPointerEvent();
                return;
            }
            if (GameCanvas.isPointerHoldIn(rx + rw - 24, ry + rh - 22, 22, 22))
            {
                scrollY += 33;
                GameCanvas.clearAllPointerEvent();
                return;
            }

            // Nut Mo khoa / Dot pha
            int by = py + 200;
            if (GameCanvas.isPointerHoldIn(rx, by, rw, 22))
            {
                sendAction(2, (sbyte)sel);
                GameCanvas.clearAllPointerEvent();
                return;
            }
        }
    }
}

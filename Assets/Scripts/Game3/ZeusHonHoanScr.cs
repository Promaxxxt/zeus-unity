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
        public static int[] myRings = new int[10];
        public static int myManh = 0;
        public static int myPhoi = 0;
        public static int myManhTrang = 0;
        public static int myManhVang = 0;
        public static int myManhTim = 0;
        public static int[] myBagRings = new int[6]; // 0=Trang .. 5=VangKim
        public static long myGold = 0L;
        public static int myRuby = 0;

        public static long cd3EndMs = 0L;
        public static long cd6EndMs = 0L;
        public static long cd9EndMs = 0L;
        public static long cd10EndMs = 0L;
        public static long buff6EndMs = 0L;

        public static string[] ringNames = new string[10] {
            "Vòng 1", "Vòng 2", "Vòng 3", "Vòng 4", "Vòng 5",
            "Vòng 6", "Vòng 7", "Vòng 8", "Vòng 9", "Vòng 10 (Thần)"
        };
        public static string[] ringDetails = new string[10] {
            "Đang tải...", "Đang tải...", "Đang tải...", "Đang tải...", "Đang tải...",
            "Đang tải...", "Đang tải...", "Đang tải...", "Đang tải...", "Đang tải..."
        };

        private static readonly string[] ROMAN = { "I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX", "X" };
        private static readonly string[] TIER_SHORT = { "", "Tr", "Và", "Tí", "Đe", "Đỏ", "VK" };
        private static readonly string[] TIER_LABEL = { "", "TRẮNG", "VÀNG", "TÍM", "ĐEN", "ĐỎ", "VÀNG KIM" };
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
                if (sub == 2 || sub == 3 || sub == 4)
                {
                    m.writer().writeByte(val);
                }
                Session_ME.gI().sendMessage(m);
                m.cleanup();
            }
            catch (Exception) { }
        }

        public static void sendAbsorb(sbyte slot, sbyte tier)
        {
            try
            {
                Message m = new Message((sbyte)126);
                m.writer().writeByte(5);
                m.writer().writeByte(slot);
                m.writer().writeByte(tier);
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
                    for (int i = 0; i < 10; i++) myRings[i] = msg.reader().readByte();
                    myManh = msg.reader().readInt();
                    myPhoi = msg.reader().readInt();
                    myManhTrang = msg.reader().readInt();
                    myManhVang = msg.reader().readInt();
                    myManhTim = msg.reader().readInt();
                    for (int t = 0; t < 6; t++) myBagRings[t] = msg.reader().readInt();
                    myGold = msg.reader().readLong();
                    myRuby = msg.reader().readInt();
                    for (int i = 0; i < 10; i++)
                    {
                        ringNames[i] = msg.reader().readUTF();
                        ringDetails[i] = msg.reader().readUTF();
                    }
                    Char me0 = Char.myCharz();
                    if (me0 != null) ZeusHonHoanVfx.SetPlayerRings(me0.charID, myEnabled, myRings, false);
                    return;
                }
                if (sub == 1)
                {
                    int charId = msg.reader().readInt();
                    bool en = msg.reader().readByte() != 0;
                    int[] tiers = new int[10];
                    for (int i = 0; i < 10; i++) tiers[i] = msg.reader().readByte();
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
                    int c10 = msg.reader().readInt();
                    int b6 = msg.reader().readInt();
                    cd3EndMs = (c3 > 0) ? (now + (long)c3 * 1000L) : 0L;
                    cd6EndMs = (c6 > 0) ? (now + (long)c6 * 1000L) : 0L;
                    cd9EndMs = (c9 > 0) ? (now + (long)c9 * 1000L) : 0L;
                    cd10EndMs = (c10 > 0) ? (now + (long)c10 * 1000L) : 0L;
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
            return idx == 2 || idx == 5 || idx == 8 || idx == 9;
        }

        private static int CountUnlocked()
        {
            int c = 0;
            for (int i = 0; i < 10; i++) if (myRings[i] > 0) c++;
            return c;
        }

        private static int FindHighestBagRingTier()
        {
            for (int t = 5; t >= 0; t--)
            {
                if (myBagRings[t] > 0) return t + 1;
            }
            return 0;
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

            string stTxt = myEnabled ? "BẬT" : "TẮT";
            string sub = CountUnlocked() + "/10 (" + stTxt + ") • Chung:" + myManh + " Tr:" + myManhTrang + " Và:" + myManhVang + " Tí:" + myManhTim;
            ZeusUI.DrawDragonFrame(g, false, px, py, "THẬP HOÀN THẦN CẤP", sub);

            // Cot trai: Luoi 3x3 (Vong 1..9) + O Vong 10 Than Cap ben duoi
            int gx = px + 42, gy = py + 46;
            int cw = 42, ch = 40, gapX = 4, gapY = 3;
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

                if (tier > 0)
                {
                    Image rImg = ZeusHonHoanVfx.GetTex(ZeusHonHoanVfx.GetRingUiIconName(i, tier));
                    if (rImg != null) g.drawImageScale(rImg, cx + 4, cy + 12, 34, 13, 0);
                }
                else
                {
                    g.setColor(0x4B5563, 0.7f);
                    g.drawRect(cx + 8, cy + 14, 26, 8);
                }

                mFont.tahoma_7b_white.drawString(g, ROMAN[i], cx + cw / 2, cy + 1, mFont.CENTER);
                string tag = isAct ? "CĐ" : "BĐ";
                mFont tagF = isAct ? mFont.tahoma_7b_yellow : mFont.tahoma_7_green;
                tagF.drawString(g, tag + (tier > 0 ? (" " + TIER_SHORT[tier]) : ""), cx + cw / 2, cy + 27, mFont.CENTER);
            }

            // O Vong 10 (Than Cap) rong bang ca 3 cot
            int tbw = 3 * cw + 2 * gapX;
            int y10 = gy + 3 * (ch + gapY);
            int t10 = myRings[9];
            ZeusUI.DrawDragonBtn(g, gx, y10, tbw, 24, (sel == 9) ? 1 : (t10 > 0 ? 2 : 0), "");
            if (t10 > 0)
            {
                Image r10 = ZeusHonHoanVfx.GetTex("ring_sp10");
                if (r10 != null) g.drawImageScale(r10, gx + 4, y10 + 4, 38, 15, 0);
            }
            mFont.tahoma_7b_yellow.drawString(g, "X • THẦN HOÀN" + (t10 > 0 ? (" " + TIER_SHORT[t10]) : ""), gx + tbw / 2 + 12, y10 + 6, mFont.CENTER);

            // Nut Bat / Tat Hon Hoan
            int tby = y10 + 27;
            ZeusUI.DrawDragonBtn(g, gx, tby, tbw, 22, myEnabled ? 1 : 2, myEnabled ? "TẮT HỒN HOÀN" : "BẬT HỒN HOÀN");

            // Cot phai: Thong tin chi tiet vong dang chon
            int rx = px + 182, ry = py + 46, rw = 216, rh = 150;
            ZeusUI.DrawParchmentBox(g, rx, ry, rw, rh);

            int selTier = myRings[sel];
            if (selTier > 0)
            {
                Image rSel = ZeusHonHoanVfx.GetTex(ZeusHonHoanVfx.GetRingUiIconName(sel, selTier));
                if (rSel != null) g.drawImageScale(rSel, rx + 5, ry + 7, 36, 14, 0);
            }
            mFont.tahoma_7b_red.drawString(g, ringNames[sel].ToUpper(), rx + 44, ry + 6, mFont.LEFT);
            string kind = (sel == 9) ? "Thần Cấp (Bị Động + Chủ Động)" : (IsActiveSlot(sel) ? "Hồn Kỹ Chủ Động (HUD)" : "Kỹ Năng Bị Động");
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

            // Nut hanh dong duoi day: Dot pha nhanh + Hap thu Vong trong tui (neu co)
            int by = py + 200;
            int bagTier = FindHighestBagRingTier();
            string upLbl = (selTier == 0) ? "MỞ VÒNG " + (sel + 1) : ((selTier < 6) ? "LÊN " + TIER_LABEL[selTier + 1] : "ĐÃ TỐI ĐA");
            int upStyle = (selTier < 6) ? 1 : 0;
            if (bagTier > 0)
            {
                ZeusUI.DrawDragonBtn(g, rx, by, 104, 22, upStyle, upLbl);
                ZeusUI.DrawDragonBtn(g, rx + 108, by, 108, 22, 2, "GẮN " + TIER_LABEL[bagTier]);
            }
            else
            {
                ZeusUI.DrawDragonBtn(g, rx, by, rw, 22, upStyle, upLbl);
            }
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

            if (GameCanvas.isPointerHoldIn(px + 378, py + 8, 50, 50))
            {
                GameCanvas.clearAllPointerEvent();
                GameScr.gI().switchToMe();
                return;
            }

            int gx = px + 42, gy = py + 46;
            int cw = 42, ch = 40, gapX = 4, gapY = 3;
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

            int tbw = 3 * cw + 2 * gapX;
            int y10 = gy + 3 * (ch + gapY);
            if (GameCanvas.isPointerHoldIn(gx, y10, tbw, 24))
            {
                sel = 9;
                scrollY = 0;
                GameCanvas.clearAllPointerEvent();
                return;
            }

            int tby = y10 + 27;
            if (GameCanvas.isPointerHoldIn(gx, tby, tbw, 22))
            {
                sendAction(1, 0);
                GameCanvas.clearAllPointerEvent();
                return;
            }

            int rx = px + 182, ry = py + 46, rw = 216, rh = 150;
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

            int by = py + 200;
            int bagTier = FindHighestBagRingTier();
            if (bagTier > 0)
            {
                if (GameCanvas.isPointerHoldIn(rx, by, 104, 22))
                {
                    sendAction(2, (sbyte)sel);
                    GameCanvas.clearAllPointerEvent();
                    return;
                }
                if (GameCanvas.isPointerHoldIn(rx + 108, by, 108, 22))
                {
                    sendAbsorb((sbyte)sel, (sbyte)bagTier);
                    GameCanvas.clearAllPointerEvent();
                    return;
                }
            }
            else if (GameCanvas.isPointerHoldIn(rx, by, rw, 22))
            {
                sendAction(2, (sbyte)sel);
                GameCanvas.clearAllPointerEvent();
                return;
            }
        }
    }
}

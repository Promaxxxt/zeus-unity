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
        private bool pickerOpen = false;
        private int pickerTier = 1;

        private static Image imgCellLock, imgCellNorm, imgCellSel, imgSlot10Norm, imgSlot10Sel, imgStageBg;
        private static bool hhUiLoaded = false;

        private static void EnsureHonHoanUiTex()
        {
            if (hhUiLoaded) return;
            hhUiLoaded = true;
            imgCellLock = GameCanvas.loadImage("/HonHoanUI/hh_cell_locked.png");
            imgCellNorm = GameCanvas.loadImage("/HonHoanUI/hh_cell_normal.png");
            imgCellSel  = GameCanvas.loadImage("/HonHoanUI/hh_cell_selected.png");
            imgSlot10Norm = GameCanvas.loadImage("/HonHoanUI/hh_slot10_normal.png");
            imgSlot10Sel  = GameCanvas.loadImage("/HonHoanUI/hh_slot10_selected.png");
            imgStageBg  = GameCanvas.loadImage("/HonHoanUI/hh_stage_bg.png");
        }

        public static void open()
        {
            ZeusUI.Load();
            sendAction(0, 0);
            gI().scrollY = 0;
            gI().pickerOpen = false;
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
                if (sub == 3)
                {
                    Char meF = Char.myCharz();
                    sbyte tType = 0;
                    int tId = -1;
                    if (meF != null && meF.charFocus != null && meF.charFocus.cHP > 0 && meF.isMeCanAttackOtherPlayer(meF.charFocus))
                    {
                        tType = 2;
                        tId = meF.charFocus.charID;
                    }
                    else if (meF != null && meF.mobFocus != null && meF.mobFocus.hp > 0 && meF.mobFocus.status != 0 && meF.mobFocus.status != 1)
                    {
                        tType = 1;
                        tId = meF.mobFocus.mobId;
                    }
                    m.writer().writeByte(tType);
                    m.writer().writeInt(tId);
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
                if (sub == 19) { NatsText.Load(msg); return; }
                if (sub == 20) { ZeusPlanetSkillVfx.OnServerImage(msg); return; }
                if (sub == 30) { ZeusBossSkillVfx.OnBossSkillVfx(msg); return; }
                if (sub == 10) { ZeusVoHonScr.onSyncData(msg); return; }
                if (sub == 11) { ZeusVoHonVfx.onSyncMapChar(msg); return; }
                if (sub == 13) { ZeusVoHonVfx.onAbsorbCeremony(msg); return; }
                if (sub == 18) { ZeusVoHonVfx.OnSkillTarget(msg); return; }
                if (sub == 14) { ZeusVoHonVfx.onVoHonSkill(msg); return; }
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
            return idx == 9;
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

        private static int GetDirectAbsorbRatePct(int slotIdx, int tier)
        {
            if (slotIdx < 0 || slotIdx > 9 || tier < 1 || tier > 6 || (slotIdx == 9 && tier != 6)) return 0;
            if (tier <= 3) return 100;
            if (slotIdx == 9) return (tier == 6) ? 90 : 0;
            int idx = System.Math.Max(0, System.Math.Min(8, slotIdx));
            if (tier == 4) return (int)System.Math.Round(10.0 + idx * (60.0 / 8.0));
            if (tier == 5) return (int)System.Math.Round(5.0 + idx * (75.0 / 8.0));
            if (tier == 6) return (int)System.Math.Round(1.0 + idx * (89.0 / 8.0));
            return 100;
        }

        private static bool CanAbsorbTier(int slotIdx, int tier)
        {
            if (slotIdx < 0 || slotIdx > 9 || tier < 1 || tier > 6) return false;
            if (slotIdx == 9 && tier != 6) return false;
            if (tier <= myRings[slotIdx]) return false;
            return myBagRings[tier - 1] > 0;
        }

        private static bool HasAnyEligibleBagRing(int slotIdx)
        {
            for (int t = 1; t <= 6; t++)
            {
                if (CanAbsorbTier(slotIdx, t)) return true;
            }
            return false;
        }

        private static int FindDefaultPickerTier(int slotIdx)
        {
            for (int t = 1; t <= 6; t++)
            {
                if (CanAbsorbTier(slotIdx, t)) return t;
            }
            return (slotIdx == 9) ? 6 : System.Math.Min(6, myRings[slotIdx] + 1);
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
            long now = mSystem.currentTimeMillis();

            string stTxt = myEnabled ? "BẬT" : "TẮT";
            string sub = CountUnlocked() + "/10 (" + stTxt + ") • M.Thú:" + myManh + " Tr:" + myManhTrang + " Và:" + myManhVang + " Tí:" + myManhTim;
            EnsureHonHoanUiTex();
            if (pickerOpen)
            {
                int curT = myRings[sel];
                string curLbl = (curT > 0) ? TIER_LABEL[curT] : "CHƯA GẮN";
                string pSub = "Ô " + ROMAN[sel] + " (" + ringNames[sel] + ") • Hiện tại: " + curLbl;
                ZeusUI.DrawDragonFrame(g, false, px, py, "CHỌN VÒNG HỒN HOÀN", pSub);

                int gxP = px + 36, gyP = py + 45;
                int cardW = 118, cardH = 73, gapXP = 6, gapYP = 6;
                for (int t = 1; t <= 6; t++)
                {
                    int idxT = t - 1;
                    int col = idxT % 3;
                    int row = idxT / 3;
                    int cxP = gxP + col * (cardW + gapXP);
                    int cyP = gyP + row * (cardH + gapYP);
                    int qty = myBagRings[idxT];
                    bool canUse = CanAbsorbTier(sel, t);
                    bool isSelCard = (pickerTier == t);

                    Image cBg = isSelCard ? imgCellSel : (canUse ? imgCellNorm : imgCellLock);
                    if (cBg != null) g.drawImageScale(cBg, cxP, cyP, cardW, cardH, 0);
                    else ZeusUI.DrawDragonBtn(g, cxP, cyP, cardW, cardH, isSelCard ? 1 : (canUse ? 2 : 0), "");

                    mFont titleF = isSelCard ? mFont.tahoma_7b_yellow : (canUse ? mFont.tahoma_7b_white : mFont.tahoma_7_grey);
                    titleF.drawString(g, TIER_LABEL[t], cxP + cardW / 2, cyP + 3, mFont.CENTER);

                    ZeusHonHoanVfx.DrawUiSpinRing(g, sel, t, cxP + cardW / 2, cyP + 31, 68, 24, now);

                    mFont qtyF = (qty > 0) ? mFont.tahoma_7_green : mFont.tahoma_7_grey;
                    qtyF.drawString(g, "Túi: " + qty, cxP + cardW / 2, cyP + 47, mFont.CENTER);

                    string stLine;
                    mFont stF;
                    if (sel == 9 && t != 6) { stLine = "Chỉ Vàng Kim"; stF = mFont.tahoma_7_grey; }
                    else if (t <= curT) { stLine = "Đã đạt bậc"; stF = mFont.tahoma_7_grey; }
                    else
                    {
                        int rate = GetDirectAbsorbRatePct(sel, t);
                        stLine = "Tỷ lệ: " + rate + "%";
                        stF = (rate >= 100) ? mFont.tahoma_7_green : mFont.tahoma_7b_yellow;
                    }
                    stF.drawString(g, stLine, cxP + cardW / 2, cyP + 58, mFont.CENTER);
                }

                int byP = py + 201;
                int maxTierP = (sel <= 4) ? 4 : ((sel <= 7) ? 5 : 6);
                string upLblP = (sel == 9) ? ((curT >= 6) ? "ĐÃ TỐI ĐA" : "ĐEO TỪ BOSS") : ((curT == 0) ? "MỞ VÒNG " + (sel + 1) : ((curT < maxTierP) ? "LÊN " + TIER_LABEL[curT + 1] : "ĐÃ TỐI ĐA"));
                int upStyleP = (sel == 9) ? 0 : ((curT < maxTierP) ? 1 : 0);
                bool canAbsorbSel = CanAbsorbTier(sel, pickerTier);
                string absLbl = canAbsorbSel ? ("GẮN " + TIER_LABEL[pickerTier]) : "KHÔNG THỂ GẮN";

                ZeusUI.DrawDragonBtn(g, px + 36, byP, 90, 22, 0, "QUAY LẠI");
                ZeusUI.DrawDragonBtn(g, px + 132, byP, 132, 22, upStyleP, upLblP);
                ZeusUI.DrawDragonBtn(g, px + 270, byP, 132, 22, canAbsorbSel ? 2 : 0, absLbl);
                return;
            }
            ZeusUI.DrawDragonFrame(g, false, px, py, "THẬP HOÀN THẦN CẤP", sub);

            // Cot trai: Luoi 3x3 LON HON (48x42) + O Vong 10 Than Cap (150x26) — tat ca vong deu XOAY 3D truc tiep!
            int gx = px + 36, gy = py + 45;
            int cw = 48, ch = 42, gapX = 3, gapY = 3;
            for (int i = 0; i < 9; i++)
            {
                int col = i % 3;
                int row = i / 3;
                int cx = gx + col * (cw + gapX);
                int cy = gy + row * (ch + gapY);
                int tier = myRings[i];
                bool isSel = (i == sel);
                bool isAct = IsActiveSlot(i);

                Image cBg = isSel ? imgCellSel : (tier > 0 ? imgCellNorm : imgCellLock);
                if (cBg != null) g.drawImageScale(cBg, cx, cy, cw, ch, 0);
                else ZeusUI.DrawDragonBtn(g, cx, cy, cw, ch, isSel ? 1 : (tier > 0 ? 2 : 0), "");

                if (tier > 0)
                {
                    ZeusHonHoanVfx.DrawUiSpinRing(g, i, tier, cx + cw / 2, cy + 20, 44, 17, now);
                }
                else
                {
                    g.setColor(0x4B5563, 0.7f);
                    g.drawRect(cx + 8, cy + 15, 32, 9);
                }

                mFont.tahoma_7b_white.drawString(g, ROMAN[i], cx + cw / 2, cy + 1, mFont.CENTER);
                string tag = isAct ? "CĐ" : "BĐ";
                mFont tagF = isAct ? mFont.tahoma_7b_yellow : mFont.tahoma_7_green;
                tagF.drawString(g, tag + (tier > 0 ? (" " + TIER_SHORT[tier]) : ""), cx + cw / 2, cy + 29, mFont.CENTER);
            }

            // O Vong 10 (Than Cap) rong bang ca 3 cot
            int tbw = 3 * cw + 2 * gapX;
            int y10 = gy + 3 * (ch + gapY);
            int t10 = myRings[9];
            Image s10Bg = (sel == 9) ? imgSlot10Sel : imgSlot10Norm;
            if (s10Bg != null) g.drawImageScale(s10Bg, gx, y10, tbw, 25, 0);
            else ZeusUI.DrawDragonBtn(g, gx, y10, tbw, 25, (sel == 9) ? 1 : (t10 > 0 ? 2 : 0), "");
            if (t10 > 0)
            {
                ZeusHonHoanVfx.DrawUiSpinRing(g, 9, t10, gx + 28, y10 + 13, 48, 19, now);
            }
            mFont.tahoma_7b_yellow.drawString(g, "X • THẦN HOÀN" + (t10 > 0 ? (" " + TIER_SHORT[t10]) : ""), gx + tbw / 2 + 16, y10 + 6, mFont.CENTER);

            // Nut Bat/Tat Hon Hoan + Nut chuyen nhanh sang Vo Hon
            int tby = y10 + 27;
            int wToggle = 86;
            int wVh = tbw - wToggle - 4;
            ZeusUI.DrawDragonBtn(g, gx, tby, wToggle, 22, myEnabled ? 1 : 2, myEnabled ? "TẮT HH" : "BẬT HH");
            ZeusUI.DrawDragonBtn(g, gx + wToggle + 4, tby, wVh, 22, 1, "VÕ HỒN");

            // Cot phai: Khung trung bay vong XOAY 3D LON + Thong tin chi tiet
            int rx = px + 190, ry = py + 45, rw = 212, rh = 152;
            ZeusUI.DrawParchmentBox(g, rx, ry, rw, rh);

            // San khau trung bay nen toi cao cap o nua tren panel phai (rw-10 x 56)
            int stX = rx + 5, stY = ry + 5, stW = rw - 10, stH = 56;
            if (imgStageBg != null) g.drawImageScale(imgStageBg, stX, stY, stW, stH, 0);
            else { g.setColor(0x0F172A, 0.92f); g.fillRect(stX, stY, stW, stH); g.setColor(0xD97706, 0.90f); g.drawRect(stX, stY, stW, stH); }

            int selTier = myRings[sel];
            mFont.tahoma_7b_yellow.drawString(g, ringNames[sel].ToUpper(), stX + stW / 2, stY + 2, mFont.CENTER);

            if (selTier > 0)
            {
                int floatY = (int)(System.Math.Sin(now * 0.0042) * 2.2);
                ZeusHonHoanVfx.DrawUiSpinRing(g, sel, selTier, stX + stW / 2, stY + 33 + floatY, 108, 40, now);
            }
            else
            {
                mFont.tahoma_7_grey.drawString(g, "(Chưa gắn Hồn Hoàn)", stX + stW / 2, stY + 32, mFont.CENTER);
            }

            // Phan chu chi tiet cuon ben duoi san khau
            int textTop = stY + stH + 4;
            int textH = (ry + rh - 4) - textTop;
            List<string> lines = WrapLines(ringDetails[sel], rw - 20, mFont.tahoma_7b_dark);
            int maxScroll = System.Math.Max(0, lines.Count * 11 - textH);
            if (scrollY > maxScroll) scrollY = maxScroll;
            if (scrollY < 0) scrollY = 0;

            g.setClip(rx + 6, textTop, rw - 12, textH);
            for (int k = 0; k < lines.Count; k++)
            {
                int yy = textTop + 1 + k * 11 - scrollY;
                mFont lf = (lines[k].StartsWith("[") || lines[k].StartsWith("ĐỘT PHÁ") || lines[k].StartsWith("ĐÃ ĐẠT"))
                    ? mFont.tahoma_7b_red : mFont.tahoma_7b_dark;
                lf.drawString(g, lines[k], rx + 8, yy, mFont.LEFT);
            }
            g.reset();

            if (maxScroll > 0)
            {
                ZeusUI.DrawDragonBtn(g, rx + rw - 20, textTop + 1, 15, 14, 0, "^");
                ZeusUI.DrawDragonBtn(g, rx + rw - 20, ry + rh - 18, 15, 14, 0, "v");
            }

            // Nut hanh dong duoi day: Dot pha nhanh + Hap thu Vong trong tui (neu co)
            int by = py + 201;
            int maxTierSlot = (sel <= 4) ? 4 : ((sel <= 7) ? 5 : 6);
            string upLbl = (sel == 9) ? ((selTier >= 6) ? "ĐÃ TỐI ĐA" : "ĐEO TỪ BOSS") : ((selTier == 0) ? "MỞ VÒNG " + (sel + 1) : ((selTier < maxTierSlot) ? "LÊN " + TIER_LABEL[selTier + 1] : "ĐÃ TỐI ĐA"));
            int upStyle = (sel == 9) ? 0 : ((selTier < maxTierSlot) ? 1 : 0);
            bool hasRing = HasAnyEligibleBagRing(sel);
            ZeusUI.DrawDragonBtn(g, rx, by, 104, 22, upStyle, upLbl);
            ZeusUI.DrawDragonBtn(g, rx + 108, by, 104, 22, hasRing ? 2 : 0, "CHỌN VÒNG");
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
                if (pickerOpen)
                {
                    pickerOpen = false;
                    return;
                }
                GameScr.gI().switchToMe();
                return;
            }

            if (pickerOpen)
            {
                int gxP = px + 36, gyP = py + 45;
                int cardW = 118, cardH = 73, gapXP = 6, gapYP = 6;
                for (int t = 1; t <= 6; t++)
                {
                    int idxT = t - 1;
                    int col = idxT % 3;
                    int row = idxT / 3;
                    int cxP = gxP + col * (cardW + gapXP);
                    int cyP = gyP + row * (cardH + gapYP);
                    if (GameCanvas.isPointerHoldIn(cxP, cyP, cardW, cardH))
                    {
                        pickerTier = t;
                        GameCanvas.clearAllPointerEvent();
                        return;
                    }
                }
                int byP = py + 201;
                if (GameCanvas.isPointerHoldIn(px + 36, byP, 90, 22))
                {
                    pickerOpen = false;
                    GameCanvas.clearAllPointerEvent();
                    return;
                }
                if (GameCanvas.isPointerHoldIn(px + 132, byP, 132, 22))
                {
                    sendAction(2, (sbyte)sel);
                    GameCanvas.clearAllPointerEvent();
                    return;
                }
                if (GameCanvas.isPointerHoldIn(px + 270, byP, 132, 22))
                {
                    if (CanAbsorbTier(sel, pickerTier))
                    {
                        sendAbsorb((sbyte)sel, (sbyte)pickerTier);
                        pickerOpen = false;
                    }
                    GameCanvas.clearAllPointerEvent();
                    return;
                }
                return;
            }

            int gx = px + 36, gy = py + 45;
            int cw = 48, ch = 42, gapX = 3, gapY = 3;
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
            if (GameCanvas.isPointerHoldIn(gx, y10, tbw, 25))
            {
                sel = 9;
                scrollY = 0;
                GameCanvas.clearAllPointerEvent();
                return;
            }

            int tby = y10 + 27;
            int wToggle = 86;
            int wVh = tbw - wToggle - 4;
            if (GameCanvas.isPointerHoldIn(gx, tby, wToggle, 22))
            {
                sendAction(1, 0);
                GameCanvas.clearAllPointerEvent();
                return;
            }
            if (GameCanvas.isPointerHoldIn(gx + wToggle + 4, tby, wVh, 22))
            {
                GameCanvas.clearAllPointerEvent();
                ZeusVoHonScr.open();
                return;
            }

            int rx = px + 190, ry = py + 45, rw = 212, rh = 152;
            if (GameCanvas.isPointerHoldIn(rx + rw - 24, ry + 62, 22, 22))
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

            int by = py + 201;
            if (GameCanvas.isPointerHoldIn(rx, by, 104, 22))
            {
                sendAction(2, (sbyte)sel);
                GameCanvas.clearAllPointerEvent();
                return;
            }
            if (GameCanvas.isPointerHoldIn(rx + 108, by, 104, 22))
            {
                pickerTier = FindDefaultPickerTier(sel);
                pickerOpen = true;
                GameCanvas.clearAllPointerEvent();
                return;
            }
        }
    }
}

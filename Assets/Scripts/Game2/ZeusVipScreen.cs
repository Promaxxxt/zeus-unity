using System;
using System.Collections.Generic;

namespace Game2
{
    public class ZeusVipScr : mScreen
    {
        public class VipRewardItem
        {
            public int itemId;
            public short iconId;
            public int qty;
            public string name;
        }

        private static ZeusVipScr _instance;
        public static ZeusVipScr gI()
        {
            if (_instance == null) _instance = new ZeusVipScr();
            return _instance;
        }

        private static Image bgVip, btnClaim, btnLocked, btnCheckin, btnArrow;
        private static bool loaded;

        private static void LoadAssets()
        {
            if (loaded) return;
            loaded = true;
            ZeusUI.Load();
            bgVip = GameCanvas.loadImage("/ZeusUI/vip_bg.png");
            btnClaim = GameCanvas.loadImage("/ZeusUI/btn_vip_claim.png");
            btnLocked = GameCanvas.loadImage("/ZeusUI/btn_vip_locked.png");
            btnCheckin = GameCanvas.loadImage("/ZeusUI/btn_vip_checkin.png");
            btnArrow = GameCanvas.loadImage("/ZeusUI/btn_vip_arrow.png");
        }

        private int vipLevel = 0;
        private int vipPoints = 0;
        private int nextThreshold = 100;
        private int viewLevel = 1;
        private bool claimedView = false;
        private bool checkedToday = false;
        private int loginStreak = 0;
        private int nextDailyPts = 1;
        private string toastText = "";
        private long toastUntilMs = 0;
        private List<string> privLines = new List<string>();
        private List<VipRewardItem> rewardItems = new List<VipRewardItem>();
        private int selectedItemIdx = -1;

        public static void open()
        {
            LoadAssets();
            sendAction(0, 0);
            gI().switchToMe();
        }

        private static void sendAction(sbyte sub, sbyte lv)
        {
            Message m = null;
            try
            {
                m = new Message((sbyte)116);
                m.writer().writeByte(sub);
                m.writer().writeByte(lv);
                Session_ME.gI().sendMessage(m);
            }
            catch (Exception) { }
            finally { if (m != null) m.cleanup(); }
        }

        public static void handleMessage(Message msg)
        {
            try
            {
                LoadAssets();
                ZeusVipScr s = gI();
                sbyte sub = msg.reader().readByte();
                if (sub == 0)
                {
                    s.vipLevel = msg.reader().readByte();
                    s.vipPoints = msg.reader().readInt();
                    s.nextThreshold = msg.reader().readInt();
                    s.viewLevel = msg.reader().readByte();
                    s.claimedView = msg.reader().readBoolean();
                    s.checkedToday = msg.reader().readBoolean();
                    s.loginStreak = msg.reader().readInt();
                    s.nextDailyPts = msg.reader().readByte();
                    string toast = msg.reader().readUTF();
                    if (!string.IsNullOrEmpty(toast))
                    {
                        s.toastText = toast;
                        s.toastUntilMs = mSystem.currentTimeMillis() + 3500;
                    }

                    s.privLines.Clear();
                    int pCnt = msg.reader().readByte();
                    for (int i = 0; i < pCnt; i++) s.privLines.Add(msg.reader().readUTF());

                    s.rewardItems.Clear();
                    int rCnt = msg.reader().readByte();
                    for (int i = 0; i < rCnt; i++)
                    {
                        VipRewardItem ri = new VipRewardItem();
                        ri.itemId = msg.reader().readShort();
                        ri.iconId = msg.reader().readShort();
                        ri.qty = msg.reader().readInt();
                        ri.name = msg.reader().readUTF();
                        s.rewardItems.Add(ri);
                    }
                    s.selectedItemIdx = -1;
                    if (GameCanvas.currentScreen != s) s.switchToMe();
                }
            }
            catch (Exception) { }
        }

        public override void update()
        {
            GameScr.gI().update();
        }

        public override void paint(mGraphics g)
        {
            GameScr.gI().paint(g);
            int pw = 360, ph = 202;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;

            ZeusUI.DrawPanelBg(g, bgVip, px, py, pw, ph);

            // ===== TOP BAR (py+48 .. py+72) =====
            // Top-Left Slot: Current VIP Level + Points
            mFont.tahoma_7b_yellow.drawString(g, "VIP " + vipLevel, px + 78, py + 51, mFont.CENTER);
            mFont.tahoma_7_white.drawString(g, NinjaUtil.getMoneys(vipPoints) + " điểm", px + 78, py + 62, mFont.CENTER);

            // Top-Center Progress Bar
            int pbX = px + 122;
            int pbY = py + 55;
            int pbW = 128;
            int pbH = 8;
            float pct = (nextThreshold > 0) ? System.Math.Min(1f, (float)vipPoints / nextThreshold) : 1f;
            g.setColor(0x0D1B2A);
            g.fillRect(pbX, pbY, pbW, pbH);
            g.setColor(0xF1C40F);
            g.fillRect(pbX + 1, pbY + 1, (int)((pbW - 2) * pct), pbH - 2);
            string progTxt = (vipLevel >= 20)
                ? "VIP TỐI ĐA (20/20)"
                : (NinjaUtil.getMoneys(vipPoints) + " / " + NinjaUtil.getMoneys(nextThreshold));
            mFont.tahoma_7_white.drawString(g, progTxt, pbX + pbW / 2, pbY + 10, mFont.CENTER);

            // Top-Right Slot: Daily Check-in Button (VIP 5+)
            int ciX = px + 260;
            int ciY = py + 52;
            string ciLabel = (vipLevel < 5) ? "TỪ VIP 5" : (checkedToday ? "ĐÃ NHẬN" : ("+" + nextDailyPts + "đ VIP"));
            Image ciImg = (vipLevel >= 5 && !checkedToday) ? btnCheckin : btnLocked;
            ZeusUI.DrawBtn(g, ciImg, ciX, ciY, 56, 16, ciLabel);

            // ===== LEFT PANEL: 5 PRIVILEGE ROWS + LEVEL BROWSER =====
            // Level switcher header right above the 5 rows
            ZeusUI.DrawBtn(g, btnArrow, px + 52, py + 76, 18, 15, "<");
            mFont.tahoma_7b_yellow.drawString(g, "QUYỀN LỢI VIP " + viewLevel, px + 114, py + 79, mFont.CENTER);
            ZeusUI.DrawBtn(g, btnArrow, px + 158, py + 76, 18, 15, ">");

            int rowX = px + 68;
            int rowY0 = py + 95;
            for (int i = 0; i < privLines.Count && i < 5; i++)
            {
                string line = privLines[i];
                if (line.Length > 26) line = line.Substring(0, 26) + "..";
                mFont.tahoma_7_white.drawString(g, line, rowX, rowY0 + i * 17, mFont.LEFT);
            }

            // ===== RIGHT PANEL: 3x3 NEON GLOWING GIFT GRID + CLAIM BUTTON =====
            int gx0 = px + 196;
            int gy0 = py + 83;
            int cellW = 36;
            int cellH = 24;
            int cellStepX = 39;
            int cellStepY = 26;

            for (int i = 0; i < 9; i++)
            {
                int col = i % 3;
                int row = i / 3;
                int bx = gx0 + col * cellStepX;
                int by = gy0 + row * cellStepY;
                bool hasItem = (i < rewardItems.Count);
                bool isSel = (selectedItemIdx == i);

                // Khung kính tối + viền sáng Neon Huyền Ngọc / Vàng Rồng gọn gàng
                g.setColor(isSel ? 0x7A540E : (hasItem ? 0x0B5E52 : 0x1A242B));
                g.drawRect(bx - 1, by - 1, cellW + 1, cellH + 1);
                g.setColor(isSel ? 0x3A2408 : (hasItem ? 0x0B2B29 : 0x111A22));
                g.fillRect(bx + 1, by + 1, cellW - 2, cellH - 2);
                if (hasItem)
                {
                    g.setColor(isSel ? 0x613D0E : 0x164E49);
                    g.fillRect(bx + 2, by + 2, cellW - 4, cellH / 2 - 2);
                }
                g.setColor(isSel ? 0xFFD84D : (hasItem ? 0x2AF5C8 : 0x3B4D59));
                g.drawRect(bx, by, cellW - 1, cellH - 1);
                if (hasItem)
                {
                    g.setColor(0xF5D06B);
                    g.fillRect(bx, by, 2, 2);
                    g.fillRect(bx + cellW - 2, by, 2, 2);
                    g.fillRect(bx, by + cellH - 2, 2, 2);
                    g.fillRect(bx + cellW - 2, by + cellH - 2, 2, 2);

                    VipRewardItem ri = rewardItems[i];
                    // Clip gọn trong ô để icon không bao giờ chìa ra ngoài viền!
                    g.setClip(bx + 2, by + 2, cellW - 4, cellH - 4);
                    int icx = bx + cellW / 2 - 2;
                    int icy = by + cellH / 2;
                    if (ri.iconId > 0)
                        SmallImage.drawSmallImage(g, ri.iconId, icx, icy, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                    g.setClip(0, 0, GameCanvas.w, GameCanvas.h);

                    string qStr = ri.qty >= 1000 ? ((ri.qty / 1000) + "k") : ("x" + ri.qty);
                    mFont.tahoma_7b_dark.drawString(g, qStr, bx + cellW - 2, by + cellH - 9, mFont.RIGHT);
                    mFont.tahoma_7_yellow.drawString(g, qStr, bx + cellW - 3, by + cellH - 10, mFont.RIGHT);
                }
            }

            // Bottom Claim Button (px+214, py+166)
            bool canClaim = (vipLevel >= viewLevel) && !claimedView;
            string claimLbl = claimedView ? "ĐÃ NHẬN" : (vipLevel >= viewLevel ? ("NHẬN VIP " + viewLevel) : ("CHƯA ĐẠT"));
            ZeusUI.DrawBtn(g, canClaim ? btnClaim : btnLocked, px + 214, py + 165, 76, 17, claimLbl);

            // Item tooltip or Toast feedback banner at very bottom
            if (mSystem.currentTimeMillis() < toastUntilMs && !string.IsNullOrEmpty(toastText))
            {
                g.setColor(0x111A28);
                g.fillRect(px + 42, py + 185, pw - 84, 13);
                g.setColor(0xF1C40F);
                g.drawRect(px + 42, py + 185, pw - 84, 13);
                mFont.tahoma_7b_yellow.drawString(g, toastText, px + pw / 2, py + 186, mFont.CENTER);
            }
            else if (selectedItemIdx >= 0 && selectedItemIdx < rewardItems.Count)
            {
                VipRewardItem sel = rewardItems[selectedItemIdx];
                g.setColor(0x111A28);
                g.fillRect(px + 42, py + 185, pw - 84, 13);
                g.setColor(0x00E5FF);
                g.drawRect(px + 42, py + 185, pw - 84, 13);
                mFont.tahoma_7_white.drawString(g, sel.name + " x" + NinjaUtil.getMoneys(sel.qty), px + pw / 2, py + 186, mFont.CENTER);
            }
        }

        public override void updateKey()
        {
            if (!GameCanvas.isPointerJustRelease) return;

            int pw = 360, ph = 202;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;

            // Close button
            if (GameCanvas.isPointerHoldIn(px + pw - 26, py, 28, 28))
            {
                GameCanvas.isPointerJustRelease = false;
                GameScr.gI().switchToMe();
                return;
            }

            // Daily Check-in button
            if (GameCanvas.isPointerHoldIn(px + 260, py + 52, 58, 18))
            {
                GameCanvas.isPointerJustRelease = false;
                sendAction(2, (sbyte)viewLevel);
                return;
            }

            // Prev VIP Level (<)
            if (GameCanvas.isPointerHoldIn(px + 50, py + 74, 22, 19))
            {
                GameCanvas.isPointerJustRelease = false;
                int nextLv = (viewLevel > 1) ? (viewLevel - 1) : 20;
                sendAction(0, (sbyte)nextLv);
                return;
            }

            // Next VIP Level (>)
            if (GameCanvas.isPointerHoldIn(px + 156, py + 74, 22, 19))
            {
                GameCanvas.isPointerJustRelease = false;
                int nextLv = (viewLevel < 20) ? (viewLevel + 1) : 1;
                sendAction(0, (sbyte)nextLv);
                return;
            }

            // Tap on 3x3 reward slots for item tooltip
            int gx0 = px + 198, gy0 = py + 84;
            for (int i = 0; i < rewardItems.Count && i < 9; i++)
            {
                int col = i % 3;
                int row = i / 3;
                if (GameCanvas.isPointerHoldIn(gx0 + col * 39, gy0 + row * 26, 28, 24))
                {
                    GameCanvas.isPointerJustRelease = false;
                    selectedItemIdx = i;
                    return;
                }
            }

            // Claim VIP Gift button
            if (GameCanvas.isPointerHoldIn(px + 214, py + 165, 76, 19))
            {
                GameCanvas.isPointerJustRelease = false;
                sendAction(1, (sbyte)viewLevel);
                return;
            }
        }
    }
}

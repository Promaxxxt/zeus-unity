using System;
using System.Collections.Generic;

namespace Game1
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

        private static Image bgVip, btnClaim, btnLocked, btnCheckin, btnCheckinOff, btnArrow;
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
            btnCheckinOff = GameCanvas.loadImage("/ZeusUI/btn_vip_checkin_off.png");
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
            int pw = 440, ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;

            ZeusUI.DrawPanelBg(g, bgVip, px, py, pw, ph);

            // ===== TOP BAR CARD (px+42 .. px+398, py+60 .. py+92) =====
            ZeusUI.DrawHudBox(g, px + 42, py + 60, 356, 32, 0xD4AF37);
            mFont.tahoma_7b_yellow.drawString(g, "VIP " + vipLevel, px + 76, py + 64, mFont.CENTER);
            mFont.tahoma_7_white.drawString(g, NinjaUtil.getMoneys(vipPoints) + " điểm", px + 76, py + 77, mFont.CENTER);

            // Wide Progress Bar
            int pbX = px + 122;
            int pbY = py + 67;
            int pbW = 176;
            int pbH = 9;
            float pct = (nextThreshold > 0) ? System.Math.Min(1f, (float)vipPoints / nextThreshold) : 1f;
            g.setColor(0x091322); g.fillRect(pbX, pbY, pbW, pbH);
            g.setColor(0xF1C40F); g.fillRect(pbX + 1, pbY + 1, (int)((pbW - 2) * pct), pbH - 2);
            g.setColor(0x8E7330); g.drawRect(pbX, pbY, pbW, pbH);
            string progTxt = (vipLevel >= 20)
                ? "VIP TỐI ĐA (20/20)"
                : (NinjaUtil.getMoneys(vipPoints) + " / " + NinjaUtil.getMoneys(nextThreshold));
            mFont.tahoma_7_white.drawString(g, progTxt, pbX + pbW / 2, pbY + 11, mFont.CENTER);

            // Tall Check-in Button (86x20)
            string ciLabel = (vipLevel < 5) ? "ĐIỂM DANH" : (checkedToday ? "ĐÃ NHẬN" : ("+" + nextDailyPts + "đ VIP"));
            Image ciImg = (vipLevel >= 5 && !checkedToday) ? btnCheckin : btnCheckinOff;
            ZeusUI.DrawBtn(g, ciImg, px + 306, py + 66, 86, 20, ciLabel);

            // ===== LEFT PRIVILEGE CARD (px+42 .. px+232, py+97 .. py+220) =====
            ZeusUI.DrawHudBox(g, px + 42, py + 97, 190, 123, 0xD4AF37);
            ZeusUI.DrawBtn(g, btnArrow, px + 48, py + 102, 22, 18, "<");
            mFont.tahoma_7b_yellow.drawString(g, "QUYỀN LỢI VIP " + viewLevel, px + 137, py + 106, mFont.CENTER);
            ZeusUI.DrawBtn(g, btnArrow, px + 204, py + 102, 22, 18, ">");

            int rowX = px + 50;
            int rowY0 = py + 126;
            for (int i = 0; i < privLines.Count && i < 5; i++)
            {
                g.setColor(0x16243B);
                g.fillRect(rowX - 2, rowY0 + i * 18 - 2, 178, 15);
                g.setColor(0x3B5275);
                g.drawRect(rowX - 2, rowY0 + i * 18 - 2, 178, 15);
                mFont.tahoma_7_white.drawString(g, privLines[i], rowX + 3, rowY0 + i * 18, mFont.LEFT);
            }

            // ===== RIGHT GIFT SHOWCASE CARD (px+238 .. px+398, py+97 .. py+220) =====
            ZeusUI.DrawHudBox(g, px + 238, py + 97, 160, 123, 0xD4AF37);
            mFont.tahoma_7b_yellow.drawString(g, "QUÀ MỐC VIP " + viewLevel, px + 318, py + 101, mFont.CENTER);

            int gx0 = px + 252;
            int gy0 = py + 115;
            int cellW = 42, cellH = 24;
            int stepX = 46, stepY = 26;

            for (int i = 0; i < 9; i++)
            {
                int col = i % 3;
                int row = i / 3;
                int bx = gx0 + col * stepX;
                int by = gy0 + row * stepY;

                g.setColor(0x121E33); g.fillRect(bx, by, cellW, cellH);
                g.setColor(selectedItemIdx == i ? 0x00F0FF : 0xC99E32);
                g.drawRect(bx, by, cellW, cellH);

                if (i < rewardItems.Count)
                {
                    VipRewardItem ri = rewardItems[i];
                    if (ri.iconId > 0)
                        SmallImage.drawSmallImage(g, ri.iconId, bx + cellW / 2, by + 10, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                    else
                    {
                        g.setColor(0xF39C12); g.fillRect(bx + cellW / 2 - 5, by + 5, 10, 10);
                    }
                    string qStr = ri.qty >= 1000 ? ((ri.qty / 1000) + "k") : ("x" + ri.qty);
                    mFont.tahoma_7_white.drawString(g, qStr, bx + cellW - 2, by + 12, mFont.RIGHT);
                }
            }

            // Tall Claim Button (108x22)
            bool canClaim = (vipLevel >= viewLevel) && !claimedView;
            string claimLbl = claimedView ? "ĐÃ NHẬN" : (vipLevel >= viewLevel ? ("NHẬN VIP " + viewLevel) : "CHƯA ĐẠT");
            ZeusUI.DrawBtn(g, canClaim ? btnClaim : btnLocked, px + 264, py + 194, 108, 22, claimLbl);

            // Toast / Tooltip bar cleanly at bottom
            if (mSystem.currentTimeMillis() < toastUntilMs && !string.IsNullOrEmpty(toastText))
            {
                ZeusUI.DrawHudBox(g, px + 48, py + 225, pw - 96, 16, 0xF1C40F);
                mFont.tahoma_7b_yellow.drawString(g, toastText, px + pw / 2, py + 228, mFont.CENTER);
            }
            else if (selectedItemIdx >= 0 && selectedItemIdx < rewardItems.Count)
            {
                VipRewardItem sel = rewardItems[selectedItemIdx];
                ZeusUI.DrawHudBox(g, px + 48, py + 225, pw - 96, 16, 0x00E5FF);
                mFont.tahoma_7_white.drawString(g, sel.name + " x" + NinjaUtil.getMoneys(sel.qty), px + pw / 2, py + 228, mFont.CENTER);
            }
        }

        public override void updateKey()
        {
            if (!GameCanvas.isPointerJustRelease) return;

            int pw = 440, ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;

            if (GameCanvas.isPointerHoldIn(px + pw - 34, py + 4, 32, 32))
            {
                GameCanvas.isPointerJustRelease = false;
                GameScr.gI().switchToMe();
                return;
            }

            if (GameCanvas.isPointerHoldIn(px + 306, py + 66, 86, 22))
            {
                GameCanvas.isPointerJustRelease = false;
                sendAction(2, (sbyte)viewLevel);
                return;
            }

            if (GameCanvas.isPointerHoldIn(px + 48, py + 102, 24, 20))
            {
                GameCanvas.isPointerJustRelease = false;
                int nextLv = (viewLevel > 1) ? (viewLevel - 1) : 20;
                sendAction(0, (sbyte)nextLv);
                return;
            }

            if (GameCanvas.isPointerHoldIn(px + 204, py + 102, 24, 20))
            {
                GameCanvas.isPointerJustRelease = false;
                int nextLv = (viewLevel < 20) ? (viewLevel + 1) : 1;
                sendAction(0, (sbyte)nextLv);
                return;
            }

            int gx0 = px + 252, gy0 = py + 115;
            for (int i = 0; i < rewardItems.Count && i < 9; i++)
            {
                int col = i % 3, row = i / 3;
                if (GameCanvas.isPointerHoldIn(gx0 + col * 46, gy0 + row * 26, 42, 24))
                {
                    GameCanvas.isPointerJustRelease = false;
                    selectedItemIdx = i;
                    return;
                }
            }

            if (GameCanvas.isPointerHoldIn(px + 264, py + 194, 108, 24))
            {
                GameCanvas.isPointerJustRelease = false;
                sendAction(1, (sbyte)viewLevel);
                return;
            }
        }
    }
}

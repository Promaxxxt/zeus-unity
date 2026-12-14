using System;
using System.Collections.Generic;

namespace Game3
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
        private int animTick = 0;

        public static void open()
        {
            NatsText.Request();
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

        private void getFrameBounds(out int px, out int py, out int pw, out int ph,
                                    out int ix, out int iy, out int iw, out int ih)
        {
            pw = (bgVip != null && mGraphics.getImageWidth(bgVip) > 200) ? mGraphics.getImageWidth(bgVip) : 440;
            ph = (bgVip != null && mGraphics.getImageHeight(bgVip) > 150) ? mGraphics.getImageHeight(bgVip) : 248;
            px = (GameCanvas.w - pw) / 2;
            py = (GameCanvas.h - ph) / 2;
            int padL = System.Math.Max(34, (int)(pw * 0.085));
            int padR = padL;
            int padT = System.Math.Max(58, (int)(ph * 0.245));
            int padB = System.Math.Max(22, (int)(ph * 0.095));
            ix = px + padL;
            iy = py + padT;
            iw = pw - padL - padR;
            ih = ph - padT - padB;
        }

        private static void DrawStyledBtn(mGraphics g, int x, int y, int w, int h,
            int fillTop, int fillBot, int borderCol, string label, bool shimmer, int tick)
        {
            g.setColor(0x090F1A);
            g.fillRect(x + 1, y + 1, w, h);
            g.setColor(fillBot);
            g.fillRect(x, y, w, h);
            g.setColor(fillTop);
            g.fillRect(x + 1, y + 1, w - 2, h / 2);
            if (shimmer && w > 24)
            {
                int sw = 18;
                int sx = x + ((tick * 3) % (w + sw)) - sw;
                g.setClip(x + 1, y + 1, w - 2, h - 2);
                g.setColor(0xFFF3B0);
                g.fillRect(sx, y + 1, sw / 2, h - 2);
                g.setClip(0, 0, GameCanvas.w, GameCanvas.h);
            }
            g.setColor(borderCol);
            g.drawRect(x, y, w - 1, h - 1);
            mFont.tahoma_7b_dark.drawString(g, label, x + w / 2 + 1, y + (h - 9) / 2 + 1, mFont.CENTER);
            mFont.tahoma_7b_white.drawString(g, label, x + w / 2, y + (h - 9) / 2, mFont.CENTER);
        }

        public override void update()
        {
            animTick++;
            GameScr.gI().update();
        }

        public override void paint(mGraphics g)
        {
            GameScr.gI().paint(g);

            int px, py, pw, ph, ix, iy, iw, ih;
            getFrameBounds(out px, out py, out pw, out ph, out ix, out iy, out iw, out ih);

            // Lam toi nen sau nhe de noi bat khung VIP
            g.setColor(0x000000);
            if (bgVip != null)
            {
                g.drawImage(bgVip, px, py);
            }
            else
            {
                g.setColor(0x0E1626);
                g.fillRect(px, py, pw, ph);
                g.setColor(0xF1C40F);
                g.drawRect(px, py, pw - 1, ph - 1);
            }

            // Nut dong X gon goc tren phai
            int closeX = px + pw - 34;
            int closeY = py + 14;
            DrawStyledBtn(g, closeX, closeY, 20, 20, 0xDC2626, 0x7F1D1D, 0xFDE047, "X", false, animTick);

            // ===== HEADER BAR (Hoang Gia Hac Kim - Do Ruou) =====
            int hdrH = 32;
            g.setColor(0x1A0C12);
            g.fillRect(ix, iy, iw, hdrH);
            g.setColor(0x2A121C);
            g.fillRect(ix + 1, iy + 1, iw - 2, hdrH / 2 - 1);
            g.setColor(0xB8862D);
            g.drawRect(ix, iy, iw - 1, hdrH - 1);
            g.setColor(0xFDE047);
            g.fillRect(ix, iy, 2, 2);
            g.fillRect(ix + iw - 2, iy, 2, 2);
            g.fillRect(ix, iy + hdrH - 2, 2, 2);
            g.fillRect(ix + iw - 2, iy + hdrH - 2, 2, 2);

            // Huy hieu VIP ben trai (do ruou vien kep vang kim)
            int badgeW = 78;
            int pulseBorder = ((animTick / 8) % 2 == 0) ? 0xFFE066 : 0xC8962E;
            g.setColor(0x3B0D16);
            g.fillRect(ix + 4, iy + 3, badgeW, hdrH - 6);
            g.setColor(0x5C1524);
            g.fillRect(ix + 5, iy + 4, badgeW - 2, (hdrH - 8) / 2);
            g.setColor(pulseBorder);
            g.drawRect(ix + 4, iy + 3, badgeW - 1, hdrH - 7);
            g.setColor(0x78501A);
            g.drawRect(ix + 5, iy + 4, badgeW - 3, hdrH - 9);
            mFont.tahoma_7b_yellow.drawString(g, NatsText.Get("vip.ui.1") + vipLevel, ix + 4 + badgeW / 2, iy + 5, mFont.CENTER);
            mFont.tahoma_7_white.drawString(g, NinjaUtil.getMoneys(vipPoints) + "đ", ix + 4 + badgeW / 2, iy + 16, mFont.CENTER);

            // Nut Diem danh ben phai header
            int ciW = 78;
            int ciH = 22;
            int ciX = ix + iw - ciW - 5;
            int ciY = iy + (hdrH - ciH) / 2;
            bool canCheckin = (vipLevel >= 5 && !checkedToday);
            string ciLabel = (vipLevel < 5) ? NatsText.Get("vip.ui.2") : (checkedToday ? NatsText.Get("vip.ui.3") : (NatsText.Get("vip.ui.4") + nextDailyPts));
            DrawStyledBtn(g, ciX, ciY, ciW, ciH,
                canCheckin ? 0x16A34A : 0x3B282C,
                canCheckin ? 0x14532D : 0x241418,
                canCheckin ? 0xFDE047 : 0x8C6B4A,
                ciLabel, canCheckin, animTick);

            // Thanh tien trinh VIP o giua header
            int pbX = ix + badgeW + 12;
            int pbW = ciX - pbX - 10;
            int pbY = iy + 6;
            int pbH = 10;
            float pct = (nextThreshold > 0) ? System.Math.Min(1f, (float)vipPoints / nextThreshold) : 1f;
            int fillW = System.Math.Max(0, (int)((pbW - 2) * pct));
            g.setColor(0x0D0609);
            g.fillRect(pbX, pbY, pbW, pbH);
            if (fillW > 0)
            {
                g.setColor(0xD97706);
                g.fillRect(pbX + 1, pbY + 1, fillW, pbH - 2);
                g.setColor(0xFDE047);
                g.fillRect(pbX + 1, pbY + 1, fillW, (pbH - 2) / 2);
                if (fillW > 14)
                {
                    int shX = pbX + 1 + ((animTick * 2) % fillW);
                    g.setClip(pbX + 1, pbY + 1, fillW, pbH - 2);
                    g.setColor(0xFFFBEB);
                    g.fillRect(shX, pbY + 1, 8, pbH - 2);
                    g.setClip(0, 0, GameCanvas.w, GameCanvas.h);
                }
            }
            g.setColor(0xEAB308);
            g.drawRect(pbX, pbY, pbW - 1, pbH - 1);
            string progTxt = (vipLevel >= 20)
                ? NatsText.Get("vip.ui.5")
                : (NinjaUtil.getMoneys(vipPoints) + " / " + NinjaUtil.getMoneys(nextThreshold) + NatsText.Get("vip.ui.6"));
            mFont.tahoma_7_yellow.drawString(g, progTxt, pbX + pbW / 2, pbY + pbH + 2, mFont.CENTER);

            // ===== MAIN 2-CARD BODY (iy + 36 .. iy + ih - 17) =====
            int bodyY = iy + hdrH + 4;
            int bodyH = ih - hdrH - 21;
            int gap = 6;
            int leftW = (int)(iw * 0.56);
            int rightW = iw - leftW - gap;
            int leftX = ix;
            int rightX = ix + leftW + gap;

            // --- LEFT CARD: QUYEN LOI VIP ---
            g.setColor(0x160B10);
            g.fillRect(leftX, bodyY, leftW, bodyH);
            g.setColor(0x9A7228);
            g.drawRect(leftX, bodyY, leftW - 1, bodyH - 1);

            // Header chon cap VIP (do ruou vang ke chi vang)
            g.setColor(0x45111C);
            g.fillRect(leftX + 1, bodyY + 1, leftW - 2, 19);
            g.setColor(0x5E1826);
            g.fillRect(leftX + 1, bodyY + 1, leftW - 2, 9);
            g.setColor(0xC8962E);
            g.fillRect(leftX + 1, bodyY + 20, leftW - 2, 1);
            DrawStyledBtn(g, leftX + 4, bodyY + 3, 20, 15, 0xF59E0B, 0xB45309, 0xFEF08A, "<", false, animTick);
            mFont.tahoma_7b_yellow.drawString(g, NatsText.Get("vip.ui.7") + viewLevel, leftX + leftW / 2, bodyY + 5, mFont.CENTER);
            DrawStyledBtn(g, leftX + leftW - 24, bodyY + 3, 20, 15, 0xF59E0B, 0xB45309, 0xFEF08A, ">", false, animTick);

            // Khung showcase danh hieu dong VIP 1..20 (sach dep, khong trung chu)
            int prevY = bodyY + 23;
            int prevH = 34;
            int prevX = leftX + 4;
            int prevW = leftW - 8;
            g.setColor(0x0B0508);
            g.fillRect(prevX, prevY, prevW, prevH);
            g.setColor(0x1E0D15);
            g.fillRect(prevX + 6, prevY + 4, prevW - 12, prevH - 8);
            g.setColor(0xD4AF37);
            g.drawRect(prevX, prevY, prevW - 1, prevH - 1);
            g.setColor(0x5A3F14);
            g.drawRect(prevX + 1, prevY + 1, prevW - 3, prevH - 3);
            g.setColor(0xFEF08A);
            g.fillRect(prevX, prevY, 2, 2);
            g.fillRect(prevX + prevW - 2, prevY, 2, 2);
            g.fillRect(prevX, prevY + prevH - 2, 2, 2);
            g.fillRect(prevX + prevW - 2, prevY + prevH - 2, 2, 2);
            if (viewLevel >= 1 && viewLevel <= 20)
            {
                ZeusTitleVfx.DrawTitlePreview(g, "dh_v" + viewLevel, prevX + prevW / 2, prevY + prevH / 2, prevW - 6, prevH - 4);
            }

            // 5 dong quyen loi (co nen soc nhe + chan tran day 100%)
            int rowY0 = prevY + prevH + 3;
            int availRowsH = (bodyY + bodyH - 3) - rowY0;
            int rowStep = System.Math.Max(10, availRowsH / 5);
            int maxTextW = leftW - 18;
            g.setClip(leftX + 1, rowY0 - 1, leftW - 2, (bodyY + bodyH - 2) - (rowY0 - 1));
            for (int i = 0; i < privLines.Count && i < 5; i++)
            {
                int ry = rowY0 + i * rowStep;
                if (i % 2 == 1)
                {
                    g.setColor(0x211018);
                    g.fillRect(leftX + 3, ry - 1, leftW - 6, rowStep);
                }
                g.setColor(0xFACC15);
                g.fillRect(leftX + 6, ry + 3, 3, 3);
                string line = privLines[i];
                while (line.Length > 10 && mFont.tahoma_7_white.getWidth(line) > maxTextW)
                {
                    line = line.Substring(0, line.Length - 1);
                }
                if (line.Length < privLines[i].Length && line.Length > 2)
                {
                    line = line.Substring(0, line.Length - 2) + "..";
                }
                mFont.tahoma_7_white.drawString(g, line, leftX + 13, ry, mFont.LEFT);
            }
            g.setClip(0, 0, GameCanvas.w, GameCanvas.h);

            // --- RIGHT CARD: QUA MOC VIP + NUT NHAN ---
            g.setColor(0x160B10);
            g.fillRect(rightX, bodyY, rightW, bodyH);
            g.setColor(0x9A7228);
            g.drawRect(rightX, bodyY, rightW - 1, bodyH - 1);

            g.setColor(0x45111C);
            g.fillRect(rightX + 1, bodyY + 1, rightW - 2, 19);
            g.setColor(0x5E1826);
            g.fillRect(rightX + 1, bodyY + 1, rightW - 2, 9);
            g.setColor(0xC8962E);
            g.fillRect(rightX + 1, bodyY + 20, rightW - 2, 1);
            mFont.tahoma_7b_yellow.drawString(g, NatsText.Get("vip.ui.8") + viewLevel, rightX + rightW / 2, bodyY + 5, mFont.CENTER);

            int rows = (rewardItems.Count > 6) ? 3 : 2;
            int cols = 3;
            int cellW = System.Math.Min(42, (rightW - 20) / cols);
            int btnAreaH = 24;
            int gridAvailH = bodyH - 24 - btnAreaH;
            int cellH = System.Math.Min(30, System.Math.Max(22, (gridAvailH - (rows - 1) * 4) / rows));
            int stepX = cellW + 4;
            int stepY = cellH + 4;
            int gridW = cols * cellW + (cols - 1) * 4;
            int gridH = rows * cellH + (rows - 1) * 4;
            int gx0 = rightX + (rightW - gridW) / 2;
            int gy0 = bodyY + 23 + System.Math.Max(0, (gridAvailH - gridH) / 2);

            int totalSlots = rows * cols;
            for (int i = 0; i < totalSlots; i++)
            {
                int col = i % cols;
                int row = i / cols;
                int bx = gx0 + col * stepX;
                int by = gy0 + row * stepY;
                bool hasItem = (i < rewardItems.Count);
                bool isSel = (selectedItemIdx == i);

                g.setColor(isSel ? 0x4A2908 : (hasItem ? 0x24131B : 0x11080C));
                g.fillRect(bx, by, cellW, cellH);
                if (hasItem)
                {
                    g.setColor(isSel ? 0x71410F : 0x381D29);
                    g.fillRect(bx + 1, by + 1, cellW - 2, cellH / 2);
                }
                g.setColor(isSel ? 0xFFE066 : (hasItem ? 0xD4AF37 : 0x3E262B));
                g.drawRect(bx, by, cellW - 1, cellH - 1);

                if (hasItem)
                {
                    g.setColor(0xFEF08A);
                    g.fillRect(bx, by, 2, 2);
                    g.fillRect(bx + cellW - 2, by, 2, 2);
                    g.fillRect(bx, by + cellH - 2, 2, 2);
                    g.fillRect(bx + cellW - 2, by + cellH - 2, 2, 2);

                    VipRewardItem ri = rewardItems[i];
                    g.setClip(bx + 2, by + 2, cellW - 4, cellH - 4);
                    if (ri.iconId > 0)
                        SmallImage.drawSmallImage(g, ri.iconId, bx + cellW / 2, by + cellH / 2 - 1, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                    g.setClip(0, 0, GameCanvas.w, GameCanvas.h);

                    string qStr = ri.qty >= 1000 ? ((ri.qty / 1000) + "k") : ("x" + ri.qty);
                    mFont.tahoma_7b_dark.drawString(g, qStr, bx + cellW - 2, by + cellH - 9, mFont.RIGHT);
                    mFont.tahoma_7_yellow.drawString(g, qStr, bx + cellW - 3, by + cellH - 10, mFont.RIGHT);
                }
            }

            // Nut NHAN QUA VIP can day card phai
            int clW = rightW - 16;
            int clH = 18;
            int clX = rightX + 8;
            int clY = bodyY + bodyH - clH - 4;
            bool canClaim = (vipLevel >= viewLevel) && !claimedView;
            string claimLbl = claimedView ? NatsText.Get("vip.ui.9") : (vipLevel >= viewLevel ? (NatsText.Get("vip.ui.10") + viewLevel) : (NatsText.Get("vip.ui.11") + viewLevel));
            DrawStyledBtn(g, clX, clY, clW, clH,
                canClaim ? 0xF59E0B : 0x3B282C,
                canClaim ? 0xB45309 : 0x241418,
                canClaim ? 0xFEF08A : 0x8C6B4A,
                claimLbl, canClaim, animTick);

            // ===== BOTTOM TOOLTIP / TOAST BAR (khung rieng sach dep) =====
            int barY = iy + ih - 14;
            g.setColor(0x13090E);
            g.fillRect(ix, barY, iw, 14);
            if (mSystem.currentTimeMillis() < toastUntilMs && !string.IsNullOrEmpty(toastText))
            {
                g.setColor(0xFACC15);
                g.drawRect(ix, barY, iw - 1, 13);
                mFont.tahoma_7b_yellow.drawString(g, toastText, ix + iw / 2, barY + 2, mFont.CENTER);
            }
            else if (selectedItemIdx >= 0 && selectedItemIdx < rewardItems.Count)
            {
                VipRewardItem sel = rewardItems[selectedItemIdx];
                g.setColor(0xF59E0B);
                g.drawRect(ix, barY, iw - 1, 13);
                mFont.tahoma_7_yellow.drawString(g, sel.name + NatsText.Get("vip.ui.12") + NinjaUtil.getMoneys(sel.qty), ix + iw / 2, barY + 2, mFont.CENTER);
            }
            else
            {
                g.setColor(0x7A5920);
                g.drawRect(ix, barY, iw - 1, 13);
                mFont.tahoma_7_white.drawString(g, NatsText.Get("vip.ui.13") + loginStreak + NatsText.Get("vip.ui.14"), ix + iw / 2, barY + 2, mFont.CENTER);
            }
        }

        public override void updateKey()
        {
            if (!ZeusUI.IsTap()) return;

            int px, py, pw, ph, ix, iy, iw, ih;
            getFrameBounds(out px, out py, out pw, out ph, out ix, out iy, out iw, out ih);

            // Nut dong X
            int closeX = px + pw - 34;
            int closeY = py + 14;
            if (GameCanvas.isPointerHoldIn(closeX - 4, closeY - 4, 28, 28))
            {
                GameCanvas.isPointerJustRelease = false;
                GameScr.gI().switchToMe();
                return;
            }

            // Nut Diem danh VIP
            int hdrH = 32;
            int ciW = 78, ciH = 22;
            int ciX = ix + iw - ciW - 5;
            int ciY = iy + (hdrH - ciH) / 2;
            if (GameCanvas.isPointerHoldIn(ciX - 2, ciY - 2, ciW + 4, ciH + 4))
            {
                GameCanvas.isPointerJustRelease = false;
                sendAction(2, (sbyte)viewLevel);
                return;
            }

            int bodyY = iy + hdrH + 5;
            int bodyH = ih - hdrH - 20;
            int gap = 6;
            int leftW = (int)(iw * 0.56);
            int rightW = iw - leftW - gap;
            int leftX = ix;
            int rightX = ix + leftW + gap;

            // Mui ten <
            if (GameCanvas.isPointerHoldIn(leftX + 2, bodyY + 1, 24, 20))
            {
                GameCanvas.isPointerJustRelease = false;
                int nextLv = (viewLevel > 1) ? (viewLevel - 1) : 20;
                sendAction(0, (sbyte)nextLv);
                return;
            }

            // Mui ten >
            if (GameCanvas.isPointerHoldIn(leftX + leftW - 26, bodyY + 1, 24, 20))
            {
                GameCanvas.isPointerJustRelease = false;
                int nextLv = (viewLevel < 20) ? (viewLevel + 1) : 1;
                sendAction(0, (sbyte)nextLv);
                return;
            }

            // Cham o qua xem tooltip
            int rows = (rewardItems.Count > 6) ? 3 : 2;
            int cols = 3;
            int cellW = System.Math.Min(42, (rightW - 20) / cols);
            int btnAreaH = 24;
            int gridAvailH = bodyH - 22 - btnAreaH;
            int cellH = System.Math.Min(30, System.Math.Max(22, (gridAvailH - (rows - 1) * 4) / rows));
            int stepX = cellW + 4;
            int stepY = cellH + 4;
            int gridW = cols * cellW + (cols - 1) * 4;
            int gridH = rows * cellH + (rows - 1) * 4;
            int gx0 = rightX + (rightW - gridW) / 2;
            int gy0 = bodyY + 21 + System.Math.Max(0, (gridAvailH - gridH) / 2);

            for (int i = 0; i < rewardItems.Count && i < rows * cols; i++)
            {
                int col = i % cols;
                int row = i / cols;
                if (GameCanvas.isPointerHoldIn(gx0 + col * stepX, gy0 + row * stepY, cellW, cellH))
                {
                    GameCanvas.isPointerJustRelease = false;
                    selectedItemIdx = i;
                    return;
                }
            }

            // Nut NHAN QUA VIP
            int clW = rightW - 16;
            int clH = 18;
            int clX = rightX + 8;
            int clY = bodyY + bodyH - clH - 4;
            if (GameCanvas.isPointerHoldIn(clX - 2, clY - 2, clW + 4, clH + 4))
            {
                GameCanvas.isPointerJustRelease = false;
                sendAction(1, (sbyte)viewLevel);
                return;
            }
        }
    }
}

using Game1.Assets.src.e;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Game1.BagVip
{
    public class TamBao : IActionListener
    {
        private Image bgDragonWheel;
        private Image bgSize;
        private Image bgItem;
        private Image imgX;
        private Image imgVip;

        public static MocTamBao[] Moc_TamBao;
        private static TamBao instance;
        public bool isShow = false;
        private Scroll scrollInfo;
        private Scroll scrollTab;
        private int X, Y, W, H;
        private Item itemDetails;
        private bool isItemInfo;
        private bool isKeyPicker;
        public static int idItemKey = 1787;
        public static int iconKey = 22446;
        public static int[] active_vip;

        // 3 loai Xu Tam Bao + mo ta qua rieng
        private static readonly int[] KEY_IDS = { 1787, 1790, 1791 };
        private static readonly int[] KEY_FALLBACK_ICONS = { 22446, 27142, 27143 };
        private static readonly string[] KEY_NAMES = { "Xu ZEUS", "Xu THẦN", "Xu MA" };
        private static readonly string[] KEY_DESC_1 = {
            "Phổ thông: Rương Sưu Tầm, Thỏi Vàng VIP,",
            "Thiên Thần: Độc quyền Đệ Dende + Ngọc Bội VIP,",
            "Ác Ma: Độc quyền Đệ Kami + Ngọc Bội VIP,"
        };
        private static readonly string[] KEY_DESC_2 = {
            "Thỏi Vàng, Hồng Ngọc, Xu Vàng & nguyên liệu.",
            "Tờ 500k, Rương Sưu Tầm, TV VIP (bỏ quà thường).",
            "Tờ 500k, Rương Sưu Tầm, TV VIP (bỏ quà thường)."
        };
        private int selectedKeyIndex = 0;

        public int currIndex = 0;
        public static int START;

        private bool isSpinning = false;
        private bool waitingServer = false;
        private int waitTicks = 0;
        private int pendingSpinCount = 0;
        private float wheelAngle = 0f;
        private int lastTickSlot = -1;
        private float spinStartAngle = 0f;
        private float spinTotalDelta = 0f;
        private int spinTick = 0;
        private int spinDuration = 24;
        private int winSlotIndex = -1;
        private int winFlashTicks = 0;
        private bool showX10Result = false;
        private int[] lastWinCounts = null;

        public static TamBao gI()
        {
            if (instance == null) instance = new TamBao();
            return instance;
        }

        public TamBao()
        {
            bgDragonWheel = GameCanvas.loadImage("/ZeusUI/zeus_vongquay_bg.png");
            bgSize = GameCanvas.loadImage("/tambao/bgtambao.png");
            bgItem = GameCanvas.loadImage("/tambao/bgItem.png");
            imgX = GameCanvas.loadImage("/tambao/imgclose.png");
            imgVip = GameCanvas.loadImage("/tambao/vip.png");

            W = 440;
            H = 248;
            X = (GameCanvas.w - W) / 2;
            Y = (GameCanvas.h - H) / 2;
            InitScrollTab();
        }

        private int GetKeyIconId(int keyIdx)
        {
            if (keyIdx < 0 || keyIdx >= KEY_IDS.Length) return iconKey;
            try
            {
                ItemTemplate tpl = ItemTemplates.get((short)KEY_IDS[keyIdx]);
                if (tpl != null && tpl.iconID > 0) return tpl.iconID;
            }
            catch { }
            return KEY_FALLBACK_ICONS[keyIdx];
        }

        private bool IsItemInSelectedKeyPool(int itemIdx)
        {
            if (selectedKeyIndex == 0) return itemIdx >= 4 && itemIdx <= 13;
            if (selectedKeyIndex == 1) return itemIdx == 0 || itemIdx == 2 || (itemIdx >= 3 && itemIdx <= 9);
            if (selectedKeyIndex == 2) return itemIdx == 0 || itemIdx == 1 || (itemIdx >= 3 && itemIdx <= 9);
            return true;
        }

        public void OnSpinResult(int[] counts)
        {
            if (counts == null || counts.Length == 0) return;
            lastWinCounts = new int[counts.Length];
            int totalHits = 0;
            int bestIdx = -1;
            for (int i = 0; i < counts.Length; i++)
            {
                lastWinCounts[i] = counts[i];
                if (counts[i] > 0)
                {
                    totalHits += counts[i];
                    if (bestIdx < 0) bestIdx = i; // Uu tien o hiem nhat (index nho nhat)
                }
            }
            if (bestIdx < 0) { isSpinning = waitingServer = false; return; }
            winSlotIndex = bestIdx;

            if (isShow && isSpinning)
            {
                int itemCount = (TamBao_ListItem.ListItemTamBao != null && TamBao_ListItem.ListItemTamBao.Length > 0)
                    ? System.Math.Min(14, TamBao_ListItem.ListItemTamBao.Length) : 14;
                float stepDeg = 360f / (float)itemCount;
                float targetMod = (360f - (bestIdx * stepDeg) % 360f) % 360f;
                float curMod = ((wheelAngle % 360f) + 360f) % 360f;
                float diff = (targetMod - curMod + 360f) % 360f;
                int extraTurns = (pendingSpinCount >= 10 || totalHits >= 10) ? 1 : 2;
                spinStartAngle = wheelAngle;
                spinTotalDelta = extraTurns * 360f + diff;
                spinTick = 0;
                spinDuration = (pendingSpinCount >= 10 || totalHits >= 10) ? 12 : 24;
                waitingServer = false;
                waitTicks = 0;
            }
        }

        public void update()
        {
            if (!isShow) return;

            if (isSpinning)
            {
                float prevAngle = wheelAngle;
                if (waitingServer)
                {
                    wheelAngle = (wheelAngle + 42f) % 360f;
                    ZeusSfx.PlayTick();
                    waitTicks++;
                    if (waitTicks > 90)
                    {
                        isSpinning = false;
                        waitingServer = false;
                        waitTicks = 0;
                    }
                }
                else
                {
                    spinTick++;
                    float u = (float)spinTick / (float)System.Math.Max(1, spinDuration);
                    if (u >= 1f)
                    {
                        wheelAngle = ((spinStartAngle + spinTotalDelta) % 360f + 360f) % 360f;
                        isSpinning = false;
                        winFlashTicks = (pendingSpinCount >= 10) ? 18 : 26;
                        if (winSlotIndex >= 0 && winSlotIndex <= 3) ZeusSfx.PlayJackpot();
                        else ZeusSfx.PlayWin();
                        if (pendingSpinCount >= 10 && lastWinCounts != null)
                        {
                            showX10Result = true;
                        }
                    }
                    else
                    {
                        float inv = 1f - u;
                        float ease = 1f - inv * inv * inv;
                        wheelAngle = ((spinStartAngle + spinTotalDelta * ease) % 360f + 360f) % 360f;
                        int curSlot = (int)(wheelAngle / (360f / 14f));
                        if (curSlot != lastTickSlot) { lastTickSlot = curSlot; ZeusSfx.PlayTick(); }
                    }
                }
            }
            else if (winFlashTicks > 0)
            {
                winFlashTicks--;
            }

            if (!isItemInfo && !isKeyPicker && !showX10Result)
            {
                updateScroll(scrollTab);
            }
            else if (isItemInfo)
            {
                updateScroll(scrollInfo);
            }
        }

        private void StartSpin(int count)
        {
            if (isSpinning) return;
            int curKeyId = KEY_IDS[selectedKeyIndex];
            if (GetItemQuantity(curKeyId) < count)
            {
                ZeusSfx.PlayError();
                GameScr.info1.addInfo("Không đủ " + KEY_NAMES[selectedKeyIndex] + " để quay x" + count + "!", 0);
                return;
            }
            isSpinning = true;
            waitingServer = true;
            waitTicks = 0;
            pendingSpinCount = count;
            winSlotIndex = -1;
            winFlashTicks = 0;
            showX10Result = false;
            lastWinCounts = null;
            ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent();
            Service.gI().QuayTamBao(count, curKeyId);
        }

        private void InitScrollInfo()
        {
            try
            {
                ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent();
                scrollInfo = new Scroll();
                scrollInfo.clear();
                if (itemDetails != null && itemDetails.itemOption != null)
                {
                    List<string> lines = BreakStringIntoLines(itemDetails.template.description, 150, mFont.tahoma_7_grey);
                    scrollInfo.setStyle(itemDetails.itemOption.Length + lines.Count + 2, 14,
                        X + 135, Y + 92, 170, 96, true, 1);
                }
            }
            catch (Exception e) { Debug.LogError(e.ToString()); }
        }

        private void InitScrollTab()
        {
            try
            {
                X = (GameCanvas.w - W) / 2;
                Y = (GameCanvas.h - H) / 2;
                int x_qua = X + 16;
                int y_qua = Y + 84;
                int w_qua = 100;
                int h_qua = 144;
                if (Moc_TamBao != null && Moc_TamBao.Length != 0)
                {
                    scrollTab = new Scroll();
                    scrollTab.setStyle(Moc_TamBao.Length, 29, x_qua, y_qua, w_qua, h_qua, true, 1);
                }
                ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent();
            }
            catch (Exception e) { Debug.LogError(e.ToString()); }
        }

        public void updateScroll(Scroll sc)
        {
            if (sc != null && sc.cmyLim > 0 && !GameCanvas.isPointerClick)
            {
                ScrollResult s = sc.updateKey();
                if (sc.cmy < 0 && !s.isDowning) sc.cmy -= sc.cmy / 2;
                else if (sc.cmy > sc.cmyLim && !s.isDowning) sc.cmy -= (sc.cmy - sc.cmyLim + 6) / 2;
                if (s.isDowning) GameCanvas.isPointerMove = false;
                GameCanvas.clearKeyHold();
            }
        }

        public void Paint(mGraphics g)
        {
            try
            {
                if (!isShow) return;
                if (bgDragonWheel == null) bgDragonWheel = GameCanvas.loadImage("/ZeusUI/zeus_vongquay_bg.png");

                X = (GameCanvas.w - W) / 2;
                Y = (GameCanvas.h - H) / 2;

                if (bgDragonWheel != null) g.drawImage(bgDragonWheel, X, Y, 0);
                else ZeusUI.DrawDragonFrame(g, false, X, Y, "VÒNG QUAY", "NRONATS");

                // Nut X dong
                if (GameCanvas.isPointerHoldIn(X + 394, Y + 8, 38, 34) && ZeusUI.IsTap())
                {
                    isItemInfo = false;
                    isKeyPicker = false;
                    showX10Result = false;
                    isShow = false;
                    isSpinning = false;
                    ZeusSfx.PlayClose(); GameCanvas.clearAllPointerEvent();
                    return;
                }

                // Diem tich luy
                long diemQuay = Char.myCharz().diem_quay;
                mFont.tahoma_7b_dark.drawString(g, "Điểm: " + NinjaUtil.getMoneys(diemQuay), X + 346, Y + 20, mFont.CENTER);

                // Cot trai: Thanh tien do + Moc thuong
                long nextTarget = 1000;
                if (Moc_TamBao != null && Moc_TamBao.Length > 0)
                {
                    nextTarget = Moc_TamBao[Moc_TamBao.Length - 1].max_count;
                    for (int m = 0; m < Moc_TamBao.Length; m++)
                    {
                        if (diemQuay < Moc_TamBao[m].max_count)
                        {
                            nextTarget = Moc_TamBao[m].max_count;
                            break;
                        }
                    }
                }
                if (nextTarget <= 0) nextTarget = 1000;
                int barX = X + 23, barY = Y + 71, barW = 87, barH = 9;
                double pct = System.Math.Min(1.0, (double)diemQuay / (double)nextTarget);
                int fillW = (int)System.Math.Round(barW * pct);
                if (fillW > 0)
                {
                    g.setColor(0x1E9E5A);
                    g.fillRect(barX, barY, fillW, barH);
                    g.setColor(0x52E08A);
                    g.fillRect(barX, barY + 1, fillW, 3);
                }
                mFont.tahoma_7_white.drawString(g, NinjaUtil.getMoneys(diemQuay) + "/" + NinjaUtil.getMoneys(nextTarget), barX + barW / 2, barY - 1, mFont.CENTER);

                int x_qua = X + 16;
                int y_qua = Y + 84;
                int w_qua = 100;
                int h_qua = 144;
                if (Moc_TamBao != null && Moc_TamBao.Length > 0)
                {
                    if (scrollTab == null) InitScrollTab();
                    g.setClip(x_qua, y_qua, w_qua, h_qua);
                    g.translate(0, -scrollTab.cmy);
                    for (int num = 0; num < Moc_TamBao.Length; num++)
                    {
                        MocTamBao itemMoc = Moc_TamBao[num];
                        int ry = y_qua + num * 29;
                        bool daNhan = (Char.myCharz().active_moc_quay != null && num < Char.myCharz().active_moc_quay.Length && Char.myCharz().active_moc_quay[num] != 0);
                        bool duDieuKien = (!daNhan && diemQuay >= itemMoc.max_count);

                        ZeusUI.DrawParchmentBox(g, x_qua, ry, w_qua - 2, 26);
                        if (duDieuKien)
                        {
                            g.setColor(0x1E825E);
                            g.drawRect(x_qua, ry, w_qua - 3, 25);
                        }
                        SmallImage.drawSmallImage(g, itemMoc.template.iconID, x_qua + 14, ry + 13, 0, mGraphics.VCENTER | mGraphics.HCENTER);

                        if (daNhan) mFont.tahoma_7_grey.drawString(g, "Đã nhận", x_qua + 62, ry + 8, mFont.CENTER);
                        else if (duDieuKien) ZeusUI.DrawDragonBtn(g, x_qua + 30, ry + 5, 64, 16, 2, "NHẬN NGAY");
                        else mFont.tahoma_7b_dark.drawString(g, NinjaUtil.getMoneys(itemMoc.max_count) + " Đ", x_qua + 62, ry + 8, mFont.CENTER);

                        if (!isItemInfo && !isKeyPicker && !isSpinning && !showX10Result && GameCanvas.isPointerHoldIn(x_qua, y_qua, w_qua, h_qua))
                        {
                            if (GameCanvas.isPointerHoldIn(x_qua, ry - scrollTab.cmy, 28, 26) && ZeusUI.IsTap())
                            {
                                itemDetails = itemMoc;
                                isItemInfo = true;
                                InitScrollInfo();
                                ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent();
                            }
                            else if (GameCanvas.isPointerHoldIn(x_qua + 28, ry - scrollTab.cmy, w_qua - 30, 26) && ZeusUI.IsTap())
                            {
                                Service.gI().NhanQuaTamBao(Moc_TamBao[num].id_moc);
                                ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent();
                            }
                        }
                    }
                    g.reset();
                }

                // Vong Quay Rong o giua (xoay ca dia ban quay + mui ten chi dung o 12 gio)
                int wcx = X + 220;
                int wcy = Y + 132;
                float radius = 61f;
                int itemCount = (TamBao_ListItem.ListItemTamBao != null) ? System.Math.Min(14, TamBao_ListItem.ListItemTamBao.Length) : 0;

                if (itemCount > 0)
                {
                    double stepDeg = 360.0 / itemCount;
                    float rOut = 74f;
                    float rIn = 44f;
                    int prevOx = 0, prevOy = 0, firstOx = 0, firstOy = 0;
                    int prevIx = 0, prevIy = 0, firstIx = 0, firstIy = 0;
                    for (int s = 0; s < itemCount; s++)
                    {
                        double bDeg = wheelAngle + (s - 0.5) * stepDeg - 90.0;
                        double bRad = bDeg * System.Math.PI / 180.0;
                        double cosB = System.Math.Cos(bRad);
                        double sinB = System.Math.Sin(bRad);
                        int ox = wcx + (int)System.Math.Round(rOut * cosB);
                        int oy = wcy + (int)System.Math.Round(rOut * sinB);
                        int ix0 = wcx + (int)System.Math.Round(rIn * cosB);
                        int iy0 = wcy + (int)System.Math.Round(rIn * sinB);

                        // Nan chia 14 mui xoay theo dia ban quay
                        g.setColor((s % 2 == 0) ? 0xD9A441 : 0x9E6B24);
                        g.drawLine(ix0, iy0, ox, oy);
                        if (s == 0)
                        {
                            firstOx = ox; firstOy = oy;
                            firstIx = ix0; firstIy = iy0;
                        }
                        else
                        {
                            g.setColor(0xF5C963);
                            g.drawLine(prevOx, prevOy, ox, oy);
                            g.setColor(0xA67328);
                            g.drawLine(prevIx, prevIy, ix0, iy0);
                        }
                        prevOx = ox; prevOy = oy;
                        prevIx = ix0; prevIy = iy0;
                    }
                    g.setColor(0xF5C963);
                    g.drawLine(prevOx, prevOy, firstOx, firstOy);
                    g.setColor(0xA67328);
                    g.drawLine(prevIx, prevIy, firstIx, firstIy);
                }

                for (int i = 0; i < itemCount; i++)
                {
                    Item currentItem = TamBao_ListItem.ListItemTamBao[i];
                    if (currentItem == null || currentItem.template == null) continue;
                    double deg = wheelAngle + i * (360.0 / itemCount) - 90.0;
                    double rad = deg * System.Math.PI / 180.0;
                    int ix = wcx + (int)System.Math.Round(radius * System.Math.Cos(rad));
                    int iy = wcy + (int)System.Math.Round(radius * System.Math.Sin(rad));

                    // Nen o vat pham xoay cung dia
                    bool isWinner = (!isSpinning && winSlotIndex == i && winFlashTicks > 0);
                    g.setColor(isWinner ? 0x5A3A0A : 0x261B12);
                    g.fillRect(ix - 10, iy - 10, 20, 20);
                    if (isWinner)
                    {
                        bool pulse = ((winFlashTicks / 2) % 2 == 0);
                        g.setColor(pulse ? 0xFFF07C : 0xF59E0B);
                        g.drawRect(ix - 12, iy - 12, 24, 24);
                        g.drawRect(ix - 11, iy - 11, 22, 22);
                    }
                    else if (Char.myCharz().id_nhan != null && i < Char.myCharz().id_nhan.Length && Char.myCharz().id_nhan[i] != 0)
                    {
                        g.setColor(0xF5D06B);
                        g.drawRect(ix - 11, iy - 11, 22, 22);
                    }
                    else
                    {
                        g.setColor(0x8C6226);
                        g.drawRect(ix - 10, iy - 10, 20, 20);
                        if (IsItemInSelectedKeyPool(i))
                        {
                            g.setColor(selectedKeyIndex == 1 ? 0x38BDF8 : (selectedKeyIndex == 2 ? 0xF87171 : 0xFBBF24));
                            g.fillRect(ix + 6, iy - 9, 4, 4);
                        }
                    }
                    SmallImage.drawSmallImage(g, currentItem.template.iconID, ix, iy, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                    if (active_vip != null && i < active_vip.Length && active_vip[i] == 1 && imgVip != null)
                    {
                        g.drawImage(imgVip, ix, iy + 9, 3);
                    }

                    if (!isSpinning && !isItemInfo && !isKeyPicker && !showX10Result && GameCanvas.isPointerHoldIn(ix - 12, iy - 12, 24, 24) && ZeusUI.IsTap())
                    {
                        itemDetails = currentItem;
                        isItemInfo = true;
                        InitScrollInfo();
                        ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent();
                    }
                }

                // Mui ten 12 gio chi thang vao o trung
                int ptrY = wcy - 79;
                for (int r = 0; r < 8; r++)
                {
                    int half = 7 - r;
                    g.setColor((r < 2) ? 0xFFE066 : 0xEF4444);
                    g.fillRect(wcx - half, ptrY + r, half * 2 + 1, 1);
                }

                // Cot phai: O SO DU (tu nhan dien loai xu) + Ten xu + Nut DOI XU / QUA + QUAY x1 & x10
                int slKey = GetItemQuantity(KEY_IDS[selectedKeyIndex]);
                SmallImage.drawSmallImage(g, GetKeyIconId(selectedKeyIndex), X + 342, Y + 80, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                mFont.tahoma_7b_red.drawString(g, NinjaUtil.getMoneys(slKey), X + 388, Y + 75, mFont.CENTER);

                mFont keyFont = (selectedKeyIndex == 1) ? mFont.tahoma_7b_blue : (selectedKeyIndex == 2 ? mFont.tahoma_7b_red : mFont.tahoma_7b_dark);
                keyFont.drawString(g, KEY_NAMES[selectedKeyIndex], X + 374, Y + 96, mFont.CENTER);
                ZeusUI.DrawDragonBtn(g, X + 324, Y + 111, 100, 19, 0, "ĐỔI XU / QUÀ");
                g.setColor(0x261B12);
                g.fillRect(X + 322, Y + 133, 104, 96);
                ZeusUI.DrawDragonBtn(g, X + 324, Y + 135, 100, 21, 0, "QUAY x1");
                ZeusUI.DrawDragonBtn(g, X + 324, Y + 159, 100, 21, 2, "QUAY x10");
                ZeusUI.DrawDragonBtn(g, X + 324, Y + 183, 100, 21, 2, "QUAY x50");
                ZeusUI.DrawDragonBtn(g, X + 324, Y + 207, 100, 21, 1, "QUAY x100");

                if (!isItemInfo && !isKeyPicker && !isSpinning && !showX10Result)
                {
                    // Bam o So Du hoac nut DOI XU / QUA de mo bang chon xu & mo ta qua
                    if ((GameCanvas.isPointerHoldIn(X + 324, Y + 64, 100, 32) || GameCanvas.isPointerHoldIn(X + 324, Y + 111, 100, 19)) && ZeusUI.IsTap())
                    {
                        isKeyPicker = true;
                        ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent();
                    }
                    // Nut QUAY x1 / x10 / x50 / x100
                    else if (GameCanvas.isPointerHoldIn(X + 324, Y + 135, 100, 21) && ZeusUI.IsTap())
                    {
                        StartSpin(1);
                    }
                    else if (GameCanvas.isPointerHoldIn(X + 324, Y + 159, 100, 21) && ZeusUI.IsTap())
                    {
                        StartSpin(10);
                    }
                    else if (GameCanvas.isPointerHoldIn(X + 324, Y + 183, 100, 21) && ZeusUI.IsTap())
                    {
                        StartSpin(50);
                    }
                    else if (GameCanvas.isPointerHoldIn(X + 324, Y + 207, 100, 21) && ZeusUI.IsTap())
                    {
                        StartSpin(100);
                    }
                }

                // Popup xem chi tiet item
                paintItemDetails(g, X + 130, Y + 52, 180, 148);

                // Popup chon loai xu & mo ta phan thuong
                paintKeyPicker(g, X + 52, Y + 22, 336, 204);
                paintX10ResultPopup(g, X + 62, Y + 32, 316, 184);

                if (GameScr.info1 != null) GameScr.info1.paint(g);
            }
            catch (Exception e) { Debug.LogError(e.ToString()); }
        }

        private void paintX10ResultPopup(mGraphics g, int px, int py, int pw, int ph)
        {
            if (!showX10Result || lastWinCounts == null || TamBao_ListItem.ListItemTamBao == null) return;
            ZeusUI.DrawParchmentBox(g, px, py, pw, ph);
            g.setColor(0xD9A441);
            g.drawRect(px + 1, py + 1, pw - 3, ph - 3);
            int resCnt = (pendingSpinCount > 0) ? pendingSpinCount : 10;
            mFont.tahoma_7b_red.drawString(g, "KẾT QUẢ QUAY x" + resCnt + " (" + KEY_NAMES[selectedKeyIndex] + ")", px + pw / 2 - 6, py + 7, mFont.CENTER);
            ZeusUI.DrawDragonBtn(g, px + pw - 22, py + 4, 18, 16, 1, "X");
            if (GameCanvas.isPointerHoldIn(px + pw - 24, py + 2, 24, 20) && ZeusUI.IsTap())
            {
                showX10Result = false;
                ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent();
                return;
            }
            g.setColor(0xC99945);
            g.fillRect(px + 8, py + 23, pw - 16, 1);

            int shown = 0;
            int colW = (pw - 20) / 2;
            for (int i = 0; i < lastWinCounts.Length && i < TamBao_ListItem.ListItemTamBao.Length; i++)
            {
                if (lastWinCounts[i] <= 0) continue;
                Item it = TamBao_ListItem.ListItemTamBao[i];
                if (it == null || it.template == null) continue;
                int col = shown % 2;
                int row = shown / 2;
                if (row >= 5) break;
                int rx = px + 10 + col * colW;
                int ry = py + 28 + row * 24;
                g.setColor(0xF6E9CC);
                g.fillRect(rx, ry, colW - 4, 21);
                g.setColor((i <= 3) ? 0xD97706 : 0xC99945);
                g.drawRect(rx, ry, colW - 5, 20);
                SmallImage.drawSmallImage(g, it.template.iconID, rx + 12, ry + 11, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                long totalQty = (long)it.quantity * (long)lastWinCounts[i];
                string lbl = "x" + NinjaUtil.getMoneys(totalQty) + " " + it.template.name;
                if (lbl.Length > 18) lbl = lbl.Substring(0, 17) + "..";
                mFont f = (i <= 3) ? mFont.tahoma_7b_red : mFont.tahoma_7b_dark;
                f.drawString(g, lbl, rx + 24, ry + 6, 0);
                shown++;
            }

            int btnY = py + ph - 26;
            ZeusUI.DrawDragonBtn(g, px + 16, btnY, 118, 20, 2, "QUAY TIẾP x" + resCnt);
            ZeusUI.DrawDragonBtn(g, px + pw - 96, btnY, 80, 20, 1, "ĐÓNG");
            if (GameCanvas.isPointerHoldIn(px + 16, btnY, 118, 20) && ZeusUI.IsTap())
            {
                showX10Result = false;
                StartSpin(resCnt);
                return;
            }
            if (GameCanvas.isPointerHoldIn(px + pw - 96, btnY, 80, 20) && ZeusUI.IsTap())
            {
                showX10Result = false;
                ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent();
                return;
            }
        }

        private void paintKeyPicker(mGraphics g, int px, int py, int pw, int ph)
        {
            if (!isKeyPicker) return;
            ZeusUI.DrawParchmentBox(g, px, py, pw, ph);
            g.setColor(0xC99945);
            g.drawRect(px + 1, py + 1, pw - 3, ph - 3);
            mFont.tahoma_7b_dark.drawString(g, "CHỌN LOẠI XU & PHẦN THƯỞNG", px + pw / 2 - 8, py + 7, mFont.CENTER);
            ZeusUI.DrawDragonBtn(g, px + pw - 22, py + 4, 18, 16, 1, "X");

            if (GameCanvas.isPointerHoldIn(px + pw - 24, py + 2, 24, 20) && ZeusUI.IsTap())
            {
                isKeyPicker = false;
                ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent();
                return;
            }

            g.setColor(0xC99945);
            g.fillRect(px + 8, py + 24, pw - 16, 1);

            int rowY = py + 29;
            int rowH = 54;
            for (int k = 0; k < KEY_IDS.Length; k++)
            {
                int ry = rowY + k * (rowH + 3);
                bool active = (k == selectedKeyIndex);
                int qty = GetItemQuantity(KEY_IDS[k]);

                g.setColor(active ? 0xFFF4D6 : 0xF3E6C8);
                g.fillRect(px + 8, ry, pw - 16, rowH);
                g.setColor(active ? 0x1E825E : 0xC99945);
                g.drawRect(px + 8, ry, pw - 17, rowH - 1);

                SmallImage.drawSmallImage(g, GetKeyIconId(k), px + 24, ry + 16, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                mFont titleFont = (k == 1) ? mFont.tahoma_7b_blue : (k == 2 ? mFont.tahoma_7b_red : mFont.tahoma_7b_dark);
                titleFont.drawString(g, KEY_NAMES[k] + "  (Đang có: " + NinjaUtil.getMoneys(qty) + ")", px + 40, ry + 6, 0);

                mFont.tahoma_7_grey.drawString(g, KEY_DESC_1[k], px + 14, ry + 26, 0);
                mFont.tahoma_7_grey.drawString(g, KEY_DESC_2[k], px + 14, ry + 39, 0);

                ZeusUI.DrawDragonBtn(g, px + pw - 78, ry + 4, 66, 17, active ? 2 : 0, active ? "ĐANG DÙNG" : "CHỌN");

                if (GameCanvas.isPointerHoldIn(px + 8, ry, pw - 16, rowH) && ZeusUI.IsTap())
                {
                    selectedKeyIndex = k;
                    isKeyPicker = false;
                    ZeusSfx.PlayTab(); GameCanvas.clearAllPointerEvent();
                    return;
                }
            }
        }

        private void paintItemDetails(mGraphics g, int x, int y, int w, int h)
        {
            try
            {
                if (isItemInfo && itemDetails != null)
                {
                    ZeusUI.DrawParchmentBox(g, x, y, w, h);
                    SmallImage.drawSmallImage(g, itemDetails.template.iconID, x + 16, y + 16, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                    ZeusUI.DrawDragonBtn(g, x + w - 20, y + 3, 17, 16, 1, "X");
                    if (GameCanvas.isPointerHoldIn(x + w - 22, y + 1, 22, 20) && ZeusUI.IsTap())
                    {
                        isItemInfo = false;
                        itemDetails = null;
                        ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent();
                        return;
                    }
                    mFont.tahoma_7b_blue.drawString(g, itemDetails.template.name, x + 32, y + 8, 0);
                    g.setColor(0xC99945);
                    g.fillRect(x + 6, y + 30, w - 12, 1);

                    g.setClip(x + 6, y + 34, w - 12, h - 40);
                    if (scrollInfo != null) g.translate(scrollInfo.cmx, -scrollInfo.cmy);
                    int yPaint = y + 36;
                    if (itemDetails.quantity > 0)
                    {
                        mFont.tahoma_7b_red.drawString(g, "Số lượng: " + itemDetails.quantity, x + 8, yPaint, 0);
                        yPaint += 12;
                    }
                    if (itemDetails.itemOption != null)
                    {
                        for (int i = 0; i < itemDetails.itemOption.Length; i++)
                        {
                            if (itemDetails.itemOption[i].optionTemplate.id != 107 && itemDetails.itemOption[i].optionTemplate.id != 102)
                            {
                                ItemOption _io = itemDetails.itemOption[i];
                                bool _isSet = _io.optionTemplate != null && _io.optionTemplate.name != null && _io.optionTemplate.name.StartsWith("$");
                                string _optTxt = _isSet ? _io.getOptiongColor() : _io.getOptionString();
                                if (!string.IsNullOrEmpty(_optTxt))
                                {
                                    mFont _optFont = _isSet ? mFont.tahoma_7b_yellow : mFont.tahoma_7_green;
                                    List<string> linesOP = BreakStringIntoLines(_optTxt, w - 18, _optFont);
                                    for (int f = 0; f < linesOP.Count; f++)
                                    {
                                        _optFont.drawString(g, linesOP[f], x + 8, yPaint, 0);
                                        yPaint += 12;
                                    }
                                }
                            }
                        }
                    }
                    List<string> lines = BreakStringIntoLines(itemDetails.template.description, w - 18, mFont.tahoma_7_grey);
                    for (int k = 0; k < lines.Count; k++)
                    {
                        mFont.tahoma_7_grey.drawString(g, lines[k], x + 8, yPaint + k * 11, 0);
                    }
                    g.reset();
                }
            }
            catch (Exception e) { Debug.LogError(e.ToString()); }
        }

        private List<string> BreakStringIntoLines(string input, int maxWidth, mFont font)
        {
            if (string.IsNullOrEmpty(input)) return new List<string>();
            List<string> lines = new List<string>();
            StringBuilder currentLine = new StringBuilder();
            string[] words = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string word in words)
            {
                string testLine = currentLine.Length == 0 ? word : currentLine.ToString() + " " + word;
                if (font.getWidth(testLine) <= maxWidth)
                {
                    if (currentLine.Length > 0) currentLine.Append(' ');
                    currentLine.Append(word);
                }
                else
                {
                    if (currentLine.Length > 0) { lines.Add(currentLine.ToString()); currentLine.Clear(); }
                    currentLine.Append(word);
                }
            }
            if (currentLine.Length > 0) lines.Add(currentLine.ToString());
            return lines;
        }

        public static int GetItemQuantity(int templateId)
        {
            int totalQuantity = 0;
            try
            {
                if (Char.myCharz().arrItemBag != null)
                {
                    for (int i = 0; i < Char.myCharz().arrItemBag.Length; i++)
                    {
                        Item item = Char.myCharz().arrItemBag[i];
                        if (item != null && item.template != null && (int)item.template.id == templateId)
                            totalQuantity = (int)System.Math.Min(int.MaxValue, (long)totalQuantity + item.quantity);
                    }
                }
            }
            catch { }
            return totalQuantity;
        }

        public void perform(int idAction, object p)
        {
            switch (idAction)
            {
                case 1000:
                    GameCanvas.panel.setTypeMain();
                    GameCanvas.panel.show();
                    break;
                case 999:
                    Service.gI().loadMocTamBao();
                    isShow = true;
                    isSpinning = false;
                    ZeusSfx.PlayOpen();
                    isItemInfo = false;
                    isKeyPicker = false;
                    showX10Result = false;
                    waitingServer = false;
                    InitScrollTab();
                    break;
            }
        }
    }
}

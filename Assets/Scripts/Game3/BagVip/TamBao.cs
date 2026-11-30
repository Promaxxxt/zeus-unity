using Game3.Assets.src.e;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Game3.BagVip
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
        public static int idItemKey;
        public static int iconKey;
        public static int[] active_vip;

        public int currIndex = 0;
        public static int START;

        // Smooth Spin-Fast -> Slow-Down Wheel Physics
        private bool isSpinning = false;
        private int pendingSpinCount = 0;
        private float wheelAngle = 0f;
        private float spinSpeed = 0f;
        private int spinFullSpeedTicks = 0;
        private int winFlashTicks = 0;

        public static TamBao gI()
        {
            if (instance == null)
            {
                instance = new TamBao();
            }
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

        public void update()
        {
            if (!isShow) return;

            if (isSpinning)
            {
                wheelAngle = (wheelAngle + spinSpeed) % 360f;
                if (spinFullSpeedTicks > 0)
                {
                    spinFullSpeedTicks--;
                }
                else
                {
                    spinSpeed *= 0.945f; // Chậm dần mượt mà
                    if (spinSpeed < 0.35f)
                    {
                        isSpinning = false;
                        spinSpeed = 0f;
                        winFlashTicks = 28;
                        int cnt = pendingSpinCount;
                        pendingSpinCount = 0;
                        if (cnt > 0)
                        {
                            Service.gI().QuayTamBao(cnt);
                        }
                    }
                }
            }
            else if (winFlashTicks > 0)
            {
                winFlashTicks--;
            }

            if (!isItemInfo)
            {
                updateScroll(scrollTab);
            }
            else
            {
                updateScroll(scrollInfo);
            }
        }

        private void StartSpin(int count)
        {
            if (isSpinning) return;
            if (GetItemQuantity(idItemKey) < count)
            {
                GameScr.info1.addInfo("Không đủ Xu để quay x" + count + "!", 0);
                return;
            }
            isSpinning = true;
            pendingSpinCount = count;
            spinSpeed = 36f; // Xoay tít mù ban đầu
            spinFullSpeedTicks = 22; // Giữ tốc độ cao ~0.7s rồi chậm dần ~2.2s
            winFlashTicks = 0;
            GameCanvas.clearAllPointerEvent();
        }

        private void InitScrollInfo()
        {
            try
            {
                GameCanvas.clearAllPointerEvent();
                scrollInfo = new Scroll();
                scrollInfo.clear();
                if (itemDetails != null && itemDetails.itemOption != null)
                {
                    List<string> lines = BreakStringIntoLines(itemDetails.template.description, 150, mFont.tahoma_7_grey);
                    scrollInfo.setStyle(itemDetails.itemOption.Length + lines.Count + 2, 14,
                        X + 135, Y + 92, 170, 96, true, 1);
                }
            }
            catch (Exception e)
            {
                Debug.LogError(e.ToString());
            }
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
                    scrollTab.setStyle(Moc_TamBao.Length, 29,
                        x_qua, y_qua, w_qua, h_qua, true, 1);
                }
                GameCanvas.clearAllPointerEvent();
            }
            catch (Exception e)
            {
                Debug.LogError(e.ToString());
            }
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

                // 1. Nền Vòng Quay Rồng NRONATS (440x248)
                if (bgDragonWheel != null)
                {
                    g.drawImage(bgDragonWheel, X, Y, 0);
                }
                else
                {
                    ZeusUI.DrawDragonFrame(g, false, X, Y, "VÒNG QUAY", "NRONATS");
                }

                // 2. Nút X đóng ở góc phải trên
                if (GameCanvas.isPointerHoldIn(X + 394, Y + 8, 38, 34))
                {
                    if (GameCanvas.isPointerJustRelease && GameCanvas.isPointerClick)
                    {
                        isItemInfo = false;
                        isShow = false;
                        isSpinning = false;
                        GameCanvas.clearAllPointerEvent();
                        return;
                    }
                }

                // 3. Điểm tích lũy ở ô phải trên ("Điểm: XXX")
                long diemQuay = Char.myCharz().diem_quay;
                mFont.tahoma_7b_dark.drawString(g, "Điểm: " + NinjaUtil.getMoneys(diemQuay), X + 346, Y + 20, mFont.CENTER);

                // 4. Cột trái: Thanh tiến độ xanh lá tới mốc kế tiếp + Danh sách Mốc Thưởng cuộn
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
                mFont.tahoma_7_white.drawString(g, diemQuay + " / " + nextTarget, barX + barW / 2, barY - 1, mFont.CENTER);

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

                        if (daNhan)
                        {
                            mFont.tahoma_7_grey.drawString(g, "Đã nhận", x_qua + 62, ry + 8, mFont.CENTER);
                        }
                        else if (duDieuKien)
                        {
                            ZeusUI.DrawDragonBtn(g, x_qua + 30, ry + 5, 64, 16, 2, "NHẬN NGAY");
                        }
                        else
                        {
                            mFont.tahoma_7b_dark.drawString(g, NinjaUtil.getMoneys(itemMoc.max_count) + " Đ", x_qua + 62, ry + 8, mFont.CENTER);
                        }

                        if (!isItemInfo && !isSpinning && GameCanvas.isPointerHoldIn(x_qua, y_qua, w_qua, h_qua))
                        {
                            if (GameCanvas.isPointerHoldIn(x_qua, ry - scrollTab.cmy, 28, 26)
                                && GameCanvas.isPointerJustRelease && GameCanvas.isPointerClick)
                            {
                                itemDetails = itemMoc;
                                isItemInfo = true;
                                InitScrollInfo();
                                GameCanvas.clearAllPointerEvent();
                            }
                            else if (GameCanvas.isPointerHoldIn(x_qua + 28, ry - scrollTab.cmy, w_qua - 30, 26)
                                && GameCanvas.isPointerJustRelease && GameCanvas.isPointerClick)
                            {
                                Service.gI().NhanQuaTamBao(Moc_TamBao[num].id_moc);
                                GameCanvas.clearAllPointerEvent();
                            }
                        }
                    }
                    g.reset();
                }

                // 5. Vòng Quay Rồng ở giữa: 14 vật phẩm xoay tít mù rồi chậm dần dừng đúng kim đỏ 12 giờ!
                int wcx = X + 220;
                int wcy = Y + 132;
                float radius = 61f;
                int itemCount = (TamBao_ListItem.ListItemTamBao != null) ? System.Math.Min(14, TamBao_ListItem.ListItemTamBao.Length) : 0;

                // Highlight vàng rực ở vị trí 12 giờ (dưới kim đỏ) khi đang quay hoặc vừa trúng
                if (isSpinning || winFlashTicks > 0)
                {
                    bool pulse = (winFlashTicks > 0) ? ((winFlashTicks / 3) % 2 == 0) : ((GameCanvas.gameTick / 2) % 2 == 0);
                    g.setColor(pulse ? 0xFFE066 : 0xF59E0B);
                    g.drawRect(wcx - 14, wcy - (int)radius - 13, 28, 26);
                    g.drawRect(wcx - 13, wcy - (int)radius - 12, 26, 24);
                }

                for (int i = 0; i < itemCount; i++)
                {
                    Item currentItem = TamBao_ListItem.ListItemTamBao[i];
                    if (currentItem == null || currentItem.template == null) continue;
                    double deg = wheelAngle + i * (360.0 / itemCount) - 90.0;
                    double rad = deg * System.Math.PI / 180.0;
                    int ix = wcx + (int)System.Math.Round(radius * System.Math.Cos(rad));
                    int iy = wcy + (int)System.Math.Round(radius * System.Math.Sin(rad));

                    if (Char.myCharz().id_nhan != null && i < Char.myCharz().id_nhan.Length && Char.myCharz().id_nhan[i] != 0)
                    {
                        g.setColor(0xF5D06B);
                        g.drawRect(ix - 11, iy - 11, 22, 22);
                    }
                    SmallImage.drawSmallImage(g, currentItem.template.iconID, ix, iy, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                    if (active_vip != null && i < active_vip.Length && active_vip[i] == 1 && imgVip != null)
                    {
                        g.drawImage(imgVip, ix, iy + 9, 3);
                    }

                    if (!isSpinning && !isItemInfo && GameCanvas.isPointerHoldIn(ix - 12, iy - 12, 24, 24))
                    {
                        if (GameCanvas.isPointerJustRelease && GameCanvas.isPointerClick)
                        {
                            itemDetails = currentItem;
                            isItemInfo = true;
                            InitScrollInfo();
                            GameCanvas.clearAllPointerEvent();
                        }
                    }
                }

                // 6. Cột phải: Ô SỐ DƯ (Icon Xu + Số lượng thật) + Nút QUAY x1 & QUAY x10
                int slKey = GetItemQuantity(idItemKey);
                SmallImage.drawSmallImage(g, iconKey, X + 342, Y + 82, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                mFont.tahoma_7b_red.drawString(g, NinjaUtil.getMoneys(slKey), X + 388, Y + 77, mFont.CENTER);

                if (!isItemInfo && !isSpinning)
                {
                    // Nút QUAY x1 (vùng nút đỏ trên nền ảnh)
                    if (GameCanvas.isPointerHoldIn(X + 324, Y + 136, 100, 38)
                        && GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
                    {
                        StartSpin(1);
                    }
                    // Nút QUAY x10 (vùng nút vàng trên nền ảnh)
                    if (GameCanvas.isPointerHoldIn(X + 324, Y + 178, 100, 38)
                        && GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
                    {
                        StartSpin(10);
                    }
                }

                // 7. Popup xem chi tiết vật phẩm nếu đang mở
                paintItemDetails(g, X + 130, Y + 52, 180, 148);

                // 8. Hiển thị thông báo kết quả quay nổi lên trên cùng
                if (GameScr.info1 != null) GameScr.info1.paint(g);
            }
            catch (Exception e)
            {
                Debug.LogError(e.ToString());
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
                    if (GameCanvas.isPointerHoldIn(x + w - 22, y + 1, 22, 20))
                    {
                        if (GameCanvas.isPointerJustRelease && GameCanvas.isPointerClick)
                        {
                            isItemInfo = false;
                            itemDetails = null;
                            GameCanvas.clearAllPointerEvent();
                            return;
                        }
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
                                List<string> linesOP = BreakStringIntoLines(itemDetails.itemOption[i].getOptionString(), w - 18, mFont.tahoma_7_green);
                                for (int f = 0; f < linesOP.Count; f++)
                                {
                                    mFont.tahoma_7_green.drawString(g, linesOP[f], x + 8, yPaint, 0);
                                    yPaint += 12;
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
            catch (Exception e)
            {
                Debug.LogError(e.ToString());
            }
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
                            totalQuantity += item.quantity;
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
                    InitScrollTab();
                    break;
            }
        }
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game2.BagVip
{
    public class IconChucNang : IActionListener
    {
        private static IconChucNang instance;
        public bool isShow = false;
        public static bool hideTaiXiu = false;
        private Image bgSize;
        private Image imgX;

        public static Image[] imgIcon = new Image[16];

        public static string[] namePNG = new string[16] { "menuauto", "tuido", "phucloi", "iconvongquay", "iconcauca", "iconvip", "iconbangtin", "icontaixiu", "iconruong", "iconkhamngoc", "iconptn", "icongiftcode", "iconbxh", "iconsocial", "iconthankhi", "iconhonhoan" };

        public static string[] nameChucNang = new string[16] { "Menu Auto", "Túi đồ", "Phúc lợi", "Vòng quay", "Câu Cá", "VIP", "Bảng Tin", "Tài Xỉu", "Sưu Tầm", "Khảm Ngọc", "Phòng TN", "Giftcode", "BXH", "Cộng Đồng", "Hồn Kỹ", "Hồn Hoàn" };

        private float animTime = 0f;
        private bool isClosing = false;
        private float lastTick = 0f;

        public static IconChucNang gI()
        {
            if (instance == null)
            {
                instance = new IconChucNang();
            }
            return instance;
        }

        public IconChucNang()
        {
            for (int i = 0; i < imgIcon.Length; i++)
            {
                if (imgIcon[i] == null)
                {
                    imgIcon[i] = GameCanvas.loadImage("/IconChucNang/" + namePNG[i] + ".png");
                    if (imgIcon[i] == null) imgIcon[i] = imgIcon[0];
                }
            }
        }

        private void StartOpen()
        {
            isShow = true;
            isClosing = false;
            animTime = 0f;
            lastTick = Time.realtimeSinceStartup;
            ZeusSfx.PlayClick();
            GameCanvas.clearAllPointerEvent();
        }

        private void StartClose()
        {
            if (!isShow || isClosing) return;
            isClosing = true;
            animTime = 0f;
            lastTick = Time.realtimeSinceStartup;
            ZeusSfx.PlayClick();
            GameCanvas.clearAllPointerEvent();
        }

        public void update()
        {
            if (!isShow) return;
            float now = Time.realtimeSinceStartup;
            float dt = now - lastTick;
            if (dt < 0.001f) dt = 0.016f;
            if (dt > 0.06f) dt = 0.06f;
            lastTick = now;
            animTime += dt;
            if (isClosing && animTime >= 0.24f)
            {
                isShow = false;
                isClosing = false;
                animTime = 0f;
            }
        }

        private static float EaseOutBack(float t)
        {
            const float c1 = 1.95f;
            const float c3 = c1 + 1f;
            float p = t - 1f;
            return 1f + c3 * p * p * p + c1 * p * p;
        }

        private static float EaseOutCubic(float t)
        {
            float p = 1f - t;
            return 1f - p * p * p;
        }

        private static void DrawScaledTexture(mGraphics g, Texture2D tex, float cx, float cy, float drawW, float drawH, float alpha)
        {
            if (tex == null || drawW <= 0.5f || drawH <= 0.5f || alpha <= 0.01f) return;
            int zoom = mGraphics.zoomLevel > 0 ? mGraphics.zoomLevel : 1;
            float sx = (cx + g.getTranslateX()) * zoom;
            float sy = (cy + g.getTranslateY() - mGraphics.addYWhenOpenKeyBoard) * zoom;
            float pw = drawW * zoom;
            float ph = drawH * zoom;
            Color prev = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, alpha);
            GUI.DrawTexture(new Rect(sx - pw * 0.5f, sy - ph * 0.5f, pw, ph), tex, ScaleMode.StretchToFill, true);
            GUI.color = prev;
        }

        public void Paint(mGraphics g)
        {
            try
            {
                if (!isShow) return;

                List<int> visible = new List<int>(16);
                for (int i = 0; i < imgIcon.Length; i++)
                {
                    if ((i == 7 && hideTaiXiu) || imgIcon[i] == null) continue;
                    visible.Add(i);
                }
                int count = visible.Count;
                if (count == 0) return;

                int cols = (count + 1) / 2;
                int topY = 34;
                int leftLimit = 154;
                int rightLimit = GameCanvas.w - 10;
                int availW = rightLimit - leftLimit;
                int cellW = availW / cols;
                if (cellW < 38)
                {
                    cellW = System.Math.Max(30, (GameCanvas.w - 20) / cols);
                    leftLimit = System.Math.Max(10, (GameCanvas.w - cols * cellW) / 2);
                    availW = cols * cellW;
                }
                else if (cellW > 46)
                {
                    cellW = 46;
                }

                int iconDraw = System.Math.Min(28, cellW - 10);
                if (iconDraw < 22) iconDraw = 22;
                int slotDraw = iconDraw + 6;
                int cellH = iconDraw + 17;

                int gridW = cols * cellW;
                int startX = leftLimit + System.Math.Max(0, (availW - gridW) / 2);

                ZeusUI.Load();

                bool isTap = GameCanvas.isPointerJustRelease && GameCanvas.isPointerClick
                    && System.Math.Abs(GameCanvas.px - GameCanvas.pxFirst) <= 12
                    && System.Math.Abs(GameCanvas.py - GameCanvas.pyFirst) <= 12;

                // Bấm lại nút ≡ để thu gọn mượt
                if (!isClosing && isTap && GameCanvas.isPointerHoldIn(160, 0, 30, 30))
                {
                    StartClose();
                    return;
                }

                int clickedAction = -1;
                bool pointerInAnyIcon = false;

                for (int k = 0; k < count; k++)
                {
                    int idx = visible[k];
                    int row = k / cols;
                    int col = k % cols;

                    float targetCx = startX + col * cellW + cellW * 0.5f;
                    float targetCy = topY + row * cellH + iconDraw * 0.5f;

                    float scale;
                    float alpha;
                    float offX;
                    float offY;

                    if (!isClosing)
                    {
                        float delay = col * 0.026f + row * 0.045f;
                        float t = Mathf.Clamp01((animTime - delay) / 0.22f);
                        if (t <= 0f) continue;
                        scale = Mathf.Max(0.15f, EaseOutBack(t));
                        float slide = 1f - EaseOutCubic(t);
                        offX = -14f * slide;
                        offY = -10f * slide;
                        alpha = Mathf.Clamp01(t * 1.6f);
                    }
                    else
                    {
                        float revDelay = (cols - 1 - col) * 0.014f + (1 - row) * 0.022f;
                        float t = 1f - Mathf.Clamp01((animTime - revDelay) / 0.14f);
                        if (t <= 0f) continue;
                        scale = 0.35f + 0.65f * t;
                        offX = -10f * (1f - t);
                        offY = -8f * (1f - t);
                        alpha = t;
                    }

                    int hitX = (int)(targetCx - slotDraw * 0.5f);
                    int hitY = (int)(targetCy - slotDraw * 0.5f);
                    bool isHover = !isClosing && GameCanvas.isPointerHoldIn(hitX, hitY, slotDraw, slotDraw + 10);
                    if (isHover)
                    {
                        pointerInAnyIcon = true;
                        scale *= 1.12f;
                        if (isTap && clickedAction == -1)
                        {
                            clickedAction = idx;
                        }
                    }

                    float drawCx = targetCx + offX;
                    float drawCy = targetCy + offY;

                    Image slotImg = isHover ? ZeusUI.neonSlotSelected : ZeusUI.neonSlotNormal;
                    if (slotImg != null && slotImg.texture != null)
                    {
                        DrawScaledTexture(g, slotImg.texture, drawCx, drawCy, slotDraw * scale, slotDraw * scale, alpha);
                    }
                    if (imgIcon[idx] != null && imgIcon[idx].texture != null)
                    {
                        DrawScaledTexture(g, imgIcon[idx].texture, drawCx, drawCy, iconDraw * scale, iconDraw * scale, alpha);
                    }

                    // Vẽ tên chức năng có viền bóng đen để nổi rõ trực tiếp trên nền trời/map (không cần khung tối)
                    if (alpha > 0.35f)
                    {
                        int tx = (int)drawCx;
                        int ty = (int)(drawCy + iconDraw * 0.5f + 6f);
                        string lbl = nameChucNang[idx];
                        mFont.tahoma_7b_dark.drawString(g, lbl, tx + 1, ty + 1, mGraphics.VCENTER | mGraphics.HCENTER);
                        mFont.tahoma_7b_dark.drawString(g, lbl, tx - 1, ty, mGraphics.VCENTER | mGraphics.HCENTER);
                        mFont.tahoma_7_white.drawString(g, lbl, tx, ty, mGraphics.VCENTER | mGraphics.HCENTER);
                    }
                }

                if (clickedAction >= 0)
                {
                    ExecuteAction(clickedAction);
                }
                else if (!isClosing && isTap && !pointerInAnyIcon)
                {
                    StartClose();
                }
            }
            catch (Exception e)
            {
                Debug.LogError(e.ToString());
            }
        }

        private void ExecuteAction(int i)
        {
            if (i == 0)
            {
                isShow = false; isClosing = false;
                GameScr.menumod();
                ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent();
            }
            else if (i == 1)
            {
                isShow = false; isClosing = false;
                Bag.gI().perform(999, null);
                ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent();
            }
            else if (i == 2)
            {
                if (PhucLoi.START == 1)
                {
                    isShow = false; isClosing = false;
                    PhucLoi.gI().perform(999, null);
                    ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent();
                }
                else
                {
                    GameScr.info1.addInfo("Chức năng đang đóng", 0);
                }
            }
            else if (i == 3)
            {
                if (TamBao.START == 1)
                {
                    isShow = false; isClosing = false;
                    TamBao.gI().perform(999, null);
                    ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent();
                }
                else
                {
                    GameScr.info1.addInfo("Chức năng đang đóng", 0);
                }
            }
            else if (i == 4) { isShow = false; isClosing = false; ZeusFishingScr.open(); ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent(); }
            else if (i == 5) { isShow = false; isClosing = false; ZeusVipScr.open(); ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent(); }
            else if (i == 6) { isShow = false; isClosing = false; ZeusBangTinScr.open(); ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent(); }
            else if (i == 7) { isShow = false; isClosing = false; ZeusTaiXiuScr.open(); ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent(); }
            else if (i == 8) { isShow = false; isClosing = false; ZeusRuongSuuTamScr.open(); ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent(); }
            else if (i == 9) { isShow = false; isClosing = false; ZeusKhamNgocScr.open(); ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent(); }
            else if (i == 10) { isShow = false; isClosing = false; ZeusPhongThiNghiemScr.open(); ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent(); }
            else if (i == 11) { isShow = false; isClosing = false; ZeusGiftcodeScr.open(); ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent(); }
            else if (i == 12) { isShow = false; isClosing = false; ZeusBxhScr.open(); ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent(); }
            else if (i == 13) { isShow = false; isClosing = false; ZeusSocialScr.open(); ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent(); }
            else if (i == 14) { isShow = false; isClosing = false; ZeusThanKhiScr.open(); ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent(); }
            else if (i == 15) { isShow = false; isClosing = false; ZeusHonHoanScr.open(); ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent(); }
        }

        public bool isChucNangShow()
        {
            if (isShow || Bag.gI().isShow
                || PhucLoi.gI().isShow || TamBao.gI().isShow)
            {
                return true;
            }
            return false;
        }

        public bool isNotShow()
        {
            if (!Bag.gI().isShow && !PhucLoi.gI().isShow && !TamBao.gI().isShow)
            {
                return true;
            }
            return false;
        }

        public void UpdateChucNang()
        {
            Bag.gI().update();
            if (IconChucNang.gI().isShow)
            {
                IconChucNang.gI().update();
            }
            if (PhucLoi.START == 1)
            {
                PhucLoi.gI().update();
            }
            if (TamBao.START == 1)
            {
                TamBao.gI().update();
            }
        }

        public void PaintChucNang(mGraphics g)
        {
            Bag.gI().Paint(g);
            if (IconChucNang.gI().isShow)
            {
                IconChucNang.gI().Paint(g);
            }
            if (PhucLoi.START == 1)
            {
                PhucLoi.gI().Paint(g);
            }
            if (TamBao.START == 1)
            {
                TamBao.gI().Paint(g);
            }
        }

        public void perform(int idAction, object p)
        {
            switch (idAction)
            {
                case 999:
                    if (isShow && !isClosing)
                    {
                        StartClose();
                    }
                    else
                    {
                        StartOpen();
                    }
                    break;
            }
        }
    }
}

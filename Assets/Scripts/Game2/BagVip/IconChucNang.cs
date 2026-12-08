using System;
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

        public static string[] nameChucNang = new string[16] { "Menu Auto", "Túi đồ", "Phúc lợi", "Vòng quay", "Câu Cá", "VIP", "Bảng Tin", "Tài Xỉu", "Sưu Tầm", "Khảm Ngọc", "Phòng TN", "Giftcode", "BXH", "Cộng Đồng", "Thần Khí", "Hồn Hoàn" };

        private Scroll scrollIcon;
        private int X, Y, W, H;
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
            if (bgSize == null)
            {
                bgSize = GameCanvas.loadImage("/IconChucNang/bgshowicon.png");
            }
            imgX = GameCanvas.loadImage("/IconChucNang/imgx.png");

            for (int i = 0; i < imgIcon.Length; i++)
            {
                if (imgIcon[i] == null)
                {
                    imgIcon[i] = GameCanvas.loadImage("/IconChucNang/" + namePNG[i] + ".png");
                    if (imgIcon[i] == null) imgIcon[i] = imgIcon[0];
                }
            }

            X = GameCanvas.w / 2 - bgSize.getWidth() / 2 + 5;
            Y = GameCanvas.h / 2 - bgSize.getHeight() / 2 + 5;
            W = bgSize.getWidth();
            H = bgSize.getHeight();
            InitScrollIcon();
        }
        public void update()
        {
            if (!isShow) return;
            updateScroll(scrollIcon);
        }
        public void updateScroll(Scroll sc)
        {
            if (sc != null && sc.cmyLim > 0 && !GameCanvas.isPointerClick)
            {
                ScrollResult s = sc.updateKey();
                if (sc.cmy < 0 && !s.isDowning)
                {
                    sc.cmy -= sc.cmy / 2;
                }
                else if (sc.cmy > sc.cmyLim && !s.isDowning)
                {
                    sc.cmy -= (sc.cmy - sc.cmyLim + 6) / 2;
                }
                if (s.isDowning) GameCanvas.isPointerMove = false;
                GameCanvas.clearKeyHold();
            }
            else if (sc != null && sc.cmxLim > 0 && !GameCanvas.isPointerClick)
            {
                ScrollResult sh = sc.updateKey();
                if (sc.cmx < 0 && !sh.isDowning)
                {
                    sc.cmx -= sc.cmx / 2;
                }
                else if (sc.cmx > sc.cmxLim && !sh.isDowning)
                {
                    sc.cmx -= (sc.cmx - sc.cmxLim + 6) / 2;
                }
                if (sh.isDowning) GameCanvas.isPointerMove = false;
                GameCanvas.clearKeyHold();
            }
        }

        private void InitScrollIcon()
        {
            try
            {
                int x = X + 5;
                int y = Y + 5;
                int w = W - 10;
                int h = H - 10;

                int khoangCachY = 24;
                int h_cachnhau = ((imgIcon[0] != null) ? imgIcon[0].getHeight() : 32) + khoangCachY;

                ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent();
                scrollIcon = new Scroll();
                scrollIcon.clear();
                if (imgIcon.Length > 0)
                {
                    int size = imgIcon.Length / 4 + (imgIcon.Length % 4 == 0 ? 0 : 1);
                    scrollIcon.setStyle(size, size * h_cachnhau
                        , x, y, w, h, true, size);
                }
            }
            catch (Exception e)
            {
                Debug.LogError(e.ToString());
            }
        }
        public void Paint(mGraphics g)
        {
            try
            {
                if (!isShow) return;

                int x_bg = X;
                int y_bg = Y;
                g.drawImage(bgSize, x_bg, y_bg, 0);

                int x_close = x_bg + bgSize.getWidth() - imgX.getWidth() / 2;
                int y_close = y_bg - imgX.getHeight() / 2;

                g.drawImage(imgX, x_close, y_close, 0);
                if (GameCanvas.isPointerHoldIn(x_close, y_close, imgX.getWidth(), imgX.getHeight()))
                {
                    if (GameCanvas.isPointerJustRelease && GameCanvas.isPointerClick && System.Math.Abs(GameCanvas.px - GameCanvas.pxFirst) <= 12 && System.Math.Abs(GameCanvas.py - GameCanvas.pyFirst) <= 12)
                    {
                        isShow = false;
                        ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent();
                    }
                }
                //vẽ icon
                int iconW = (imgIcon[0] != null) ? imgIcon[0].getWidth() : 32;
                int khoangCachX = 22;
                int khoangCachY = 24;
                int gridW = 4 * iconW + 3 * khoangCachX;
                int x_icon = X + (W - gridW) / 2;
                int y_icon = Y + 20;
                int cot = 0;
                int xuongDong = 0;

                g.setClip(X + 5, Y + 5, W - 10, H - 10);
                g.translate(scrollIcon.cmx, -scrollIcon.cmy);

                int visIdx = 0;
                for (int i = 0; i < imgIcon.Length; i++)
                {
                    if ((i == 7 && hideTaiXiu) || imgIcon[i] == null) continue;
                    if (visIdx != 0 && visIdx % 4 == 0)
                    {
                        xuongDong++;
                        cot = 0;
                    }
                    visIdx++;
                    //vẽ khung Neon Huyền Ngọc & Vàng Rồng (Mẫu 1) + icon Chức năng
                    int icX = x_icon + (imgIcon[i].getWidth() + khoangCachX) * cot;
                    int icY = y_icon + xuongDong * (imgIcon[i].getHeight() + khoangCachY);
                    bool isHover = GameCanvas.isPointerHoldIn(icX, icY - scrollIcon.cmy, imgIcon[i].getWidth(), imgIcon[i].getHeight()) && GameCanvas.isPointerHoldIn(X, Y, W, H);
                    ZeusUI.Load();
                    ZeusUI.DrawNeonSlot(g, icX + imgIcon[i].getWidth() / 2, icY + imgIcon[i].getHeight() / 2, isHover ? 1 : 0);
                    g.drawImage(imgIcon[i], icX, icY, 0);
                    //vẽ tên Chức năng
                    mFont.tahoma_7_white.drawString(g, nameChucNang[i],
                        x_icon + (imgIcon[i].getWidth() + khoangCachX) * cot + imgIcon[i].getWidth() / 2
                        , y_icon + xuongDong * (imgIcon[i].getHeight() + khoangCachY) + (imgIcon[i].getHeight() + 3)
                        , mGraphics.VCENTER | mGraphics.HCENTER);

                    if (!GameCanvas.isPointerHoldIn(X, Y, W, H))
                    {
                        if (GameCanvas.isPointerJustRelease && GameCanvas.isPointerClick && System.Math.Abs(GameCanvas.px - GameCanvas.pxFirst) <= 12 && System.Math.Abs(GameCanvas.py - GameCanvas.pyFirst) <= 12)
                        {
                            isShow = false;
                            ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent();
                        }
                    }
                    if (GameCanvas.isPointerHoldIn(x_icon + (imgIcon[i].getWidth() + khoangCachX) * cot,
                        y_icon + xuongDong * (imgIcon[i].getHeight() + khoangCachY) - scrollIcon.cmy, imgIcon[i].getWidth(), imgIcon[i].getHeight())
                        && GameCanvas.isPointerHoldIn(X, Y, W, H))
                    {
                        if (GameCanvas.isPointerJustRelease && GameCanvas.isPointerClick && System.Math.Abs(GameCanvas.px - GameCanvas.pxFirst) <= 12 && System.Math.Abs(GameCanvas.py - GameCanvas.pyFirst) <= 12)
                        {
                            if (i == 0)
                            {
                                isShow = false;
                                GameScr.menumod();
                                ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent();
                            }
                            if (i == 1)
                            {
                                isShow = false;
                                Bag.gI().perform(999, null);
                                ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent();
                            }
                            if (i == 2)
                            {
                                if (PhucLoi.START == 1)
                                {
                                    isShow = false;
                                    PhucLoi.gI().perform(999, null);
                                    ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent();
                                }
                                else
                                {
                                    GameScr.info1.addInfo("Chức năng đang đóng", 0);
                                }
                            }
                            if (i == 3)
                            {
                                if (TamBao.START == 1)
                                {
                                    isShow = false;
                                    TamBao.gI().perform(999, null);
                                    ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent();
                                }
                                else
                                {
                                    GameScr.info1.addInfo("Chức năng đang đóng", 0);
                                }
                            }
                            if (i == 4) { isShow = false; ZeusFishingScr.open(); ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent(); }
                            if (i == 5) { isShow = false; ZeusVipScr.open(); ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent(); }
                            if (i == 6) { isShow = false; ZeusBangTinScr.open(); ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent(); }
                            if (i == 7) { isShow = false; ZeusTaiXiuScr.open(); ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent(); }
                            if (i == 8) { isShow = false; ZeusRuongSuuTamScr.open(); ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent(); }
                            if (i == 9) { isShow = false; ZeusKhamNgocScr.open(); ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent(); }
                            if (i == 10) { isShow = false; ZeusPhongThiNghiemScr.open(); ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent(); }
                            if (i == 11) { isShow = false; ZeusGiftcodeScr.open(); ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent(); }
                            if (i == 12) { isShow = false; ZeusBxhScr.open(); ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent(); }
                            if (i == 13) { isShow = false; ZeusSocialScr.open(); ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent(); }
                            if (i == 14) { isShow = false; ZeusThanKhiScr.open(); ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent(); }
                            if (i == 15) { isShow = false; ZeusHonHoanScr.open(); ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent(); }
                        }
                    }
                    cot++;
                }
            }
            catch (Exception e)
            {
                Debug.LogError(e.ToString());
            }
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
                    isShow = true;
                    InitScrollIcon();
                    break;
            }
        }
    }
}
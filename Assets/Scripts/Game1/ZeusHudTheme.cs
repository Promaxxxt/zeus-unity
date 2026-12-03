using System;

namespace Game1
{
    public static class ZeusHudTheme
    {
        public static int Theme = -1;
        public static long thanKhiCdEndMs = 0L;

        private static readonly string[] THEME_NAMES = { "Mặc định", "Huyền Ngọc", "Hỏa Long", "Thanh Long Ngọc", "Lôi Thần Tím", "Capsule Sci-Fi" };
        private static readonly string[] THEME_DIRS  = { "", "/HudTheme/jade/", "/HudTheme/flame/", "/HudTheme/thanhlong/", "/HudTheme/loithan/", "/HudTheme/capsule/" };
        private static readonly int[] PILL_BG  = { 0x1E3A5F, 0x0C3230, 0x36100C, 0x0E5030, 0x381670, 0x18304C };
        private static readonly int[] PILL_RIM = { 0xFACC15, 0xE4C676, 0xFFAF2D, 0xE8DAA5, 0xFFB62A, 0x00E4FF };

        private static bool savedOrig = false;
        private static Image oSkill, oSkill2, oFire0, oFire1, oAnalog1, oAnalog2, oPanel, oModMenu;
        private static Image oNextL, oNextL2, oNextR, oNextR2, oFocus, oFocus2;
        private static Image oChat, oChat2, oTanSat, oTanSat2, oKhu, oKhu2;
        private static Image oCap, oCap2, oBt, oBt2, oMd, oMd2, oPea0, oPea1, oPea2, oPea3;
        private static Image imgBtnTK, imgBtnPlanet, imgPanoBg0;
        private static bool triedPano = false;

        public static void EnsureLoaded()
        {
            if (Theme < 0)
            {
                int saved = Rms.loadRMSInt("zeus_hud_theme");
                Theme = (saved >= 0 && saved < THEME_NAMES.Length) ? saved : 3;
                ApplyTheme();
            }
        }

        public static string GetThemeName() { EnsureLoaded(); return THEME_NAMES[Theme]; }

        public static void CycleTheme()
        {
            EnsureLoaded();
            Theme = (Theme + 1) % THEME_NAMES.Length;
            Rms.saveRMSInt("zeus_hud_theme", Theme);
            ApplyTheme();
            SoundMn.gI().getStrOption();
            GameScr.info1.addInfo("Đã đổi giao diện nút: " + GetThemeName(), 0);
        }

        public static void SetThanKhiCooldownSec(int sec)
        {
            thanKhiCdEndMs = (sec <= 0) ? 0L : (mSystem.currentTimeMillis() + (long)sec * 1000L);
        }

        private static Image LoadOr(string path, Image fallback)
        {
            Image im = GameCanvas.loadImage(path);
            return (im != null) ? im : fallback;
        }

        public static void ApplyTheme()
        {
            if (!savedOrig)
            {
                savedOrig = true;
                oSkill = GameScr.imgSkill; oSkill2 = GameScr.imgSkill2;
                oFire0 = GameScr.imgFire0; oFire1 = GameScr.imgFire1;
                oAnalog1 = GameScr.imgAnalog1; oAnalog2 = GameScr.imgAnalog2;
                oPanel = GameScr.imgPanel; oModMenu = GameScr.imgModMenu;
                oNextL = GameScr.imgnexttrai; oNextL2 = GameScr.imgnexttrai2;
                oNextR = GameScr.imgnextphai; oNextR2 = GameScr.imgnextphai2;
                oFocus = GameScr.imgFocus; oFocus2 = GameScr.imgFocus2;
                oChat = GameScr.imgChat; oChat2 = GameScr.imgChat2;
                oTanSat = GameScr.imgTanSat; oTanSat2 = GameScr.imgTanSat2;
                oKhu = GameScr.imgKhuVuc; oKhu2 = GameScr.imgKhuVuc2;
                oCap = GameScr.imgcapsule; oCap2 = GameScr.imgcapsule2;
                oBt = GameScr.imgbongtai; oBt2 = GameScr.imgbongtai2;
                oMd = GameScr.imgMayDo; oMd2 = GameScr.imgMayDo2;
                oPea0 = GameScr.imgHP1; oPea1 = GameScr.imgHP2; oPea2 = GameScr.imgHP3; oPea3 = GameScr.imgHP4;
            }

            if (Theme <= 0 || Theme >= THEME_DIRS.Length)
            {
                GameScr.imgSkill = oSkill; GameScr.imgSkill2 = oSkill2;
                GameScr.imgFire0 = oFire0; GameScr.imgFire1 = oFire1;
                GameScr.imgAnalog1 = oAnalog1; GameScr.imgAnalog2 = oAnalog2;
                GameScr.imgPanel = oPanel; GameScr.imgModMenu = oModMenu;
                GameScr.imgnexttrai = oNextL; GameScr.imgnexttrai2 = oNextL2;
                GameScr.imgnextphai = oNextR; GameScr.imgnextphai2 = oNextR2;
                GameScr.imgFocus = oFocus; GameScr.imgFocus2 = oFocus2;
                GameScr.imgChat = oChat; GameScr.imgChat2 = oChat2;
                GameScr.imgTanSat = oTanSat; GameScr.imgTanSat2 = oTanSat2;
                GameScr.imgKhuVuc = oKhu; GameScr.imgKhuVuc2 = oKhu2;
                GameScr.imgcapsule = oCap; GameScr.imgcapsule2 = oCap2;
                GameScr.imgbongtai = oBt; GameScr.imgbongtai2 = oBt2;
                GameScr.imgMayDo = oMd; GameScr.imgMayDo2 = oMd2;
                GameScr.imgHP1 = oPea0; GameScr.imgHP2 = oPea1; GameScr.imgHP3 = oPea2; GameScr.imgHP4 = oPea3;
                imgBtnTK = LoadOr("/HudTheme/thanhlong/btn_thankhi.png", oSkill2);
                imgBtnPlanet = LoadOr("/HudTheme/thanhlong/btn_planet.png", oSkill);
                return;
            }

            string dir = THEME_DIRS[Theme];
            GameScr.imgSkill = LoadOr(dir + "skill.png", oSkill);
            GameScr.imgSkill2 = LoadOr(dir + "skill2.png", oSkill2);
            GameScr.imgFire0 = LoadOr(dir + "fire0.png", oFire0);
            GameScr.imgFire1 = LoadOr(dir + "fire1.png", oFire1);
            GameScr.imgAnalog1 = LoadOr(dir + "analog1.png", oAnalog1);
            GameScr.imgAnalog2 = LoadOr(dir + "analog2.png", oAnalog2);
            GameScr.imgPanel = LoadOr(dir + "panel.png", oPanel);
            GameScr.imgModMenu = LoadOr(dir + "modmenu.png", oModMenu);
            GameScr.imgnexttrai = LoadOr(dir + "arrow_l.png", oNextL);
            GameScr.imgnexttrai2 = LoadOr(dir + "arrow_l.png", oNextL2);
            GameScr.imgnextphai = LoadOr(dir + "arrow_r.png", oNextR);
            GameScr.imgnextphai2 = LoadOr(dir + "arrow_r.png", oNextR2);
            GameScr.imgFocus = LoadOr(dir + "focus.png", oFocus);
            GameScr.imgFocus2 = LoadOr(dir + "focus2.png", oFocus2);
            GameScr.imgChat = LoadOr(dir + "chat.png", oChat);
            GameScr.imgChat2 = LoadOr(dir + "chat2.png", oChat2);
            GameScr.imgTanSat = LoadOr(dir + "tansat.png", oTanSat);
            GameScr.imgTanSat2 = LoadOr(dir + "tansat2.png", oTanSat2);
            GameScr.imgKhuVuc = LoadOr(dir + "khuvuc.png", oKhu);
            GameScr.imgKhuVuc2 = LoadOr(dir + "khuvuc2.png", oKhu2);
            GameScr.imgcapsule = LoadOr(dir + "capsule.png", oCap);
            GameScr.imgcapsule2 = LoadOr(dir + "capsule.png", oCap2);
            GameScr.imgbongtai = LoadOr(dir + "bongtai.png", oBt);
            GameScr.imgbongtai2 = LoadOr(dir + "bongtai.png", oBt2);
            GameScr.imgMayDo = LoadOr(dir + "maydo.png", oMd);
            GameScr.imgMayDo2 = LoadOr(dir + "maydo.png", oMd2);
            GameScr.imgHP1 = LoadOr(dir + "pea0.png", oPea0);
            GameScr.imgHP2 = LoadOr(dir + "pea1.png", oPea1);
            GameScr.imgHP3 = LoadOr(dir + "pea0.png", oPea2);
            GameScr.imgHP4 = LoadOr(dir + "pea1.png", oPea3);
            imgBtnTK = LoadOr(dir + "btn_thankhi.png", GameScr.imgSkill2);
            imgBtnPlanet = LoadOr(dir + "btn_planet.png", GameScr.imgSkill);
        }

        // Ve nut KHU / MIC / LOA goc tren phai dong bo theo 5 bo giao dien
        public static void DrawTopPill(mGraphics g, int x, int y, int w, int h, string label, bool highlight)
        {
            EnsureLoaded();
            int t = (Theme >= 0 && Theme < PILL_BG.Length) ? Theme : 0;
            int bg = highlight ? 0xB91C1C : PILL_BG[t];
            int rim = PILL_RIM[t];
            g.setColor(0x060A10);
            g.fillRect(x + 1, y + 1, w, h);
            g.setColor(bg);
            g.fillRect(x, y, w, h);
            g.setColor(rim);
            g.drawRect(x, y, w - 1, h - 1);
            mFont.tahoma_7b_white.drawString(g, label, x + w / 2, y + 4, mFont.CENTER);
        }

        // Ve nen toan canh Tien Hiep BG0 phu kin 100% man hinh, khong lo duong ghep ngang
        public static bool PaintPanoramicBg0(mGraphics g)
        {
            if (!triedPano)
            {
                triedPano = true;
                imgPanoBg0 = GameCanvas.loadImage("/bg/pano_bg0.png");
            }
            if (imgPanoBg0 == null) return false;
            int pw = imgPanoBg0.getWidth();
            int ph = imgPanoBg0.getHeight();
            if (pw <= 0 || ph <= 0) return false;
            // To mau troi tren cung de phong man hinh cao bat thuong
            g.setColor(0x7CC3C6);
            g.fillRect(0, 0, GameCanvas.w, GameCanvas.h);
            int offX = -((GameScr.cmx / 6) % pw);
            if (offX > 0) offX -= pw;
            int drawY = GameCanvas.h - ph;
            if (drawY > 0) drawY = 0;
            for (int x = offX; x < GameCanvas.w; x += pw)
            {
                g.drawImage(imgPanoBg0, x, drawY, 0);
            }
            return true;
        }

        private static void GetExtraBtnCoords(out int bx, out int byTop, out int byBot, out int sz)
        {
            sz = 28;
            int step = (GameScr.wSkill > 0) ? GameScr.wSkill : 32;
            int maxX = 0, minY = GameCanvas.h - 72, maxY = GameCanvas.h - 40;
            if (GameScr.xS != null && GameScr.xS.Length > 0)
            {
                minY = 9999; maxY = -9999;
                for (int i = 0; i < GameScr.xS.Length; i++)
                {
                    if (GameScr.xS[i] > maxX) maxX = GameScr.xS[i];
                    if (GameScr.yS[i] < minY) minY = GameScr.yS[i];
                    if (GameScr.yS[i] > maxY) maxY = GameScr.yS[i];
                }
                if (minY == maxY) minY = maxY - 32;
            }
            bx = GameScr.xSkill + maxX + step;
            byTop = minY;
            byBot = maxY;
        }

        public static void PaintExtraSkillButtons(mGraphics g)
        {
            EnsureLoaded();
            if (!GameCanvas.isTouch || GameScr.gI().isPaintUI()) return;
            int bx, byTop, byBot, sz;
            GetExtraBtnCoords(out bx, out byTop, out byBot, out sz);

            // 1. Nut Ky nang chu dong Than Khi (KHONG ghi chu TK cho gon dep)
            if (imgBtnTK != null) g.drawImage(imgBtnTK, bx - 1, byTop - 1, 0);
            Char me = Char.myCharz();
            if (me != null && me.arrItemBody != null && me.arrItemBody.Length > 15 && me.arrItemBody[15] != null && me.arrItemBody[15].template != null)
            {
                int tkId = me.arrItemBody[15].template.id;
                if (tkId >= 2103 && tkId <= 2107)
                    SmallImage.drawSmallImage(g, (short)(32760 + (tkId - 2103)), bx + 13, byTop + 13, 0, mGraphics.VCENTER | mGraphics.HCENTER);
            }
            long remMs = thanKhiCdEndMs - mSystem.currentTimeMillis();
            if (remMs > 0L)
            {
                g.setColor(0x000000, 0.55f);
                g.fillRect(bx, byTop, sz - 2, sz - 2);
                mFont.tahoma_7b_yellow.drawString(g, "" + ((remMs + 999L) / 1000L), bx + 13, byTop + 8, mFont.CENTER);
            }

            // 2. Nut Ky nang Hanh Tinh (KHONG ghi chu HT cho gon dep)
            if (imgBtnPlanet != null) g.drawImage(imgBtnPlanet, bx - 1, byBot - 1, 0);
        }

        public static bool UpdateExtraSkillButtons()
        {
            EnsureLoaded();
            if (!GameCanvas.isTouch || GameScr.gI().isPaintUI()) return false;
            int bx, byTop, byBot, sz;
            GetExtraBtnCoords(out bx, out byTop, out byBot, out sz);
            if (GameCanvas.isPointerJustRelease && GameCanvas.isPointerClick)
            {
                if (GameCanvas.isPointerHoldIn(bx - 2, byTop - 2, sz + 4, sz + 4))
                {
                    GameCanvas.clearAllPointerEvent();
                    ZeusThanKhiScr.sendAction(4, 0);
                    return true;
                }
                if (GameCanvas.isPointerHoldIn(bx - 2, byBot - 2, sz + 4, sz + 4))
                {
                    GameCanvas.clearAllPointerEvent();
                    GameScr.info1.addInfo("Kỹ Năng Hành Tinh (3 hành tinh) sẽ mở ở bản cập nhật tới!", 0);
                    return true;
                }
            }
            return false;
        }
    }
}

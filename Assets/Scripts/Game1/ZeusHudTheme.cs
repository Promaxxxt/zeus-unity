using System;

namespace Game1
{
    public static class ZeusHudTheme
    {
        // 0=Mac dinh, 1=Huyen Ngoc, 2=Hoa Long, 3=Thanh Long Ngoc, 4=Loi Than Tim, 5=Capsule Sci-Fi
        public static int Theme = -1;
        public static long thanKhiCdEndMs = 0L;

        private static readonly string[] THEME_NAMES = { "Mặc định", "Huyền Ngọc", "Hỏa Long", "Thanh Long Ngọc", "Lôi Thần Tím", "Capsule Sci-Fi" };
        private static readonly string[] THEME_DIRS  = { "", "/HudTheme/jade/", "/HudTheme/flame/", "/HudTheme/thanhlong/", "/HudTheme/loithan/", "/HudTheme/capsule/" };

        private static bool savedOrig = false;
        private static Image oSkill, oSkill2, oFire0, oFire1, oAnalog1, oAnalog2;
        private static Image oNextL, oNextL2, oNextR, oNextR2, oFocus, oFocus2;
        private static Image oChat, oChat2, oTanSat, oTanSat2, oKhu, oKhu2;
        private static Image oCap, oCap2, oBt, oBt2, oMd, oMd2, oPea0, oPea1, oPea2, oPea3;
        private static Image imgBtnTK, imgBtnPlanet;

        public static void EnsureLoaded()
        {
            if (Theme < 0)
            {
                int saved = Rms.loadRMSInt("zeus_hud_theme");
                Theme = (saved >= 0 && saved < THEME_NAMES.Length) ? saved : 3; // Mac dinh bat Thanh Long Ngoc cho dep
                ApplyTheme();
            }
        }

        public static string GetThemeName()
        {
            EnsureLoaded();
            return THEME_NAMES[Theme];
        }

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

        private static void GetExtraBtnCoords(out int bx, out int byTop, out int byBot, out int sz)
        {
            sz = 30;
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

            if (imgBtnTK != null) g.drawImage(imgBtnTK, bx - 1, byTop - 1, 0);
            Char me = Char.myCharz();
            if (me != null && me.arrItemBody != null && me.arrItemBody.Length > 15 && me.arrItemBody[15] != null && me.arrItemBody[15].template != null)
            {
                int tkId = me.arrItemBody[15].template.id;
                if (tkId >= 2103 && tkId <= 2107)
                    SmallImage.drawSmallImage(g, (short)(32760 + (tkId - 2103)), bx + 14, byTop + 14, 0, mGraphics.VCENTER | mGraphics.HCENTER);
            }
            long remMs = thanKhiCdEndMs - mSystem.currentTimeMillis();
            if (remMs > 0L)
            {
                g.setColor(0x000000, 0.55f);
                g.fillRect(bx, byTop, sz - 2, sz - 2);
                mFont.tahoma_7b_yellow.drawString(g, "" + ((remMs + 999L) / 1000L), bx + 14, byTop + 8, mFont.CENTER);
            }
            else mFont.tahoma_7_white.drawString(g, "TK", bx + 14, byTop + 19, mFont.CENTER);

            if (imgBtnPlanet != null) g.drawImage(imgBtnPlanet, bx - 1, byBot - 1, 0);
            mFont.tahoma_7_white.drawString(g, "HT", bx + 14, byBot + 19, mFont.CENTER);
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

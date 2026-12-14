using System;

namespace Game3
{
        using AssemblyCSharp.Mod.PickMob;
public static class ZeusHudTheme
    {
        public static int Theme = -1;
        public static long thanKhiCdEndMs = 0L;
        public static long planetCdEndMs = 0L;

        // 5 bo giao dien (1..4 khop dung hinh dang + bo cuc 4 mau)
        private static readonly string[] THEME_NAMES = {
            "Mặc định",
            "Hoàng Kim Vân Long",
            "Thanh Long Ngọc",
            "Lôi Thần Tím",
            "Capsule Sci-Fi"
        };
        private static readonly string[] THEME_DIRS = {
            "",
            "/HudTheme/hoangkim/",
            "/HudTheme/thanhlong/",
            "/HudTheme/loithan/",
            "/HudTheme/capsule/"
        };
        private static readonly int[] PILL_BG  = { 0x1E3A5F, 0x163456, 0x125E34, 0x421680, 0x122E4E };
        private static readonly int[] PILL_RIM = { 0xFACC15, 0xF2C14E, 0xD8E2A8, 0xFFB62A, 0x00E4FF };

        private static bool savedOrig = false;
        private static Image oSkill, oSkill2, oFire0, oFire1, oAnalog1, oAnalog2, oPanel, oModMenu;
        private static Image oNextL, oNextL2, oNextR, oNextR2, oFocus, oFocus2;
        private static Image oChat, oChat2, oTanSat, oTanSat2, oKhu, oKhu2;
        private static Image oCap, oCap2, oBt, oBt2, oMd, oMd2, oPea0, oPea1, oPea2, oPea3;
        private static Image imgBtnTK, imgBtnPlanet, imgPillBg, imgPillHl, imgDockUtils, imgPanoBg0;
        private static bool triedPano = false;

        public static void EnsureLoaded()
        {
            if (Theme < 0)
            {
                int saved = Rms.loadRMSInt("zeus_hud_theme");
                Theme = (saved >= 0 && saved < THEME_NAMES.Length) ? saved : 1;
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
            GameScr.info1.addInfo("Đã đổi giao diện: " + GetThemeName(), 0);
        }

        public static void SetThanKhiCooldownSec(int sec)
        {
            thanKhiCdEndMs = (sec <= 0) ? 0L : (mSystem.currentTimeMillis() + (long)sec * 1000L);
        }

        public static void SetPlanetCooldownSec(int sec)
        {
            planetCdEndMs = (sec <= 0) ? 0L : (mSystem.currentTimeMillis() + (long)sec * 1000L);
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
                imgPillBg = null; imgPillHl = null; imgDockUtils = null;
                imgBtnTK = LoadOr("/HudTheme/hoangkim/btn_thankhi.png", oSkill2);
                imgBtnPlanet = LoadOr("/HudTheme/hoangkim/btn_planet.png", oSkill);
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
            imgPillBg = GameCanvas.loadImage(dir + "pill_bg.png");
            imgPillHl = GameCanvas.loadImage(dir + "pill_hl.png");
            imgDockUtils = GameCanvas.loadImage(dir + "dock_utils.png");
            imgBtnTK = LoadOr(dir + "btn_thankhi.png", GameScr.imgSkill2);
            imgBtnPlanet = LoadOr(dir + "btn_planet.png", GameScr.imgSkill);
        }

        // ==================== BO CUC TOA DO V6 (CAN DOI + TRANH NUT TAM GIAC & PET) ====================
        private static void GetCustomLayout(
            out int axL, out int ayL,
            out int axR, out int ayR,
            out int tsX, out int tsY,
            out int kvX, out int kvY,
            out int capX, out int capY,
            out int btX, out int btY,
            out int mdX, out int mdY)
        {
            EnsureLoaded();
            int refW = (GameScr.isAnalog == 1 && GameScr.imgHP3 != null) ? GameScr.imgHP3.getWidth() : (GameScr.imgFire0 != null ? GameScr.imgFire0.getWidth() : 52);
            int tsW = (GameScr.imgTanSat != null) ? GameScr.imgTanSat.getWidth() : 30;
            int btH = (GameScr.imgbongtai != null) ? GameScr.imgbongtai.getHeight() : 28;
            int capW = (GameScr.imgcapsule != null) ? GameScr.imgcapsule.getWidth() : 28;

            if (Theme <= 0)
            {
                axR = GameScr.xHP + 20 - refW - 5;
                ayR = GameScr.yHP + 20 - 6 - (btH + 5) * 2;
                axL = GameScr.xHP + 20 - refW - tsW - 15;
                ayL = ayR;
                tsX = GameScr.xHP + 20 - refW - 5;
                tsY = GameScr.yHP + 20 - 6;
                kvX = GameScr.xHP + 20 - refW - tsW - 15;
                kvY = tsY;
                int ux = 30;
                int uy = 2 * (GameCanvas.h / 3);
                capX = ux; capY = uy;
                btX = ux + 3 + capW; btY = uy;
                mdX = ux + (3 + capW) * 2; mdY = uy;
                return;
            }

            // Tam Joystick moi: (64, GameCanvas.h - 54) -> de bam & keo
            int joyX = 64;
            int joyY = GameCanvas.h - 54;

            if (Theme == 1 || Theme == 2)
            {
                // Hoang Kim & Thanh Long:
                // - Mui ten <- -> kep doi xung 2 ben tam Joystick (+-44px)
                // - Capsule / Bong tai / May do dich phai tranh nut tam giac cam & icon de tu
                axL = joyX - 44; ayL = joyY;
                axR = joyX + 44; ayR = joyY;
                capX = 52; capY = 68;
                btX  = 83; btY  = 68;
                mdX  = 114; mdY = 68;
                tsX = GameScr.xHP - 34; tsY = GameScr.yHP + 14;
                kvX = GameScr.xHP - 68; kvY = GameScr.yHP + 14;
                return;
            }

            if (Theme == 3)
            {
                // Loi Than Tim:
                // - Mui ten <- -> can chinh giua phia tren tam Joystick (+-18px)
                // - Capsule / Bong tai / May do dich phai tranh nut tam giac cam
                axL = joyX - 18; ayL = joyY - 46;
                axR = joyX + 18; ayR = joyY - 46;
                capX = 52; capY = 68;
                btX  = 83; btY  = 68;
                mdX  = 114; mdY = 68;
                kvX = GameScr.xHP - 70; kvY = GameScr.yHP - 44;
                tsX = GameScr.xHP - 36; tsY = GameScr.yHP - 44;
                return;
            }

            // Theme 4: Capsule Sci-Fi:
            // - Cot doc Capsule / Bong tai / May do ha duoi dong ho, khong de chu
            // - Mui ten <- -> can chinh giua phia tren tam Joystick (+-18px)
            axL = joyX - 18; ayL = joyY - 46;
            axR = joyX + 18; ayR = joyY - 46;
            capX = 24; capY = 122;
            btX  = 24; btY  = 152;
            mdX  = 24; mdY  = 182;
            tsX = GameScr.xHP - 44; tsY = GameScr.yHP - 10;
            kvX = GameScr.xHP - 44; kvY = GameScr.yHP + 22;
        }

        // Ve Avatar dau nhan vat that vao o tron ben trai khung HP/KI
        public static void PaintPanelAvatar(mGraphics g)
        {
            EnsureLoaded();
            if (Theme <= 0) return;
            Char me = Char.myCharz();
            if (me != null && me.head >= 0 && GameScr.parts != null && me.head < GameScr.parts.Length && GameScr.parts[me.head] != null)
            {
                Part part = GameScr.parts[me.head];
                int idx = Char.CharInfo[0][0][0];
                if (part.pi != null && idx >= 0 && idx < part.pi.Length)
                {
                    int cx = 19;
                    int cy = 19 + mGraphics.addYWhenOpenKeyBoard;
                    g.setClip(3, 3 + mGraphics.addYWhenOpenKeyBoard, 32, 32);
                    SmallImage.drawSmallImage(g, part.pi[idx].id, cx, cy, 0, mGraphics.HCENTER | mGraphics.VCENTER);
                    g.setClip(0, 0, GameCanvas.w, GameCanvas.h);
                }
            }
        }

        public static void PaintCustomHudButtons(mGraphics g)
        {
            if (Char.myCharz() == null || Char.myCharz().taskMaint == null || Char.myCharz().taskMaint.taskId == 0) return;
            EnsureLoaded();
            int axL, ayL, axR, ayR, tsX, tsY, kvX, kvY, capX, capY, btX, btY, mdX, mdY;
            GetCustomLayout(out axL, out ayL, out axR, out ayR, out tsX, out tsY, out kvX, out kvY, out capX, out capY, out btX, out btY, out mdX, out mdY);

            // Ve khung dock sau Capsule / Bong tai / May do (Hoang Kim, Thanh Long, Capsule Sci-Fi)
            if (imgDockUtils != null && Theme > 0)
            {
                if (Theme == 4)
                    g.drawImage(imgDockUtils, capX, btY, mGraphics.HCENTER | mGraphics.VCENTER);
                else
                    g.drawImage(imgDockUtils, btX, btY, mGraphics.HCENTER | mGraphics.VCENTER);
            }

            // Mui ten next map phai / trai
            g.drawImage((mScreen.keyTouch != 100) ? GameScr.imgnextphai : GameScr.imgnextphai2, axR, ayR, mGraphics.HCENTER | mGraphics.VCENTER);
            g.drawImage((mScreen.keyTouch != 101) ? GameScr.imgnexttrai : GameScr.imgnexttrai2, axL, ayL, mGraphics.HCENTER | mGraphics.VCENTER);

            // Tan sat & Khu vuc
            g.drawImage((!Pk9rPickMob.IsTanSat) ? GameScr.imgTanSat : GameScr.imgTanSat2, tsX, tsY, mGraphics.HCENTER | mGraphics.VCENTER);
            g.drawImage((mScreen.keyTouch != 104) ? GameScr.imgKhuVuc : GameScr.imgKhuVuc2, kvX, kvY, mGraphics.HCENTER | mGraphics.VCENTER);
            int numOffY = (Theme == 1 || Theme == 3) ? 4 : 0;
            int numOffX = (Theme == 2 || Theme == 4) ? 8 : 0;
            mFont.tahoma_7b_white.drawString(g, "" + TileMap.zoneID, kvX + numOffX, kvY - 3 + numOffY, mFont.CENTER);

            // Capsule / Bong tai / May do
            g.drawImage((mScreen.keyTouch != 102) ? GameScr.imgcapsule : GameScr.imgcapsule2, capX, capY, mGraphics.HCENTER | mGraphics.VCENTER);
            g.drawImage((mScreen.keyTouch != 103) ? GameScr.imgbongtai : GameScr.imgbongtai2, btX, btY, mGraphics.HCENTER | mGraphics.VCENTER);
            g.drawImage((mScreen.keyTouch != 105) ? GameScr.imgMayDo : GameScr.imgMayDo2, mdX, mdY, mGraphics.HCENTER | mGraphics.VCENTER);
        }

        public static bool UpdateCustomHudButtons()
        {
            if (Char.myCharz() == null || Char.myCharz().taskMaint == null || Char.myCharz().taskMaint.taskId == 0) return false;
            EnsureLoaded();
            int axL, ayL, axR, ayR, tsX, tsY, kvX, kvY, capX, capY, btX, btY, mdX, mdY;
            GetCustomLayout(out axL, out ayL, out axR, out ayR, out tsX, out tsY, out kvX, out kvY, out capX, out capY, out btX, out btY, out mdX, out mdY);
            bool hit = false;

            int rw = GameScr.imgnextphai.getWidth(), rh = GameScr.imgnextphai.getHeight();
            if (GameCanvas.isPointerHoldIn(axR - rw / 2, ayR - rh / 2, rw, rh))
            {
                mScreen.keyTouch = 100;
                GameCanvas.isPointerJustDown = false;
                hit = true;
                if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
                {
                    LoadMapNhanh.LoadMap(2);
                    GameCanvas.isPointerClick = (GameCanvas.isPointerJustDown = (GameCanvas.isPointerJustRelease = false));
                }
            }

            int lw = GameScr.imgnexttrai.getWidth(), lh = GameScr.imgnexttrai.getHeight();
            if (GameCanvas.isPointerHoldIn(axL - lw / 2, ayL - lh / 2, lw, lh))
            {
                mScreen.keyTouch = 101;
                GameCanvas.isPointerJustDown = false;
                hit = true;
                if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
                {
                    LoadMapNhanh.LoadMap(0);
                    GameCanvas.isPointerClick = (GameCanvas.isPointerJustDown = (GameCanvas.isPointerJustRelease = false));
                }
            }

            int tsw = GameScr.imgTanSat.getWidth(), tsh = GameScr.imgTanSat.getHeight();
            if (GameCanvas.isPointerHoldIn(tsX - tsw / 2 - 6, tsY - tsh / 2 - 6, tsw + 12, tsh + 12))
            {
                GameCanvas.isPointerJustDown = false;
                hit = true;
                if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
                {
                    if (Pk9rPickMob.IsTanSat)
                    {
                        Pk9rPickMob.IsTanSat = false;
                        Pk9rPickMob.TypeMobsTanSat.Clear();
                        Pk9rPickMob.IdMobsTanSat.Clear();
                        GameScr.info1.addInfo("Tự động đánh quái: Tắt", 0);
                    }
                    else
                    {
                        OpenTanSatMenu();
                        GameCanvas.clearAllPointerEvent();
                    }
                    GameCanvas.isPointerClick = (GameCanvas.isPointerJustDown = (GameCanvas.isPointerJustRelease = false));
                }
            }

            int kvw = GameScr.imgKhuVuc.getWidth(), kvh = GameScr.imgKhuVuc.getHeight();
            if (GameCanvas.isPointerHoldIn(kvX - kvw / 2, kvY - kvh / 2, kvw, kvh))
            {
                mScreen.keyTouch = 104;
                GameCanvas.isPointerJustDown = false;
                hit = true;
                if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
                {
                    Service.gI().openUIZone();
                    GameCanvas.panel.setTypeZone();
                    GameCanvas.panel.show();
                    GameCanvas.isPointerClick = (GameCanvas.isPointerJustDown = (GameCanvas.isPointerJustRelease = false));
                }
            }

            int uw = GameScr.imgcapsule.getWidth(), uh = GameScr.imgcapsule.getHeight();
            if (GameCanvas.isPointerHoldIn(capX - uw / 2, capY - uh / 2, uw, uh))
            {
                mScreen.keyTouch = 102;
                GameCanvas.isPointerJustDown = false;
                hit = true;
                if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
                {
                    VuDang.Capsule();
                    GameCanvas.isPointerClick = (GameCanvas.isPointerJustDown = (GameCanvas.isPointerJustRelease = false));
                }
            }
            if (GameCanvas.isPointerHoldIn(btX - uw / 2, btY - uh / 2, uw, uh))
            {
                mScreen.keyTouch = 103;
                GameCanvas.isPointerJustDown = false;
                hit = true;
                if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
                {
                    GameScr.xbongtai();
                    GameCanvas.isPointerClick = (GameCanvas.isPointerJustDown = (GameCanvas.isPointerJustRelease = false));
                }
            }
            if (GameCanvas.isPointerHoldIn(mdX - uw / 2, mdY - uh / 2, uw, uh))
            {
                mScreen.keyTouch = 105;
                GameCanvas.isPointerJustDown = false;
                hit = true;
                if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
                {
                    GameScr.MayDo();
                    GameCanvas.isPointerClick = (GameCanvas.isPointerJustDown = (GameCanvas.isPointerJustRelease = false));
                }
            }
            return hit;
        }

        // Ve nut KHU / MIC / LOA goc tren phai bang hinh dieu khac tu 4 mau
        public static void DrawTopPill(mGraphics g, int x, int y, int w, int h, string label, bool highlight)
        {
            EnsureLoaded();
            Image pill = highlight ? imgPillHl : imgPillBg;
            if (pill != null && Theme > 0)
            {
                g.drawImage(pill, x, y, 0);
                mFont.tahoma_7b_white.drawString(g, label, x + w / 2, y + 4, mFont.CENTER);
                return;
            }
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

        // Ve nen toan canh Tien Hiep BG0 phu kin 100% man hinh (moi ty le dien thoai)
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
            int drawH = GameCanvas.h + 2;
            int drawW = (pw * drawH + ph - 1) / ph;
            if (drawW < 64) drawW = 64;
            int offX = -((GameScr.cmx / 6) % drawW);
            if (offX > 0) offX -= drawW;
            for (int x = offX; x < GameCanvas.w + drawW; x += drawW)
            {
                g.drawImageScale(imgPanoBg0, x, -1, drawW + 1, drawH, 0);
            }
            return true;
        }

        private static int ownerId, captured=-1;
        private static long lastSync;
        private static readonly int[] unlock={1,50,99};
        public static void SyncSoulBar()
        {
            captured=-1;
            Char me=Char.myCharz();
            if(me==null || me.charID==0)return;
            long now=mSystem.currentTimeMillis();
            if(ownerId!=me.charID){
                ownerId=me.charID;
                ZeusHonHoanScr.cd3EndMs=ZeusHonHoanScr.cd6EndMs=ZeusHonHoanScr.cd9EndMs=ZeusHonHoanScr.cd10EndMs=thanKhiCdEndMs=0;
                lastSync=0;
            }
            if(now-lastSync<1000)return;
            lastSync=now;
            ZeusHonHoanScr.sendAction(17,0);
        }
        private static long Left(int k)
        {
            long end=k==0?ZeusHonHoanScr.cd3EndMs:k==1?ZeusHonHoanScr.cd6EndMs:k==2?ZeusHonHoanScr.cd9EndMs:k==4?thanKhiCdEndMs:k==5?ZeusHonHoanScr.cd10EndMs:0;
            return System.Math.Max(0L,(end-mSystem.currentTimeMillis()+999)/1000);
        }
        private static void GetExtraBtnCoords(out int bx, out int byTop, out int byBot, out int sz)
        {
            sz = 28;
            int step = (GameScr.wSkill > 0) ? GameScr.wSkill : 32;
            int minX = 0, minY = GameCanvas.h - 72, maxY = GameCanvas.h - 40;
            if (GameScr.xS != null && GameScr.xS.Length > 0)
            {
                minX = 9999; minY = 9999; maxY = -9999;
                for (int i = 0; i < GameScr.xS.Length; i++)
                {
                    if (GameScr.xS[i] < minX) minX = GameScr.xS[i];
                    if (GameScr.yS[i] < minY) minY = GameScr.yS[i];
                    if (GameScr.yS[i] > maxY) maxY = GameScr.yS[i];
                }
                if (minY == maxY) minY = maxY - 32;
            }
            bx = GameScr.xSkill + minX - step;
            if (bx < 4) bx = 4;
            byTop = minY;
            byBot = maxY;
        }

        public static void PaintExtraSkillButtons(mGraphics g)
        {
            EnsureLoaded();
            if (!GameCanvas.isTouch || GameScr.gI().isPaintUI()) return;
            int bx, byTop, byBot, sz;
            GetExtraBtnCoords(out bx, out byTop, out byBot, out sz);

            // 1. Nut Ky nang chu dong Than Khi (dat hang duoi byBot thay vi tri nut skill 13 cu)
            if (imgBtnTK != null) g.drawImage(imgBtnTK, bx - 1, byBot - 1, 0);
            Char me = Char.myCharz();
            if (me != null && me.arrItemBody != null && me.arrItemBody.Length > 15 && me.arrItemBody[15] != null && me.arrItemBody[15].template != null)
            {
                int tkId = me.arrItemBody[15].template.id;
                if (tkId >= 2103 && tkId <= 2107)
                    SmallImage.drawSmallImage(g, (short)(32760 + (tkId - 2103)), bx + 13, byBot + 13, 0, mGraphics.VCENTER | mGraphics.HCENTER);
            }
            long remMs = thanKhiCdEndMs - mSystem.currentTimeMillis();
            if (remMs > 0L)
            {
                g.setColor(0x000000, 0.55f);
                g.fillRect(bx, byBot, sz - 2, sz - 2);
                mFont.tahoma_7b_yellow.drawString(g, "" + ((remMs + 999L) / 1000L), bx + 13, byBot + 8, mFont.CENTER);
            }

            // 2. V18: Bo nut Vo Hon don le cu & bo 3 nut Hon Ky 3/6/9 ->
            //    Nut Bat/Tat Hon Hoan giu nguyen o (hhX, byBot);
            //    3 nut Ky Nang Vo Hon 1, 2, 3 the cho chinh xac 3 o tren (slots 3, 6, 9), + Than Ky 10 neu co!
            int hhX = bx - ((GameScr.wSkill > 0) ? GameScr.wSkill : 32);
            if (hhX >= 4)
            {
                Image hhBtn = ZeusHonHoanVfx.GetTex(ZeusHonHoanScr.myEnabled ? "btn_hh_on" : "btn_hh_off");
                if (hhBtn != null) g.drawImage(hhBtn, hhX, byBot, 0);
                else
                {
                    g.setColor(ZeusHonHoanScr.myEnabled ? 0xD97706 : 0x374151, 0.85f);
                    g.fillRect(hhX, byBot, sz - 2, sz - 2);
                    mFont.tahoma_7b_white.drawString(g, "HH", hhX + 13, byBot + 8, mFont.CENTER);
                }

                long nowMs = mSystem.currentTimeMillis();
                int drawn = 0;

                // 3 nut Ky Nang Vo Hon 1, 2, 3 (the cho 3 nut Hon Hoan 3, 6, 9)
                if (ZeusHonHoanScr.myEnabled && ZeusVoHonScr.myVoHonId > 0)
                {
                    int[] vhSlots = { 3, 6, 9 };
                    int[] vhReqLv = { 1, 50, 99 };
                    long[] vhCd = { ZeusHonHoanScr.cd3EndMs, ZeusHonHoanScr.cd6EndMs, ZeusHonHoanScr.cd9EndMs };
                    int[] tierBgCol = { 0x0EA5E9, 0xA855F7, 0xF59E0B };
                    Image vhSkImg = ZeusVoHonVfx.GetVoHonImg(ZeusVoHonScr.myVoHonId);
                    int curLv = System.Math.Max(1, ZeusVoHonScr.mySoulLevel);
                    for (int k = 0; k < 3; k++)
                    {
                        if (curLv < vhReqLv[k]) continue;
                        int kx = hhX;
                        int ky = byTop - drawn * 28;
                        if (ky < 4) break;

                        if (imgBtnPlanet != null) g.drawImage(imgBtnPlanet, kx - 1, ky - 1, 0);
                        else
                        {
                            g.setColor(0x0F172A, 0.90f);
                            g.fillRect(kx, ky, 26, 26);
                            g.setColor(tierBgCol[k], 0.95f);
                            g.drawRect(kx, ky, 26, 26);
                        }
                        if (vhSkImg != null)
                        {
                            g.drawImageScale(vhSkImg, kx + 2, ky + 2, 22, 22, 0);
                        }
                        else
                        {
                            mFont.tahoma_7b_yellow.drawString(g, "V" + (k + 1), kx + 13, ky + 7, mFont.CENTER);
                        }
                        // Nhan so bac skill (1 / 2 / 3) goc phai duoi
                        g.setColor(0x000000, 0.78f);
                        g.fillRect(kx + 16, ky + 15, 10, 11);
                        g.setColor(tierBgCol[k], 0.95f);
                        g.drawRect(kx + 16, ky + 15, 10, 11);
                        mFont.tahoma_7b_yellow.drawString(g, "" + (k + 1), kx + 21, ky + 15, mFont.CENTER);

                        long rMs = vhCd[k] - nowMs;
                        if (rMs > 0L)
                        {
                            g.setColor(0x000000, 0.58f);
                            g.fillRect(kx + 1, ky + 1, 24, 24);
                            mFont.tahoma_7b_yellow.drawString(g, "" + ((rMs + 999L) / 1000L), kx + 13, ky + 7, mFont.CENTER);
                        }
                        drawn++;
                    }
                }

                // Giu lai Than Ky 10 (Vong 10 Thanh Than) neu da bat Hon Hoan & co Vong 10
                if (ZeusHonHoanScr.myEnabled && ZeusHonHoanScr.myRings[9] > 0)
                {
                    int kx = hhX;
                    int ky = byTop - drawn * 28;
                    if (ky >= 4)
                    {
                        Image hkImg = ZeusHonHoanVfx.GetTex("hk_10");
                        if (hkImg != null) g.drawImage(hkImg, kx + 1, ky + 1, 0);
                        else
                        {
                            g.setColor(0xD97706, 0.90f);
                            g.fillRect(kx, ky, 24, 24);
                            mFont.tahoma_7b_yellow.drawString(g, "10", kx + 12, ky + 7, mFont.CENTER);
                        }
                        long rMs = ZeusHonHoanScr.cd10EndMs - nowMs;
                        if (rMs > 0L)
                        {
                            g.setColor(0x000000, 0.58f);
                            g.fillRect(kx + 1, ky + 1, 24, 24);
                            mFont.tahoma_7b_yellow.drawString(g, "" + ((rMs + 999L) / 1000L), kx + 13, ky + 7, mFont.CENTER);
                        }
                    }
                }
            }
        }

        // Half-open bounds give adjacent rows disjoint touch targets.
        private static int SoulHit(int px,int py)
        {
            int bx,top,bottom,size;
            GetExtraBtnCoords(out bx,out top,out bottom,out size);
            int x=bx-(GameScr.wSkill>0?GameScr.wSkill:32);
            if(py>=bottom && py<bottom+size){
                if(px>=bx && px<bx+size)return 4;
                if(x>=4 && px>=x && px<x+size)return 3;
            }
            if(x<4 || px<x-1 || px>=x+27 || !ZeusHonHoanScr.myEnabled)return -1;
            int y=top;
            if(ZeusVoHonScr.myVoHonId>0){
                int level=System.Math.Max(1,ZeusVoHonScr.mySoulLevel);
                for(int k=0;k<3 && level>=unlock[k] && y>=4;k++,y-=28)
                    if(py>=y-1 && py<y+27)return k;
            }
            return y>=4 && py>=y-1 && py<y+27 && ZeusHonHoanScr.myRings[9]>0?5:-1;
        }

        public static bool UpdateExtraSkillButtons()
        {
            EnsureLoaded();
            if(!GameCanvas.isTouch || GameScr.gI().isPaintUI()){captured=-1;return false;}
            if(GameCanvas.isPointerJustDown)captured=SoulHit(GameCanvas.pxFirst,GameCanvas.pyFirst);
            if(!GameCanvas.isPointerDown && !GameCanvas.isPointerJustRelease && !GameCanvas.isPointerJustDown){captured=-1;return false;}
            if(captured<0 && GameCanvas.isPointerJustRelease)captured=SoulHit(GameCanvas.pxFirst,GameCanvas.pyFirst);
            if(captured<0)return false;
            GameCanvas.isPointerJustDown=false;
            GameScr.gI().isPointerDowning=false;
            if(!GameCanvas.isPointerJustRelease)return true;
            int slot=captured;
            captured=-1;
            bool tap=SoulHit(GameCanvas.pxFirst,GameCanvas.pyFirst)==slot && SoulHit(GameCanvas.px,GameCanvas.py)==slot;
            GameCanvas.clearAllPointerEvent();
            if(!tap || Left(slot)>0)return true;
            if(slot==4)ZeusThanKhiScr.sendAction(4,0);
            else if(slot==3)ZeusHonHoanScr.sendAction(1,0);
            else ZeusHonHoanScr.sendAction(3,(sbyte)(slot==5?10:3*(slot+1)));
            return true;
        }

        private class TanSatMenuHandler : IActionListener
        {
            public static readonly TanSatMenuHandler gI = new TanSatMenuHandler();
            public void perform(int idAction, object p)
            {
                if (idAction == 9001)
                {
                    // Tan sat tat ca quai trong map
                    Pk9rPickMob.TypeMobsTanSat.Clear();
                    Pk9rPickMob.IdMobsTanSat.Clear();
                    Pk9rPickMob.IsTanSat = true;
                    GameScr.info1.addInfo("Tàn sát: Tất cả quái trong map", 0);
                }
                else if (idAction == 9002)
                {
                    // Mo danh sach quai dang co trong map de chon 1 loai
                    MyVector v = new MyVector();
                    System.Collections.Generic.List<int> seen = new System.Collections.Generic.List<int>();
                    for (int i = 0; i < GameScr.vMob.size(); i++)
                    {
                        Mob m = (Mob)GameScr.vMob.elementAt(i);
                        if (m == null || m.templateId <= 0) continue;
                        if (seen.Contains(m.templateId)) continue;
                        seen.Add(m.templateId);
                        string mName = (m.getTemplate() != null && !string.IsNullOrEmpty(m.getTemplate().name))
                            ? m.getTemplate().name
                            : ("Quái #" + m.templateId);
                        v.addElement(new Command(mName, gI, 9100 + m.templateId, mName));
                    }
                    if (v.size() == 0)
                    {
                        GameScr.info1.addInfo("Map này hiện không có quái để chọn!", 0);
                        return;
                    }
                    GameCanvas.menu.startAt(v, 3);
                }
                else if (idAction >= 9100 && idAction < 9900)
                {
                    int tid = idAction - 9100;
                    string mName = (p is string) ? (string)p : ("Quái #" + tid);
                    Pk9rPickMob.IdMobsTanSat.Clear();
                    Pk9rPickMob.TypeMobsTanSat.Clear();
                    Pk9rPickMob.TypeMobsTanSat.Add(tid);
                    Pk9rPickMob.IsTanSat = true;
                    GameScr.info1.addInfo("Tàn sát 1 loại: " + mName, 0);
                }
            }
        }

        public static void OpenTanSatMenu()
        {
            MyVector v = new MyVector();
            v.addElement(new Command("Tàn sát\ntất cả", TanSatMenuHandler.gI, 9001, null));
            v.addElement(new Command("Tàn sát\n1 loại quái", TanSatMenuHandler.gI, 9002, null));
            GameCanvas.menu.startAt(v, 3);
        }
    }
}

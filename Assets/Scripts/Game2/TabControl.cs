namespace Game2
{
    using System;
    using System.Linq;
    using UnityEngine.SceneManagement;

    public class TabControll : mScreen
    {
        private static TabControll _Instance;
        public static TabControll Instance => _Instance ?? (_Instance = new TabControll());

        public TabControll()
        {
            initCommand();
        }

        private static bool _selectTab;
        public static bool selectTab { get => _selectTab; set => _selectTab = value; }

        private static bool _isShow = true;
        public static bool isShow { get => _isShow; set => _isShow = value; }

        private static sbyte tabIndex = 0;
        private static TabCommand firstCommand;
        private static Image imgHudBoss;
        private static Image imgHudVoHon;
        private static int vhX, vhY;
        private static bool showVhHhMenu = false;
        private static Image imgBossHpFrame;
        private static int bossX, bossY;

        private static TabCommand[] TransferTab = Enumerable.Range(0, 3)
              .Select(i => new TabCommand((i + 1).ToString(), () => TransferTabIndex((sbyte)(i - 1))))
              .ToArray();

        private static string[] SceneNames = new string[] { "NROL", "NRO2", "NRO3" };
        private static TabType[] tabTypes = new TabType[] { TabType.Tab1, TabType.Tab2, TabType.Tab3 };

        private static void LoadDragonHudIcons()
        {
            try
            {
                Image mIco = GameCanvas.loadImage("/ZeusUI/hud_menu.png");
                if (mIco != null) GameScr.imgModMenu = mIco;
                Image tIco = GameCanvas.loadImage("/ZeusUI/hud_tab.png");
                if (tIco != null)
                {
                    TabCommand.menu = tIco;
                    TabCommand.menu1 = tIco;
                }
                if (imgHudBoss == null) imgHudBoss = GameCanvas.loadImage("/ZeusUI/hud_boss.png");
                if (imgHudVoHon == null) imgHudVoHon = GameCanvas.loadImage("/ZeusUI/hud_vohon.png");
                if (imgBossHpFrame == null) imgBossHpFrame = GameCanvas.loadImage("/ZeusUI/boss_hp_frame.png");
            }
            catch { }
        }

        private static void initCommand()
        {
            LoadDragonHudIcons();
            int menuW = (GameScr.imgModMenu != null) ? GameScr.imgModMenu.getWidth() : 28;
            int tabW = (TabCommand.menu != null) ? TabCommand.menu.getWidth() : 28;
            int x_menu = 160 + menuW + 4;
            firstCommand = new TabCommand("Tab 1", () => showTabSelect());
            firstCommand.x = x_menu;
            firstCommand.y = 0;

            bossX = x_menu + tabW + 4;
            bossY = 0;
            int bossW = (imgHudBoss != null) ? imgHudBoss.getWidth() : 28;
            vhX = bossX + bossW + 4;
            vhY = 0;

            for (int i = 0; i < TransferTab.Length; i++)
            {
                TransferTab[i].x = x_menu + i * (tabW + 2);
                TransferTab[i].y = tabW + 2;
            }
        }

        private static string FormatBossHp(BigDouble hp) { return NinjaUtil.NumberText(hp); }
		private static string FormatBossHp(double hp)
        {
            if (hp < 0) hp = 0;
            if (hp >= 1e12)
            {
                int exp = (int)System.Math.Floor(System.Math.Log10(hp));
                double mant = hp / System.Math.Pow(10.0, exp);
                return mant.ToString("0.00").Replace('.', ',') + "x10^" + exp;
            }
            if (hp >= 1e9) return (hp / 1e9).ToString("0.00").Replace('.', ',') + " Tỷ";
            if (hp >= 1e6) return (hp / 1e6).ToString("0.00").Replace('.', ',') + " Tr";
            if (hp >= 1e3) return (hp / 1e3).ToString("0.0").Replace('.', ',') + "K";
            return ((long)hp).ToString();
        }

        private static void paintBossHpBar(mGraphics g)
        {
            try
            {
                Char me = Char.myCharz();
                if (me == null || me.charFocus == null) return;
                Char target = me.charFocus;
                // Chỉ hiện khi đang chỉ vào Boss (không phải người chơi / đệ tử)
                if (target.charID >= 0 || target.isPet || target.cHPFull <= 0) return;
                if (target.charID == -me.charID || target.isMiniPet || target.cTypePk == 0) return;
                if (target.cName != null && (target.cName.IndexOf("Đệ", System.StringComparison.OrdinalIgnoreCase) >= 0 || target.cName.IndexOf("Pet", System.StringComparison.OrdinalIgnoreCase) >= 0)) return;
                if (target.cName == null || target.cName.Length == 0 || target.cName.StartsWith("$")) return;

                BigDouble hp = target.cHP < 0 ? BigDouble.Zero : target.cHP;
                BigDouble hpMax = target.cHPFull;
                double ratio = hpMax > 0 ? (double)(hp / hpMax) : 0;
                if (ratio < 0) ratio = 0;
                if (ratio > 1) ratio = 1;
                int pct = (int)System.Math.Round(ratio * 100.0);

                int barW = 216;
                int barH = 72;
                int bx = (GameCanvas.w - barW) / 2;
                int by = 22; // Dịch xuống dưới 1 chút cho thoáng HUD trên

                if (imgBossHpFrame == null) imgBossHpFrame = GameCanvas.loadImage("/ZeusUI/boss_hp_frame.png");
                if (imgBossHpFrame != null)
                {
                    g.drawImage(imgBossHpFrame, bx, by, 0);

                    // Vẽ thanh máu đỏ phát sáng khớp rãnh trong khung (x: +50..+200, y: +37..+47)
                    int trackX = bx + 50;
                    int trackY = by + 37;
                    int trackW = 150;
                    int trackH = 10;
                    int fillW = (int)System.Math.Round(trackW * ratio);
                    if (fillW > 0)
                    {
                        g.setColor(0x9E1414);
                        g.fillRect(trackX, trackY, fillW, trackH);
                        g.setColor(0xDC2626);
                        g.fillRect(trackX, trackY + 1, fillW, trackH - 3);
                        g.setColor(0xFF6B4A);
                        g.fillRect(trackX, trackY + 1, fillW, 2);
                        if (fillW < trackW)
                        {
                            g.setColor(0xFFE066);
                            g.fillRect(trackX + fillW - 1, trackY, 2, trackH);
                        }
                    }

                    // Tên Boss nổi bật phía trên bảng BOSS (kèm viền bóng tối cho dễ đọc)
                    string bName = target.cName;
                    if (bName.Length > 24) bName = bName.Substring(0, 23) + "..";
                    mFont.tahoma_7b_dark.drawString(g, bName, bx + 122, by + 6, mFont.CENTER);
                    mFont.tahoma_7b_yellow.drawString(g, bName, bx + 121, by + 5, mFont.CENTER);

                    // Chỉ số HP / MaxHP (XX%) căn giữa bên trong thanh máu
                    string hpTxt = FormatBossHp(hp) + " / " + FormatBossHp(hpMax) + " (" + pct + "%)";
                    mFont.tahoma_7b_dark.drawString(g, hpTxt, trackX + trackW / 2 + 1, trackY, mFont.CENTER);
                    mFont.tahoma_7b_white.drawString(g, hpTxt, trackX + trackW / 2, trackY - 1, mFont.CENTER);
                }
            }
            catch { }
        }

        private static bool IsInGame()
        {
            return GameCanvas.currentScreen != null && GameCanvas.currentScreen == GameScr.gI() && Char.myCharz() != null;
        }

        public override void paint(mGraphics g)
        {
            if (!isShow) return;
            if (imgHudBoss == null || imgHudVoHon == null || imgBossHpFrame == null) LoadDragonHudIcons();
            firstCommand.paint(g);
            if (IsInGame())
            {
                if (imgHudBoss != null)
                {
                    g.drawImage(imgHudBoss, bossX, bossY);
                }
                else
                {
                    ZeusUI.DrawDragonBtn(g, bossX, bossY + 2, 28, 24, 1, "BOSS");
                }
                int curBossW = (imgHudBoss != null) ? imgHudBoss.getWidth() : 28;
                vhX = bossX + curBossW + 4;
                vhY = bossY;
                if (imgHudVoHon != null)
                {
                    g.drawImage(imgHudVoHon, vhX, vhY);
                }
                else
                {
                    ZeusUI.DrawDragonBtn(g, vhX, vhY + 2, 28, 24, 1, "VH");
                }
                if (ZeusVoHonScr.mySoulLevel > 0)
                {
                    int vwDraw = (imgHudVoHon != null) ? imgHudVoHon.getWidth() : 28;
                    int vhDraw = (imgHudVoHon != null) ? imgHudVoHon.getHeight() : 28;
                    mFont.tahoma_7b_yellow.drawString(g, "L" + ZeusVoHonScr.mySoulLevel, vhX + vwDraw / 2, vhY + vhDraw - 9, mFont.CENTER);
                }
                if (showVhHhMenu)
                {
                    int vhDraw = (imgHudVoHon != null) ? imgHudVoHon.getHeight() : 28;
                    int mx = vhX - 18;
                    if (mx < 4) mx = 4;
                    int my = vhY + vhDraw + 4;
                    int mw = 92;
                    int mh = 54;
                    g.setColor(0x0B1220, 0.94f);
                    g.fillRect(mx, my, mw, mh);
                    g.setColor(0xF59E0B, 0.95f);
                    g.drawRect(mx, my, mw, mh);
                    ZeusUI.DrawDragonBtn(g, mx + 4, my + 4, mw - 8, 21, 1, "VÕ HỒN");
                    ZeusUI.DrawDragonBtn(g, mx + 4, my + 29, mw - 8, 21, 2, "HỒN HOÀN");
                }
            }
            paintTab(g);
            if (IsInGame())
            {
                paintBossHpBar(g);
            }
            base.paint(g);
        }

        private void paintTab(mGraphics g)
        {
            if (!selectTab) return;
            foreach (var cmd in TransferTab)
            {
                cmd.paint(g);
            }
        }

        private static void TransferTabIndex(sbyte index)
        {
            Sound.stopTabAudio();
            ZeusVoiceHud.StopAllOnTabSwitch();
            tabIndex = (sbyte)(index + 1);
            SceneManager.LoadScene(SceneNames[index + 1]);
            TabManagement.tab = (global::TabType)tabTypes[index + 1];
            _selectTab = false;
        }

        private static void showTabSelect()
        {
            _selectTab = !_selectTab;
        }

        public bool isPointerHoldInTab()
        {
            if (!isShow) return false;
            if (firstCommand.isPointerInside())
            {
                firstCommand.Invoke();
                return true;
            }
            if (IsInGame())
            {
                int bw = (imgHudBoss != null) ? imgHudBoss.getWidth() : 28;
                int bh = (imgHudBoss != null) ? imgHudBoss.getHeight() : 28;
                if (GameCanvas.isPointerHoldIn(bossX - 3, bossY - 3, bw + 6, bh + 6))
                {
                    if (GameCanvas.isPointerJustRelease)
                    {
                        showVhHhMenu = false;
                        GameCanvas.clearAllPointerEvent();
                        ZeusBossInfoScr.open();
                        return true;
                    }
                    GameCanvas.isPointerJustDown = false;
                    GameScr.gI().isPointerDowning = false;
                    return false;
                }
                int vw = (imgHudVoHon != null) ? imgHudVoHon.getWidth() : 28;
                int vh = (imgHudVoHon != null) ? imgHudVoHon.getHeight() : 28;
                if (showVhHhMenu)
                {
                    int mx = vhX - 18;
                    if (mx < 4) mx = 4;
                    int my = vhY + vh + 4;
                    int mw = 92;
                    int mh = 54;
                    if (GameCanvas.isPointerHoldIn(mx + 2, my + 2, mw - 4, 24))
                    {
                        if (GameCanvas.isPointerJustRelease)
                        {
                            showVhHhMenu = false;
                            GameCanvas.clearAllPointerEvent();
                            ZeusVoHonScr.open();
                            return true;
                        }
                        GameCanvas.isPointerJustDown = false;
                        GameScr.gI().isPointerDowning = false;
                        return false;
                    }
                    if (GameCanvas.isPointerHoldIn(mx + 2, my + 27, mw - 4, 24))
                    {
                        if (GameCanvas.isPointerJustRelease)
                        {
                            showVhHhMenu = false;
                            GameCanvas.clearAllPointerEvent();
                            ZeusHonHoanScr.open();
                            return true;
                        }
                        GameCanvas.isPointerJustDown = false;
                        GameScr.gI().isPointerDowning = false;
                        return false;
                    }
                    if (GameCanvas.isPointerHoldIn(mx, my, mw, mh))
                    {
                        if (GameCanvas.isPointerJustRelease)
                        {
                            GameCanvas.clearAllPointerEvent();
                            return true;
                        }
                        GameCanvas.isPointerJustDown = false;
                        GameScr.gI().isPointerDowning = false;
                        return false;
                    }
                }
                if (GameCanvas.isPointerHoldIn(vhX - 3, vhY - 3, vw + 6, vh + 6))
                {
                    if (GameCanvas.isPointerJustRelease)
                    {
                        showVhHhMenu = !showVhHhMenu;
                        GameCanvas.clearAllPointerEvent();
                        return true;
                    }
                    GameCanvas.isPointerJustDown = false;
                    GameScr.gI().isPointerDowning = false;
                    return false;
                }
                if (showVhHhMenu && GameCanvas.isPointerJustRelease)
                {
                    showVhHhMenu = false;
                }
            }
            if (selectTab)
            {
                foreach (var cmd in TransferTab)
                {
                    if (cmd.isPointerInside())
                    {
                        cmd.Invoke();
                        return true;
                    }
                }
            }
            return false;
        }
    }
}

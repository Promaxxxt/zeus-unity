namespace Game3
{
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
                if (tIco != null) TabCommand.menu = tIco;
                if (imgHudBoss == null) imgHudBoss = GameCanvas.loadImage("/ZeusUI/hud_boss.png");
            }
            catch { }
        }

        private static void initCommand()
        {
            LoadDragonHudIcons();
            int menuW = (GameScr.imgModMenu != null) ? GameScr.imgModMenu.getWidth() : 28;
            int tabW = (TabCommand.menu != null) ? TabCommand.menu.getWidth() : 28;
            int x_menu = 160 + menuW + 4;
            firstCommand = new TabCommand("Tab 3", () => showTabSelect());
            firstCommand.x = x_menu;
            firstCommand.y = 0;

            bossX = x_menu + tabW + 4;
            bossY = 0;

            for (int i = 0; i < TransferTab.Length; i++)
            {
                TransferTab[i].x = x_menu + i * (tabW + 2);
                TransferTab[i].y = tabW + 2;
            }
        }

        private static string FormatSciHp(double v)
        {
            if (v < 0) v = 0;
            if (v >= 1e12)
            {
                int exp = (int)System.Math.Floor(System.Math.Log10(v));
                double mant = v / System.Math.Pow(10.0, exp);
                return mant.ToString("0.00").Replace('.', ',') + "x10^" + exp;
            }
            if (v >= 1e9) return (v / 1e9).ToString("0.00").Replace('.', ',') + " Tỷ";
            if (v >= 1e6) return (v / 1e6).ToString("0.00").Replace('.', ',') + " Tr";
            if (v >= 1e3) return (v / 1e3).ToString("0.0").Replace('.', ',') + "K";
            return ((long)v).ToString();
        }

        private static void PaintBossHpBar(mGraphics g)
        {
            try
            {
                Char me = Char.myCharz();
                if (me == null) return;
                Char cf = me.charFocus;
                if (cf == null || cf.charID >= 0 || cf.isPet || cf.cHPFull <= 0) return;
                if (string.IsNullOrEmpty(cf.cName) || cf.cName.StartsWith("$")) return;

                int bw = 196, bh = 30;
                int bx = (GameCanvas.w - bw) / 2;
                int by = 4;

                // Dragon Ball Gold-Tech Dark Frame
                g.setColor(0x1B140C); g.fillRect(bx, by, bw, bh);
                g.setColor(0xD9A438); g.fillRect(bx + 1, by + 1, bw - 2, bh - 2);
                g.setColor(0x182529); g.fillRect(bx + 2, by + 2, bw - 4, bh - 4);

                // Boss Name + Percent
                double hp = cf.cHP < 0 ? 0 : cf.cHP;
                double hpMax = cf.cHPFull > 0 ? cf.cHPFull : 1;
                double ratio = hp / hpMax;
                if (ratio < 0) ratio = 0;
                if (ratio > 1) ratio = 1;
                int pct = (int)(ratio * 100.0);

                string bName = cf.cName;
                if (bName.Length > 20) bName = bName.Substring(0, 19) + "..";
                mFont.tahoma_7b_yellow.drawString(g, bName, bx + 6, by + 3, mFont.LEFT);
                mFont.tahoma_7b_white.drawString(g, pct + "%", bx + bw - 6, by + 3, mFont.RIGHT);

                // Crimson HP Bar
                int barX = bx + 5, barY = by + 15, barW = bw - 10, barH = 11;
                g.setColor(0x0D1417); g.fillRect(barX, barY, barW, barH);
                g.setColor(0x4A3718); g.drawRect(barX, barY, barW - 1, barH - 1);
                int fillW = (int)((barW - 2) * ratio);
                if (fillW > 0)
                {
                    g.setColor(0xC62818); g.fillRect(barX + 1, barY + 1, fillW, barH - 2);
                    g.setColor(0xEE4B32); g.fillRect(barX + 1, barY + 1, fillW, 3);
                }

                string hpTxt = FormatSciHp(hp) + " / " + FormatSciHp(hpMax);
                mFont.tahoma_7_white.drawString(g, hpTxt, bx + bw / 2, barY, mFont.CENTER);
            }
            catch { }
        }

        public override void paint(mGraphics g)
        {
            if (!isShow) return;
            if (imgHudBoss == null) LoadDragonHudIcons();
            firstCommand.paint(g);
            // Draw BOSS HUD button right next to Tab 1
            if (imgHudBoss != null)
            {
                g.drawImage(imgHudBoss, bossX, bossY);
            }
            else
            {
                ZeusUI.DrawDragonBtn(g, bossX, bossY + 2, 28, 24, 1, "BOSS");
            }
            paintTab(g);
            PaintBossHpBar(g);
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
            int bw = (imgHudBoss != null) ? imgHudBoss.getWidth() : 28;
            int bh = (imgHudBoss != null) ? imgHudBoss.getHeight() : 28;
            if (GameCanvas.isPointerHoldIn(bossX, bossY, bw, bh))
            {
                GameCanvas.isPointerJustRelease = false;
                ZeusBossInfoScr.open();
                return true;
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

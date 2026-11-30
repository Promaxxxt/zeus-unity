namespace Game1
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
            firstCommand = new TabCommand("Tab 1", () => showTabSelect());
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

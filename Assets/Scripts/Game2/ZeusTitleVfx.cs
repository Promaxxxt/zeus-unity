using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game2
{
    public static class ZeusTitleVfx
    {
        public struct TitleState
        {
            public int mask1_4;
            public int vipTier5;
            public int hvTier6;
            public int hhTier7;
        }

        private static readonly Dictionary<int, TitleState> playerTitles = new Dictionary<int, TitleState>();
        private static readonly Dictionary<string, Image> texCache = new Dictionary<string, Image>();

        public static void SetPlayerTitleMask(int charId, int mask)
        {
            SetPlayerTitles(charId, mask, 0, 0, 0);
        }

        public static void SetPlayerTitles(int charId, int mask1_4, int vipTier5, int hvTier6, int hhTier7)
        {
            if (mask1_4 == 0 && vipTier5 <= 0 && hvTier6 <= 0 && hhTier7 <= 0)
            {
                playerTitles.Remove(charId);
                return;
            }
            TitleState st;
            st.mask1_4 = mask1_4;
            st.vipTier5 = vipTier5;
            st.hvTier6 = hvTier6;
            st.hhTier7 = hhTier7;
            playerTitles[charId] = st;
        }

        private static Image GetImageExact(string fileNoExt)
        {
            Image img;
            if (texCache.TryGetValue(fileNoExt, out img)) return img;
            img = GameCanvas.loadImage("/DanhHieu/" + fileNoExt + ".png");
            texCache[fileNoExt] = img;
            return img;
        }

        private static Image GetFrame(string keyPrefix, int frame)
        {
            int f = frame % 12;
            if (f < 0) f += 12;
            Image img = GetImageExact(keyPrefix + "_f" + f);
            if (img == null && f != 0) img = GetImageExact(keyPrefix + "_f0");
            return img;
        }

        public static void PaintScreenMythicFlyby(mGraphics g)
        {
        }

        public static void PaintCharTitles(mGraphics g, Char c)
        {
            if (c == null || c.statusMe == 14) return;
            TitleState st;
            if (!playerTitles.TryGetValue(c.charID, out st)) return;

            long now = mSystem.currentTimeMillis();
            int f = (int)((now / 110L) % 12L);
            int curY = c.cy - 66;

            if ((st.mask1_4 & (1 << 0)) != 0)
            {
                Image fr = GetFrame("dh_1", f);
                if (fr != null)
                {
                    int w = 96, h = 28;
                    g.drawImageScale(fr, c.cx - w / 2, curY - h / 2, w, h, 0);
                    curY -= 25;
                }
            }

            if ((st.mask1_4 & (1 << 1)) != 0)
            {
                Image fr = GetFrame("dh_2", f);
                if (fr != null)
                {
                    int w = 104, h = 31;
                    g.drawImageScale(fr, c.cx - w / 2, curY - h / 2, w, h, 0);
                    curY -= 27;
                }
            }

            if ((st.mask1_4 & (1 << 2)) != 0)
            {
                Image fr = GetFrame("dh_3", f);
                if (fr != null)
                {
                    int w = 114, h = 34;
                    g.drawImageScale(fr, c.cx - w / 2, curY - h / 2, w, h, 0);
                    curY -= 30;
                }
            }

            int bestT4 = -1;
            for (int bit = 7; bit >= 3; bit--)
            {
                if ((st.mask1_4 & (1 << bit)) != 0) { bestT4 = bit; break; }
            }
            if (bestT4 >= 3)
            {
                Image fr = GetFrame("dh_" + (bestT4 + 1), f);
                if (fr != null)
                {
                    int w = 126, h = 38;
                    g.drawImageScale(fr, c.cx - w / 2, curY - h / 2, w, h, 0);
                    curY -= 33;
                }
            }

            if (st.vipTier5 >= 1 && st.vipTier5 <= 20)
            {
                Image fr = GetFrame("dh_v" + st.vipTier5, f);
                if (fr != null)
                {
                    int grp = (st.vipTier5 - 1) / 5;
                    int w = 136 + grp * 6;
                    int h = 42 + grp * 2;
                    g.drawImageScale(fr, c.cx - w / 2, curY - h / 2, w, h, 0);
                    curY -= (h - 5);
                }
            }

            if (st.hvTier6 > 0)
            {
                Image fr = GetFrame("dh_t6", f);
                if (fr != null)
                {
                    int w = 160, h = 50;
                    g.drawImageScale(fr, c.cx - w / 2, curY - h / 2, w, h, 0);
                    curY -= 44;
                }
            }

            if (st.hhTier7 >= 1 && st.hhTier7 <= 3)
            {
                Image fr = GetFrame("dh_t7_" + st.hhTier7, f);
                if (fr != null)
                {
                    int w = 180, h = 56;
                    g.drawImageScale(fr, c.cx - w / 2, curY - h / 2, w, h, 0);
                }
            }
        }
    }
}

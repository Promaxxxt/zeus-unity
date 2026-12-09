using System;
using System.Collections.Generic;

namespace Game3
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

        public static void DrawTitlePreview(mGraphics g, string keyPrefix, int cx, int cy, int maxW, int maxH)
        {
            int f = (GameCanvas.gameTick / 3) % 12;
            if (f < 0) f += 12;
            Image fr = GetFrame(keyPrefix, f);
            if (fr == null) return;
            int iw = mGraphics.getImageWidth(fr);
            int ih = mGraphics.getImageHeight(fr);
            if (iw < 10) iw = 102;
            if (ih < 6) ih = 32;
            float scW = (float)maxW / (float)iw;
            float scH = (float)maxH / (float)ih;
            float sc = (scW < scH) ? scW : scH;
            int dw = (int)(iw * sc);
            int dh = (int)(ih * sc);
            if (dw < 10) dw = maxW;
            if (dh < 6) dh = maxH;
            g.drawImageScale(fr, cx - dw / 2, cy - dh / 2, dw, dh, 0);
        }

        private static void DrawTitleNative(mGraphics g, string keyPrefix, int f, int cx, ref int curY, int stepY, float scale)
        {
            Image fr = GetFrame(keyPrefix, f);
            if (fr != null)
            {
                int dw = (int)(mGraphics.getImageWidth(fr) * scale);
                int dh = (int)(mGraphics.getImageHeight(fr) * scale);
                if (dw < 10) dw = 88;
                if (dh < 6) dh = 24;
                g.drawImageScale(fr, cx - dw / 2, curY - dh / 2, dw, dh, 0);
                curY -= stepY;
            }
        }

        public static void PaintCharTitles(mGraphics g, Char c)
        {
            if (c == null || c.isHide || c.statusMe == 14) return;
            TitleState st;
            if (!playerTitles.TryGetValue(c.charID, out st)) return;

            int f = (GameCanvas.gameTick / 3) % 12;
            if (f < 0) f += 12;
            int curY = c.cy - 72;

            if ((st.mask1_4 & (1 << 0)) != 0)
                DrawTitleNative(g, "dh_1", f, c.cx, ref curY, 20, 0.95f);

            if ((st.mask1_4 & (1 << 1)) != 0)
                DrawTitleNative(g, "dh_2", f, c.cx, ref curY, 22, 1.04f);

            if ((st.mask1_4 & (1 << 2)) != 0)
                DrawTitleNative(g, "dh_3", f, c.cx, ref curY, 24, 1.12f);

            int bestT4 = -1;
            for (int bit = 7; bit >= 3; bit--)
            {
                if ((st.mask1_4 & (1 << bit)) != 0) { bestT4 = bit; break; }
            }
            if (bestT4 >= 3)
                DrawTitleNative(g, "dh_" + (bestT4 + 1), f, c.cx, ref curY, 26, 1.20f);

            if (st.vipTier5 >= 1 && st.vipTier5 <= 20)
                DrawTitleNative(g, "dh_v" + st.vipTier5, f, c.cx, ref curY, 28, 1.36f);

            if (st.hvTier6 > 0)
                DrawTitleNative(g, "dh_t6", f, c.cx, ref curY, 31, 1.34f);

            if (st.hhTier7 >= 1 && st.hhTier7 <= 3)
                DrawTitleNative(g, "dh_t7_" + st.hhTier7, f, c.cx, ref curY, 34, 1.45f);
        }
    }
}

using System;
using System.Collections.Generic;

namespace Game2
{
    public static class ZeusHonCotVfx
    {
        private static readonly Dictionary<int, int> playerHonCot = new Dictionary<int, int>();
        private static readonly Dictionary<string, Image> texCache = new Dictionary<string, Image>();

        public static void SetPlayerHonCot(int charId, int hcIdx)
        {
            if (hcIdx <= 0) playerHonCot.Remove(charId);
            else playerHonCot[charId] = hcIdx;
        }

        public static int ItemIdToIdx(int itemId)
        {
            switch (itemId)
            {
                case 2200: return 1;
                case 2201: return 2;
                case 2202: return 3;
                case 2203: return 4;
                case 2204: return 5;
                case 2205: return 6;
                case 2206: return 7;
                case 2207: return 8;
                case 2208: return 9;
                case 2209: return 10;
                default: return 0;
            }
        }

        private static Image GetFrame(int idx, int frame)
        {
            if (idx < 1 || idx > 10) return null;
            int f = frame % 12;
            if (f < 0) f += 12;
            string key = idx + "_" + f;
            Image img;
            if (texCache.TryGetValue(key, out img)) return img;
            img = GameCanvas.loadImage("/HonCot/hc_" + idx + "_f" + f + ".png");
            texCache[key] = img;
            return img;
        }

        public static int GetCharHonCotIdx(Char c)
        {
            if (c == null) return 0;
            if (c == Char.myCharz() && c.arrItemBody != null && c.arrItemBody.Length > 16)
            {
                Item it = c.arrItemBody[16];
                if (it != null && it.template != null)
                {
                    int localIdx = ItemIdToIdx(it.template.id);
                    if (localIdx > 0) return localIdx;
                }
                return 0;
            }
            int val;
            return playerHonCot.TryGetValue(c.charID, out val) ? val : 0;
        }

        // Ve phia sau lung nhan vat & cao len tren dau/vai de thay ro tung chi tiet + animation 6 frame
        public static void PaintCharHonCot(mGraphics g, Char c)
        {
            if (c == null || c.statusMe == 14) return;
            int idx = GetCharHonCotIdx(c);
            if (idx <= 0) return;

            long now = mSystem.currentTimeMillis();
            int f = (int)((now / 90L) % 12L);
            Image fr = GetFrame(idx, f);
            if (fr == null) return;

            float gScale = ZeusThanKhiVfx.GetGiantScale(c.charID);
            if (gScale < 1.0f) gScale = 1.0f;

            // Nhip tho nhe + lo lung phia sau lung, cao hon tam nguoi (~54px)
            double bob = System.Math.Sin(now * 0.0045) * 3.5;
            int drawSz = (int)(138.0f * gScale);
            int dirOffset = (c.cdir >= 0) ? -4 : 4;
            int cx = c.cx + dirOffset;
            int cy = c.cy - (int)(66.0f * gScale) + (int)bob;
            int flip = (c.cdir < 0) ? 2 : 0;

            g.drawImageScale(fr, cx - drawSz / 2, cy - drawSz / 2, drawSz, drawSz, flip);
        }
    }
}

using System;
using System.Collections.Generic;

namespace Game1
{
    public static class ZeusTitleVfx
    {
        private static readonly Dictionary<int, int> playerTitleMask = new Dictionary<int, int>();
        private static readonly Dictionary<string, Image> texCache = new Dictionary<string, Image>();

        public static void SetPlayerTitleMask(int charId, int mask)
        {
            if (mask == 0) playerTitleMask.Remove(charId);
            else playerTitleMask[charId] = mask;
        }

        private static Image GetFrame(int idx, int frame)
        {
            if (idx < 1 || idx > 8) return null;
            int f = frame % 12;
            if (f < 0) f += 12;
            string key = idx + "_" + f;
            Image img;
            if (texCache.TryGetValue(key, out img)) return img;
            img = GameCanvas.loadImage("/DanhHieu/dh_" + idx + "_f" + f + ".png");
            texCache[key] = img;
            return img;
        }

        // Ve xep tang gon gang phia tren dau nhan vat (Tang 1 duoi cung -> Tang 4 tren cung), khong bao gio de nhau
        public static void PaintCharTitles(mGraphics g, Char c)
        {
            if (c == null || c.statusMe == 14) return;
            int mask;
            if (!playerTitleMask.TryGetValue(c.charID, out mask) || mask == 0) return;

            long now = mSystem.currentTimeMillis();
            int f = (int)((now / 85L) % 12L);
            int baseW = 108;
            int baseH = 33;
            int row = 0;

            for (int bit = 0; bit < 8; bit++)
            {
                if ((mask & (1 << bit)) == 0) continue;
                Image fr = GetFrame(bit + 1, f);
                if (fr == null) continue;
                double bob = System.Math.Sin(now * 0.005 + row * 0.8) * 1.5;
                int tx = c.cx - baseW / 2;
                int ty = c.cy - c.ch - 34 - row * 25 + (int)bob;
                g.drawImageScale(fr, tx, ty, baseW, baseH, 0);
                row++;
            }
        }
    }
}

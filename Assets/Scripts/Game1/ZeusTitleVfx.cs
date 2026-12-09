using System;
using System.Collections.Generic;

namespace Game1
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

        private const int FX_FIRE = 1;
        private const int FX_WATER = 2;
        private const int FX_LIGHTNING = 3;
        private const int FX_FIRE_LIGHTNING = 4;
        private const int FX_WATER_LIGHTNING = 5;

        private static readonly Dictionary<int, TitleState> playerTitles = new Dictionary<int, TitleState>();
        private static readonly Dictionary<string, Image> texCache = new Dictionary<string, Image>();

        private static long mythicStartMs = 0L;
        private static long nextFlybyMs = 0L;
        private const long FLYBY_INTERVAL_MS = 600000L; // 10 phut
        private const long FLYBY_DURATION_MS = 10500L;  // 10.5 giay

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

        private static Image GetFrameByKey(string keyPrefix, int frame, int modCount)
        {
            int f = frame % modCount;
            if (f < 0) f += modCount;
            string cacheKey = keyPrefix + "_f" + f;
            Image img;
            if (texCache.TryGetValue(cacheKey, out img)) return img;
            img = GameCanvas.loadImage("/DanhHieu/" + cacheKey + ".png");
            texCache[cacheKey] = img;
            return img;
        }

        // Ve doan tia set bang fillRect (KHONG dung drawLine -> 0% loi xoay GUI.matrix / nhay loan)
        private static void DrawSafeSegment(mGraphics g, int x1, int y1, int x2, int y2, int colorOuter)
        {
            int steps = 6;
            for (int i = 0; i <= steps; i++)
            {
                int px = x1 + (x2 - x1) * i / steps;
                int py = y1 + (y2 - y1) * i / steps;
                g.setColor(colorOuter);
                g.fillRect(px - 1, py - 1, 3, 3);
                g.setColor(0xFFFFFF);
                g.fillRect(px, py, 1, 1);
            }
        }

        private static void DrawLightningBolt(mGraphics g, int x1, int y1, int x2, int y2, int colorOuter, long seed)
        {
            int segs = 3;
            int px = x1, py = y1;
            for (int i = 1; i <= segs; i++)
            {
                float t = (float)i / segs;
                int nx = x1 + (int)((x2 - x1) * t);
                int ny = y1 + (int)((y2 - y1) * t);
                if (i < segs)
                {
                    nx += (int)(System.Math.Sin(seed * 1.7 + i * 3.1) * 5.0);
                    ny += (int)(System.Math.Cos(seed * 2.3 + i * 4.7) * 4.0);
                }
                DrawSafeSegment(g, px, py, nx, ny, colorOuter);
                px = nx;
                py = ny;
            }
        }

        private static void DrawElementalVfx(mGraphics g, int cx, int cy, int w, int h, int fxType, int primaryCol, int secondaryCol, long now, int seedBase, int intensity)
        {
            int halfW = w / 2;
            int halfH = h / 2;

            // 1) LUA (Ngon lua + tan lua bay muot)
            if (fxType == FX_FIRE || fxType == FX_FIRE_LIGHTNING)
            {
                int count = 4 + intensity * 2;
                for (int i = 0; i < count; i++)
                {
                    double phase = ((now * 0.0016) + i * 0.21 + seedBase * 0.37) % 1.0;
                    double rx = System.Math.Sin(i * 2.31 + seedBase) * (halfW * 0.85);
                    int px = cx + (int)rx + (int)(System.Math.Sin(phase * 6.28 + i) * 3.0);
                    int py = cy + halfH - 4 - (int)(phase * (h + 10));
                    int sz = (phase < 0.45) ? 3 : 2;
                    g.setColor(primaryCol);
                    g.fillRect(px - 1, py - 1, sz + 1, sz + 1);
                    g.setColor(secondaryCol);
                    g.fillRect(px, py, sz - 1, sz - 1);
                }
            }

            // 2) NUOC / BANG TINH (Song nuoc uon luon bang fillRect sieu muot)
            if (fxType == FX_WATER || fxType == FX_WATER_LIGHTNING)
            {
                int count = 6 + intensity * 2;
                for (int i = 0; i < count; i++)
                {
                    double p = ((now * 0.0012) + i * 0.16 + seedBase * 0.29) % 1.0;
                    int px = cx - halfW + 8 + (int)(p * (w - 16));
                    int py = cy + halfH - 5 + (int)(System.Math.Sin(p * 9.42 + now * 0.005 + i) * 3.5);
                    g.setColor(primaryCol);
                    g.fillRect(px - 2, py, 4, 2);
                    g.setColor(secondaryCol);
                    g.fillRect(px, py - 1, 2, 1);
                }
            }

            // 3) SET (Tia set giat muot bang fillRect, khong bao gio lam nhay danh hieu)
            if (fxType == FX_LIGHTNING || fxType == FX_FIRE_LIGHTNING || fxType == FX_WATER_LIGHTNING)
            {
                long tick = now / 160L;
                int boltCount = (intensity >= 3) ? 2 : 1;
                for (int b = 0; b < boltCount; b++)
                {
                    long bSeed = tick + seedBase * 13 + b * 7;
                    if (((bSeed * 17) % 3) == 0 && intensity < 3) continue;
                    int side = ((b + (int)(tick & 1)) % 2 == 0) ? -1 : 1;
                    int sx = cx + side * (halfW - 6);
                    int sy = cy + (int)(System.Math.Sin(bSeed) * (halfH * 0.5));
                    int ex = cx + side * (halfW / 3);
                    int ey = cy + (int)(System.Math.Cos(bSeed * 1.3) * (halfH * 0.55));
                    DrawLightningBolt(g, sx, sy, ex, ey, primaryCol, bSeed);
                }
            }
        }

        // ==================== VE FULL 7 TANG DANH HIEU CANG LEN CAO CANG TO (SIEU MUOT) ====================
        public static void PaintCharTitles(mGraphics g, Char c)
        {
            if (c == null || c.statusMe == 14) return;
            TitleState st;
            if (!playerTitles.TryGetValue(c.charID, out st)) return;

            long now = mSystem.currentTimeMillis();
            int f = (int)((now / 115L) % 12L);

            // Neo co dinh theo c.cy - 62 de KHONG bao gio rung theo c.ch
            int curY = c.cy - 62;
            int row = 0;

            // --- TANG 1: Dai Than Nats (102x31) ---
            if ((st.mask1_4 & (1 << 0)) != 0)
            {
                Image fr = GetFrameByKey("dh_1", f, 12);
                if (fr != null)
                {
                    int w = 102, h = 31;
                    int y = curY - h / 2 + (int)(System.Math.Sin(now * 0.003 + row * 0.6) * 1.2);
                    g.drawImageScale(fr, c.cx - w / 2, y, w, h, 0);
                    DrawElementalVfx(g, c.cx, y + h / 2, w, h, FX_FIRE, 0xFFAA22, 0xFFF2AA, now, 11, 1);
                    curY -= 27;
                    row++;
                }
            }

            // --- TANG 2: Tuoi Tho Nats (114x35) ---
            if ((st.mask1_4 & (1 << 1)) != 0)
            {
                Image fr = GetFrameByKey("dh_2", f, 12);
                if (fr != null)
                {
                    int w = 114, h = 35;
                    int y = curY - h / 2 + (int)(System.Math.Sin(now * 0.003 + row * 0.6) * 1.2);
                    g.drawImageScale(fr, c.cx - w / 2, y, w, h, 0);
                    DrawElementalVfx(g, c.cx, y + h / 2, w, h, FX_WATER, 0x44FFBB, 0xE0FFF4, now, 22, 1);
                    curY -= 31;
                    row++;
                }
            }

            // --- TANG 3: Thanh The Hoang Co (128x40) ---
            if ((st.mask1_4 & (1 << 2)) != 0)
            {
                Image fr = GetFrameByKey("dh_3", f, 12);
                if (fr != null)
                {
                    int w = 128, h = 40;
                    int y = curY - h / 2 + (int)(System.Math.Sin(now * 0.003 + row * 0.6) * 1.3);
                    g.drawImageScale(fr, c.cx - w / 2, y, w, h, 0);
                    DrawElementalVfx(g, c.cx, y + h / 2, w, h, FX_FIRE, 0xFFD43B, 0xFFFFFF, now, 33, 2);
                    curY -= 35;
                    row++;
                }
            }

            // --- TANG 4: 5 Danh Hieu Hon Ky Max (142x45) ---
            for (int bit = 3; bit < 8; bit++)
            {
                if ((st.mask1_4 & (1 << bit)) == 0) continue;
                Image fr = GetFrameByKey("dh_" + (bit + 1), f, 12);
                if (fr == null) continue;
                int w = 142, h = 45;
                int y = curY - h / 2 + (int)(System.Math.Sin(now * 0.003 + row * 0.6) * 1.4);
                g.drawImageScale(fr, c.cx - w / 2, y, w, h, 0);

                if (bit == 3) DrawElementalVfx(g, c.cx, y + h / 2, w, h, FX_FIRE, 0xFF2838, 0xFFBBAA, now, 41, 2);
                else if (bit == 4) DrawElementalVfx(g, c.cx, y + h / 2, w, h, FX_LIGHTNING, 0xB86BFF, 0xF5E6FF, now, 42, 2);
                else if (bit == 5) DrawElementalVfx(g, c.cx, y + h / 2, w, h, FX_WATER_LIGHTNING, 0x33DDFF, 0xFFFFFF, now, 43, 2);
                else if (bit == 6) DrawElementalVfx(g, c.cx, y + h / 2, w, h, FX_FIRE, 0xFF9944, 0xFFF5CC, now, 44, 2);
                else DrawElementalVfx(g, c.cx, y + h / 2, w, h, FX_FIRE_LIGHTNING, 0xDD44FF, 0xFFCCFF, now, 45, 2);

                curY -= 39;
                row++;
            }

            // --- TANG 5: 20 Moc VIP (154x49 -> 178x58) ---
            if (st.vipTier5 >= 1 && st.vipTier5 <= 20)
            {
                Image fr = GetFrameByKey("dh_v" + st.vipTier5, f, 12);
                if (fr != null)
                {
                    int grp = (st.vipTier5 - 1) / 5;
                    int w = 154 + grp * 8;
                    int h = 49 + grp * 3;
                    int y = curY - h / 2 + (int)(System.Math.Sin(now * 0.003 + row * 0.6) * 1.5);
                    g.drawImageScale(fr, c.cx - w / 2, y, w, h, 0);

                    if (grp == 0) DrawElementalVfx(g, c.cx, y + h / 2, w, h, FX_WATER, 0x66D9FF, 0xFFFFFF, now, 51, 2);
                    else if (grp == 1) DrawElementalVfx(g, c.cx, y + h / 2, w, h, FX_LIGHTNING, 0xCC77FF, 0x88FFBB, now, 52, 2);
                    else if (grp == 2) DrawElementalVfx(g, c.cx, y + h / 2, w, h, FX_FIRE, 0xFFAA22, 0xFFFFCC, now, 53, 3);
                    else DrawElementalVfx(g, c.cx, y + h / 2, w, h, FX_WATER_LIGHTNING, 0x88CCFF, 0xFFAAFF, now, 54, 3);

                    curY -= (h - 6);
                    row++;
                }
            }

            // --- TANG 6: Max 17 Tang Hoc Vien Chien Binh - Chien Than Vo Cuc (198x66) ---
            if (st.hvTier6 > 0)
            {
                Image fr = GetFrameByKey("dh_t6", f, 12);
                if (fr != null)
                {
                    int w = 198, h = 66;
                    int y = curY - h / 2 + (int)(System.Math.Sin(now * 0.003 + row * 0.6) * 1.6);
                    g.drawImageScale(fr, c.cx - w / 2, y, w, h, 0);
                    DrawElementalVfx(g, c.cx, y + h / 2, w, h, FX_FIRE_LIGHTNING, 0xFFD844, 0xFFFFFF, now, 66, 3);
                    curY -= 56;
                    row++;
                }
            }

            // --- TANG 7: De Vuong Chi Chu - 10 Vong Hon Hoan (224x76) ---
            if (st.hhTier7 >= 1 && st.hhTier7 <= 3)
            {
                Image fr = GetFrameByKey("dh_t7_" + st.hhTier7, f, 12);
                if (fr != null)
                {
                    int w = 224, h = 76;
                    int y = curY - h / 2 + (int)(System.Math.Sin(now * 0.003 + row * 0.6) * 1.8);
                    g.drawImageScale(fr, c.cx - w / 2, y, w, h, 0);

                    if (st.hhTier7 == 1)
                        DrawElementalVfx(g, c.cx, y + h / 2, w, h, FX_FIRE_LIGHTNING, 0xAA66FF, 0xEEDDFF, now, 71, 4);
                    else if (st.hhTier7 == 2)
                        DrawElementalVfx(g, c.cx, y + h / 2, w, h, FX_FIRE_LIGHTNING, 0xFF2233, 0xFFDDAA, now, 72, 4);
                    else
                        DrawElementalVfx(g, c.cx, y + h / 2, w, h, FX_FIRE_LIGHTNING, 0xFFCC22, 0xFFFFFF, now, 73, 4);

                    curY -= 64;
                    row++;
                }
            }
        }

        // ==================== LONG PHUNG TRINH TUONG: RONG BAY PHUONG LUON MOI 10 PHUT ====================
        public static void PaintScreenMythicFlyby(mGraphics g)
        {
            long now = mSystem.currentTimeMillis();
            if (nextFlybyMs == 0L)
            {
                nextFlybyMs = now + 15000L;
                return;
            }
            if (mythicStartMs == 0L)
            {
                if (now >= nextFlybyMs)
                {
                    mythicStartMs = now;
                    nextFlybyMs = now + FLYBY_INTERVAL_MS;
                }
                else return;
            }

            long elapsed = now - mythicStartMs;
            if (elapsed > FLYBY_DURATION_MS)
            {
                mythicStartMs = 0L;
                return;
            }

            double prog = (double)elapsed / (double)FLYBY_DURATION_MS;
            int sw = GameCanvas.w;
            int sh = GameCanvas.h;
            int frame8 = (int)((now / 100L) % 8L);

            // 1) KIM LONG bay luon TRAI -> PHAI
            Image dragonImg = GetFrameByKey("fx_dragon", frame8, 8);
            if (dragonImg != null)
            {
                int dw = (sw > 500) ? 210 : 165;
                int dh = dw / 2;
                int dx = (int)(-dw - 20 + prog * (sw + dw * 2 + 40));
                int dy = (int)(sh * 0.16 + System.Math.Sin(prog * 9.42) * 26.0);
                g.drawImageScale(dragonImg, dx, dy, dw, dh, 0);

                for (int i = 0; i < 10; i++)
                {
                    int tx = dx - 6 - i * 11 + (int)(System.Math.Sin(now * 0.008 + i) * 4.0);
                    int ty = dy + dh / 2 + (int)(System.Math.Cos(now * 0.01 + i * 1.2) * 12.0);
                    g.setColor((i % 2 == 0) ? 0xFFD844 : 0xFFFFFF);
                    g.fillRect(tx, ty, 3, 3);
                }
                if (((now / 180L) % 2L) == 0L)
                {
                    DrawLightningBolt(g, dx + dw / 4, dy + dh / 2, dx + dw - 15, dy + dh / 2 - 6, 0xFFCC22, now / 180L);
                }
            }

            // 2) HOA PHUONG luon PHAI -> TRAI
            Image phoenixImg = GetFrameByKey("fx_phoenix", frame8, 8);
            if (phoenixImg != null)
            {
                int pw = (sw > 500) ? 195 : 155;
                int ph = (int)(pw * 0.54f);
                int px = (int)(sw + 20 - prog * (sw + pw * 2 + 40));
                int py = (int)(sh * 0.28 + System.Math.Cos(prog * 8.5) * 28.0);
                g.drawImageScale(phoenixImg, px, py, pw, ph, 0);

                for (int i = 0; i < 12; i++)
                {
                    int tx = px + pw - 10 + i * 10 + (int)(System.Math.Cos(now * 0.009 + i) * 4.0);
                    int ty = py + ph / 2 + (int)(System.Math.Sin(now * 0.011 + i * 1.1) * 14.0);
                    g.setColor((i % 3 == 0) ? 0xFF3322 : ((i % 3 == 1) ? 0xFFAA22 : 0xFFF5BB));
                    g.fillRect(tx, ty, 4, 2);
                }
            }
        }
    }
}

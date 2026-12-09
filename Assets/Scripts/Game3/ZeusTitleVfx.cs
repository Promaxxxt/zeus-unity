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

        private const int FX_FIRE = 1;
        private const int FX_WATER = 2;
        private const int FX_LIGHTNING = 3;
        private const int FX_FIRE_LIGHTNING = 4;
        private const int FX_WATER_LIGHTNING = 5;

        private static readonly Dictionary<int, TitleState> playerTitles = new Dictionary<int, TitleState>();
        private static readonly Dictionary<string, Image> texCache = new Dictionary<string, Image>();

        // Lich bay Rong & Phuong toan man hinh: 15 giay sau khi vao game bay 1 lan, sau do moi 10 phut (600.000 ms) 1 lan
        private static long mythicStartMs = 0L;
        private static long nextFlybyMs = 0L;
        private const long FLYBY_INTERVAL_MS = 600000L; // 10 phut
        private const long FLYBY_DURATION_MS = 10500L;  // 10.5 giay bay ngang man hinh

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

        // ==================== HIEU UNG NGUYEN TO 60 FPS (SET / LUA / NUOC) ====================
        private static void DrawLightningBolt(mGraphics g, int x1, int y1, int x2, int y2, int colorOuter, long seed)
        {
            int segs = 4;
            int px = x1, py = y1;
            for (int i = 1; i <= segs; i++)
            {
                float t = (float)i / segs;
                int nx = x1 + (int)((x2 - x1) * t);
                int ny = y1 + (int)((y2 - y1) * t);
                if (i < segs)
                {
                    int jx = (int)(System.Math.Sin(seed * 1.7 + i * 3.1) * 6.0);
                    int jy = (int)(System.Math.Cos(seed * 2.3 + i * 4.7) * 5.0);
                    nx += jx;
                    ny += jy;
                }
                g.setColor(colorOuter);
                g.drawLine(px, py - 1, nx, ny - 1);
                g.drawLine(px, py + 1, nx, ny + 1);
                g.setColor(0xFFFFFF);
                g.drawLine(px, py, nx, ny);
                px = nx;
                py = ny;
            }
        }

        private static void DrawElementalVfx(mGraphics g, int cx, int cy, int w, int h, int fxType, int primaryCol, int secondaryCol, long now, int seedBase, int intensity)
        {
            int halfW = w / 2;
            int halfH = h / 2;

            // 1) LUA (Ngon lua bung len + tan lua bay)
            if (fxType == FX_FIRE || fxType == FX_FIRE_LIGHTNING)
            {
                int count = 5 + intensity * 2;
                for (int i = 0; i < count; i++)
                {
                    double phase = ((now * 0.0022) + i * 0.19 + seedBase * 0.37) % 1.0;
                    double rx = System.Math.Sin(i * 2.31 + seedBase) * (halfW * 0.88);
                    int px = cx + (int)rx + (int)(System.Math.Sin(phase * 6.28 + i) * 4.0);
                    int py = cy + halfH - 4 - (int)(phase * (h + 12));
                    int sz = (phase < 0.45) ? 3 : 2;
                    g.setColor(primaryCol);
                    g.fillRect(px - 1, py - 1, sz + 1, sz + 2);
                    g.setColor(secondaryCol);
                    g.fillRect(px, py, sz - 1, sz);
                }
            }

            // 2) NUOC / BANG TINH (Song nuoc uon luon + giot nuoc lap lanh)
            if (fxType == FX_WATER || fxType == FX_WATER_LIGHTNING)
            {
                int count = 5 + intensity * 2;
                for (int i = 0; i < count; i++)
                {
                    double p = ((now * 0.0016) + i * 0.21 + seedBase * 0.29) % 1.0;
                    int px = cx - halfW + (int)(p * w);
                    int py = cy + (int)(System.Math.Sin(p * 9.42 + now * 0.006 + i) * (halfH * 0.55));
                    g.setColor(primaryCol);
                    g.fillRect(px - 2, py, 5, 2);
                    g.setColor(secondaryCol);
                    g.fillRect(px, py - 1, 2, 2);
                }
                // Song luon ngang ben duoi danh hieu
                int prevX = cx - halfW + 8;
                int prevY = cy + halfH - 4;
                for (int s = 1; s <= 6; s++)
                {
                    int nx = cx - halfW + 8 + (w - 16) * s / 6;
                    int ny = cy + halfH - 4 + (int)(System.Math.Sin(now * 0.008 + s * 1.1 + seedBase) * 3.0);
                    g.setColor(primaryCol);
                    g.drawLine(prevX, prevY, nx, ny);
                    prevX = nx;
                    prevY = ny;
                }
            }

            // 3) SET (Tia set giat ngang + cheo cuc manh)
            if (fxType == FX_LIGHTNING || fxType == FX_FIRE_LIGHTNING || fxType == FX_WATER_LIGHTNING)
            {
                long tick = now / 95L;
                int boltCount = (intensity >= 3) ? 3 : ((intensity >= 2) ? 2 : 1);
                for (int b = 0; b < boltCount; b++)
                {
                    long bSeed = tick + seedBase * 13 + b * 7;
                    if (((bSeed * 17) % 3) == 0 && intensity < 3) continue; // nhay set tu nhien
                    int side = (b % 2 == 0) ? -1 : 1;
                    int sx = cx + side * (halfW - 6);
                    int sy = cy + (int)(System.Math.Sin(bSeed) * (halfH * 0.6));
                    int ex = cx + side * (halfW / 4);
                    int ey = cy + (int)(System.Math.Cos(bSeed * 1.3) * (halfH * 0.7));
                    DrawLightningBolt(g, sx, sy, ex, ey, primaryCol, bSeed);
                }
            }
        }

        // ==================== VE FULL 7 TANG DANH HIEU CANG LEN CAO CANG TO ====================
        public static void PaintCharTitles(mGraphics g, Char c)
        {
            if (c == null || c.statusMe == 14) return;
            TitleState st;
            if (!playerTitles.TryGetValue(c.charID, out st)) return;

            long now = mSystem.currentTimeMillis();
            int f = (int)((now / 75L) % 12L);

            int curY = c.cy - c.ch - 32;
            int row = 0;

            // --- TANG 1: Dai Than Nats (102x31, Lua Vang) ---
            if ((st.mask1_4 & (1 << 0)) != 0)
            {
                Image fr = GetFrameByKey("dh_1", f, 12);
                if (fr != null)
                {
                    int w = 102, h = 31;
                    int y = curY - h / 2 + (int)(System.Math.Sin(now * 0.005 + row) * 1.4);
                    g.drawImageScale(fr, c.cx - w / 2, y, w, h, 0);
                    DrawElementalVfx(g, c.cx, y + h / 2, w, h, FX_FIRE, 0xFFAA22, 0xFFF2AA, now, 11, 1);
                    curY -= 27;
                    row++;
                }
            }

            // --- TANG 2: Tuoi Tho Nats (114x35, Nuoc Ngoc Bich) ---
            if ((st.mask1_4 & (1 << 1)) != 0)
            {
                Image fr = GetFrameByKey("dh_2", f, 12);
                if (fr != null)
                {
                    int w = 114, h = 35;
                    int y = curY - h / 2 + (int)(System.Math.Sin(now * 0.005 + row) * 1.5);
                    g.drawImageScale(fr, c.cx - w / 2, y, w, h, 0);
                    DrawElementalVfx(g, c.cx, y + h / 2, w, h, FX_WATER, 0x44FFBB, 0xE0FFF4, now, 22, 1);
                    curY -= 31;
                    row++;
                }
            }

            // --- TANG 3: Thanh The Hoang Co (128x40, Lua Hoang Kim) ---
            if ((st.mask1_4 & (1 << 2)) != 0)
            {
                Image fr = GetFrameByKey("dh_3", f, 12);
                if (fr != null)
                {
                    int w = 128, h = 40;
                    int y = curY - h / 2 + (int)(System.Math.Sin(now * 0.0052 + row) * 1.6);
                    g.drawImageScale(fr, c.cx - w / 2, y, w, h, 0);
                    DrawElementalVfx(g, c.cx, y + h / 2, w, h, FX_FIRE, 0xFFD43B, 0xFFFFFF, now, 33, 2);
                    curY -= 35;
                    row++;
                }
            }

            // --- TANG 4: 5 Danh Hieu Hon Ky Max (142x45, Set / Lua / Thuy theo tung Hon Ky) ---
            for (int bit = 3; bit < 8; bit++)
            {
                if ((st.mask1_4 & (1 << bit)) == 0) continue;
                Image fr = GetFrameByKey("dh_" + (bit + 1), f, 12);
                if (fr == null) continue;
                int w = 142, h = 45;
                int y = curY - h / 2 + (int)(System.Math.Sin(now * 0.0054 + row) * 1.8);
                g.drawImageScale(fr, c.cx - w / 2, y, w, h, 0);

                if (bit == 3) DrawElementalVfx(g, c.cx, y + h / 2, w, h, FX_FIRE, 0xFF2838, 0xFFBBAA, now, 41, 2);           // Cuong Huyet (Lua Do)
                else if (bit == 4) DrawElementalVfx(g, c.cx, y + h / 2, w, h, FX_LIGHTNING, 0xB86BFF, 0xF5E6FF, now, 42, 2); // Nam Quy Tac (Set Tim)
                else if (bit == 5) DrawElementalVfx(g, c.cx, y + h / 2, w, h, FX_WATER_LIGHTNING, 0x33DDFF, 0xFFFFFF, now, 43, 2); // Than Sam (Set + Thuy)
                else if (bit == 6) DrawElementalVfx(g, c.cx, y + h / 2, w, h, FX_FIRE, 0xFF9944, 0xFFF5CC, now, 44, 2);      // Vo Dich Tam Gioi (Lua Anh Dao)
                else DrawElementalVfx(g, c.cx, y + h / 2, w, h, FX_FIRE_LIGHTNING, 0xDD44FF, 0xFFCCFF, now, 45, 2);          // Tu Khi Ngut Troi (Set + Lua Tim)

                curY -= 39;
                row++;
            }

            // --- TANG 5: 20 Moc VIP (154x49 -> 178x58, cang VIP cao cang to & hieu ung manh!) ---
            if (st.vipTier5 >= 1 && st.vipTier5 <= 20)
            {
                Image fr = GetFrameByKey("dh_v" + st.vipTier5, f, 12);
                if (fr != null)
                {
                    int grp = (st.vipTier5 - 1) / 5; // 0..3
                    int w = 154 + grp * 8;
                    int h = 49 + grp * 3;
                    int y = curY - h / 2 + (int)(System.Math.Sin(now * 0.0056 + row) * 2.0);
                    g.drawImageScale(fr, c.cx - w / 2, y, w, h, 0);

                    if (grp == 0) DrawElementalVfx(g, c.cx, y + h / 2, w, h, FX_WATER, 0x66D9FF, 0xFFFFFF, now, 51, 2);           // VIP 1-5: Nuoc Bang Tinh
                    else if (grp == 1) DrawElementalVfx(g, c.cx, y + h / 2, w, h, FX_LIGHTNING, 0xCC77FF, 0x88FFBB, now, 52, 2);  // VIP 6-10: Set Tu Kim
                    else if (grp == 2) DrawElementalVfx(g, c.cx, y + h / 2, w, h, FX_FIRE, 0xFFAA22, 0xFFFFCC, now, 53, 3);       // VIP 11-15: Lua Phuong Hoang
                    else DrawElementalVfx(g, c.cx, y + h / 2, w, h, FX_WATER_LIGHTNING, 0x88CCFF, 0xFFAAFF, now, 54, 3);          // VIP 16-20: Set + Song Tinh Ha

                    curY -= (h - 6);
                    row++;
                }
            }

            // --- TANG 6: Max 17 Tang Hoc Vien Chien Binh - Chien Than Vo Cuc (198x66, Set + Lua Kep Ba Chay!) ---
            if (st.hvTier6 > 0)
            {
                Image fr = GetFrameByKey("dh_t6", f, 12);
                if (fr != null)
                {
                    int w = 198, h = 66;
                    int y = curY - h / 2 + (int)(System.Math.Sin(now * 0.006 + row) * 2.2);
                    g.drawImageScale(fr, c.cx - w / 2, y, w, h, 0);
                    DrawElementalVfx(g, c.cx, y + h / 2, w, h, FX_FIRE_LIGHTNING, 0xFFD844, 0xFFFFFF, now, 66, 3);
                    curY -= 56;
                    row++;
                }
            }

            // --- TANG 7: De Vuong Chi Chu - 10 Vong Hon Hoan (224x76, TO RONG NHAT + SET LUA TOI THUONG!) ---
            if (st.hhTier7 >= 1 && st.hhTier7 <= 3)
            {
                Image fr = GetFrameByKey("dh_t7_" + st.hhTier7, f, 12);
                if (fr != null)
                {
                    int w = 224, h = 76;
                    int y = curY - h / 2 + (int)(System.Math.Sin(now * 0.0062 + row) * 2.5);
                    g.drawImageScale(fr, c.cx - w / 2, y, w, h, 0);

                    if (st.hhTier7 == 1)
                        DrawElementalVfx(g, c.cx, y + h / 2, w, h, FX_FIRE_LIGHTNING, 0xAA66FF, 0xEEDDFF, now, 71, 4); // Hac Hoan: Set Tim-Bac + Hac Hoa
                    else if (st.hhTier7 == 2)
                        DrawElementalVfx(g, c.cx, y + h / 2, w, h, FX_FIRE_LIGHTNING, 0xFF2233, 0xFFDDAA, now, 72, 4); // Huyet Hoan: Huyet Hoa + Set Do
                    else
                        DrawElementalVfx(g, c.cx, y + h / 2, w, h, FX_FIRE_LIGHTNING, 0xFFCC22, 0xFFFFFF, now, 73, 4); // Kim Hoan: Than Hoa + Set Hoang Kim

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
                // Chao san 1 lan sau 15 giay vao game, sau do dinh ky moi 10 phut 1 lan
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

            double prog = (double)elapsed / (double)FLYBY_DURATION_MS; // 0.0 -> 1.0
            int sw = GameCanvas.w;
            int sh = GameCanvas.h;
            int frame8 = (int)((now / 95L) % 8L);

            // 1) KIM LONG bay luon tu TRAI -> PHAI o tang troi tren
            Image dragonImg = GetFrameByKey("fx_dragon", frame8, 8);
            if (dragonImg != null)
            {
                int dw = (sw > 500) ? 210 : 165;
                int dh = dw / 2;
                int dx = (int)(-dw - 20 + prog * (sw + dw * 2 + 40));
                int dy = (int)(sh * 0.16 + System.Math.Sin(prog * 9.42) * 26.0);
                g.drawImageScale(dragonImg, dx, dy, dw, dh, 0);

                // Duoi sao kim quang + tia set vang theo sau Rong
                for (int i = 0; i < 10; i++)
                {
                    int tx = dx - 6 - i * 11 + (int)(System.Math.Sin(now * 0.01 + i) * 5.0);
                    int ty = dy + dh / 2 + (int)(System.Math.Cos(now * 0.012 + i * 1.2) * 14.0);
                    g.setColor((i % 2 == 0) ? 0xFFD844 : 0xFFFFFF);
                    g.fillRect(tx, ty, 3, 3);
                }
                if (((now / 120L) % 2L) == 0L)
                {
                    DrawLightningBolt(g, dx + dw / 4, dy + dh / 2, dx + dw - 15, dy + dh / 2 - 6, 0xFFCC22, now / 120L);
                }
            }

            // 2) HOA PHUONG luon tu PHAI -> TRAI giao thoa cung Kim Long
            Image phoenixImg = GetFrameByKey("fx_phoenix", frame8, 8);
            if (phoenixImg != null)
            {
                int pw = (sw > 500) ? 195 : 155;
                int ph = (int)(pw * 0.54f);
                int px = (int)(sw + 20 - prog * (sw + pw * 2 + 40));
                int py = (int)(sh * 0.28 + System.Math.Cos(prog * 8.5) * 28.0);
                g.drawImageScale(phoenixImg, px, py, pw, ph, 0);

                // Duoi lua do-vang + long vu phat sang theo sau Phuong Hoang
                for (int i = 0; i < 12; i++)
                {
                    int tx = px + pw - 10 + i * 10 + (int)(System.Math.Cos(now * 0.011 + i) * 5.0);
                    int ty = py + ph / 2 + (int)(System.Math.Sin(now * 0.013 + i * 1.1) * 16.0);
                    g.setColor((i % 3 == 0) ? 0xFF3322 : ((i % 3 == 1) ? 0xFFAA22 : 0xFFF5BB));
                    g.fillRect(tx, ty, 4, 2);
                }
            }
        }
    }
}

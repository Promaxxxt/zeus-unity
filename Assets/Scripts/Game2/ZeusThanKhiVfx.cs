using System;
using System.Collections.Generic;

namespace Game2
{
    public static class ZeusThanKhiVfx
    {
        private class ActiveVfx
        {
            public int ownerId;
            public int tkId;
            public int tx, ty;
            public long startMs;
            public long durationMs;
        }

        private static readonly List<ActiveVfx> effects = new List<ActiveVfx>();
        private static readonly Dictionary<int, int> playerThanKhi = new Dictionary<int, int>();
        private static readonly Dictionary<int, long> shieldUntil = new Dictionary<int, long>();

        public static void SetPlayerThanKhi(int charId, int tkId)
        {
            if (tkId >= 2103 && tkId <= 2107) playerThanKhi[charId] = tkId;
            else playerThanKhi.Remove(charId);
        }

        public static void SpawnSkillVfx(int ownerId, int tkId, int tx, int ty)
        {
            long now = mSystem.currentTimeMillis();
            long dur = (tkId == 2106) ? 1600L : (tkId == 2103 ? 1400L : 1100L);
            effects.Add(new ActiveVfx { ownerId = ownerId, tkId = tkId, tx = tx, ty = ty, startMs = now, durationMs = dur });
            if (tkId == 2107) shieldUntil[ownerId] = now + 4000L;
            if (effects.Count > 24) effects.RemoveAt(0);
        }

        private static int GetCharThanKhiId(Char c)
        {
            if (c == null) return 0;
            if (c == Char.myCharz() && c.arrItemBody != null && c.arrItemBody.Length > 15)
            {
                Item it = c.arrItemBody[15];
                if (it != null && it.template != null && it.template.id >= 2103 && it.template.id <= 2107)
                    return it.template.id;
            }
            int id;
            return playerThanKhi.TryGetValue(c.charID, out id) ? id : 0;
        }

        public static void PaintCharAura(mGraphics g, Char c)
        {
            if (c == null || c.isHide) return;
            int tkId = GetCharThanKhiId(c);
            long now = mSystem.currentTimeMillis();
            double t = now * 0.004;

            if (tkId >= 2103 && tkId <= 2107)
            {
                int cx = c.cx;
                int cy = c.cy - 24;
                int floatX = cx - c.cdir * 20;
                int floatY = cy - 12 + (int)(System.Math.Sin(t * 1.4) * 5.0);
                short iconId = (short)(32901 + (tkId - 2103));

                // 1. Hao quang dac trung theo tung loai Than Khi
                if (tkId == 2103) // Thoi Khong Chung: Vong dong ho Xanh Ngoc - Vang
                {
                    DrawRing(g, cx, cy, 24, 0x22D3EE, 0.55f, t);
                    DrawRing(g, cx, cy, 18, 0xFDE047, 0.45f, -t * 1.5);
                    g.setColor(0xFFFFFF, 0.7f);
                    g.drawLine(cx, cy, cx + (int)(System.Math.Cos(t * 2.0) * 14), cy + (int)(System.Math.Sin(t * 2.0) * 14));
                    g.drawLine(cx, cy, cx + (int)(System.Math.Cos(t * 0.5) * 9), cy + (int)(System.Math.Sin(t * 0.5) * 9));
                }
                else if (tkId == 2104) // Pha Thien Kich: Set Vang Kim - Trang
                {
                    DrawRing(g, cx, cy + 4, 22, 0xFACC15, 0.45f, t * 2.0);
                    DrawLightningZigZag(g, cx - 18, cy - 22, cx + 18, cy + 16, 0xFDE047, now);
                    DrawLightningZigZag(g, cx + 16, cy - 20, cx - 16, cy + 14, 0xFFFFFF, now + 77);
                }
                else if (tkId == 2105) // Van Quai Ma Thuong: Ma Hoa Tim - Luc
                {
                    DrawRing(g, cx, cy + 16, 26, 0xA855F7, 0.55f, t);
                    for (int i = 0; i < 6; i++)
                    {
                        double ph = (t * 1.8 + i * 1.05) % 3.14;
                        int px = cx + (int)(System.Math.Sin(t + i * 1.3) * 20);
                        int py = c.cy - (int)(ph * 16);
                        g.setColor((i % 2 == 0) ? 0xA855F7 : 0x10B981, 0.75f);
                        g.fillRect(px - 2, py - 2, 4, 4);
                    }
                }
                else if (tkId == 2106) // Huyet Sat Ma Khi: Vong xoáy Huyet Khi Do Ruc
                {
                    DrawRing(g, cx, cy + 4, 26, 0xEF4444, 0.65f, -t * 2.2);
                    DrawRing(g, cx, cy + 4, 19, 0x991B1B, 0.50f, t * 1.6);
                    for (int i = 0; i < 4; i++)
                    {
                        double a = t * 2.5 + i * 1.57;
                        int px = cx + (int)(System.Math.Cos(a) * 24);
                        int py = cy + 4 + (int)(System.Math.Sin(a) * 14);
                        g.setColor(0xFF2222, 0.85f);
                        g.fillRect(px - 2, py - 2, 5, 5);
                    }
                }
                else if (tkId == 2107) // De Vuong Than Khi: Vang Kim - Trang Thien Loi 2 tang
                {
                    DrawRing(g, cx, cy, 30, 0xFFD700, 0.65f, t * 1.5);
                    DrawRing(g, cx, cy, 22, 0xFFFBEB, 0.55f, -t * 2.2);
                    DrawLightningZigZag(g, cx, cy - 32, cx, cy + 20, 0xFFD700, now);
                }

                // 2. Ve icon Than Khi bay lo lung phia sau vai
                g.setColor(0xFFD700, 0.25f);
                g.fillRect(floatX - 10, floatY - 10, 20, 20);
                SmallImage.drawSmallImage(g, iconId, floatX, floatY, 0, mGraphics.VCENTER | mGraphics.HCENTER);
            }

            // 3. Khien Than Khi vang ruc 4s sau khi no Thien Loi (#2107)
            long shEnd;
            if (shieldUntil.TryGetValue(c.charID, out shEnd) && now < shEnd)
            {
                DrawRing(g, c.cx, c.cy - 22, 32, 0xFFD700, 0.85f, t * 3.0);
                DrawRing(g, c.cx, c.cy - 22, 28, 0xFFFFFF, 0.55f, -t * 2.5);
            }

            // 4. Ve cac hieu ung ky nang no trong map 1 lan/frame
            if (c == Char.myCharz()) PaintWorldEffects(g, now);
        }

        private static void PaintWorldEffects(mGraphics g, long now)
        {
            for (int i = effects.Count - 1; i >= 0; i--)
            {
                ActiveVfx e = effects[i];
                long dt = now - e.startMs;
                if (dt >= e.durationMs) { effects.RemoveAt(i); continue; }
                float p = (float)dt / (float)e.durationMs;
                float alpha = System.Math.Max(0.1f, 1.0f - p);

                if (e.tkId == 2103) // Ngung Dong Thoi Gian
                {
                    int r = 20 + (int)(p * 110);
                    DrawRing(g, e.tx, e.ty - 20, r, 0x22D3EE, alpha, p * 4.0);
                    DrawRing(g, e.tx, e.ty - 20, r * 2 / 3, 0xFDE047, alpha, -p * 3.0);
                }
                else if (e.tkId == 2104) // Chan Thien No Xuyen Giap
                {
                    int w = System.Math.Max(4, (int)((1.0f - p) * 26));
                    g.setColor(0xFACC15, alpha * 0.7f);
                    g.fillRect(e.tx - w / 2, e.ty - 260, w, 260);
                    g.setColor(0xFFFFFF, alpha);
                    g.fillRect(e.tx - w / 4, e.ty - 260, System.Math.Max(2, w / 2), 260);
                    DrawLightningZigZag(g, e.tx, e.ty - 260, e.tx, e.ty, 0xFFFFFF, now);
                }
                else if (e.tkId == 2105) // Huy Diet Van Linh AOE 500px
                {
                    int r = 30 + (int)(p * 470);
                    DrawRing(g, e.tx, e.ty - 16, r, 0xA855F7, alpha, p * 6.0);
                    DrawRing(g, e.tx, e.ty - 16, (int)(r * 0.8), 0x10B981, alpha * 0.85f, -p * 5.0);
                }
                else if (e.tkId == 2106) // Huyet Te Do Sat quet toan map
                {
                    g.setColor(0xDC2626, alpha * 0.28f);
                    g.fillRect(GameScr.cmx, GameScr.cmy, GameCanvas.w, GameCanvas.h);
                    int r = 24 + (int)(p * 320);
                    DrawRing(g, e.tx, e.ty - 20, r, 0xFF2222, alpha, -p * 8.0);
                    for (int k = 0; k < 12; k++)
                    {
                        double ang = k * 0.5236 + p * 1.5;
                        int ex = e.tx + (int)(System.Math.Cos(ang) * (80 + p * 260));
                        int ey = e.ty - 20 + (int)(System.Math.Sin(ang) * (50 + p * 160));
                        g.setColor(0xFF4444, alpha);
                        g.drawLine(e.tx, e.ty - 20, ex, ey);
                    }
                }
                else if (e.tkId == 2107) // Thien Loi Phan Quyet (3 cot set vang)
                {
                    for (int b = -1; b <= 1; b++)
                    {
                        int bx = e.tx + b * 28;
                        int w = System.Math.Max(3, (int)((1.0f - p) * 20));
                        g.setColor(0xFFD700, alpha * 0.75f);
                        g.fillRect(bx - w / 2, e.ty - 280, w, 280);
                        g.setColor(0xFFFFFF, alpha);
                        g.fillRect(bx - 2, e.ty - 280, 4, 280);
                    }
                    DrawRing(g, e.tx, e.ty - 16, 20 + (int)(p * 120), 0xFFD700, alpha, p * 5.0);
                }
            }
        }

        private static void DrawRing(mGraphics g, int cx, int cy, int r, int rgb, float alpha, double rot)
        {
            g.setColor(rgb, alpha);
            int segs = 12;
            int prevX = cx + (int)(System.Math.Cos(rot) * r);
            int prevY = cy + (int)(System.Math.Sin(rot) * r * 0.55);
            for (int i = 1; i <= segs; i++)
            {
                double a = rot + i * (System.Math.PI * 2.0 / segs);
                int nx = cx + (int)(System.Math.Cos(a) * r);
                int ny = cy + (int)(System.Math.Sin(a) * r * 0.55);
                g.drawLine(prevX, prevY, nx, ny);
                prevX = nx;
                prevY = ny;
            }
        }

        private static void DrawLightningZigZag(mGraphics g, int x1, int y1, int x2, int y2, int rgb, long seed)
        {
            g.setColor(rgb, 0.9f);
            int steps = 5;
            int px = x1, py = y1;
            for (int i = 1; i <= steps; i++)
            {
                int nx = x1 + (x2 - x1) * i / steps;
                int ny = y1 + (y2 - y1) * i / steps;
                if (i < steps)
                {
                    int jitter = (int)((((seed / 40 + i * 31) % 13) - 6) * 2);
                    nx += jitter;
                }
                g.drawLine(px, py, nx, ny);
                px = nx;
                py = ny;
            }
        }
    }
}

using System;
using System.Collections.Generic;

namespace Game2
{
    public static class ZeusHonHoanVfx
    {
        public class RingState
        {
            public bool enabled;
            public int[] tiers = new int[9];
            public long animStartMs;
            public bool animExpanding;
            public long buff6EndMs;
        }

        private class SkillBurst
        {
            public int ownerId;
            public int skillSlot; // 3, 6, 9
            public int tier;
            public int tx, ty;
            public long startMs;
            public long durationMs;
        }

        private static readonly Dictionary<int, RingState> playerRings = new Dictionary<int, RingState>();
        private static readonly List<SkillBurst> activeBursts = new List<SkillBurst>();
        private static readonly Dictionary<string, Image> texCache = new Dictionary<string, Image>();

        public static Image GetTex(string name)
        {
            Image img;
            if (texCache.TryGetValue(name, out img)) return img;
            img = GameCanvas.loadImage("/HonHoanVfx/" + name + ".png");
            texCache[name] = img;
            return img;
        }

        public static string GetRingPrefix(int slotIdx, int tier)
        {
            if (slotIdx == 6) return "sp7";
            if (slotIdx == 7) return "sp8";
            if (slotIdx == 8) return "sp9";
            int t = (tier < 1 || tier > 6) ? 1 : tier;
            return "r" + t;
        }

        public static string GetRingUiIconName(int slotIdx, int tier)
        {
            if (slotIdx == 6) return "ring_sp7";
            if (slotIdx == 7) return "ring_sp8";
            if (slotIdx == 8) return "ring_sp9";
            int t = (tier < 1 || tier > 6) ? 1 : tier;
            return "ring_" + t;
        }

        public static void SetPlayerRings(int charId, bool enabled, int[] tiers, bool popAnim)
        {
            RingState st;
            if (!playerRings.TryGetValue(charId, out st))
            {
                st = new RingState();
                playerRings[charId] = st;
            }
            bool prevEnabled = st.enabled;
            st.enabled = enabled;
            if (tiers != null)
            {
                for (int i = 0; i < 9 && i < tiers.Length; i++)
                {
                    st.tiers[i] = tiers[i];
                }
            }
            long now = mSystem.currentTimeMillis();
            if (enabled && (popAnim || !prevEnabled))
            {
                st.animStartMs = now;
                st.animExpanding = true;
            }
            else if (!enabled && prevEnabled)
            {
                st.animStartMs = now;
                st.animExpanding = false;
            }

            Char me = Char.myCharz();
            if (me != null && me.charID == charId)
            {
                ZeusHonHoanScr.myEnabled = enabled;
                for (int i = 0; i < 9; i++) ZeusHonHoanScr.myRings[i] = st.tiers[i];
            }
        }

        public static void SpawnSkillVfx(int ownerId, int skillSlot, int tier, int tx, int ty)
        {
            long now = mSystem.currentTimeMillis();
            SkillBurst b = new SkillBurst();
            b.ownerId = ownerId;
            b.skillSlot = skillSlot;
            b.tier = (tier < 1 || tier > 6) ? 1 : tier;
            b.tx = tx;
            b.ty = ty;
            b.startMs = now;
            b.durationMs = (skillSlot == 9) ? 1900L : ((skillSlot == 6) ? 1250L : 950L);
            activeBursts.Add(b);

            if (skillSlot == 6)
            {
                RingState st;
                if (playerRings.TryGetValue(ownerId, out st))
                {
                    long durMs = (8 + b.tier) * 1000L;
                    st.buff6EndMs = now + durMs;
                }
            }
        }

        private static float ComputeRingScale(RingState st, int orderIdx, long now)
        {
            if (st.enabled)
            {
                long el = now - st.animStartMs - (long)orderIdx * 45L;
                if (st.animExpanding)
                {
                    if (el < 0L) return 0f;
                    if (el < 460L)
                    {
                        double u = el / 460.0;
                        if (u < 0.7)
                        {
                            double p = u / 0.7;
                            double e = 1.0 - (1.0 - p) * (1.0 - p);
                            return (float)(0.05 + 1.11 * e);
                        }
                        double p2 = (u - 0.7) / 0.3;
                        return (float)(1.16 - 0.16 * p2);
                    }
                }
                return 1.0f;
            }
            else
            {
                long el = now - st.animStartMs;
                if (!st.animExpanding && el >= 0L && el < 240L)
                {
                    return (float)(1.0 - el / 240.0);
                }
                return 0f;
            }
        }

        // Ve lop NUA SAU (truoc khi ve nhan vat) hoac NUA TRUOC (sau khi ve nhan vat)
        private static void PaintCharRingsLayer(mGraphics g, Char c, bool isFront)
        {
            if (c == null || c.isHide) return;
            RingState st;
            if (!playerRings.TryGetValue(c.charID, out st)) return;

            long now = mSystem.currentTimeMillis();
            if (!st.enabled && (st.animExpanding || now - st.animStartMs >= 240L)) return;

            double tSec = now * 0.0030;
            int order = 0;

            for (int slotIdx = 0; slotIdx < 9; slotIdx++)
            {
                int tier = st.tiers[slotIdx];
                if (tier < 1 || tier > 6) continue;

                float scale = ComputeRingScale(st, order, now);
                if (scale > 0.02f)
                {
                    // Mo rong dan tu vong 1 (duoi chan) -> vong 9 (lon nhat, chup tron tren cao)
                    double pulse = 1.0 + System.Math.Sin(tSec * 2.0 + order * 0.8) * 0.028;
                    double baseW = (54.0 + order * 7.5) * pulse;
                    double baseH = baseW * 0.375;
                    int drawW = (int)(baseW * scale);
                    int drawH = (int)(baseH * scale);

                    if (drawW >= 4 && drawH >= 2)
                    {
                        double wave = System.Math.Sin(tSec * 1.45 + order * 0.65);
                        int ringCenterY = c.cy + 4 - (int)(order * 3.6) + (int)(wave * 1.2);

                        // Vong so le (1,3,5,7,9) quay sang TRAI; Vong so chan (2,4,6,8) quay sang PHAI
                        int ringNum = slotIdx + 1;
                        long periodMs = 78L + (long)slotIdx * 5L;
                        int step = (int)((now / periodMs) % 8L);
                        int frame = (ringNum % 2 == 1) ? ((8 - step) % 8) : step;

                        string prefix = GetRingPrefix(slotIdx, tier);
                        string halfTag = isFront ? "_f_" : "_b_";
                        Image rImg = GetTex(prefix + halfTag + frame);
                        if (rImg != null)
                        {
                            g.drawImageScale(rImg, c.cx - drawW / 2, ringCenterY - drawH / 2, drawW, drawH, 0);
                        }
                    }
                }
                order++;
            }

            // Hao quang Hon Vuc Bat Diet (Hon Ky 6) dang bat
            if (isFront && now < st.buff6EndMs)
            {
                double p6 = 0.5 + 0.5 * System.Math.Sin(now * 0.008);
                int auraW = (int)(78 + p6 * 14);
                int auraH = (int)(30 + p6 * 6);
                int f6 = (int)((now / 70L) % 8L);
                Image r6 = GetTex("sp8_f_" + f6);
                if (r6 != null)
                {
                    g.drawImageScale(r6, c.cx - auraW / 2, c.cy - 18 - auraH / 2, auraW, auraH, 0);
                }
            }
        }

        public static void PaintCharRingsBack(mGraphics g, Char c)
        {
            PaintCharRingsLayer(g, c, false);
        }

        public static void PaintCharRingsFront(mGraphics g, Char c)
        {
            PaintCharRingsLayer(g, c, true);
        }

        // Tuong thich nguoc neu code cu con goi
        public static void PaintCharRings(mGraphics g, Char c)
        {
            PaintCharRingsBack(g, c);
        }

        // Ve VFX no sat thuong cho 3 Hon Ky Chu Dong (toa do man hinh)
        public static void PaintWorldVfx(mGraphics g)
        {
            if (activeBursts.Count == 0) return;
            long now = mSystem.currentTimeMillis();
            for (int i = activeBursts.Count - 1; i >= 0; i--)
            {
                SkillBurst b = activeBursts[i];
                long el = now - b.startMs;
                if (el < 0L || el >= b.durationMs)
                {
                    activeBursts.RemoveAt(i);
                    continue;
                }
                double p = (double)el / (double)b.durationMs;
                int sx = b.tx - GameScr.cmx;
                int sy = b.ty - GameScr.cmy;

                if (b.skillSlot == 3)
                {
                    int w1 = (int)(60 + p * 300);
                    int h1 = (int)(22 + p * 112);
                    Image rImg = GetTex("ring_" + b.tier);
                    if (rImg != null) g.drawImageScale(rImg, sx - w1 / 2, sy - 6 - h1 / 2, w1, h1, 0);
                    g.setColor(0xFDE047, (float)(1.0 - p));
                    for (int k = 0; k < 8; k++)
                    {
                        double a = k * 0.785 + p * 2.8;
                        int ex = sx + (int)(System.Math.Cos(a) * (w1 * 0.48));
                        int ey = sy - 10 + (int)(System.Math.Sin(a) * (h1 * 0.55));
                        g.drawLine(sx, sy - 16, ex, ey);
                    }
                }
                else if (b.skillSlot == 6)
                {
                    int w6 = (int)(54 + System.Math.Sin(p * 3.14159) * 155);
                    int h6 = (int)(20 + System.Math.Sin(p * 3.14159) * 58);
                    Image r8 = GetTex("ring_sp8");
                    if (r8 != null) g.drawImageScale(r8, sx - w6 / 2, sy - 16 - h6 / 2, w6, h6, 0);
                }
                else if (b.skillSlot == 9)
                {
                    double dropP = System.Math.Min(1.0, p * 2.0);
                    double boomP = System.Math.Max(0.0, (p - 0.38) / 0.62);
                    int dropY = (int)(-150 * (1.0 - dropP));
                    for (int k = 0; k < 9; k++)
                    {
                        string nm = (k == 8) ? "ring_sp9" : ((k == 7) ? "ring_sp8" : ((k == 6) ? "ring_sp7" : ("ring_" + ((k % 6) + 1))));
                        Image rk = GetTex(nm);
                        int wk = (int)(64 + k * 14 + boomP * 280);
                        int hk = (int)(24 + k * 5 + boomP * 102);
                        int yk = sy + dropY - k * 8;
                        if (rk != null) g.drawImageScale(rk, sx - wk / 2, yk - hk / 2, wk, hk, 0);
                    }
                    if (boomP > 0.0)
                    {
                        g.setColor(0xFDE047, (float)(0.78 * (1.0 - boomP)));
                        g.fillRect(sx - 14, sy - 190, 28, 195);
                    }
                }
            }
        }
    }
}

using System;
using System.Collections.Generic;

namespace Game2
{
    public static class ZeusHonHoanVfx
    {
        public class RingState
        {
            public bool enabled;
            public int[] tiers = new int[10];
            public long animStartMs;
            public bool animExpanding;
            public long buff6EndMs;
        }

        private class SkillBurst
        {
            public int ownerId;
            public int skillSlot; // 3, 6, 9, 10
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
            if (slotIdx == 9) return "sp10";
            if (slotIdx == 6) return "sp7";
            if (slotIdx == 7) return "sp8";
            if (slotIdx == 8) return "sp9";
            int t = (tier < 1 || tier > 6) ? 1 : tier;
            return "r" + t;
        }

        public static string GetRingUiIconName(int slotIdx, int tier)
        {
            if (slotIdx == 9) return "ring_sp10";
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
                for (int i = 0; i < 10 && i < tiers.Length; i++)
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
                for (int i = 0; i < 10; i++) ZeusHonHoanScr.myRings[i] = st.tiers[i];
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
            b.durationMs = (skillSlot == 10) ? 2300L : ((skillSlot == 9) ? 1850L : ((skillSlot == 6) ? 1250L : 950L));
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

        // 0.0f = trang thai binh thuong (xep phang dong tam duoi chan); 1.0f = trang thai bat chien dau (bay nang 3D quanh than)
        private static float ComputeLiftProgress(RingState st, long now)
        {
            long el = now - st.animStartMs;
            if (st.enabled)
            {
                if (st.animExpanding && el >= 0L && el < 460L)
                {
                    double u = el / 460.0;
                    return (float)(1.0 - (1.0 - u) * (1.0 - u));
                }
                return 1.0f;
            }
            else
            {
                if (!st.animExpanding && el >= 0L && el < 360L)
                {
                    double u = el / 360.0;
                    return (float)(1.0 - u * u);
                }
                return 0.0f;
            }
        }

        private static float ComputePopScale(RingState st, int orderIdx, long now)
        {
            if (st.enabled && st.animExpanding)
            {
                long el = now - st.animStartMs - (long)orderIdx * 35L;
                if (el >= 0L && el < 380L)
                {
                    double u = el / 380.0;
                    return (float)(1.0 + 0.14 * System.Math.Sin(u * 3.14159));
                }
            }
            return 1.0f;
        }

        private static void PaintCharRingsLayer(mGraphics g, Char c, bool isFront)
        {
            if (c == null || c.isHide) return;
            RingState st;
            if (!playerRings.TryGetValue(c.charID, out st)) return;

            // Dem xem da mo it nhat 1 vong chua
            int totalUnlocked = 0;
            for (int i = 0; i < 10; i++) if (st.tiers[i] >= 1 && st.tiers[i] <= 6) totalUnlocked++;
            if (totalUnlocked == 0) return;

            long now = mSystem.currentTimeMillis();
            float lift = ComputeLiftProgress(st, now);

            // Trang thai binh thuong (lift == 0): ve tron bo xep phang dong tam duoi chan o lop BACK (truoc khi ve nhan vat)
            if (lift <= 0.01f && isFront) return;

            double tSec = now * 0.0030;
            int order = 0;

            // Khi o mat dat (lift ~ 0), ve tu vong lon nhat (ngoai cung) vao vong nho nhat (trong cung) de chong lop dep nhu Tran Phap!
            if (lift <= 0.01f)
            {
                // Thu thap danh sach slot da mo
                int[] slots = new int[10];
                int cnt = 0;
                for (int i = 0; i < 10; i++) if (st.tiers[i] >= 1 && st.tiers[i] <= 6) slots[cnt++] = i;

                for (int idx = cnt - 1; idx >= 0; idx--)
                {
                    int slotIdx = slots[idx];
                    int tier = st.tiers[slotIdx];
                    double pulse = 1.0 + System.Math.Sin(tSec * 1.8 + idx * 0.6) * 0.018;
                    double flatW = (slotIdx == 9 ? 148.0 : (46.0 + idx * 11.0)) * pulse;
                    double flatH = flatW * 0.34;
                    int drawW = (int)flatW;
                    int drawH = (int)flatH;
                    int ringCenterY = c.cy + 2;

                    int ringNum = slotIdx + 1;
                    long periodMs = 88L + (long)slotIdx * 6L;
                    int step = (int)((now / periodMs) % 8L);
                    int frame = (ringNum % 2 == 1) ? ((8 - step) % 8) : step;

                    string prefix = GetRingPrefix(slotIdx, tier);
                    Image bk = GetTex(prefix + "_b_" + frame);
                    Image fr = GetTex(prefix + "_f_" + frame);
                    if (bk != null) g.drawImageScale(bk, c.cx - drawW / 2, ringCenterY - drawH / 2, drawW, drawH, 0);
                    if (fr != null) g.drawImageScale(fr, c.cx - drawW / 2, ringCenterY - drawH / 2, drawW, drawH, 0);
                }
                return;
            }

            // Trang thai bat chien dau / chuyen tiep: bay nang 3D tach lop Back / Front quanh than
            for (int slotIdx = 0; slotIdx < 10; slotIdx++)
            {
                int tier = st.tiers[slotIdx];
                if (tier < 1 || tier > 6) continue;

                float pop = ComputePopScale(st, order, now);
                double pulse = 1.0 + System.Math.Sin(tSec * 2.0 + order * 0.8) * 0.028;

                double flatW = (slotIdx == 9) ? 148.0 : (46.0 + order * 11.0);
                double combatW = (slotIdx == 9) ? 122.0 : (52.0 + order * 6.8);
                double curW = (flatW + (combatW - flatW) * lift) * pulse * pop;
                double curH = curW * (0.34 + 0.035 * lift);

                int drawW = (int)curW;
                int drawH = (int)curH;
                if (drawW >= 4 && drawH >= 2)
                {
                    double wave = System.Math.Sin(tSec * 1.45 + order * 0.65);
                    double flatY = c.cy + 2.0;
                    double combatY = c.cy + 4.0 - order * 3.5 + wave * 1.2;
                    int ringCenterY = (int)(flatY + (combatY - flatY) * lift);

                    // Vong so le (1,3,5,7,9) quay sang TRAI; Vong so chan (2,4,6,8,10) quay sang PHAI
                    int ringNum = slotIdx + 1;
                    long periodMs = 76L + (long)slotIdx * 5L;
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
                order++;
            }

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

        public static void PaintCharRings(mGraphics g, Char c)
        {
            PaintCharRingsBack(g, c);
        }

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
                else if (b.skillSlot == 9 || b.skillSlot == 10)
                {
                    int cnt = (b.skillSlot == 10) ? 10 : 9;
                    double dropP = System.Math.Min(1.0, p * 2.0);
                    double boomP = System.Math.Max(0.0, (p - 0.35) / 0.65);
                    int dropY = (int)(-160 * (1.0 - dropP));
                    for (int k = 0; k < cnt; k++)
                    {
                        string nm = (k == 9) ? "ring_sp10" : ((k == 8) ? "ring_sp9" : ((k == 7) ? "ring_sp8" : ((k == 6) ? "ring_sp7" : ("ring_" + ((k % 6) + 1)))));
                        Image rk = GetTex(nm);
                        int wk = (int)(66 + k * 14 + boomP * ((b.skillSlot == 10) ? 340 : 270));
                        int hk = (int)(25 + k * 5 + boomP * ((b.skillSlot == 10) ? 126 : 100));
                        int yk = sy + dropY - k * 8;
                        if (rk != null) g.drawImageScale(rk, sx - wk / 2, yk - hk / 2, wk, hk, 0);
                    }
                    if (boomP > 0.0)
                    {
                        g.setColor((b.skillSlot == 10) ? 0xFFFBEB : 0xFDE047, (float)(0.82 * (1.0 - boomP)));
                        g.fillRect(sx - ((b.skillSlot == 10) ? 20 : 14), sy - 200, (b.skillSlot == 10) ? 40 : 28, 205);
                    }
                }
            }
        }
    }
}

using System;
using System.Collections.Generic;

namespace Game3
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

        private static readonly int[] TIER_RGB = {
            0x9CA3AF, // 0 locked
            0xE5F2FF, // 1 Trang 10 nam
            0xFACC15, // 2 Vang 100 nam
            0xC084FC, // 3 Tim 1.000 nam
            0x7E22CE, // 4 Den huyen 10.000 nam
            0xEF4444, // 5 Do 100.000 nam
            0xFDE047  // 6 Than Kim 1.000.000 nam
        };

        public static Image GetTex(string name)
        {
            Image img;
            if (texCache.TryGetValue(name, out img)) return img;
            img = GameCanvas.loadImage("/HonHoanVfx/" + name + ".png");
            texCache[name] = img;
            return img;
        }

        public static int GetTierColor(int tier)
        {
            if (tier < 0 || tier >= TIER_RGB.Length) return 0xFFFFFF;
            return TIER_RGB[tier];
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
            b.durationMs = (skillSlot == 9) ? 1800L : ((skillSlot == 6) ? 1200L : 950L);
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

        // Ve cac vong Hon Hoan xep tang duoi chan nhan vat (kieu Chan Menh) co thu phong khi bat / vao game
        public static void PaintCharRings(mGraphics g, Char c)
        {
            if (c == null || c.isHide) return;
            RingState st;
            if (!playerRings.TryGetValue(c.charID, out st)) return;

            long now = mSystem.currentTimeMillis();
            float scale = 1.0f;
            if (st.enabled)
            {
                long el = now - st.animStartMs;
                if (st.animExpanding && el >= 0L && el < 480L)
                {
                    // Ease-out back pop: 0.05 -> 1.15 -> 1.0
                    double u = el / 480.0;
                    if (u < 0.7)
                    {
                        double p = u / 0.7;
                        double e = 1.0 - (1.0 - p) * (1.0 - p);
                        scale = (float)(0.05 + 1.10 * e);
                    }
                    else
                    {
                        double p = (u - 0.7) / 0.3;
                        scale = (float)(1.15 - 0.15 * p);
                    }
                }
            }
            else
            {
                long el = now - st.animStartMs;
                if (!st.animExpanding && el >= 0L && el < 240L)
                {
                    scale = (float)(1.0 - el / 240.0);
                }
                else
                {
                    return;
                }
            }

            if (scale <= 0.02f) return;

            // Gom danh sach cac vong da mo (1..9)
            int[] unlockedTiers = new int[9];
            int count = 0;
            for (int i = 0; i < 9; i++)
            {
                if (st.tiers[i] >= 1 && st.tiers[i] <= 6)
                {
                    unlockedTiers[count++] = st.tiers[i];
                }
            }
            if (count == 0) return;

            double tSec = now * 0.0032;

            // Ve tu vong ngoai/duoi len vong trong/tren duoi chan nhan vat (c.cy)
            for (int k = count - 1; k >= 0; k--)
            {
                int tier = unlockedTiers[k];
                Image rImg = GetTex("ring_" + tier);

                // Xep tang nhe duoi chan nhan vat nhu Chan Menh, dao dong nhip sin muot ma
                double wave = System.Math.Sin(tSec * 1.4 + k * 0.75);
                float pulse = 1.0f + (float)(System.Math.Sin(tSec * 2.1 + k * 0.9) * 0.04);
                int baseW = 46 + k * 5;
                int baseH = 16 + (int)(k * 1.6);
                int drawW = (int)(baseW * scale * pulse);
                int drawH = (int)(baseH * scale * pulse);
                if (drawW < 4 || drawH < 2) continue;

                int stackOffsetY = (k - count / 2) * 3 + (int)(wave * 2.0);
                int ringCenterY = c.cy + 1 + stackOffsetY;

                if (rImg != null)
                {
                    g.drawImageScale(rImg, c.cx - drawW / 2, ringCenterY - drawH / 2, drawW, drawH, 0);
                }
                else
                {
                    g.setColor(GetTierColor(tier), 0.75f);
                    g.drawRect(c.cx - drawW / 2, ringCenterY - drawH / 2, drawW, drawH);
                }

                // Hat linh khi xoay quanh vien vong Hon Hoan
                double dir = (k % 2 == 0) ? 1.0 : -1.0;
                double ang = tSec * (1.8 + k * 0.15) * dir + k * 1.1;
                int rx = drawW / 2 - 2;
                int ry = drawH / 2 - 1;
                int px1 = c.cx + (int)(System.Math.Cos(ang) * rx);
                int py1 = ringCenterY + (int)(System.Math.Sin(ang) * ry);
                int px2 = c.cx + (int)(System.Math.Cos(ang + 3.14159) * rx);
                int py2 = ringCenterY + (int)(System.Math.Sin(ang + 3.14159) * ry);
                g.setColor(GetTierColor(tier), 0.95f);
                g.fillRect(px1 - 1, py1 - 1, 3, 3);
                g.fillRect(px2 - 1, py2 - 1, 2, 2);
            }

            // Hao quang Hon Vuc Bat Diet (Hon Ky 6) dang bat
            if (now < st.buff6EndMs)
            {
                double p6 = 0.5 + 0.5 * System.Math.Sin(now * 0.008);
                int auraW = (int)(66 + p6 * 12);
                int auraH = (int)(26 + p6 * 6);
                Image r6 = GetTex("ring_5");
                if (r6 != null)
                {
                    g.drawImageScale(r6, c.cx - auraW / 2, c.cy - 22 - auraH / 2, auraW, auraH, 0);
                }
            }
        }

        // Ve VFX no sat thuong cho 3 Hon Ky Chu Dong (goi trong GameScr.paint o toa do man hinh)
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
                Image rImg = GetTex("ring_" + b.tier);

                if (b.skillSlot == 3)
                {
                    // Loi Dinh Hon Tram: 2 song xung kich mo rong nhanh + tia set
                    int w1 = (int)(50 + p * 280);
                    int h1 = (int)(18 + p * 95);
                    if (rImg != null) g.drawImageScale(rImg, sx - w1 / 2, sy - 6 - h1 / 2, w1, h1, 0);
                    g.setColor(0xFDE047, (float)(1.0 - p));
                    for (int k = 0; k < 6; k++)
                    {
                        double a = k * 1.047 + p * 2.5;
                        int ex = sx + (int)(System.Math.Cos(a) * (w1 * 0.48));
                        int ey = sy - 10 + (int)(System.Math.Sin(a) * (h1 * 0.55));
                        g.drawLine(sx, sy - 16, ex, ey);
                    }
                }
                else if (b.skillSlot == 6)
                {
                    // Hon Vuc Bat Diet: vong bao ho bung sang quanh nhan vat
                    int w6 = (int)(40 + System.Math.Sin(p * 3.14159) * 140);
                    int h6 = (int)(16 + System.Math.Sin(p * 3.14159) * 52);
                    Image r5 = GetTex("ring_5");
                    if (r5 != null) g.drawImageScale(r5, sx - w6 / 2, sy - 18 - h6 / 2, w6, h6, 0);
                    if (rImg != null) g.drawImageScale(rImg, sx - w6 / 2, sy - 2 - h6 / 2, w6, h6, 0);
                }
                else if (b.skillSlot == 9)
                {
                    // Than Phat Cuu Hoan: 9 vong lon giang tu tren cao xuong & no tung
                    double dropP = System.Math.Min(1.0, p * 2.0);
                    double boomP = System.Math.Max(0.0, (p - 0.4) / 0.6);
                    int dropY = (int)(-140 * (1.0 - dropP));
                    for (int k = 0; k < 9; k++)
                    {
                        int t = (k % 6) + 1;
                        Image rk = GetTex("ring_" + t);
                        int wk = (int)(60 + k * 12 + boomP * 260);
                        int hk = (int)(20 + k * 4 + boomP * 85);
                        int yk = sy + dropY - k * 8;
                        if (rk != null) g.drawImageScale(rk, sx - wk / 2, yk - hk / 2, wk, hk, 0);
                    }
                    if (boomP > 0.0)
                    {
                        g.setColor(0xFDE047, (float)(0.75 * (1.0 - boomP)));
                        g.fillRect(sx - 12, sy - 180, 24, 185);
                    }
                }
            }
        }
    }
}

using System;
using System.Collections.Generic;

namespace Game1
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

            // Theo doi di chuyen de phong to & xoay nhanh 0.5s (KHONG phat am thanh)
            public int lastCx, lastCy;
            public bool posInit;
            public long moveBurstStartMs = -999999L;

            // Hieu ung tung Hon Ky rieng cho vong (slotIdx 2=HK3, 5=HK6, 8=HK9, 9=HK10)
            public int activeSkillSlotIdx = -1;
            public long activeSkillStartMs = -999999L;
            public int lockedSoundMask = 0;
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

        public static void PruneStale()
        {
            if (playerRings.Count <= 32) return;
            HashSet<int> alive = new HashSet<int>();
            Char me = Char.myCharz();
            if (me != null) alive.Add(me.charID);
            if (GameScr.vCharInMap != null)
            {
                for (int i = 0; i < GameScr.vCharInMap.size(); i++)
                {
                    Char c = GameScr.vCharInMap.elementAt(i) as Char;
                    if (c != null) alive.Add(c.charID);
                }
            }
            List<int> drop = new List<int>();
            foreach (int k in playerRings.Keys)
            {
                if (!alive.Contains(k)) drop.Add(k);
            }
            for (int i = 0; i < drop.Count; i++) playerRings.Remove(drop[i]);
        }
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
            int t = (tier < 1 || tier > 6) ? 1 : tier;
            if (slotIdx == 9 && t >= 6) return "sp10";
            return "r" + t;
        }

        // V17: Ve vong Hon Hoan xoay 3D truc tiep trong giao dien (giong het nhu dang deo tren nguoi)
        public static void DrawUiSpinRing(mGraphics g, int slotIdx, int tier, int cx, int cy, int w, int h, long now)
        {
            if (tier < 1 || tier > 6) return;
            int ringNum = slotIdx + 1;
            long periodMs = 56L + (long)slotIdx * 4L;
            int step = (int)((now / periodMs) % 8L);
            int frame = (ringNum % 2 == 1) ? ((8 - step) % 8) : step;
            string prefix = GetRingPrefix(slotIdx, tier);
            Image bk = GetTex(prefix + "_b_" + frame);
            Image fr = GetTex(prefix + "_f_" + frame);
            if (bk != null) g.drawImageScale(bk, cx - w / 2, cy - h / 2, w, h, 0);
            if (fr != null) g.drawImageScale(fr, cx - w / 2, cy - h / 2, w, h, 0);

            // Neu la khung preview lon (w >= 80): ve them 6 hat nang luong spark xoay quanh vong
            if (w >= 80)
            {
                Image sp = GetTex("spark_" + tier);
                if (sp != null)
                {
                    double t = now * 0.0028;
                    for (int k = 0; k < 6; k++)
                    {
                        double a = t + k * 1.0472;
                        int sx = cx + (int)(System.Math.Cos(a) * (w * 0.48));
                        int sy = cy + (int)(System.Math.Sin(a) * (h * 0.46));
                        g.drawImageScale(sp, sx - 5, sy - 5, 10, 10, 0);
                    }
                }
            }
        }

        public static string GetRingUiIconName(int slotIdx, int tier)
        {
            int t = (tier < 1 || tier > 6) ? 1 : tier;
            if (slotIdx == 9 && t >= 6) return "ring_sp10";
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
                st.lockedSoundMask = 0;
                Char meSfx = Char.myCharz();
                if (meSfx != null && meSfx.charID == charId) ZeusSfx.PlayHonHoanBurst();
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

        public static void TriggerRingExpandIfIdle(int ownerId, int skillSlot, int tier, int tx, int ty)
        {
            long now = mSystem.currentTimeMillis();
            for (int i = activeBursts.Count - 1; i >= 0; i--)
            {
                if (activeBursts[i].ownerId == ownerId && now - activeBursts[i].startMs < 350L) return;
            }
            SpawnSkillVfx(ownerId, skillSlot, tier, tx, ty);
        }

        public static void SpawnSkillVfx(int ownerId, int skillSlot, int tier, int tx, int ty)
        {
            if (skillSlot == 10) { RingState st10; if (playerRings.TryGetValue(ownerId, out st10) && st10.enabled && st10.tiers[9] > 0) { st10.activeSkillSlotIdx = 9; st10.activeSkillStartMs = mSystem.currentTimeMillis(); } ZeusSkillBannerVfx.SpawnSkill10(ownerId, tx, ty); return; }
            long now = mSystem.currentTimeMillis();
            SkillBurst b = new SkillBurst();
            b.ownerId = ownerId;
            b.skillSlot = skillSlot;
            b.tier = (tier < 1 || tier > 6) ? 1 : tier;
            b.tx = tx;
            b.ty = ty;
            b.startMs = now;
            b.durationMs = (skillSlot == 10) ? 1400L : 1150L;
            activeBursts.Add(b);
            // [Patched] Suppressed old ThanKhi title on VoHon/HonHoan cast

            RingState st;
            if (playerRings.TryGetValue(ownerId, out st))
            {
                st.activeSkillSlotIdx = (skillSlot == 3) ? 2 : ((skillSlot == 6) ? 5 : ((skillSlot == 9) ? 8 : 9));
                st.activeSkillStartMs = now;
                Char meSfx = Char.myCharz();
                if (meSfx != null && meSfx.charID == ownerId && (skillSlot == 10 || ZeusVoHonScr.myVoHonId < 1 || ZeusVoHonScr.myVoHonId > 5)) ZeusSfx.PlayHonHoanSkill(skillSlot);

                if (skillSlot == 6)
                {
                    long durMs = (8 + b.tier) * 1000L;
                    st.buff6EndMs = now + durMs;
                }
            }
        }

        private static float ComputeLiftProgress(RingState st, long now)
        {
            long el = now - st.animStartMs;
            if (st.enabled)
            {
                if (st.animExpanding && el >= 0L && el < 360L)
                {
                    return (float)(el / 360.0);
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

        // V16 Intro 6 giay (kieu Hao Thien Chuy):
        // - Pha 1 (0..3000ms): Nang len cao den 400px + dan rong hinh pheu nguoc + tang toc xoay nhanh dan
        // - Pha 2 (3000..6000ms): Thu gon & roi khop tung vong 1..N ve dung vi tri duoi chan khi tat
        private static bool ComputeSkyDropAndLock(RingState st, int orderIdx, int totalUnlocked, long now, out double dropYOffset, out double snapScale, out double spinAccel, out bool justLocked)
        {
            dropYOffset = 0.0;
            snapScale = 1.0;
            spinAccel = 0.0;
            justLocked = false;
            if (!st.enabled || !st.animExpanding) return true;

            long el = now - st.animStartMs;
            if (el < 0L || el >= 6150L) return true;

            double rankNorm = (totalUnlocked > 1) ? ((double)orderIdx / (double)(totalUnlocked - 1)) : 1.0;
            double peakHeight = 48.0 + rankNorm * 352.0; // Vong cao nhat dat dung 400px
            double peakScale = 1.18 + rankNorm * 0.92;   // Dan rong hinh pheu nguoc (vong tren rong nhat)

            if (el < 3000L)
            {
                double u = (double)el / 3000.0;
                double upEase = 1.0 - (1.0 - u) * (1.0 - u);
                dropYOffset = -peakHeight * upEase;
                snapScale = 1.0 + (peakScale - 1.0) * upEase;
                spinAccel = u; // 0.0 -> 1.0: quay nhanh dan trong 3 giay
                return true;
            }

            double stagger = (totalUnlocked > 1) ? (2200.0 / (double)(totalUnlocked - 1)) : 0.0;
            long dropStart = 3000L + (long)(orderIdx * stagger);
            long dropDur = 660L;
            long lockDur = 140L;

            if (el < dropStart)
            {
                // Cho den luot: giu cao 400px dang xoay cuc nhanh
                dropYOffset = -peakHeight;
                snapScale = peakScale;
                spinAccel = 1.0;
                return true;
            }
            long dEl = el - dropStart;
            if (dEl < dropDur)
            {
                double p = (double)dEl / (double)dropDur;
                double ease = p * p * (3.0 - 2.0 * p);
                dropYOffset = -peakHeight * (1.0 - ease);
                snapScale = peakScale + (1.0 - peakScale) * ease;
                spinAccel = 1.0 - 0.55 * ease;
                return true;
            }
            long lockEl = dEl - dropDur;
            if (lockEl < lockDur)
            {
                double u = (double)lockEl / (double)lockDur;
                snapScale = 1.0 + 0.22 * System.Math.Sin(u * 3.14159);
                justLocked = true;
                return true;
            }
            return true;
        }

        private static void CheckMoveBurst(RingState st, Char c, long now)
        {
            if (!st.posInit)
            {
                st.lastCx = c.cx;
                st.lastCy = c.cy;
                st.posInit = true;
                return;
            }
            bool moved = (System.Math.Abs(c.cx - st.lastCx) >= 2 || System.Math.Abs(c.cy - st.lastCy) >= 2
                          || c.statusMe == 2 || c.statusMe == 3 || c.statusMe == 4 || c.statusMe == 10);
            st.lastCx = c.cx;
            st.lastCy = c.cy;

            // CHI phong to & xoay nhanh 0.5s, KHONG phat am thanh khi di chuyen
            if (moved && (now - st.moveBurstStartMs > 650L))
            {
                st.moveBurstStartMs = now;
            }
        }

        private static double ComputeMoveBurstFactor(RingState st, long now, out bool fastSpin)
        {
            long el = now - st.moveBurstStartMs;
            if (el >= 0L && el < 500L)
            {
                fastSpin = true;
                double u = el / 500.0;
                return 1.0 + 0.30 * System.Math.Sin(u * 3.14159);
            }
            fastSpin = false;
            return 1.0;
        }

        // Ve cot sang giang the 420px + cap vong xoay cheo doi xung luc bat Hon Hoan (0..3600ms)
        private static void PaintIntroPillarAndCross(mGraphics g, Char c, RingState st, long now, bool isFront)
        {
            if (!st.enabled || !st.animExpanding) return;
            long el = now - st.animStartMs;
            if (el < 0L || el >= 3600L) return;

            double u = (double)el / 3600.0;
            double env = (el < 400L) ? ((double)el / 400.0) : ((el > 3000L) ? System.Math.Max(0.0, 1.0 - (el - 3000.0) / 600.0) : (0.85 + 0.15 * System.Math.Sin(el * 0.012)));

            // Cot sang dung cao 420px theo truc nang Hon Hoan (ve o lop BACK)
            if (!isFront)
            {
                Image beam = GetTex("pillar_beam");
                if (beam != null)
                {
                    int bw = (int)(36 + env * 46);
                    int bh = (int)(120 + System.Math.Min(1.0, el / 2200.0) * 310);
                    g.drawImageScale(beam, c.cx - bw / 2, c.cy - bh + 12, bw, bh, 0);
                }
            }

            // Cap vong xoay cheo doi xung (+28 deg & -28 deg) quanh cot sang luc khoi dong (0..900ms)
            if (el < 900L)
            {
                double du = (double)el / 900.0;
                double dEnv = System.Math.Sin(du * 3.14159);
                int f = (int)((now / 65L) % 4L);
                int dw = (int)(92 + dEnv * 58);
                int dh = (int)(62 + dEnv * 40);
                int cyCross = c.cy - 24;
                Image dl = GetTex("diag_l_" + f);
                Image dr = GetTex("diag_r_" + ((f + 2) % 4));
                if (!isFront && dl != null)
                {
                    g.drawImageScale(dl, c.cx - dw / 2, cyCross - dh / 2, dw, dh, 0);
                }
                if (isFront && dr != null)
                {
                    g.drawImageScale(dr, c.cx - dw / 2, cyCross - dh / 2, dw, dh, 0);
                }
            }
        }

        private static void PaintCharRingsLayer(mGraphics g, Char c, bool isFront)
        {
            if (c == null || c.isHide) return;
            RingState st;
            if (!playerRings.TryGetValue(c.charID, out st)) return;

            int totalUnlocked = 0;
            for (int i = 0; i < 10; i++) if (st.tiers[i] >= 1 && st.tiers[i] <= 6) totalUnlocked++;
            if (totalUnlocked == 0) return;

            long now = mSystem.currentTimeMillis();
            if (!isFront)
            {
                CheckMoveBurst(st, c, now);
            }

            float lift = ComputeLiftProgress(st, now);
            if (lift <= 0.01f && isFront) return;

            bool fastSpin;
            double moveScale = ComputeMoveBurstFactor(st, now, out fastSpin);
            double tSec = now * 0.0030;

            long skEl = now - st.activeSkillStartMs;
            bool skillActive = (st.activeSkillSlotIdx >= 0 && skEl >= 0L && skEl < 1150L);

            // Trang thai binh thuong (chua bat chien dau): xep phang dong tam duoi chan
            if (lift <= 0.01f)
            {
                int[] slots = new int[10];
                int cnt = 0;
                for (int i = 0; i < 10; i++) if (st.tiers[i] >= 1 && st.tiers[i] <= 6) slots[cnt++] = i;

                long baseDiv = fastSpin ? 36L : 62L;
                bool fewRings = (cnt <= 6);
                for (int idx = cnt - 1; idx >= 0; idx--)
                {
                    int slotIdx = slots[idx];
                    int tier = st.tiers[slotIdx];
                    bool isOuter = (idx == cnt - 1);
                    double pulse = 1.0 + System.Math.Sin(tSec * 1.8 + idx * 0.6) * 0.018;
                    double baseFlat = (slotIdx == 9) ? 152.0 : (fewRings ? (56.0 + idx * 14.5) : (48.0 + idx * 11.2));
                    if (isOuter && cnt >= 2) baseFlat *= 1.12;
                    double flatW = baseFlat * pulse * moveScale;
                    double flatH = flatW * 0.34;
                    int drawW = (int)flatW;
                    int drawH = (int)flatH;
                    int ringCenterY = c.cy + 2;

                    int ringNum = slotIdx + 1;
                    long periodMs = baseDiv + (long)slotIdx * 4L;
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

            // Ve cot sang + cap vong xoay cheo doi xung luc moi bat len
            PaintIntroPillarAndCross(g, c, st, now, isFront);

            // Trang thai bat chien dau:
            // - It vong (2..6): ban kinh rong hon & gian cach thoang hon
            // - Vong ngoai cung luon noi bat hon (+14% kich thuoc + vien hao quang kep)
            bool isFew = (totalUnlocked <= 6);
            bool isMovingNow = (c.statusMe == 2 || c.statusMe == 3 || c.statusMe == 4 || c.statusMe == 10);
            int order = 0;

            for (int slotIdx = 0; slotIdx < 10; slotIdx++)
            {
                int tier = st.tiers[slotIdx];
                if (tier < 1 || tier > 6) continue;

                double dropY, snapScale, spinAccel;
                bool justLocked;
                if (!ComputeSkyDropAndLock(st, order, totalUnlocked, now, out dropY, out snapScale, out spinAccel, out justLocked))
                {
                    order++;
                    continue;
                }

                bool isOutermost = (order == totalUnlocked - 1);
                bool isThisSkillRing = (skillActive && slotIdx == st.activeSkillSlotIdx);
                double pulse = 1.0 + System.Math.Sin(tSec * 2.0 + order * 0.8) * 0.020;

                // Vi tri nghi sau khi thu gon = DUNG vi tri duoi chan nhu luc tat Hon Hoan
                double flatW = (slotIdx == 9) ? 152.0 : (isFew ? (56.0 + order * 14.5) : (48.0 + order * 11.2));
                if (isOutermost && totalUnlocked >= 2)
                {
                    flatW *= 1.14;
                }
                double curW = flatW * pulse * moveScale * snapScale;

                double flatY = c.cy + 2.0;
                double curY = flatY + dropY * 0.72;

                // Tang toc xoay muot tu 78ms -> 20ms trong 3s nang cao, binh thuong quay nhe nhang duoi chan
                long basePeriod = (spinAccel > 0.01) ? (long)(58.0 - 40.0 * spinAccel) : (fastSpin ? 34L : 58L);
                long periodMs = System.Math.Max(18L, basePeriod + (long)(slotIdx * (spinAccel > 0.01 ? (4.0 * (1.0 - 0.7 * spinAccel)) : 4.0)));

                if (isThisSkillRing)
                {
                    double u = skEl / 1150.0;
                    double liftBoost;
                    double expandW;
                    if (u < 0.30)
                    {
                        double p = u / 0.30;
                        liftBoost = 34.0 * p;
                        expandW = 40.0 * p;
                    }
                    else if (u < 0.60)
                    {
                        double p = (u - 0.30) / 0.30;
                        double e = System.Math.Sin(p * 1.5708);
                        liftBoost = 34.0 + 10.0 * e;
                        expandW = 40.0 + 440.0 * e;
                    }
                    else
                    {
                        double p = (u - 0.60) / 0.40;
                        double rev = 1.0 - p * p;
                        liftBoost = 44.0 * rev;
                        expandW = 480.0 * rev;
                    }
                    curY -= liftBoost;
                    curW += expandW;
                    periodMs = 24L;
                }

                double curH = curW * (0.34 + 0.03 * lift);
                int drawW = (int)curW;
                int drawH = (int)curH;
                if (drawW >= 4 && drawH >= 2)
                {
                    int ringNum = slotIdx + 1;
                    int step = (int)((now / periodMs) % 8L);
                    int frame = (ringNum % 2 == 1) ? ((8 - step) % 8) : step;

                    string prefix = GetRingPrefix(slotIdx, tier);
                    string halfTag = isFront ? "_f_" : "_b_";
                    Image rImg = GetTex(prefix + halfTag + frame);
                    if (rImg != null)
                    {
                        if (justLocked && (st.lockedSoundMask & (1 << order)) == 0)
                        {
                            st.lockedSoundMask |= (1 << order);
                            Char meSfx = Char.myCharz();
                            if (meSfx != null && meSfx.charID == c.charID) ZeusSfx.PlayHonHoanLock(order);
                        }

                        // Vong ngoai cung luon co lop hao quang phu noi bat hon
                        if (isOutermost && totalUnlocked >= 2)
                        {
                            int ow = drawW + 10;
                            int oh = drawH + 4;
                            g.drawImageScale(rImg, c.cx - ow / 2, (int)curY - oh / 2, ow, oh, 0);
                        }

                        g.drawImageScale(rImg, c.cx - drawW / 2, (int)curY - drawH / 2, drawW, drawH, 0);

                        if (isThisSkillRing || justLocked)
                        {
                            // Tier-matched flare glow (red for blood ring, purple for purple ring, etc.)
                            Image glowImg = GetTex(prefix + halfTag + frame);
                            if (glowImg != null)
                            {
                                int gw = drawW + (isThisSkillRing ? 20 : 14);
                                int gh = drawH + (isThisSkillRing ? 8 : 6);
                                g.drawImageScale(glowImg, c.cx - gw / 2, (int)curY - gh / 2, gw, gh, 0);
                            }
                        }
                    }
                }
                order++;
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
            ZeusPlanetSkillVfx.PaintWorld(g);
            ZeusSkillBannerVfx.PaintWorld(g);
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
                    Image burstImg = GetTex("hk3_burst");
                    if (burstImg != null)
                    {
                        double ease = 1.0 - (1.0 - p) * (1.0 - p);
                        int bw = (int)(70 + ease * 290);
                        int bh = (int)(bw * 0.42);
                        g.drawImageScale(burstImg, sx - bw / 2, sy - 14 - bh / 2, bw, bh, 0);
                    }
                }
                else if (b.skillSlot == 9 || b.skillSlot == 10)
                {
                    double boomP = System.Math.Max(0.0, (p - 0.25) / 0.75);
                    if (boomP > 0.0)
                    {
                        Image beamImg = GetTex("hk9_beam");
                        if (beamImg != null)
                        {
                            double env = (boomP < 0.20) ? (boomP / 0.20) : System.Math.Max(0.0, 1.0 - (boomP - 0.20) / 0.80);
                            int bw = (int)(68 + env * 72);
                            int bh = (int)(260 + env * 90);
                            g.drawImageScale(beamImg, sx - bw / 2, sy - bh + 28, bw, bh, 0);
                        }
                    }
                }
            }
        }
    }
}

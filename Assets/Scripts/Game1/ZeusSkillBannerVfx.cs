using System;
using System.Collections.Generic;

namespace Game1
{
    public static class ZeusSkillBannerVfx
    {
        private class Skill10Anim
        {
            public int ownerId;
            public int tx;
            public int ty;
            public long startMs;
            public long durationMs;
            public bool shocked;
        }

        private class BannerAnim
        {
            public int ownerId;
            public string key;
            public int tx;
            public int ty;
            public long startMs;
            public long durationMs;
        }

        private static readonly List<Skill10Anim> activeSkill10 = new List<Skill10Anim>();
        private static readonly List<BannerAnim> activeBanners = new List<BannerAnim>();
        private static readonly Dictionary<int, long> lastCustomBannerMs = new Dictionary<int, long>();

        public static void PruneStale()
        {
            if (lastCustomBannerMs.Count <= 16) return;
            long now = mSystem.currentTimeMillis();
            List<int> drop = new List<int>();
            foreach (var kv in lastCustomBannerMs) if (now - kv.Value > 60000L) drop.Add(kv.Key);
            for (int i = 0; i < drop.Count; i++) lastCustomBannerMs.Remove(drop[i]);
        }
        private static readonly Dictionary<string, Image> texCache = new Dictionary<string, Image>();

        private static Image GetHonHoanTex(string name)
        {
            string ck = "hh_" + name;
            Image img;
            if (texCache.TryGetValue(ck, out img)) return img;
            img = GameCanvas.loadImage("/HonHoanVfx/" + name + ".png");
            if (img != null) texCache[ck] = img;
            return img;
        }

        private static Image GetTitleTex(string key)
        {
            string ck = "tt_" + key;
            Image img;
            if (texCache.TryGetValue(ck, out img)) return img;
            img = GameCanvas.loadImage("/HonKyTitle/" + key + ".png");
            if (img != null) texCache[ck] = img;
            return img;
        }

        public static bool HasRecentBanner(int ownerId)
        {
            long ts;
            if (!lastCustomBannerMs.TryGetValue(ownerId, out ts)) return false;
            return (mSystem.currentTimeMillis() - ts) < 1200L;
        }

        private static void ResolveCasterPos(int ownerId, int fallbackX, int fallbackY, out int cx, out int cy)
        {
            Char me = Char.myCharz();
            Char caster = (me != null && me.charID == ownerId) ? me : GameScr.findCharInMap(ownerId);
            if (caster != null)
            {
                cx = caster.cx;
                cy = caster.cy;
            }
            else
            {
                cx = fallbackX;
                cy = fallbackY;
            }
        }

        private static void AddBanner(int ownerId, string key, int tx, int ty, long durationMs)
        {
            long now = mSystem.currentTimeMillis();
            lastCustomBannerMs[ownerId] = now;
            for (int i = activeBanners.Count - 1; i >= 0; i--)
            {
                if (activeBanners[i].ownerId == ownerId)
                {
                    activeBanners.RemoveAt(i);
                }
            }
            int bx, by;
            ResolveCasterPos(ownerId, tx, ty, out bx, out by);
            activeBanners.Add(new BannerAnim
            {
                ownerId = ownerId,
                key = key,
                tx = bx,
                ty = by,
                startMs = now,
                durationMs = durationMs
            });
            if (activeBanners.Count > 12) activeBanners.RemoveAt(0);
        }

        public static void SpawnVoHonTitle(int ownerId, int vhId, int evoTier, bool isCuuBao, int tx, int ty)
        {
            int v = (vhId >= 1 && vhId <= 5) ? vhId : 1;
            int t = (evoTier >= 1 && evoTier <= 3) ? evoTier : 1;
            string key = (v == 1 && t == 3 && isCuuBao) ? "vh_1_t3cb" : ("vh_" + v + "_t" + t);
            AddBanner(ownerId, key, tx, ty, (t >= 3) ? 1700L : 1450L);
        }

        public static void SpawnSkill10(int ownerId, int tx, int ty)
        {
            long now = mSystem.currentTimeMillis();
            for (int i = activeSkill10.Count - 1; i >= 0; i--)
            {
                if (activeSkill10[i].ownerId == ownerId && now - activeSkill10[i].startMs < 350L)
                {
                    return;
                }
            }
            activeSkill10.Add(new Skill10Anim
            {
                ownerId = ownerId,
                tx = tx,
                ty = ty,
                startMs = now,
                durationMs = 2080L,
                shocked = false
            });
            if (activeSkill10.Count > 12) activeSkill10.RemoveAt(0);
            AddBanner(ownerId, "s10_title", tx, ty, 1850L);
        }

        public static void PaintWorld(mGraphics g)
        {
            long now = mSystem.currentTimeMillis();

            // 1. Hand-drawn 8-frame animation for Skill 4 Vong 10 (Than Gioi Hang Lam)
            for (int i = activeSkill10.Count - 1; i >= 0; i--)
            {
                Skill10Anim a = activeSkill10[i];
                long el = now - a.startMs;
                if (el < 0L) continue;
                if (el >= a.durationMs)
                {
                    activeSkill10.RemoveAt(i);
                    continue;
                }
                int frame = (int)((el * 8L) / a.durationMs);
                if (frame < 0) frame = 0;
                if (frame > 7) frame = 7;

                if (!a.shocked && frame >= 2)
                {
                    a.shocked = true;
                    Char me = Char.myCharz();
                    if (me != null)
                    {
                        int dx = System.Math.Abs(me.cx - a.tx);
                        if (dx < 520 && GameScr.shock_scr < 4) GameScr.shock_scr = 4;
                    }
                }

                Image img = GetHonHoanTex("s10_f" + frame);
                if (img == null) continue;

                double p = (double)el / (double)a.durationMs;
                double scale = (p < 0.25) ? (0.86 + p * 0.76) : (1.05 + (p - 0.25) * 0.12);
                int drawSize = (int)(250.0 * scale);
                int sx = a.tx - GameScr.cmx;
                int sy = a.ty - GameScr.cmy;
                int drawX = sx - drawSize / 2;
                int drawY = sy + 26 - drawSize;
                g.drawImageScale(img, drawX, drawY, drawSize, drawSize, 0);
            }

            // 2. Cut-in Vietnamese skill title banners (Vo Hon 1..5 + Skill 4 Vong 10)
            for (int i = activeBanners.Count - 1; i >= 0; i--)
            {
                BannerAnim b = activeBanners[i];
                long dt = now - b.startMs;
                if (dt < 0L) continue;
                if (dt >= b.durationMs)
                {
                    activeBanners.RemoveAt(i);
                    continue;
                }
                Image tImg = GetTitleTex(b.key);
                if (tImg == null) continue;

                double prog = (double)dt / (double)b.durationMs;
                double pop = (dt < 160L) ? (0.80 + 0.20 * ((double)dt / 160.0)) : 1.0;
                int baseW = System.Math.Min(212, GameCanvas.w - 12);
                int dw = (int)(baseW * pop);
                int dh = dw * 140 / 560;
                int driftY = -(int)(prog * 16.0);

                int cx = b.tx - GameScr.cmx;
                int cy = b.ty - GameScr.cmy - 96 + driftY;

                int minX = dw / 2 + 6;
                int maxX = GameCanvas.w - dw / 2 - 6;
                if (maxX > minX)
                {
                    if (cx < minX) cx = minX;
                    if (cx > maxX) cx = maxX;
                }
                int minY = dh / 2 + 24;
                int maxY = GameCanvas.h - dh / 2 - 58;
                if (maxY > minY)
                {
                    if (cy < minY) cy = minY;
                    if (cy > maxY) cy = maxY;
                }

                g.drawImageScale(tImg, cx - dw / 2, cy - dh / 2, dw, dh, 0);
            }
        }
    }
}

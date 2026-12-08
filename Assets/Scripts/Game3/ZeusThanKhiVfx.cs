using System;
using System.Collections.Generic;

namespace Game3
{
    public static class ZeusThanKhiVfx
    {
        private class ActiveVfx
        {
            public int ownerId;
            public int tkId;
            public int resTkId;
            public int tx, ty;
            public long startMs;
            public long durationMs;
            public int ringSlot;
            public int ringTier;
        }

        private static readonly List<ActiveVfx> effects = new List<ActiveVfx>();
        private static readonly Dictionary<int, int> playerThanKhi = new Dictionary<int, int>();
        private static readonly Dictionary<int, long> shieldUntil = new Dictionary<int, long>();
        private static readonly Dictionary<int, long> castStartMs = new Dictionary<int, long>();
        private static readonly Dictionary<string, Image> frameCache = new Dictionary<string, Image>();
        private class PlanetTornado { public int startX, y, dir, speed, resTkId; public long startMs, durMs; }
        private static readonly List<ActiveVfx> planetEffects = new List<ActiveVfx>();
        private static readonly List<ActiveVfx> planetStrikes = new List<ActiveVfx>();
        private static readonly List<PlanetTornado> namekTornadoes = new List<PlanetTornado>();
        private static readonly Dictionary<int, long> planetAuraUntil = new Dictionary<int, long>();
        private static readonly Dictionary<int, int> planetAuraGender = new Dictionary<int, int>();

        private class TitleBanner
        {
            public int ownerId;
            public int tkId;
            public int ringSlot;
            public int tx, ty;
            public long startMs;
            public long durationMs;
        }
        private static readonly List<TitleBanner> titleBanners = new List<TitleBanner>();

        public static void SpawnSkillTitle(int ownerId, int tkId, int ringSlot, int tx, int ty)
        {
            long now = mSystem.currentTimeMillis();
            int rSlot = (ringSlot == 3 || ringSlot == 6 || ringSlot == 9 || ringSlot == 10) ? ringSlot : 10;
            int normTk = (tkId >= 2103 && tkId <= 2107) ? tkId : 0;
            // Tranh trung 2 banner cung luc (uu tien banner co He Hon Ky 2103..2107)
            for (int i = titleBanners.Count - 1; i >= 0; i--)
            {
                if (titleBanners[i].ownerId == ownerId && now - titleBanners[i].startMs < 350L)
                {
                    if (normTk == 0 && titleBanners[i].tkId >= 2103) return;
                    titleBanners.RemoveAt(i);
                }
            }
            titleBanners.Add(new TitleBanner
            {
                ownerId = ownerId,
                tkId = normTk,
                ringSlot = rSlot,
                tx = tx,
                ty = ty,
                startMs = now,
                durationMs = (rSlot >= 9) ? 1650L : 1400L
            });
            if (titleBanners.Count > 12) titleBanners.RemoveAt(0);
        }

        private static Image GetTitleTex(int tkId, int ringSlot)
        {
            string key = "t_" + tkId + "_s" + ringSlot;
            Image img;
            if (frameCache.TryGetValue(key, out img)) return img;
            img = GameCanvas.loadImage("/HonKyTitle/title_" + tkId + "_s" + ringSlot + ".png");
            if (img == null && tkId != 0)
                img = GameCanvas.loadImage("/HonKyTitle/title_0_s" + ringSlot + ".png");
            frameCache[key] = img;
            return img;
        }

        public static void PaintWorldEffectsTop(mGraphics g)
        {
            g.translate(-GameScr.cmx, -GameScr.cmy);
            try { PaintWorldEffects(g, mSystem.currentTimeMillis()); }
            finally { g.translate(GameScr.cmx, GameScr.cmy); }
        }

        private static Image GetHonKyTex(string key)
        {
            Image img;
            string ck = "hk_" + key;
            if (frameCache.TryGetValue(ck, out img)) return img;
            img = GameCanvas.loadImage("/HonKyVfx/" + key + ".png");
            frameCache[ck] = img;
            return img;
        }

        private static int GetTierColor(int tier)
        {
            if (tier == 1) return 0xE2EEFF;
            if (tier == 2) return 0xFFD93D;
            if (tier == 3) return 0xC060FF;
            if (tier == 4) return 0x7C3AED;
            if (tier == 5) return 0xEF233C;
            return 0xFFCC00;
        }

        private static Image GetFrame(string key)
        {
            Image img;
            if (frameCache.TryGetValue(key, out img)) return img;
            img = GameCanvas.loadImage("/ThanKhiVfx/" + key + ".png");
            frameCache[key] = img;
            return img;
        }

        public static void SetPlayerThanKhi(int charId, int tkId)
        {
            if (tkId >= 2103 && tkId <= 2107) playerThanKhi[charId] = tkId;
            else playerThanKhi.Remove(charId);
        }

        public static void DrawPlanetIcon(mGraphics g, int gender, int cx, int cy)
        {
            if (gender < 0 || gender > 2) gender = 0;
            Image ic = GetFrame("planet_icon_" + gender);
            if (ic != null) g.drawImage(ic, cx, cy, mGraphics.VCENTER | mGraphics.HCENTER);
        }

        private static int GetTkColor(int tkId, int fallback)
        {
            if (tkId == 2103) return 0x38BDF8;
            if (tkId == 2104) return 0xFACC15;
            if (tkId == 2105) return 0xA855F7;
            if (tkId == 2106) return 0xDC2626;
            if (tkId == 2107) return 0xFEF08A;
            return fallback;
        }

        public static void SpawnPlanetVfx(int ownerId, int gender, int tx, int ty, int resTkId = 0)
        {
            if (gender < 0 || gender > 2) gender = 0;
            long now = mSystem.currentTimeMillis();
            long dur = (gender == 1) ? 1600L : 1900L;
            planetEffects.Add(new ActiveVfx { ownerId = ownerId, tkId = gender, resTkId = resTkId, tx = tx, ty = ty, startMs = now, durationMs = dur });
            if (planetEffects.Count > 16) planetEffects.RemoveAt(0);
            long auraDur = (gender == 0) ? 6000L : ((gender == 1) ? 8000L : 10000L);
            planetAuraUntil[ownerId] = now + auraDur;
            planetAuraGender[ownerId] = gender;
            if (gender == 1)
            {
                // 4 cot xoay (hoac 6 cot xoay khi cong huong #2105/#2107) bay 2 chieu khap map
                int cnt = (resTkId == 2105 || resTkId == 2107) ? 6 : 4;
                int[] dirs = { -1, 1, -1, 1, -1, 1 };
                int[] spds = { 310, 310, 490, 490, 640, 640 };
                int[] yOff = { -28, -28, -68, -68, -108, -108 };
                for (int i = 0; i < cnt; i++)
                {
                    namekTornadoes.Add(new PlanetTornado { startX = tx, y = ty + yOff[i], dir = dirs[i], speed = spds[i], resTkId = resTkId, startMs = now + 1350L, durMs = 2850L });
                }
            }
        }

        public static void SpawnPlanetStrikes(int gender, int[] xs, int[] ys, int resTkId = 0)
        {
            long now = mSystem.currentTimeMillis();
            for (int i = 0; i < xs.Length; i++)
            {
                planetStrikes.Add(new ActiveVfx { ownerId = 0, tkId = gender, resTkId = resTkId, tx = xs[i], ty = ys[i], startMs = now, durationMs = (gender == 0 ? 750L : 460L) });
            }
            while (planetStrikes.Count > 48) planetStrikes.RemoveAt(0);
        }

        public static void SpawnSkillVfx(int ownerId, int tkId, int tx, int ty)
        {
            SpawnSkillVfx(ownerId, tkId, tx, ty, 10, 6);
        }

        public static void SpawnSkillVfx(int ownerId, int tkId, int tx, int ty, int ringSlot, int ringTier)
        {
            long now = mSystem.currentTimeMillis();
            int rTier = (ringTier < 1 || ringTier > 6) ? 6 : ringTier;
            int rSlot = (ringSlot == 3 || ringSlot == 6 || ringSlot == 9 || ringSlot == 10) ? ringSlot : 10;
            bool isGodGold10 = (rSlot == 10 && rTier == 6);
            long dur;
            if (tkId == 2103) dur = (rSlot == 3) ? 1400L : ((rSlot == 6) ? 1900L : ((rSlot == 9) ? 2650L : 3500L));
            else dur = (rSlot == 3) ? 1050L : ((rSlot == 6) ? 1300L : ((rSlot == 9) ? 1650L : (isGodGold10 ? 2150L : 1800L)));
            // Phase 1 (0..380ms): Hien anh ten skill + bung Vong Hon Hoan truoc; Phase 2 (tu 380ms): VFX Hon Ky bung no tren lop tren cung!
            SpawnSkillTitle(ownerId, tkId, rSlot, tx, ty);
            ZeusHonHoanVfx.TriggerRingExpandIfIdle(ownerId, rSlot, rTier, tx, ty);
            effects.Add(new ActiveVfx { ownerId = ownerId, tkId = tkId, tx = tx, ty = ty, ringSlot = rSlot, ringTier = rTier, startMs = now + 380L, durationMs = dur });
            castStartMs[ownerId] = now;
            if (tkId == 2107) shieldUntil[ownerId] = now + (isGodGold10 ? 6000L : 3500L);
            Char meHk = Char.myCharz();
            if (meHk != null && meHk.charID == ownerId) ZeusSfx.PlayHonHoanSkill(rSlot);
            if (effects.Count > 24) effects.RemoveAt(0);
        }

        // Trong menu Than Khi: giu nguyen dung dua len xuong muot
        public static void DrawUiWeaponSpin(mGraphics g, int tkId, int cx, int cy)
        {
            if (tkId < 2103 || tkId > 2107) return;
            int f = (int)((mSystem.currentTimeMillis() / 95L) % 8L);
            Image img = GetFrame("ui_" + tkId + "_" + f);
            if (img != null) g.drawImage(img, cx, cy, mGraphics.VCENTER | mGraphics.HCENTER);
            else SmallImage.drawSmallImage(g, (short)(32760 + (tkId - 2103)), cx, cy, 0, mGraphics.VCENTER | mGraphics.HCENTER);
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
            int frameIdx = (int)((now / 85L) % 8L);

            if (tkId >= 2103 && tkId <= 2107)
            {
                Image auraImg = GetFrame("aura_" + tkId + "_" + frameIdx);
                if (auraImg != null) g.drawImage(auraImg, c.cx, c.cy - 24, mGraphics.VCENTER | mGraphics.HCENTER);

                double t = now * 0.0045;
                int floatX = c.cx - c.cdir * 26;
                int floatY = c.cy - 44 + (int)(System.Math.Sin(t) * 5.0);

                // Kiem tra animation phong to khi tung chieu Than Khi (keo dai 1.2 giay)
                float scale = 1.0f;
                long cStart;
                if (castStartMs.TryGetValue(c.charID, out cStart))
                {
                    long dt = now - cStart;
                    if (dt >= 0L && dt < 1200L)
                    {
                        // 0..300ms: phong to 1.0x -> 2.25x, 300..750ms: giu to & rung nhe, 750..1200ms: thu nho ve 1.0x
                        if (dt < 300L)
                        {
                            float p = dt / 300.0f;
                            scale = 1.0f + 1.25f * p;
                        }
                        else if (dt < 750L)
                        {
                            scale = 2.25f + 0.12f * (float)System.Math.Sin(dt * 0.035);
                        }
                        else
                        {
                            float p = (dt - 750L) / 450.0f;
                            scale = 2.25f - 1.25f * p;
                        }
                        // Day vu khi len cao hon chut tren dinh dau nhan vat khi bung chieu
                        floatY -= (int)((scale - 1.0f) * 18.0f);

                        // Bo khung vuong tho cu, dung hào quang mem
                    }
                    else if (dt >= 1200L)
                    {
                        castStartMs.Remove(c.charID);
                    }
                }

                // Dung anh world_* xoay ngang quanh truc doc (khong xoay chong chong)
                Image wImg = GetFrame("world_" + tkId + "_" + frameIdx);
                if (wImg != null)
                {
                    if (scale > 1.02f)
                    {
                        int dw = (int)(wImg.getWidth() * scale);
                        int dh = (int)(wImg.getHeight() * scale);
                        g.drawImageScale(wImg, floatX - dw / 2, floatY - dh / 2, dw, dh, 0);
                    }
                    else
                    {
                        g.drawImage(wImg, floatX, floatY, mGraphics.VCENTER | mGraphics.HCENTER);
                    }
                }
                else
                {
                    DrawUiWeaponSpin(g, tkId, floatX, floatY);
                }
            }

            long shEnd;
            if (shieldUntil.TryGetValue(c.charID, out shEnd) && now < shEnd)
            {
                Image shImg = GetFrame("aura_2107_" + ((frameIdx + 4) % 8));
                if (shImg != null) g.drawImage(shImg, c.cx, c.cy - 24, mGraphics.VCENTER | mGraphics.HCENTER);
            }

            long pEnd;
            if (planetAuraUntil.TryGetValue(c.charID, out pEnd) && now < pEnd)
            {
                int pGen;
                if (!planetAuraGender.TryGetValue(c.charID, out pGen)) pGen = 0;
                int af = (int)((now / 95L) % 6L);
                Image pAura = GetFrame("planet_aura_" + pGen + "_" + af);
                if (pAura != null) g.drawImage(pAura, c.cx, c.cy - 26, mGraphics.VCENTER | mGraphics.HCENTER);
            }

            // V16: PaintWorldEffectsTop duoc goi trong GameScr.cs sau HonHoanVfx de nam tren lop tren cung
        }

        private static void PaintWorldEffects(mGraphics g, long now)
        {
            for (int i = effects.Count - 1; i >= 0; i--)
            {
                ActiveVfx e = effects[i];
                long dt = now - e.startMs;
                if (dt < 0L) continue;
                if (dt >= e.durationMs) { effects.RemoveAt(i); continue; }
                int f = (int)(dt * 8L / e.durationMs);
                if (f < 0) f = 0;
                if (f > 7) f = 7;

                // ===== V17 SIGNATURE CINEMA VFX (5 He Hon Ky Dac Trung x 4 Tang Vong x 6 Mau) =====
                int rSlot = (e.ringSlot == 3 || e.ringSlot == 6 || e.ringSlot == 9 || e.ringSlot == 10) ? e.ringSlot : 10;
                int rTier = (e.ringTier < 1 || e.ringTier > 6) ? 6 : e.ringTier;
                bool isGodGold10 = (rSlot == 10 && rTier == 6);
                int tierCol = GetTierColor(rTier);
                double prog = (double)dt / (double)e.durationMs;
                if (prog < 0.0) prog = 0.0;
                if (prog > 1.0) prog = 1.0;

                Image hkImg = GetHonKyTex("hk_" + e.tkId + "_t" + rTier);
                Image fxImg = GetHonKyTex("fx_" + e.tkId + "_t" + rTier);
                Image pilImg = GetHonKyTex("pillar_t" + rTier);
                Image ringTex = ZeusHonHoanVfx.GetTex(isGodGold10 ? "ring_sp10" : ("ring_" + rTier));
                Image spImg = ZeusHonHoanVfx.GetTex("spark_" + rTier);
                int topY = GameScr.cmy - 24;

                if (e.tkId == 2103)
                {
                    // ===== #2103 THOI KHONG NGUNG DONG: PHU KHONG GIAN DONG BANG + DONG HO KHONG LO + PHA LE TREO LO LUNG =====
                    float veilMax = (rSlot == 3) ? 0.14f : ((rSlot == 6) ? 0.19f : ((rSlot == 9) ? 0.25f : 0.30f));
                    float veilEnv = (prog < 0.10) ? (float)(prog / 0.10) : ((prog > 0.88) ? (float)((1.0 - prog) / 0.12) : 1.0f);
                    g.setColor((rTier == 1 || rTier == 4) ? 0x0EA5E9 : tierCol, System.Math.Max(0.02f, veilMax * veilEnv));
                    g.fillRect(GameScr.cmx, GameScr.cmy, GameCanvas.w, GameCanvas.h);

                    // Vong song dong bang mo rong toan khu
                    if (ringTex != null)
                    {
                        int rCnt = (rSlot >= 9) ? 2 : 1;
                        int maxW = (rSlot == 3) ? 210 : ((rSlot == 6) ? 310 : ((rSlot == 9) ? 440 : (isGodGold10 ? 640 : 500)));
                        for (int ri = 0; ri < rCnt; ri++)
                        {
                            double rp = System.Math.Min(1.0, System.Math.Max(0.0, prog * 2.2 - ri * 0.22));
                            double ease = 1.0 - (1.0 - rp) * (1.0 - rp);
                            int rw = (int)(70 + ease * maxW);
                            int rh = (int)(rw * 0.36);
                            g.drawImageScale(ringTex, e.tx - rw / 2, e.ty - 10 - rh / 2, rw, rh, 0);
                        }
                    }

                    // Vong dong ho thien van khong lo treo giua tran (dung im ngung dong, rung nhe luc vo tan cuoi)
                    if (hkImg != null)
                    {
                        int baseSz = (rSlot == 3) ? 165 : ((rSlot == 6) ? 225 : ((rSlot == 9) ? 295 : (isGodGold10 ? 410 : 340)));
                        double sc = (prog < 0.12) ? (0.35 + (prog / 0.12) * 0.72) : ((prog > 0.86) ? (1.07 + ((prog - 0.86) / 0.14) * 0.45) : (1.05 + 0.02 * System.Math.Sin(prog * 14.0)));
                        int sz = (int)(baseSz * sc);
                        g.drawImageScale(hkImg, e.tx - sz / 2, e.ty - 52 - sz / 2, sz, sz, 0);
                    }

                    // 6 -> 14 Manh pha le thoi gian (fx_2103) treo lo lung bat dong khap man hinh, vo tan o 12% cuoi!
                    if (fxImg != null)
                    {
                        int shCnt = (rSlot == 3) ? 5 : ((rSlot == 6) ? 8 : ((rSlot == 9) ? 11 : (isGodGold10 ? 15 : 12)));
                        double shatter = (prog > 0.86) ? ((prog - 0.86) / 0.14) : 0.0;
                        for (int k = 0; k < shCnt; k++)
                        {
                            double ang = k * (6.283 / shCnt) + 0.35;
                            double radX = (75 + (k % 3) * 58) * (1.0 + shatter * 1.15);
                            double radY = (32 + (k % 4) * 28) * (1.0 + shatter * 0.9);
                            int vib = (prog > 0.82) ? (int)(System.Math.Sin(dt * 0.09 + k) * 4.0) : 0;
                            int sx = e.tx + (int)(System.Math.Cos(ang) * radX) + vib;
                            int sy = e.ty - 62 + (int)(System.Math.Sin(ang) * radY) - (int)(shatter * 26.0);
                            int ssz = (int)(((k % 2 == 0) ? 54 : 38) * (1.0 - shatter * 0.65));
                            if (ssz > 8) g.drawImageScale(fxImg, sx - ssz / 2, sy - ssz / 2, ssz, ssz, 0);
                        }
                    }
                }
                else if (e.tkId == 2104)
                {
                    // ===== #2104 LOI LONG PHA THIEN: MUA THIEN LOI XE TROI + RONG SAM SET LAO XUONG =====
                    if (rSlot >= 6 && (f == 1 || f == 3 || f == 5))
                    {
                        g.setColor(tierCol, (rSlot >= 9) ? 0.22f : 0.11f);
                        g.fillRect(GameScr.cmx, GameScr.cmy, GameCanvas.w, GameCanvas.h);
                    }
                    // Nhieu tia Thien Loi (fx_2104) giang lien tiep tu troi xuong khap khu vuc
                    if (fxImg != null)
                    {
                        int bCnt = (rSlot == 3) ? 3 : ((rSlot == 6) ? 5 : ((rSlot == 9) ? 7 : (isGodGold10 ? 11 : 8)));
                        int beamH = System.Math.Max(140, e.ty - topY + 26);
                        for (int k = 0; k < bCnt; k++)
                        {
                            double bp = prog * 1.65 - (k * 0.07);
                            if (bp < 0.0 || bp > 0.65) continue;
                            int ox = (k == 0) ? 0 : (((k % 2 == 1 ? 1 : -1) * (38 + ((k + 1) / 2) * 38)));
                            int bw = (k == 0) ? (isGodGold10 ? 135 : 96) : (isGodGold10 ? 86 : 64);
                            int drawH = (int)(beamH * System.Math.Min(1.0, bp / 0.16));
                            g.drawImageScale(fxImg, e.tx + ox - bw / 2, topY, bw, drawH, 0);
                        }
                    }
                    // Rong Sam Set (hk_2104) lao tu tren troi xuong trung tam + vong no sam set
                    if (ringTex != null)
                    {
                        int maxW = (rSlot == 3) ? 185 : ((rSlot == 6) ? 275 : ((rSlot == 9) ? 390 : (isGodGold10 ? 580 : 450)));
                        int rw = (int)(65 + prog * maxW);
                        g.drawImageScale(ringTex, e.tx - rw / 2, e.ty - 10 - (int)(rw * 0.18), rw, (int)(rw * 0.36), 0);
                    }
                    if (hkImg != null)
                    {
                        int baseSz = (rSlot == 3) ? 155 : ((rSlot == 6) ? 215 : ((rSlot == 9) ? 285 : (isGodGold10 ? 405 : 330)));
                        double dive = System.Math.Min(1.0, prog / 0.28);
                        int yOff = (int)((1.0 - dive) * 140.0);
                        double sc = (prog > 0.78) ? System.Math.Max(0.2, 1.0 - (prog - 0.78) / 0.22) : (0.75 + 0.35 * dive);
                        int sz = (int)(baseSz * sc);
                        g.drawImageScale(hkImg, e.tx - sz / 2, e.ty - 58 - yOff - sz / 2, sz, sz, 0);
                    }
                }
                else if (e.tkId == 2105)
                {
                    // ===== #2105 VAN THUONG TRAM DIET: MUA 6 -> 24 NGON THUONG LAO XIEN TU TROI CAM XUONG =====
                    if (ringTex != null)
                    {
                        int rCnt = (rSlot >= 9) ? 2 : 1;
                        int maxW = (rSlot == 3) ? 195 : ((rSlot == 6) ? 290 : ((rSlot == 9) ? 420 : (isGodGold10 ? 600 : 470)));
                        for (int ri = 0; ri < rCnt; ri++)
                        {
                            double rp = System.Math.Min(1.0, System.Math.Max(0.0, prog - ri * 0.14));
                            int rw = (int)(70 + rp * maxW);
                            g.drawImageScale(ringTex, e.tx - rw / 2, e.ty - 10 - (int)(rw * 0.18), rw, (int)(rw * 0.36), 0);
                        }
                    }
                    // Vu no trung tam (hk_2105) bung len khi mua thuong cham dat
                    if (hkImg != null && prog >= 0.18)
                    {
                        double hp = (prog - 0.18) / 0.82;
                        int baseSz = (rSlot == 3) ? 150 : ((rSlot == 6) ? 210 : ((rSlot == 9) ? 280 : (isGodGold10 ? 395 : 325)));
                        double sc = (hp < 0.22) ? (0.45 + (hp / 0.22) * 0.65) : ((hp > 0.75) ? System.Math.Max(0.2, 1.10 - (hp - 0.75) * 3.6) : 1.10);
                        int sz = (int)(baseSz * sc);
                        g.drawImageScale(hkImg, e.tx - sz / 2, e.ty - 46 - sz / 2, sz, sz, 0);
                    }
                    // Mua 6 -> 24 ngon Co Thuong (fx_2105) lao xien 45 do tu troi phai cam xuong khap san!
                    if (fxImg != null)
                    {
                        int spCnt = (rSlot == 3) ? 6 : ((rSlot == 6) ? 10 : ((rSlot == 9) ? 16 : (isGodGold10 ? 24 : 18)));
                        int spread = (rSlot == 3) ? 110 : ((rSlot == 6) ? 160 : ((rSlot == 9) ? 210 : 260));
                        for (int k = 0; k < spCnt; k++)
                        {
                            double sp = prog * 1.95 - (k * 0.042);
                            if (sp < 0.0 || sp > 0.75) continue;
                            double fly = System.Math.Min(1.0, sp / 0.36);
                            int txK = e.tx + (((k * 73) % (spread * 2)) - spread);
                            int tyK = e.ty - 6 + ((k % 3) * 8 - 8);
                            int sx = txK + (int)((1.0 - fly) * 210.0);
                            int sy = tyK - (int)((1.0 - fly) * 210.0);
                            int ssz = (k % 3 == 0) ? 118 : 88;
                            g.drawImageScale(fxImg, sx - ssz / 2, sy - ssz / 2, ssz, ssz, 0);
                        }
                    }
                }
                else if (e.tkId == 2106)
                {
                    // ===== #2106 HUYET HAI TU LA: BIEN HUYET VUC + 3 -> 12 NHAT CHEM TRANG KHUYET TU LA + HUT HON =====
                    float veilMax = (rSlot == 3) ? 0.12f : ((rSlot == 6) ? 0.17f : ((rSlot == 9) ? 0.22f : 0.28f));
                    float veilEnv = (prog < 0.15) ? (float)(prog / 0.15) : (float)(1.0 - prog);
                    g.setColor(tierCol, System.Math.Max(0.02f, veilMax * veilEnv));
                    g.fillRect(GameScr.cmx, GameScr.cmy, GameCanvas.w, GameCanvas.h);

                    if (ringTex != null)
                    {
                        int maxW = (rSlot == 3) ? 190 : ((rSlot == 6) ? 285 : ((rSlot == 9) ? 410 : (isGodGold10 ? 590 : 460)));
                        int rw = (int)(65 + prog * maxW);
                        g.drawImageScale(ringTex, e.tx - rw / 2, e.ty - 10 - (int)(rw * 0.18), rw, (int)(rw * 0.36), 0);
                    }
                    // Xoay Huyet Hai (hk_2106) cuon manh o trung tam
                    if (hkImg != null)
                    {
                        int baseSz = (rSlot == 3) ? 158 : ((rSlot == 6) ? 220 : ((rSlot == 9) ? 290 : (isGodGold10 ? 410 : 335)));
                        double sc = (prog < 0.20) ? (0.40 + (prog / 0.20) * 0.75) : ((prog > 0.78) ? System.Math.Max(0.2, 1.15 - (prog - 0.78) * 4.2) : (1.12 + 0.06 * System.Math.Sin(prog * 24.0)));
                        int sz = (int)(baseSz * sc);
                        g.drawImageScale(hkImg, e.tx - sz / 2, e.ty - 42 - sz / 2, sz, sz, 0);
                    }
                    // 3 -> 12 Nhat chem trang khuyet (fx_2106) quet lien hoan quanh khu vuc!
                    if (fxImg != null)
                    {
                        int slCnt = (rSlot == 3) ? 3 : ((rSlot == 6) ? 5 : ((rSlot == 9) ? 8 : (isGodGold10 ? 12 : 9)));
                        for (int k = 0; k < slCnt; k++)
                        {
                            double sp = prog * 1.8 - k * 0.08;
                            if (sp < 0.0 || sp > 0.55) continue;
                            double ang = k * (6.283 / slCnt) + prog * 3.0;
                            double dist = (45 + (k % 3) * 44) * (0.6 + sp * 1.1);
                            int sx = e.tx + (int)(System.Math.Cos(ang) * dist);
                            int sy = e.ty - 38 + (int)(System.Math.Sin(ang) * (dist * 0.48));
                            int ssz = (int)((isGodGold10 ? 148 : 112) * (0.7 + sp * 0.7));
                            g.drawImageScale(fxImg, sx - ssz / 2, sy - ssz / 2, ssz, ssz, 0);
                        }
                    }
                    // Hat linh hon bay CUON VAO TRONG nguoi thi trien (hieu ung hut mau)
                    if (spImg != null && prog < 0.90)
                    {
                        int orbCnt = (rSlot >= 9) ? 14 : 8;
                        for (int k = 0; k < orbCnt; k++)
                        {
                            double a = k * (6.283 / orbCnt) - prog * 5.5;
                            double rad = (175.0 * (1.0 - prog)) + 10.0;
                            int ox = e.tx + (int)(System.Math.Cos(a) * rad);
                            int oy = e.ty - 28 + (int)(System.Math.Sin(a) * (rad * 0.42));
                            g.drawImageScale(spImg, ox - 9, oy - 9, 18, 18, 0);
                        }
                    }
                }
                else
                {
                    // ===== #2107 DE VUONG PHAN QUYET: COT SANG + THAN KIEM KHONG LO GIANG THE + LOAT KIEM PHAN QUYET =====
                    if (rSlot >= 6 && f >= 1 && f <= 4)
                    {
                        float bA = (rSlot == 6) ? 0.10f : ((rSlot == 9) ? 0.18f : (isGodGold10 ? 0.30f : 0.22f));
                        g.setColor(tierCol, System.Math.Max(0.02f, bA * (1.0f - (float)prog)));
                        g.fillRect(GameScr.cmx, GameScr.cmy, GameCanvas.w, GameCanvas.h);
                    }
                    // Cot sang giang thien (pillar_t1..t6)
                    if (pilImg != null && rSlot >= 9 && prog <= 0.80)
                    {
                        int beamH = System.Math.Max(130, e.ty - topY + 20);
                        int pw = (rSlot == 9) ? 86 : (isGodGold10 ? 156 : 114);
                        g.drawImageScale(pilImg, e.tx - pw / 2, topY, pw, beamH, 0);
                    }
                    // 3 tang vong song chan dong Hoang Kim
                    if (ringTex != null)
                    {
                        int ringCount = (rSlot <= 6) ? 1 : (isGodGold10 ? 3 : 2);
                        int maxW = (rSlot == 3) ? 185 : ((rSlot == 6) ? 280 : ((rSlot == 9) ? 400 : (isGodGold10 ? 620 : 470)));
                        for (int ri = 0; ri < ringCount; ri++)
                        {
                            double rp = prog - ri * 0.11;
                            if (rp <= 0.0) continue;
                            if (rp > 1.0) rp = 1.0;
                            double ease = 1.0 - (1.0 - rp) * (1.0 - rp);
                            int rw = (int)(65 + ease * maxW);
                            g.drawImageScale(ringTex, e.tx - rw / 2, e.ty - 10 - ri * 12 - (int)(rw * 0.18), rw, (int)(rw * 0.36), 0);
                        }
                    }
                    // Bieu tuong Canh Thien Than + Vuong Mien (hk_2107) bung no phia sau kiem
                    if (hkImg != null && prog >= 0.14)
                    {
                        double hp = (prog - 0.14) / 0.86;
                        int baseSz = (rSlot == 3) ? 155 : ((rSlot == 6) ? 215 : ((rSlot == 9) ? 290 : (isGodGold10 ? 415 : 335)));
                        double sc = (hp < 0.20) ? (0.45 + (hp / 0.20) * 0.68) : ((hp > 0.78) ? System.Math.Max(0.2, 1.13 - (hp - 0.78) * 4.0) : 1.13);
                        int sz = (int)(baseSz * sc);
                        g.drawImageScale(hkImg, e.tx - sz / 2, e.ty - 70 - sz / 2, sz, sz, 0);
                    }
                    // Than Kiem Khong Lo (fx_2107) giang thang tu tren troi cam xuong + cac Kiem Phan Quyet phu 2 ben!
                    if (fxImg != null)
                    {
                        int swCnt = (rSlot == 3) ? 1 : ((rSlot == 6) ? 3 : ((rSlot == 9) ? 5 : (isGodGold10 ? 7 : 5)));
                        for (int k = 0; k < swCnt; k++)
                        {
                            double delay = (k == 0) ? 0.0 : (0.10 + ((k + 1) / 2) * 0.06);
                            double sp = prog - delay;
                            if (sp < 0.0 || prog > 0.88) continue;
                            double drop = System.Math.Min(1.0, sp / 0.18);
                            double ease = drop * drop;
                            int ox = (k == 0) ? 0 : ((k % 2 == 1 ? 1 : -1) * (((k + 1) / 2) * (rSlot >= 9 ? 54 : 42)));
                            int swH = (k == 0) ? (isGodGold10 ? 275 : (rSlot >= 9 ? 225 : 175)) : (isGodGold10 ? 175 : 135);
                            int swW = (int)(swH * 200.0 / 360.0);
                            int targetBotY = e.ty + 4;
                            int curBotY = topY + (int)((targetBotY - topY) * ease);
                            g.drawImageScale(fxImg, e.tx + ox - swW / 2, curBotY - swH, swW, swH, 0);
                        }
                    }
                }
                // ===== END V17 SIGNATURE CINEMA VFX =====

            }
            // ===== V16 ANH TEN SKILL NOI BAT (CUT-IN TREN LOP TREN CUNG) =====
            for (int i = titleBanners.Count - 1; i >= 0; i--)
            {
                TitleBanner tb = titleBanners[i];
                long dt = now - tb.startMs;
                if (dt < 0L) continue;
                if (dt >= tb.durationMs) { titleBanners.RemoveAt(i); continue; }
                Image tImg = GetTitleTex(tb.tkId, tb.ringSlot);
                if (tImg == null) continue;

                double prog = (double)dt / (double)tb.durationMs;
                int baseW = (tb.ringSlot == 10) ? 264 : ((tb.ringSlot == 9) ? 238 : 206);
                int baseH = (int)(baseW * 184.0 / 560.0);

                double scale = 1.0;
                int slideX = 0;
                int driftY = 0;
                if (dt < 180L)
                {
                    double p = dt / 180.0;
                    double ease = 1.0 - (1.0 - p) * (1.0 - p);
                    scale = 1.36 - 0.36 * ease;
                    slideX = (int)((1.0 - ease) * -85.0);
                }
                else if (prog < 0.76)
                {
                    scale = 1.0 + 0.035 * System.Math.Sin(dt * 0.018);
                }
                else
                {
                    double outP = (prog - 0.76) / 0.24;
                    scale = System.Math.Max(0.25, 1.0 - outP * 0.45);
                    driftY = -(int)(outP * 24.0);
                }

                int dw = (int)(baseW * scale);
                int dh = (int)(baseH * scale);
                int cx = tb.tx + slideX;
                int cy = tb.ty - 96 + driftY;

                // Giu banner nam gon trong man hinh nhin thay cua nguoi choi
                int minX = GameScr.cmx + dw / 2 + 6;
                int maxX = GameScr.cmx + GameCanvas.w - dw / 2 - 6;
                if (maxX > minX)
                {
                    if (cx < minX) cx = minX;
                    if (cx > maxX) cx = maxX;
                }
                int minY = GameScr.cmy + dh / 2 + 26;
                int maxY = GameScr.cmy + GameCanvas.h - dh / 2 - 58;
                if (maxY > minY)
                {
                    if (cy < minY) cy = minY;
                    if (cy > maxY) cy = maxY;
                }

                // V16 Anime HD: giu nguyen net ve tay khong de vach chu nhat tho
                g.drawImageScale(tImg, cx - dw / 2, cy - dh / 2, dw, dh, 0);
            }
            // ===== END V16 ANH TEN SKILL =====

            // 1. Giai doan 1 (Tu luc / Trieu hoi) & Giai doan 2 (No trung tam HOANH TRANG 2.3x CA 3 HANH TINH)
            for (int i = planetEffects.Count - 1; i >= 0; i--)
            {
                ActiveVfx e = planetEffects[i];
                long dt = now - e.startMs;
                if (dt >= e.durationMs) { planetEffects.RemoveAt(i); continue; }
                string prefix;
                int f;
                int drawSize = 185;
                if (e.tkId == 1)
                {
                    // Namek: cot anh sang luc bao ban len troi + trieu hoi Rong cuc to
                    int topY = GameScr.cmy - 20;
                    int beamH = System.Math.Max(60, e.ty - topY);
                    g.setColor(0x10B981, 0.35f);
                    g.fillRect(e.tx - 22, topY, 44, beamH);
                    g.setColor(0xA7F3D0, 0.55f);
                    g.fillRect(e.tx - 8, topY, 16, beamH);
                    if (dt < 950L) { prefix = "planet_c_1_"; f = (int)(dt * 6L / 950L); drawSize = 170 + (int)(dt * 75L / 950L); }
                    else
                    {
                        prefix = "planet_l_1_";
                        f = (int)((dt - 950L) * 6L / 650L);
                        drawSize = 255;
                        float alpha = System.Math.Max(0.04f, 0.28f * (1.0f - (float)(dt - 950L) / 650.0f));
                        g.setColor(0x10B981, alpha);
                        g.fillRect(GameScr.cmx, GameScr.cmy, GameCanvas.w, GameCanvas.h);
                    }
                }
                else
                {
                    if (dt < 1000L)
                    {
                        prefix = "planet_c_" + e.tkId + "_";
                        f = (int)(dt * 6L / 1000L);
                        drawSize = 145 + (int)(dt * 75L / 1000L);
                    }
                    else
                    {
                        prefix = "planet_e_" + e.tkId + "_";
                        f = (int)((dt - 1000L) * 6L / 900L);
                        drawSize = (e.tkId == 2) ? 280 : 270;
                        int flashCol = (e.tkId == 0) ? 0x38BDF8 : 0xDC2626;
                        float alpha = System.Math.Max(0.05f, 0.32f * (1.0f - (float)(dt - 1000L) / 900.0f));
                        g.setColor(flashCol, alpha);
                        g.fillRect(GameScr.cmx, GameScr.cmy, GameCanvas.w, GameCanvas.h);
                    }
                }
                if (f < 0) f = 0; if (f > 5) f = 5;
                // CONG HUONG 15 BIEN THE: Ve chong Vong Mat Dat + Hieu Ung Than Khi (2103..2107) quyen vao Skill Hanh Tinh!
                if (e.resTkId >= 2103 && e.resTkId <= 2107)
                {
                    float rProg = (float)dt / (float)e.durationMs;
                    Image tkRing = GetFrame("tk_ring_" + e.resTkId);
                    if (tkRing != null)
                    {
                        int rw = (int)(130 + 250 * rProg);
                        int rh = (int)(44 + 80 * rProg);
                        g.drawImageScale(tkRing, e.tx - rw / 2, (e.ty + 2) - rh / 2, rw, rh, 0);
                    }
                }
                Image pImg = GetFrame(prefix + f);
                if (pImg != null) g.drawImageScale(pImg, e.tx - drawSize / 2, (e.ty - 46) - drawSize / 2, drawSize, drawSize, 0);
                if (e.resTkId >= 2103 && e.resTkId <= 2107)
                {
                    int tkF = (int)(dt * 8L / e.durationMs);
                    if (tkF < 0) tkF = 0; if (tkF > 7) tkF = 7;
                    Image tkImg = GetFrame("skill_" + e.resTkId + "_" + tkF);
                    if (tkImg != null)
                    {
                        int tSz = (int)(drawSize * 1.12f);
                        g.drawImageScale(tkImg, e.tx - tSz / 2, (e.ty - 54) - tSz / 2, tSz, tSz, 0);
                    }
                }
            }
            // 2. Namek: 4 Cot xoay Rong Xanh bay khap map (186x186 + vet song nang luong luc bao phia sau)
            for (int i = namekTornadoes.Count - 1; i >= 0; i--)
            {
                PlanetTornado t = namekTornadoes[i];
                long dt = now - t.startMs;
                if (dt < 0L) continue;
                if (dt >= t.durMs) { namekTornadoes.RemoveAt(i); continue; }
                int curX = t.startX + t.dir * (int)(t.speed * dt / 1000L);
                int f = (int)((dt / 65L) % 6L);
                int trailX = curX - t.dir * 54;
                int trCol = GetTkColor(t.resTkId, 0x10B981);
                g.setColor(trCol, 0.45f);
                g.fillRect(System.Math.Min(curX, trailX), t.y - 16, 58, 32);
                g.setColor(0xA7F3D0, 0.65f);
                g.fillRect(System.Math.Min(curX, trailX), t.y - 6, 58, 12);
                Image bImg = GetFrame((t.dir >= 0 ? "planet_b_1r_" : "planet_b_1l_") + f);
                if (bImg != null) g.drawImageScale(bImg, curX - 93, t.y - 93, 186, 186, 0);
                if (t.resTkId >= 2103 && t.resTkId <= 2107)
                {
                    int tf = (int)((dt / 90L) % 6L) + 1;
                    Image tkTr = GetFrame("skill_" + t.resTkId + "_" + tf);
                    if (tkTr != null) g.drawImageScale(tkTr, curX - 65, t.y - 65, 130, 130, 0);
                }
            }
            // 3. Trai Dat (Cot set tu troi) | Namek (No dau Rong khi xoai quet trung) | Xayda (5 dot set do toan map)
            if (planetStrikes.Count > 0)
            {
                ActiveVfx first = planetStrikes[planetStrikes.Count - 1];
                long fdt = now - first.startMs;
                if (fdt >= 0L && fdt < 260L)
                {
                    int fCol = (first.tkId == 0) ? 0xFEF08A : ((first.tkId == 1) ? 0x34D399 : 0xEF4444);
                    g.setColor(fCol, 0.22f * (1.0f - fdt / 260.0f));
                    g.fillRect(GameScr.cmx, GameScr.cmy, GameCanvas.w, GameCanvas.h);
                }
            }
            for (int i = planetStrikes.Count - 1; i >= 0; i--)
            {
                ActiveVfx s = planetStrikes[i];
                long dt = now - s.startMs;
                if (dt >= s.durationMs) { planetStrikes.RemoveAt(i); continue; }
                int f = (int)(dt * 6L / s.durationMs);
                if (f < 0) f = 0; if (f > 5) f = 5;
                if (s.tkId == 0)
                {
                    int topY = GameScr.cmy - 20;
                    int beamH = System.Math.Max(60, s.ty - topY);
                    g.setColor(0x38BDF8, 0.55f);
                    g.fillRect(s.tx - 14, topY, 28, beamH);
                    g.setColor(0xFEF08A, 0.85f);
                    g.fillRect(s.tx - 6, topY, 12, beamH);
                    g.setColor(0xFFFFFF, 0.95f);
                    g.fillRect(s.tx - 2, topY, 4, beamH);
                    Image bImg = GetFrame("planet_b_0_" + f);
                    if (bImg != null) g.drawImageScale(bImg, s.tx - 68, s.ty - 145, 136, 165, 0);
                    Image eImg = GetFrame("planet_e_0_" + f);
                    if (eImg != null) g.drawImageScale(eImg, s.tx - 88, s.ty - 95, 176, 176, 0);
                }
                else if (s.tkId == 1)
                {
                    Image eImg = GetFrame("planet_e_1_" + f);
                    if (eImg != null) g.drawImageScale(eImg, s.tx - 82, s.ty - 90, 164, 164, 0);
                }
                else
                {
                    int topY = GameScr.cmy - 20;
                    int beamH = System.Math.Max(60, s.ty - topY);
                    g.setColor(GetTkColor(s.resTkId, 0x9333EA), 0.55f);
                    g.fillRect(s.tx - 12, topY, 24, beamH);
                    g.setColor(0xEF4444, 0.85f);
                    g.fillRect(s.tx - 5, topY, 10, beamH);
                    g.setColor(0xFECACA, 0.95f);
                    g.fillRect(s.tx - 2, topY, 4, beamH);
                    Image bImg = GetFrame("planet_b_2_" + f);
                    if (bImg != null) g.drawImageScale(bImg, s.tx - 72, s.ty - 145, 144, 165, 0);
                    Image eImg = GetFrame("planet_e_2_" + f);
                    if (eImg != null) g.drawImageScale(eImg, s.tx - 88, s.ty - 95, 176, 176, 0);
                }
                if (s.resTkId >= 2103 && s.resTkId <= 2107)
                {
                    int tkF = System.Math.Min(7, f + 2);
                    Image tkHit = GetFrame("skill_" + s.resTkId + "_" + tkF);
                    if (tkHit != null) g.drawImageScale(tkHit, s.tx - 82, s.ty - 92, 164, 164, 0);
                }
            }
        }
    }
}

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
            long now = mSystem.currentTimeMillis();
            long dur = (tkId == 2106) ? 1450L : (tkId == 2103 ? 1250L : 1150L);
            effects.Add(new ActiveVfx { ownerId = ownerId, tkId = tkId, tx = tx, ty = ty, startMs = now, durationMs = dur });
            castStartMs[ownerId] = now;
            if (tkId == 2107) shieldUntil[ownerId] = now + 4000L;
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

            if (c == Char.myCharz()) PaintWorldEffects(g, now);
        }

        private static void PaintWorldEffects(mGraphics g, long now)
        {
            for (int i = effects.Count - 1; i >= 0; i--)
            {
                ActiveVfx e = effects[i];
                long dt = now - e.startMs;
                if (dt >= e.durationMs) { effects.RemoveAt(i); continue; }
                int f = (int)(dt * 8L / e.durationMs);
                if (f < 0) f = 0;
                if (f > 7) f = 7;

                // Chop sang man hinh rieng cho tung Than Khi (2103..2107)
                if (f >= 2 && f <= 5)
                {
                    int flCol = (e.tkId == 2103) ? 0x38BDF8 : ((e.tkId == 2105) ? 0xA855F7 : ((e.tkId == 2106) ? 0xDC2626 : 0xFACC15));
                    float alpha = System.Math.Max(0.04f, ((e.tkId == 2106 || e.tkId == 2107) ? 0.30f : 0.22f) * (1.0f - (float)dt / (float)e.durationMs));
                    g.setColor(flCol, alpha);
                    g.fillRect(GameScr.cmx, GameScr.cmy, GameCanvas.w, GameCanvas.h);
                }
                // Cot set vang tu troi giang xuong cho Pha Thien Kich (#2104) & De Vuong (#2107)
                if ((e.tkId == 2104 || e.tkId == 2107) && f >= 2 && f <= 4)
                {
                    int topY = GameScr.cmy - 20;
                    int beamH = System.Math.Max(60, e.ty - topY);
                    g.setColor(0xFACC15, 0.55f);
                    g.fillRect(e.tx - 16, topY, 32, beamH);
                    g.setColor(0xFFFFFF, 0.90f);
                    g.fillRect(e.tx - 5, topY, 10, beamH);
                }

                Image skImg = GetFrame("skill_" + e.tkId + "_" + f);
                if (skImg != null)
                {
                    int sz = (e.tkId == 2106 || e.tkId == 2107) ? 275 : 240;
                    int drawY = (e.tkId == 2104 || e.tkId == 2107) ? (e.ty - 52) : (e.ty - 38);
                    g.drawImageScale(skImg, e.tx - sz / 2, drawY - sz / 2, sz, sz, 0);
                }
            }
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

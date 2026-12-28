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
            public int resTkId;
            public int tx, ty;
            public int sx, sy;
            public long startMs;
            public long durationMs;
            public int ringSlot;
            public int ringTier;
            public int shockPhase;
            public bool isArtifactCast;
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
            if (ringSlot == 3 || ringSlot == 6 || ringSlot == 9 || ZeusSkillBannerVfx.HasRecentBanner(ownerId)) return;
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

        private static bool cinemaDrawnThisFrame = false;

        public static void PaintWorldEffectsTop(mGraphics g)
        {
            g.translate(-GameScr.cmx, -GameScr.cmy);
            try
            {
                cinemaDrawnThisFrame = false;
                PaintWorldEffects(g, mSystem.currentTimeMillis());
                // Ve lai so sat thuong (FlyText / ZeusDamageFont) LEN TREN lop VFX Cinema toan man hinh!
                if (cinemaDrawnThisFrame) mSystem.paintFlyText(g);
            }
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


        private static int loadedCinemaTkId = 0;

        private static Image GetCinemaSheet(int tkId, int sheetIdx)
        {
            if (tkId < 2103 || tkId > 2107 || sheetIdx < 0 || sheetIdx > 3) return null;
            // Giu RAM nhe cho WebGL/Mobile: khi doi sang Than Khi khac thi don cache 4 sheet cu
            if (loadedCinemaTkId != 0 && loadedCinemaTkId != tkId)
            {
                for (int s = 0; s < 4; s++) frameCache.Remove("cin_" + loadedCinemaTkId + "_s" + s);
                loadedCinemaTkId = tkId;
            }
            else if (loadedCinemaTkId == 0)
            {
                loadedCinemaTkId = tkId;
            }
            string ck = "cin_" + tkId + "_s" + sheetIdx;
            Image img;
            if (frameCache.TryGetValue(ck, out img)) return img;
            try { img = Image.createImage(Main.res + "/ThanKhiCinema/tk_" + tkId + "_s" + sheetIdx); }
            catch (Exception) { img = null; }
            frameCache[ck] = img;
            return img;
        }

        // Chi kich hoat cho 5 Than Khi (#2103..#2107) khi co Hon Hoan Vong 10 Vang Kim (isGodGold10 == true).
        // Phat 64 frame hoat anh that (4 Sprite Sheet 4x4) + nhan vat bay len tam lam dong tac tung chieu.
        // Tat ca cac vong/pham chat thap hon giu nguyen 100% hieu ung cu.
        private static bool PaintGodGold10Cinema(mGraphics g, ActiveVfx e, double prog, long dt)
        {
            if (e.tkId < 2103 || e.tkId > 2107) return false;
            int frameIdx = (int)(prog * 64.0);
            if (frameIdx < 0) frameIdx = 0;
            if (frameIdx > 63) frameIdx = 63;

            int sheetIdx = frameIdx / 16;
            int cell = frameIdx % 16;
            int col = cell % 4;
            int row = cell / 4;

            Image sheet = GetCinemaSheet(e.tkId, sheetIdx);
            if (sheet == null || sheet.texture == null) return false;

            int viewW = GameCanvas.w;
            int viewH = GameCanvas.h;
            int worldCx = GameScr.cmx + viewW / 2;
            int worldCy = GameScr.cmy + viewH / 2;

            // Thong so rieng theo tung cay Than Khi
            double charHideProg;
            double impactProg;
            int flashCol;
            switch (e.tkId)
            {
                case 2103: charHideProg = 0.56; impactProg = 0.66; flashCol = 0x67E8F9; break; // Thoi Khong Ngung Dong
                case 2104: charHideProg = 0.32; impactProg = 0.75; flashCol = 0xF5D0FE; break; // Loi Long Pha Thien
                case 2105: charHideProg = 0.52; impactProg = 0.69; flashCol = 0xD8B4FE; break; // Van Thuong Tram Diet
                case 2106: charHideProg = 0.44; impactProg = 0.516; flashCol = 0xFF6B6B; break; // Huyet Hai Tu La
                default:   charHideProg = 0.56; impactProg = 0.72; flashCol = 0xFFF6C8; break; // De Vuong Phan Quyet
            }

            // 1. Lam toi nen map de hieu ung bung sang tuyet doi
            float dim = (prog < 0.06) ? (float)(prog / 0.06 * 0.72)
                      : ((prog < 0.88) ? 0.72f : (float)(0.72 * (1.0 - (prog - 0.88) / 0.12)));
            if (dim > 0.01f)
            {
                g.setColor(0x060402, dim);
                g.fillRect(GameScr.cmx, GameScr.cmy, viewW, viewH);
            }

            // 2. Ve khung hinh that tu Sprite Sheet 4x4 phu kin man hinh (giu ty le 16:9 khong meo)
            float scrW = viewW * mGraphics.zoomLevel;
            float scrH = viewH * mGraphics.zoomLevel;
            float drawW = System.Math.Max(scrW, scrH * (16f / 9f));
            float drawH = drawW * (9f / 16f);
            float dx = (scrW - drawW) * 0.5f;
            float dy = (scrH - drawH) * 0.5f;

            UnityEngine.Rect uv = new UnityEngine.Rect(col * 0.25f, 1.0f - (row + 1) * 0.25f, 0.25f, 0.25f);
            var prevCol = UnityEngine.GUI.color;
            UnityEngine.GUI.color = UnityEngine.Color.white;
            UnityEngine.GUI.DrawTextureWithTexCoords(new UnityEngine.Rect(dx, dy, drawW, drawH), sheet.texture, uv);
            UnityEngine.GUI.color = prevCol;

            // 3. Nhan vat dang tung chieu bay len giua tam vong tran phap & lam dong tac tu luc / giang chuong
            if (prog < charHideProg)
            {
                Char me = Char.myCharz();
                Char caster = (me != null && me.charID == e.ownerId) ? me : GameScr.findCharInMap(e.ownerId);
                if (caster != null)
                {
                    double riseP = System.Math.Min(1.0, prog / 0.14);
                    double riseEase = 1.0 - (1.0 - riseP) * (1.0 - riseP);
                    int startY = worldCy + viewH / 4;
                    int targetY = worldCy + 22;
                    int charY = startY + (int)((targetY - startY) * riseEase) + (int)(System.Math.Sin(prog * 24.0) * 3.0);

                    int castCf;
                    if (prog < 0.14) castCf = 7; // Bay len
                    else if (prog < charHideProg - 0.12) castCf = ((dt / 120L) % 2L == 0L) ? 18 : 19; // Tu luc / vung tay
                    else castCf = 21; // Giang chuong

                    int dir = (caster.cdir == 0) ? 1 : caster.cdir;
                    caster.paintCharBody(g, worldCx, charY, dir, castCf, true);
                }
            }

            // 4. Rung chan camera & chop sang dung nhip bung no dame toan map
            if (prog >= 0.16 && prog < impactProg - 0.15) TriggerTkShock(e, 71, 6);
            else if (prog >= impactProg - 0.15 && prog < impactProg) TriggerTkShock(e, 72, 13);
            else if (prog >= impactProg) TriggerTkShock(e, 73, 20);

            if (prog >= impactProg - 0.02 && prog <= impactProg + 0.05)
            {
                float fp = 1.0f - (float)System.Math.Abs(prog - impactProg) / 0.045f;
                if (fp > 0.02f)
                {
                    g.setColor(flashCol, System.Math.Min(0.62f, fp * 0.62f));
                    g.fillRect(GameScr.cmx, GameScr.cmy, viewW, viewH);
                }
            }
            cinemaDrawnThisFrame = true;
            return true;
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

        // Native axes of the six colour variants in HonKyVfx/fx_*.png, in screen degrees.
        private static int ArtAngle(int id)
        {
            switch (id)
            {
                case 2103: return 125; // crystal
                case 2104: return 90;  // lightning
                case 2105: return 135; // lance
                case 2106: return 135; // outer edge of crescent
                case 2107: return 90;  // descending sword
                default: return 0;
            }
        }

        private static void PaintArc(mGraphics g, ActiveVfx e, Image img, double t, double amplitude, int size, int lift, double alpha)
        {
            int dx = e.tx - e.sx, dy = e.ty - e.sy;
            if (dx == 0 && dy == 0) return;
            double phase = t * System.Math.PI;
            double x = e.sx + dx * t;
            double y = e.sy - lift + dy * t + amplitude * System.Math.Sin(phase);
            double vy = dy + amplitude * System.Math.PI * System.Math.Cos(phase);
            g.drawSkill(img, x, y, size, size, dx, vy, ArtAngle(e.tkId), alpha);
        }

        private static void TriggerTkShock(ActiveVfx e, int phase, int strength)
        {
            if (e.shockPhase == phase) return;
            e.shockPhase = phase;
            Char me = Char.myCharz();
            if (me != null && (me.charID == e.ownerId || System.Math.Abs(me.cx - e.tx) < 440))
            {
                if (GameScr.shock_scr < strength) GameScr.shock_scr = strength;
            }
        }

        private static void DrawTkBolt(mGraphics g, int x0, int y0, int x1, int y1, int seed, int outerCol, int coreCol, int halfW)
        {
            int segs = 8;
            int px = x0, py = y0;
            for (int i = 1; i <= segs; i++)
            {
                double t = (double)i / segs;
                int nx = x0 + (int)((x1 - x0) * t);
                int ny = y0 + (int)((y1 - y0) * t);
                if (i < segs) nx += (int)(System.Math.Sin(seed * 1.9 + i * 3.1) * 14.0);
                g.setColor(outerCol, 0.85f);
                for (int w = -halfW; w <= halfW; w++) g.drawLine(px + w, py, nx + w, ny);
                g.setColor(coreCol, 0.98f);
                g.drawLine(px, py, nx, ny);
                px = nx; py = ny;
            }
        }

        private static void DrawTkRing(mGraphics g, int cx, int cy, int rx, int ry, int col, float alpha, double rot)
        {
            if (rx <= 2 || ry <= 2 || alpha <= 0.02f) return;
            g.setColor(col, alpha);
            int segs = 20;
            double step = 6.2831853 / segs;
            int px = cx + (int)(System.Math.Cos(rot) * rx);
            int py = cy + (int)(System.Math.Sin(rot) * ry);
            for (int i = 1; i <= segs; i++)
            {
                double a = rot + i * step;
                int nx = cx + (int)(System.Math.Cos(a) * rx);
                int ny = cy + (int)(System.Math.Sin(a) * ry);
                g.drawLine(px, py, nx, ny);
                px = nx; py = ny;
            }
        }

        private static void DrawTkSlash(mGraphics g, int cx, int cy, int halfLen, double ang, int outerCol, int coreCol, float alpha)
        {
            if (alpha <= 0.02f) return;
            int dx = (int)(System.Math.Cos(ang) * halfLen);
            int dy = (int)(System.Math.Sin(ang) * halfLen);
            g.setColor(outerCol, alpha * 0.72f);
            for (int k = -2; k <= 2; k++)
            {
                g.drawLine(cx - dx, cy - dy + k, cx + dx, cy + dy + k);
                g.drawLine(cx - dx + k, cy - dy, cx + dx + k, cy + dy);
            }
            g.setColor(coreCol, System.Math.Min(1.0f, alpha));
            g.drawLine(cx - dx, cy - dy, cx + dx, cy + dy);
        }

        public static void SpawnSkillVfx(int ownerId, int tkId, int tx, int ty, int ringSlot, int ringTier)
        {
            long now = mSystem.currentTimeMillis();
            int rTier = (ringTier < 1 || ringTier > 6) ? 6 : ringTier;
            int rSlot = (ringSlot == 3 || ringSlot == 6 || ringSlot == 9 || ringSlot == 10) ? ringSlot : 10;
            bool isGodGold10 = (rSlot == 10 && rTier == 6);
            long dur;
            bool isAll5Gold10 = (tkId >= 2103 && tkId <= 2107 && isGodGold10);
            if (isAll5Gold10) dur = 4500L;
            else if (tkId == 2103) dur = (rSlot == 3) ? 1400L : ((rSlot == 6) ? 1900L : ((rSlot == 9) ? 2650L : 3500L));
            else dur = (rSlot == 3) ? 1050L : ((rSlot == 6) ? 1300L : ((rSlot == 9) ? 1650L : (isGodGold10 ? 2150L : 1800L)));
            // Phase 1 (0..380ms): Hien anh ten skill + bung Vong Hon Hoan truoc; Phase 2 (tu 380ms): VFX Hon Ky bung no tren lop tren cung!
            int csx = tx, csy = ty;
            Char meCk = Char.myCharz();
            Char caster = (meCk != null && meCk.charID == ownerId) ? meCk : GameScr.findCharInMap(ownerId);
            if (caster != null)
            {
                csx = caster.cx;
                csy = caster.cy;
                if (ringSlot != 11 && System.Math.Abs(tx - csx) < 6 && System.Math.Abs(ty - csy) < 6)
                {
                    int bestD = 420;
                    bool found = false;
                    if (GameScr.vCharInMap != null)
                    {
                        for (int i = 0; i < GameScr.vCharInMap.size(); i++)
                        {
                            Char ch = (Char)GameScr.vCharInMap.elementAt(i);
                            if (ch == null || ch.charID == ownerId || ch.isDie || ch.cHP <= 0) continue;
                            if (ch.charID < 0 && ch.clanID == -100) continue;
                            if (!(ch.cTypePk == 3 || ch.cTypePk == 5)) continue;
                            int dx = ch.cx - csx, dy = ch.cy - csy;
                            int d = (int)System.Math.Sqrt(dx * dx + dy * dy);
                            if (d < bestD) { bestD = d; tx = ch.cx; ty = ch.cy; found = true; }
                        }
                    }
                    if (!found && GameScr.vMob != null)
                    {
                        for (int i = 0; i < GameScr.vMob.size(); i++)
                        {
                            Mob m = (Mob)GameScr.vMob.elementAt(i);
                            if (m == null || m.isDie || m.status == 0 || m.status == 1 || m.hp <= 0) continue;
                            int dx = m.x - csx, dy = m.y - csy;
                            int d = (int)System.Math.Sqrt(dx * dx + dy * dy);
                            if (d < bestD) { bestD = d; tx = m.x; ty = m.y; found = true; }
                        }
                    }
                    if (!found)
                    {
                        int dir = (caster.cdir == 0) ? 1 : caster.cdir;
                        tx = csx + dir * 160;
                        ty = csy;
                    }
                }
            }
            SpawnSkillTitle(ownerId, tkId, rSlot, csx, csy);
            ZeusHonHoanVfx.TriggerRingExpandIfIdle(ownerId, rSlot, rTier, csx, csy);
            effects.Add(new ActiveVfx { ownerId = ownerId, tkId = tkId, tx = tx, ty = ty, sx = csx, sy = csy, isArtifactCast = ringSlot == 11, ringSlot = rSlot, ringTier = rTier, startMs = isAll5Gold10 ? now : (now + 380L), durationMs = dur });
            castStartMs[ownerId] = now;
            if (tkId == 2107) shieldUntil[ownerId] = now + (isGodGold10 ? 6000L : 3500L);
            Char meHk = Char.myCharz();
            bool isOwnerHk = (meHk != null && meHk.charID == ownerId);
            if (isAll5Gold10) ZeusSfx.PlayThanKhiCinema(tkId, isOwnerHk);
            else if (isOwnerHk) ZeusSfx.PlayHonHoanSkill(rSlot);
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
                if (dt < 0L)
                {
                    // Slot 11 has its own cast. Use the existing ring wind-up, then the original impact.
                    if (e.isArtifactCast && dt >= -380L)
                    {
                        Image bolt = GetHonKyTex("fx_" + e.tkId + "_t" + e.ringTier);
                        double t = (dt + 380) / 380.0;
                        double arc = -System.Math.Min(48, System.Math.Abs(e.tx - e.sx) * .18);
                        if (t > .12) PaintArc(g, e, bolt, t - .12, arc, 64, 26, .28);
                        PaintArc(g, e, bolt, t, arc, 86, 26, 1);
                    }
                    continue;
                }
                if (dt >= e.durationMs) { effects.RemoveAt(i); continue; }
                int f = (int)(dt * 8L / e.durationMs);
                if (f < 0) f = 0;
                if (f > 7) f = 7;

                // ===== V19 4-STYLE DIRECTIONAL & TARGETED CINEMA VFX (HK3 / HK6 / HK9 / HK10) =====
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
                int csx = (e.sx != 0 || e.sy != 0) ? e.sx : e.tx;
                int csy = (e.sx != 0 || e.sy != 0) ? e.sy : e.ty;

                if (rSlot == 3)
                {
                    // ===== KIEU 1 (HK3): PHI TIEU / NANG LUONG TRUY DUOI DINH HUONG TU CASTER -> MUC TIEU -> NO BUNG =====
                    double flyEnd = 0.46;
                    if (prog <= flyEnd)
                    {
                        double fp = prog / flyEnd;
                        double ease = fp * (1.8 - 0.8 * fp);
                        // Duong cong parabol nhe + 6 hat duoi sao choi
                        for (int tr = 5; tr >= 0; tr--)
                        {
                            double tp = System.Math.Max(0.0, ease - tr * 0.055);
                            int arc = (int)(System.Math.Sin(tp * 3.14159) * 42.0);
                            int px = csx + (int)((e.tx - csx) * tp);
                            int py = (csy - 26) + (int)(((e.ty - 26) - (csy - 26)) * tp) - arc;
                            if (tr == 0)
                            {
                                Image proj = (fxImg != null) ? fxImg : hkImg;
                                if (proj != null)
                                {
                                    int psz = 112;
                                    PaintArc(g, e, proj, tp, -42, psz, 26, 1);
                                }
                            }
                            else if (spImg != null)
                            {
                                int ssz = 26 - tr * 3;
                                g.drawImageScale(spImg, px - ssz / 2, py - ssz / 2, ssz, ssz, 0);
                            }
                        }
                    }
                    if (prog >= 0.40)
                    {
                        TriggerTkShock(e, 1, 7);
                        double ip = (prog - 0.40) / 0.60;
                        if (ip > 1.0) ip = 1.0;
                        if (ringTex != null)
                        {
                            int rw = (int)(55 + ip * 225);
                            int rh = (int)(rw * 0.36);
                            g.drawImageScale(ringTex, e.tx - rw / 2, e.ty - 10 - rh / 2, rw, rh, 0);
                        }
                        if (hkImg != null)
                        {
                            double sc = (ip < 0.25) ? (0.45 + (ip / 0.25) * 0.72) : System.Math.Max(0.20, 1.17 - (ip - 0.25) * 1.30);
                            int sz = (int)(178 * sc);
                            g.drawImageScale(hkImg, e.tx - sz / 2, e.ty - 40 - sz / 2, sz, sz, 0);
                        }
                        if (spImg != null)
                        {
                            for (int k = 0; k < 8; k++)
                            {
                                double a = k * (6.283 / 8.0) + ip * 2.2;
                                double rad = 18.0 + ip * 96.0;
                                int ox = e.tx + (int)(System.Math.Cos(a) * rad);
                                int oy = e.ty - 26 + (int)(System.Math.Sin(a) * rad * 0.62);
                                int ssz = (int)(22 * (1.0 - ip * 0.65));
                                if (ssz > 4) g.drawImageScale(spImg, ox - ssz / 2, oy - ssz / 2, ssz, ssz, 0);
                            }
                        }
                    }
                }
                else if (rSlot == 6)
                {
                    // ===== KIEU 2 (HK6): TU LUC HO THE TAI CASTER -> PHONG 3 LUONG SONG XUNG KICH QUET TOI MUC TIEU =====
                    if (prog < 0.45)
                    {
                        double ap = prog / 0.45;
                        if (ringTex != null)
                        {
                            int rw = (int)(70 + ap * 180);
                            g.drawImageScale(ringTex, csx - rw / 2, csy - 10 - (int)(rw * 0.18), rw, (int)(rw * 0.36), 0);
                        }
                        if (hkImg != null)
                        {
                            int sz = (int)(120 * (0.6 + ap * 0.55));
                            g.drawImageScale(hkImg, csx - sz / 2, csy - 34 - sz / 2, sz, sz, 0);
                        }
                    }
                    // 3 luong song nang luong (tren / giua / duoi) lao lien tiep tu Caster toi Muc Tieu!
                    for (int w = 0; w < 3; w++)
                    {
                        double wp = (prog - 0.12 - w * 0.08) / 0.48;
                        if (wp < 0.0 || wp > 1.0) continue;
                        double ease = 1.0 - (1.0 - wp) * (1.0 - wp);
                        int arcSign = (w == 0) ? -1 : ((w == 1) ? 0 : 1);
                        Image waveImg = (fxImg != null) ? fxImg : hkImg;
                        if (waveImg != null)
                        {
                            int wsz = (w == 1) ? 124 : 96;
                            PaintArc(g, e, waveImg, ease, 52 * arcSign, wsz, 28, 1);
                        }
                        if (spImg != null)
                        {
                            double trail = System.Math.Max(0.0, ease - .10);
                            int tx2 = csx + (int)((e.tx - csx) * trail);
                            int ty2 = csy - 28 + (int)((e.ty - csy) * trail + 52 * arcSign * System.Math.Sin(trail * System.Math.PI));
                            g.drawImageScale(spImg, tx2 - 11, ty2 - 11, 22, 22, 0);
                        }
                    }
                    // No chan dong ngay tai Muc Tieu
                    if (prog >= 0.46)
                    {
                        TriggerTkShock(e, 2, 10);
                        double ip = (prog - 0.46) / 0.54;
                        if (ringTex != null)
                        {
                            int rw = (int)(75 + ip * 285);
                            g.drawImageScale(ringTex, e.tx - rw / 2, e.ty - 10 - (int)(rw * 0.18), rw, (int)(rw * 0.36), 0);
                        }
                        if (hkImg != null)
                        {
                            double sc = (ip < 0.25) ? (0.5 + ip * 2.4) : System.Math.Max(0.2, 1.10 - (ip - 0.25) * 1.2);
                            int sz = (int)(220 * sc);
                            g.drawImageScale(hkImg, e.tx - sz / 2, e.ty - 45 - sz / 2, sz, sz, 0);
                        }
                    }
                }
                else
                {
                    // ===== KIEU 3 (HK9: KHOA MUC TIEU - THIEN GIANG LIEN HOAN) & KIEU 4 (HK10: TUYET KY THAN CAP 3 GIAI DOAN) =====
                    // Giai doan mo man HK9/HK10: Tia khoa muc tieu + Cot sang truyen nang luong tu Caster -> Target!
                    if (prog < 0.30 && spImg != null)
                    {
                        double lp = prog / 0.30;
                        int streamCnt = (rSlot == 10) ? 2 : 1;
                        for (int st = 0; st < streamCnt; st++)
                        {
                            int sign = (st == 0) ? -1 : 1;
                            for (int tr = 4; tr >= 0; tr--)
                            {
                                double tp = System.Math.Max(0.0, lp - tr * 0.06);
                                int arc = (int)(System.Math.Sin(tp * 3.14159) * 58.0 * sign);
                                int px = csx + (int)((e.tx - csx) * tp);
                                int py = (csy - 26) + (int)(((e.ty - 26) - (csy - 26)) * tp) + arc;
                                int ssz = 26 - tr * 3;
                                g.drawImageScale(spImg, px - ssz / 2, py - ssz / 2, ssz, ssz, 0);
                            }
                        }
                    }

                    if (isGodGold10 && PaintGodGold10Cinema(g, e, prog, dt)) { continue; }
                    if (e.tkId == 2103)
                    {
                        // #2103 THOI KHONG NGUNG DONG: KHONG GIAN DONG BANG + DONG HO KHONG LO + PHA LE TREO TAI MUC TIEU
                        float veilMax = (rSlot == 9) ? 0.24f : 0.30f;
                        float veilEnv = (prog < 0.10) ? (float)(prog / 0.10) : ((prog > 0.88) ? (float)((1.0 - prog) / 0.12) : 1.0f);
                        g.setColor((rTier == 1 || rTier == 4) ? 0x0EA5E9 : tierCol, System.Math.Max(0.02f, veilMax * veilEnv));
                        g.fillRect(GameScr.cmx, GameScr.cmy, GameCanvas.w, GameCanvas.h);

                        if (ringTex != null)
                        {
                            int rCnt = (rSlot == 10 && isGodGold10) ? 3 : 2;
                            int maxW = (rSlot == 9) ? 440 : (isGodGold10 ? 640 : 500);
                            for (int ri = 0; ri < rCnt; ri++)
                            {
                                double rp = System.Math.Min(1.0, System.Math.Max(0.0, prog * 2.2 - ri * 0.20));
                                double ease = 1.0 - (1.0 - rp) * (1.0 - rp);
                                int rw = (int)(70 + ease * maxW);
                                int rh = (int)(rw * 0.36);
                                g.drawImageScale(ringTex, e.tx - rw / 2, e.ty - 10 - rh / 2, rw, rh, 0);
                            }
                        }
                        if (hkImg != null)
                        {
                            int baseSz = (rSlot == 9) ? 295 : (isGodGold10 ? 410 : 340);
                            double sc = (prog < 0.12) ? (0.35 + (prog / 0.12) * 0.72) : ((prog > 0.86) ? (1.07 + ((prog - 0.86) / 0.14) * 0.45) : (1.05 + 0.02 * System.Math.Sin(prog * 14.0)));
                            int sz = (int)(baseSz * sc);
                            g.drawImageScale(hkImg, e.tx - sz / 2, e.ty - 52 - sz / 2, sz, sz, 0);
                        }
                        if (fxImg != null)
                        {
                            int shCnt = (rSlot == 9) ? 11 : (isGodGold10 ? 15 : 12);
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
                                if (ssz > 8) g.drawSkill(fxImg, sx, sy, ssz, ssz, sx - e.tx, sy - e.ty + 62, ArtAngle(e.tkId));
                            }
                        }
                        TriggerTkShock(e, 3, (rSlot == 10) ? 10 : 7);
                        int tR = (rSlot == 10) ? 150 : 115;
                        DrawTkRing(g, e.tx, e.ty - 24, tR, (int)(tR * 0.40), 0x38BDF8, 0.90f, prog * 4.5);
                        DrawTkRing(g, e.tx, e.ty - 24, tR - 22, (int)((tR - 22) * 0.40), 0xE0F2FE, 0.78f, -prog * 6.0);
                    }
                    else if (e.tkId == 2104)
                    {
                        // #2104 LOI LONG PHA THIEN: MUA THIEN LOI XE TROI + RONG SAM SET LAO THANG VAO MUC TIEU
                        if (f == 1 || f == 3 || f == 5)
                        {
                            g.setColor(tierCol, 0.22f);
                            g.fillRect(GameScr.cmx, GameScr.cmy, GameCanvas.w, GameCanvas.h);
                        }
                        if (fxImg != null)
                        {
                            int bCnt = (rSlot == 9) ? 7 : (isGodGold10 ? 11 : 8);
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
                        if (ringTex != null)
                        {
                            int maxW = (rSlot == 9) ? 390 : (isGodGold10 ? 580 : 450);
                            int rw = (int)(65 + prog * maxW);
                            g.drawImageScale(ringTex, e.tx - rw / 2, e.ty - 10 - (int)(rw * 0.18), rw, (int)(rw * 0.36), 0);
                        }
                        if (hkImg != null)
                        {
                            int baseSz = (rSlot == 9) ? 285 : (isGodGold10 ? 405 : 330);
                            double dive = System.Math.Min(1.0, prog / 0.28);
                            int yOff = (int)((1.0 - dive) * 140.0);
                            double sc = (prog > 0.78) ? System.Math.Max(0.2, 1.0 - (prog - 0.78) / 0.22) : (0.75 + 0.35 * dive);
                            int sz = (int)(baseSz * sc);
                            g.drawImageScale(hkImg, e.tx - sz / 2, e.ty - 58 - yOff - sz / 2, sz, sz, 0);
                        }
                        TriggerTkShock(e, 4, (rSlot == 10) ? 15 : 10);
                        if (prog < 0.72)
                        {
                            int tk = (int)(dt / 55L);
                            for (int b = -1; b <= 1; b++)
                            {
                                DrawTkBolt(g, e.tx + b * 42, topY, e.tx + b * 16, e.ty - 8, tk + b * 13, 0xFACC15, 0xFFFFFF, (b == 0) ? 2 : 1);
                            }
                        }
                    }
                    else if (e.tkId == 2105)
                    {
                        // #2105 VAN THUONG TRAM DIET: MUA 16 -> 24 NGON THUONG CAM THANG VAO MUC TIEU
                        if (ringTex != null)
                        {
                            int maxW = (rSlot == 9) ? 420 : (isGodGold10 ? 600 : 470);
                            for (int ri = 0; ri < 2; ri++)
                            {
                                double rp = System.Math.Min(1.0, System.Math.Max(0.0, prog - ri * 0.14));
                                int rw = (int)(70 + rp * maxW);
                                g.drawImageScale(ringTex, e.tx - rw / 2, e.ty - 10 - (int)(rw * 0.18), rw, (int)(rw * 0.36), 0);
                            }
                        }
                        if (hkImg != null && prog >= 0.18)
                        {
                            double hp = (prog - 0.18) / 0.82;
                            int baseSz = (rSlot == 9) ? 280 : (isGodGold10 ? 395 : 325);
                            double sc = (hp < 0.22) ? (0.45 + (hp / 0.22) * 0.65) : ((hp > 0.75) ? System.Math.Max(0.2, 1.10 - (hp - 0.75) * 3.6) : 1.10);
                            int sz = (int)(baseSz * sc);
                            g.drawImageScale(hkImg, e.tx - sz / 2, e.ty - 46 - sz / 2, sz, sz, 0);
                        }
                        if (fxImg != null)
                        {
                            int spCnt = (rSlot == 9) ? 16 : (isGodGold10 ? 24 : 18);
                            int spread = (rSlot == 9) ? 210 : 260;
                            for (int k = 0; k < spCnt; k++)
                            {
                                double sp = prog * 1.95 - (k * 0.042);
                                if (sp < 0.0 || sp > 0.75) continue;
                                double fly = System.Math.Min(1.0, sp / 0.36);
                                int txK = k == 0 ? e.tx : e.tx + ((k * 73) % (spread * 2)) - spread;
                                int tyK = e.ty - 6 + ((k % 3) * 8 - 8);
                                double drift = (e.tx >= csx ? 1 : -1) * (110 + (k * 31) % 120);
                                double sx = txK - drift * (1 - fly);
                                double sy = tyK - 235 * (1 - fly * fly);
                                int ssz = (k % 3 == 0) ? 118 : 88;
                                g.drawSkill(fxImg, sx, sy, ssz, ssz, drift, 470 * fly, ArtAngle(e.tkId),
                                    System.Math.Min(1, (.75 - sp) / .26), .14, .86);
                            }
                        }
                        TriggerTkShock(e, 5, (rSlot == 10) ? 13 : 9);
                        DrawTkRing(g, e.tx, e.ty - 10, (int)(50 + prog * 210), (int)((50 + prog * 210) * 0.36), 0xA855F7, (float)(1.0 - prog) * 0.9f, prog * 5.0);
                    }
                    else if (e.tkId == 2106)
                    {
                        // #2106 HUYET HAI TU LA: BIEN HUYET VUC + 8 -> 12 NHAT CHEM TU LA + HUT HON VE CASTER
                        float veilMax = (rSlot == 9) ? 0.22f : 0.28f;
                        float veilEnv = (prog < 0.15) ? (float)(prog / 0.15) : (float)(1.0 - prog);
                        g.setColor(tierCol, System.Math.Max(0.02f, veilMax * veilEnv));
                        g.fillRect(GameScr.cmx, GameScr.cmy, GameCanvas.w, GameCanvas.h);

                        if (ringTex != null)
                        {
                            int maxW = (rSlot == 9) ? 410 : (isGodGold10 ? 590 : 460);
                            int rw = (int)(65 + prog * maxW);
                            g.drawImageScale(ringTex, e.tx - rw / 2, e.ty - 10 - (int)(rw * 0.18), rw, (int)(rw * 0.36), 0);
                        }
                        if (hkImg != null)
                        {
                            int baseSz = (rSlot == 9) ? 290 : (isGodGold10 ? 410 : 335);
                            double sc = (prog < 0.20) ? (0.40 + (prog / 0.20) * 0.75) : ((prog > 0.78) ? System.Math.Max(0.2, 1.15 - (prog - 0.78) * 4.2) : (1.12 + 0.06 * System.Math.Sin(prog * 24.0)));
                            int sz = (int)(baseSz * sc);
                            g.drawImageScale(hkImg, e.tx - sz / 2, e.ty - 42 - sz / 2, sz, sz, 0);
                        }
                        if (fxImg != null)
                        {
                            int slCnt = (rSlot == 9) ? 8 : (isGodGold10 ? 12 : 9);
                            for (int k = 0; k < slCnt; k++)
                            {
                                double sp = prog * 1.8 - k * 0.08;
                                if (sp < 0.0 || sp > 0.55) continue;
                                double ang = k * (6.283 / slCnt) + prog * 3.0;
                                double dist = (45 + (k % 3) * 44) * (0.6 + sp * 1.1);
                                int sx = e.tx + (int)(System.Math.Cos(ang) * dist);
                                int sy = e.ty - 38 + (int)(System.Math.Sin(ang) * (dist * 0.48));
                                int ssz = (int)((isGodGold10 ? 148 : 112) * (0.7 + sp * 0.7));
                                double radial = (45 + (k % 3) * 44) * 1.98;
                                double vx = radial * System.Math.Cos(ang) - 3 * dist * System.Math.Sin(ang);
                                double vy = .48 * (radial * System.Math.Sin(ang) + 3 * dist * System.Math.Cos(ang));
                                g.drawSkill(fxImg, sx, sy, ssz, ssz, vx, vy, ArtAngle(e.tkId));
                            }
                        }
                        if (spImg != null && prog < 0.90)
                        {
                            for (int k = 0; k < 14; k++)
                            {
                                double hp = System.Math.Min(1.0, prog * 1.2);
                                int ox = e.tx + (int)((csx - e.tx) * hp) + (int)(System.Math.Cos(k * 1.1 + prog * 7.0) * 28.0 * (1.0 - hp));
                                int oy = (e.ty - 26) + (int)(((csy - 26) - (e.ty - 26)) * hp) + (int)(System.Math.Sin(k * 1.1 + prog * 7.0) * 22.0 * (1.0 - hp));
                                g.drawImageScale(spImg, ox - 9, oy - 9, 18, 18, 0);
                            }
                        }
                        TriggerTkShock(e, 6, (rSlot == 10) ? 14 : 10);
                        if (prog < 0.78)
                        {
                            float sa = (float)(1.0 - prog / 0.78);
                            DrawTkSlash(g, e.tx, e.ty - 24, 72, 0.65, 0xDC2626, 0xFFFFFF, sa);
                            DrawTkSlash(g, e.tx, e.ty - 24, 72, -0.65, 0xDC2626, 0xFFFFFF, sa);
                        }
                    }
                    else
                    {
                        // #2107 DE VUONG PHAN QUYET: COT SANG + THAN KIEM KHONG LO GIANG THANG VAO MUC TIEU
                        if (f >= 1 && f <= 4)
                        {
                            float bA = (rSlot == 9) ? 0.18f : (isGodGold10 ? 0.30f : 0.22f);
                            g.setColor(tierCol, System.Math.Max(0.02f, bA * (1.0f - (float)prog)));
                            g.fillRect(GameScr.cmx, GameScr.cmy, GameCanvas.w, GameCanvas.h);
                        }
                        if (pilImg != null && prog <= 0.80)
                        {
                            int beamH = System.Math.Max(130, e.ty - topY + 20);
                            int pw = (rSlot == 9) ? 86 : (isGodGold10 ? 156 : 114);
                            g.drawImageScale(pilImg, e.tx - pw / 2, topY, pw, beamH, 0);
                        }
                        if (ringTex != null)
                        {
                            int ringCount = isGodGold10 ? 3 : 2;
                            int maxW = (rSlot == 9) ? 400 : (isGodGold10 ? 620 : 470);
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
                        if (hkImg != null && prog >= 0.14)
                        {
                            double hp = (prog - 0.14) / 0.86;
                            int baseSz = (rSlot == 9) ? 290 : (isGodGold10 ? 415 : 335);
                            double sc = (hp < 0.20) ? (0.45 + (hp / 0.20) * 0.68) : ((hp > 0.78) ? System.Math.Max(0.2, 1.13 - (hp - 0.78) * 4.0) : 1.13);
                            int sz = (int)(baseSz * sc);
                            g.drawImageScale(hkImg, e.tx - sz / 2, e.ty - 70 - sz / 2, sz, sz, 0);
                        }
                        if (fxImg != null)
                        {
                            int swCnt = (rSlot == 9) ? 5 : (isGodGold10 ? 7 : 5);
                            for (int k = 0; k < swCnt; k++)
                            {
                                double delay = (k == 0) ? 0.0 : (0.10 + ((k + 1) / 2) * 0.06);
                                double sp = prog - delay;
                                if (sp < 0.0 || prog > 0.88) continue;
                                double drop = System.Math.Min(1.0, sp / 0.18);
                                double ease = drop * drop;
                                int ox = (k == 0) ? 0 : ((k % 2 == 1 ? 1 : -1) * (((k + 1) / 2) * 54));
                                int swH = (k == 0) ? (isGodGold10 ? 275 : 225) : (isGodGold10 ? 175 : 135);
                                int swW = (int)(swH * 200.0 / 360.0);
                                int targetBotY = e.ty + 4;
                                int curBotY = topY + (int)((targetBotY - topY) * ease);
                                double drift = ox * .48;
                                g.drawSkill(fxImg, e.tx + ox + drift * (1 - ease), curBotY, swW, swH,
                                    -drift, targetBotY - topY, ArtAngle(e.tkId), 1, .5, .96);
                            }
                        }
                        TriggerTkShock(e, 7, isGodGold10 ? 18 : 13);
                        int dvR = (int)(45 + prog * (isGodGold10 ? 290 : 220));
                        DrawTkRing(g, e.tx, e.ty - 10, dvR, (int)(dvR * 0.36), 0xFEF08A, (float)(1.0 - prog) * 0.95f, prog * 4.0);
                        if (prog < 0.65)
                        {
                            DrawTkBolt(g, e.tx, topY, e.tx, e.ty - 16, (int)(dt / 50L), 0xF59E0B, 0xFFFFFF, 2);
                        }
                    }

                    // Giai doan 3 HK10: Vu no 16 tia sang vang kim ket lieu!
                    if (rSlot == 10 && prog >= 0.70 && spImg != null)
                    {
                        double fp = (prog - 0.70) / 0.30;
                        for (int k = 0; k < 16; k++)
                        {
                            double a = k * (6.283 / 16.0) + fp * 1.4;
                            double rad = 25.0 + fp * 190.0;
                            int ox = e.tx + (int)(System.Math.Cos(a) * rad);
                            int oy = e.ty - 32 + (int)(System.Math.Sin(a) * rad * 0.52);
                            int ssz = (int)(26 * (1.0 - fp * 0.65));
                            if (ssz > 5) g.drawImageScale(spImg, ox - ssz / 2, oy - ssz / 2, ssz, ssz, 0);
                        }
                    }
                }
                // ===== END V19 4-STYLE DIRECTIONAL & TARGETED CINEMA VFX =====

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

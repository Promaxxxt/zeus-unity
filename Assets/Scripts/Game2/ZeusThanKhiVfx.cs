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
            public Image castArt;
            public int shockPhase;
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

        private static string castName;
        private static int castOwner;
        private static long castUntil;
        internal static void ShowCastName(int id,string name){
            Char me=Char.myCharz();
            if(me==null || id!=me.charID || string.IsNullOrEmpty(name))return;
            castOwner=id;castName=name;castUntil=mSystem.currentTimeMillis()+1500L;
        }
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

            if(img!=null)frameCache[key] = img;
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
            if(img!=null)frameCache[ck] = img;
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

        private static void DrawTkCentered(mGraphics g, Image img, int cx, int cy, int w, int h, int trans)
        {
            if (img == null) return;
            int drawX = (trans != 0) ? (cx + w / 2) : (cx - w / 2);
            g.drawImageScale(img, drawX, cy - h / 2, w, h, trans);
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
            int csx = tx, csy = ty;
            Char meCk = Char.myCharz();
            Char caster = (meCk != null && meCk.charID == ownerId) ? meCk : GameScr.findCharInMap(ownerId);
            if (caster != null)
            {
                csx = caster.cx;
                csy = caster.cy;
            }
            // V20 slot 11 uses the existing s10 artwork, but is a separate action.
            if(ringSlot==11 && meCk!=null && meCk.charID==ownerId)
                SpawnSkillTitle(ownerId,tkId,rSlot,csx,csy);
            if(ringSlot==10) {
                ZeusHonHoanVfx.TriggerRingExpandIfIdle(ownerId,10,rTier,tx,ty);
                return;
            }

            effects.Add(new ActiveVfx {ownerId=ownerId,tkId=tkId,tx=tx,ty=ty,sx=csx,sy=csy,ringSlot=ringSlot,ringTier=rTier,startMs=now,durationMs=960L});
            castStartMs[ownerId] = now;
            if (tkId == 2107) shieldUntil[ownerId] = now + (isGodGold10 ? 6000L : 3600L);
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

                long cStart;
                if(castStartMs.TryGetValue(c.charID,out cStart)){
                    long elapsed=now-cStart;
                    if(elapsed>=1200)castStartMs.Remove(c.charID);
                    else floatY-=(int)(14*System.Math.Sin(System.Math.PI*elapsed/1200.0));
                }
                Image wImg = GetFrame("world_" + tkId + "_" + frameIdx);
                if (wImg != null)
                {
                    g.drawImage(wImg,floatX,floatY,mGraphics.VCENTER|mGraphics.HCENTER);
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

        public static void PlayRing20(int id,int x,int y)
        {
            effects.Add(new ActiveVfx{ownerId=id,ringSlot=10,tx=x,ty=y,startMs=mSystem.currentTimeMillis(),durationMs=1120L});
            if(effects.Count>24)effects.RemoveAt(0);
            Char me=Char.myCharz();
            if(me!=null && me.charID==id){
                ShowCastName(id,NatsText.Get("hh.10.cast"));
                ZeusSfx.PlayHonHoanSkill(10);
            }
        }
        private static readonly int[] ImpactSize={258,286,274,262,296,320};
        private static void PaintWorldEffects(mGraphics g, long now)
        {
            for (int i = effects.Count - 1; i >= 0; i--)
            {
                ActiveVfx e = effects[i];
                long dt = now - e.startMs;
                if (dt < 0L) continue;
                if (dt >= e.durationMs) { effects.RemoveAt(i); continue; }
                int index=e.ringSlot==10?5:e.tkId-2103;
                if(index<0 || index>5)continue;
                int frame=(int)(16L*dt/e.durationMs);
                if(e.ringSlot==11 && index<5){
                    // Keep the original skill illustration visible even if the target is off screen.
                    if(e.castArt==null)e.castArt=GetHonKyTex("hk_"+e.tkId+"_t"+e.ringTier);
                    if(e.castArt!=null && dt<620L)
                        ZeusVoHonVfx.CastCell(g,e.castArt,0,0,1,e.sx,e.sy-34,ZeusVoHonVfx.FitCast(166),false);
                    if(e.castArt!=null && dt<260L)continue;
                    if(e.castArt!=null)frame=(int)(16L*(dt-260L)/(e.durationMs-260L));
                }
                Image atlas=GetHonKyTex("nats20_"+index);
                if(atlas==null && e.castArt!=null && dt>=620L)ZeusVoHonVfx.CastCell(g,e.castArt,0,0,1,e.tx,e.ty-24,ZeusVoHonVfx.FitCast(210),false);
                int impactSize=ZeusVoHonVfx.FitCast(ImpactSize[index]);
                if(atlas!=null)ZeusVoHonVfx.CastCell(g,atlas,frame%4,frame/4,4,e.tx,e.ty-16,impactSize,false);
            }
            // ===== V16 ANH TEN SKILL NOI BAT (CUT-IN TREN LOP TREN CUNG) =====
            for (int i = titleBanners.Count - 1; i >= 0; i--)
            {
                TitleBanner tb = titleBanners[i];
                long dt = now - tb.startMs;
                if (dt < 0L) continue;
                if (dt >= tb.durationMs) { titleBanners.RemoveAt(i); continue; }
                Image tImg = NatsText.Get("art."+tb.tkId,"0")=="1" ? GetTitleTex(tb.tkId, tb.ringSlot) : null;
                if (tImg == null) {
                    int xx=System.Math.Max(GameScr.cmx+90,System.Math.Min(tb.tx,GameScr.cmx+GameCanvas.w-90));
                    mFont.tahoma_7b_yellow.drawString2(g,NatsText.Get("hk."+tb.tkId+".name"),xx,System.Math.Max(GameScr.cmy+20,tb.ty-96),mFont.CENTER,mFont.tahoma_7_red);
                    continue;
                }

                double prog = (double)dt / (double)tb.durationMs;
                int dw=System.Math.Min(186,GameCanvas.w-12);
                int dh=dw*184/560;
                int slideX=0, driftY=-(int)(prog*15);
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
            if(now<castUntil){
                Char casterMe=Char.myCharz();
                if(casterMe!=null && casterMe.charID==castOwner){
                    int half=mFont.tahoma_7b_yellow.getWidth(castName)/2+4;
                    int cx=System.Math.Max(GameScr.cmx+half,System.Math.Min(casterMe.cx,GameScr.cmx+GameCanvas.w-half));
                    int cy=System.Math.Max(GameScr.cmy+20,casterMe.cy-(titleBanners.Count>0?151:99));
                    mFont.tahoma_7b_yellow.drawString2(g,castName,cx,cy,mFont.CENTER,mFont.tahoma_7_red);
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
        internal static void SetUiSizes(System.Collections.Generic.Dictionary<string,string> cfg){
            int value; string raw;
            if(cfg.TryGetValue("size.hk.2103",out raw) && int.TryParse(raw,out value) && value>=48 && value<=600)ImpactSize[0]=value;
            if(cfg.TryGetValue("size.hk.2104",out raw) && int.TryParse(raw,out value) && value>=48 && value<=600)ImpactSize[1]=value;
            if(cfg.TryGetValue("size.hk.2105",out raw) && int.TryParse(raw,out value) && value>=48 && value<=600)ImpactSize[2]=value;
            if(cfg.TryGetValue("size.hk.2106",out raw) && int.TryParse(raw,out value) && value>=48 && value<=600)ImpactSize[3]=value;
            if(cfg.TryGetValue("size.hk.2107",out raw) && int.TryParse(raw,out value) && value>=48 && value<=600)ImpactSize[4]=value;
            if(cfg.TryGetValue("size.hh.10",out raw) && int.TryParse(raw,out value) && value>=48 && value<=600)ImpactSize[5]=value;
        }
    }
}

using System;
using System.Collections.Generic;

namespace Game2
{
    public static class ZeusVoHonVfx
    {
        public class VoHonState
        {
            public int voHonId;
            public int soulLevel;
        }

        private class AbsorbAnim
        {
            public int charId;
            public int slotIdx;
            public int tier;
            public bool success;
            public long startMs;
        }

        private class VoHonSkillAnim
        {
            public int charId;
            public int voHonId;
            public int evoTier;
            public int waveCount;
            public int streamsPerWave;
            public bool isCuuBao;
            public int tx;
            public int ty;
            public int targetType; // 0=none, 1=Mob, 2=Char/Boss
            public int targetId;
            public int startX;
            public int startY;
            public int lastShockPhase,bx,by; public long bite;
            public long startMs;
        }

        private static readonly Dictionary<int, VoHonState> charVoHones = new Dictionary<int, VoHonState>();
        private static readonly Dictionary<int, AbsorbAnim> activeAbsorbs = new Dictionary<int, AbsorbAnim>();
        private static readonly Dictionary<long, VoHonSkillAnim> activeSkills = new Dictionary<long, VoHonSkillAnim>();

        private static readonly Image[] vhImgs = new Image[6];
        private static readonly Image[] vhSkillImgs = new Image[6];
        private static readonly Image[,] vh1Frames = new Image[4, 8];
        private static readonly Image[,] vh2Frames = new Image[4, 8];
        private static readonly Image[,] vh3Frames = new Image[4, 8];
        private static readonly Image[,] vh4Frames = new Image[4, 8];
        private static readonly Image[,] vh5Frames = new Image[4, 8];
        private static readonly bool[] vh1Loaded = new bool[4];
        private static readonly bool[] vh2Loaded = new bool[4];
        private static readonly bool[] vh3Loaded = new bool[4];
        private static readonly bool[] vh4Loaded = new bool[4];
        private static readonly bool[] vh5Loaded = new bool[4];
        private static Image qiImg1 = null;
        private static Image qiImg3 = null;
        private static readonly Image[] swImgs = new Image[6];
        private static Image vh2S1SlashImg = null;
        private static Image vh2S1HitImg = null;
        private static Image vh2S3GiantImg = null;
        private static Image vh2S3ImpactImg = null;
        private static Image vh3S1HammerImg = null;
        private static Image vh3S1CraterImg = null;
        private static Image vh3S2WhirlImg = null;
        private static Image vh3S3PhantomImg = null;
        private static Image vh3S3BurstImg = null;
        private static Image vh3S3SwingImg = null;
        private static Image vh3S3BarrageImg = null;
        private static Image vh3S3SkybeamImg = null;
        private static Image vh1T1PagodaImg = null;
        private static Image vh1T2PagodaImg = null;
        private static Image vh1T3CuuBaoImg = null;
        private static Image vh1PillarImg = null;
        private static Image vh1BurstImg = null;
        private static Image vh1ShieldImg = null;
        private static bool vh1ArtLoaded = false;
        private static Image vh5T1TigerImg = null;
        private static Image vh5T2TigerImg = null;
        private static Image vh5T3KingImg = null;
        private static Image vh5ClawImg = null;
        private static Image vh5RoarImg = null;
        private static Image vh5AuraImg = null;
        private static Image vh5S1BeamImg = null;
        private static Image vh5S2MeteorImg = null;
        private static Image vh5S2ExplodeImg = null;
        private static Image vh5S3DevourImg = null;
        private static bool vh5ArtLoaded = false;
        private static bool loaded = false;
        private static bool skillLoaded = false;
        private static bool qiLoaded = false;
        private static bool swLoaded = false;
        private static bool vh3ArtLoaded = false;

        private static readonly int[] TIER_COLORS = {
            0xFFFFFF, 0xF8FAFC, 0xFACC15, 0xA855F7, 0x312E81, 0xEF4444, 0xF59E0B
        };

        /// <summary>
        /// Ve anh can chuan tam (centerX, centerY) cho ca trans=0 (quay phai) va trans=2 (quay trai).
        /// </summary>
        private static void DrawCentered(mGraphics g, Image img, int centerX, int centerY, int w, int h, int trans)
        {
            if (img == null) return;
            int drawX = (trans != 0) ? (centerX + w / 2) : (centerX - w / 2);
            int drawY = centerY - h / 2;
            g.drawImageScale(img, drawX, drawY, w, h, trans);
        }

        public static Image GetVoHonImg(int id)
        {
            if (id < 1 || id > 5) return null;
            if (!loaded)
            {
                loaded = true;
                for (int i = 1; i <= 5; i++)
                {
                    vhImgs[i] = GameCanvas.loadImage("/VoHon/vh_" + i + ".png");
                }
            }
            return vhImgs[id];
        }

        public static Image GetVoHonSkillImg(int id)
        {
            if (id < 1 || id > 5) return null;
            if (!skillLoaded)
            {
                skillLoaded = true;
                for (int i = 1; i <= 5; i++)
                {
                    vhSkillImgs[i] = GameCanvas.loadImage("/VoHon/vh_sk_" + i + ".png");
                }
            }
            return vhSkillImgs[id];
        }

        private static Image GetTierFrame(Image[,] cache, bool[] flags, string prefix, int tier, int f)
        {
            if (tier < 1 || tier > 3) tier = 1;
            if (f < 0) f = 0;
            if (f > 7) f = 7;
            if (!flags[tier])
            {
                flags[tier] = true;
                for (int i = 0; i < 8; i++)
                {
                    cache[tier, i] = GameCanvas.loadImage("/VoHon/" + prefix + "_t" + tier + "_f" + i + ".png");
                }
            }
            return cache[tier, f];
        }

        private static Image GetSwordQiImg(int tier)
        {
            if (!qiLoaded)
            {
                qiLoaded = true;
                qiImg1 = GameCanvas.loadImage("/VoHon/vh2_qi_1.png");
                qiImg3 = GameCanvas.loadImage("/VoHon/vh2_qi_3.png");
            }
            return (tier >= 3 && qiImg3 != null) ? qiImg3 : qiImg1;
        }

        private static void EnsureVh2ArtLoaded()
        {
            if (swLoaded) return;
            swLoaded = true;
            for (int i = 0; i < 6; i++)
            {
                swImgs[i] = GameCanvas.loadImage("/VoHon/vh2_sw_" + i + ".png");
            }
            vh2S1SlashImg = GameCanvas.loadImage("/VoHon/vh2_s1_slash.png");
            vh2S1HitImg = GameCanvas.loadImage("/VoHon/vh2_s1_hit.png");
            vh2S3GiantImg = GameCanvas.loadImage("/VoHon/vh2_s3_giant.png");
            vh2S3ImpactImg = GameCanvas.loadImage("/VoHon/vh2_s3_impact.png");
        }

        private static Image GetColorSwordImg(int idx)
        {
            EnsureVh2ArtLoaded();
            int k = ((idx % 6) + 6) % 6;
            if (swImgs[k] != null) return swImgs[k];
            return GetVoHonImg(2);
        }

        private static void EnsureVh3ArtLoaded()
        {
            if (vh3ArtLoaded) return;
            vh3ArtLoaded = true;
            vh3S1HammerImg = GameCanvas.loadImage("/VoHon/vh3_s1_hammer.png");
            vh3S1CraterImg = GameCanvas.loadImage("/VoHon/vh3_s1_crater.png");
            vh3S2WhirlImg = GameCanvas.loadImage("/VoHon/vh3_s2_whirl.png");
            vh3S3PhantomImg = GameCanvas.loadImage("/VoHon/vh3_s3_phantom.png");
            vh3S3BurstImg = GameCanvas.loadImage("/VoHon/vh3_s3_burst.png");
            vh3S3SwingImg = GameCanvas.loadImage("/VoHon/vh3_s3_swing.png");
            vh3S3BarrageImg = GameCanvas.loadImage("/VoHon/vh3_s3_barrage.png");
            vh3S3SkybeamImg = GameCanvas.loadImage("/VoHon/vh3_s3_skybeam.png");
        }

        private static void EnsureVh1ArtLoaded()
        {
            if (vh1ArtLoaded) return;
            vh1ArtLoaded = true;
            vh1T1PagodaImg = GameCanvas.loadImage("/VoHon/vh1_t1_pagoda.png");
            vh1T2PagodaImg = GameCanvas.loadImage("/VoHon/vh1_t2_pagoda.png");
            vh1T3CuuBaoImg = GameCanvas.loadImage("/VoHon/vh1_t3_cuubao.png");
            vh1PillarImg   = GameCanvas.loadImage("/VoHon/vh1_pillar.png");
            vh1BurstImg    = GameCanvas.loadImage("/VoHon/vh1_burst.png");
            vh1ShieldImg   = GameCanvas.loadImage("/VoHon/vh1_shield.png");
        }

        private static void EnsureVh5ArtLoaded()
        {
            if (vh5ArtLoaded) return;
            vh5ArtLoaded = true;
            vh5T1TigerImg = GameCanvas.loadImage("/VoHon/vh5_t1_tiger.png");
            vh5T2TigerImg = GameCanvas.loadImage("/VoHon/vh5_t2_tiger.png");
            vh5T3KingImg  = GameCanvas.loadImage("/VoHon/vh5_t3_king.png");
            vh5ClawImg    = GameCanvas.loadImage("/VoHon/vh5_claw.png");
            vh5RoarImg    = GameCanvas.loadImage("/VoHon/vh5_roar.png");
            vh5AuraImg      = GameCanvas.loadImage("/VoHon/vh5_aura.png");
            vh5S1BeamImg    = GameCanvas.loadImage("/VoHon/vh5_s1_beam.png");
            vh5S2MeteorImg  = GameCanvas.loadImage("/VoHon/vh5_s2_meteor.png");
            vh5S2ExplodeImg = GameCanvas.loadImage("/VoHon/vh5_s2_explode.png");
            vh5S3DevourImg  = GameCanvas.loadImage("/VoHon/vh5_s3_devour.png");
        }

        public static void SetCharVoHon(int charId, int voHonId, int soulLevel)
        {
            VoHonState st;
            if (!charVoHones.TryGetValue(charId, out st))
            {
                st = new VoHonState();
                charVoHones[charId] = st;
            }
            st.voHonId = voHonId;
            st.soulLevel = soulLevel;
            Char me = Char.myCharz();
            if (me != null && charId == me.charID)
            {
                ZeusVoHonScr.myVoHonId = voHonId;
                ZeusVoHonScr.mySoulLevel = soulLevel;
            }
        }

        public static void onSyncMapChar(Message msg)
        {
            try
            {
                int charId = msg.reader().readInt();
                int voHonId = msg.reader().readByte();
                int soulLevel = msg.reader().readByte();
                SetCharVoHon(charId, voHonId, soulLevel);
            }
            catch (Exception) { }
        }

        public static void onVoHonSkill(Message msg)
        {
            try
            {
                int charId = msg.reader().readInt();
                int vhId = msg.reader().readByte();
                int evoTier = msg.reader().readByte();
                int waveCount = msg.reader().readByte();
                int streamsPerWave = msg.reader().readByte();
                bool isCuuBao = msg.reader().readByte() != 0;
                int tx = msg.reader().readShort();
                int ty = msg.reader().readShort();
                int targetType = 0;
                int targetId = -1;
                if (msg.reader().available() >= 5)
                {
                    targetType = msg.reader().readByte();
                    targetId = msg.reader().readInt();
                }

                VoHonSkillAnim anim = new VoHonSkillAnim();
                anim.charId = charId;
                anim.voHonId = vhId;
                anim.evoTier = (evoTier >= 1 && evoTier <= 3) ? evoTier : 1;
                anim.waveCount = (waveCount > 0) ? waveCount : 1;
                anim.streamsPerWave = streamsPerWave;
                anim.isCuuBao = isCuuBao;
                anim.tx = tx;
                anim.ty = ty;
                anim.targetType = targetType;
                anim.targetId = targetId;
                anim.startX = -1;
                anim.startY = -1;
                anim.lastShockPhase = -1;
                anim.startMs = mSystem.currentTimeMillis();
                if(activeSkills.Count>32){
                    List<long> old=new List<long>();
                    foreach(var pair in activeSkills)if(anim.startMs-pair.Value.startMs>18000)old.Add(pair.Key);
                    foreach(long key in old)activeSkills.Remove(key);
                }
                activeSkills[(long)charId*4+anim.evoTier]=anim;
                ZeusThanKhiVfx.ShowCastName(charId,ZeusVoHonScr.CastName(vhId,anim.evoTier,isCuuBao));
            }
            catch (Exception) { }
        }

        public static void onAbsorbCeremony(Message msg)
        {
            try
            {
                int charId = msg.reader().readInt();
                int slotIdx = msg.reader().readByte();
                int tier = msg.reader().readByte();
                bool success = msg.reader().readByte() != 0;

                AbsorbAnim anim = new AbsorbAnim();
                anim.charId = charId;
                anim.slotIdx = slotIdx;
                anim.tier = tier;
                anim.success = success;
                anim.startMs = mSystem.currentTimeMillis();
                activeAbsorbs[charId] = anim;

                Char me = Char.myCharz();
                if (me != null && me.charID == charId)
                {
                    try
                    {
                        if (GameCanvas.menu != null)
                        {
                            GameCanvas.menu.showMenu = false;
                        }
                        if (GameCanvas.panel != null)
                        {
                            GameCanvas.panel.isShow = false;
                            GameCanvas.panel.hide();
                        }
                        if (GameCanvas.panel2 != null)
                        {
                            GameCanvas.panel2.isShow = false;
                            GameCanvas.panel2.hide();
                        }
                        if (GameCanvas.currentScreen != GameScr.gI())
                        {
                            GameScr.gI().switchToMe();
                        }
                    }
                    catch (Exception) { }
                }
            }
            catch (Exception) { }
        }

        // ==================== COMBAT VFX PRIMITIVES ====================

        private static void TriggerShockOnce(Char c, VoHonSkillAnim sk, int phaseId, int strength)
        {
            if (sk.lastShockPhase == phaseId) return;
            sk.lastShockPhase = phaseId;
            Char me = Char.myCharz();
            if (me != null && me.charID == c.charID)
            {
                if (GameScr.shock_scr < strength) GameScr.shock_scr = strength;
            }
        }

        private static bool ResolveLiveTarget(Char c, VoHonSkillAnim sk, out int outX, out int outY)
        {
            int charDir = (c.cdir == 0) ? 1 : c.cdir;
            try
            {
                if (sk.targetType == 1 && sk.targetId >= 0 && GameScr.vMob != null)
                {
                    for (int i = 0; i < GameScr.vMob.size(); i++)
                    {
                        Mob m = (Mob)GameScr.vMob.elementAt(i);
                        if (m != null && m.mobId == sk.targetId && !m.isDie && m.status != 0 && m.status != 1 && m.hp > 0)
                        {
                            outX = m.x;
                            outY = m.y - 20;
                            sk.tx = outX;
                            sk.ty = outY;
                            return true;
                        }
                    }
                }
                else if (sk.targetType == 2 && sk.targetId != 0 && sk.targetId != -1 && GameScr.vCharInMap != null)
                {
                    for (int i = 0; i < GameScr.vCharInMap.size(); i++)
                    {
                        Char ch = (Char)GameScr.vCharInMap.elementAt(i);
                        if (ch != null && ch.charID == sk.targetId && !ch.isDie && ch.cHP > 0)
                        {
                            outX = ch.cx;
                            outY = ch.cy - 26;
                            sk.tx = outX;
                            sk.ty = outY;
                            return true;
                        }
                    }
                }

            }
            catch (Exception) { }

            outX = (sk.tx >= 0) ? sk.tx : (c.cx + charDir * 175);
            outY = (sk.ty >= 0) ? sk.ty : (c.cy - 24);
            return false;
        }

        private static int CollectNearestEnemies(Char c, int maxCount, int maxDist, int[] outXs, int[] outYs)
        {
            List<int[]> list = new List<int[]>();
            try
            {
                if (GameScr.vCharInMap != null)
                {
                    for (int i = 0; i < GameScr.vCharInMap.size(); i++)
                    {
                        Char ch = (Char)GameScr.vCharInMap.elementAt(i);
                        if (ch == null || ch.charID == c.charID || ch.isDie || ch.cHP <= 0) continue;
                        if (ch.charID < 0 && ch.clanID == -100) continue;
                        if (ch.cTypePk != 5 && ch.cTypePk != 3) continue;
                        int dx = ch.cx - c.cx;
                        int dy = ch.cy - c.cy;
                        int d = (int)System.Math.Sqrt(dx * dx + dy * dy);
                        if (d <= maxDist)
                        {
                            list.Add(new int[] { d, ch.cx, ch.cy - 26 });
                        }
                    }
                }
                if (GameScr.vMob != null)
                {
                    for (int i = 0; i < GameScr.vMob.size(); i++)
                    {
                        Mob m = (Mob)GameScr.vMob.elementAt(i);
                        if (m == null || m.isDie || m.status == 0 || m.status == 1 || m.hp <= 0) continue;
                        int dx = m.x - c.cx;
                        int dy = m.y - c.cy;
                        int d = (int)System.Math.Sqrt(dx * dx + dy * dy);
                        if (d <= maxDist)
                        {
                            list.Add(new int[] { d, m.x, m.y - 20 });
                        }
                    }
                }
                list.Sort((a, b) => a[0].CompareTo(b[0]));
            }
            catch (Exception) { }

            int cnt = System.Math.Min(maxCount, list.Count);
            for (int i = 0; i < cnt; i++)
            {
                outXs[i] = list[i][1];
                outYs[i] = list[i][2];
            }
            return cnt;
        }

        private static void DrawEllipseRing(mGraphics g, int cx, int cy, int rx, int ry, int col, float alpha, int segs, double rotRad)
        {
            if (rx <= 1 || ry <= 1 || alpha <= 0.01f) return;
            g.setColor(col, alpha);
            double step = 6.2831853 / segs;
            int px = cx + (int)(System.Math.Cos(rotRad) * rx);
            int py = cy + (int)(System.Math.Sin(rotRad) * ry);
            for (int i = 1; i <= segs; i++)
            {
                double a = rotRad + i * step;
                int nx = cx + (int)(System.Math.Cos(a) * rx);
                int ny = cy + (int)(System.Math.Sin(a) * ry);
                g.drawLine(px, py, nx, ny);
                px = nx;
                py = ny;
            }
        }

        private static void DrawThickBeam(mGraphics g, int x0, int y0, int x1, int y1, int halfW, int outerCol, int coreCol, float alpha)
        {
            if (alpha <= 0.01f) return;
            g.setColor(outerCol, alpha * 0.65f);
            for (int k = -halfW; k <= halfW; k++)
            {
                g.drawLine(x0, y0 + k, x1, y1 + k);
                g.drawLine(x0 + k, y0, x1 + k, y1);
            }
            g.setColor(coreCol, System.Math.Min(1.0f, alpha * 0.98f));
            g.drawLine(x0, y0, x1, y1);
        }

        private static void DrawSlashMark(mGraphics g, int cx, int cy, int halfLen, double angRad, int outerCol, int coreCol, float alpha)
        {
            if (alpha <= 0.01f || halfLen <= 2) return;
            double dx = System.Math.Cos(angRad) * halfLen;
            double dy = System.Math.Sin(angRad) * halfLen;
            int x0 = cx - (int)dx;
            int y0 = cy - (int)dy;
            int x1 = cx + (int)dx;
            int y1 = cy + (int)dy;
            DrawThickBeam(g, x0, y0, x1, y1, 2, outerCol, coreCol, alpha);
        }

        private static void DrawClawTriple(mGraphics g, int cx, int cy, int len, double baseAng, int outerCol, int coreCol, float alpha)
        {
            double nx = -System.Math.Sin(baseAng);
            double ny = System.Math.Cos(baseAng);
            for (int k = -1; k <= 1; k++)
            {
                int ox = (int)(nx * k * 11.0);
                int oy = (int)(ny * k * 11.0);
                int l = (k == 0) ? len : (int)(len * 0.82);
                DrawSlashMark(g, cx + ox, cy + oy, l, baseAng, outerCol, coreCol, alpha);
            }
        }

        private static void DrawImpactBurst(mGraphics g, int x, int y, int r, int rays, int seed, int outerCol, int coreCol, float alpha)
        {
            if (alpha <= 0.01f || r <= 2) return;
            for (int i = 0; i < rays; i++)
            {
                double ang = (6.2831853 * i / rays) + (seed * 0.37);
                double len = r * (0.65 + 0.35 * System.Math.Abs(System.Math.Sin(seed + i * 2.1)));
                int ex = x + (int)(System.Math.Cos(ang) * len);
                int ey = y + (int)(System.Math.Sin(ang) * len);
                g.setColor(outerCol, alpha * 0.85f);
                g.drawLine(x, y, ex, ey);
                g.drawLine(x + 1, y, ex + 1, ey);
                int mx = x + (int)(System.Math.Cos(ang) * len * 0.55);
                int my = y + (int)(System.Math.Sin(ang) * len * 0.55);
                g.setColor(coreCol, System.Math.Min(1.0f, alpha));
                g.drawLine(x, y, mx, my);
            }
            int cr = System.Math.Max(3, r / 4);
            g.setColor(coreCol, alpha * 0.9f);
            g.fillRect(x - cr / 2, y - cr / 2, cr, cr);
        }

        private static void DrawJaggedBolt(mGraphics g, int x0, int y0, int x1, int y1, int seed, int outerCol, int innerCol, int width)
        {
            int segs = 9;
            int px = x0, py = y0;
            for (int i = 1; i <= segs; i++)
            {
                double t = (double)i / segs;
                int nx = x0 + (int)((x1 - x0) * t);
                int ny = y0 + (int)((y1 - y0) * t);
                if (i < segs)
                {
                    int jitter = (int)(System.Math.Sin(seed * 1.7 + i * 3.1) * 14.0);
                    nx += jitter;
                }
                if (nx == px) nx += 1;
                if (ny == py) ny += 1;

                g.setColor(outerCol, 0.85f);
                for (int w = -width; w <= width; w++)
                {
                    g.drawLine(px + w, py, nx + w, ny);
                }
                g.setColor(innerCol, 0.98f);
                g.drawLine(px, py, nx, ny);
                px = nx;
                py = ny;
            }
        }

        // ==================== 5 VO HON x 3 BAC: COMBAT SKILL VFX ====================

        public static Image Icon20(int id,int tier)
        {
            return Pose(id,tier,id==5?2:4);
        }
        private static Image Pose(int id,int tier,int f)
        {
            switch(id){
                case 1:return GetTierFrame(vh1Frames,vh1Loaded,"vh1",tier,f);
                case 2:return GetTierFrame(vh2Frames,vh2Loaded,"vh2",tier,f);
                case 3:return GetTierFrame(vh3Frames,vh3Loaded,"vh3",tier,f);
                case 4:return GetTierFrame(vh4Frames,vh4Loaded,"vh4",tier,f);
                case 5:return GetTierFrame(vh5Frames,vh5Loaded,"vh5",tier,f);
            }
            return null;
        }
        public static void Retarget20(Message msg){
            int owner=msg.reader().readInt(),tier=msg.reader().readByte();
            VoHonSkillAnim sk;
            if(activeSkills.TryGetValue((long)owner*4+tier,out sk)){
                sk.targetType=msg.reader().readByte();sk.targetId=msg.reader().readInt();
                sk.tx=msg.reader().readShort();sk.ty=msg.reader().readShort();
            }
        }
        public static void Bite20(int id,int tier,int x,int y)
        {
            VoHonSkillAnim sk;
            if(tier>=1 && tier<=3 && activeSkills.TryGetValue((long)id*4+tier,out sk) && sk.voHonId==5){
                sk.bite=mSystem.currentTimeMillis();sk.bx=x;sk.by=y;
            }
        }
        // Stable logical size for a whole animation. Never resize the source texture.
        private static readonly int[] CastSizes={224,250,282, 232,254,310, 300,264,310, 174,186,238, 220,252,284};
        internal static int FitCast(int size){
            int limit=System.Math.Min(GameCanvas.w*7/10,GameCanvas.h*9/10);
            return System.Math.Min(size,System.Math.Max(128,limit)) & ~1;
        }
        internal static void CastCell(mGraphics g,Image img,int col,int row,int cells,int x,int y,int size,bool flip){
            if(img==null || img.texture==null)return;
            int z=mGraphics.zoomLevel;
            int left=x+g.getTranslateX()-size/2,top=y+g.getTranslateY()-size/2;
            if(left>=GameCanvas.w || top>=GameCanvas.h || left+size<=0 || top+size<=0)return;
            float step=1f/cells;
            float px=0.5f/img.texture.width,py=0.5f/img.texture.height;
            float width=step-2*px;
            var uv=new UnityEngine.Rect(col*step+px+(flip?width:0f),1f-(row+1)*step+py,flip?-width:width,step-2*py);
            UnityEngine.Graphics.DrawTexture(new UnityEngine.Rect(left*z,top*z,size*z,size*z),img.texture,uv,0,0,0,0);
        }
        private static void PaintVoHonSkill(mGraphics g,Char c,long now)
        {
            for(int t=1;t<=3;t++){
                long key=(long)c.charID*4+t;
                VoHonSkillAnim sk;
                if(!activeSkills.TryGetValue(key,out sk))continue;
                long age=now-sk.startMs;
                int id=sk.voHonId;
                if(c.isDie || age<0 || age>=(id==5?(t==3?18000:15000):6000)){activeSkills.Remove(key);continue;}
                int x,y; ResolveLiveTarget(c,sk,out x,out y);
                int face=x<c.cx?2:0,dir=face==2?-1:1;
                if(id<1 || id>5)continue;
                int mainSize=FitCast(CastSizes[(id-1)*3+t-1]);
                int art=id==1 && t==3 && !sk.isCuuBao?2:t;
                if(id==1 && sk.startX<0){sk.startX=c.cx;sk.startY=c.cy-24;}
                if(id==3 && t==2 || id==4 && t==1 || id==5 && t==2){x=c.cx;y=c.cy-24;face=0;}
                if(id==1){x=sk.startX;y=sk.startY;face=0;}
                if(id==5){
                    long b=now-sk.bite;
                    bool biting=sk.bite!=0 && b>=0 && b<480;
                    int petSize=FitCast(120+12*t);
                    int sx=c.cx+dir*(petSize/2+12+16*(t-1)),sy=c.cy-petSize/5-(t-1)*16;
                    if(biting){
                        double u=b/480.0;
                        int side=sk.bx<c.cx?-1:1;
                        double a=u<.28?u/.28:(1-u)/.72;
                        sx+=(int)((sk.bx-side*(petSize/5)-sx)*a);
                        sy+=(int)((sk.by-sy)*a-18*System.Math.Sin(a*System.Math.PI));
                        CastCell(g,Pose(5,t,2+(int)(b/96)),0,0,1,sx,sy,petSize,(side<0?2:0)!=0);
                        DrawClawTriple(g,sk.bx,sk.by,42,side*.69,0xFE8B30,0xFFFFFF,(float)(1-u));
                    }else if(age>700){
                        int phase=(int)((age/145)%6);
                        int stance=phase<=3?phase:6-phase;
                        CastCell(g,Pose(5,t,1+stance),0,0,1,sx,sy,petSize,(dir<0?2:0)!=0);
                    }
                }
                int onset=id==1?750:id==2?(t==1?380:t==2?1000:3250):id==3?(t==1?1250:t==2?220:420):id==4?(t==1?0:t==2?520:350):(t==1?620:t==2?1020:1360);
                int gap=id==2&&t==2?350:id==3&&t==2?360:id==3&&t==3?520:id==4&&t==3?820:id==5&&t==2?540:id==5&&t==3?650:0;
                int count=gap==0?1:sk.waveCount;
                int wave=gap==0?0:System.Math.Max(0,System.Math.Min(count-1,((int)age-onset+gap/2)/gap));
                int impact=onset+wave*gap;
                if(id==5 && t==3 && wave==3)impact=3490;
                int d=(int)age-impact;
                int pre=wave==0?System.Math.Max(140,onset):gap/2;
                int post=wave+1==count?480:gap/2;
                if(id==4 && t<3 && d>=0 && d<5000){
                    int guard=d<350?d/90:d>=4700?6+(d-4700)/150:2+(d/125)%4;
                    CastCell(g,Pose(id,t,guard),0,0,1,x,y,mainSize,(0)!=0);continue;
                }
                if(id==4 && t<3 && d>=5000)continue;
                if(d>=post || d< -pre)continue;
                int f=d<0?4*(d+pre)/pre:4+4*d/post;
                if(id==2 && t==2 || id==3 && t==3 || id==5 && t==2){
                    int minor=FitCast(id==5?112:id==3?96:88);
                    int rays=id==2?5:id==3?9:3;
                    for(int i=0;i<rays;i++){
                        double angle=(i+wave*.35)*6.283185/rays;
                        double travel=d<0?-d/(double)pre:0;
                        int dx=(int)(System.Math.Cos(angle)*(19+mainSize*.44*travel));
                        int dy=(int)(System.Math.Sin(angle)*(13+mainSize*.30*travel));
                        if(id==5){dx=(i-1)*mainSize/3;dy=-(int)(travel*mainSize*.47);}
                        if(d<0)CastCell(g,Pose(id,art,f),0,0,1,x+dx,y+dy,minor,(dx>0?2:0)!=0);
                        else if(d<110)DrawSlashMark(g,x+dx,y+dy,26,angle,0xFFBC67,0xFFFFFF,.7f);
                    }
                }
                if(id==5 && t==1 && d<0){
                    double p=(d+pre)/(double)pre;
                    x=c.cx+(int)((x-c.cx)*p);y=c.cy-24+(int)((y-c.cy+24)*p);
                }
                if(id==3 && t==1 && d<0)y-=(int)(80.0*d*d/(pre*pre));
                if(id==2 && t==3 && d<0)y+=(int)(d*.028);
                int lift=(id==1 || (id==3 && t==1) || (id==2 && t==3))?(mainSize-128)/4:0;
                CastCell(g,Pose(id,art,f),0,0,1,x,y-lift,mainSize,(face)!=0);
                if(d>=0 && d<100 && wave==count-1)TriggerShockOnce(c,sk,1,2);
            }
        }

        private static void PaintAbsorbCeremony(mGraphics g, Char c, long now)
        {
            AbsorbAnim anim;
            if (!activeAbsorbs.TryGetValue(c.charID, out anim)) return;
            long elapsed = now - anim.startMs;
            long totalMs = anim.success ? 4000L : 5900L;
            if (elapsed > totalMs)
            {
                activeAbsorbs.Remove(c.charID);
                return;
            }

            EnsureVh1ArtLoaded();
            EnsureVh3ArtLoaded();
            int col = (anim.tier >= 1 && anim.tier <= 6) ? TIER_COLORS[anim.tier] : 0xF59E0B;
            int cx = c.cx;
            int cy = c.cy;
            int tick = (int)(elapsed / 45L);

            if (elapsed < 2400L)
            {
                // Bo han o vuong: dung anh vong ho the pha le nhip dap + tia linh luc hoi tu
                if (vh1ShieldImg != null)
                {
                    int pulse = (int)(System.Math.Sin(elapsed * 0.012) * 8.0);
                    int shSize = 92 + pulse;
                    DrawCentered(g,Pose(1,2,(int)((elapsed/115)%8)),cx,cy-28,110,110,0);
                }
                for (int k = 0; k < 4; k++)
                {
                    double ang = elapsed * 0.008 + k * 1.5708;
                    int sx = cx + (int)(System.Math.Cos(ang) * 42.0);
                    int sy = cy - 30 + (int)(System.Math.Sin(ang) * 28.0);
                    DrawJaggedBolt(g, sx, sy, cx, cy - 26, tick + k * 13, col, 0xFFFFFF, 1);
                }
                mFont.tahoma_7b_yellow.drawString(g, NatsText.Get("hh.notice.1") + (anim.slotIdx + 1) + "...", cx, cy - 78, mFont.CENTER);
            }
            else if (anim.success)
            {
                // Bo han o vuong: dung cot thanh quang + vong no Quang Hoa ve tay!
                long e2 = elapsed - 2400L;
                double pT = System.Math.Min(1.0, (double)e2 / 1400.0);
                if (vh1PillarImg != null && e2 < 1400L)
                {
                    DrawCentered(g, vh1PillarImg, cx, cy - 120, 145, 280, 0);
                }
                if (vh1BurstImg != null && e2 < 1200L)
                {
                    int bSize = 80 + (int)(pT * 190.0);
                    DrawCentered(g,Pose(1,3,(int)((elapsed-2400)/200)),cx,cy-26,136,136,0);
                }
                mFont.tahoma_7b_yellow.drawString(g, NatsText.Get("hh.notice.2"), cx, cy - 86 - (int)(e2 * 0.01), mFont.CENTER);
            }
            else
            {
                long e2 = elapsed - 2400L;
                if (e2 < 3000L)
                {
                    int strikeIdx = (int)(e2 / 300L);
                    long inStrike = e2 % 300L;
                    if (inStrike < 200L)
                    {
                        int skyY = cy - 260;
                        int offX = (int)(System.Math.Sin(strikeIdx * 2.3) * 14.0);
                        DrawJaggedBolt(g, cx + offX, skyY, cx, cy - 6, strikeIdx * 31 + tick, 0xDC2626, 0xFFFFFF, 3);
                        DrawJaggedBolt(g, cx - offX, skyY + 15, cx, cy - 12, strikeIdx * 17 + tick, 0x9333EA, 0xE0F2FE, 2);
                        if (vh3S3BurstImg != null)
                        {
                            int fSize = 84;
                            DrawCentered(g,Pose(3,3,(int)(inStrike/25)),cx,cy-16,fSize,fSize,0);
                        }
                    }
                    mFont.tahoma_7_red.drawString(g, NatsText.Get("hh.notice.3") + (strikeIdx + 1) + "/10)", cx, cy - 78, mFont.CENTER);
                }
                else
                {
                    mFont.tahoma_7_red.drawString(g, NatsText.Get("hh.notice.4"), cx, cy - 76, mFont.CENTER);
                }
            }
        }

        public static void PaintCharVoHon(mGraphics g, Char c)
        {
            if (c == null) return;
            long now = mSystem.currentTimeMillis();

            VoHonState st;
            int vhId = 0;
            if (charVoHones.TryGetValue(c.charID, out st))
            {
                vhId = st.voHonId;
            }
            else if (Char.myCharz() != null && c.charID == Char.myCharz().charID && ZeusVoHonScr.myVoHonId > 0)
            {
                vhId = ZeusVoHonScr.myVoHonId;
            }
            if (vhId >= 1 && vhId <= 5)
            {
                Image img = GetVoHonImg(vhId);
                if (img != null)
                {
                    int bob = (int)(System.Math.Sin(now * 0.0042 + (c.charID & 7)) * 4.5);
                    int dir = (c.cdir == 0) ? 1 : c.cdir;
                    int size = 38;
                    int centerX = c.cx + dir * 34;
                    int centerY = c.cy - 48 + bob;
                    DrawCentered(g, img, centerX, centerY, size, size, 0);
                }
            }

            PaintVoHonSkill(g, c, now);
            PaintAbsorbCeremony(g, c, now);
        }
        internal static void SetUiSizes(System.Collections.Generic.Dictionary<string,string> cfg){
            int value; string raw;
            if(cfg.TryGetValue("size.vh.1.1",out raw) && int.TryParse(raw,out value) && value>=48 && value<=600)CastSizes[0]=value;
            if(cfg.TryGetValue("size.vh.1.2",out raw) && int.TryParse(raw,out value) && value>=48 && value<=600)CastSizes[1]=value;
            if(cfg.TryGetValue("size.vh.1.3",out raw) && int.TryParse(raw,out value) && value>=48 && value<=600)CastSizes[2]=value;
            if(cfg.TryGetValue("size.vh.2.1",out raw) && int.TryParse(raw,out value) && value>=48 && value<=600)CastSizes[3]=value;
            if(cfg.TryGetValue("size.vh.2.2",out raw) && int.TryParse(raw,out value) && value>=48 && value<=600)CastSizes[4]=value;
            if(cfg.TryGetValue("size.vh.2.3",out raw) && int.TryParse(raw,out value) && value>=48 && value<=600)CastSizes[5]=value;
            if(cfg.TryGetValue("size.vh.3.1",out raw) && int.TryParse(raw,out value) && value>=48 && value<=600)CastSizes[6]=value;
            if(cfg.TryGetValue("size.vh.3.2",out raw) && int.TryParse(raw,out value) && value>=48 && value<=600)CastSizes[7]=value;
            if(cfg.TryGetValue("size.vh.3.3",out raw) && int.TryParse(raw,out value) && value>=48 && value<=600)CastSizes[8]=value;
            if(cfg.TryGetValue("size.vh.4.1",out raw) && int.TryParse(raw,out value) && value>=48 && value<=600)CastSizes[9]=value;
            if(cfg.TryGetValue("size.vh.4.2",out raw) && int.TryParse(raw,out value) && value>=48 && value<=600)CastSizes[10]=value;
            if(cfg.TryGetValue("size.vh.4.3",out raw) && int.TryParse(raw,out value) && value>=48 && value<=600)CastSizes[11]=value;
            if(cfg.TryGetValue("size.vh.5.1",out raw) && int.TryParse(raw,out value) && value>=48 && value<=600)CastSizes[12]=value;
            if(cfg.TryGetValue("size.vh.5.2",out raw) && int.TryParse(raw,out value) && value>=48 && value<=600)CastSizes[13]=value;
            if(cfg.TryGetValue("size.vh.5.3",out raw) && int.TryParse(raw,out value) && value>=48 && value<=600)CastSizes[14]=value;
        }
    }
}

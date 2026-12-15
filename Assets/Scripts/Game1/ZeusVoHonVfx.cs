using System;
using System.Collections.Generic;

namespace Game1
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
            public int lastShockPhase;
            public long startMs;
        }

        private static readonly Dictionary<int, VoHonState> charVoHones = new Dictionary<int, VoHonState>();
        private static readonly Dictionary<int, AbsorbAnim> activeAbsorbs = new Dictionary<int, AbsorbAnim>();
        private static readonly Dictionary<int, VoHonSkillAnim> activeSkills = new Dictionary<int, VoHonSkillAnim>();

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
                ZeusSkillBannerVfx.SpawnVoHonTitle(charId, vhId, anim.evoTier, isCuuBao, tx, ty);
                activeSkills[charId] = anim;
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
            if (me != null && (me.charID == c.charID || System.Math.Abs(me.cx - c.cx) < 420))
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

                // Neu muc tieu cu da chet hoac chua co -> tu khoa muc tieu song gan nhat trong 380px
                int bestDist = 540;
                bool found = false;
                int bx = 0, by = 0;
                if (GameScr.vCharInMap != null)
                {
                    for (int i = 0; i < GameScr.vCharInMap.size(); i++)
                    {
                        Char ch = (Char)GameScr.vCharInMap.elementAt(i);
                        if (ch == null || ch.charID == c.charID || ch.isDie || ch.cHP <= 0) continue;
                        if (ch.charID < 0 && ch.clanID == -100) continue; // bo qua pet mini
                        bool isBossOrEnemy = (ch.cTypePk == 5 || ch.cTypePk == 3);
                        if (!isBossOrEnemy) continue;
                        int dx = ch.cx - c.cx;
                        int dy = ch.cy - c.cy;
                        int d = (int)System.Math.Sqrt(dx * dx + dy * dy);
                        if (d < bestDist)
                        {
                            bestDist = d;
                            bx = ch.cx;
                            by = ch.cy - 26;
                            sk.targetType = 2;
                            sk.targetId = ch.charID;
                            found = true;
                        }
                    }
                }
                if (!found && GameScr.vMob != null)
                {
                    for (int i = 0; i < GameScr.vMob.size(); i++)
                    {
                        Mob m = (Mob)GameScr.vMob.elementAt(i);
                        if (m == null || m.isDie || m.status == 0 || m.status == 1 || m.hp <= 0) continue;
                        int dx = m.x - c.cx;
                        int dy = m.y - c.cy;
                        int d = (int)System.Math.Sqrt(dx * dx + dy * dy);
                        if (d < bestDist)
                        {
                            bestDist = d;
                            bx = m.x;
                            by = m.y - 20;
                            sk.targetType = 1;
                            sk.targetId = m.mobId;
                            found = true;
                        }
                    }
                }
                if (found)
                {
                    outX = bx;
                    outY = by;
                    sk.tx = bx;
                    sk.ty = by;
                    return true;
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

        private static void PaintVoHonSkill(mGraphics g, Char c, long now)
        {
            VoHonSkillAnim sk;
            if (!activeSkills.TryGetValue(c.charID, out sk)) return;
            long elapsed = now - sk.startMs;

            int vhId = sk.voHonId;
            if (vhId < 1 || vhId > 5) return;

            if (sk.startX < 0)
            {
                sk.startX = c.cx;
                sk.startY = c.cy - 24;
            }

            int cx = c.cx;
            int cy = c.cy;
            int charDir = (c.cdir == 0) ? 1 : c.cdir;
            int tick = (int)(elapsed / 40L);

            int targetX, targetY;
            bool hasLiveEnemy = ResolveLiveTarget(c, sk, out targetX, out targetY);

            // =========================================================================
            // 1. THAT BAO / CUU BAO LUU LY THAP (V16 - 100% ANH VE SPRITE, KHONG VFX CODE):
            //    - Bac 1: That Bao Luu Ly Thap (7 tang ngoc luc bao + vang kim)
            //    - Bac 2: That Bao Quang Hoa (7 tang pha le cau vong + 7 bao chau)
            //    - Bac 3: Cuu Bao Luu Ly Thap (9 tang toi thuong vang tim + 9 bao chau)
            // =========================================================================
            if (vhId == 1)
            {
                long totalDur = 12000L; // Khien Ho The 12 giay khop server
                if (elapsed > totalDur) { activeSkills.Remove(c.charID); return; }

                EnsureVh1ArtLoaded();
                bool isCuu = (sk.evoTier == 3 || sk.isCuuBao);

                // Pha 1 (0..4.8s - gap doi thoi gian hien thi Thap & Quang Hoa):
                // Cot thanh quang nhip dap + Thap 7/9 tang lo lung + 2 dot song Quang Hoa + Hao quang xoay!
                if (elapsed < 4800L)
                {
                    if (vh1PillarImg != null && elapsed < 4200L)
                    {
                        double pGrow = (elapsed < 550L)
                            ? ((double)elapsed / 550.0)
                            : ((elapsed > 3600L) ? System.Math.Max(0.15, 1.0 - (double)(elapsed - 3600L) / 600.0) : 1.0);
                        int pPulse = (int)(System.Math.Sin(elapsed * 0.008) * 10.0);
                        int pw = (int)((isCuu ? 192 : 162) * pGrow) + pPulse;
                        int ph = (int)(330 * pGrow);
                        DrawCentered(g, vh1PillarImg, cx, cy - 134, pw, ph, 0);
                    }

                    // Dot 1: Song xung kich Quang Hoa bung rong tai moc 700..2100ms (khop server AoE 750ms)
                    if (elapsed >= 700L && elapsed < 2100L)
                    {
                        TriggerShockOnce(c, sk, 1, isCuu ? 12 : 9);
                        if (vh1BurstImg != null)
                        {
                            double t = (double)(elapsed - 700L) / 1400.0;
                            int bSize = 95 + (int)(t * (isCuu ? 285.0 : 240.0));
                            DrawCentered(g, vh1BurstImg, cx, cy - 26, bSize, bSize, 0);
                        }
                    }

                    // Dot 2 (chem them hieu ung trong thoi gian tang gap doi): Quang Hoa Hoi Am (2200..3900ms)!
                    if (elapsed >= 2200L && elapsed < 3900L)
                    {
                        TriggerShockOnce(c, sk, 2, isCuu ? 10 : 7);
                        if (vh1BurstImg != null)
                        {
                            double t2 = (double)(elapsed - 2200L) / 1700.0;
                            int bSize2 = 110 + (int)(t2 * (isCuu ? 320.0 : 270.0));
                            DrawCentered(g, vh1BurstImg, cx, cy - 30, bSize2, bSize2, 2);
                        }
                    }

                    // Vong hao quang pha le bay xoay quanh thap (1100..4600ms)
                    if (vh1ShieldImg != null && elapsed >= 1100L && elapsed < 4600L)
                    {
                        double orbA = elapsed * 0.0055;
                        for (int k = 0; k < 2; k++)
                        {
                            double a = orbA + k * 3.1415926;
                            int ox = cx + (int)(System.Math.Cos(a) * (isCuu ? 84.0 : 72.0));
                            int oy = cy - 92 + (int)(System.Math.Sin(a) * 28.0);
                            DrawCentered(g, vh1ShieldImg, ox, oy, 54, 54, 0);
                        }
                    }

                    Image pagodaImg = isCuu ? vh1T3CuuBaoImg : ((sk.evoTier == 2) ? vh1T2PagodaImg : vh1T1PagodaImg);
                    if (pagodaImg == null)
                    {
                        int f = System.Math.Min(7, (int)(elapsed * 8L / 4800L));
                        pagodaImg = GetTierFrame(vh1Frames, vh1Loaded, "vh1", sk.evoTier, f);
                    }

                    int rise = (elapsed < 700L) ? (int)((1.0 - (double)elapsed / 700.0) * 48.0) : 0;
                    int floatBob = (int)(System.Math.Sin(elapsed * 0.005) * 6.0);
                    int pw2 = isCuu ? 176 : ((sk.evoTier == 2) ? 160 : 148);
                    int ph2 = isCuu ? 264 : ((sk.evoTier == 2) ? 240 : 222);
                    int pCenterY = cy - ph2 / 2 + 12 + rise + floatBob;
                    DrawCentered(g, pagodaImg, cx, pCenterY, pw2, ph2, 0);

                    string label = isCuu ? "CỬU BẢO LƯU LY THÁP — CỬU BẢO QUANG HOA!" : ((sk.evoTier == 2) ? "THẤT BẢO QUANG HOA!" : "THẤT BẢO LƯU LY THÁP!");
                    mFont.tahoma_7b_yellow.drawString(g, label, cx, pCenterY - ph2 / 2 - 10, mFont.CENTER);
                }

                // Pha 2 (suot 12s): Khien Ho The Luu Ly bang anh sprite pha le boc quanh nhan vat
                if (vh1ShieldImg != null)
                {
                    int pulse = (int)(System.Math.Sin(elapsed * 0.006) * 4.0);
                    int shSize = (isCuu ? 98 : 88) + pulse;
                    DrawCentered(g, vh1ShieldImg, cx, cy - 30, shSize, shSize, 0);
                }

                if (elapsed >= 4800L)
                {
                    int rem = System.Math.Max(1, (int)((totalDur - elapsed + 999L) / 1000L));
                    string sTxt = isCuu ? ("CỬU BẢO HỘ THỂ " + rem + "s") : ("HỘ THỂ " + rem + "s");
                    mFont.tahoma_7_green.drawString(g, sTxt, cx, cy - 84, mFont.CENTER);
                }
                return;
            }

            // =========================================================================
            // 2. VO TINH KIEM (V19 - GAP DOI THOI GIAN + CHEM THEM HIEU UNG ANH VE):
            //    - Bac 1: Vo Tinh Nhat Tram (~3.2s: 3 lop tan anh + hoi kiem + tia no kep)
            //    - Bac 2: Van Kiem Quy Tong (~5.1s: 50 kiem bay xoay tran -> lao co tan anh -> no hoi tu)
            //    - Bac 3: Hon Kiem Tram (5.3s: 24 kiem hoi tu -> 6 kiem xoay quanh Dai Kiem -> bo dat + du chan 8 huong)
            // =========================================================================
            if (vhId == 2)
            {
                EnsureVh2ArtLoaded();
                int faceDir = (hasLiveEnemy || sk.tx >= 0) ? ((targetX >= cx) ? 1 : -1) : charDir;
                int faceTrans = (faceDir < 0) ? 2 : 0;

                if (sk.evoTier == 1)
                {
                    // BAC 1: VO TINH NHAT TRAM — Gap doi thoi gian + 3 lop tan anh + kiem khi hoi anh!
                    int[] exs = new int[5];
                    int[] eys = new int[5];
                    int cnt = CollectNearestEnemies(c, 5, 540, exs, eys);
                    if (cnt == 0)
                    {
                        cnt = 1;
                        exs[0] = (sk.tx >= 0) ? sk.tx : (cx + faceDir * 240);
                        eys[0] = (sk.ty >= 0) ? sk.ty : (cy - 24);
                    }

                    long slashStart = 420L;
                    long segDur = 380L;
                    long totalDur = slashStart + cnt * segDur + 900L;
                    if (elapsed > totalDur) { activeSkills.Remove(c.charID); return; }

                    // Pha vung kiem ngang tai nhan vat (0..720ms)
                    if (elapsed < 720L)
                    {
                        int sf = (elapsed < 220L) ? 2 : ((elapsed < 480L) ? 3 : 4);
                        Image swFr = GetTierFrame(vh2Frames, vh2Loaded, "vh2", 1, sf);
                        DrawCentered(g, swFr, cx + faceDir * 24, cy - 34, 164, 164, faceTrans);
                        if (elapsed >= 200L && vh2S1HitImg != null)
                        {
                            double sp = (double)(elapsed - 200L) / 520.0;
                            int fSz = 56 + (int)(sp * 64.0);
                            DrawCentered(g, vh2S1HitImg, cx + faceDir * 36, cy - 34, fSz, fSz, faceTrans);
                        }
                    }

                    // Vet kiem ve tay bay luot qua tung ke dich voi 3 lop tan anh + 1 thanh linh kiem bay kem
                    if (elapsed >= slashStart)
                    {
                        long flyEl = elapsed - slashStart;
                        Image slashImg = (vh2S1SlashImg != null) ? vh2S1SlashImg : GetSwordQiImg(1);

                        for (int i = 0; i < cnt; i++)
                        {
                            long s0 = i * segDur;
                            long s1 = s0 + segDur;
                            int px0 = (i == 0) ? (cx + faceDir * 28) : exs[i - 1];
                            int py0 = (i == 0) ? (cy - 28) : eys[i - 1];
                            int px1 = exs[i];
                            int py1 = eys[i];

                            if (flyEl >= s0 && flyEl <= s1)
                            {
                                double t = (double)(flyEl - s0) / (double)segDur;
                                int curX = px0 + (int)((px1 - px0) * t);
                                int curY = py0 + (int)((py1 - py0) * t);
                                int qTrans = (px1 < px0) ? 2 : 0;

                                // 3 lop bong duoi bang anh vet kiem
                                if (t > 0.21 && slashImg != null)
                                {
                                    double t3 = t - 0.21;
                                    DrawCentered(g, slashImg, px0 + (int)((px1 - px0) * t3), py0 + (int)((py1 - py0) * t3), 56, 46, qTrans);
                                }
                                if (t > 0.14 && slashImg != null)
                                {
                                    double t2 = t - 0.14;
                                    DrawCentered(g, slashImg, px0 + (int)((px1 - px0) * t2), py0 + (int)((py1 - py0) * t2), 76, 62, qTrans);
                                }
                                if (t > 0.07 && slashImg != null)
                                {
                                    double t1 = t - 0.07;
                                    DrawCentered(g, slashImg, px0 + (int)((px1 - px0) * t1), py0 + (int)((py1 - py0) * t1), 96, 78, qTrans);
                                }
                                if (slashImg != null)
                                {
                                    DrawCentered(g, slashImg, curX, curY, 122, 98, qTrans);
                                }
                                // Linh kiem dong hanh luot ben canh vet chem
                                Image wingSw = GetColorSwordImg(i);
                                if (wingSw != null)
                                {
                                    int wy = curY + (int)(System.Math.Sin(t * 6.283) * 18.0);
                                    DrawCentered(g, wingSw, curX, wy, 56, 56, qTrans);
                                }
                            }

                            // No tia chem kep tai moi ke dich (keo dai 620ms)
                            if (flyEl >= s1 && flyEl <= s1 + 620L)
                            {
                                TriggerShockOnce(c, sk, 10 + i, 6);
                                long hEl = flyEl - s1;
                                if (vh2S1HitImg != null)
                                {
                                    double hp = System.Math.Min(1.0, (double)hEl / 420.0);
                                    int hSize = 58 + (int)(hp * 74.0);
                                    DrawCentered(g, vh2S1HitImg, px1, py1, hSize, hSize, 0);
                                    // Du chan tia chem thu 2 chem vao (220..620ms)
                                    if (hEl >= 220L)
                                    {
                                        double hp2 = (double)(hEl - 220L) / 400.0;
                                        int hSize2 = 46 + (int)(hp2 * 82.0);
                                        DrawCentered(g, vh2S1HitImg, px1, py1, hSize2, hSize2, 2);
                                    }
                                }
                            }
                        }

                        // Hieu ung ket lieu hoi kiem o muc tieu cuoi trong pha duoi
                        long endFly = cnt * segDur;
                        if (flyEl >= endFly + 120L && flyEl <= endFly + 780L && slashImg != null)
                        {
                            double ep = (double)(flyEl - endFly - 120L) / 660.0;
                            int fx = exs[cnt - 1];
                            int fy = eys[cnt - 1];
                            int sz = 92 + (int)(ep * 68.0);
                            DrawCentered(g, slashImg, fx, fy, sz, (int)(sz * 0.8), 2);
                        }
                    }

                    mFont.tahoma_7b_yellow.drawString(g, "VÔ TÌNH NHẤT TRẢM!", cx, cy - 102, mFont.CENTER);
                    return;
                }
                else if (sk.evoTier == 2)
                {
                    // BAC 2: VAN KIEM QUY TONG — Gap doi thoi gian (~5.1s)!
                    // 50 thanh kiem 6 mau xoay tran tren khong -> lao xuong co tan anh -> no lien hoan + du chan hoi tu!
                    int totalSwords = 50;
                    int waves = 10;
                    int perWave = 5;
                    long waveGap = 350L;
                    long hoverDur = 520L;
                    long flightDur = 480L;
                    long totalDur = (waves - 1) * waveGap + hoverDur + flightDur + 950L;
                    if (elapsed > totalDur) { activeSkills.Remove(c.charID); return; }

                    for (int w = 0; w < waves; w++)
                    {
                        long wSpawn = w * waveGap;
                        if (elapsed < wSpawn) break;

                        if (elapsed >= wSpawn + hoverDur + flightDur - 30L && elapsed <= wSpawn + hoverDur + flightDur + 160L)
                        {
                            TriggerShockOnce(c, sk, 20 + w, 5);
                        }

                        for (int k = 0; k < perWave; k++)
                        {
                            int idx = w * perWave + k;
                            if (idx >= totalSwords) break;

                            long sStart = wSpawn + k * 46L;
                            long sEl = elapsed - sStart;
                            if (sEl < 0L) continue;

                            // 4 phuong 8 huong (360 do), ban kinh 175..305px quanh muc tieu song
                            double baseAng = idx * 2.399963 + w * 0.27;
                            int rad = 175 + ((idx * 37) % 130);

                            // Do to nho (46px..96px) va 6 kieu/mau kiem khac nhau
                            int swSize = 46 + ((idx * 19) % 50);
                            int colIdx = idx % 6;
                            Image swImg = GetColorSwordImg(colIdx);

                            if (sEl < hoverDur)
                            {
                                // Pha 1 (520ms): Kiem hien hinh va XOAY TRAN khoanh vung khoa muc tieu!
                                double p = (double)sEl / (double)hoverDur;
                                double orbAng = baseAng + p * 0.55;
                                int curRad = (int)(rad * (1.08 - 0.14 * p));
                                int pullX = targetX + (int)(System.Math.Cos(orbAng) * curRad);
                                int pullY = targetY + (int)(System.Math.Sin(orbAng) * (curRad * 0.72)) - 22;
                                int curSize = (int)(swSize * (0.42 + 0.58 * p));
                                int sTrans = (targetX < pullX) ? 2 : 0;
                                if (swImg != null)
                                {
                                    DrawCentered(g, swImg, pullX, pullY, curSize, curSize, sTrans);
                                }
                            }
                            else if (sEl <= hoverDur + flightDur)
                            {
                                // Pha 2 (480ms): Lao vut ve muc tieu kem bong tan anh phia sau!
                                double launchAng = baseAng + 0.55;
                                int launchRad = (int)(rad * 0.94);
                                int sx = targetX + (int)(System.Math.Cos(launchAng) * launchRad);
                                int sy = targetY + (int)(System.Math.Sin(launchAng) * (launchRad * 0.72)) - 22;

                                double t = (double)(sEl - hoverDur) / (double)flightDur;
                                double ease = t * t * (3.0 - 2.0 * t);
                                int px = sx + (int)((targetX - sx) * ease);
                                int py = sy + (int)((targetY - sy) * ease);
                                int sTrans = (targetX < sx) ? 2 : 0;

                                if (swImg != null)
                                {
                                    if (t > 0.14)
                                    {
                                        double tPrev = t - 0.14;
                                        double ePrev = tPrev * tPrev * (3.0 - 2.0 * tPrev);
                                        int ax = sx + (int)((targetX - sx) * ePrev);
                                        int ay = sy + (int)((targetY - sy) * ePrev);
                                        DrawCentered(g, swImg, ax, ay, (int)(swSize * 0.72), (int)(swSize * 0.72), sTrans);
                                    }
                                    DrawCentered(g, swImg, px, py, swSize, swSize, sTrans);
                                }
                            }
                            else if (sEl <= hoverDur + flightDur + 420L)
                            {
                                // Pha 3 (420ms): Tia chem no lien hoan quanh muc tieu!
                                if (vh2S1HitImg != null)
                                {
                                    double hp = (double)(sEl - hoverDur - flightDur) / 420.0;
                                    int hSize = 40 + (int)(hp * 48.0);
                                    int ox = (int)(System.Math.Sin(idx * 2.1) * 20.0);
                                    int oy = (int)(System.Math.Cos(idx * 1.7) * 16.0);
                                    DrawCentered(g, vh2S1HitImg, targetX + ox, targetY + oy, hSize, hSize, (idx % 2 == 0) ? 0 : 2);
                                }
                            }
                        }
                    }

                    // Hieu ung ket tran kiem khi bung no o dot cuoi
                    long finaleStart = (waves - 1) * waveGap + hoverDur + flightDur;
                    if (elapsed >= finaleStart && elapsed <= totalDur && vh2S3ImpactImg != null)
                    {
                        double fp = (double)(elapsed - finaleStart) / (double)(totalDur - finaleStart);
                        int fSz = 125 + (int)(fp * 115.0);
                        DrawCentered(g, vh2S3ImpactImg, targetX, targetY - 24, fSz, fSz, 0);
                    }

                    mFont.tahoma_7b_yellow.drawString(g, "VẠN KIẾM QUY TÔNG (50 KIẾM)!", cx, cy - 106, mFont.CENTER);
                    return;
                }
                else
                {
                    // BAC 3: HON KIEM TRAM — Gap doi thoi gian (5.3s)!
                    // 24 Hon Kiem hoi tu -> Dai Hon Kiem + 6 kiem xoay ho ve -> Bo thang xuong -> No vo dat + Du chan 8 huong!
                    long totalDur = 5300L;
                    if (elapsed > totalDur) { activeSkills.Remove(c.charID); return; }

                    int convX = targetX;
                    int convY = targetY - 210;
                    Image giantSw = (vh2S3GiantImg != null) ? vh2S3GiantImg : GetTierFrame(vh2Frames, vh2Loaded, "vh2", 3, 2);
                    Image impactImg = (vh2S3ImpactImg != null) ? vh2S3ImpactImg : GetTierFrame(vh2Frames, vh2Loaded, "vh2", 3, 4);

                    // Pha 1 (0..1850ms): 24 thanh Hon Kiem bay xoan tu 4 phuong 8 huong ve diem hoi tu
                    if (elapsed < 1850L)
                    {
                        double p = (double)elapsed / 1850.0;
                        double ease = p * p;

                        for (int i = 0; i < 24; i++)
                        {
                            double baseAng = (i % 8) * 0.785398 + (i / 8) * 0.22;
                            double ang = baseAng + p * 1.45;
                            int startRad = 245 + (i / 8) * 50 + ((i * 17) % 30);
                            double curRad = startRad * (1.0 - ease);

                            int sx = convX + (int)(System.Math.Cos(ang) * curRad);
                            int sy = convY + (int)(System.Math.Sin(ang) * (curRad * 0.72));
                            int swSize = 44 + ((i * 13) % 36);
                            int sTrans = (convX < sx) ? 2 : 0;

                            Image swImg = GetColorSwordImg(i % 6);
                            if (swImg != null)
                            {
                                DrawCentered(g, swImg, sx, sy, swSize, swSize, sTrans);
                            }
                        }

                        if (elapsed >= 1100L && vh2S1HitImg != null)
                        {
                            double cp = (double)(elapsed - 1100L) / 750.0;
                            int cSize = 54 + (int)(cp * 112.0);
                            DrawCentered(g, vh2S1HitImg, convX, convY, cSize, cSize, 0);
                        }
                    }

                    // Pha 2 (1700..2950ms): Ghep Dai Hon Kiem + 6 linh kiem xoay tron tụ linh quanh than kiem!
                    if (elapsed >= 1700L && elapsed < 2950L)
                    {
                        if (elapsed < 2100L)
                        {
                            TriggerShockOnce(c, sk, 30, 8);
                            if (vh2S1HitImg != null)
                            {
                                double fp = (double)(elapsed - 1700L) / 400.0;
                                int fSize = 115 + (int)(fp * 90.0);
                                DrawCentered(g, vh2S1HitImg, convX, convY, fSize, fSize, 0);
                            }
                        }

                        double growT = System.Math.Min(1.0, (double)(elapsed - 1700L) / 720.0);
                        int gw = 88 + (int)(growT * 140.0);
                        int gh = 132 + (int)(growT * 210.0);
                        int tremorX = (elapsed >= 2350L) ? (int)(System.Math.Sin(elapsed * 0.09) * 5.0) : 0;
                        DrawCentered(g, giantSw, convX + tremorX, convY, gw, gh, 0);

                        // 6 linh kiem bay xoay quanh Dai Hon Kiem khi dang nap nang luong
                        double orbit = elapsed * 0.011;
                        for (int k = 0; k < 6; k++)
                        {
                            double a = orbit + k * 1.0472;
                            int ox = convX + (int)(System.Math.Cos(a) * 98.0);
                            int oy = convY + (int)(System.Math.Sin(a) * 42.0);
                            Image orbSw = GetColorSwordImg(k);
                            if (orbSw != null)
                            {
                                DrawCentered(g, orbSw, ox, oy, 52, 52, (System.Math.Sin(a) >= 0) ? 2 : 0);
                            }
                        }
                    }

                    // Pha 3 (2950..5300ms): BO THANG XUONG + NO VO DAT + DU CHAN KIEM KHI 8 HUONG!
                    if (elapsed >= 2950L)
                    {
                        if (elapsed < 3250L)
                        {
                            double dropT = (double)(elapsed - 2950L) / 300.0;
                            double ease = dropT * dropT;
                            int curY = convY + (int)((targetY - 78 - convY) * ease);
                            if (dropT > 0.25)
                            {
                                double prevE = (dropT - 0.25) * (dropT - 0.25);
                                int prevY = convY + (int)((targetY - 78 - convY) * prevE);
                                DrawCentered(g, giantSw, targetX, prevY, 190, 285, 0);
                            }
                            DrawCentered(g, giantSw, targetX, curY, 228, 342, 0);
                        }
                        else
                        {
                            TriggerShockOnce(c, sk, 31, 20);
                            long post = elapsed - 3250L;
                            float fade = System.Math.Max(0f, 1.0f - (float)post / 2050f);
                            int shakeX = (post < 680L) ? (int)(System.Math.Sin(post * 0.14) * 9.0 * fade) : 0;
                            int shakeY = (post < 680L) ? (int)(System.Math.Cos(post * 0.16) * 6.0 * fade) : 0;

                            if (post < 1550L)
                            {
                                DrawCentered(g, giantSw, targetX + shakeX, targetY - 78 + shakeY, 228, 342, 0);
                            }
                            if (post < 1400L)
                            {
                                double bp = (double)post / 1400.0;
                                int bSize = 195 + (int)(bp * 155.0);
                                DrawCentered(g, impactImg, targetX, targetY - 48, bSize, bSize, 0);
                            }
                            // Du chan thu 2 (650..1950ms sau khi cham dat): Song no phu + 6 tia kiem khi vang ra xung quanh!
                            if (post >= 650L && post < 1950L)
                            {
                                TriggerShockOnce(c, sk, 32, 12);
                                double sp = (double)(post - 650L) / 1300.0;
                                if (vh2S1HitImg != null)
                                {
                                    int sSize = 140 + (int)(sp * 145.0);
                                    DrawCentered(g, vh2S1HitImg, targetX, targetY - 32, sSize, sSize, 2);
                                }
                                if (vh2S1SlashImg != null)
                                {
                                    for (int k = 0; k < 6; k++)
                                    {
                                        double a = k * 1.0472 + 0.3;
                                        int rx = targetX + (int)(System.Math.Cos(a) * (45.0 + sp * 145.0));
                                        int ry = targetY - 26 + (int)(System.Math.Sin(a) * (24.0 + sp * 75.0));
                                        DrawCentered(g, vh2S1SlashImg, rx, ry, 76, 62, (System.Math.Cos(a) < 0) ? 2 : 0);
                                    }
                                }
                            }
                        }
                    }

                    mFont.tahoma_7_red.drawString(g, "HỒN KIẾM TRẢM!", targetX, targetY - 168, mFont.CENTER);
                    return;
                }
            }

            // =========================================================================
            // 3. HAO THIEN CHUY (V19 - GAP DOI THOI GIAN + CHEM THEM HIEU UNG ANH VE):
            //    - Bac 1: Dai Tu Di Chuy (3.9s: Tu set tren troi -> Giang co tan anh -> Bua cam dat + 2 dot sam no)
            //    - Bac 2: Hao Thien Cuu Tuyet (4.2s: Loc kep nguoc chieu + 4 bua huyen ao + no lien hoan + ket lieu)
            //    - Bac 3: Loan Phi Phong Chuy 81 duong chuy (6.58s: Vung chuy kem tan anh -> Bao 81 bua -> Cot set + 2 du chan)
            // =========================================================================
            if (vhId == 3)
            {
                EnsureVh3ArtLoaded();
                Image giantHammer = (vh3S1HammerImg != null) ? vh3S1HammerImg : GetTierFrame(vh3Frames, vh3Loaded, "vh3", 1, 3);
                Image craterImg   = (vh3S1CraterImg != null) ? vh3S1CraterImg : GetTierFrame(vh3Frames, vh3Loaded, "vh3", 1, 5);
                Image whirlImg    = (vh3S2WhirlImg  != null) ? vh3S2WhirlImg  : GetTierFrame(vh3Frames, vh3Loaded, "vh3", 2, 3);
                Image phantomImg  = (vh3S3PhantomImg != null) ? vh3S3PhantomImg : GetTierFrame(vh3Frames, vh3Loaded, "vh3", 3, 3);
                Image burstImg    = (vh3S3BurstImg  != null) ? vh3S3BurstImg  : GetTierFrame(vh3Frames, vh3Loaded, "vh3", 3, 5);

                if (sk.evoTier == 1)
                {
                    // BAC 1: DAI TU DI CHUY — Gap doi thoi gian (3.9s)!
                    long dur = 3900L;
                    if (elapsed > dur) { activeSkills.Remove(c.charID); return; }

                    int groundY = targetY + 18;
                    if (elapsed < 1250L)
                    {
                        if (elapsed < 620L)
                        {
                            // Bua hien hinh, phong to va tu sam set tren khong trung
                            double gT = (double)elapsed / 620.0;
                            int hw = 86 + (int)(gT * 124.0);
                            int hh = 129 + (int)(gT * 186.0);
                            if (burstImg != null && elapsed > 180L)
                            {
                                int cSz = 80 + (int)(gT * 110.0);
                                DrawCentered(g, burstImg, targetX, groundY - 255, cSz, cSz, 0);
                            }
                            DrawCentered(g, giantHammer, targetX, groundY - 255, hw, hh, 0);
                        }
                        else
                        {
                            // Bua lao tang toc giang thang xuong kem tan anh
                            double fallT = (double)(elapsed - 620L) / 630.0;
                            double ease = fallT * fallT;
                            int curY = (groundY - 255) + (int)(ease * 176.0);
                            int hw = 210 + (int)(ease * 22.0);
                            int hh = 315 + (int)(ease * 33.0);
                            if (fallT > 0.22)
                            {
                                double pE = (fallT - 0.22) * (fallT - 0.22);
                                int prevY = (groundY - 255) + (int)(pE * 176.0);
                                DrawCentered(g, giantHammer, targetX, prevY, 180, 270, 0);
                            }
                            DrawCentered(g, giantHammer, targetX, curY, hw, hh, 0);
                        }
                    }
                    else
                    {
                        // VA CHAM TROI GIANG (1250..3900ms): Ho no nut dat + Bua cam rung tai ho + 2 dot sam no!
                        TriggerShockOnce(c, sk, 1, 16);
                        long post = elapsed - 1250L;
                        double pT = System.Math.Min(1.0, (double)post / 2200.0);
                        float fade = (float)(1.0 - pT);
                        int shakeX = (post < 750L) ? (int)(System.Math.Sin(post * 0.14) * 9.0 * fade) : 0;
                        int shakeY = (post < 750L) ? (int)(System.Math.Cos(post * 0.16) * 5.0 * fade) : 0;

                        int cSize = 190 + (int)(pT * 150.0);
                        DrawCentered(g, craterImg, targetX + shakeX, groundY - 38 + shakeY, cSize, cSize, 0);

                        // Bua khong lo cam chat trong ho no rung manh (0..1450ms sau va cham)
                        if (post < 1450L)
                        {
                            DrawCentered(g, giantHammer, targetX + shakeX, groundY - 78 + shakeY, 226, 339, 0);
                        }

                        // Dot no sam set 1 (0..700ms)
                        if (post < 700L && burstImg != null)
                        {
                            double bT = (double)post / 700.0;
                            int bSize = 160 + (int)(bT * 135.0);
                            DrawCentered(g, burstImg, targetX, groundY - 28, bSize, bSize, 0);
                        }
                        // Dot du chan sam set 2 (820..1750ms)
                        if (post >= 820L && post < 1750L && burstImg != null)
                        {
                            TriggerShockOnce(c, sk, 2, 10);
                            double bT2 = (double)(post - 820L) / 930.0;
                            int bSize2 = 135 + (int)(bT2 * 165.0);
                            DrawCentered(g, burstImg, targetX, groundY - 34, bSize2, bSize2, 2);
                        }
                    }

                    mFont.tahoma_7_red.drawString(g, "ĐẠI TU DI CHÙY!", targetX, targetY - 148, mFont.CENTER);
                    return;
                }
                else if (sk.evoTier == 2)
                {
                    // BAC 2: HAO THIEN CUU TUYET — Gap doi thoi gian (4.2s)!
                    // Con loc kep nguoc chieu + 4 hu anh bua lua quay quanh + 2 nhip sam no/vong + ket lieu bung no!
                    int spins = System.Math.Max(5, sk.waveCount);
                    long spinDur = 720L;
                    long spinTotal = spins * spinDur;
                    long totalDur = spinTotal + 600L;
                    if (elapsed > totalDur) { activeSkills.Remove(c.charID); return; }

                    int curSpin = System.Math.Min(spins, (int)(elapsed / spinDur) + 1);
                    TriggerShockOnce(c, sk, 20 + curSpin, 7);

                    double spinPhase = (double)(elapsed % spinDur) / (double)spinDur;
                    int flip = (((int)(elapsed / 120L)) % 2 == 0) ? 0 : 2;
                    int pulse = (int)(System.Math.Sin(spinPhase * 3.1415926) * 38.0);

                    // Lop loc ngoai & lop loc trong nguoc chieu ruc lua
                    int ww = 248 + pulse;
                    int wh = 142 + (pulse / 2);
                    DrawCentered(g, whirlImg, cx, cy - 36, ww, wh, flip);
                    DrawCentered(g, whirlImg, cx, cy - 42, (int)(ww * 0.76), (int)(wh * 0.76), (flip == 0) ? 2 : 0);

                    // 4 hu anh bua lua (2 vong ngoai + 2 vong trong nguoc chieu)
                    double rot = elapsed * 0.015;
                    for (int k = 0; k < 4; k++)
                    {
                        bool inner = (k >= 2);
                        double a = (inner ? -rot * 1.35 : rot) + (k % 2) * 3.1415926 + (inner ? 1.5708 : 0.0);
                        double rx = inner ? 58.0 : 98.0;
                        double ry = inner ? 22.0 : 38.0;
                        int hx = cx + (int)(System.Math.Cos(a) * rx);
                        int hy = cy - 36 + (int)(System.Math.Sin(a) * ry);
                        int hTrans = (System.Math.Sin(a) >= 0) ? 2 : 0;
                        int hSz = inner ? 82 : 102;
                        DrawCentered(g, phantomImg, hx, hy, hSz, hSz, hTrans);
                    }

                    // 2 nhip tia no sam chop trong moi vong xoay
                    if (burstImg != null)
                    {
                        if (spinPhase < 0.28)
                        {
                            int bSize = 95 + (int)((spinPhase / 0.28) * 145.0);
                            DrawCentered(g, burstImg, cx, cy - 30, bSize, bSize, 0);
                        }
                        else if (spinPhase >= 0.50 && spinPhase < 0.78)
                        {
                            int bSize = 90 + (int)(((spinPhase - 0.50) / 0.28) * 135.0);
                            DrawCentered(g, burstImg, cx, cy - 34, bSize, bSize, 2);
                        }
                    }

                    // Pha ket lieu (600ms cuoi): Ho no + tia sam bung ra khi ngung xoay!
                    if (elapsed >= spinTotal)
                    {
                        double fP = (double)(elapsed - spinTotal) / 600.0;
                        DrawCentered(g, craterImg, cx, cy - 22, 160 + (int)(fP * 95.0), 160 + (int)(fP * 95.0), 0);
                        if (burstImg != null)
                        {
                            DrawCentered(g, burstImg, cx, cy - 30, 145 + (int)(fP * 120.0), 145 + (int)(fP * 120.0), 0);
                        }
                    }

                    mFont.tahoma_7_red.drawString(g, "HẠO THIÊN CỬU TUYỆT (" + curSpin + "/" + spins + ")!", cx, cy - 114, mFont.CENTER);
                    return;
                }
                else
                {
                    // BAC 3: LOAN PHI PHONG CHUY (81 DUONG CHUY — Gap doi thoi gian 6.58s!):
                    int waves = System.Math.Max(9, sk.waveCount);
                    long waveDur = 520L;
                    long totalDur = waves * waveDur + 1900L;
                    if (elapsed > totalDur) { activeSkills.Remove(c.charID); return; }

                    Image swingImg   = (vh3S3SwingImg   != null) ? vh3S3SwingImg   : phantomImg;
                    Image barrageImg = (vh3S3BarrageImg != null) ? vh3S3BarrageImg : phantomImg;
                    Image skybeamImg = (vh3S3SkybeamImg != null) ? vh3S3SkybeamImg : craterImg;

                    long finisherStart = (long)(waves - 1) * waveDur; // 4160ms
                    int curWave = System.Math.Min(waves, (int)(elapsed / waveDur) + 1);
                    int hitsShown = System.Math.Min(81, (int)(elapsed * 81L / (finisherStart + 520L)) + 1);

                    // Dot 1..4 (0..2080ms): Vung chuy vong cung 4 tan anh + 2 bua huyen ao quay kem + 2 nhip no
                    if (elapsed < 4L * waveDur)
                    {
                        TriggerShockOnce(c, sk, 40 + curWave, 6 + curWave);
                        long inW = elapsed % waveDur;
                        double wT = (double)inW / (double)waveDur;
                        int flip = (curWave % 2 == 0) ? 2 : 0;
                        int sSize = 195 + curWave * 16 + (int)(wT * 32.0);
                        DrawCentered(g, swingImg, targetX, targetY - 26, sSize, sSize, flip);

                        // 2 bua huyen ao bay vuot theo vong cung vung chuy
                        double a = wT * 3.1415926 * ((flip == 0) ? 1.0 : -1.0);
                        int hx = targetX + (int)(System.Math.Cos(a) * 94.0);
                        int hy = targetY - 30 + (int)(System.Math.Sin(a) * 42.0);
                        DrawCentered(g, phantomImg, hx, hy, 96, 96, flip);

                        if (inW >= 180L && burstImg != null)
                        {
                            double bp = (double)(inW - 180L) / (double)(waveDur - 180L);
                            int bSize = 100 + curWave * 12 + (int)(bp * 75.0);
                            DrawCentered(g, burstImg, targetX, targetY - 10, bSize, bSize, flip);
                        }
                    }
                    // Dot 5..8 (2080..4160ms): Con bao 81 bua da huong + vong cung xen ke + tia no lien hoan!
                    else if (elapsed < finisherStart)
                    {
                        TriggerShockOnce(c, sk, 40 + curWave, 9 + (curWave - 4));
                        long inW = elapsed % waveDur;
                        double wT = (double)inW / (double)waveDur;
                        int flip = (((int)(elapsed / 160L)) % 2 == 0) ? 0 : 2;
                        int bSize = 242 + (curWave - 4) * 18 + (int)(System.Math.Sin(wT * 3.1415926) * 32.0);
                        DrawCentered(g, barrageImg, targetX, targetY - 34, bSize, bSize, flip);

                        if (wT > 0.25 && wT < 0.80)
                        {
                            DrawCentered(g, swingImg, targetX, targetY - 24, 210, 210, (flip == 0) ? 2 : 0);
                        }

                        if (inW >= 140L && burstImg != null)
                        {
                            double bp = (double)(inW - 140L) / (double)(waveDur - 140L);
                            int fSize = 120 + (int)(bp * 95.0);
                            DrawCentered(g, burstImg, targetX, targetY - 12, fSize, fSize, flip);
                        }
                    }

                    // DON KET LIEU THU 81 (4160..6580ms): Giang thang co tan anh + Cot set choc troi + Ho no + 2 du chan!
                    if (elapsed >= finisherStart)
                    {
                        long fEl = elapsed - finisherStart;
                        int groundY = targetY + 18;
                        if (fEl < 460L)
                        {
                            double dropT = (double)fEl / 460.0;
                            double ease = dropT * dropT;
                            int curY = (groundY - 280) + (int)(ease * 196.0);
                            if (dropT > 0.22)
                            {
                                double pE = (dropT - 0.22) * (dropT - 0.22);
                                DrawCentered(g, giantHammer, targetX, (groundY - 280) + (int)(pE * 196.0), 196, 294, 0);
                            }
                            DrawCentered(g, giantHammer, targetX, curY, 234, 351, 0);
                        }
                        else
                        {
                            TriggerShockOnce(c, sk, 81, 20);
                            long post = fEl - 460L;
                            double pT = System.Math.Min(1.0, (double)post / 1960.0);
                            float fade = (float)(1.0 - pT);
                            int shakeX = (post < 850L) ? (int)(System.Math.Sin(post * 0.15) * 10.0 * fade) : 0;
                            int shakeY = (post < 850L) ? (int)(System.Math.Cos(post * 0.17) * 6.0 * fade) : 0;

                            // Ho no nen dat + Cot set choc troi
                            DrawCentered(g, craterImg, targetX + shakeX, groundY - 34 + shakeY, 210 + (int)(pT * 110.0), 210 + (int)(pT * 110.0), 0);
                            int sbSize = 258 + (int)(pT * 110.0);
                            DrawCentered(g, skybeamImg, targetX + shakeX, groundY - 84 + shakeY, sbSize, sbSize, 0);

                            // Dot sam no 1 (0..780ms)
                            if (post < 780L && burstImg != null)
                            {
                                double bT = (double)post / 780.0;
                                int fSize = 190 + (int)(bT * 150.0);
                                DrawCentered(g, burstImg, targetX, groundY - 26, fSize, fSize, 0);
                            }
                            // Dot du chan sam no 2 (860..1720ms)
                            if (post >= 860L && post < 1720L && burstImg != null)
                            {
                                TriggerShockOnce(c, sk, 82, 14);
                                double bT2 = (double)(post - 860L) / 860.0;
                                int fSize2 = 165 + (int)(bT2 * 165.0);
                                DrawCentered(g, burstImg, targetX, groundY - 36, fSize2, fSize2, 2);
                            }
                        }
                    }

                    string hLabel = (hitsShown >= 81)
                        ? "LOẠN PHI PHONG CHÙY — ĐÒN THỨ 81!"
                        : ("LOẠN PHI PHONG CHÙY (" + hitsShown + "/81 CHÙY)!");
                    mFont.tahoma_7_red.drawString(g, hLabel, targetX, targetY - 160, mFont.CENTER);
                    return;
                }
            }

            // =========================================================================
            // 4. NHU COT THO NGOC (V19 - Giu bo cu + tang do song dong & gap doi Skill 3):
            // =========================================================================
            if (vhId == 4)
            {
                if (sk.evoTier == 1)
                {
                    // BAC 1: VO DICH KIM THAN — Giu chuan 5s khop server, them vong hao quang & 8 hat kim quang!
                    long dur = 5000L;
                    if (elapsed > dur) { activeSkills.Remove(c.charID); return; }

                    int f = (elapsed < 450L) ? (int)(elapsed * 3L / 450L) : (3 + (int)((elapsed / 160L) % 5L));
                    if (f > 7) f = 7;
                    Image fr = GetTierFrame(vh4Frames, vh4Loaded, "vh4", 1, f);
                    DrawCentered(g, fr, cx, cy - 34, 152, 152, 0);

                    double rot = elapsed * 0.0065;
                    int pulse = (int)(System.Math.Sin(elapsed * 0.012) * 4.0);
                    int r = 38 + pulse;
                    g.setColor(0xFACC15, 0.16f);
                    g.fillRect(cx - r + 6, cy - 28 - r + 6, (r - 6) * 2, (r - 6) * 2);
                    DrawEllipseRing(g, cx, cy - 28, r, r + 4, 0xFACC15, 0.95f, 22, rot);
                    DrawEllipseRing(g, cx, cy - 28, r - 5, r - 1, 0xFFFFFF, 0.80f, 18, -rot * 1.4);
                    DrawEllipseRing(g, cx, cy - 28, r + 7, r + 10, 0xFEF08A, 0.45f, 20, rot * 0.7);
                    DrawEllipseRing(g, cx, cy - 2, 38, 14, 0xF59E0B, 0.90f, 18, rot * 1.8);

                    for (int k = 0; k < 8; k++)
                    {
                        double ph = ((elapsed + k * 140L) % 900L) / 900.0;
                        double a = rot * 2.0 + k * 0.7854;
                        int px = cx + (int)(System.Math.Cos(a) * 32.0);
                        int py = cy - 4 - (int)(ph * 68.0);
                        g.setColor(0xFEF08A, (float)(1.0 - ph));
                        g.fillRect(px - 2, py - 2, 4, 4);
                    }

                    int rem = System.Math.Max(1, (int)((dur - elapsed + 999L) / 1000L));
                    mFont.tahoma_7b_yellow.drawString(g, "VÔ ĐỊCH KIM THÂN (MIỄN 100% ST • " + rem + "s)!", cx, cy - 114, mFont.CENTER);
                    return;
                }
                else if (sk.evoTier == 2)
                {
                    // BAC 2: NHU COT TOA — Giu chuan 5s troi cung + them nhip song khoa xich & bung no moi 0.9s!
                    long dur = 5000L;
                    if (elapsed > dur) { activeSkills.Remove(c.charID); return; }

                    double shootT = System.Math.Min(1.0, elapsed / 480.0);
                    int tipX = cx + (int)((targetX - cx) * shootT);
                    int tipY = (cy - 26) + (int)((targetY - (cy - 26)) * shootT);
                    for (int k = -1; k <= 1; k++)
                    {
                        int sy = cy - 26 + k * 10;
                        int ey = tipY + k * 12;
                        DrawJaggedBolt(g, cx, sy, tipX, ey, tick + k * 7, 0xEC4899, 0xFFFFFF, (elapsed < 1600L) ? 2 : 1);
                    }

                    if (elapsed >= 450L)
                    {
                        TriggerShockOnce(c, sk, 42, 7);
                        int f = (elapsed < 850L) ? (int)((elapsed - 450L) * 3L / 400L) : (3 + (int)((elapsed / 170L) % 5L));
                        if (f > 7) f = 7;
                        Image fr = GetTierFrame(vh4Frames, vh4Loaded, "vh4", 2, f);
                        DrawCentered(g, fr, targetX, targetY - 14, 158, 158, 0);

                        double rot = elapsed * 0.008;
                        DrawEllipseRing(g, targetX, targetY - 12, 34, 14, 0xEC4899, 0.95f, 18, rot);
                        DrawEllipseRing(g, targetX, targetY + 4, 38, 15, 0xF472B6, 0.90f, 18, -rot * 1.3);
                        DrawEllipseRing(g, targetX, targetY + 20, 32, 12, 0xFFFFFF, 0.80f, 16, rot * 1.6);

                        // Song khoa xich bung nhip moi 900ms
                        double waveP = (double)((elapsed - 450L) % 900L) / 900.0;
                        DrawEllipseRing(g, targetX, targetY + 2, 24 + (int)(waveP * 38.0), 10 + (int)(waveP * 18.0), 0xF472B6, (float)(0.85 * (1.0 - waveP)), 18, rot);

                        DrawThickBeam(g, targetX - 24, targetY - 22, targetX + 24, targetY + 18, 1, 0xEC4899, 0xFFFFFF, 0.85f);
                        DrawThickBeam(g, targetX + 24, targetY - 22, targetX - 24, targetY + 18, 1, 0xEC4899, 0xFFFFFF, 0.85f);
                    }

                    int rem = System.Math.Max(1, (int)((dur - elapsed + 999L) / 1000L));
                    mFont.tahoma_7b_yellow.drawString(g, "NHU CỐT TỎA (TRÓI CỨNG " + rem + "s)!", targetX, targetY - 104, mFont.CENTER);
                    return;
                }
                else
                {
                    // BAC 3: PHONG MA NHU HOAN — Gap doi thoi gian (3.7s) + 6 nhat cao lien hoan & song du chan!
                    long dur = 3700L;
                    if (elapsed > dur) { activeSkills.Remove(c.charID); return; }

                    int faceDir = (hasLiveEnemy || sk.tx >= 0) ? ((targetX >= sk.startX) ? 1 : -1) : charDir;
                    int trans = (faceDir < 0) ? 2 : 0;

                    if (elapsed < 1100L)
                    {
                        float dashA = (elapsed < 480L) ? 0.95f : (1.0f - (elapsed - 480L) / 620f);
                        DrawThickBeam(g, sk.startX, sk.startY, targetX, targetY, 4, 0xEC4899, 0xFFFFFF, dashA);
                        DrawThickBeam(g, sk.startX, sk.startY - 10, targetX, targetY - 10, 2, 0xA855F7, 0xFCE7F3, dashA * 0.8f);
                    }

                    int f = System.Math.Min(7, (int)(elapsed * 8L / dur));
                    Image fr = GetTierFrame(vh4Frames, vh4Loaded, "vh4", 3, f);
                    int size = (f >= 2 && f <= 6) ? 218 : 185;
                    int shakeX = (f >= 2 && f <= 6) ? (int)(System.Math.Sin(elapsed * 0.16) * 8.0) : 0;
                    DrawCentered(g, fr, targetX + shakeX, targetY - 22, size, size, trans);

                    // 6 nhat cao lien hoan chia deu suot 3.7s
                    long[] clawTimes = { 350L, 760L, 1170L, 1580L, 1990L, 2400L };
                    double[] clawAngs = { 0.62, -0.62, 0.18, -0.25, 0.78, -0.78 };
                    int clawsDone = 0;
                    for (int k = 0; k < 6; k++)
                    {
                        long cEl = elapsed - clawTimes[k];
                        if (cEl < 0L) continue;
                        clawsDone = System.Math.Min(3, (k / 2) + 1);
                        if (cEl < 700L)
                        {
                            TriggerShockOnce(c, sk, 50 + k, 8 + k);
                            float ca = 1.0f - (float)cEl / 700f;
                            DrawClawTriple(g, targetX, targetY - 4, 50 + k * 6, clawAngs[k], 0xF43F5E, 0xFFFFFF, ca);
                            DrawImpactBurst(g, targetX, targetY - 4, 44 + k * 8, 8, k * 17 + tick, 0xEC4899, 0xFEF08A, ca * 0.9f);
                            DrawEllipseRing(g, targetX, targetY - 4, 28 + (int)((1.0f - ca) * 58.0f), 14 + (int)((1.0f - ca) * 28.0f), 0xF43F5E, ca * 0.7f, 16, elapsed * 0.01);
                        }
                    }

                    string pTxt = (clawsDone > 0) ? ("PHONG MA NHU HOÀN (-" + (clawsDone * 10) + "% HP)!") : "PHONG MA NHU HOÀN!";
                    mFont.tahoma_7_red.drawString(g, pTxt, targetX, targetY - 126, mFont.CENTER);
                    return;
                }
            }

            // =========================================================================
            // 5. BACH HO / DAI LUC KIM CUONG HO (V19 - GAP DOI THOI GIAN + CHEM THEM HIEU UNG ANH VE):
            //    - Bac 1: Bach Ho Liet Quang Ba (3.3s: Tu nang luong + gam -> Chum song nhip dap + 3 vu no doc duong!)
            //    - Bac 2: Bach Ho Luu Tinh Vu (4.9s: 2 dot Su Hong -> 18 Thien Thach Ho Viem 6 dot + vu no keo dai!)
            //    - Bac 3: Thon Thien Ho Vuong Tram (5.5s: Su Hong -> 5 luot xe mong vuot -> Ham rang + 2 du chan no!)
            // =========================================================================
            if (vhId == 5)
            {
                EnsureVh5ArtLoaded();
                int faceDir = (hasLiveEnemy || sk.tx >= 0) ? ((targetX >= cx) ? 1 : -1) : charDir;
                int faceTrans = (faceDir < 0) ? 2 : 0;

                if (sk.evoTier == 1)
                {
                    // BAC 1: BACH HO LIET QUANG BA — Gap doi thoi gian (3.3s)!
                    long dur = 3300L;
                    if (elapsed > dur) { activeSkills.Remove(c.charID); return; }

                    // Pha 1 (0..820ms): Bach Ho Kim Cuong tu khi + vong gam nang luong truoc mat nhan vat
                    if (elapsed < 820L)
                    {
                        double p = System.Math.Min(1.0, (double)elapsed / 560.0);
                        if (vh5AuraImg != null)
                        {
                            int aSz = 110 + (int)(p * 65.0);
                            DrawCentered(g, vh5AuraImg, cx + faceDir * 28, cy - 38, aSz, aSz, faceTrans);
                        }
                        if (vh5RoarImg != null && elapsed >= 220L)
                        {
                            double rp = (double)(elapsed - 220L) / 600.0;
                            int rSz = 70 + (int)(rp * 130.0);
                            DrawCentered(g, vh5RoarImg, cx + faceDir * 44, cy - 38, rSz, rSz, 0);
                        }
                        if (vh5T1TigerImg != null)
                        {
                            int tw = 118 + (int)(p * 62.0);
                            int th = (tw * 3) / 4;
                            DrawCentered(g, vh5T1TigerImg, cx + faceDir * (28 + (int)(p * 28.0)), cy - 38, tw, th, faceTrans);
                        }
                    }

                    // Pha 2 (620..3300ms): BACH HO LIET QUANG BA keo dai nhip dap + 3 vu no lien hoan doc chum song!
                    if (elapsed >= 620L && vh5S1BeamImg != null)
                    {
                        TriggerShockOnce(c, sk, 51, 13);
                        long bEl = elapsed - 620L;
                        double stretch = System.Math.Min(1.0, (double)bEl / 420.0);
                        int bw = 150 + (int)(stretch * 360.0);
                        int bPulse = (int)(System.Math.Sin(bEl * 0.022) * 18.0);
                        int bh = (bEl > 2180L)
                            ? (int)(182.0 * System.Math.Max(0.2, 1.0 - (double)(bEl - 2180L) / 500.0))
                            : (182 + bPulse);
                        int bx = cx + faceDir * (44 + bw / 2);
                        int by = cy - 36;
                        DrawCentered(g, vh5S1BeamImg, bx, by, bw, bh, faceTrans);

                        // 3 vu no lien hoan doc theo chum song phao nang luong!
                        if (vh5S2ExplodeImg != null)
                        {
                            long[] expTimes = { 240L, 860L, 1480L };
                            int[] expDists = { 170, 310, 440 };
                            for (int k = 0; k < 3; k++)
                            {
                                long eEl = bEl - expTimes[k];
                                if (eEl >= 0L && eEl <= 820L)
                                {
                                    TriggerShockOnce(c, sk, 52 + k, 8);
                                    double ep = (double)eEl / 820.0;
                                    int eSize = 92 + k * 14 + (int)(ep * 98.0);
                                    int ex = (k == 2 && hasLiveEnemy) ? targetX : (cx + faceDir * expDists[k]);
                                    int ey = (k == 2 && hasLiveEnemy) ? (targetY - 12) : (cy - 32);
                                    DrawCentered(g, vh5S2ExplodeImg, ex, ey, eSize, eSize, (k % 2 == 0) ? 0 : 2);
                                }
                            }
                        }
                    }

                    mFont.tahoma_7b_yellow.drawString(g, "BẠCH HỔ LIỆT QUANG BA!", cx, cy - 110, mFont.CENTER);
                    return;
                }
                else if (sk.evoTier == 2)
                {
                    // BAC 2: BACH HO LUU TINH VU — Gap doi thoi gian (4.9s) + 18 Thien Thach Ho Viem (6 dot)!
                    long dur = 4900L;
                    if (elapsed > dur) { activeSkills.Remove(c.charID); return; }

                    // 0..1350ms: Bach Ho Liet Diem nhay cao gam 2 dot Su Hong trieu hoi mua thien thach
                    if (elapsed < 1350L)
                    {
                        TriggerShockOnce(c, sk, 52, 11);
                        double rT = (double)elapsed / 1350.0;
                        if (vh5AuraImg != null)
                        {
                            int aSz = 140 + (int)(System.Math.Sin(rT * 3.1415926) * 65.0);
                            DrawCentered(g, vh5AuraImg, cx, cy - 72, aSz, aSz, 0);
                        }
                        if (vh5RoarImg != null)
                        {
                            if (elapsed < 760L)
                            {
                                int rSize = 110 + (int)((elapsed / 760.0) * 195.0);
                                DrawCentered(g, vh5RoarImg, cx, cy - 58, rSize, rSize, 0);
                            }
                            if (elapsed >= 520L)
                            {
                                int rSize2 = 120 + (int)(((elapsed - 520L) / 830.0) * 215.0);
                                DrawCentered(g, vh5RoarImg, cx, cy - 62, rSize2, rSize2, 2);
                            }
                        }
                        if (vh5T2TigerImg != null)
                        {
                            DrawCentered(g, vh5T2TigerImg, cx, cy - 72 - (int)(rT * 34.0), 178, 134, faceTrans);
                        }
                    }

                    // 480..4900ms: 6 dot x 3 = 18 Thien Thach Ho Viem lao cheo co tan anh + no ruc lua!
                    int[] offsets = { -195, -95, 15, 120, 210, -145, -35, 75, 175, -110, 40, 150, -175, -55, 65, 190, -125, 105 };
                    for (int i = 0; i < 18; i++)
                    {
                        int wave = i / 3;
                        long mStart = 480L + wave * 540L + (i % 3) * 135L;
                        long mEl = elapsed - mStart;
                        if (mEl < 0L) continue;

                        int landX = cx + offsets[i] * faceDir;
                        int landY = cy - 8 + ((i % 3) - 1) * 14;
                        long fallDur = 540L;

                        if (mEl <= fallDur)
                        {
                            double t = (double)mEl / (double)fallDur;
                            double ease = t * t;
                            int startX = landX - faceDir * 185;
                            int startY = landY - 275;
                            int curX = startX + (int)((landX - startX) * ease);
                            int curY = startY + (int)((landY - startY) * ease);
                            int mSize = 88 + (i % 3) * 14;
                            if (vh5S2MeteorImg != null)
                            {
                                if (t > 0.16)
                                {
                                    double pE = (t - 0.16) * (t - 0.16);
                                    DrawCentered(g, vh5S2MeteorImg, startX + (int)((landX - startX) * pE), startY + (int)((landY - startY) * pE), (int)(mSize * 0.72), (int)(mSize * 0.72), faceTrans);
                                }
                                DrawCentered(g, vh5S2MeteorImg, curX, curY, mSize, mSize, faceTrans);
                            }
                        }
                        else if (mEl <= fallDur + 760L)
                        {
                            TriggerShockOnce(c, sk, 53 + wave, 8);
                            if (vh5S2ExplodeImg != null)
                            {
                                double ep = (double)(mEl - fallDur) / 760.0;
                                int eSize = 110 + (int)(ep * 105.0);
                                DrawCentered(g, vh5S2ExplodeImg, landX, landY - 24, eSize, eSize, (i % 2 == 0) ? 0 : 2);
                            }
                        }
                    }

                    mFont.tahoma_7_red.drawString(g, "BẠCH HỔ LƯU TINH VŨ (18 THIÊN THẠCH)!", cx, cy - 132, mFont.CENTER);
                    return;
                }
                else
                {
                    // BAC 3: THON THIEN HO VUONG TRAM — Gap doi thoi gian (5.5s)!
                    // Su Hong -> 5 luot xe mong vuot da huong -> Bo lao -> Ham rang Thon Thien + 2 du chan no!
                    long dur = 5500L;
                    if (elapsed > dur) { activeSkills.Remove(c.charID); return; }

                    int tx = hasLiveEnemy ? targetX : (cx + faceDir * 185);
                    int ty = hasLiveEnemy ? (targetY - 12) : (cy - 34);

                    // Pha 1 (0..1100ms): Su Hong + Hao quang trieu hoi Than Thu Bach Ho Vuong co canh
                    if (elapsed < 1100L)
                    {
                        TriggerShockOnce(c, sk, 60, 12);
                        double p = (double)elapsed / 1100.0;
                        if (vh5AuraImg != null)
                        {
                            int aSz = 165 + (int)(System.Math.Sin(p * 3.1415926) * 65.0);
                            DrawCentered(g, vh5AuraImg, cx + faceDir * 24, cy - 86, aSz, aSz, 0);
                        }
                        if (vh5RoarImg != null)
                        {
                            int rSize = 125 + (int)(p * 215.0);
                            DrawCentered(g, vh5RoarImg, cx, cy - 52, rSize, rSize, 0);
                        }
                        if (vh5T3KingImg != null)
                        {
                            DrawCentered(g, vh5T3KingImg, cx + faceDir * 24, cy - 86 - (int)(System.Math.Sin(p * 3.1415926) * 14.0), 208, 156, faceTrans);
                        }
                    }

                    // Pha 2 (1050..3150ms): 5 nhat luot cao xe ngang-cheo lien hoan xuyen qua muc tieu!
                    for (int s = 0; s < 5; s++)
                    {
                        long sStart = 1050L + s * 390L;
                        long sEl = elapsed - sStart;
                        if (sEl < 0L || sEl > 560L) continue;

                        int dir = (s % 2 == 0) ? 1 : -1;
                        if (sEl < 310L && vh5T3KingImg != null)
                        {
                            double dp = (double)sEl / 310.0;
                            int dx0 = tx - dir * 190;
                            int dx1 = tx + dir * 155;
                            int dy0 = ty - 100 + (s % 3) * 38;
                            int dy1 = ty + 20 - (s % 3) * 20;
                            int bx = dx0 + (int)((dx1 - dx0) * dp);
                            int by = dy0 + (int)((dy1 - dy0) * dp);
                            DrawCentered(g, vh5T3KingImg, bx, by, 200, 150, (dir < 0) ? 2 : 0);
                        }
                        if (sEl >= 120L && vh5ClawImg != null)
                        {
                            TriggerShockOnce(c, sk, 61 + s, 9 + s);
                            double cp = (double)(sEl - 120L) / 440.0;
                            int cSize = 132 + s * 14 + (int)(cp * 68.0);
                            DrawCentered(g, vh5ClawImg, tx, ty - 6, cSize, cSize, (s % 2 == 0) ? 0 : 2);
                        }
                    }

                    // Pha 3 (3150..5500ms): DON KET LIEU — Bo lao co tan anh -> HAM RANG THON THIEN + 2 du chan no!
                    if (elapsed >= 3150L)
                    {
                        long fEl = elapsed - 3150L;
                        if (fEl < 420L)
                        {
                            double dp = (double)fEl / 420.0;
                            int ky = (ty - 205) + (int)(dp * dp * 168.0);
                            if (vh5T3KingImg != null)
                            {
                                if (dp > 0.22)
                                {
                                    double pE = (dp - 0.22) * (dp - 0.22);
                                    DrawCentered(g, vh5T3KingImg, tx, (ty - 205) + (int)(pE * 168.0), 205, 154, faceTrans);
                                }
                                DrawCentered(g, vh5T3KingImg, tx, ky, 248, 186, faceTrans);
                            }
                        }
                        else
                        {
                            TriggerShockOnce(c, sk, 68, 20);
                            long post = fEl - 420L;
                            double pT = System.Math.Min(1.0, (double)post / 1930.0);
                            float fade = (float)(1.0 - pT);
                            int shX = (post < 850L) ? (int)(System.Math.Sin(post * 0.16) * 10.0 * fade) : 0;
                            int shY = (post < 850L) ? (int)(System.Math.Cos(post * 0.18) * 7.0 * fade) : 0;

                            if (vh5S3DevourImg != null)
                            {
                                int dPulse = (int)(System.Math.Sin(post * 0.014) * 14.0);
                                int dSize = 222 + (int)(pT * 115.0) + dPulse;
                                DrawCentered(g, vh5S3DevourImg, tx + shX, ty - 18 + shY, dSize, dSize, 0);
                            }
                            // Dot no 1 (0..820ms)
                            if (post < 820L && vh5S2ExplodeImg != null)
                            {
                                double ep = (double)post / 820.0;
                                int eSize = 170 + (int)(ep * 140.0);
                                DrawCentered(g, vh5S2ExplodeImg, tx, ty - 10, eSize, eSize, 0);
                            }
                            // Dot du chan no 2 + Vong gam ket lieu (860..1850ms)
                            if (post >= 860L && post < 1850L)
                            {
                                TriggerShockOnce(c, sk, 69, 14);
                                double ep2 = (double)(post - 860L) / 990.0;
                                if (vh5S2ExplodeImg != null)
                                {
                                    int eSize2 = 155 + (int)(ep2 * 155.0);
                                    DrawCentered(g, vh5S2ExplodeImg, tx, ty - 16, eSize2, eSize2, 2);
                                }
                                if (vh5RoarImg != null)
                                {
                                    int rSize2 = 150 + (int)(ep2 * 180.0);
                                    DrawCentered(g, vh5RoarImg, tx, ty - 16, rSize2, rSize2, 0);
                                }
                            }
                        }
                    }

                    mFont.tahoma_7_red.drawString(g, "THÔN THIÊN HỔ VƯƠNG TRẢM!", tx, ty - 150, mFont.CENTER);
                    return;
                }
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
                    DrawCentered(g, vh1ShieldImg, cx, cy - 28, shSize, shSize, 0);
                }
                for (int k = 0; k < 4; k++)
                {
                    double ang = elapsed * 0.008 + k * 1.5708;
                    int sx = cx + (int)(System.Math.Cos(ang) * 42.0);
                    int sy = cy - 30 + (int)(System.Math.Sin(ang) * 28.0);
                    DrawJaggedBolt(g, sx, sy, cx, cy - 26, tick + k * 13, col, 0xFFFFFF, 1);
                }
                mFont.tahoma_7b_yellow.drawString(g, "ĐANG HẤP THỤ VÒNG " + (anim.slotIdx + 1) + "...", cx, cy - 78, mFont.CENTER);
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
                    DrawCentered(g, vh1BurstImg, cx, cy - 26, bSize, bSize, 0);
                }
                mFont.tahoma_7b_yellow.drawString(g, "HẤP THỤ THÀNH CÔNG!", cx, cy - 86 - (int)(e2 * 0.01), mFont.CENTER);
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
                            int fSize = 68 + (int)(inStrike * 0.35);
                            DrawCentered(g, vh3S3BurstImg, cx, cy - 16, fSize, fSize, 0);
                        }
                    }
                    mFont.tahoma_7_red.drawString(g, "THIÊN LÔI TRỪNG PHẠT! (" + (strikeIdx + 1) + "/10)", cx, cy - 78, mFont.CENTER);
                }
                else
                {
                    mFont.tahoma_7_red.drawString(g, "HẤP THỤ THẤT BẠI!", cx, cy - 76, mFont.CENTER);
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
    }
}

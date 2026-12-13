using System;
using System.Collections.Generic;

namespace Game3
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
            // 1. THAT BAO / CUU BAO LUU LY THAP: Cot thanh quang + No AoE + Ho The 12s
            // =========================================================================
            if (vhId == 1)
            {
                long totalDur = 12000L; // Giu Khien Ho The dung 12 giay theo mo ta & server!
                if (elapsed > totalDur) { activeSkills.Remove(c.charID); return; }

                int priCol = sk.isCuuBao ? 0xF59E0B : ((sk.evoTier >= 2) ? 0x38BDF8 : 0xFACC15);
                int secCol = sk.isCuuBao ? 0xA855F7 : 0x34D399;

                // Pha 1 (0..2.4s): Cot anh sang chieu tu troi + Thap hien len + No Quang Hoa tai 750ms
                if (elapsed < 2400L)
                {
                    float pillarAlpha = (elapsed < 400L) ? (elapsed / 400f) : System.Math.Max(0f, 1.0f - (elapsed - 1200L) / 1200f);
                    if (pillarAlpha > 0.02f)
                    {
                        g.setColor(priCol, pillarAlpha * 0.24f);
                        g.fillRect(cx - 38, cy - 260, 76, 265);
                        g.setColor(secCol, pillarAlpha * 0.32f);
                        g.fillRect(cx - 20, cy - 260, 40, 265);
                        g.setColor(0xFFFFFF, pillarAlpha * 0.45f);
                        g.fillRect(cx - 6, cy - 260, 12, 265);
                    }

                    int f = System.Math.Min(7, (int)(elapsed * 8L / 2400L));
                    Image fr = GetTierFrame(vh1Frames, vh1Loaded, "vh1", sk.evoTier, f);
                    int rise = (elapsed < 500L) ? (int)((1.0 - elapsed / 500.0) * 34.0) : 0;
                    int size = (sk.evoTier == 3 || sk.isCuuBao) ? 205 : ((sk.evoTier == 2) ? 190 : 175);
                    int centerY = cy - size / 2 + 16 + rise;
                    DrawCentered(g, fr, cx, centerY, size, size, 0);

                    // Song xung kich Quang Hoa bung rong 280px tai moc 750ms (khop server AoE)
                    if (elapsed >= 700L && elapsed < 1750L)
                    {
                        TriggerShockOnce(c, sk, 1, 9);
                        double t = (elapsed - 700L) / 1050.0;
                        int rad = 24 + (int)(t * 256.0);
                        float a = (float)(1.0 - t);
                        DrawEllipseRing(g, cx, cy - 12, rad, (int)(rad * 0.36), priCol, a * 0.95f, 24, t * 2.0);
                        DrawEllipseRing(g, cx, cy - 12, rad - 10, (int)((rad - 10) * 0.36), 0xFFFFFF, a * 0.85f, 20, -t * 2.5);
                        DrawEllipseRing(g, cx, cy - 28, (int)(rad * 0.72), (int)(rad * 0.72), secCol, a * 0.55f, 20, t * 3.0);

                        // Tia hoi phuc ban toi dong doi trong map
                        if (GameScr.vCharInMap != null)
                        {
                            for (int i = 0; i < GameScr.vCharInMap.size(); i++)
                            {
                                Char other = (Char)GameScr.vCharInMap.elementAt(i);
                                if (other == null || other.charID == c.charID || other.isDie || other.charID < 0) continue;
                                if (c.clanID > 0 && other.clanID == c.clanID)
                                {
                                    DrawThickBeam(g, cx, cy - 36, other.cx, other.cy - 24, 1, 0x34D399, 0xFFFFFF, a * 0.85f);
                                }
                            }
                        }
                    }

                    string label = sk.isCuuBao ? "CỬU BẢO QUANG HOA!" : "THẤT BẢO QUANG HOA!";
                    mFont.tahoma_7b_yellow.drawString(g, label, cx, centerY - size / 2 - 8, mFont.CENTER);
                }

                // Pha 2 (suot 12s): Vong Khien Ho The Luu Ly xoay quanh nhan vat + hat hoi mau moi giay
                double rot = elapsed * 0.0045;
                int shieldPulse = (int)(System.Math.Sin(elapsed * 0.007) * 3.0);
                int sr = 34 + shieldPulse;
                DrawEllipseRing(g, cx, cy - 28, sr, sr + 4, priCol, 0.75f, 18, rot);
                DrawEllipseRing(g, cx, cy - 28, sr - 4, sr, 0xFFFFFF, 0.42f, 14, -rot * 1.4);
                DrawEllipseRing(g, cx, cy - 2, 34, 12, secCol, 0.85f, 18, rot * 1.6);

                // Hat linh quang hoi phuc bay len (3 hat xoay quanh)
                for (int k = 0; k < 4; k++)
                {
                    double phase = ((elapsed + k * 250L) % 1000L) / 1000.0;
                    double ang = rot * 1.8 + k * 1.5708;
                    int px = cx + (int)(System.Math.Cos(ang) * 26.0);
                    int py = cy - 6 - (int)(phase * 56.0);
                    g.setColor(0x34D399, (float)(1.0 - phase) * 0.9f);
                    g.fillRect(px - 2, py - 2, 4, 4);
                    g.setColor(0xFFFFFF, (float)(1.0 - phase));
                    g.fillRect(px - 1, py - 1, 2, 2);
                }

                if (elapsed >= 2400L)
                {
                    int rem = System.Math.Max(1, (int)((totalDur - elapsed + 999L) / 1000L));
                    mFont.tahoma_7_green.drawString(g, "HỘ THỂ " + rem + "s", cx, cy - 72, mFont.CENTER);
                }
                return;
            }

            // =========================================================================
            // 2. VO TINH KIEM (V14b - 100% ANH VE SPRITE, KHONG DUNG VFX CODE):
            //    - Bac 1: Vo Tinh Nhat Tram (vet kiem chem ngang bay xuyen 5 ke dich gan nhat)
            //    - Bac 2: Van Kiem Quy Tong (50 thanh kiem 6 mau/kieu khac nhau tu 4 phuong 8 huong, tu chuyen muc tieu)
            //    - Bac 3: Hon Kiem Tram (hoi tu hon kiem 4 phuong 8 huong ghep thanh Dai Hon Kiem bo thang xuong)
            // =========================================================================
            if (vhId == 2)
            {
                EnsureVh2ArtLoaded();
                int faceDir = (hasLiveEnemy || sk.tx >= 0) ? ((targetX >= cx) ? 1 : -1) : charDir;
                int faceTrans = (faceDir < 0) ? 2 : 0;

                if (sk.evoTier == 1)
                {
                    // BAC 1: VO TINH NHAT TRAM — Vet kiem ve tay bay ngang xuyen 5 ke dich gan nhat
                    int[] exs = new int[5];
                    int[] eys = new int[5];
                    int cnt = CollectNearestEnemies(c, 5, 540, exs, eys);
                    if (cnt == 0)
                    {
                        cnt = 1;
                        exs[0] = (sk.tx >= 0) ? sk.tx : (cx + faceDir * 240);
                        eys[0] = (sk.ty >= 0) ? sk.ty : (cy - 24);
                    }

                    long slashStart = 240L;
                    long segDur = 195L;
                    long totalDur = slashStart + cnt * segDur + 360L;
                    if (elapsed > totalDur) { activeSkills.Remove(c.charID); return; }

                    // Pha vung kiem ngang tai nhan vat (0..400ms)
                    if (elapsed < 400L)
                    {
                        int sf = (elapsed < 120L) ? 2 : ((elapsed < 260L) ? 3 : 4);
                        Image swFr = GetTierFrame(vh2Frames, vh2Loaded, "vh2", 1, sf);
                        DrawCentered(g, swFr, cx + faceDir * 24, cy - 34, 158, 158, faceTrans);
                    }

                    // Vet kiem ve tay (vh2_s1_slash) bay luot qua tung ke dich (toi da 5 ke dich)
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

                                // 2 bong duoi nho bang chinh anh vet kiem de tao cam giac chem luot muot
                                if (t > 0.16 && slashImg != null)
                                {
                                    double t2 = t - 0.16;
                                    int ax2 = px0 + (int)((px1 - px0) * t2);
                                    int ay2 = py0 + (int)((py1 - py0) * t2);
                                    DrawCentered(g, slashImg, ax2, ay2, 68, 56, qTrans);
                                }
                                if (t > 0.08 && slashImg != null)
                                {
                                    double t1 = t - 0.08;
                                    int ax1 = px0 + (int)((px1 - px0) * t1);
                                    int ay1 = py0 + (int)((py1 - py0) * t1);
                                    DrawCentered(g, slashImg, ax1, ay1, 88, 72, qTrans);
                                }
                                if (slashImg != null)
                                {
                                    DrawCentered(g, slashImg, curX, curY, 112, 92, qTrans);
                                }
                            }

                            // Anh tia chem trung muc tieu (vh2_s1_hit) bung no tai moi ke dich
                            if (flyEl >= s1 && flyEl <= s1 + 300L)
                            {
                                TriggerShockOnce(c, sk, 10 + i, 6);
                                if (vh2S1HitImg != null)
                                {
                                    double hp = (double)(flyEl - s1) / 300.0;
                                    int hSize = 54 + (int)(hp * 62.0);
                                    DrawCentered(g, vh2S1HitImg, px1, py1, hSize, hSize, 0);
                                }
                            }
                        }
                    }

                    mFont.tahoma_7b_yellow.drawString(g, "VÔ TÌNH NHẤT TRẢM!", cx, cy - 102, mFont.CENTER);
                    return;
                }
                else if (sk.evoTier == 2)
                {
                    // BAC 2: VAN KIEM QUY TONG — 50 thanh kiem 6 kieu/mau ve tay tu 4 phuong 8 huong
                    // bay ve ke dich dang tro; dich chet tu chuyen huong sang ke dich song khac!
                    int totalSwords = 50;
                    int waves = 10;
                    int perWave = 5;
                    long waveGap = 180L;
                    long hoverDur = 260L;
                    long flightDur = 260L;
                    long totalDur = (waves - 1) * waveGap + hoverDur + flightDur + 400L;
                    if (elapsed > totalDur) { activeSkills.Remove(c.charID); return; }

                    for (int w = 0; w < waves; w++)
                    {
                        long wSpawn = w * waveGap;
                        if (elapsed < wSpawn) break;

                        if (elapsed >= wSpawn + hoverDur + flightDur - 30L && elapsed <= wSpawn + hoverDur + flightDur + 120L)
                        {
                            TriggerShockOnce(c, sk, 20 + w, 5);
                        }

                        for (int k = 0; k < perWave; k++)
                        {
                            int idx = w * perWave + k;
                            if (idx >= totalSwords) break;

                            long sStart = wSpawn + k * 24L;
                            long sEl = elapsed - sStart;
                            if (sEl < 0L) continue;

                            // 4 phuong 8 huong (360 do), ban kinh 170..300px quanh muc tieu song
                            double ang = idx * 2.399963 + w * 0.27;
                            int rad = 170 + ((idx * 37) % 130);
                            int sx = targetX + (int)(System.Math.Cos(ang) * rad);
                            int sy = targetY + (int)(System.Math.Sin(ang) * (rad * 0.72)) - 22;

                            // Do to nho (44px..92px) va mau sac/kieu dang (6 thanh kiem ve tay) khac nhau
                            int swSize = 44 + ((idx * 19) % 48);
                            int colIdx = idx % 6;
                            Image swImg = GetColorSwordImg(colIdx);

                            if (sEl < hoverDur)
                            {
                                double p = (double)sEl / (double)hoverDur;
                                int curSize = (int)(swSize * (0.40 + 0.60 * p));
                                int pullX = sx + (int)((targetX - sx) * (p * 0.08));
                                int pullY = sy + (int)((targetY - sy) * (p * 0.08));
                                int sTrans = (targetX < pullX) ? 2 : 0;
                                if (swImg != null)
                                {
                                    DrawCentered(g, swImg, pullX, pullY, curSize, curSize, sTrans);
                                }
                            }
                            else if (sEl <= hoverDur + flightDur)
                            {
                                double t = (double)(sEl - hoverDur) / (double)flightDur;
                                double ease = t * t * (3.0 - 2.0 * t);
                                int px = sx + (int)((targetX - sx) * ease);
                                int py = sy + (int)((targetY - sy) * ease);
                                int sTrans = (targetX < sx) ? 2 : 0;
                                if (swImg != null)
                                {
                                    DrawCentered(g, swImg, px, py, swSize, swSize, sTrans);
                                }
                            }
                            else if (sEl <= hoverDur + flightDur + 190L)
                            {
                                if (vh2S1HitImg != null)
                                {
                                    double hp = (double)(sEl - hoverDur - flightDur) / 190.0;
                                    int hSize = 36 + (int)(hp * 36.0);
                                    int ox = (int)(System.Math.Sin(idx * 2.1) * 16.0);
                                    int oy = (int)(System.Math.Cos(idx * 1.7) * 14.0);
                                    DrawCentered(g, vh2S1HitImg, targetX + ox, targetY + oy, hSize, hSize, 0);
                                }
                            }
                        }
                    }

                    mFont.tahoma_7b_yellow.drawString(g, "VẠN KIẾM QUY TÔNG (50 KIẾM)!", cx, cy - 106, mFont.CENTER);
                    return;
                }
                else
                {
                    // BAC 3: HON KIEM TRAM — 24 Hon Kiem ve tay hoi tu tu 4 phuong 8 huong ghep thanh
                    // 1 thanh Dai Hon Kiem khong lo (vh2_s3_giant) bo thang xuong + no vo dat (vh2_s3_impact)!
                    long totalDur = 2650L;
                    if (elapsed > totalDur) { activeSkills.Remove(c.charID); return; }

                    int convX = targetX;
                    int convY = targetY - 205;
                    Image giantSw = (vh2S3GiantImg != null) ? vh2S3GiantImg : GetTierFrame(vh2Frames, vh2Loaded, "vh2", 3, 2);
                    Image impactImg = (vh2S3ImpactImg != null) ? vh2S3ImpactImg : GetTierFrame(vh2Frames, vh2Loaded, "vh2", 3, 4);

                    // Pha 1 (0..960ms): 24 thanh Hon Kiem ve tay bay xoan tu 4 phuong 8 huong ve diem hoi tu
                    if (elapsed < 960L)
                    {
                        double p = (double)elapsed / 960.0;
                        double ease = p * p;

                        for (int i = 0; i < 24; i++)
                        {
                            double baseAng = (i % 8) * 0.785398 + (i / 8) * 0.22;
                            double ang = baseAng + p * 0.95;
                            int startRad = 235 + (i / 8) * 48 + ((i * 17) % 30);
                            double curRad = startRad * (1.0 - ease);

                            int sx = convX + (int)(System.Math.Cos(ang) * curRad);
                            int sy = convY + (int)(System.Math.Sin(ang) * (curRad * 0.72));
                            int swSize = 42 + ((i * 13) % 34);
                            int sTrans = (convX < sx) ? 2 : 0;

                            Image swImg = GetColorSwordImg(i % 6);
                            if (swImg != null)
                            {
                                DrawCentered(g, swImg, sx, sy, swSize, swSize, sTrans);
                            }
                        }

                        if (elapsed >= 620L && vh2S1HitImg != null)
                        {
                            double cp = (double)(elapsed - 620L) / 340.0;
                            int cSize = 48 + (int)(cp * 92.0);
                            DrawCentered(g, vh2S1HitImg, convX, convY, cSize, cSize, 0);
                        }
                    }

                    // Pha 2 (880..1450ms): Ghep thanh 1 thanh Dai Hon Kiem khong lo lo lung tren khong trung
                    if (elapsed >= 880L && elapsed < 1450L)
                    {
                        if (elapsed < 1080L)
                        {
                            TriggerShockOnce(c, sk, 30, 8);
                            if (vh2S1HitImg != null)
                            {
                                double fp = (double)(elapsed - 880L) / 200.0;
                                int fSize = 110 + (int)(fp * 70.0);
                                DrawCentered(g, vh2S1HitImg, convX, convY, fSize, fSize, 0);
                            }
                        }

                        double growT = System.Math.Min(1.0, (double)(elapsed - 880L) / 420.0);
                        int gw = 84 + (int)(growT * 136.0);  // 84px -> 220px
                        int gh = 126 + (int)(growT * 204.0); // 126px -> 330px (dung ti le 2:3)
                        int tremorX = (elapsed >= 1200L) ? (int)(System.Math.Sin(elapsed * 0.08) * 4.0) : 0;
                        DrawCentered(g, giantSw, convX + tremorX, convY, gw, gh, 0);
                    }

                    // Pha 3 (1450..2650ms): Thanh Dai Hon Kiem khong lo BO THANG XUONG (cham dat tai 1650ms khop server!)
                    if (elapsed >= 1450L)
                    {
                        if (elapsed < 1650L)
                        {
                            double dropT = (double)(elapsed - 1450L) / 200.0;
                            double ease = dropT * dropT;
                            int curY = convY + (int)((targetY - 78 - convY) * ease);
                            DrawCentered(g, giantSw, targetX, curY, 220, 330, 0);
                        }
                        else
                        {
                            // VA CHAM BO KIEM (1650ms -> 2650ms): Rung man hinh + Anh no vo dat khong lo
                            TriggerShockOnce(c, sk, 31, 20);
                            long post = elapsed - 1650L;
                            float fade = System.Math.Max(0f, 1.0f - (float)post / 1000f);
                            int shakeX = (post < 360L) ? (int)(System.Math.Sin(post * 0.14) * 9.0 * fade) : 0;
                            int shakeY = (post < 360L) ? (int)(System.Math.Cos(post * 0.16) * 6.0 * fade) : 0;

                            if (post < 720L)
                            {
                                DrawCentered(g, giantSw, targetX + shakeX, targetY - 78 + shakeY, 220, 330, 0);
                            }
                            if (post < 850L)
                            {
                                double bp = (double)post / 850.0;
                                int bSize = 190 + (int)(bp * 135.0);
                                DrawCentered(g, impactImg, targetX, targetY - 48, bSize, bSize, 0);
                            }
                        }
                    }

                    mFont.tahoma_7_red.drawString(g, "HỒN KIẾM TRẢM!", targetX, targetY - 168, mFont.CENTER);
                    return;
                }
            }

            // =========================================================================
            // 3. HAO THIEN CHUY (V15 - 100% ANH VE SPRITE, KHONG DUNG VFX CODE):
            //    - Bac 1: Dai Tu Di Chuy (Bua rong khong lo giang tu troi + Ho no nut dat)
            //    - Bac 2: Hao Thien Cuu Tuyet (Bao loc xoay ruc lua + 2 bua huyen ao quay quanh)
            //    - Bac 3: Loan Phi Phong Chuy 81 duong chuy (mua bua lua giang lien tuc + don ket lieu thu 81)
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
                    // BAC 1: DAI TU DI CHUY — Bua rong khong lo giang tu troi xuong (cham dat tai 700ms khop server!)
                    long dur = 1950L;
                    if (elapsed > dur) { activeSkills.Remove(c.charID); return; }

                    int groundY = targetY + 18;
                    if (elapsed < 700L)
                    {
                        if (elapsed < 240L)
                        {
                            // Bua hien hinh va phong to tren khong trung
                            double gT = (double)elapsed / 240.0;
                            int hw = 86 + (int)(gT * 114.0);
                            int hh = 129 + (int)(gT * 171.0);
                            DrawCentered(g, giantHammer, targetX, groundY - 250, hw, hh, 0);
                        }
                        else
                        {
                            // Bua lao tang toc giang thang xuong muc tieu
                            double fallT = (double)(elapsed - 240L) / 460.0;
                            double ease = fallT * fallT;
                            int curY = (groundY - 250) + (int)(ease * 172.0);
                            int hw = 200 + (int)(ease * 20.0);
                            int hh = 300 + (int)(ease * 30.0);
                            DrawCentered(g, giantHammer, targetX, curY, hw, hh, 0);
                        }
                    }
                    else
                    {
                        // VA CHAM TROI GIANG (700..1950ms): Rung man hinh + Ho no nut dat khong lo + Tia set no
                        TriggerShockOnce(c, sk, 1, 16);
                        long post = elapsed - 700L;
                        double pT = System.Math.Min(1.0, (double)post / 900.0);
                        float fade = (float)(1.0 - pT);
                        int shakeX = (post < 420L) ? (int)(System.Math.Sin(post * 0.14) * 8.0 * fade) : 0;
                        int shakeY = (post < 420L) ? (int)(System.Math.Cos(post * 0.16) * 5.0 * fade) : 0;

                        int cSize = 185 + (int)(pT * 125.0);
                        DrawCentered(g, craterImg, targetX + shakeX, groundY - 38 + shakeY, cSize, cSize, 0);

                        if (post < 360L && burstImg != null)
                        {
                            double bT = (double)post / 360.0;
                            int bSize = 155 + (int)(bT * 115.0);
                            DrawCentered(g, burstImg, targetX, groundY - 28, bSize, bSize, 0);
                        }
                    }

                    mFont.tahoma_7_red.drawString(g, "ĐẠI TU DI CHÙY!", targetX, targetY - 148, mFont.CENTER);
                    return;
                }
                else if (sk.evoTier == 2)
                {
                    // BAC 2: HAO THIEN CUU TUYET — Luot xoay 5 vong bao loc bua ruc lua can quet 240px!
                    int spins = System.Math.Max(5, sk.waveCount);
                    long spinDur = 360L;
                    long totalDur = spins * spinDur + 300L;
                    if (elapsed > totalDur) { activeSkills.Remove(c.charID); return; }

                    int curSpin = System.Math.Min(spins, (int)(elapsed / spinDur) + 1);
                    TriggerShockOnce(c, sk, 20 + curSpin, 7);

                    double spinPhase = (double)(elapsed % spinDur) / (double)spinDur;
                    int flip = (((int)(elapsed / 110L)) % 2 == 0) ? 0 : 2;
                    int pulse = (int)(System.Math.Sin(spinPhase * 3.1415926) * 34.0);

                    // Con loc bao chuy ruc lua xoay quanh nhan vat dang luot
                    int ww = 236 + pulse;
                    int wh = 136 + (pulse / 2);
                    DrawCentered(g, whirlImg, cx, cy - 36, ww, wh, flip);

                    // 2 hu anh bua lua quay tron quanh con loc
                    double rot = elapsed * 0.018;
                    for (int k = 0; k < 2; k++)
                    {
                        double a = rot + k * 3.1415926;
                        int hx = cx + (int)(System.Math.Cos(a) * 86.0);
                        int hy = cy - 36 + (int)(System.Math.Sin(a) * 32.0);
                        int hTrans = (System.Math.Sin(a) >= 0) ? 2 : 0;
                        DrawCentered(g, phantomImg, hx, hy, 96, 96, hTrans);
                    }

                    // Tia no sam chop moi khi xoay het 1 vong
                    if (spinPhase < 0.35 && burstImg != null)
                    {
                        int bSize = 90 + (int)(spinPhase * 220.0);
                        DrawCentered(g, burstImg, cx, cy - 30, bSize, bSize, 0);
                    }

                    mFont.tahoma_7_red.drawString(g, "HẠO THIÊN CỬU TUYỆT (" + curSpin + "/" + spins + ")!", cx, cy - 114, mFont.CENTER);
                    return;
                }
                else
                {
                    // BAC 3: LOAN PHI PHONG CHUY (81 DUONG CHUY - V15b):
                    // Dot 1..4: Vung chuy vong cung 4 tan anh ruc lua trai-phai lien hoan (vh3_s3_swing)
                    // Dot 5..8: Con bao 81 bua da huong giang ap dao (vh3_s3_barrage)
                    // Don thu 81: Dai Hao Thien Chuy giang tu troi + cam dat cot set choc troi (vh3_s3_skybeam)
                    int waves = System.Math.Max(9, sk.waveCount);
                    long waveDur = 280L;
                    long totalDur = waves * waveDur + 950L;
                    if (elapsed > totalDur) { activeSkills.Remove(c.charID); return; }

                    Image swingImg   = (vh3S3SwingImg   != null) ? vh3S3SwingImg   : phantomImg;
                    Image barrageImg = (vh3S3BarrageImg != null) ? vh3S3BarrageImg : phantomImg;
                    Image skybeamImg = (vh3S3SkybeamImg != null) ? vh3S3SkybeamImg : craterImg;

                    long finisherStart = (long)(waves - 1) * waveDur; // 2240ms
                    int curWave = System.Math.Min(waves, (int)(elapsed / waveDur) + 1);
                    int hitsShown = System.Math.Min(81, (int)(elapsed * 81L / (finisherStart + 340L)) + 1);

                    // Dot 1..4 (0..1120ms): Vung chuy vong cung 4 tan anh ruc lua trai-phai lien hoan
                    if (elapsed < 1120L)
                    {
                        TriggerShockOnce(c, sk, 40 + curWave, 6 + curWave);
                        long inW = elapsed % waveDur;
                        double wT = (double)inW / (double)waveDur;
                        int flip = (curWave % 2 == 0) ? 2 : 0;
                        int sSize = 188 + curWave * 16 + (int)(wT * 26.0);
                        DrawCentered(g, swingImg, targetX, targetY - 26, sSize, sSize, flip);

                        if (inW >= 120L && burstImg != null)
                        {
                            double bp = (double)(inW - 120L) / (double)(waveDur - 120L);
                            int bSize = 95 + curWave * 12 + (int)(bp * 65.0);
                            DrawCentered(g, burstImg, targetX, targetY - 10, bSize, bSize, 0);
                        }
                    }
                    // Dot 5..8 (1120..2240ms): Con bao 81 bua da huong giang ap dao lien tuc
                    else if (elapsed < finisherStart)
                    {
                        TriggerShockOnce(c, sk, 40 + curWave, 9 + (curWave - 4));
                        long inW = elapsed % waveDur;
                        double wT = (double)inW / (double)waveDur;
                        int flip = (((int)(elapsed / 140L)) % 2 == 0) ? 0 : 2;
                        int bSize = 235 + (curWave - 4) * 18 + (int)(System.Math.Sin(wT * 3.1415926) * 28.0);
                        DrawCentered(g, barrageImg, targetX, targetY - 34, bSize, bSize, flip);

                        if (inW >= 110L && burstImg != null)
                        {
                            double bp = (double)(inW - 110L) / (double)(waveDur - 110L);
                            int fSize = 115 + (int)(bp * 85.0);
                            DrawCentered(g, burstImg, targetX, targetY - 12, fSize, fSize, 0);
                        }
                    }

                    // DON KET LIEU THU 81 (2240..3470ms): Dai Hao Thien Chuy giang thang + Cot set do vang choc troi!
                    if (elapsed >= finisherStart)
                    {
                        long fEl = elapsed - finisherStart;
                        int groundY = targetY + 18;
                        if (fEl < 240L)
                        {
                            double dropT = (double)fEl / 240.0;
                            double ease = dropT * dropT;
                            int curY = (groundY - 270) + (int)(ease * 188.0);
                            DrawCentered(g, giantHammer, targetX, curY, 228, 342, 0);
                        }
                        else
                        {
                            TriggerShockOnce(c, sk, 81, 20);
                            long post = fEl - 240L;
                            double pT = System.Math.Min(1.0, (double)post / 960.0);
                            float fade = (float)(1.0 - pT);
                            int shakeX = (post < 440L) ? (int)(System.Math.Sin(post * 0.15) * 10.0 * fade) : 0;
                            int shakeY = (post < 440L) ? (int)(System.Math.Cos(post * 0.17) * 6.0 * fade) : 0;

                            int sbSize = 250 + (int)(pT * 95.0);
                            DrawCentered(g, skybeamImg, targetX + shakeX, groundY - 82 + shakeY, sbSize, sbSize, 0);

                            if (post < 440L && burstImg != null)
                            {
                                double bT = (double)post / 440.0;
                                int fSize = 185 + (int)(bT * 135.0);
                                DrawCentered(g, burstImg, targetX, groundY - 26, fSize, fSize, 0);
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
            // 4. NHU COT THO NGOC: Kim Than 5s / Day Xich Troi 5s / Lao Cao 3 Nhat (-30% HP)
            // =========================================================================
            if (vhId == 4)
            {
                if (sk.evoTier == 1)
                {
                    // BAC 1: VO DICH KIM THAN — Qua cau Hoang Kim + 2 vong phu van xoay + hat kim quang 5s!
                    long dur = 5000L;
                    if (elapsed > dur) { activeSkills.Remove(c.charID); return; }

                    int f = (elapsed < 450L) ? (int)(elapsed * 3L / 450L) : (3 + (int)((elapsed / 160L) % 5L));
                    if (f > 7) f = 7;
                    Image fr = GetTierFrame(vh4Frames, vh4Loaded, "vh4", 1, f);
                    DrawCentered(g, fr, cx, cy - 34, 152, 152, 0);

                    double rot = elapsed * 0.0065;
                    int pulse = (int)(System.Math.Sin(elapsed * 0.012) * 3.0);
                    int r = 38 + pulse;
                    // Lop vo Hoang Kim bao tron nhan vat
                    g.setColor(0xFACC15, 0.16f);
                    g.fillRect(cx - r + 6, cy - 28 - r + 6, (r - 6) * 2, (r - 6) * 2);
                    DrawEllipseRing(g, cx, cy - 28, r, r + 4, 0xFACC15, 0.95f, 22, rot);
                    DrawEllipseRing(g, cx, cy - 28, r - 5, r - 1, 0xFFFFFF, 0.80f, 18, -rot * 1.4);
                    DrawEllipseRing(g, cx, cy - 2, 36, 13, 0xF59E0B, 0.90f, 18, rot * 1.8);

                    // 5 hat kim quang bay len
                    for (int k = 0; k < 5; k++)
                    {
                        double ph = ((elapsed + k * 200L) % 900L) / 900.0;
                        double a = rot * 2.0 + k * 1.2566;
                        int px = cx + (int)(System.Math.Cos(a) * 30.0);
                        int py = cy - 4 - (int)(ph * 64.0);
                        g.setColor(0xFEF08A, (float)(1.0 - ph));
                        g.fillRect(px - 2, py - 2, 4, 4);
                    }

                    int rem = System.Math.Max(1, (int)((dur - elapsed + 999L) / 1000L));
                    mFont.tahoma_7b_yellow.drawString(g, "VÔ ĐỊCH KIM THÂN (MIỄN 100% ST • " + rem + "s)!", cx, cy - 114, mFont.CENTER);
                    return;
                }
                else if (sk.evoTier == 2)
                {
                    // BAC 2: NHU COT TOA — Phong 3 day xich anh sang hong-trang troi cung muc tieu song 5s!
                    long dur = 5000L;
                    if (elapsed > dur) { activeSkills.Remove(c.charID); return; }

                    // 3 day xich noi tu tay nhan vat toi muc tieu (0..900ms ro net, sau do mo nhe giu lien ket)
                    double shootT = System.Math.Min(1.0, elapsed / 280.0);
                    int tipX = cx + (int)((targetX - cx) * shootT);
                    int tipY = (cy - 26) + (int)((targetY - (cy - 26)) * shootT);
                    for (int k = -1; k <= 1; k++)
                    {
                        int sy = cy - 26 + k * 10;
                        int ey = tipY + k * 12;
                        DrawJaggedBolt(g, cx, sy, tipX, ey, tick + k * 7, 0xEC4899, 0xFFFFFF, (elapsed < 950L) ? 2 : 1);
                    }

                    // Sau 280ms: Long khoa xich xiet chat quanh muc tieu song
                    if (elapsed >= 280L)
                    {
                        TriggerShockOnce(c, sk, 42, 7);
                        int f = (elapsed < 600L) ? (int)((elapsed - 280L) * 3L / 320L) : (3 + (int)((elapsed / 170L) % 5L));
                        if (f > 7) f = 7;
                        Image fr = GetTierFrame(vh4Frames, vh4Loaded, "vh4", 2, f);
                        DrawCentered(g, fr, targetX, targetY - 14, 158, 158, 0);

                        double rot = elapsed * 0.008;
                        DrawEllipseRing(g, targetX, targetY - 12, 34, 14, 0xEC4899, 0.95f, 18, rot);
                        DrawEllipseRing(g, targetX, targetY + 4, 38, 15, 0xF472B6, 0.90f, 18, -rot * 1.3);
                        DrawEllipseRing(g, targetX, targetY + 20, 32, 12, 0xFFFFFF, 0.80f, 16, rot * 1.6);

                        // 2 thanh xich cheo khoa than dich
                        DrawThickBeam(g, targetX - 24, targetY - 22, targetX + 24, targetY + 18, 1, 0xEC4899, 0xFFFFFF, 0.85f);
                        DrawThickBeam(g, targetX + 24, targetY - 22, targetX - 24, targetY + 18, 1, 0xEC4899, 0xFFFFFF, 0.85f);
                    }

                    int rem = System.Math.Max(1, (int)((dur - elapsed + 999L) / 1000L));
                    mFont.tahoma_7b_yellow.drawString(g, "NHU CỐT TỎA (TRÓI CỨNG " + rem + "s)!", targetX, targetY - 104, mFont.CENTER);
                    return;
                }
                else
                {
                    // BAC 3: PHONG MA NHU HOAN — Lao chop nhoang + 3 nhat cao mong vuot chu X (-30% HP)!
                    long dur = 1850L;
                    if (elapsed > dur) { activeSkills.Remove(c.charID); return; }

                    int faceDir = (hasLiveEnemy || sk.tx >= 0) ? ((targetX >= sk.startX) ? 1 : -1) : charDir;
                    int trans = (faceDir < 0) ? 2 : 0;

                    // Vet lao chop nhoang hong-tim tu diem xuat phat toi muc tieu
                    if (elapsed < 650L)
                    {
                        float dashA = (elapsed < 280L) ? 0.95f : (1.0f - (elapsed - 280L) / 370f);
                        DrawThickBeam(g, sk.startX, sk.startY, targetX, targetY, 4, 0xEC4899, 0xFFFFFF, dashA);
                        DrawThickBeam(g, sk.startX, sk.startY - 10, targetX, targetY - 10, 2, 0xA855F7, 0xFCE7F3, dashA * 0.8f);
                    }

                    int f = System.Math.Min(7, (int)(elapsed * 8L / dur));
                    Image fr = GetTierFrame(vh4Frames, vh4Loaded, "vh4", 3, f);
                    int size = (f >= 2 && f <= 5) ? 215 : 182;
                    int shakeX = (f >= 2 && f <= 5) ? (int)(System.Math.Sin(elapsed * 0.16) * 8.0) : 0;
                    DrawCentered(g, fr, targetX + shakeX, targetY - 22, size, size, trans);

                    // 3 nhat cao tu than khop dung 3 tick x 10% HP (350ms, 730ms, 1110ms)
                    long[] clawTimes = { 320L, 700L, 1080L };
                    double[] clawAngs = { 0.62, -0.62, 0.15 };
                    int clawsDone = 0;
                    for (int k = 0; k < 3; k++)
                    {
                        long cEl = elapsed - clawTimes[k];
                        if (cEl < 0L) continue;
                        clawsDone = k + 1;
                        if (cEl < 420L)
                        {
                            TriggerShockOnce(c, sk, 50 + k, 10);
                            float ca = 1.0f - (float)cEl / 420f;
                            DrawClawTriple(g, targetX, targetY - 4, 48 + k * 8, clawAngs[k], 0xF43F5E, 0xFFFFFF, ca);
                            DrawImpactBurst(g, targetX, targetY - 4, 42 + k * 10, 8, k * 17 + tick, 0xEC4899, 0xFEF08A, ca * 0.9f);
                        }
                    }

                    string pTxt = (clawsDone > 0) ? ("PHONG MA NHU HOÀN (-" + (clawsDone * 10) + "% HP)!") : "PHONG MA NHU HOÀN!";
                    mFont.tahoma_7_red.drawString(g, pTxt, targetX, targetY - 126, mFont.CENTER);
                    return;
                }
            }

            // =========================================================================
            // 5. DAI LUC KIM CUONG HO: Hon Thu Ho lao sang dich can/gam song lua & hut mau!
            // =========================================================================
            if (vhId == 5)
            {
                long dur = (sk.evoTier == 3) ? 18000L : 15000L;
                if (elapsed > dur) { activeSkills.Remove(c.charID); return; }

                long atkCycle = (sk.evoTier == 3) ? 1200L : 1500L;
                int cycleIdx = (int)(elapsed / atkCycle);
                long inCycle = elapsed % atkCycle;
                double cycleT = (double)inCycle / (double)atkCycle;

                int priCol = (sk.evoTier == 3) ? 0xEF4444 : ((sk.evoTier == 2) ? 0xF97316 : 0xFACC15);
                int secCol = (sk.evoTier == 3) ? 0xF59E0B : 0xFEF08A;

                // Mo man: Su Hong Chan Thien (T2: 280px, T3: 340px) trong 950ms dau!
                if (sk.evoTier >= 2 && elapsed < 950L)
                {
                    TriggerShockOnce(c, sk, 60, (sk.evoTier == 3) ? 16 : 13);
                    double rT = elapsed / 950.0;
                    float rA = (float)(1.0 - rT);
                    int maxR = (sk.evoTier == 3) ? 340 : 280;
                    for (int ring = 0; ring < 3; ring++)
                    {
                        double subT = System.Math.Max(0.0, rT - ring * 0.14);
                        if (subT <= 0.0) continue;
                        int rad = 28 + (int)(subT * maxR);
                        DrawEllipseRing(g, cx, cy - 16, rad, (int)(rad * 0.38), (ring == 0) ? priCol : secCol, rA * (1.0f - ring * 0.2f), 24, subT * 2.0);
                    }
                    if (sk.evoTier == 3 && elapsed < 500L)
                    {
                        for (int k = 0; k < 4; k++)
                        {
                            double a = k * 1.5708 + 0.5;
                            DrawJaggedBolt(g, cx, cy - 42, cx + (int)(System.Math.Cos(a) * 140.0), cy - 10 + (int)(System.Math.Sin(a) * 44.0), tick + k * 11, 0xDC2626, 0xFEF08A, 2);
                        }
                    }
                }

                // Tinh vi tri Ho: Chu dong lao sang vi tri muc tieu song (tx, ty) de can roi bat lui!
                int homeX = cx + charDir * 56;
                int homeY = cy - 12;
                int tigerX = homeX;
                int tigerY = homeY;
                int faceDir = charDir;
                bool isAttacking = false;

                int distToEnemy = (int)System.Math.Sqrt((targetX - cx) * (targetX - cx) + (targetY - cy) * (targetY - cy));
                if (hasLiveEnemy && distToEnemy <= 360 && elapsed >= 420L && elapsed <= dur - 420L)
                {
                    faceDir = (targetX >= homeX) ? 1 : -1;
                    int strikeX = targetX - faceDir * 44;
                    int strikeY = targetY + 10;

                    double lungeRatio = 0.0;
                    if (cycleT >= 0.20 && cycleT < 0.40)
                    {
                        lungeRatio = (cycleT - 0.20) / 0.20; // lao toi
                    }
                    else if (cycleT >= 0.40 && cycleT < 0.72)
                    {
                        lungeRatio = 1.0; // bam sat muc tieu tung cao!
                        isAttacking = true;
                    }
                    else if (cycleT >= 0.72 && cycleT < 0.90)
                    {
                        lungeRatio = 1.0 - (cycleT - 0.72) / 0.18; // bat lui ve
                    }

                    tigerX = homeX + (int)((strikeX - homeX) * lungeRatio);
                    tigerY = homeY + (int)((strikeY - homeY) * lungeRatio);
                }
                else if (cycleT >= 0.35 && cycleT < 0.68)
                {
                    tigerX = homeX + charDir * 42;
                    isAttacking = true;
                }

                int f;
                if (elapsed < 420L) f = (elapsed < 210L) ? 0 : 1;
                else if (elapsed > dur - 420L) f = 7;
                else f = 2 + System.Math.Min(4, (int)(cycleT * 5.0));

                Image fr = GetTierFrame(vh5Frames, vh5Loaded, "vh5", sk.evoTier, f);
                int size = (sk.evoTier == 3) ? 182 : ((sk.evoTier == 2) ? 166 : 152);
                int bob = (int)(System.Math.Sin(elapsed * 0.007) * 4.0);
                int trans = (faceDir < 0) ? 2 : 0;
                int centerY = tigerY - size / 2 + 34 + bob;

                // Vong linh khi duoi chan Ho
                DrawEllipseRing(g, tigerX, tigerY + 8, 42, 14, priCol, 0.75f, 16, elapsed * 0.008);
                DrawCentered(g, fr, tigerX, centerY, size, size, trans);

                // Hieu ung don danh khi Ho cao/can trung dich!
                if (isAttacking)
                {
                    double hitP = (cycleT - 0.40) / 0.32;
                    float ha = (float)System.Math.Max(0.0, 1.0 - hitP);
                    int hitX = hasLiveEnemy ? targetX : (tigerX + faceDir * 44);
                    int hitY = hasLiveEnemy ? targetY : (tigerY - 18);

                    if (hitP < 0.25) TriggerShockOnce(c, sk, 70 + cycleIdx, (sk.evoTier == 3) ? 8 : 5);

                    // 3 vet cao Ho Trao ruc lua ngay tren than dich
                    DrawClawTriple(g, hitX, hitY, 38 + sk.evoTier * 6, faceDir * 0.55, priCol, 0xFFFFFF, ha);
                    DrawImpactBurst(g, hitX, hitY, 30 + sk.evoTier * 6, 7, cycleIdx * 13, priCol, secCol, ha * 0.85f);

                    // T2 & T3: Song lua AoE toa quanh diem danh
                    if (sk.evoTier >= 2)
                    {
                        int aoeR = 30 + (int)(hitP * ((sk.evoTier == 3) ? 180.0 : 145.0));
                        DrawEllipseRing(g, hitX, hitY + 14, aoeR, (int)(aoeR * 0.35), priCol, ha * 0.85f, 20, hitP * 2.0);
                    }

                    // T3 (Thon Thien Ho Vuong): 5 hat Huyet Quang bay nguoc tu dich ve nhan vat (Hut mau 15%!)
                    if (sk.evoTier == 3 && hasLiveEnemy)
                    {
                        for (int k = 0; k < 5; k++)
                        {
                            double lt = System.Math.Min(1.0, System.Math.Max(0.0, hitP * 1.35 - k * 0.08));
                            if (lt <= 0.0 || lt >= 1.0) continue;
                            double arc = System.Math.Sin(lt * 3.1415926) * (28.0 + k * 7.0);
                            int lx = hitX + (int)((cx - hitX) * lt);
                            int ly = hitY + (int)(((cy - 28) - hitY) * lt - arc);
                            g.setColor(0xEF4444, 0.92f);
                            g.fillRect(lx - 3, ly - 3, 6, 6);
                            g.setColor(0xFEF08A, 0.95f);
                            g.fillRect(lx - 1, ly - 1, 2, 2);
                        }
                    }
                }

                int rem = System.Math.Max(1, (int)((dur - elapsed + 999L) / 1000L));
                string tName = (sk.evoTier == 3) ? "THÔN THIÊN HỔ VƯƠNG"
                        : ((sk.evoTier == 2) ? "BẠCH HỔ LIỆT DIỄM" : "KIM CƯƠNG HỔ");
                mFont.tahoma_7b_yellow.drawString(g, tName + " (" + rem + "s)", tigerX, centerY - size / 2 - 8, mFont.CENTER);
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

            int col = (anim.tier >= 1 && anim.tier <= 6) ? TIER_COLORS[anim.tier] : 0xF59E0B;
            int cx = c.cx;
            int cy = c.cy;
            int tick = (int)(elapsed / 45L);

            if (elapsed < 2400L)
            {
                int pulse = 18 + (int)(System.Math.Sin(elapsed * 0.015) * 10.0);
                g.setColor(col, 0.35f);
                g.fillRect(cx - pulse, cy - 52, pulse * 2, 54);
                g.setColor(col, 0.95f);
                g.drawRect(cx - pulse - 4, cy - 54, (pulse + 4) * 2, 58);

                for (int k = 0; k < 4; k++)
                {
                    double ang = elapsed * 0.008 + k * 1.5708;
                    int sx = cx + (int)(System.Math.Cos(ang) * 42.0);
                    int sy = cy - 30 + (int)(System.Math.Sin(ang) * 28.0);
                    DrawJaggedBolt(g, sx, sy, cx, cy - 26, tick + k * 13, col, 0xFFFFFF, 1);
                }
                mFont.tahoma_7b_yellow.drawString(g, "ĐANG HẤP THỤ VÒNG " + (anim.slotIdx + 1) + "...", cx, cy - 76, mFont.CENTER);
            }
            else if (anim.success)
            {
                long e2 = elapsed - 2400L;
                int r = 16 + (int)(e2 * 0.06);
                g.setColor(col, 0.45f);
                g.fillRect(cx - 12, cy - 160, 24, 160);
                g.setColor(0xFACC15, 0.9f);
                g.drawRect(cx - r, cy - 28 - r / 2, r * 2, r);
                mFont.tahoma_7b_yellow.drawString(g, "HẤP THỤ THÀNH CÔNG!", cx, cy - 82 - (int)(e2 * 0.01), mFont.CENTER);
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
                        int blast = 20 + (int)(inStrike * 0.18);
                        g.setColor(0xEF4444, 0.55f);
                        g.fillRect(cx - blast, cy - 14, blast * 2, 18);
                        g.setColor(0xFFFFFF, 0.9f);
                        g.drawRect(cx - blast, cy - 16, blast * 2, 20);
                    }
                    mFont.tahoma_7_red.drawString(g, "THIÊN LÔI " + (strikeIdx + 1) + "/10 (-1 CẤP)", cx, cy - 82 - (int)(inStrike * 0.05), mFont.CENTER);
                }
                else
                {
                    g.setColor(0x991B1B, 0.6f);
                    g.fillRect(cx - 48, cy - 58, 96, 62);
                    mFont.tahoma_7_red.drawString(g, "PHẢN PHỆ BẠO THỂ! (-10 CẤP)", cx, cy - 86, mFont.CENTER);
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

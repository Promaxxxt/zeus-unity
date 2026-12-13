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
        private static bool loaded = false;
        private static bool skillLoaded = false;
        private static bool qiLoaded = false;

        private static readonly int[] TIER_COLORS = {
            0xFFFFFF, 0xF8FAFC, 0xFACC15, 0xA855F7, 0x312E81, 0xEF4444, 0xF59E0B
        };

        /// <summary>
        /// Ve anh can chuan tam (centerX, centerY) cho ca trans=0 (quay phai) va trans=2 (quay trai).
        /// Fix triet de loi Unity Graphics.DrawTexture voi width am (-w) bi lech sang trai!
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

                VoHonSkillAnim anim = new VoHonSkillAnim();
                anim.charId = charId;
                anim.voHonId = vhId;
                anim.evoTier = (evoTier >= 1 && evoTier <= 3) ? evoTier : 1;
                anim.waveCount = (waveCount > 0) ? waveCount : 1;
                anim.streamsPerWave = streamsPerWave;
                anim.isCuuBao = isCuuBao;
                anim.tx = tx;
                anim.ty = ty;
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

        private static void PaintVoHonSkill(mGraphics g, Char c, long now)
        {
            VoHonSkillAnim sk;
            if (!activeSkills.TryGetValue(c.charID, out sk)) return;
            long elapsed = now - sk.startMs;

            int vhId = sk.voHonId;
            if (vhId < 1 || vhId > 5) return;

            int cx = c.cx;
            int cy = c.cy;
            int charDir = (c.cdir == 0) ? 1 : c.cdir;

            // Neu server khong tim thay muc tieu (tx < 0), lay dung huong mat c.cdir cua nhan vat!
            int targetX = (sk.tx >= 0) ? sk.tx : (cx + charDir * 180);
            int targetY = (sk.ty >= 0) ? sk.ty : (cy - 24);

            // 1. THAT BAO LUU LY THAP (T1/T2/T3)
            if (vhId == 1)
            {
                long dur = 2400L;
                if (elapsed > dur) { activeSkills.Remove(c.charID); return; }
                int f = (int)(elapsed * 8L / dur);
                if (f > 7) f = 7;
                Image fr = GetTierFrame(vh1Frames, vh1Loaded, "vh1", sk.evoTier, f);
                int size = (sk.evoTier == 3) ? 215 : ((sk.evoTier == 2) ? 200 : 185);
                int centerY = cy - size / 2 + 24;
                DrawCentered(g, fr, cx, centerY, size, size, 0);
                string label = sk.isCuuBao ? "CỬU BẢO QUANG HOA!" : "THẤT BẢO QUANG HOA!";
                mFont.tahoma_7b_yellow.drawString(g, label, cx, centerY - size / 2 - 8, mFont.CENTER);
                return;
            }

            // 2. VO TINH KIEM (T1=3, T2=10, T3=50 luong kiem khi)
            if (vhId == 2)
            {
                int waves = System.Math.Max(1, sk.waveCount);
                int streams = System.Math.Max(3, sk.streamsPerWave);
                long waveGap = 520L;
                long cleaveStart = 520L;
                long totalDur = cleaveStart + (waves - 1) * waveGap + 1250L;
                if (elapsed > totalDur) { activeSkills.Remove(c.charID); return; }

                int faceDir = (sk.tx >= 0) ? ((targetX >= cx) ? 1 : -1) : charDir;
                int trans = (faceDir < 0) ? 2 : 0;

                int swordFrame;
                if (elapsed < 600L)
                {
                    swordFrame = (int)(elapsed * 4L / 600L);
                    if (swordFrame > 3) swordFrame = 3;
                }
                else
                {
                    long after = elapsed - 600L;
                    if (waves > 1 && after < (long)(waves - 1) * waveGap + 420L)
                    {
                        long inW = after % waveGap;
                        swordFrame = (inW < 130L) ? 3 : ((inW < 280L) ? 4 : 5);
                    }
                    else
                    {
                        long tail = after - (long)(waves - 1) * waveGap;
                        if (tail < 180L) swordFrame = 4;
                        else if (tail < 400L) swordFrame = 5;
                        else if (tail < 700L) swordFrame = 6;
                        else swordFrame = 7;
                    }
                }

                Image swFr = GetTierFrame(vh2Frames, vh2Loaded, "vh2", sk.evoTier, swordFrame);
                int swSize = (sk.evoTier == 3) ? 195 : ((sk.evoTier == 2) ? 182 : 168);
                int swCenterX = cx + faceDir * 24;
                int swCenterY = cy - 42;
                DrawCentered(g, swFr, swCenterX, swCenterY, swSize, swSize, trans);

                Image qiImg = GetSwordQiImg(sk.evoTier);
                if (qiImg != null)
                {
                    int originX = cx + faceDir * 36;
                    int originY = cy - 36;
                    int qiSize = (sk.evoTier == 3) ? 64 : ((sk.evoTier == 2) ? 56 : 52);
                    long flightDur = 460L;

                    for (int w = 0; w < waves; w++)
                    {
                        long wStart = cleaveStart + w * waveGap;
                        if (elapsed < wStart) break;
                        for (int k = 0; k < streams; k++)
                        {
                            long pStart = wStart + k * 38L;
                            long pEl = elapsed - pStart;
                            if (pEl < 0L || pEl > flightDur) continue;
                            double t = (double)pEl / (double)flightDur;
                            double spread = (streams > 1) ? (((double)k / (streams - 1)) - 0.5) * 2.0 : 0.0;
                            double arcY = spread * 78.0 * System.Math.Sin(t * 3.1415926);
                            double arcX = -faceDir * System.Math.Abs(spread) * 22.0 * (1.0 - t);
                            int px = originX + (int)((targetX - originX) * t + arcX);
                            int py = originY + (int)((targetY - originY) * t + arcY);
                            DrawCentered(g, qiImg, px, py, qiSize, qiSize, trans);
                        }
                    }
                }

                string sLabel = "VẠN KIẾM QUY TÔNG (" + (waves * streams) + " KIẾM KHÍ)!";
                mFont.tahoma_7b_yellow.drawString(g, sLabel, cx, swCenterY - swSize / 2 - 6, mFont.CENTER);
                return;
            }

            // 3. HAO THIEN CHUY (Dai Tu Di / Hao Thien Cuu Tuyet 5 vong / Loan Phi Phong 81 duong)
            if (vhId == 3)
            {
                if (sk.evoTier == 1)
                {
                    long dur = 1850L;
                    if (elapsed > dur) { activeSkills.Remove(c.charID); return; }
                    int f = (elapsed < 750L) ? System.Math.Min(4, (int)(elapsed * 5L / 750L))
                            : ((elapsed < 1150L) ? 5 : ((elapsed < 1520L) ? 6 : 7));
                    Image fr = GetTierFrame(vh3Frames, vh3Loaded, "vh3", 1, f);
                    int size = (f < 3) ? (145 + f * 24) : 225;
                    int shakeX = (f == 5 || f == 6) ? (int)(System.Math.Sin(elapsed * 0.09) * 7.0) : 0;
                    int shakeY = (f == 5 || f == 6) ? (int)(System.Math.Cos(elapsed * 0.11) * 5.0) : 0;
                    int centerX = targetX + shakeX;
                    int centerY = targetY - size / 2 + 58 + shakeY;
                    DrawCentered(g, fr, centerX, centerY, size, size, 0);
                    mFont.tahoma_7_red.drawString(g, "ĐẠI TU DI CHÙY!", targetX, centerY - size / 2 - 8, mFont.CENTER);
                    return;
                }
                else if (sk.evoTier == 2)
                {
                    int spins = System.Math.Max(5, sk.waveCount);
                    long spinDur = 360L;
                    long totalDur = spins * spinDur + 260L;
                    if (elapsed > totalDur) { activeSkills.Remove(c.charID); return; }
                    int curSpin = System.Math.Min(spins, (int)(elapsed / spinDur) + 1);
                    int f = System.Math.Min(7, (int)((elapsed % spinDur) * 8L / spinDur));
                    Image fr = GetTierFrame(vh3Frames, vh3Loaded, "vh3", 2, f);
                    int size = 212;
                    DrawCentered(g, fr, cx, cy - 32, size, size, 0);
                    mFont.tahoma_7b_yellow.drawString(g, "HẠO THIÊN CỬU TUYỆT (VÒNG " + curSpin + "/" + spins + ")!", cx, cy - 32 - size / 2 - 8, mFont.CENTER);
                    return;
                }
                else
                {
                    long barrageEnd = 2900L;
                    long totalDur = 3950L;
                    if (elapsed > totalDur) { activeSkills.Remove(c.charID); return; }
                    int f, hitNum, size, shakeX = 0, shakeY = 0;
                    if (elapsed < 420L)
                    {
                        f = (elapsed < 210L) ? 0 : 1;
                        hitNum = 1; size = 190;
                    }
                    else if (elapsed < barrageEnd)
                    {
                        long bEl = elapsed - 420L;
                        hitNum = System.Math.Min(80, 1 + (int)(bEl * 80L / (barrageEnd - 420L)));
                        f = 2 + (int)((bEl / 95L) % 3L);
                        size = 198 + (hitNum * 38 / 80);
                        shakeX = (int)(System.Math.Sin(elapsed * 0.14) * (3.0 + hitNum * 0.05));
                        shakeY = (int)(System.Math.Cos(elapsed * 0.16) * (2.5 + hitNum * 0.04));
                    }
                    else
                    {
                        hitNum = 81;
                        long fEl = elapsed - barrageEnd;
                        f = (fEl < 360L) ? 5 : ((fEl < 720L) ? 6 : 7);
                        size = 252;
                        double dec = System.Math.Max(0.0, 1.0 - fEl / 800.0);
                        shakeX = (int)(System.Math.Sin(fEl * 0.12) * 11.0 * dec);
                        shakeY = (int)(System.Math.Cos(fEl * 0.13) * 8.0 * dec);
                    }
                    Image fr = GetTierFrame(vh3Frames, vh3Loaded, "vh3", 3, f);
                    int centerX = targetX + shakeX;
                    int centerY = targetY - size / 2 + 62 + shakeY;
                    DrawCentered(g, fr, centerX, centerY, size, size, 0);
                    if (hitNum >= 81)
                        mFont.tahoma_7_red.drawString(g, "LOẠN PHI PHONG CHÙY — CHÙY 81/81 (+100% CỘNG DỒN)!", targetX, centerY - size / 2 - 10, mFont.CENTER);
                    else
                        mFont.tahoma_7b_yellow.drawString(g, "LOẠN PHI PHONG CHÙY (" + hitNum + "/81)!", targetX, centerY - size / 2 - 10, mFont.CENTER);
                    return;
                }
            }

            // 4. NHU COT THO NGOC (T1 Vo Dich Kim Than 5s / T2 Nhu Cot Toa 5s / T3 Phong Ma Nhu Hoan -30% HP)
            if (vhId == 4)
            {
                if (sk.evoTier == 1)
                {
                    long dur = 5000L;
                    if (elapsed > dur) { activeSkills.Remove(c.charID); return; }
                    int f = (elapsed < 450L) ? (int)(elapsed * 3L / 450L) : (3 + (int)((elapsed / 160L) % 5L));
                    if (f > 7) f = 7;
                    Image fr = GetTierFrame(vh4Frames, vh4Loaded, "vh4", 1, f);
                    int size = 155;
                    DrawCentered(g, fr, cx, cy - 32, size, size, 0);
                    int rem = System.Math.Max(1, (int)((dur - elapsed + 999L) / 1000L));
                    mFont.tahoma_7b_yellow.drawString(g, "VÔ ĐỊCH KIM THÂN (MIỄN ST " + rem + "s)!", cx, cy - 32 - size / 2 - 8, mFont.CENTER);
                    return;
                }
                else if (sk.evoTier == 2)
                {
                    long dur = 5000L;
                    if (elapsed > dur) { activeSkills.Remove(c.charID); return; }
                    int f = (elapsed < 420L) ? (int)(elapsed * 3L / 420L) : (3 + (int)((elapsed / 180L) % 5L));
                    if (f > 7) f = 7;
                    Image fr = GetTierFrame(vh4Frames, vh4Loaded, "vh4", 2, f);
                    int size = 165;
                    DrawCentered(g, fr, targetX, targetY - 20, size, size, 0);
                    int rem = System.Math.Max(1, (int)((dur - elapsed + 999L) / 1000L));
                    mFont.tahoma_7b_yellow.drawString(g, "NHU CỐT TỎA (TRÓI " + rem + "s)!", targetX, targetY - 20 - size / 2 - 8, mFont.CENTER);
                    return;
                }
                else
                {
                    long dur = 1850L;
                    if (elapsed > dur) { activeSkills.Remove(c.charID); return; }
                    int f = System.Math.Min(7, (int)(elapsed * 8L / dur));
                    int faceDir = (sk.tx >= 0) ? ((targetX >= cx) ? 1 : -1) : charDir;
                    int trans = (faceDir < 0) ? 2 : 0;
                    Image fr = GetTierFrame(vh4Frames, vh4Loaded, "vh4", 3, f);
                    int size = (f >= 2 && f <= 5) ? 220 : 185;
                    int shakeX = (f >= 2 && f <= 5) ? (int)(System.Math.Sin(elapsed * 0.14) * 8.0) : 0;
                    DrawCentered(g, fr, targetX + shakeX, targetY - 24, size, size, trans);
                    mFont.tahoma_7_red.drawString(g, "PHONG MA NHU HOÀN (-30% HP)!", targetX, targetY - 24 - size / 2 - 10, mFont.CENTER);
                    return;
                }
            }

            // 5. DAI LUC KIM CUONG HO: Trieu hoi Hon Thu Ho chien dau cung trong 15s (T1/T2) / 18s (T3)!
            if (vhId == 5)
            {
                long dur = (sk.evoTier == 3) ? 18000L : 15000L;
                if (elapsed > dur) { activeSkills.Remove(c.charID); return; }

                long atkCycle = (sk.evoTier == 3) ? 1200L : 1500L;
                long inCycle = elapsed % atkCycle;

                int f;
                int lungeX = 0;
                if (elapsed < 480L)
                {
                    f = (elapsed < 240L) ? 0 : 1;
                }
                else if (elapsed > dur - 420L)
                {
                    f = 7;
                }
                else
                {
                    int step = (int)(inCycle * 5L / atkCycle);
                    if (step > 4) step = 4;
                    f = 2 + step;
                    if (step == 2 || step == 3)
                    {
                        lungeX = charDir * 38;
                    }
                }

                Image fr = GetTierFrame(vh5Frames, vh5Loaded, "vh5", sk.evoTier, f);
                int size = (sk.evoTier == 3) ? 185 : ((sk.evoTier == 2) ? 168 : 155);
                int bob = (int)(System.Math.Sin(elapsed * 0.006) * 4.0);
                int trans = (charDir < 0) ? 2 : 0;
                int centerX = cx + charDir * 58 + lungeX;
                int centerY = cy - 16 - size / 2 + 36 + bob;
                DrawCentered(g, fr, centerX, centerY, size, size, trans);

                int rem = System.Math.Max(1, (int)((dur - elapsed + 999L) / 1000L));
                string tName = (sk.evoTier == 3) ? "THÔN THIÊN HỔ VƯƠNG"
                        : ((sk.evoTier == 2) ? "BẠCH HỔ LIỆT DIỄM" : "KIM CƯƠNG HỔ");
                mFont.tahoma_7b_yellow.drawString(g, tName + " (" + rem + "s)", centerX, centerY - size / 2 - 8, mFont.CENTER);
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
                    // Doi vi tri Vo Hon sang ben doi dien voi Linh Thu (+dir * 34 thay vi -dir * 32)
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

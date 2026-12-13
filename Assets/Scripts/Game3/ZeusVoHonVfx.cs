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
            public long startMs;
        }

        private static readonly Dictionary<int, VoHonState> charVoHones = new Dictionary<int, VoHonState>();
        private static readonly Dictionary<int, AbsorbAnim> activeAbsorbs = new Dictionary<int, AbsorbAnim>();
        private static readonly Dictionary<int, VoHonSkillAnim> activeSkills = new Dictionary<int, VoHonSkillAnim>();

        private static readonly Image[] vhImgs = new Image[6];
        private static readonly Image[] vhSkillImgs = new Image[6];
        private static readonly Image[,] vh1Frames = new Image[4, 8]; // [tier 1..3, frame 0..7]
        private static readonly Image[,] vh2Frames = new Image[4, 8]; // [tier 1..3, frame 0..7]
        private static readonly bool[] vh1Loaded = new bool[4];
        private static readonly bool[] vh2Loaded = new bool[4];
        private static Image qiImg1 = null;
        private static Image qiImg3 = null;
        private static bool loaded = false;
        private static bool skillLoaded = false;
        private static bool qiLoaded = false;

        private static readonly int[] TIER_COLORS = {
            0xFFFFFF, 0xF8FAFC, 0xFACC15, 0xA855F7, 0x312E81, 0xEF4444, 0xF59E0B
        };

        private static readonly string[] SKILL_TITLES = {
            "",
            "THẤT BẢO QUANG HOA!",
            "VẠN KIẾM QUY TÔNG!",
            "LOẠN PHI PHONG CHÙY!",
            "VÔ ĐỊCH KIM THÂN!",
            "KIM CƯƠNG HỔ BIẾN!"
        };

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

        private static Image GetPagodaFrame(int tier, int f)
        {
            if (tier < 1 || tier > 3) tier = 1;
            if (f < 0) f = 0;
            if (f > 7) f = 7;
            if (!vh1Loaded[tier])
            {
                vh1Loaded[tier] = true;
                for (int i = 0; i < 8; i++)
                {
                    vh1Frames[tier, i] = GameCanvas.loadImage("/VoHon/vh1_t" + tier + "_f" + i + ".png");
                }
            }
            return vh1Frames[tier, f];
        }

        private static Image GetSwordFrame(int tier, int f)
        {
            if (tier < 1 || tier > 3) tier = 1;
            if (f < 0) f = 0;
            if (f > 7) f = 7;
            if (!vh2Loaded[tier])
            {
                vh2Loaded[tier] = true;
                for (int i = 0; i < 8; i++)
                {
                    vh2Frames[tier, i] = GameCanvas.loadImage("/VoHon/vh2_t" + tier + "_f" + i + ".png");
                }
            }
            return vh2Frames[tier, f];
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

            // 1. THAT BAO LUU LY THAP: Hoat anh 3D 8 frame tu hu khong (3 bac tien hoa T1/T2/T3)
            if (vhId == 1)
            {
                long dur = 2400L;
                if (elapsed > dur) { activeSkills.Remove(c.charID); return; }
                int f = (int)(elapsed * 8L / dur);
                if (f > 7) f = 7;
                Image fr = GetPagodaFrame(sk.evoTier, f);
                int size = (sk.evoTier == 3) ? 215 : ((sk.evoTier == 2) ? 200 : 185);
                int dx = cx - size / 2;
                int dy = cy - size + 24;
                if (fr != null)
                {
                    g.drawImageScale(fr, dx, dy, size, size, 0);
                }
                string label = sk.isCuuBao ? "CỬU BẢO QUANG HOA!" : "THẤT BẢO QUANG HOA!";
                mFont.tahoma_7b_yellow.drawString(g, label, cx, dy - 8, mFont.CENTER);
                return;
            }

            // 2. VO TINH KIEM: Hoat anh 3D 8 frame chem tu hu khong + 3 / 10 / 50 (5 dot x 10) luong kiem khi bay toi muc tieu!
            if (vhId == 2)
            {
                int waves = System.Math.Max(1, sk.waveCount);
                int streams = System.Math.Max(3, sk.streamsPerWave);
                long waveGap = 520L;
                long cleaveStart = 520L;
                long totalDur = cleaveStart + (waves - 1) * waveGap + 1250L;
                if (elapsed > totalDur) { activeSkills.Remove(c.charID); return; }

                int faceDir = (sk.tx >= cx) ? 1 : -1;
                int trans = (faceDir < 0) ? 2 : 0;

                // Ve thanh kiem 3D hien ra tu hu khong & thuc hien cu chem 8 frame
                int swordFrame;
                if (elapsed < 600L)
                {
                    swordFrame = (int)(elapsed * 4L / 600L); // f0..f3: mo cong hu khong -> gio cao kiem
                    if (swordFrame > 3) swordFrame = 3;
                }
                else
                {
                    long after = elapsed - 600L;
                    if (waves > 1 && after < (long)(waves - 1) * waveGap + 420L)
                    {
                        // Lap nhip chem f3..f5 cho tung dot trong 5 dot o Lv 99-100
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

                Image swFr = GetSwordFrame(sk.evoTier, swordFrame);
                int swSize = (sk.evoTier == 3) ? 195 : ((sk.evoTier == 2) ? 182 : 168);
                int sx = cx + faceDir * 24 - swSize / 2;
                int sy = cy - 42 - swSize / 2;
                if (swFr != null)
                {
                    g.drawImageScale(swFr, sx, sy, swSize, swSize, trans);
                }

                // Ve tung luong kiem khi 3D bay tu luoi kiem thang toi muc tieu (sk.tx, sk.ty)
                Image qiImg = GetSwordQiImg(sk.evoTier);
                if (qiImg != null)
                {
                    int originX = cx + faceDir * 36;
                    int originY = cy - 36;
                    int qiSize = (sk.evoTier == 3) ? 62 : ((sk.evoTier == 2) ? 54 : 50);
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
                            // Cung bay cong nhe tao hinh quat kiem khi cuc dep roi hoi tu trung muc tieu
                            double spread = (streams > 1) ? (((double)k / (streams - 1)) - 0.5) * 2.0 : 0.0;
                            double arcY = spread * 78.0 * System.Math.Sin(t * 3.1415926);
                            double arcX = -faceDir * System.Math.Abs(spread) * 22.0 * (1.0 - t);
                            int px = originX + (int)((sk.tx - originX) * t + arcX);
                            int py = originY + (int)((sk.ty - originY) * t + arcY);
                            g.drawImageScale(qiImg, px - qiSize / 2, py - qiSize / 2, qiSize, qiSize, trans);
                        }
                    }
                }

                string sLabel = "VẠN KIẾM QUY TÔNG (" + (waves * streams) + " KIẾM KHÍ)!";
                mFont.tahoma_7b_yellow.drawString(g, sLabel, cx, sy - 6, mFont.CENTER);
                return;
            }

            // 3-5. Cac Vo Hon con lai (giu nguyen tranh ve tay vh_sk_3..5.png)
            if (elapsed > 2800L)
            {
                activeSkills.Remove(c.charID);
                return;
            }
            Image skImg = GetVoHonSkillImg(vhId);
            if (skImg == null) return;

            int dir = (c.cdir == 0) ? 1 : c.cdir;
            int tr = (dir < 0) ? 2 : 0;
            int sz = 195;
            int drawX = cx - sz / 2;
            int drawY = cy - sz + 16;

            if (vhId == 3)
            {
                if (elapsed < 600L)
                {
                    double drop = elapsed / 600.0;
                    sz = (int)(150.0 + 60.0 * drop);
                    drawX = cx - sz / 2;
                    drawY = cy - sz + 16 + (int)(-170.0 * (1.0 - drop));
                }
                else
                {
                    long after = elapsed - 600L;
                    double decay = System.Math.Max(0.0, 1.0 - after / 700.0);
                    sz = 215 + (int)(System.Math.Sin(after * 0.01) * 6.0);
                    drawX = cx - sz / 2 + (int)(System.Math.Sin(after * 0.08) * 8.0 * decay);
                    drawY = cy - sz + 20 + (int)(System.Math.Cos(after * 0.09) * 5.0 * decay);
                }
                g.drawImageScale(skImg, drawX, drawY, sz, sz, tr);
            }
            else if (vhId == 4)
            {
                double pop = System.Math.Min(1.0, elapsed / 350.0);
                sz = (int)((90.0 + 100.0 * pop) * (1.0 + System.Math.Sin(elapsed * 0.012) * 0.05));
                drawX = cx - sz / 2;
                drawY = cy - 32 - sz / 2 + (int)(System.Math.Sin(elapsed * 0.008) * 4.0);
                g.drawImageScale(skImg, drawX, drawY, sz, sz, tr);
            }
            else if (vhId == 5)
            {
                double surge = System.Math.Min(1.0, elapsed / 380.0);
                sz = (int)(130.0 + 80.0 * surge);
                int fwd = (int)(dir * (16.0 + 28.0 * surge));
                drawX = cx + fwd - sz / 2 + (int)(System.Math.Sin(elapsed * 0.07) * 4.0);
                drawY = cy - 42 - sz / 2;
                g.drawImageScale(skImg, drawX, drawY, sz, sz, tr);
            }

            mFont titleFont = (vhId == 3) ? mFont.tahoma_7_red : mFont.tahoma_7b_yellow;
            titleFont.drawString(g, SKILL_TITLES[vhId], cx, drawY - 12, mFont.CENTER);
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
                    int drawX = c.cx - dir * 32 - size / 2;
                    int drawY = c.cy - 44 - size / 2 + bob;
                    g.drawImageScale(img, drawX, drawY, size, size, 0);
                }
            }

            PaintVoHonSkill(g, c, now);
            PaintAbsorbCeremony(g, c, now);
        }
    }
}

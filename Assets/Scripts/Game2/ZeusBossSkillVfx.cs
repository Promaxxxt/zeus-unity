using System;
using System.Collections.Generic;

namespace Game2
{
    public static class ZeusBossSkillVfx
    {
        private const int MAX_SKILL = 18;
        private const int FRAME_COUNT = 12;
        private const long FRAME_MS = 72L;

        private class BossAnim
        {
            public int bossId;
            public int targetId;
            public int skillType;
            public int bx, by;
            public int tx, ty;
            public int dir;
            public int lockFrame;
            public bool posLocked;
            public long startMs;
            public long durationMs;
            public bool shocked;
        }

        private class TargetAura
        {
            public int targetId;
            public int skillType;
            public long startMs;
            public long endMs;
        }

        private static readonly List<BossAnim> activeAnims = new List<BossAnim>();
        private static readonly List<TargetAura> activeAuras = new List<TargetAura>();
        private static readonly Image[,] skillFrames = new Image[MAX_SKILL + 1, FRAME_COUNT];
        private static readonly Image[,] effFrames = new Image[MAX_SKILL + 1, FRAME_COUNT];
        private static readonly bool[] skillLoaded = new bool[MAX_SKILL + 1];
        private static readonly bool[] effLoaded = new bool[MAX_SKILL + 1];
        private static int lastMapId = -9999;

        private static int FindGroundY(int x, int startY)
        {
            if (TileMap.pxh <= 0) return startY;
            int maxY = TileMap.pxh - 12;
            int sy = (startY < 24) ? 24 : startY;
            for (int y = sy; y <= maxY; y += 12)
            {
                if (TileMap.tileTypeAt(x, y, TileMap.T_TOP))
                {
                    return (y / 24) * 24;
                }
            }
            return startY;
        }

        private static bool IsGroundSkill(int skillType)
        {
            return skillType == 3 || skillType == 8 || skillType == 9 || skillType == 10
                || (skillType >= 13 && skillType <= 18);
        }

        private static void EnsureSkillLoaded(int skillType)
        {
            if (skillType < 1 || skillType > MAX_SKILL || skillLoaded[skillType]) return;
            skillLoaded[skillType] = true;
            for (int f = 0; f < FRAME_COUNT; f++)
            {
                skillFrames[skillType, f] = GameCanvas.loadImage("/BossSkill/bsk" + skillType + "_f" + f + ".png");
            }
        }

        private static void EnsureEffLoaded(int skillType)
        {
            if (skillType < 1 || skillType > MAX_SKILL || effLoaded[skillType]) return;
            effLoaded[skillType] = true;
            for (int f = 0; f < FRAME_COUNT; f++)
            {
                effFrames[skillType, f] = GameCanvas.loadImage("/BossSkill/bsk" + skillType + "_eff_f" + f + ".png");
            }
        }

        private static Char FindCharOrMe(int charId)
        {
            if (charId <= 0) return null;
            Char me = Char.myCharz();
            if (me != null && me.charID == charId) return me;
            return GameScr.findCharInMap(charId);
        }

        public static void AddTargetAura(int skillType, int targetId, int effMs)
        {
            if (skillType < 1 || skillType > MAX_SKILL || targetId <= 0 || effMs <= 0) return;
            EnsureEffLoaded(skillType);
            long now = mSystem.currentTimeMillis();
            for (int i = 0; i < activeAuras.Count; i++)
            {
                if (activeAuras[i].targetId == targetId && activeAuras[i].skillType == skillType)
                {
                    activeAuras[i].endMs = now + effMs;
                    return;
                }
            }
            TargetAura t = new TargetAura();
            t.targetId = targetId;
            t.skillType = skillType;
            t.startMs = now;
            t.endMs = now + effMs;
            if (activeAuras.Count > 48) activeAuras.RemoveAt(0);
            activeAuras.Add(t);
        }

        public static void OnBossSkillVfx(Message msg)
        {
            try
            {
                int bossId = msg.reader().readInt();
                int skillType = msg.reader().readUnsignedByte();
                int bx = msg.reader().readShort();
                int by = msg.reader().readShort();
                int tx = msg.reader().readShort();
                int ty = msg.reader().readShort();
                int targetId = msg.reader().readInt();
                int effMs = msg.reader().readShort();

                if (skillType >= 101 && skillType <= 100 + MAX_SKILL)
                {
                    AddTargetAura(skillType - 100, targetId, effMs);
                    return;
                }
                if (skillType < 1 || skillType > MAX_SKILL) return;

                EnsureSkillLoaded(skillType);

                BossAnim a = new BossAnim();
                a.bossId = bossId;
                a.targetId = targetId;
                a.skillType = skillType;
                a.bx = bx;
                a.by = by;
                a.tx = tx;
                a.ty = IsGroundSkill(skillType) ? FindGroundY(tx, ty) : ty;
                a.dir = (tx >= bx) ? 1 : -1;
                // Skill roi tu troi (8, 9, 13, 14, 16, 17, 18): bam X muc tieu f0..f3 (luon ep mat dat), f4 khoa cung.
                // Skill 15 (Dia Chan Dung Nham): khoa cung mat dat ngay tu dau, khong truot theo nguoi.
                a.lockFrame = (skillType == 8 || skillType == 9 || skillType == 13 || skillType == 14
                    || skillType == 16 || skillType == 17 || skillType == 18) ? 4 : 0;
                a.posLocked = (a.lockFrame <= 0);
                a.startMs = mSystem.currentTimeMillis();
                a.durationMs = FRAME_COUNT * FRAME_MS;
                a.shocked = false;

                if (activeAnims.Count > 36) activeAnims.RemoveAt(0);
                activeAnims.Add(a);

                if (targetId > 0 && effMs > 0)
                {
                    AddTargetAura(skillType, targetId, effMs);
                }
            }
            catch (Exception) { }
        }

        private static void DrawCentered(mGraphics g, Image img, int centerX, int centerY, int w, int h, int trans)
        {
            if (img == null || w <= 0 || h <= 0) return;
            int drawX = (trans != 0) ? (centerX + w / 2) : (centerX - w / 2);
            int drawY = centerY - h / 2;
            g.drawImageScale(img, drawX, drawY, w, h, trans);
        }

        public static void PaintWorldVfx(mGraphics g)
        {
            if (TileMap.mapID != lastMapId)
            {
                lastMapId = TileMap.mapID;
                activeAnims.Clear();
                activeAuras.Clear();
            }
            if (activeAnims.Count == 0 && activeAuras.Count == 0) return;

            g.translate(-GameScr.cmx, -GameScr.cmy);
            try
            {
                PaintWorldVfxInternal(g);
            }
            finally
            {
                g.translate(GameScr.cmx, GameScr.cmy);
            }
        }

        private static void PaintWorldVfxInternal(mGraphics g)
        {
            long now = mSystem.currentTimeMillis();

            // 1. Hieu ung trang thai bam tren than muc tieu (ha tam xuong cy - 16, gon 62x66)
            if (activeAuras.Count > 0)
            {
                for (int i = activeAuras.Count - 1; i >= 0; i--)
                {
                    TargetAura a = activeAuras[i];
                    if (now >= a.endMs)
                    {
                        activeAuras.RemoveAt(i);
                        continue;
                    }
                    Char targetChar = FindCharOrMe(a.targetId);
                    if (targetChar == null || targetChar.isDie || targetChar.cHP <= 0)
                    {
                        activeAuras.RemoveAt(i);
                        continue;
                    }
                    EnsureEffLoaded(a.skillType);
                    int ef = (int)(((now - a.startMs) / FRAME_MS) % FRAME_COUNT);
                    if (ef < 0) ef = 0;
                    Image eImg = effFrames[a.skillType, ef];
                    if (eImg != null)
                    {
                        DrawCentered(g, eImg, targetChar.cx, targetChar.cy - 16, 62, 66, 0);
                    }
                }
            }

            // 2. Hieu ung 18 chieu thuc chinh
            if (activeAnims.Count == 0) return;
            for (int i = activeAnims.Count - 1; i >= 0; i--)
            {
                BossAnim a = activeAnims[i];
                long elapsed = now - a.startMs;
                if (elapsed < 0L || elapsed >= a.durationMs)
                {
                    activeAnims.RemoveAt(i);
                    continue;
                }

                int fIdx = (int)(elapsed / FRAME_MS);
                if (fIdx < 0) fIdx = 0;
                if (fIdx >= FRAME_COUNT) fIdx = FRAME_COUNT - 1;

                if (!a.posLocked && a.lockFrame > 0)
                {
                    if (fIdx < a.lockFrame)
                    {
                        Char tChar = FindCharOrMe(a.targetId);
                        if (tChar != null && !tChar.isDie && tChar.cHP > 0)
                        {
                            a.tx = tChar.cx;
                            a.ty = FindGroundY(tChar.cx, tChar.cy);
                        }
                    }
                    else
                    {
                        a.posLocked = true;
                    }
                }

                if (fIdx >= 4 && !a.shocked)
                {
                    a.shocked = true;
                    GameScr.shock_scr = (a.skillType >= 13 || a.skillType == 7 || a.skillType == 8 || a.skillType == 12) ? 8 : 5;
                }

                Image img = skillFrames[a.skillType, fIdx];
                if (img == null) continue;

                int cx = a.bx;
                int cy = a.by;
                Char bossChar = FindCharOrMe(a.bossId);
                if (bossChar != null)
                {
                    cx = bossChar.cx;
                    cy = bossChar.cy;
                }

                int dir = (a.tx >= cx) ? 1 : -1;
                switch (a.skillType)
                {
                    case 3:  DrawCentered(g, img, a.tx, a.ty - 78, 168, 198, 0); break;
                    case 7:  DrawCentered(g, img, cx, cy - 30, 260, 260, 0); break;
                    case 8:  DrawCentered(g, img, a.tx, a.ty - 96, 220, 250, 0); break;
                    case 9:  DrawCentered(g, img, a.tx, a.ty - 115, 170, 270, 0); break;
                    case 10: DrawCentered(g, img, cx, FindGroundY(cx, cy) - 42, 250, 150, 0); break;
                    case 11: DrawCentered(g, img, a.tx, a.ty - 22, 165, 165, (dir >= 0) ? 0 : 2); break;
                    case 12: DrawCentered(g, img, cx, cy - 44, 280, 220, 0); break;
                    case 13: DrawCentered(g, img, a.tx, a.ty - 112, 190, 270, 0); break;
                    case 14: DrawCentered(g, img, a.tx, a.ty - 96, 240, 240, 0); break;
                    case 15: DrawCentered(g, img, a.tx, a.ty - 76, 250, 210, 0); break;
                    case 16: DrawCentered(g, img, a.tx, a.ty - 100, 230, 250, 0); break;
                    case 17: DrawCentered(g, img, a.tx, a.ty - 102, 210, 250, 0); break;
                    case 18: DrawCentered(g, img, a.tx, a.ty - 96, 270, 240, 0); break;
                    default:
                    {
                        int sz = 196;
                        int anchorX = cx + dir * (sz / 2 - 12);
                        int trans = (dir >= 0) ? 0 : 2;
                        DrawCentered(g, img, anchorX, cy - 22, sz, sz, trans);
                        break;
                    }
                }
            }
        }
    }
}

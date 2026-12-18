using System;
using System.Collections.Generic;

namespace Game3
{
    /// <summary>
    /// Hieu ung 18 ky nang Boss (Bo 1: 1..6 + Bo 2: 7..12 + Bo 3 Pro Bam-Khoa Cham Dat: 13..18)
    /// 12-frame lien tiep (14 FPS) + 18 aura trang thai bam 12-frame tren than muc tieu.
    /// Co che Pro (skill 8, 9, 13..18): bam sat muc tieu o frames 0..3, vua cham dat (frame 4) KHOA CUNG vi tri cham!
    /// </summary>
    public static class ZeusBossSkillVfx
    {
        private const int MAX_SKILL = 18;
        private const int FRAME_COUNT = 12;
        private const long FRAME_MS = 72L; // ~14 FPS

        private class BossAnim
        {
            public int bossId;
            public int targetId;
            public int skillType; // 1..18
            public int bx, by;
            public int tx, ty;
            public int dir;
            public int lockFrame; // > 0: bam target o frames < lockFrame, tu lockFrame tro di KHOA CUNG toa do cham dat
            public bool posLocked;
            public long startMs;
            public long durationMs;
            public bool shocked;
        }

        private class TargetAura
        {
            public int targetId;
            public int skillType; // 1..18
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

                // 101..118 = chi gan hieu ung bam cho muc tieu bi trung don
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
                a.ty = ty;
                a.dir = (tx >= bx) ? 1 : -1;
                // Skill roi tu tren xuong / moc tu dat (8, 9, 13..18): bam muc tieu o f0..f3, vua cham dat (f4) KHOA CUNG vi tri!
                a.lockFrame = (skillType == 8 || skillType == 9 || (skillType >= 13 && skillType <= 18)) ? 4 : 0;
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

            // 1. Hieu ung trang thai bam 12-frame tren than muc tieu (ca 18 skill, gom ca ban than Char.myCharz)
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
                        DrawCentered(g, eImg, targetChar.cx, targetChar.cy - 28, 78, 86, 0);
                    }
                }
            }

            // 2. Hieu ung 18 chieu thuc chinh 12-frame lien tiep (14 FPS)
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

                // Co che Pro: bam sat muc tieu truoc khi cham dat (f0..f3), vua cham dat (f4) KHOA CUNG vi tri!
                if (!a.posLocked && a.lockFrame > 0)
                {
                    if (fIdx < a.lockFrame)
                    {
                        Char tChar = FindCharOrMe(a.targetId);
                        if (tChar != null && !tChar.isDie && tChar.cHP > 0)
                        {
                            a.tx = tChar.cx;
                            a.ty = tChar.cy;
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
                    // Bo 1 special
                    case 3:  DrawCentered(g, img, a.tx, a.ty - 92, 168, 198, 0); break;
                    // Bo 2 (7..12)
                    case 7:  DrawCentered(g, img, cx, cy - 36, 260, 260, 0); break;
                    case 8:  DrawCentered(g, img, a.tx, a.ty - 96, 220, 250, 0); break;
                    case 9:  DrawCentered(g, img, a.tx, a.ty - 122, 170, 270, 0); break;
                    case 10: DrawCentered(g, img, cx, cy - 52, 250, 150, 0); break;
                    case 11: DrawCentered(g, img, a.tx, a.ty - 32, 165, 165, (dir >= 0) ? 0 : 2); break;
                    case 12: DrawCentered(g, img, cx, cy - 58, 280, 220, 0); break;
                    // Bo 3 Pro (13..18: Bam muc tieu f0..f3 -> Cham dat khoa cung vi tri f4..f11)
                    case 13: DrawCentered(g, img, a.tx, a.ty - 118, 190, 270, 0); break;
                    case 14: DrawCentered(g, img, a.tx, a.ty - 102, 240, 240, 0); break;
                    case 15: DrawCentered(g, img, a.tx, a.ty - 84,  250, 210, 0); break;
                    case 16: DrawCentered(g, img, a.tx, a.ty - 106, 230, 250, 0); break;
                    case 17: DrawCentered(g, img, a.tx, a.ty - 108, 210, 250, 0); break;
                    case 18: DrawCentered(g, img, a.tx, a.ty - 104, 270, 240, 0); break;
                    default: // Bo 1 (1, 2, 4, 5, 6)
                    {
                        int sz = 196;
                        int anchorX = cx + dir * (sz / 2 - 12);
                        int trans = (dir >= 0) ? 0 : 2;
                        DrawCentered(g, img, anchorX, cy - 30, sz, sz, trans);
                        break;
                    }
                }
            }
        }
    }
}

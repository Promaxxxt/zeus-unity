using System;
using System.Collections.Generic;

namespace Game1
{
    /// <summary>
    /// Hieu ung 12 ky nang Boss (Bo 1: 1..6 + Bo 2: 7..12) 12-frame lien tiep (14 FPS)
    /// + 12 hieu ung trang thai bam 12-frame tren than muc tieu.
    /// 100% ve bang anh sprite nen trong suot tu Assets/Resources/res/x1..x4/BossSkill/ (GameCanvas.loadImage).
    /// </summary>
    public static class ZeusBossSkillVfx
    {
        private const int MAX_SKILL = 12;
        private const int FRAME_COUNT = 12;
        private const long FRAME_MS = 72L; // ~14 FPS

        private class BossAnim
        {
            public int bossId;
            public int skillType; // 1..12
            public int bx, by;
            public int tx, ty;
            public int dir;
            public long startMs;
            public long durationMs;
            public bool shocked;
        }

        private class TargetAura
        {
            public int targetId;
            public int skillType; // 1..12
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
            if (activeAuras.Count > 40) activeAuras.RemoveAt(0);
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

                // 101..112 = chi gan hieu ung bam cho muc tieu phu bi lan
                if (skillType >= 101 && skillType <= 100 + MAX_SKILL)
                {
                    AddTargetAura(skillType - 100, targetId, effMs);
                    return;
                }
                if (skillType < 1 || skillType > MAX_SKILL) return;

                EnsureSkillLoaded(skillType);

                BossAnim a = new BossAnim();
                a.bossId = bossId;
                a.skillType = skillType;
                a.bx = bx;
                a.by = by;
                a.tx = tx;
                a.ty = ty;
                a.dir = (tx >= bx) ? 1 : -1;
                a.startMs = mSystem.currentTimeMillis();
                a.durationMs = FRAME_COUNT * FRAME_MS;
                a.shocked = false;

                if (activeAnims.Count > 32) activeAnims.RemoveAt(0);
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

            // 1. Hieu ung trang thai bam 12-frame tren than muc tieu (ca 12 skill, gom ca ban than Char.myCharz)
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

            // 2. Hieu ung 12 chieu thuc chinh 12-frame lien tiep (14 FPS)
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

                if (fIdx >= 4 && !a.shocked)
                {
                    a.shocked = true;
                    GameScr.shock_scr = (a.skillType == 7 || a.skillType == 8 || a.skillType == 12) ? 8 : 5;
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
                    case 3: // Than Phan Ket Gioi (bo 1) - cot sang tren muc tieu
                        DrawCentered(g, img, a.tx, a.ty - 92, 168, 198, 0);
                        break;
                    case 7: // Ho Den Hu Khong - sieu rong quanh tam Boss
                        DrawCentered(g, img, cx, cy - 36, 260, 260, 0);
                        break;
                    case 8: // Mua Thien Thach - lao tu troi xuong diem no (tx, ty)
                        DrawCentered(g, img, a.tx, a.ty - 96, 220, 250, 0);
                        break;
                    case 9: // Thien Loi Cuu Kiep - cot set cao choc troi tai (tx, ty)
                        DrawCentered(g, img, a.tx, a.ty - 122, 170, 270, 0);
                        break;
                    case 10: // Doc Vuc Tu Than - dam doc rong sat mat dat quanh Boss
                        DrawCentered(g, img, cx, cy - 52, 250, 150, 0);
                        break;
                    case 11: // Than Kiem Tram Khong - nhat chem gon sac ben tai muc tieu
                        DrawCentered(g, img, a.tx, a.ty - 32, 165, 165, (dir >= 0) ? 0 : 2);
                        break;
                    case 12: // Phuong Hoang Tai Sinh - doi canh lua sieu rong sau lung Boss
                        DrawCentered(g, img, cx, cy - 58, 280, 220, 0);
                        break;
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

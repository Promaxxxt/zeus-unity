using System;
using System.Collections.Generic;

namespace Game2
{
    public static class ZeusPlanetSkillVfx
    {
        private class SkillAnim
        {
            public int ownerId;
            public int skillId; // 0, 1, 6, 9, 10, 20, 22, 24
            public int sx, sy;
            public int tx, ty;
            public int dir; // 1 = right, -1 = left
            public long startMs;
            public long durationMs;
            public bool shocked;
        }

        private static readonly List<SkillAnim> activeAnims = new List<SkillAnim>();
        private static readonly Dictionary<int, long> hideDartUntil = new Dictionary<int, long>();
        private static readonly Dictionary<string, Image> texCache = new Dictionary<string, Image>();

        private static Image GetTex(int skillId, int frame)
        {
            string key = "sk" + skillId + "_f" + frame;
            Image img;
            if (texCache.TryGetValue(key, out img)) return img;
            img = GameCanvas.loadImage("/PlanetSkillVfx/" + key + ".png");
            if (img != null) texCache[key] = img;
            return img;
        }

        private static void DrawCentered(mGraphics g, Image img, int centerX, int centerY, int w, int h, int trans)
        {
            if (img == null) return;
            int drawX = (trans != 0) ? (centerX + w / 2) : (centerX - w / 2);
            int drawY = centerY - h / 2;
            g.drawImageScale(img, drawX, drawY, w, h, trans);
        }

        private static int ResolveTraiDatSkillId(Char c, int rawPaintId)
        {
            if (c != null && c.me && c.myskill != null && c.myskill.template != null)
            {
                int tid = c.myskill.template.id;
                if (tid == 0 || tid == 1 || tid == 6 || tid == 9 || tid == 10 || tid == 20 || tid == 22 || tid == 24)
                {
                    return tid;
                }
            }
            if (rawPaintId >= 0 && rawPaintId <= 6) return 0;      // Dam Dragon
            if (rawPaintId >= 7 && rawPaintId <= 13) return 1;     // Kamejoko
            if (rawPaintId >= 42 && rawPaintId <= 48) return 6;    // Thai Duong Ha San
            if (rawPaintId >= 63 && rawPaintId <= 69) return 9;    // Kaioken
            if (rawPaintId >= 70 && rawPaintId <= 76) return 10;   // Qua Cau Kenh Khi
            if (rawPaintId >= 128 && rawPaintId <= 134) return 20; // Dich Chuyen Tuc Thoi
            if (rawPaintId >= 142 && rawPaintId <= 148) return 22; // Thoi Mien
            return -1;
        }

        private static void ResolveTarget(Char c, int skillId, out int tx, out int ty)
        {
            int dir = (c.cdir < 0) ? -1 : 1;
            if (skillId == 6 || skillId == 9 || skillId == 20)
            {
                tx = c.cx;
                ty = c.cy;
                return;
            }
            if (c.mobFocus != null && c.mobFocus.status != 0 && c.mobFocus.status != 1)
            {
                tx = c.mobFocus.x;
                ty = c.mobFocus.y;
                return;
            }
            if (c.charFocus != null)
            {
                tx = c.charFocus.cx;
                ty = c.charFocus.cy;
                return;
            }
            int dist = (skillId == 0) ? 58 : ((skillId == 24) ? 210 : 150);
            tx = c.cx + dir * dist;
            ty = c.cy;
        }

        public static bool ShouldHideOldDart(Char c)
        {
            if (c == null) return false;
            long until;
            if (hideDartUntil.TryGetValue(c.charID, out until))
            {
                if (mSystem.currentTimeMillis() < until) return true;
            }
            return false;
        }

        public static void OnCharCastSkill(Char c, int rawPaintId)
        {
            if (c == null) return;
            int skId = ResolveTraiDatSkillId(c, rawPaintId);
            if (skId < 0) return;

            long now = mSystem.currentTimeMillis();
            for (int i = activeAnims.Count - 1; i >= 0; i--)
            {
                if (activeAnims[i].ownerId == c.charID && activeAnims[i].skillId == skId && now - activeAnims[i].startMs < 180L)
                {
                    return;
                }
            }

            int tx, ty;
            ResolveTarget(c, skId, out tx, out ty);
            int dir = (tx < c.cx) ? -1 : ((tx > c.cx) ? 1 : ((c.cdir < 0) ? -1 : 1));

            long dur = 640L;
            if (skId == 0) dur = 520L;
            else if (skId == 1) dur = 760L;
            else if (skId == 6) dur = 920L;
            else if (skId == 9) dur = 840L;
            else if (skId == 10) dur = 1450L;
            else if (skId == 20) dur = 620L;
            else if (skId == 22) dur = 960L;

            if (skId == 1 || skId == 10)
            {
                hideDartUntil[c.charID] = now + dur + 250L;
            }

            activeAnims.Add(new SkillAnim
            {
                ownerId = c.charID,
                skillId = skId,
                sx = c.cx,
                sy = c.cy,
                tx = tx,
                ty = ty,
                dir = dir,
                startMs = now,
                durationMs = dur,
                shocked = false
            });
            if (activeAnims.Count > 28) activeAnims.RemoveAt(0);
        }

        public static void OnCharSuperKame(Char c, Point targetDame, short timeDame)
        {
            if (c == null) return;
            long now = mSystem.currentTimeMillis();
            int dir = (c.cdir < 0) ? -1 : 1;
            int tx = (targetDame != null) ? targetDame.x : (c.cx + dir * 210);
            int ty = (targetDame != null) ? targetDame.y : c.cy;
            if (tx < c.cx) dir = -1;
            else if (tx > c.cx) dir = 1;

            long dur = (timeDame > 1200) ? (long)timeDame : 1450L;
            if (dur > 2400L) dur = 2400L;

            activeAnims.Add(new SkillAnim
            {
                ownerId = c.charID,
                skillId = 24,
                sx = c.cx,
                sy = c.cy,
                tx = tx,
                ty = ty,
                dir = dir,
                startMs = now,
                durationMs = dur,
                shocked = false
            });
            if (activeAnims.Count > 28) activeAnims.RemoveAt(0);
        }

        private static void TriggerShake(int worldX, int strength)
        {
            Char me = Char.myCharz();
            if (me != null && System.Math.Abs(me.cx - worldX) < 520 && GameScr.shock_scr < strength)
            {
                GameScr.shock_scr = strength;
            }
        }

        public static void PaintWorld(mGraphics g)
        {
            if (activeAnims.Count == 0) return;
            long now = mSystem.currentTimeMillis();

            for (int i = activeAnims.Count - 1; i >= 0; i--)
            {
                SkillAnim a = activeAnims[i];
                long el = now - a.startMs;
                if (el < 0L) continue;
                if (el >= a.durationMs)
                {
                    activeAnims.RemoveAt(i);
                    continue;
                }

                double p = (double)el / (double)a.durationMs;
                int frame = (int)(p * 4.0);
                if (frame < 0) frame = 0;
                if (frame > 3) frame = 3;

                Image img = GetTex(a.skillId, frame);
                if (img == null) continue;

                int trans = (a.dir < 0) ? 2 : 0;
                int sx = a.sx - GameScr.cmx;
                int sy = a.sy - GameScr.cmy;
                int tx = a.tx - GameScr.cmx;
                int ty = a.ty - GameScr.cmy;

                // Follow caster for self-centered skills (6, 9, 20)
                if (a.skillId == 6 || a.skillId == 9 || a.skillId == 20)
                {
                    Char me = Char.myCharz();
                    Char owner = (me != null && me.charID == a.ownerId) ? me : GameScr.findCharInMap(a.ownerId);
                    if (owner != null)
                    {
                        sx = owner.cx - GameScr.cmx;
                        sy = owner.cy - GameScr.cmy;
                    }
                }

                if (a.skillId == 0) // Dam Dragon
                {
                    if (frame == 0)
                    {
                        DrawCentered(g, img, sx + a.dir * 22, sy - 26, 86, 86, trans);
                    }
                    else if (frame == 1)
                    {
                        double u = System.Math.Min(1.0, (p - 0.25) / 0.25);
                        int px = (int)((sx + a.dir * 28) * (1.0 - u) + tx * u);
                        int py = (int)((sy - 26) * (1.0 - u) + (ty - 24) * u);
                        DrawCentered(g, img, px, py, 126, 126, trans);
                    }
                    else
                    {
                        DrawCentered(g, img, tx, ty - 24, 128, 128, 0);
                    }
                }
                else if (a.skillId == 1) // Kamejoko
                {
                    if (frame == 0)
                    {
                        DrawCentered(g, img, sx + a.dir * 24, sy - 26, 88, 88, 0);
                    }
                    else if (frame == 1)
                    {
                        double u = System.Math.Min(1.0, (p - 0.25) / 0.25);
                        int px = (int)((sx + a.dir * 42) * (1.0 - u) + tx * u);
                        int py = (int)((sy - 26) * (1.0 - u) + (ty - 24) * u);
                        DrawCentered(g, img, px, py, 146, 146, trans);
                    }
                    else if (frame == 2)
                    {
                        int px = (sx + tx) / 2 + a.dir * 20;
                        int py = (sy + ty) / 2 - 25;
                        DrawCentered(g, img, px, py, 152, 152, trans);
                        DrawCentered(g, img, tx, ty - 24, 156, 156, trans);
                    }
                    else
                    {
                        if (!a.shocked) { a.shocked = true; TriggerShake(a.tx, 2); }
                        DrawCentered(g, img, tx, ty - 24, 154, 154, 0);
                    }
                }
                else if (a.skillId == 6) // Thai Duong Ha San
                {
                    int sz = (int)(145.0 + p * 85.0);
                    DrawCentered(g, img, sx, sy - 34, sz, sz, 0);
                }
                else if (a.skillId == 9) // Kaioken
                {
                    int sz = (int)(134.0 + p * 22.0);
                    DrawCentered(g, img, sx, sy - 32, sz, sz, 0);
                }
                else if (a.skillId == 10) // Qua Cau Kenh Khi
                {
                    if (frame == 0)
                    {
                        DrawCentered(g, img, sx, sy - 104, 152, 152, 0);
                    }
                    else if (frame == 1)
                    {
                        double u = System.Math.Min(1.0, (p - 0.25) / 0.25);
                        int px = (int)(sx * (1.0 - u) + tx * u);
                        int py = (int)((sy - 106) * (1.0 - u) + (ty - 42) * u);
                        DrawCentered(g, img, px, py, 188, 188, 0);
                    }
                    else if (frame == 2)
                    {
                        if (!a.shocked) { a.shocked = true; TriggerShake(a.tx, 4); }
                        DrawCentered(g, img, tx, ty - 34, 226, 226, 0);
                    }
                    else
                    {
                        DrawCentered(g, img, tx, ty - 36, 244, 244, 0);
                    }
                }
                else if (a.skillId == 20) // Dich Chuyen Tuc Thoi
                {
                    DrawCentered(g, img, sx, sy - 30, 134, 134, 0);
                }
                else if (a.skillId == 22) // Thoi Mien
                {
                    int sz = (int)(132.0 + p * 26.0);
                    DrawCentered(g, img, tx, ty - 28, sz, sz, 0);
                }
                else if (a.skillId == 24) // Super Kamejoko
                {
                    if (frame == 0)
                    {
                        DrawCentered(g, img, sx + a.dir * 32, sy - 30, 148, 148, 0);
                    }
                    else if (frame == 1)
                    {
                        int midX = (sx + tx) / 2;
                        int midY = (sy + ty) / 2 - 28;
                        DrawCentered(g, img, sx + a.dir * 66, sy - 28, 188, 188, trans);
                        DrawCentered(g, img, midX, midY, 198, 198, trans);
                    }
                    else if (frame == 2)
                    {
                        if (!a.shocked) { a.shocked = true; TriggerShake(a.tx, 5); }
                        int midX = (sx + tx) / 2;
                        int midY = (sy + ty) / 2 - 28;
                        DrawCentered(g, img, midX, midY, 206, 206, trans);
                        DrawCentered(g, img, tx, ty - 28, 224, 224, trans);
                    }
                    else
                    {
                        DrawCentered(g, img, tx, ty - 30, 252, 252, 0);
                    }
                }
            }
        }
    }
}

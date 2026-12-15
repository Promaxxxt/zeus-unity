using System;
using System.Collections.Generic;

namespace Game1
{
    public static class ZeusPlanetSkillVfx
    {
        private class SkillAnim
        {
            public int ownerId;
            public int skillId;
            public int sx, sy;
            public int tx, ty;
            public int dir;
            public long startMs;
            public long durationMs;
            public bool shocked;
        }

        private static readonly List<SkillAnim> activeAnims = new List<SkillAnim>();
        private static readonly Dictionary<int, long> hideDartUntil = new Dictionary<int, long>();
        private static readonly Dictionary<string, Image> texCache = new Dictionary<string, Image>();
        private static readonly HashSet<string> requestedKeys = new HashSet<string>();
        private static readonly HashSet<string> missingKeys = new HashSet<string>();

        private static int GetZoom()
        {
            int z = mGraphics.zoomLevel;
            if (z < 1) z = 1;
            if (z > 4) z = 4;
            return z;
        }

        private static string RmsKey(int z, string key)
        {
            return "psvfx1_x" + z + "_" + key;
        }

        private static void RequestFromServer(int z, string key)
        {
            string full = z + "_" + key;
            if (requestedKeys.Contains(full) || missingKeys.Contains(full)) return;
            requestedKeys.Add(full);
            try
            {
                Message msg = new Message((sbyte)126);
                msg.writer().writeByte((sbyte)20);
                msg.writer().writeByte((sbyte)z);
                msg.writer().writeUTF(key);
                Session_ME.gI().sendMessage(msg);
                msg.cleanup();
            }
            catch (Exception) { }
        }

        public static void OnServerImage(Message msg)
        {
            try
            {
                int z = msg.reader().readByte();
                string key = msg.reader().readUTF();
                int exists = msg.reader().readByte();
                string full = z + "_" + key;
                if (exists == 1)
                {
                    int len = msg.reader().readInt();
                    if (len > 0 && len <= 65000)
                    {
                        sbyte[] raw = new sbyte[len];
                        msg.reader().read(ref raw, 0, len);
                        Image img = Image.createImage(raw, 0, raw.Length);
                        if (img != null)
                        {
                            texCache[full] = img;
                            try { Rms.saveRMS(RmsKey(z, key), raw); } catch (Exception) { }
                        }
                    }
                }
                else
                {
                    missingKeys.Add(full);
                }
            }
            catch (Exception) { }
        }

        private static Image GetTex(int skillId, int frame)
        {
            int z = GetZoom();
            string key = "sk" + skillId + "_f" + frame;
            string full = z + "_" + key;
            Image img;
            if (texCache.TryGetValue(full, out img)) return img;
            if (missingKeys.Contains(full)) return null;

            // 1. Check local RMS cache first (0ms)
            try
            {
                sbyte[] cached = Rms.loadRMS(RmsKey(z, key));
                if (cached != null && cached.Length > 0)
                {
                    img = Image.createImage(cached, 0, cached.Length);
                    if (img != null)
                    {
                        texCache[full] = img;
                        return img;
                    }
                }
            }
            catch (Exception) { }

            // 2. Request from ZeusServer asynchronously
            RequestFromServer(z, key);
            return null;
        }

        public static bool HasAllFramesReady(int skillId)
        {
            for (int f = 0; f < 4; f++)
            {
                if (GetTex(skillId, f) == null) return false;
            }
            return true;
        }

        private static void PrewarmSkill(int skillId)
        {
            for (int f = 0; f < 4; f++) GetTex(skillId, f);
        }

        private static void DrawCentered(mGraphics g, Image img, int centerX, int centerY, int w, int h, int trans)
        {
            if (img == null) return;
            int drawX = (trans != 0) ? (centerX + w / 2) : (centerX - w / 2);
            int drawY = centerY - h / 2;
            g.drawImageScale(img, drawX, drawY, w, h, trans);
        }

        private static int ResolveSkillId(Char c, int rawPaintId)
        {
            if (c != null && c.me && c.myskill != null && c.myskill.template != null)
            {
                int tid = c.myskill.template.id;
                if (tid >= 0 && tid <= 29) return tid;
            }
            if (rawPaintId >= 0 && rawPaintId <= 6) return 0;      // Dam Dragon
            if (rawPaintId >= 7 && rawPaintId <= 13) return 1;     // Kamejoko
            if (rawPaintId >= 14 && rawPaintId <= 20) return 2;    // Dam Demon
            if (rawPaintId >= 21 && rawPaintId <= 27) return 3;    // Masenko
            if (rawPaintId >= 28 && rawPaintId <= 34) return 4;    // Dam Galick
            if (rawPaintId >= 35 && rawPaintId <= 41) return 5;    // Antomic
            if (rawPaintId >= 42 && rawPaintId <= 48) return 6;    // Thai Duong Ha San
            if (rawPaintId >= 49 && rawPaintId <= 55) return 7;    // Tri Thuong
            if (rawPaintId >= 56 && rawPaintId <= 62) return 8;    // Tai Tao Nang Luong
            if (rawPaintId >= 63 && rawPaintId <= 69) return 9;    // Kaioken
            if (rawPaintId >= 70 && rawPaintId <= 76) return 10;   // Qua Cau Kenh Khi
            if (rawPaintId >= 77 && rawPaintId <= 83) return 11;   // Makankosappo
            if (rawPaintId >= 84 && rawPaintId <= 90) return 12;   // De Trung
            if (rawPaintId >= 91 && rawPaintId <= 97) return 13;   // Bien Khi
            if (rawPaintId >= 98 && rawPaintId <= 104) return 14;  // Tu Phat No
            if (rawPaintId >= 107 && rawPaintId <= 113) return 17; // Lien Hoan
            if (rawPaintId >= 114 && rawPaintId <= 120) return 18; // Socola
            if (rawPaintId >= 121 && rawPaintId <= 127) return 19; // Khien Nang Luong
            if (rawPaintId >= 128 && rawPaintId <= 134) return 20; // Dich Chuyen Tuc Thoi
            if (rawPaintId >= 135 && rawPaintId <= 141) return 21; // Huyt Sao
            if (rawPaintId >= 142 && rawPaintId <= 148) return 22; // Thoi Mien
            if (rawPaintId >= 149 && rawPaintId <= 155) return 23; // Troi
            return -1;
        }

        private static bool IsSelfSkill(int skId)
        {
            return skId == 6 || skId == 7 || skId == 8 || skId == 9 || skId == 12 || skId == 13
                || skId == 14 || skId == 19 || skId == 20 || skId == 21 || skId == 27 || skId == 28 || skId == 29;
        }

        private static bool IsBeamSkill(int skId)
        {
            return skId == 1 || skId == 3 || skId == 5 || skId == 11 || skId == 17 || skId == 24 || skId == 25;
        }

        private static bool IsMeleeSkill(int skId)
        {
            return skId == 0 || skId == 2 || skId == 4;
        }

        private static bool IsDartSkill(int skId)
        {
            return skId == 1 || skId == 3 || skId == 5 || skId == 10 || skId == 11 || skId == 17;
        }

        private static void ResolveTarget(Char c, int skillId, out int tx, out int ty)
        {
            int dir = (c.cdir < 0) ? -1 : 1;
            if (IsSelfSkill(skillId))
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
            int dist = IsMeleeSkill(skillId) ? 58 : ((skillId >= 24 && skillId <= 26) ? 210 : 150);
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
            int skId = ResolveSkillId(c, rawPaintId);
            if (skId < 0) return;

            PrewarmSkill(skId);
            if (!HasAllFramesReady(skId)) return;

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

            long dur = 720L;
            if (IsMeleeSkill(skId)) dur = 520L;
            else if (skId == 10 || skId == 14) dur = 1450L;
            else if (skId == 6 || skId == 22 || skId == 23) dur = 940L;
            else if (skId == 9 || skId == 13 || skId == 19) dur = 860L;
            else if (skId == 20) dur = 620L;

            if (IsDartSkill(skId))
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

        public static bool TryPlaySpecialSkill(Char c, int skId, Point targetDame, short timeDame)
        {
            if (c == null) return false;
            PrewarmSkill(skId);
            if (!HasAllFramesReady(skId)) return false;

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
            return true;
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

                if (IsSelfSkill(a.skillId))
                {
                    Char me = Char.myCharz();
                    Char owner = (me != null && me.charID == a.ownerId) ? me : GameScr.findCharInMap(a.ownerId);
                    if (owner != null)
                    {
                        sx = owner.cx - GameScr.cmx;
                        sy = owner.cy - GameScr.cmy;
                    }
                }

                if (IsMeleeSkill(a.skillId))
                {
                    if (frame == 0) DrawCentered(g, img, sx + a.dir * 22, sy - 26, 86, 86, trans);
                    else if (frame == 1)
                    {
                        double u = System.Math.Min(1.0, (p - 0.25) / 0.25);
                        int px = (int)((sx + a.dir * 28) * (1.0 - u) + tx * u);
                        int py = (int)((sy - 26) * (1.0 - u) + (ty - 24) * u);
                        DrawCentered(g, img, px, py, 126, 126, trans);
                    }
                    else DrawCentered(g, img, tx, ty - 24, 128, 128, 0);
                }
                else if (a.skillId == 24 || a.skillId == 25) // Super Kame / Lien Hoan Chuong
                {
                    if (frame == 0) DrawCentered(g, img, sx + a.dir * 32, sy - 30, 148, 148, 0);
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
                    else DrawCentered(g, img, tx, ty - 30, 252, 252, 0);
                }
                else if (IsBeamSkill(a.skillId))
                {
                    if (frame == 0) DrawCentered(g, img, sx + a.dir * 24, sy - 26, 88, 88, 0);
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
                else if (a.skillId == 10) // Qua Cau Kenh Khi
                {
                    if (frame == 0) DrawCentered(g, img, sx, sy - 104, 152, 152, 0);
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
                    else DrawCentered(g, img, tx, ty - 36, 244, 244, 0);
                }
                else if (a.skillId == 6 || a.skillId == 14) // Thai Duong Ha San / Tu Phat No
                {
                    if (a.skillId == 14 && frame == 2 && !a.shocked) { a.shocked = true; TriggerShake(a.sx, 5); }
                    int sz = (int)(150.0 + p * 95.0);
                    DrawCentered(g, img, sx, sy - 34, sz, sz, 0);
                }
                else if (IsSelfSkill(a.skillId)) // Kaioken, Dich Chuyen, Tri Thuong, Khien, Bien Khi, etc.
                {
                    int sz = (int)(134.0 + p * 22.0);
                    DrawCentered(g, img, sx, sy - 32, sz, sz, 0);
                }
                else // Target CC/AoE: Thoi Mien (22), Troi (23), Socola (18), Ma Phong Ba (26)
                {
                    int sz = (int)((a.skillId == 26 ? 175.0 : 134.0) + p * 28.0);
                    DrawCentered(g, img, tx, ty - 28, sz, sz, 0);
                }
            }
        }
    }
}

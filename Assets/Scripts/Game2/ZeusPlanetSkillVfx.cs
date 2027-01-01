using System;
using System.Collections.Generic;

namespace Game2
{
    public static class ZeusPlanetSkillVfx
    {
        private class SkillAnim
        {
            public int ownerId;
            public int skillId;
            public int level; // 1..7
            public int sx, sy;
            public int tx, ty;
            public int dir; // 1 = right, -1 = left
            public long startMs;
            public long durationMs;
            public bool isChargeOnly;
            public bool shocked;
        }

        private static readonly List<SkillAnim> activeAnims = new List<SkillAnim>();
        private static readonly Dictionary<int, long> hideDartUntil = new Dictionary<int, long>();
        private static readonly Dictionary<int, long> hideBodyEffUntil = new Dictionary<int, long>();

        public static void PruneStale()
        {
            long now = mSystem.currentTimeMillis();
            if (hideDartUntil.Count > 16)
            {
                List<int> drop = new List<int>();
                foreach (var kv in hideDartUntil) if (kv.Value < now) drop.Add(kv.Key);
                for (int i = 0; i < drop.Count; i++) hideDartUntil.Remove(drop[i]);
            }
            if (hideBodyEffUntil.Count > 16)
            {
                List<int> drop = new List<int>();
                foreach (var kv in hideBodyEffUntil) if (kv.Value < now) drop.Add(kv.Key);
                for (int i = 0; i < drop.Count; i++) hideBodyEffUntil.Remove(drop[i]);
            }
        }
        private static readonly Dictionary<string, Image> texCache = new Dictionary<string, Image>();
        private static readonly HashSet<string> requestedKeys = new HashSet<string>();
        private static readonly HashSet<string> missingKeys = new HashSet<string>();

        private static long lastNewAtkSendMs = 0L;
        private static int prewarmIdx = 0;
        private static long lastPrewarmMs = 0L;
        private static readonly int[] PREWARM_ORDER = new int[]
        {
            0, 1, 6, 9, 10, 20, 22, 24, 8, 19,
            2, 3, 7, 11, 12, 17, 18, 26,
            4, 5, 13, 14, 21, 23, 25
        };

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

            RequestFromServer(z, key);
            return null;
        }

        private static void TickAutoPrewarm(long now)
        {
            if (prewarmIdx >= PREWARM_ORDER.Length * 4) return;
            if (Char.myCharz() == null) return;
            if (now - lastPrewarmMs < 85L) return;
            lastPrewarmMs = now;
            for (int step = 0; step < 2 && prewarmIdx < PREWARM_ORDER.Length * 4; step++)
            {
                int skId = PREWARM_ORDER[prewarmIdx / 4];
                int fr = prewarmIdx % 4;
                GetTex(skId, fr);
                prewarmIdx++;
            }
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
            if (img == null || w <= 0 || h <= 0) return;
            int drawX = (trans != 0) ? (centerX + w / 2) : (centerX - w / 2);
            int drawY = centerY - h / 2;
            g.drawImageScale(img, drawX, drawY, w, h, trans);
        }

        // Draws a horizontal beam sprite anchored strictly from startX to endX without gaps
        private static void DrawBeamSpan(mGraphics g, Image img, int startX, int endX, int centerY, int beamH, int dir)
        {
            if (img == null || beamH <= 0) return;
            int spanW = System.Math.Abs(endX - startX);
            if (spanW < 64) spanW = 64;
            int drawY = centerY - beamH / 2;
            if (dir >= 0)
            {
                g.drawImageScale(img, startX, drawY, spanW, beamH, 0);
            }
            else
            {
                // When flipped horizontally (trans = 2), mGraphics draws from drawX going left by spanW
                g.drawImageScale(img, startX, drawY, spanW, beamH, 2);
            }
        }

        public static bool AllowSendNewAttack(short idTemplateSkill)
        {
            long now = mSystem.currentTimeMillis();
            if (now - lastNewAtkSendMs < 950L) return false;
            Char me = Char.myCharz();
            if (me != null && me.myskill != null)
            {
                if (now - me.myskill.lastTimeUseThisSkill < me.myskill.coolDown) return false;
            }
            lastNewAtkSendMs = now;
            return true;
        }

        private static int ResolveSkillId(Char c, int rawPaintId)
        {
            if (c != null && c.me && c.myskill != null && c.myskill.template != null)
            {
                int tid = c.myskill.template.id;
                if (tid >= 0 && tid <= 29) return tid;
            }
            if (rawPaintId >= 0 && rawPaintId <= 6) return 0;
            if (rawPaintId >= 7 && rawPaintId <= 13) return 1;
            if (rawPaintId >= 14 && rawPaintId <= 20) return 2;
            if (rawPaintId >= 21 && rawPaintId <= 27) return 3;
            if (rawPaintId >= 28 && rawPaintId <= 34) return 4;
            if (rawPaintId >= 35 && rawPaintId <= 41) return 5;
            if (rawPaintId >= 42 && rawPaintId <= 48) return 6;
            if (rawPaintId >= 49 && rawPaintId <= 55) return 7;
            if (rawPaintId >= 56 && rawPaintId <= 62) return 8;
            if (rawPaintId >= 63 && rawPaintId <= 69) return 9;
            if (rawPaintId >= 70 && rawPaintId <= 76) return 10;
            if (rawPaintId >= 77 && rawPaintId <= 83) return 11;
            if (rawPaintId >= 84 && rawPaintId <= 90) return 12;
            if (rawPaintId >= 91 && rawPaintId <= 97) return 13;
            if (rawPaintId >= 98 && rawPaintId <= 104) return 14;
            if (rawPaintId >= 107 && rawPaintId <= 113) return 17;
            if (rawPaintId >= 114 && rawPaintId <= 120) return 18;
            if (rawPaintId >= 121 && rawPaintId <= 127) return 19;
            if (rawPaintId >= 128 && rawPaintId <= 134) return 20;
            if (rawPaintId >= 135 && rawPaintId <= 141) return 21;
            if (rawPaintId >= 142 && rawPaintId <= 148) return 22;
            if (rawPaintId >= 149 && rawPaintId <= 155) return 23;
            return -1;
        }

        private static int ResolveSkillLevel(Char c, int rawPaintId)
        {
            if (c != null && c.me && c.myskill != null && c.myskill.point >= 1)
            {
                return System.Math.Min(7, c.myskill.point);
            }
            if (rawPaintId >= 0) return (rawPaintId % 7) + 1;
            return 4;
        }

        private static bool IsSelfSkill(int skId)
        {
            return skId == 6 || skId == 7 || skId == 8 || skId == 9 || skId == 12 || skId == 13
                || skId == 14 || skId == 19 || skId == 20 || skId == 21 || skId == 27 || skId == 28 || skId == 29;
        }

        private static bool IsEnergyOrbSkill(int skId)
        {
            return skId == 1 || skId == 3 || skId == 5;
        }

        private static bool IsBeamSkill(int skId)
        {
            return skId == 11 || skId == 24 || skId == 25;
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
            int dist = IsMeleeSkill(skillId) ? 58 : ((skillId >= 24 && skillId <= 26) ? 210 : 155);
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

        public static bool ShouldHideOldSkillBodyEff(Char c)
        {
            if (c == null) return false;
            long until;
            if (hideBodyEffUntil.TryGetValue(c.charID, out until))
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
            long minRepeatMs = (skId == 17) ? 90L : 180L;
            for (int i = activeAnims.Count - 1; i >= 0; i--)
            {
                if (activeAnims[i].ownerId == c.charID && activeAnims[i].skillId == skId && !activeAnims[i].isChargeOnly && now - activeAnims[i].startMs < minRepeatMs)
                {
                    return;
                }
            }

            int tx, ty;
            ResolveTarget(c, skId, out tx, out ty);
            int dir = (tx < c.cx) ? -1 : ((tx > c.cx) ? 1 : ((c.cdir < 0) ? -1 : 1));
            int lv = ResolveSkillLevel(c, rawPaintId);

            long dur = 720L;
            if (IsMeleeSkill(skId)) dur = 500L;
            else if (skId == 17) dur = 340L;
            else if (skId == 10 || skId == 14) dur = 1400L;
            else if (skId == 6 || skId == 22 || skId == 23) dur = 920L;
            else if (skId == 9 || skId == 13 || skId == 19) dur = 860L;
            else if (skId == 20) dur = 600L;

            hideBodyEffUntil[c.charID] = now + dur + 180L;
            if (IsDartSkill(skId))
            {
                hideDartUntil[c.charID] = now + dur + 350L;
            }

            activeAnims.Add(new SkillAnim
            {
                ownerId = c.charID,
                skillId = skId,
                level = lv,
                sx = c.cx,
                sy = c.cy,
                tx = tx,
                ty = ty,
                dir = dir,
                startMs = now,
                durationMs = dur,
                isChargeOnly = false,
                shocked = false
            });
            if (activeAnims.Count > 28) activeAnims.RemoveAt(0);
        }

        public static bool TryPlaySpecialCharge(Char c, int skId, short timeGong)
        {
            if (c == null) return false;
            PrewarmSkill(skId);
            if (!HasAllFramesReady(skId)) return false;

            long now = mSystem.currentTimeMillis();
            for (int i = activeAnims.Count - 1; i >= 0; i--)
            {
                if (activeAnims[i].ownerId == c.charID && activeAnims[i].skillId == skId)
                {
                    activeAnims.RemoveAt(i);
                }
            }

            long dur = (timeGong > 350) ? (long)timeGong : 900L;
            if (dur > 2500L) dur = 2500L;
            int lv = ResolveSkillLevel(c, -1);
            int dir = (c.cdir < 0) ? -1 : 1;
            hideBodyEffUntil[c.charID] = now + dur + 200L;

            activeAnims.Add(new SkillAnim
            {
                ownerId = c.charID,
                skillId = skId,
                level = lv,
                sx = c.cx,
                sy = c.cy,
                tx = c.cx + dir * 200,
                ty = c.cy,
                dir = dir,
                startMs = now,
                durationMs = dur,
                isChargeOnly = true,
                shocked = false
            });
            return true;
        }

        public static bool TryPlaySpecialSkill(Char c, int skId, Point targetDame, short timeDame)
        {
            if (c == null) return false;
            PrewarmSkill(skId);
            if (!HasAllFramesReady(skId)) return false;

            long now = mSystem.currentTimeMillis();
            // Clear charge-only anim and prevent double-firing duplicate within 600ms
            for (int i = activeAnims.Count - 1; i >= 0; i--)
            {
                if (activeAnims[i].ownerId == c.charID && activeAnims[i].skillId == skId)
                {
                    if (activeAnims[i].isChargeOnly)
                    {
                        activeAnims.RemoveAt(i);
                    }
                    else if (now - activeAnims[i].startMs < 600L)
                    {
                        return true;
                    }
                }
            }

            int dir = (c.cdir < 0) ? -1 : 1;
            int tx = (targetDame != null) ? targetDame.x : (c.cx + dir * 210);
            int ty = (targetDame != null) ? targetDame.y : c.cy;
            if (tx < c.cx) dir = -1;
            else if (tx > c.cx) dir = 1;

            long dur = (timeDame > 1000) ? (long)timeDame : 1400L;
            if (dur > 2400L) dur = 2400L;
            int lv = ResolveSkillLevel(c, -1);
            hideBodyEffUntil[c.charID] = now + dur + 200L;

            activeAnims.Add(new SkillAnim
            {
                ownerId = c.charID,
                skillId = skId,
                level = lv,
                sx = c.cx,
                sy = c.cy,
                tx = tx,
                ty = ty,
                dir = dir,
                startMs = now,
                durationMs = dur,
                isChargeOnly = false,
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
            long now = mSystem.currentTimeMillis();
            TickAutoPrewarm(now);
            if (activeAnims.Count == 0) return;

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
                double lvScale = 0.78 + (double)(System.Math.Max(1, System.Math.Min(7, a.level)) - 1) * 0.08;
                int trans = (a.dir < 0) ? 2 : 0;

                // Track live caster position for anchored beams, charges & self-skills
                int worldSx = a.sx;
                int worldSy = a.sy;
                Char me = Char.myCharz();
                Char owner = (me != null && me.charID == a.ownerId) ? me : GameScr.findCharInMap(a.ownerId);
                if (owner != null && (a.isChargeOnly || IsSelfSkill(a.skillId) || IsBeamSkill(a.skillId) || (IsEnergyOrbSkill(a.skillId) && p < 0.16)))
                {
                    worldSx = owner.cx;
                    worldSy = owner.cy;
                    if (IsEnergyOrbSkill(a.skillId)) { a.sx = owner.cx; a.sy = owner.cy; }
                }

                int sx = worldSx - GameScr.cmx;
                int sy = worldSy - GameScr.cmy;
                int tx = a.tx - GameScr.cmx;
                int ty = a.ty - GameScr.cmy;
                int handX = sx + a.dir * 16;
                int handY = sy - 16;

                // Dedicated Charge Phase (e.g., Super Kamejoko timeGong)
                if (a.isChargeOnly)
                {
                    Image cImg = GetTex(a.skillId, 0);
                    if (cImg != null)
                    {
                        double pulse = 0.75 + 0.35 * p + 0.08 * System.Math.Sin(el * 0.025);
                        int csz = (int)(118.0 * lvScale * pulse);
                        DrawCentered(g, cImg, handX, handY, csz, csz, 0);
                    }
                    continue;
                }

                int frame = (int)(p * 4.0);
                if (frame < 0) frame = 0;
                if (frame > 3) frame = 3;
                Image img = GetTex(a.skillId, frame);
                if (img == null) continue;

                if (IsMeleeSkill(a.skillId)) // Dragon (0), Demon (2), Galick (4) - ha thap ngang tam dam/than
                {
                    int meleeY = sy - 14;
                    int hitY = ty - 14;
                    if (frame == 0)
                    {
                        int sz = (int)(62.0 * lvScale);
                        DrawCentered(g, img, handX, meleeY, sz, sz, trans);
                    }
                    else if (frame == 1)
                    {
                        double u = System.Math.Min(1.0, (p - 0.25) / 0.25);
                        int px = (int)(handX * (1.0 - u) + tx * u);
                        int py = (int)(meleeY * (1.0 - u) + hitY * u);
                        int sz = (int)(84.0 * lvScale);
                        DrawCentered(g, img, px, py, sz, sz, trans);
                    }
                    else
                    {
                        int sz = (int)(90.0 * lvScale);
                        DrawCentered(g, img, tx, hitY, sz, sz, 0);
                    }
                }
                else if (a.skillId == 17) // Lien Hoan - don lien tuc gon ghe, khong keo dan dai
                {
                    int meleeY = sy - 14;
                    int hitY = ty - 14;
                    Image f0 = GetTex(a.skillId, 0);
                    Image f1 = GetTex(a.skillId, 1);
                    Image f2 = GetTex(a.skillId, 2);
                    Image f3 = GetTex(a.skillId, 3);
                    if (p < 0.25)
                    {
                        int sz = (int)(58.0 * lvScale);
                        DrawCentered(g, f0, handX, meleeY, sz, sz, trans);
                    }
                    else if (p < 0.72)
                    {
                        double u = (p - 0.25) / 0.47;
                        int px = (int)(handX + (tx - handX) * u);
                        int py = (int)(meleeY + (hitY - meleeY) * u);
                        int jx = (int)(System.Math.Sin(el * 0.09) * 8.0);
                        int jy = (int)(System.Math.Cos(el * 0.11) * 6.0);
                        int strikeSz = (int)(74.0 * lvScale);
                        int hitSz = (int)(68.0 * lvScale);
                        DrawCentered(g, f1 != null ? f1 : f0, px, py, strikeSz, strikeSz, trans);
                        DrawCentered(g, f2 != null ? f2 : f0, tx + jx, hitY + jy, hitSz, hitSz, trans);
                    }
                    else
                    {
                        int boomSz = (int)(86.0 * lvScale);
                        DrawCentered(g, f3 != null ? f3 : f0, tx, hitY, boomSz, boomSz, 0);
                    }
                }
                else if (a.skillId == 24 || a.skillId == 25) // Super Kamejoko / Lien Hoan Chuong
                {
                    int beamY = handY;
                    int endX = (System.Math.Abs(tx - handX) < 90) ? (handX + a.dir * 190) : tx;
                    if (p < 0.78)
                    {
                        double grow = System.Math.Min(1.0, p / 0.22);
                        int curEndX = (int)(handX + (endX - handX) * grow);
                        int beamH = (int)(112.0 * lvScale * (0.92 + 0.12 * System.Math.Sin(el * 0.03)));
                        Image f0 = GetTex(a.skillId, 0);
                        Image f1 = GetTex(a.skillId, 1);
                        Image f2 = GetTex(a.skillId, 2);
                        DrawBeamSpan(g, f1, handX, curEndX, beamY, beamH, a.dir);
                        int coreSz = (int)(96.0 * lvScale);
                        DrawCentered(g, f0, handX, beamY, coreSz, coreSz, 0);
                        int headSz = (int)(138.0 * lvScale);
                        DrawCentered(g, f2, curEndX, beamY, headSz, headSz, trans);
                        if (grow >= 0.95 && !a.shocked) { a.shocked = true; TriggerShake(a.tx, 5); }
                    }
                    else
                    {
                        int boomSz = (int)(210.0 * lvScale * (0.95 + (p - 0.78) * 0.6));
                        DrawCentered(g, GetTex(a.skillId, 3), endX, beamY, boomSz, boomSz, 0);
                    }
                }
                else if (IsEnergyOrbSkill(a.skillId)) // Kamejoko (1), Masenko (3), Antomic (5)
                {
                    int targetY = ty - 16;
                    Image f0 = GetTex(a.skillId, 0);
                    Image f2 = GetTex(a.skillId, 2);
                    Image f3 = GetTex(a.skillId, 3);
                    if (p < 0.16)
                    {
                        double tCharge = p / 0.16;
                        int sz = (int)((40.0 + 28.0 * tCharge) * lvScale);
                        DrawCentered(g, f0, handX, handY, sz, sz, 0);
                    }
                    else if (p < 0.72)
                    {
                        double u = (p - 0.16) / 0.56;
                        u = u * (0.85 + 0.15 * u);
                        int px = (int)(handX + (tx - handX) * u);
                        int py = (int)(handY + (targetY - handY) * u);
                        double pulse = 0.94 + 0.10 * System.Math.Sin(el * 0.045);

                        double uTail2 = System.Math.Max(0.0, u - 0.14);
                        double uTail1 = System.Math.Max(0.0, u - 0.07);
                        int t2x = (int)(handX + (tx - handX) * uTail2);
                        int t2y = (int)(handY + (targetY - handY) * uTail2);
                        int t1x = (int)(handX + (tx - handX) * uTail1);
                        int t1y = (int)(handY + (targetY - handY) * uTail1);
                        DrawCentered(g, f0, t2x, t2y, (int)(34.0 * lvScale), (int)(34.0 * lvScale), trans);
                        DrawCentered(g, f0, t1x, t1y, (int)(48.0 * lvScale), (int)(48.0 * lvScale), trans);

                        int orbSz = (int)(74.0 * lvScale * pulse);
                        int coreSz = (int)(54.0 * lvScale * pulse);
                        DrawCentered(g, f2 != null ? f2 : f0, px, py, orbSz, orbSz, trans);
                        DrawCentered(g, f0, px, py, coreSz, coreSz, 0);
                    }
                    else
                    {
                        if (!a.shocked) { a.shocked = true; TriggerShake(a.tx, 2); }
                        double tBoom = (p - 0.72) / 0.28;
                        int boomSz = (int)((96.0 + 44.0 * tBoom) * lvScale);
                        DrawCentered(g, f3 != null ? f3 : f0, tx, targetY, boomSz, boomSz, 0);
                    }
                }
                else if (IsBeamSkill(a.skillId)) // Makankosappo (11)
                {
                    int beamY = handY;
                    int endX = (System.Math.Abs(tx - handX) < 70) ? (handX + a.dir * 150) : tx;
                    if (p < 0.22)
                    {
                        int sz = (int)(76.0 * lvScale * (0.85 + p * 1.4));
                        DrawCentered(g, GetTex(a.skillId, 0), handX, beamY, sz, sz, 0);
                    }
                    else if (p < 0.76)
                    {
                        double grow = System.Math.Min(1.0, (p - 0.22) / 0.22);
                        int curEndX = (int)(handX + (endX - handX) * grow);
                        int beamH = (int)(74.0 * lvScale);
                        DrawBeamSpan(g, GetTex(a.skillId, 1), handX, curEndX, beamY, beamH, a.dir);
                        int coreSz = (int)(66.0 * lvScale);
                        DrawCentered(g, GetTex(a.skillId, 0), handX, beamY, coreSz, coreSz, 0);
                        int headSz = (int)(92.0 * lvScale);
                        DrawCentered(g, GetTex(a.skillId, 2), curEndX, beamY, headSz, headSz, trans);
                    }
                    else
                    {
                        if (!a.shocked) { a.shocked = true; TriggerShake(a.tx, 2); }
                        int boomSz = (int)(134.0 * lvScale);
                        DrawCentered(g, GetTex(a.skillId, 3), endX, beamY, boomSz, boomSz, 0);
                    }
                }
                else if (a.skillId == 10) // Qua Cau Kenh Khi
                {
                    if (frame == 0)
                    {
                        int sz = (int)(138.0 * lvScale);
                        DrawCentered(g, img, sx, sy - 98, sz, sz, 0);
                    }
                    else if (frame == 1)
                    {
                        double u = System.Math.Min(1.0, (p - 0.25) / 0.25);
                        int px = (int)(sx * (1.0 - u) + tx * u);
                        int py = (int)((sy - 100) * (1.0 - u) + (ty - 40) * u);
                        int sz = (int)(172.0 * lvScale);
                        DrawCentered(g, img, px, py, sz, sz, 0);
                    }
                    else if (frame == 2)
                    {
                        if (!a.shocked) { a.shocked = true; TriggerShake(a.tx, 4); }
                        int sz = (int)(205.0 * lvScale);
                        DrawCentered(g, img, tx, ty - 18, sz, sz, 0);
                    }
                    else
                    {
                        int sz = (int)(222.0 * lvScale);
                        DrawCentered(g, img, tx, ty - 18, sz, sz, 0);
                    }
                }
                else if (a.skillId == 6 || a.skillId == 14) // Thai Duong Ha San / Tu Phat No
                {
                    if (a.skillId == 14 && frame == 2 && !a.shocked) { a.shocked = true; TriggerShake(a.sx, 5); }
                    int sz = (int)((135.0 + p * 85.0) * lvScale);
                    DrawCentered(g, img, sx, sy - 20, sz, sz, 0);
                }
                else if (IsSelfSkill(a.skillId))
                {
                    int sz = (int)((120.0 + p * 20.0) * lvScale);
                    DrawCentered(g, img, sx, sy - 20, sz, sz, 0);
                }
                else // Target CC / AoE (22 Thoi Mien, 23 Troi, 18 Socola, 26 Ma Phong Ba)
                {
                    int sz = (int)(((a.skillId == 26) ? 160.0 : 122.0) * lvScale + p * 24.0);
                    DrawCentered(g, img, tx, ty - 18, sz, sz, 0);
                }
            }
        }
    }
}

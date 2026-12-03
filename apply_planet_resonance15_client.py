#!/usr/bin/env python3
import os

GAMES = ["Game1", "Game2", "Game3"]

OLD_SCR_8 = """                if (sub == 8)
                {
                    int oid = msg.reader().readInt();
                    int gen = msg.reader().readByte();
                    int tx = msg.reader().readShort();
                    int ty = msg.reader().readShort();
                    ZeusThanKhiVfx.SpawnPlanetVfx(oid, gen, tx, ty);
                    return;
                }"""

NEW_SCR_8 = """                if (sub == 8)
                {
                    int oid = msg.reader().readInt();
                    int gen = msg.reader().readByte();
                    int tx = msg.reader().readShort();
                    int ty = msg.reader().readShort();
                    int tkId = 0;
                    try { if (msg.reader().available() >= 2) tkId = msg.reader().readShort(); } catch (Exception) { }
                    ZeusThanKhiVfx.SpawnPlanetVfx(oid, gen, tx, ty, tkId);
                    return;
                }"""

OLD_SCR_9 = """                if (sub == 9 || sub == 10 || sub == 11)
                {
                    int cnt = msg.reader().readByte();
                    int[] xs = new int[cnt];
                    int[] ys = new int[cnt];
                    for (int k = 0; k < cnt; k++) { xs[k] = msg.reader().readShort(); ys[k] = msg.reader().readShort(); }
                    int sGen = (sub == 9) ? 0 : ((sub == 11) ? 1 : 2);
                    ZeusThanKhiVfx.SpawnPlanetStrikes(sGen, xs, ys);
                    return;
                }"""

NEW_SCR_9 = """                if (sub == 9 || sub == 10 || sub == 11)
                {
                    int cnt = msg.reader().readByte();
                    int[] xs = new int[cnt];
                    int[] ys = new int[cnt];
                    for (int k = 0; k < cnt; k++) { xs[k] = msg.reader().readShort(); ys[k] = msg.reader().readShort(); }
                    int tkId = 0;
                    try { if (msg.reader().available() >= 2) tkId = msg.reader().readShort(); } catch (Exception) { }
                    int sGen = (sub == 9) ? 0 : ((sub == 11) ? 1 : 2);
                    ZeusThanKhiVfx.SpawnPlanetStrikes(sGen, xs, ys, tkId);
                    return;
                }"""

OLD_VFX_ACTIVE = """        private class ActiveVfx
        {
            public int ownerId;
            public int tkId;
            public int tx, ty;
            public long startMs;
            public long durationMs;
        }"""

NEW_VFX_ACTIVE = """        private class ActiveVfx
        {
            public int ownerId;
            public int tkId;
            public int resTkId;
            public int tx, ty;
            public long startMs;
            public long durationMs;
        }"""

OLD_VFX_TORNADO = "        private class PlanetTornado { public int startX, y, dir, speed; public long startMs, durMs; }"
NEW_VFX_TORNADO = "        private class PlanetTornado { public int startX, y, dir, speed, resTkId; public long startMs, durMs; }"

OLD_VFX_SPAWN = """        public static void SpawnPlanetVfx(int ownerId, int gender, int tx, int ty)
        {
            if (gender < 0 || gender > 2) gender = 0;
            long now = mSystem.currentTimeMillis();
            long dur = (gender == 1) ? 1600L : 1900L;
            planetEffects.Add(new ActiveVfx { ownerId = ownerId, tkId = gender, tx = tx, ty = ty, startMs = now, durationMs = dur });
            if (planetEffects.Count > 16) planetEffects.RemoveAt(0);
            long auraDur = (gender == 0) ? 6000L : ((gender == 1) ? 8000L : 10000L);
            planetAuraUntil[ownerId] = now + auraDur;
            planetAuraGender[ownerId] = gender;
            if (gender == 1)
            {
                // 4 cot xoay Rong Xanh bay khap map (2 trai, 2 phai)
                int[] dirs = { -1, 1, -1, 1 };
                int[] spds = { 310, 310, 490, 490 };
                int[] yOff = { -28, -28, -68, -68 };
                for (int i = 0; i < 4; i++)
                {
                    namekTornadoes.Add(new PlanetTornado { startX = tx, y = ty + yOff[i], dir = dirs[i], speed = spds[i], startMs = now + 1350L, durMs = 2850L });
                }
            }
        }

        public static void SpawnPlanetStrikes(int gender, int[] xs, int[] ys)
        {
            long now = mSystem.currentTimeMillis();
            for (int i = 0; i < xs.Length; i++)
            {
                planetStrikes.Add(new ActiveVfx { ownerId = 0, tkId = gender, tx = xs[i], ty = ys[i], startMs = now, durationMs = (gender == 0 ? 750L : 460L) });
            }
            while (planetStrikes.Count > 48) planetStrikes.RemoveAt(0);
        }"""

NEW_VFX_SPAWN = """        private static int GetTkColor(int tkId, int fallback)
        {
            if (tkId == 2103) return 0x38BDF8;
            if (tkId == 2104) return 0xFACC15;
            if (tkId == 2105) return 0xA855F7;
            if (tkId == 2106) return 0xDC2626;
            if (tkId == 2107) return 0xFEF08A;
            return fallback;
        }

        public static void SpawnPlanetVfx(int ownerId, int gender, int tx, int ty, int resTkId = 0)
        {
            if (gender < 0 || gender > 2) gender = 0;
            long now = mSystem.currentTimeMillis();
            long dur = (gender == 1) ? 1600L : 1900L;
            planetEffects.Add(new ActiveVfx { ownerId = ownerId, tkId = gender, resTkId = resTkId, tx = tx, ty = ty, startMs = now, durationMs = dur });
            if (planetEffects.Count > 16) planetEffects.RemoveAt(0);
            long auraDur = (gender == 0) ? 6000L : ((gender == 1) ? 8000L : 10000L);
            planetAuraUntil[ownerId] = now + auraDur;
            planetAuraGender[ownerId] = gender;
            if (gender == 1)
            {
                // 4 cot xoay (hoac 6 cot xoay khi cong huong #2105/#2107) bay 2 chieu khap map
                int cnt = (resTkId == 2105 || resTkId == 2107) ? 6 : 4;
                int[] dirs = { -1, 1, -1, 1, -1, 1 };
                int[] spds = { 310, 310, 490, 490, 640, 640 };
                int[] yOff = { -28, -28, -68, -68, -108, -108 };
                for (int i = 0; i < cnt; i++)
                {
                    namekTornadoes.Add(new PlanetTornado { startX = tx, y = ty + yOff[i], dir = dirs[i], speed = spds[i], resTkId = resTkId, startMs = now + 1350L, durMs = 2850L });
                }
            }
        }

        public static void SpawnPlanetStrikes(int gender, int[] xs, int[] ys, int resTkId = 0)
        {
            long now = mSystem.currentTimeMillis();
            for (int i = 0; i < xs.Length; i++)
            {
                planetStrikes.Add(new ActiveVfx { ownerId = 0, tkId = gender, resTkId = resTkId, tx = xs[i], ty = ys[i], startMs = now, durationMs = (gender == 0 ? 750L : 460L) });
            }
            while (planetStrikes.Count > 48) planetStrikes.RemoveAt(0);
        }"""

OLD_VFX_DRAW1 = """                Image pImg = GetFrame(prefix + f);
                if (pImg != null) g.drawImageScale(pImg, e.tx - drawSize / 2, (e.ty - 46) - drawSize / 2, drawSize, drawSize, 0);
            }"""

NEW_VFX_DRAW1 = """                // CONG HUONG 15 BIEN THE: Ve chong Vong Mat Dat + Hieu Ung Than Khi (2103..2107) quyen vao Skill Hanh Tinh!
                if (e.resTkId >= 2103 && e.resTkId <= 2107)
                {
                    float rProg = (float)dt / (float)e.durationMs;
                    Image tkRing = GetFrame("tk_ring_" + e.resTkId);
                    if (tkRing != null)
                    {
                        int rw = (int)(130 + 250 * rProg);
                        int rh = (int)(44 + 80 * rProg);
                        g.drawImageScale(tkRing, e.tx - rw / 2, (e.ty + 2) - rh / 2, rw, rh, 0);
                    }
                }
                Image pImg = GetFrame(prefix + f);
                if (pImg != null) g.drawImageScale(pImg, e.tx - drawSize / 2, (e.ty - 46) - drawSize / 2, drawSize, drawSize, 0);
                if (e.resTkId >= 2103 && e.resTkId <= 2107)
                {
                    int tkF = (int)(dt * 8L / e.durationMs);
                    if (tkF < 0) tkF = 0; if (tkF > 7) tkF = 7;
                    Image tkImg = GetFrame("skill_" + e.resTkId + "_" + tkF);
                    if (tkImg != null)
                    {
                        int tSz = (int)(drawSize * 1.12f);
                        g.drawImageScale(tkImg, e.tx - tSz / 2, (e.ty - 54) - tSz / 2, tSz, tSz, 0);
                    }
                }
            }"""

OLD_VFX_DRAW2 = """                g.setColor(0x10B981, 0.40f);
                g.fillRect(System.Math.Min(curX, trailX), t.y - 16, 54, 32);
                g.setColor(0xA7F3D0, 0.65f);
                g.fillRect(System.Math.Min(curX, trailX), t.y - 6, 54, 12);
                Image bImg = GetFrame((t.dir >= 0 ? "planet_b_1r_" : "planet_b_1l_") + f);
                if (bImg != null) g.drawImageScale(bImg, curX - 93, t.y - 93, 186, 186, 0);"""

NEW_VFX_DRAW2 = """                int trCol = GetTkColor(t.resTkId, 0x10B981);
                g.setColor(trCol, 0.45f);
                g.fillRect(System.Math.Min(curX, trailX), t.y - 16, 58, 32);
                g.setColor(0xA7F3D0, 0.65f);
                g.fillRect(System.Math.Min(curX, trailX), t.y - 6, 58, 12);
                Image bImg = GetFrame((t.dir >= 0 ? "planet_b_1r_" : "planet_b_1l_") + f);
                if (bImg != null) g.drawImageScale(bImg, curX - 93, t.y - 93, 186, 186, 0);
                if (t.resTkId >= 2103 && t.resTkId <= 2107)
                {
                    int tf = (int)((dt / 90L) % 6L) + 1;
                    Image tkTr = GetFrame("skill_" + t.resTkId + "_" + tf);
                    if (tkTr != null) g.drawImageScale(tkTr, curX - 65, t.y - 65, 130, 130, 0);
                }"""

OLD_VFX_DRAW3 = """                    Image eImg = GetFrame("planet_e_0_" + f);
                    if (eImg != null) g.drawImageScale(eImg, s.tx - 88, s.ty - 95, 176, 176, 0);
                }
                else if (s.tkId == 1)
                {
                    Image eImg = GetFrame("planet_e_1_" + f);
                    if (eImg != null) g.drawImageScale(eImg, s.tx - 82, s.ty - 90, 164, 164, 0);
                }
                else
                {
                    int topY = GameScr.cmy - 20;
                    int beamH = System.Math.Max(60, s.ty - topY);
                    g.setColor(0x9333EA, 0.55f);
                    g.fillRect(s.tx - 12, topY, 24, beamH);
                    g.setColor(0xEF4444, 0.85f);
                    g.fillRect(s.tx - 5, topY, 10, beamH);
                    g.setColor(0xFECACA, 0.95f);
                    g.fillRect(s.tx - 2, topY, 4, beamH);
                    Image bImg = GetFrame("planet_b_2_" + f);
                    if (bImg != null) g.drawImageScale(bImg, s.tx - 72, s.ty - 145, 144, 165, 0);
                    Image eImg = GetFrame("planet_e_2_" + f);
                    if (eImg != null) g.drawImageScale(eImg, s.tx - 88, s.ty - 95, 176, 176, 0);
                }"""

NEW_VFX_DRAW3 = """                    Image eImg = GetFrame("planet_e_0_" + f);
                    if (eImg != null) g.drawImageScale(eImg, s.tx - 88, s.ty - 95, 176, 176, 0);
                }
                else if (s.tkId == 1)
                {
                    Image eImg = GetFrame("planet_e_1_" + f);
                    if (eImg != null) g.drawImageScale(eImg, s.tx - 82, s.ty - 90, 164, 164, 0);
                }
                else
                {
                    int topY = GameScr.cmy - 20;
                    int beamH = System.Math.Max(60, s.ty - topY);
                    g.setColor(GetTkColor(s.resTkId, 0x9333EA), 0.55f);
                    g.fillRect(s.tx - 12, topY, 24, beamH);
                    g.setColor(0xEF4444, 0.85f);
                    g.fillRect(s.tx - 5, topY, 10, beamH);
                    g.setColor(0xFECACA, 0.95f);
                    g.fillRect(s.tx - 2, topY, 4, beamH);
                    Image bImg = GetFrame("planet_b_2_" + f);
                    if (bImg != null) g.drawImageScale(bImg, s.tx - 72, s.ty - 145, 144, 165, 0);
                    Image eImg = GetFrame("planet_e_2_" + f);
                    if (eImg != null) g.drawImageScale(eImg, s.tx - 88, s.ty - 95, 176, 176, 0);
                }
                if (s.resTkId >= 2103 && s.resTkId <= 2107)
                {
                    int tkF = System.Math.Min(7, f + 2);
                    Image tkHit = GetFrame("skill_" + s.resTkId + "_" + tkF);
                    if (tkHit != null) g.drawImageScale(tkHit, s.tx - 82, s.ty - 92, 164, 164, 0);
                }"""

def main():
    for g in GAMES:
        ps = os.path.join("Assets", "Scripts", g, "ZeusThanKhiScr.cs")
        if os.path.exists(ps):
            with open(ps, "r", encoding="utf-8", errors="ignore") as f:
                sc = f.read().replace("\r\n", "\n")
            if "tkId = msg.reader().readShort()" not in sc:
                assert OLD_SCR_8 in sc, f"OLD_SCR_8 not found in {ps}"
                assert OLD_SCR_9 in sc, f"OLD_SCR_9 not found in {ps}"
                sc = sc.replace(OLD_SCR_8, NEW_SCR_8, 1).replace(OLD_SCR_9, NEW_SCR_9, 1)
                with open(ps, "w", encoding="utf-8") as f:
                    f.write(sc)
                print("[OK] Patched 15-Resonance msg in:", ps)
            else:
                print("[OK] Already patched:", ps)

        pv = os.path.join("Assets", "Scripts", g, "ZeusThanKhiVfx.cs")
        if os.path.exists(pv):
            with open(pv, "r", encoding="utf-8", errors="ignore") as f:
                sv = f.read().replace("\r\n", "\n")
            if "CONG HUONG 15 BIEN THE" not in sv:
                for name, old, new in [
                    ("ACTIVE", OLD_VFX_ACTIVE, NEW_VFX_ACTIVE),
                    ("TORNADO", OLD_VFX_TORNADO, NEW_VFX_TORNADO),
                    ("SPAWN", OLD_VFX_SPAWN, NEW_VFX_SPAWN),
                    ("DRAW1", OLD_VFX_DRAW1, NEW_VFX_DRAW1),
                    ("DRAW2", OLD_VFX_DRAW2, NEW_VFX_DRAW2),
                    ("DRAW3", OLD_VFX_DRAW3, NEW_VFX_DRAW3),
                ]:
                    assert old in sv, f"OLD_VFX_{name} not found in {pv}"
                    sv = sv.replace(old, new, 1)
                with open(pv, "w", encoding="utf-8") as f:
                    f.write(sv)
                print("[OK] Patched 15-Resonance VFX in:", pv)
            else:
                print("[OK] Already patched:", pv)

if __name__ == "__main__":
    main()

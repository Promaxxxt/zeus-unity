#!/usr/bin/env python3
import os

GAMES = ["Game1", "Game2", "Game3"]

def patch_hud_theme(path):
    if not os.path.exists(path):
        print("[SKIP]", path)
        return
    with open(path, "r", encoding="utf-8", errors="ignore") as f:
        s = f.read().replace("\r\n", "\n")
    if "SetPlanetCooldownSec" in s:
        print("[OK] Already patched:", path)
        return

    a1 = "        public static long thanKhiCdEndMs = 0L;"
    r1 = a1 + "\n        public static long planetCdEndMs = 0L;"
    assert a1 in s, "HudTheme a1 not found"
    s = s.replace(a1, r1, 1)

    a2 = (
        "        public static void SetThanKhiCooldownSec(int sec)\n"
        "        {\n"
        "            thanKhiCdEndMs = (sec <= 0) ? 0L : (mSystem.currentTimeMillis() + (long)sec * 1000L);\n"
        "        }"
    )
    r2 = a2 + (
        "\n\n        public static void SetPlanetCooldownSec(int sec)\n"
        "        {\n"
        "            planetCdEndMs = (sec <= 0) ? 0L : (mSystem.currentTimeMillis() + (long)sec * 1000L);\n"
        "        }"
    )
    assert a2 in s, "HudTheme a2 not found"
    s = s.replace(a2, r2, 1)

    a3 = "            if (imgBtnPlanet != null) g.drawImage(imgBtnPlanet, bx - 1, byBot - 1, 0);"
    r3 = (
        "            if (imgBtnPlanet != null) g.drawImage(imgBtnPlanet, bx - 1, byBot - 1, 0);\n"
        "            int pGen = (me != null && me.cgender >= 0 && me.cgender <= 2) ? me.cgender : 0;\n"
        "            ZeusThanKhiVfx.DrawPlanetIcon(g, pGen, bx + 13, byBot + 13);\n"
        "            long pRemMs = planetCdEndMs - mSystem.currentTimeMillis();\n"
        "            if (pRemMs > 0L)\n"
        "            {\n"
        "                g.setColor(0x000000, 0.55f);\n"
        "                g.fillRect(bx, byBot, sz - 2, sz - 2);\n"
        "                mFont.tahoma_7b_yellow.drawString(g, \"\" + ((pRemMs + 999L) / 1000L), bx + 13, byBot + 8, mFont.CENTER);\n"
        "            }"
    )
    assert a3 in s, "HudTheme a3 not found"
    s = s.replace(a3, r3, 1)

    a4 = '                    GameScr.info1.addInfo("Kỹ Năng Hành Tinh (3 hành tinh) sẽ mở ở bản cập nhật tới!", 0);'
    r4 = '                    ZeusThanKhiScr.sendAction(6, 0);'
    assert a4 in s, "HudTheme a4 not found"
    s = s.replace(a4, r4, 1)

    with open(path, "w", encoding="utf-8") as f:
        f.write(s)
    print("[OK] Patched:", path)

def patch_thankhi_scr(path):
    if not os.path.exists(path):
        print("[SKIP]", path)
        return
    with open(path, "r", encoding="utf-8", errors="ignore") as f:
        s = f.read().replace("\r\n", "\n")
    if "SpawnPlanetStrikes" in s:
        print("[OK] Already patched:", path)
        return

    a1 = "                if (sub == 5) { ZeusHudTheme.SetThanKhiCooldownSec(msg.reader().readInt()); return; }"
    r1 = a1 + (
        "\n                if (sub == 7) { ZeusHudTheme.SetPlanetCooldownSec(msg.reader().readInt()); return; }\n"
        "                if (sub == 8)\n"
        "                {\n"
        "                    int oid = msg.reader().readInt();\n"
        "                    int gen = msg.reader().readByte();\n"
        "                    int tx = msg.reader().readShort();\n"
        "                    int ty = msg.reader().readShort();\n"
        "                    ZeusThanKhiVfx.SpawnPlanetVfx(oid, gen, tx, ty);\n"
        "                    return;\n"
        "                }\n"
        "                if (sub == 9 || sub == 10)\n"
        "                {\n"
        "                    int cnt = msg.reader().readByte();\n"
        "                    int[] xs = new int[cnt];\n"
        "                    int[] ys = new int[cnt];\n"
        "                    for (int k = 0; k < cnt; k++) { xs[k] = msg.reader().readShort(); ys[k] = msg.reader().readShort(); }\n"
        "                    ZeusThanKhiVfx.SpawnPlanetStrikes(sub == 9 ? 0 : 2, xs, ys);\n"
        "                    return;\n"
        "                }"
    )
    assert a1 in s, "ThanKhiScr a1 not found"
    s = s.replace(a1, r1, 1)

    with open(path, "w", encoding="utf-8") as f:
        f.write(s)
    print("[OK] Patched:", path)

def patch_thankhi_vfx(path):
    if not os.path.exists(path):
        print("[SKIP]", path)
        return
    with open(path, "r", encoding="utf-8", errors="ignore") as f:
        s = f.read().replace("\r\n", "\n")
    if "SpawnPlanetStrikes" in s:
        print("[OK] Already patched:", path)
        return

    a1 = "        private static readonly Dictionary<string, Image> frameCache = new Dictionary<string, Image>();"
    r1 = a1 + (
        "\n        private class PlanetTornado { public int startX, y, dir, speed; public long startMs, durMs; }\n"
        "        private static readonly List<ActiveVfx> planetEffects = new List<ActiveVfx>();\n"
        "        private static readonly List<ActiveVfx> planetStrikes = new List<ActiveVfx>();\n"
        "        private static readonly List<PlanetTornado> namekTornadoes = new List<PlanetTornado>();\n"
        "        private static readonly Dictionary<int, long> planetAuraUntil = new Dictionary<int, long>();\n"
        "        private static readonly Dictionary<int, int> planetAuraGender = new Dictionary<int, int>();"
    )
    assert a1 in s, "ThanKhiVfx a1 not found"
    s = s.replace(a1, r1, 1)

    a2 = "        public static void SpawnSkillVfx(int ownerId, int tkId, int tx, int ty)"
    r2 = (
        "        public static void DrawPlanetIcon(mGraphics g, int gender, int cx, int cy)\n"
        "        {\n"
        "            if (gender < 0 || gender > 2) gender = 0;\n"
        "            Image ic = GetFrame(\"planet_icon_\" + gender);\n"
        "            if (ic != null) g.drawImage(ic, cx, cy, mGraphics.VCENTER | mGraphics.HCENTER);\n"
        "        }\n\n"
        "        public static void SpawnPlanetVfx(int ownerId, int gender, int tx, int ty)\n"
        "        {\n"
        "            if (gender < 0 || gender > 2) gender = 0;\n"
        "            long now = mSystem.currentTimeMillis();\n"
        "            long dur = (gender == 1) ? 1600L : 1900L;\n"
        "            planetEffects.Add(new ActiveVfx { ownerId = ownerId, tkId = gender, tx = tx, ty = ty, startMs = now, durationMs = dur });\n"
        "            if (planetEffects.Count > 16) planetEffects.RemoveAt(0);\n"
        "            long auraDur = (gender == 0) ? 6000L : ((gender == 1) ? 8000L : 10000L);\n"
        "            planetAuraUntil[ownerId] = now + auraDur;\n"
        "            planetAuraGender[ownerId] = gender;\n"
        "            if (gender == 1)\n"
        "            {\n"
        "                // 4 cot xoay Rong Xanh bay khap map (2 trai, 2 phai)\n"
        "                int[] dirs = { -1, 1, -1, 1 };\n"
        "                int[] spds = { 310, 310, 490, 490 };\n"
        "                int[] yOff = { -28, -28, -68, -68 };\n"
        "                for (int i = 0; i < 4; i++)\n"
        "                {\n"
        "                    namekTornadoes.Add(new PlanetTornado { startX = tx, y = ty + yOff[i], dir = dirs[i], speed = spds[i], startMs = now + 1350L, durMs = 2850L });\n"
        "                }\n"
        "            }\n"
        "        }\n\n"
        "        public static void SpawnPlanetStrikes(int gender, int[] xs, int[] ys)\n"
        "        {\n"
        "            long now = mSystem.currentTimeMillis();\n"
        "            for (int i = 0; i < xs.Length; i++)\n"
        "            {\n"
        "                planetStrikes.Add(new ActiveVfx { ownerId = 0, tkId = gender, tx = xs[i], ty = ys[i], startMs = now, durationMs = (gender == 0 ? 750L : 460L) });\n"
        "            }\n"
        "            while (planetStrikes.Count > 48) planetStrikes.RemoveAt(0);\n"
        "        }\n\n"
    ) + a2
    assert a2 in s, "ThanKhiVfx a2 not found"
    s = s.replace(a2, r2, 1)

    a3 = "            if (c == Char.myCharz()) PaintWorldEffects(g, now);"
    r3 = (
        "            long pEnd;\n"
        "            if (planetAuraUntil.TryGetValue(c.charID, out pEnd) && now < pEnd)\n"
        "            {\n"
        "                int pGen;\n"
        "                if (!planetAuraGender.TryGetValue(c.charID, out pGen)) pGen = 0;\n"
        "                int af = (int)((now / 95L) % 6L);\n"
        "                Image pAura = GetFrame(\"planet_aura_\" + pGen + \"_\" + af);\n"
        "                if (pAura != null) g.drawImage(pAura, c.cx, c.cy - 26, mGraphics.VCENTER | mGraphics.HCENTER);\n"
        "            }\n\n"
    ) + a3
    assert a3 in s, "ThanKhiVfx a3 not found"
    s = s.replace(a3, r3, 1)

    a4 = (
        "                Image skImg = GetFrame(\"skill_\" + e.tkId + \"_\" + f);\n"
        "                if (skImg != null)\n"
        "                {\n"
        "                    int drawY = (e.tkId == 2104 || e.tkId == 2107) ? (e.ty - 36) : (e.ty - 22);\n"
        "                    g.drawImage(skImg, e.tx, drawY, mGraphics.VCENTER | mGraphics.HCENTER);\n"
        "                }\n"
        "            }\n"
        "        }"
    )
    r4 = (
        "                Image skImg = GetFrame(\"skill_\" + e.tkId + \"_\" + f);\n"
        "                if (skImg != null)\n"
        "                {\n"
        "                    int drawY = (e.tkId == 2104 || e.tkId == 2107) ? (e.ty - 36) : (e.ty - 22);\n"
        "                    g.drawImage(skImg, e.tx, drawY, mGraphics.VCENTER | mGraphics.HCENTER);\n"
        "                }\n"
        "            }\n"
        "            // 1. Giai doan 1 (Tu luc / Trieu hoi) & Giai doan 2 (No trung tam)\n"
        "            for (int i = planetEffects.Count - 1; i >= 0; i--)\n"
        "            {\n"
        "                ActiveVfx e = planetEffects[i];\n"
        "                long dt = now - e.startMs;\n"
        "                if (dt >= e.durationMs) { planetEffects.RemoveAt(i); continue; }\n"
        "                string prefix;\n"
        "                int f;\n"
        "                if (e.tkId == 1)\n"
        "                {\n"
        "                    // Namek: 0..950ms Trieu hoi Rong (Row 0), 950..1600ms Phong Rong (Row 1)\n"
        "                    if (dt < 950L) { prefix = \"planet_c_1_\"; f = (int)(dt * 6L / 950L); }\n"
        "                    else { prefix = \"planet_l_1_\"; f = (int)((dt - 950L) * 6L / 650L); }\n"
        "                }\n"
        "                else\n"
        "                {\n"
        "                    // Trai Dat & Xayda: 0..1000ms Tu luc (Row 0), 1000..1900ms No trung tam (Row 3)\n"
        "                    if (dt < 1000L) { prefix = \"planet_c_\" + e.tkId + \"_\"; f = (int)(dt * 6L / 1000L); }\n"
        "                    else\n"
        "                    {\n"
        "                        prefix = \"planet_e_\" + e.tkId + \"_\";\n"
        "                        f = (int)((dt - 1000L) * 6L / 900L);\n"
        "                        int flashCol = (e.tkId == 0) ? 0x38BDF8 : 0xDC2626;\n"
        "                        float alpha = System.Math.Max(0.03f, 0.24f * (1.0f - (float)(dt - 1000L) / 900.0f));\n"
        "                        g.setColor(flashCol, alpha);\n"
        "                        g.fillRect(GameScr.cmx, GameScr.cmy, GameCanvas.w, GameCanvas.h);\n"
        "                    }\n"
        "                }\n"
        "                if (f < 0) f = 0; if (f > 5) f = 5;\n"
        "                Image pImg = GetFrame(prefix + f);\n"
        "                if (pImg != null) g.drawImage(pImg, e.tx, e.ty - 36, mGraphics.VCENTER | mGraphics.HCENTER);\n"
        "            }\n"
        "            // 2. Namek: 4 Cot xoay Rong Xanh bay khap map\n"
        "            for (int i = namekTornadoes.Count - 1; i >= 0; i--)\n"
        "            {\n"
        "                PlanetTornado t = namekTornadoes[i];\n"
        "                long dt = now - t.startMs;\n"
        "                if (dt < 0L) continue;\n"
        "                if (dt >= t.durMs) { namekTornadoes.RemoveAt(i); continue; }\n"
        "                int curX = t.startX + t.dir * (int)(t.speed * dt / 1000L);\n"
        "                int f = (int)((dt / 75L) % 6L);\n"
        "                Image bImg = GetFrame((t.dir >= 0 ? \"planet_b_1r_\" : \"planet_b_1l_\") + f);\n"
        "                if (bImg != null) g.drawImage(bImg, curX, t.y, mGraphics.VCENTER | mGraphics.HCENTER);\n"
        "            }\n"
        "            // 3. Trai Dat (Giang set tu troi xuong toan map) & Xayda (Tan du set do giat 5 lan)\n"
        "            for (int i = planetStrikes.Count - 1; i >= 0; i--)\n"
        "            {\n"
        "                ActiveVfx s = planetStrikes[i];\n"
        "                long dt = now - s.startMs;\n"
        "                if (dt >= s.durationMs) { planetStrikes.RemoveAt(i); continue; }\n"
        "                int f = (int)(dt * 6L / s.durationMs);\n"
        "                if (f < 0) f = 0; if (f > 5) f = 5;\n"
        "                if (s.tkId == 0)\n"
        "                {\n"
        "                    // Cot set giang tu dinh man hinh xuong dau muc tieu\n"
        "                    g.setColor(0x38BDF8, 0.75f);\n"
        "                    g.fillRect(s.tx - 6, GameScr.cmy, 12, System.Math.Max(10, s.ty - GameScr.cmy));\n"
        "                    g.setColor(0xFEF08A, 0.90f);\n"
        "                    g.fillRect(s.tx - 2, GameScr.cmy, 4, System.Math.Max(10, s.ty - GameScr.cmy));\n"
        "                    Image bImg = GetFrame(\"planet_b_0_\" + f);\n"
        "                    if (bImg != null) g.drawImage(bImg, s.tx, s.ty - 52, mGraphics.VCENTER | mGraphics.HCENTER);\n"
        "                    Image eImg = GetFrame(\"planet_e_0_\" + f);\n"
        "                    if (eImg != null) g.drawImage(eImg, s.tx, s.ty - 16, mGraphics.VCENTER | mGraphics.HCENTER);\n"
        "                }\n"
        "                else\n"
        "                {\n"
        "                    // Xayda: Tan du tia set do giat lien tuc tren muc tieu\n"
        "                    Image bImg = GetFrame(\"planet_b_2_\" + f);\n"
        "                    if (bImg != null) g.drawImage(bImg, s.tx, s.ty - 42, mGraphics.VCENTER | mGraphics.HCENTER);\n"
        "                    Image eImg = GetFrame(\"planet_e_2_\" + f);\n"
        "                    if (eImg != null) g.drawImage(eImg, s.tx, s.ty - 16, mGraphics.VCENTER | mGraphics.HCENTER);\n"
        "                }\n"
        "            }\n"
        "        }"
    )
    assert a4 in s, "ThanKhiVfx a4 not found"
    s = s.replace(a4, r4, 1)

    with open(path, "w", encoding="utf-8") as f:
        f.write(s)
    print("[OK] Patched:", path)

def main():
    for g in GAMES:
        base = os.path.join("Assets", "Scripts", g)
        patch_hud_theme(os.path.join(base, "ZeusHudTheme.cs"))
        patch_thankhi_scr(os.path.join(base, "ZeusThanKhiScr.cs"))
        patch_thankhi_vfx(os.path.join(base, "ZeusThanKhiVfx.cs"))
    print("=== DONE apply_planet_skill_client.py ===")

if __name__ == "__main__":
    main()

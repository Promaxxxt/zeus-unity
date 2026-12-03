#!/usr/bin/env python3
import os

GAMES = ["Game1", "Game2", "Game3"]

OLD_SCR = """                if (sub == 9 || sub == 10)
                {
                    int cnt = msg.reader().readByte();
                    int[] xs = new int[cnt];
                    int[] ys = new int[cnt];
                    for (int k = 0; k < cnt; k++) { xs[k] = msg.reader().readShort(); ys[k] = msg.reader().readShort(); }
                    ZeusThanKhiVfx.SpawnPlanetStrikes(sub == 9 ? 0 : 2, xs, ys);
                    return;
                }"""

NEW_SCR = """                if (sub == 9 || sub == 10 || sub == 11)
                {
                    int cnt = msg.reader().readByte();
                    int[] xs = new int[cnt];
                    int[] ys = new int[cnt];
                    for (int k = 0; k < cnt; k++) { xs[k] = msg.reader().readShort(); ys[k] = msg.reader().readShort(); }
                    int sGen = (sub == 9) ? 0 : ((sub == 11) ? 1 : 2);
                    ZeusThanKhiVfx.SpawnPlanetStrikes(sGen, xs, ys);
                    return;
                }"""

OLD_VFX = """            // 1. Giai doan 1 (Tu luc / Trieu hoi) & Giai doan 2 (No trung tam)
            for (int i = planetEffects.Count - 1; i >= 0; i--)
            {
                ActiveVfx e = planetEffects[i];
                long dt = now - e.startMs;
                if (dt >= e.durationMs) { planetEffects.RemoveAt(i); continue; }
                string prefix;
                int f;
                if (e.tkId == 1)
                {
                    // Namek: 0..950ms Trieu hoi Rong (Row 0), 950..1600ms Phong Rong (Row 1)
                    if (dt < 950L) { prefix = "planet_c_1_"; f = (int)(dt * 6L / 950L); }
                    else { prefix = "planet_l_1_"; f = (int)((dt - 950L) * 6L / 650L); }
                }
                else
                {
                    // Trai Dat & Xayda: 0..1000ms Tu luc (Row 0), 1000..1900ms No trung tam (Row 3)
                    if (dt < 1000L) { prefix = "planet_c_" + e.tkId + "_"; f = (int)(dt * 6L / 1000L); }
                    else
                    {
                        prefix = "planet_e_" + e.tkId + "_";
                        f = (int)((dt - 1000L) * 6L / 900L);
                        int flashCol = (e.tkId == 0) ? 0x38BDF8 : 0xDC2626;
                        float alpha = System.Math.Max(0.03f, 0.24f * (1.0f - (float)(dt - 1000L) / 900.0f));
                        g.setColor(flashCol, alpha);
                        g.fillRect(GameScr.cmx, GameScr.cmy, GameCanvas.w, GameCanvas.h);
                    }
                }
                if (f < 0) f = 0; if (f > 5) f = 5;
                Image pImg = GetFrame(prefix + f);
                if (pImg != null) g.drawImage(pImg, e.tx, e.ty - 36, mGraphics.VCENTER | mGraphics.HCENTER);
            }
            // 2. Namek: 4 Cot xoay Rong Xanh bay khap map
            for (int i = namekTornadoes.Count - 1; i >= 0; i--)
            {
                PlanetTornado t = namekTornadoes[i];
                long dt = now - t.startMs;
                if (dt < 0L) continue;
                if (dt >= t.durMs) { namekTornadoes.RemoveAt(i); continue; }
                int curX = t.startX + t.dir * (int)(t.speed * dt / 1000L);
                int f = (int)((dt / 75L) % 6L);
                Image bImg = GetFrame((t.dir >= 0 ? "planet_b_1r_" : "planet_b_1l_") + f);
                if (bImg != null) g.drawImage(bImg, curX, t.y, mGraphics.VCENTER | mGraphics.HCENTER);
            }
            // 3. Trai Dat (Giang set tu troi xuong toan map) & Xayda (Tan du set do giat 5 lan)
            for (int i = planetStrikes.Count - 1; i >= 0; i--)
            {
                ActiveVfx s = planetStrikes[i];
                long dt = now - s.startMs;
                if (dt >= s.durationMs) { planetStrikes.RemoveAt(i); continue; }
                int f = (int)(dt * 6L / s.durationMs);
                if (f < 0) f = 0; if (f > 5) f = 5;
                if (s.tkId == 0)
                {
                    // Cot set giang tu dinh man hinh xuong dau muc tieu
                    g.setColor(0x38BDF8, 0.75f);
                    g.fillRect(s.tx - 6, GameScr.cmy, 12, System.Math.Max(10, s.ty - GameScr.cmy));
                    g.setColor(0xFEF08A, 0.90f);
                    g.fillRect(s.tx - 2, GameScr.cmy, 4, System.Math.Max(10, s.ty - GameScr.cmy));
                    Image bImg = GetFrame("planet_b_0_" + f);
                    if (bImg != null) g.drawImage(bImg, s.tx, s.ty - 52, mGraphics.VCENTER | mGraphics.HCENTER);
                    Image eImg = GetFrame("planet_e_0_" + f);
                    if (eImg != null) g.drawImage(eImg, s.tx, s.ty - 16, mGraphics.VCENTER | mGraphics.HCENTER);
                }
                else
                {
                    // Xayda: Tan du tia set do giat lien tuc tren muc tieu
                    Image bImg = GetFrame("planet_b_2_" + f);
                    if (bImg != null) g.drawImage(bImg, s.tx, s.ty - 42, mGraphics.VCENTER | mGraphics.HCENTER);
                    Image eImg = GetFrame("planet_e_2_" + f);
                    if (eImg != null) g.drawImage(eImg, s.tx, s.ty - 16, mGraphics.VCENTER | mGraphics.HCENTER);
                }
            }"""

NEW_VFX = """            // 1. Giai doan 1 (Tu luc / Trieu hoi) & Giai doan 2 (No trung tam HOANH TRANG 2.3x CA 3 HANH TINH)
            for (int i = planetEffects.Count - 1; i >= 0; i--)
            {
                ActiveVfx e = planetEffects[i];
                long dt = now - e.startMs;
                if (dt >= e.durationMs) { planetEffects.RemoveAt(i); continue; }
                string prefix;
                int f;
                int drawSize = 185;
                if (e.tkId == 1)
                {
                    // Namek: cot anh sang luc bao ban len troi + trieu hoi Rong cuc to
                    int topY = GameScr.cmy - 20;
                    int beamH = System.Math.Max(60, e.ty - topY);
                    g.setColor(0x10B981, 0.35f);
                    g.fillRect(e.tx - 22, topY, 44, beamH);
                    g.setColor(0xA7F3D0, 0.55f);
                    g.fillRect(e.tx - 8, topY, 16, beamH);
                    if (dt < 950L) { prefix = "planet_c_1_"; f = (int)(dt * 6L / 950L); drawSize = 170 + (int)(dt * 75L / 950L); }
                    else
                    {
                        prefix = "planet_l_1_";
                        f = (int)((dt - 950L) * 6L / 650L);
                        drawSize = 255;
                        float alpha = System.Math.Max(0.04f, 0.28f * (1.0f - (float)(dt - 950L) / 650.0f));
                        g.setColor(0x10B981, alpha);
                        g.fillRect(GameScr.cmx, GameScr.cmy, GameCanvas.w, GameCanvas.h);
                    }
                }
                else
                {
                    if (dt < 1000L)
                    {
                        prefix = "planet_c_" + e.tkId + "_";
                        f = (int)(dt * 6L / 1000L);
                        drawSize = 145 + (int)(dt * 75L / 1000L);
                    }
                    else
                    {
                        prefix = "planet_e_" + e.tkId + "_";
                        f = (int)((dt - 1000L) * 6L / 900L);
                        drawSize = (e.tkId == 2) ? 280 : 270;
                        int flashCol = (e.tkId == 0) ? 0x38BDF8 : 0xDC2626;
                        float alpha = System.Math.Max(0.05f, 0.32f * (1.0f - (float)(dt - 1000L) / 900.0f));
                        g.setColor(flashCol, alpha);
                        g.fillRect(GameScr.cmx, GameScr.cmy, GameCanvas.w, GameCanvas.h);
                    }
                }
                if (f < 0) f = 0; if (f > 5) f = 5;
                Image pImg = GetFrame(prefix + f);
                if (pImg != null) g.drawImageScale(pImg, e.tx - drawSize / 2, (e.ty - 46) - drawSize / 2, drawSize, drawSize, 0);
            }
            // 2. Namek: 4 Cot xoay Rong Xanh bay khap map (186x186 + vet song nang luong luc bao phia sau)
            for (int i = namekTornadoes.Count - 1; i >= 0; i--)
            {
                PlanetTornado t = namekTornadoes[i];
                long dt = now - t.startMs;
                if (dt < 0L) continue;
                if (dt >= t.durMs) { namekTornadoes.RemoveAt(i); continue; }
                int curX = t.startX + t.dir * (int)(t.speed * dt / 1000L);
                int f = (int)((dt / 65L) % 6L);
                int trailX = curX - t.dir * 54;
                g.setColor(0x10B981, 0.40f);
                g.fillRect(System.Math.Min(curX, trailX), t.y - 16, 54, 32);
                g.setColor(0xA7F3D0, 0.65f);
                g.fillRect(System.Math.Min(curX, trailX), t.y - 6, 54, 12);
                Image bImg = GetFrame((t.dir >= 0 ? "planet_b_1r_" : "planet_b_1l_") + f);
                if (bImg != null) g.drawImageScale(bImg, curX - 93, t.y - 93, 186, 186, 0);
            }
            // 3. Trai Dat (Cot set tu troi) | Namek (No dau Rong khi xoai quet trung) | Xayda (5 dot set do toan map)
            if (planetStrikes.Count > 0)
            {
                ActiveVfx first = planetStrikes[planetStrikes.Count - 1];
                long fdt = now - first.startMs;
                if (fdt >= 0L && fdt < 260L)
                {
                    int fCol = (first.tkId == 0) ? 0xFEF08A : ((first.tkId == 1) ? 0x34D399 : 0xEF4444);
                    g.setColor(fCol, 0.22f * (1.0f - fdt / 260.0f));
                    g.fillRect(GameScr.cmx, GameScr.cmy, GameCanvas.w, GameCanvas.h);
                }
            }
            for (int i = planetStrikes.Count - 1; i >= 0; i--)
            {
                ActiveVfx s = planetStrikes[i];
                long dt = now - s.startMs;
                if (dt >= s.durationMs) { planetStrikes.RemoveAt(i); continue; }
                int f = (int)(dt * 6L / s.durationMs);
                if (f < 0) f = 0; if (f > 5) f = 5;
                if (s.tkId == 0)
                {
                    int topY = GameScr.cmy - 20;
                    int beamH = System.Math.Max(60, s.ty - topY);
                    g.setColor(0x38BDF8, 0.55f);
                    g.fillRect(s.tx - 14, topY, 28, beamH);
                    g.setColor(0xFEF08A, 0.85f);
                    g.fillRect(s.tx - 6, topY, 12, beamH);
                    g.setColor(0xFFFFFF, 0.95f);
                    g.fillRect(s.tx - 2, topY, 4, beamH);
                    Image bImg = GetFrame("planet_b_0_" + f);
                    if (bImg != null) g.drawImageScale(bImg, s.tx - 68, s.ty - 145, 136, 165, 0);
                    Image eImg = GetFrame("planet_e_0_" + f);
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
                }
            }"""

def main():
    for g in GAMES:
        ps = os.path.join("Assets", "Scripts", g, "ZeusThanKhiScr.cs")
        if os.path.exists(ps):
            with open(ps, "r", encoding="utf-8", errors="ignore") as f:
                sc = f.read().replace("\r\n", "\n")
            if "sub == 11" not in sc and OLD_SCR in sc:
                with open(ps, "w", encoding="utf-8") as f:
                    f.write(sc.replace(OLD_SCR, NEW_SCR, 1))
                print("[OK] Patched sub==11 in:", ps)
            else:
                print("[OK] Already patched:", ps)

        pv = os.path.join("Assets", "Scripts", g, "ZeusThanKhiVfx.cs")
        if os.path.exists(pv):
            with open(pv, "r", encoding="utf-8", errors="ignore") as f:
                sv = f.read().replace("\r\n", "\n")
            if "HOANH TRANG 2.3x CA 3 HANH TINH" not in sv and OLD_VFX in sv:
                with open(pv, "w", encoding="utf-8") as f:
                    f.write(sv.replace(OLD_VFX, NEW_VFX, 1))
                print("[OK] Boosted ALL 3 planets VFX in:", pv)
            else:
                print("[OK] Already boosted:", pv)

if __name__ == "__main__":
    main()

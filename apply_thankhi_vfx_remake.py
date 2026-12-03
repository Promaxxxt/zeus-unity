#!/usr/bin/env python3
import os

GAMES = ["Game1", "Game2", "Game3"]

OLD_RECT = """                        // Ve vong song nang luong bung no quang vu khi
                        int burstR = (int)(16 + (dt * 48L) / 1200L);
                        int burstCol = (tkId == 2103) ? 0x38BDF8 : (tkId == 2105 ? 0xC084FC : (tkId == 2106 ? 0xF87171 : 0xFACC15));
                        g.setColor(burstCol);
                        g.drawRect(floatX - burstR, floatY - burstR, burstR * 2, burstR * 2);"""

NEW_RECT = """                        // Bo khung vuong tho cu, dung hào quang mem"""

OLD_LOOP = """                if (e.tkId == 2106)
                {
                    float alpha = System.Math.Max(0.05f, 0.25f * (1.0f - (float)dt / (float)e.durationMs));
                    g.setColor(0xDC2626, alpha);
                    g.fillRect(GameScr.cmx, GameScr.cmy, GameCanvas.w, GameCanvas.h);
                }

                Image skImg = GetFrame("skill_" + e.tkId + "_" + f);
                if (skImg != null)
                {
                    int drawY = (e.tkId == 2104 || e.tkId == 2107) ? (e.ty - 36) : (e.ty - 22);
                    g.drawImage(skImg, e.tx, drawY, mGraphics.VCENTER | mGraphics.HCENTER);
                }"""

NEW_LOOP = """                // Chop sang man hinh rieng cho tung Than Khi (2103..2107)
                if (f >= 2 && f <= 5)
                {
                    int flCol = (e.tkId == 2103) ? 0x38BDF8 : ((e.tkId == 2105) ? 0xA855F7 : ((e.tkId == 2106) ? 0xDC2626 : 0xFACC15));
                    float alpha = System.Math.Max(0.04f, ((e.tkId == 2106 || e.tkId == 2107) ? 0.30f : 0.22f) * (1.0f - (float)dt / (float)e.durationMs));
                    g.setColor(flCol, alpha);
                    g.fillRect(GameScr.cmx, GameScr.cmy, GameCanvas.w, GameCanvas.h);
                }
                // Cot set vang tu troi giang xuong cho Pha Thien Kich (#2104) & De Vuong (#2107)
                if ((e.tkId == 2104 || e.tkId == 2107) && f >= 2 && f <= 4)
                {
                    int topY = GameScr.cmy - 20;
                    int beamH = System.Math.Max(60, e.ty - topY);
                    g.setColor(0xFACC15, 0.55f);
                    g.fillRect(e.tx - 16, topY, 32, beamH);
                    g.setColor(0xFFFFFF, 0.90f);
                    g.fillRect(e.tx - 5, topY, 10, beamH);
                }

                Image skImg = GetFrame("skill_" + e.tkId + "_" + f);
                if (skImg != null)
                {
                    int sz = (e.tkId == 2106 || e.tkId == 2107) ? 275 : 240;
                    int drawY = (e.tkId == 2104 || e.tkId == 2107) ? (e.ty - 52) : (e.ty - 38);
                    g.drawImageScale(skImg, e.tx - sz / 2, drawY - sz / 2, sz, sz, 0);
                }"""

def main():
    for g in GAMES:
        p = os.path.join("Assets", "Scripts", g, "ZeusThanKhiVfx.cs")
        if not os.path.exists(p):
            print("[SKIP]", p)
            continue
        with open(p, "r", encoding="utf-8", errors="ignore") as f:
            s = f.read().replace("\r\n", "\n")
        changed = False
        if OLD_RECT in s:
            s = s.replace(OLD_RECT, NEW_RECT, 1)
            changed = True
        if OLD_LOOP in s:
            s = s.replace(OLD_LOOP, NEW_LOOP, 1)
            changed = True
        if changed:
            with open(p, "w", encoding="utf-8") as f:
                f.write(s)
            print("[OK] Upgraded 5 Than Khi VFX in:", p)
        else:
            print("[OK] Already upgraded:", p)

if __name__ == "__main__":
    main()

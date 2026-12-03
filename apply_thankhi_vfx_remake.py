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

NEW_LOOP = """                // === HE THONG VFX 4 LOP CHUYEN DONG DOC LAP CHO 5 THAN KHI (2103..2107) ===
                float prog = (float)dt / (float)e.durationMs;
                int shakeX = (f >= 3 && f <= 5) ? (((int)(dt / 45L) % 2 == 0) ? 5 : -5) : 0;
                int shakeY = (f >= 3 && f <= 5) ? (((int)(dt / 60L) % 2 == 0) ? -4 : 4) : 0;

                // LOP 0: Chop sang toan man hinh tai dinh no (f = 2..5)
                if (f >= 2 && f <= 5)
                {
                    int flCol = (e.tkId == 2103) ? 0x38BDF8 : ((e.tkId == 2105) ? 0xA855F7 : ((e.tkId == 2106) ? 0xDC2626 : 0xFACC15));
                    float alpha = System.Math.Max(0.04f, ((e.tkId == 2106 || e.tkId == 2107) ? 0.30f : 0.22f) * (1.0f - prog));
                    g.setColor(flCol, alpha);
                    g.fillRect(GameScr.cmx, GameScr.cmy, GameCanvas.w, GameCanvas.h);
                }

                // LOP 1 (MAT DAT): Vong xung kich 2.5D gian no nhanh tai chan muc tieu
                Image ringImg = GetFrame("tk_ring_" + e.tkId);
                if (ringImg != null)
                {
                    int rw = (int)(120 + 240 * prog);
                    int rh = (int)(40 + 78 * prog);
                    g.drawImageScale(ringImg, e.tx - rw / 2, (e.ty + 2) - rh / 2, rw, rh, 0);
                }

                // LOP 2 (HAU CANH): Cot thien loi giang tu troi + vong xoai hau canh lech pha
                if ((e.tkId == 2103 || e.tkId == 2104 || e.tkId == 2107) && f >= 2 && f <= 5)
                {
                    int topY = GameScr.cmy - 20;
                    int beamH = System.Math.Max(60, e.ty - topY);
                    int bCol = (e.tkId == 2103) ? 0x38BDF8 : 0xFACC15;
                    int bw = (f == 3 || f == 4) ? 36 : 18;
                    g.setColor(bCol, 0.45f);
                    g.fillRect(e.tx - bw / 2 + shakeX, topY, bw, beamH);
                    g.setColor(0xFFFFFF, 0.85f);
                    g.fillRect(e.tx - bw / 6 + shakeX, topY, System.Math.Max(4, bw / 3), beamH);
                }
                int backF = (f >= 1) ? (f - 1) : 0;
                Image backImg = GetFrame("skill_" + e.tkId + "_" + backF);
                if (backImg != null && f >= 2 && f <= 6)
                {
                    int bSz = (int)(((e.tkId == 2106 || e.tkId == 2107) ? 310 : 275) * (0.92f + 0.20f * prog));
                    int bY = (e.tkId == 2104 || e.tkId == 2107) ? (e.ty - 58) : (e.ty - 44);
                    g.drawImageScale(backImg, e.tx - bSz / 2, bY - bSz / 2, bSz, bSz, 0);
                }

                // LOP 3 (TRUNG CANH - DON DANH CHINH): Sprite 8 frame chinh co nhip no + rung chan
                Image skImg = GetFrame("skill_" + e.tkId + "_" + f);
                if (skImg != null)
                {
                    float burstScale = (f == 3 || f == 4) ? 1.14f : ((f == 5) ? 1.06f : 1.0f);
                    int sz = (int)(((e.tkId == 2106 || e.tkId == 2107) ? 265 : 235) * burstScale);
                    int drawY = (e.tkId == 2104 || e.tkId == 2107) ? (e.ty - 52) : (e.ty - 38);
                    g.drawImageScale(skImg, e.tx - sz / 2 + shakeX, drawY - sz / 2 + shakeY, sz, sz, 0);
                }

                // LOP 4 (TIEN CANH): Tia lua / manh vo du chan bay rong phia truoc (lech pha +2 frame)
                if (f >= 3)
                {
                    int fgF = System.Math.Min(7, f + 2);
                    Image fgImg = GetFrame("skill_" + e.tkId + "_" + fgF);
                    if (fgImg != null)
                    {
                        int fgSz = (int)(260 + 95 * prog);
                        g.drawImageScale(fgImg, e.tx - fgSz / 2, (e.ty - 62) - fgSz / 2, fgSz, fgSz, 0);
                    }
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
            print("[OK] Upgraded 4-Layer 5 Than Khi VFX in:", p)
        else:
            print("[OK] Already upgraded:", p)


    
if __name__ == "__main__":
    main()

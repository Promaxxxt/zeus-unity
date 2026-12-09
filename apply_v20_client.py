#!/usr/bin/env python3
"""V20 Client Patch: Giao dien o Hon Hoan & khung trung bay ve tay co dien (Game1/Game2/Game3)."""
import os

HELPER_BLOCK = """        private static Image imgCellLock, imgCellNorm, imgCellSel, imgSlot10Norm, imgSlot10Sel, imgStageBg;
        private static bool hhUiLoaded = false;

        private static void EnsureHonHoanUiTex()
        {
            if (hhUiLoaded) return;
            hhUiLoaded = true;
            imgCellLock = GameCanvas.loadImage("/HonHoanUI/hh_cell_locked.png");
            imgCellNorm = GameCanvas.loadImage("/HonHoanUI/hh_cell_normal.png");
            imgCellSel  = GameCanvas.loadImage("/HonHoanUI/hh_cell_selected.png");
            imgSlot10Norm = GameCanvas.loadImage("/HonHoanUI/hh_slot10_normal.png");
            imgSlot10Sel  = GameCanvas.loadImage("/HonHoanUI/hh_slot10_selected.png");
            imgStageBg  = GameCanvas.loadImage("/HonHoanUI/hh_stage_bg.png");
        }
"""

for ns in ("Game1", "Game2", "Game3"):
    p = f"Assets/Scripts/{ns}/ZeusHonHoanScr.cs"
    if not os.path.exists(p):
        continue
    t = open(p, "r", encoding="utf-8").read()

    if "EnsureHonHoanUiTex()" not in t:
        anchor_cls = "        public static void open()"
        assert anchor_cls in t, f"open() anchor missing in {p}"
        t = t.replace(anchor_cls, HELPER_BLOCK + "\n" + anchor_cls, 1)

    # Call EnsureHonHoanUiTex() inside paint
    old_p = 'ZeusUI.DrawDragonFrame(g, false, px, py, "THẬP HOÀN THẦN CẤP", sub);'
    if "EnsureHonHoanUiTex();\n            ZeusUI.DrawDragonFrame" not in t:
        assert old_p in t, f"DrawDragonFrame anchor missing in {p}"
        t = t.replace(old_p, "EnsureHonHoanUiTex();\n            " + old_p, 1)

    # Replace 3x3 cell background
    old_cell = '                ZeusUI.DrawDragonBtn(g, cx, cy, cw, ch, isSel ? 1 : (tier > 0 ? 2 : 0), "");'
    new_cell = """                Image cBg = isSel ? imgCellSel : (tier > 0 ? imgCellNorm : imgCellLock);
                if (cBg != null) g.drawImageScale(cBg, cx, cy, cw, ch, 0);
                else ZeusUI.DrawDragonBtn(g, cx, cy, cw, ch, isSel ? 1 : (tier > 0 ? 2 : 0), "");"""
    if old_cell in t:
        t = t.replace(old_cell, new_cell, 1)

    # Replace Slot 10 wide bar background
    old_s10 = '            ZeusUI.DrawDragonBtn(g, gx, y10, tbw, 25, (sel == 9) ? 1 : (t10 > 0 ? 2 : 0), "");'
    new_s10 = """            Image s10Bg = (sel == 9) ? imgSlot10Sel : imgSlot10Norm;
            if (s10Bg != null) g.drawImageScale(s10Bg, gx, y10, tbw, 25, 0);
            else ZeusUI.DrawDragonBtn(g, gx, y10, tbw, 25, (sel == 9) ? 1 : (t10 > 0 ? 2 : 0), "");"""
    if old_s10 in t:
        t = t.replace(old_s10, new_s10, 1)

    # Replace Showcase stage flat fillRect with hand-painted slate plaque
    old_stg = """            g.setColor(0x0F172A, 0.92f);
            g.fillRect(stX, stY, stW, stH);
            g.setColor(0xD97706, 0.90f);
            g.drawRect(stX, stY, stW, stH);"""
    new_stg = """            if (imgStageBg != null) g.drawImageScale(imgStageBg, stX, stY, stW, stH, 0);
            else { g.setColor(0x0F172A, 0.92f); g.fillRect(stX, stY, stW, stH); g.setColor(0xD97706, 0.90f); g.drawRect(stX, stY, stW, stH); }"""
    if old_stg in t:
        t = t.replace(old_stg, new_stg, 1)

    open(p, "w", encoding="utf-8").write(t)
    print("[OK]", p)

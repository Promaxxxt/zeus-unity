#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
NroNats Client Patcher (Game1, Game2, Game3):
Chuyen 2 nut Skill Than Khi & Skill 13 (Hanh Tinh) sang phia BEN TRAI cua 12 o skill cu.
"""
import os, re, sys

ROOT = sys.argv[1] if len(sys.argv) > 1 else os.getcwd()
SCRIPTS = os.path.join(ROOT, "Assets", "Scripts")
TABS = ["Game1", "Game2", "Game3"]

NEW_METHOD = """        private static void GetExtraBtnCoords(out int bx, out int byTop, out int byBot, out int sz)
        {
            sz = 28;
            int step = (GameScr.wSkill > 0) ? GameScr.wSkill : 32;
            int minX = 0, minY = GameCanvas.h - 72, maxY = GameCanvas.h - 40;
            if (GameScr.xS != null && GameScr.xS.Length > 0)
            {
                minX = 9999; minY = 9999; maxY = -9999;
                for (int i = 0; i < GameScr.xS.Length; i++)
                {
                    if (GameScr.xS[i] < minX) minX = GameScr.xS[i];
                    if (GameScr.yS[i] < minY) minY = GameScr.yS[i];
                    if (GameScr.yS[i] > maxY) maxY = GameScr.yS[i];
                }
                if (minY == maxY) minY = maxY - 32;
            }
            bx = GameScr.xSkill + minX - step;
            if (bx < 4) bx = 4;
            byTop = minY;
            byBot = maxY;
        }"""

patched = 0
for tab in TABS:
    p = os.path.join(SCRIPTS, tab, "ZeusHudTheme.cs")
    if not os.path.exists(p):
        print(f"  [SKIP] Khong tim thay {p}")
        continue
    t = open(p, "r", encoding="utf-8").read()
    t_new, n = re.subn(
        r"        private static void GetExtraBtnCoords\(out int bx, out int byTop, out int byBot, out int sz\)\s*\{.*?\n        \}",
        lambda m: NEW_METHOD,
        t, count=1, flags=re.S
    )
    if n != 1:
        raise RuntimeError(f"[FAIL] {tab}/ZeusHudTheme.cs: expected 1 match, got {n}")
    open(p, "w", encoding="utf-8").write(t_new)
    print(f"  [OK] {tab}/ZeusHudTheme.cs -> 2 nut Skill Than Khi & Skill 13 da chuyen sang BEN TRAI 12 o skill")
    patched += 1

print(f"\n=== DONE! PATCHED {patched} CLIENT TAB(S) ===")

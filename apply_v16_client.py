import re
import os
import shutil
for _s in (1, 2, 3, 4):
    _old_hh = os.path.join("Assets", "Resources", f"x{_s}", "HonHoanVfx")
    if os.path.isdir(_old_hh):
        shutil.rmtree(_old_hh)
    _old_ic = os.path.join("Assets", "Resources", f"x{_s}", "IconChucNang", "iconhonhoan.png")
    if os.path.isfile(_old_ic):
        os.remove(_old_ic)
#!/usr/bin/env python3
"""Auto-patcher dong bo Hon Hoan V5 (10 vong + HK10 + tach lop 3D Back/Front) cho Game1, Game2, Game3."""
import os

GAMES = ("Game1", "Game2", "Game3")

def patch_file(path, anchor, replacement, marker):
    if not os.path.isfile(path):
        print(f"[SKIP] Khong thay: {path}")
        return False
    txt = open(path, "r", encoding="utf-8", errors="ignore").read()
    if marker in txt:
        print(f"[OK-DA-VA] {path} ({marker})")
        return True
    if anchor not in txt:
        print(f"[CANH-BAO] Khong thay anchor trong {path}: {anchor[:70]!r}")
        return False
    txt = txt.replace(anchor, replacement, 1)
    open(path, "w", encoding="utf-8").write(txt)
    print(f"[DA-VA] {path}")
    return True

# 1. Dong bo ZeusHonHoanVfx.cs va ZeusHonHoanScr.cs sang Game2, Game3
for fname in ("ZeusHonHoanVfx.cs", "ZeusHonHoanScr.cs"):
    src_p = os.path.join("Assets", "Scripts", "Game1", fname)
    if not os.path.isfile(src_p):
        print(f"[LOI] Khong thay file goc: {src_p}")
        continue
    src_txt = open(src_p, "r", encoding="utf-8").read()
    for g in ("Game2", "Game3"):
        dst_dir = os.path.join("Assets", "Scripts", g)
        if not os.path.isdir(dst_dir):
            continue
        dst_p = os.path.join(dst_dir, fname)
        open(dst_p, "w", encoding="utf-8").write(src_txt.replace("namespace Game1", f"namespace {g}"))
        print(f"[DONG-BO] {dst_p}")

# 2. Va cac file core tren ca Game1, Game2, Game3
for g in GAMES:
    root = os.path.join("Assets", "Scripts", g)
    if not os.path.isdir(root):
        continue

    # 2a. Controller.cs: case 126
    patch_file(
        os.path.join(root, "Controller.cs"),
        "case 121:\n                    ZeusThanKhiScr.onMessage(msg);\n                    break;",
        "case 121:\n                    ZeusThanKhiScr.onMessage(msg);\n                    break;\n                    case 126:\n                    ZeusHonHoanScr.onMessage(msg);\n                    break;",
        "ZeusHonHoanScr.onMessage"
    )

    # 2b. Char.cs: tach lop 3D Back/Front
    char_p = os.path.join(root, "Char.cs")
    if os.path.isfile(char_p):
        ctxt = open(char_p, "r", encoding="utf-8", errors="ignore").read()
        old_v1 = "ZeusHonHoanVfx.PaintCharRings(g, this);\n            "
        if old_v1 in ctxt:
            ctxt = ctxt.replace(old_v1, "")
            open(char_p, "w", encoding="utf-8").write(ctxt)
    patch_file(
        char_p,
        "paintAuraBehind(g);",
        "paintAuraBehind(g);\n                ZeusHonHoanVfx.PaintCharRingsBack(g, this);",
        "ZeusHonHoanVfx.PaintCharRingsBack"
    )
    patch_file(
        char_p,
        "paintAuraFront(g);",
        "paintAuraFront(g);\n                    ZeusHonHoanVfx.PaintCharRingsFront(g, this);",
        "ZeusHonHoanVfx.PaintCharRingsFront"
    )

    # 2c. GameScr.cs: ve VFX 4 Hon Ky chu dong
    patch_file(
        os.path.join(root, "GameScr.cs"),
        "ZeusHudTheme.PaintExtraSkillButtons(g);",
        "ZeusHonHoanVfx.PaintWorldVfx(g);\n                ZeusHudTheme.PaintExtraSkillButtons(g);",
        "ZeusHonHoanVfx.PaintWorldVfx"
    )

    # 2d. IconChucNang.cs: them nut Hon Hoan (index 15)
    icn_p = os.path.join(root, "BagVip", "IconChucNang.cs")
    patch_file(icn_p, "public static Image[] imgIcon = new Image[15];", "public static Image[] imgIcon = new Image[16];", "new Image[16]")
    patch_file(
        icn_p,
        'public static string[] namePNG = new string[15] { "menuauto", "tuido", "phucloi", "iconvongquay", "iconcauca", "iconvip", "iconbangtin", "icontaixiu", "iconruong", "iconkhamngoc", "iconptn", "icongiftcode", "iconbxh", "iconsocial", "iconthankhi" };',
        'public static string[] namePNG = new string[16] { "menuauto", "tuido", "phucloi", "iconvongquay", "iconcauca", "iconvip", "iconbangtin", "icontaixiu", "iconruong", "iconkhamngoc", "iconptn", "icongiftcode", "iconbxh", "iconsocial", "iconthankhi", "iconhonhoan" };',
        '"iconhonhoan"'
    )
    patch_file(
        icn_p,
        'public static string[] nameChucNang = new string[15] { "Menu Auto", "Túi đồ", "Phúc lợi", "Vòng quay", "Câu Cá", "VIP", "Bảng Tin", "Tài Xỉu", "Sưu Tầm", "Khảm Ngọc", "Phòng TN", "Giftcode", "BXH", "Cộng Đồng", "Thần Khí" };',
        'public static string[] nameChucNang = new string[16] { "Menu Auto", "Túi đồ", "Phúc lợi", "Vòng quay", "Câu Cá", "VIP", "Bảng Tin", "Tài Xỉu", "Sưu Tầm", "Khảm Ngọc", "Phòng TN", "Giftcode", "BXH", "Cộng Đồng", "Thần Khí", "Hồn Hoàn" };',
        '"Hồn Hoàn"'
    )
    patch_file(
        icn_p,
        "if (i == 14) { isShow = false; ZeusThanKhiScr.open(); ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent(); }",
        "if (i == 14) { isShow = false; ZeusThanKhiScr.open(); ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent(); }\n                            if (i == 15) { isShow = false; ZeusHonHoanScr.open(); ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent(); }",
        "ZeusHonHoanScr.open()"
    )

    # 2e. ZeusHudTheme.cs: Nut Bat/Tat Hon Hoan + 4 nut Hon Ky chu dong (3, 6, 9, 10)
    hud_paint_add = """            // 3. Nut Bat/Tat Hon Hoan + 4 nut Hon Ky chu dong (3,6,9,10) khi dang bat
            int hhX = bx - ((GameScr.wSkill > 0) ? GameScr.wSkill : 32);
            if (hhX >= 4)
            {
                Image hhBtn = ZeusHonHoanVfx.GetTex(ZeusHonHoanScr.myEnabled ? "btn_hh_on" : "btn_hh_off");
                if (hhBtn != null) g.drawImage(hhBtn, hhX, byBot, 0);
                else
                {
                    g.setColor(ZeusHonHoanScr.myEnabled ? 0xD97706 : 0x374151, 0.85f);
                    g.fillRect(hhX, byBot, sz - 2, sz - 2);
                    mFont.tahoma_7b_white.drawString(g, "HH", hhX + 13, byBot + 8, mFont.CENTER);
                }

                if (ZeusHonHoanScr.myEnabled)
                {
                    int[] hkSlots = { 3, 6, 9, 10 };
                    int[] hkIdx = { 2, 5, 8, 9 };
                    long[] hkCd = { ZeusHonHoanScr.cd3EndMs, ZeusHonHoanScr.cd6EndMs, ZeusHonHoanScr.cd9EndMs, ZeusHonHoanScr.cd10EndMs };
                    long nowMs = mSystem.currentTimeMillis();
                    int drawn = 0;
                    for (int k = 0; k < 4; k++)
                    {
                        if (ZeusHonHoanScr.myRings[hkIdx[k]] <= 0) continue;
                        int kx = hhX;
                        int ky = byTop - drawn * 28;
                        if (ky < 4) break;
                        Image hkImg = ZeusHonHoanVfx.GetTex("hk_" + hkSlots[k]);
                        if (hkImg != null) g.drawImage(hkImg, kx + 1, ky + 1, 0);
                        else
                        {
                            g.setColor(0x7C3AED, 0.85f);
                            g.fillRect(kx, ky, 24, 24);
                            mFont.tahoma_7b_yellow.drawString(g, "H" + hkSlots[k], kx + 12, ky + 7, mFont.CENTER);
                        }
                        long rMs = hkCd[k] - nowMs;
                        if (rMs > 0L)
                        {
                            g.setColor(0x000000, 0.58f);
                            g.fillRect(kx + 1, ky + 1, 24, 24);
                            mFont.tahoma_7b_yellow.drawString(g, "" + ((rMs + 999L) / 1000L), kx + 13, ky + 7, mFont.CENTER);
                        }
                        drawn++;
                    }
                }
            }
        }"""

    hud_update_add = """                if (GameCanvas.isPointerHoldIn(bx - 2, byBot - 2, sz + 4, sz + 4))
                {
                    GameCanvas.clearAllPointerEvent();
                    ZeusThanKhiScr.sendAction(6, 0);
                    return true;
                }
                int hhX = bx - ((GameScr.wSkill > 0) ? GameScr.wSkill : 32);
                if (hhX >= 4)
                {
                    if (GameCanvas.isPointerHoldIn(hhX - 2, byBot - 2, sz + 4, sz + 4))
                    {
                        GameCanvas.clearAllPointerEvent();
                        ZeusHonHoanScr.sendAction(1, 0);
                        return true;
                    }
                    if (ZeusHonHoanScr.myEnabled)
                    {
                        int[] hkSlots = { 3, 6, 9, 10 };
                        int[] hkIdx = { 2, 5, 8, 9 };
                        int drawn = 0;
                        for (int k = 0; k < 4; k++)
                        {
                            if (ZeusHonHoanScr.myRings[hkIdx[k]] <= 0) continue;
                            int ky = byTop - drawn * 28;
                            if (ky < 4) break;
                            if (GameCanvas.isPointerHoldIn(hhX - 2, ky - 2, 28, 28))
                            {
                                GameCanvas.clearAllPointerEvent();
                                ZeusHonHoanScr.sendAction(3, (sbyte)hkSlots[k]);
                                return true;
                            }
                            drawn++;
                        }
                    }
                }"""

    hud_p = os.path.join(root, "ZeusHudTheme.cs")
    patch_file(
        hud_p,
        "                mFont.tahoma_7b_yellow.drawString(g, \"\" + ((pRemMs + 999L) / 1000L), bx + 13, byBot + 8, mFont.CENTER);\n            }\n        }",
        "                mFont.tahoma_7b_yellow.drawString(g, \"\" + ((pRemMs + 999L) / 1000L), bx + 13, byBot + 8, mFont.CENTER);\n            }\n" + hud_paint_add,
        "ZeusHonHoanScr.myEnabled"
    )
    patch_file(
        hud_p,
        "                if (GameCanvas.isPointerHoldIn(bx - 2, byBot - 2, sz + 4, sz + 4))\n                {\n                    GameCanvas.clearAllPointerEvent();\n                    ZeusThanKhiScr.sendAction(6, 0);\n                    return true;\n                }",
        hud_update_add,
        "ZeusHonHoanScr.sendAction(1, 0)"
    )


    # 2f. ZeusSfx.cs: them am thanh studio Hon Hoan
    sfx_p = os.path.join(root, "ZeusSfx.cs")
    patch_file(
        sfx_p,
        '        public static void PlayUpgrade()\n        {\n            Play("upgrade_ok", 0.85f, 1.0f);\n        }',
        """        public static void PlayUpgrade()
        {
            Play("upgrade_ok", 0.85f, 1.0f);
        }

        public static void PlayHonHoanLock(int orderIdx)
        {
            float p = 0.92f + orderIdx * 0.03f;
            Play("hh_lock", 0.78f, p);
        }

        public static void PlayHonHoanBurst()
        {
            Play("hh_burst", 0.75f, 1.0f);
        }

        public static void PlayHonHoanSkill(int slot)
        {
            if (slot == 3) Play("hh_hk3", 0.90f, 1.0f);
            else if (slot == 6) Play("hh_hk6", 0.90f, 1.0f);
            else Play("hh_hk9", 0.95f, slot == 10 ? 0.92f : 1.0f);
        }""",
        "PlayHonHoanLock"
    )

print("Hoan tat dong bo Client Unity V5 (10 vong, Game1-Game3)!")

# ==============================================================================
# PHAN 3 (V15): CHUYEN DOI THAN KHI -> HON KY + VFX KHOP HON KY x CAP BAC HON HOAN
# ==============================================================================

v15_vfx_helpers = """        private static Image GetHonKyTex(string key)
        {
            Image img;
            string ck = "hk_" + key;
            if (frameCache.TryGetValue(ck, out img)) return img;
            img = GameCanvas.loadImage("/HonKyVfx/" + key + ".png");
            frameCache[ck] = img;
            return img;
        }

        private static int GetTierColor(int tier)
        {
            if (tier == 1) return 0xE2EEFF;
            if (tier == 2) return 0xFFD93D;
            if (tier == 3) return 0xC060FF;
            if (tier == 4) return 0x7C3AED;
            if (tier == 5) return 0xEF233C;
            return 0xFFCC00;
        }

        private static Image GetFrame(string key)"""

v15_spawn_method = """        public static void SpawnSkillVfx(int ownerId, int tkId, int tx, int ty)
        {
            SpawnSkillVfx(ownerId, tkId, tx, ty, 10, 6);
        }

        public static void SpawnSkillVfx(int ownerId, int tkId, int tx, int ty, int ringSlot, int ringTier)
        {
            long now = mSystem.currentTimeMillis();
            int rTier = (ringTier < 1 || ringTier > 6) ? 6 : ringTier;
            int rSlot = (ringSlot == 3 || ringSlot == 6 || ringSlot == 9 || ringSlot == 10) ? ringSlot : 10;
            bool isGodGold10 = (rSlot == 10 && rTier == 6);
            long dur = (rSlot == 3) ? 850L : ((rSlot == 6) ? 1050L : ((rSlot == 9) ? 1300L : (isGodGold10 ? 1650L : 1400L)));
            effects.Add(new ActiveVfx { ownerId = ownerId, tkId = tkId, tx = tx, ty = ty, ringSlot = rSlot, ringTier = rTier, startMs = now, durationMs = dur });
            castStartMs[ownerId] = now;
            if (tkId == 2107) shieldUntil[ownerId] = now + (isGodGold10 ? 6000L : 3500L);
            Char meHk = Char.myCharz();
            if (meHk != null && meHk.charID == ownerId) ZeusSfx.PlayHonHoanSkill(rSlot);
            if (effects.Count > 24) effects.RemoveAt(0);
        }"""

v15_paint_block = """                // ===== V15.1 CINEMA AAA VFX HON KY (5 He x 4 Tang Vong x 6 Mau) =====
                int rSlot = (e.ringSlot == 3 || e.ringSlot == 6 || e.ringSlot == 9 || e.ringSlot == 10) ? e.ringSlot : 10;
                int rTier = (e.ringTier < 1 || e.ringTier > 6) ? 6 : e.ringTier;
                bool isGodGold10 = (rSlot == 10 && rTier == 6);
                int tierCol = GetTierColor(rTier);
                double prog = (double)dt / (double)e.durationMs;
                if (prog < 0.0) prog = 0.0;
                if (prog > 1.0) prog = 1.0;

                // 1. Chop sang man hinh nhe nhang theo tang vong (Vong 3 khong chop man hinh)
                if (rSlot >= 6 && f >= 1 && f <= 4)
                {
                    float baseAlpha = (rSlot == 6) ? 0.08f : ((rSlot == 9) ? 0.16f : (isGodGold10 ? 0.28f : 0.20f));
                    float alpha = System.Math.Max(0.02f, baseAlpha * (1.0f - (float)prog));
                    g.setColor(tierCol, alpha);
                    g.fillRect(GameScr.cmx, GameScr.cmy, GameCanvas.w, GameCanvas.h);
                }

                // 2. Cot sang giang thien AAA (pillar_t1..t6) cho Vong 9 & Vong 10
                if (rSlot >= 9 && prog >= 0.05 && prog <= 0.78)
                {
                    Image pil = GetHonKyTex("pillar_t" + rTier);
                    int topY = GameScr.cmy - 24;
                    int beamH = System.Math.Max(110, e.ty - topY + 18);
                    double pScale = (prog < 0.20) ? (0.45 + (prog / 0.20) * 0.65) : ((prog > 0.60) ? System.Math.Max(0.20, 1.10 - (prog - 0.60) * 4.5) : 1.10);
                    int basePw = (rSlot == 9) ? 74 : (isGodGold10 ? 148 : 106);
                    int pw = (int)(basePw * pScale);
                    if (pil != null && pw > 8)
                    {
                        g.drawImageScale(pil, e.tx - pw / 2, topY, pw, beamH, 0);
                    }
                }

                // 3. Vong song chan dong duoi chan (ring_1..6 / ring_sp10) mo rong muot
                Image ringTex = ZeusHonHoanVfx.GetTex(isGodGold10 ? "ring_sp10" : ("ring_" + rTier));
                if (ringTex != null)
                {
                    int ringCount = (rSlot <= 6) ? 1 : (isGodGold10 ? 3 : 2);
                    int maxW = (rSlot == 3) ? 175 : ((rSlot == 6) ? 265 : ((rSlot == 9) ? 375 : (isGodGold10 ? 580 : 450)));
                    for (int ri = 0; ri < ringCount; ri++)
                    {
                        double rp = prog - ri * 0.11;
                        if (rp <= 0.0) continue;
                        if (rp > 1.0) rp = 1.0;
                        double ease = 1.0 - (1.0 - rp) * (1.0 - rp);
                        int rw = (int)(60 + ease * maxW);
                        int rh = (int)(rw * 0.36);
                        g.drawImageScale(ringTex, e.tx - rw / 2, e.ty - 10 - ri * 12 - rh / 2, rw, rh, 0);
                    }
                }

                // 4. Artwork AAA Hon Ky HD (hk_2103..2107_t1..t6) phong to muot + nhip dap nang luong
                Image hkImg = GetHonKyTex("hk_" + e.tkId + "_t" + rTier);
                if (hkImg != null)
                {
                    int baseSz = (rSlot == 3) ? 148 : ((rSlot == 6) ? 204 : ((rSlot == 9) ? 268 : (isGodGold10 ? 388 : 316)));
                    double pop;
                    if (prog < 0.18) pop = 0.42 + (prog / 0.18) * 0.72;
                    else if (prog < 0.76) pop = 1.14 + 0.05 * System.Math.Sin(prog * 22.0);
                    else pop = System.Math.Max(0.15, 1.14 - ((prog - 0.76) / 0.24) * 0.95);
                    int sz = (int)(baseSz * pop);
                    int yLift = (e.tkId == 2107) ? 68 : ((e.tkId == 2104) ? 56 : ((e.tkId == 2105) ? 48 : 42));
                    int drawY = e.ty - yLift;
                    g.drawImageScale(hkImg, e.tx - sz / 2, drawY - sz / 2, sz, sz, 0);
                }

                // 5. Hat nang luong (spark_1..6) xoay bay len quanh vung tung chieu
                Image spImg = ZeusHonHoanVfx.GetTex("spark_" + rTier);
                if (spImg != null && prog < 0.92)
                {
                    int spCnt = (rSlot == 3) ? 4 : ((rSlot == 6) ? 7 : ((rSlot == 9) ? 11 : (isGodGold10 ? 16 : 12)));
                    int spRad = (rSlot == 3) ? 55 : ((rSlot == 6) ? 88 : ((rSlot == 9) ? 128 : (isGodGold10 ? 185 : 148)));
                    for (int k = 0; k < spCnt; k++)
                    {
                        double ang = k * (6.283 / spCnt) + prog * 4.2;
                        double rad = spRad * (0.35 + prog * 0.75);
                        int sx = e.tx + (int)(System.Math.Cos(ang) * rad);
                        int sy = e.ty - 20 - (int)(prog * (75 + (k % 4) * 24)) + (int)(System.Math.Sin(ang) * (rad * 0.32));
                        int ssz = (rSlot >= 9) ? 20 : 14;
                        g.drawImageScale(spImg, sx - ssz / 2, sy - ssz / 2, ssz, ssz, 0);
                    }
                }
                // ===== END V15.1 CINEMA AAA VFX HON KY =====
"""

old_paint_anchor = """                // Chop sang man hinh rieng cho tung Than Khi (2103..2107)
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

old_spawn_anchor = """        public static void SpawnSkillVfx(int ownerId, int tkId, int tx, int ty)
        {
            long now = mSystem.currentTimeMillis();
            long dur = (tkId == 2106) ? 1450L : (tkId == 2103 ? 1250L : 1150L);
            effects.Add(new ActiveVfx { ownerId = ownerId, tkId = tkId, tx = tx, ty = ty, startMs = now, durationMs = dur });
            castStartMs[ownerId] = now;
            if (tkId == 2107) shieldUntil[ownerId] = now + 4000L;
            if (effects.Count > 24) effects.RemoveAt(0);
        }"""

for g in GAMES:
    root = os.path.join("Assets", "Scripts", g)
    if not os.path.isdir(root):
        continue

    # 3a. IconChucNang.cs: doi nhan "Thần Khí" -> "Hồn Kỹ"
    icn_p = os.path.join(root, "BagVip", "IconChucNang.cs")
    if os.path.isfile(icn_p):
        itxt = open(icn_p, "r", encoding="utf-8", errors="ignore").read()
        if '"Thần Khí"' in itxt:
            itxt = itxt.replace('"Thần Khí"', '"Hồn Kỹ"')
            open(icn_p, "w", encoding="utf-8").write(itxt)
            print(f"[DA-VA] {icn_p} (Thần Khí -> Hồn Kỹ)")

    # 3b. ZeusThanKhiScr.cs: doi ten 5 Hon Ky + doc them ringSlot & ringTier trong sub == 2
    scr_p = os.path.join(root, "ZeusThanKhiScr.cs")
    if os.path.isfile(scr_p):
        stxt = open(scr_p, "r", encoding="utf-8", errors="ignore").read()
        stxt = stxt.replace(
            'private static readonly string[] NAMES = { "Thời Không Chung", "Phá Thiên Kích", "Vạn Quái Ma Thương", "Huyết Sát Ma Khí", "Đế Vương Thần Khí" };',
            'private static readonly string[] NAMES = { "Thời Không Ngưng Đọng", "Lôi Long Phá Thiên", "Vạn Thương Trảm Diệt", "Huyết Hải Tu La", "Đế Vương Phán Quyết" };'
        )
        stxt = stxt.replace('"THẦN KHÍ NRONATS"', '"HỒN KỸ TỐI THƯỢNG"')
        open(scr_p, "w", encoding="utf-8").write(stxt)
        patch_file(
            scr_p,
            "                    int tx = msg.reader().readShort();\n                    int ty = msg.reader().readShort();\n                    ZeusThanKhiVfx.SpawnSkillVfx(oid, tid, tx, ty);",
            "                    int tx = msg.reader().readShort();\n                    int ty = msg.reader().readShort();\n                    int rSlot = 10;\n                    int rTier = 6;\n                    try { if (msg.reader().available() >= 2) { rSlot = msg.reader().readByte(); rTier = msg.reader().readByte(); } } catch (Exception) { }\n                    ZeusThanKhiVfx.SpawnSkillVfx(oid, tid, tx, ty, rSlot, rTier);",
            "SpawnSkillVfx(oid, tid, tx, ty, rSlot, rTier)"
        )

    # 3c. ZeusThanKhiVfx.cs: nang cap VFX Engine V15 (khop 5 He Hon Ky x 4 Tang Vong x 6 Mau)
    vfx_p = os.path.join(root, "ZeusThanKhiVfx.cs")
    patch_file(
        vfx_p,
        "            public long startMs;\n            public long durationMs;\n        }",
        "            public long startMs;\n            public long durationMs;\n            public int ringSlot;\n            public int ringTier;\n        }",
        "public int ringTier;"
    )
    patch_file(
        vfx_p,
        "        private static Image GetFrame(string key)",
        v15_vfx_helpers,
        "GetHonKyTex"
    )
    patch_file(
        vfx_p,
        old_spawn_anchor,
        v15_spawn_method,
        "int ringSlot, int ringTier)"
    )
    if os.path.isfile(vfx_p):
        _vtxt = open(vfx_p, "r", encoding="utf-8", errors="ignore").read()
        if "V15.1 CINEMA AAA VFX HON KY" in _vtxt:
            print(f"[OK-DA-VA] {vfx_p} (V15.1 CINEMA AAA VFX HON KY)")
        elif "V15 VFX HON KY x CAP BAC HON HOAN" in _vtxt:
            _vtxt_new, _n = re.subn(
                r"                // ===== V15 VFX HON KY x CAP BAC HON HOAN.*?// ===== END V15 VFX HON KY =====\n?",
                v15_paint_block,
                _vtxt,
                count=1,
                flags=re.S
            )
            if _n == 1:
                open(vfx_p, "w", encoding="utf-8").write(_vtxt_new)
                print(f"[DA-NANG-CAP-V15.1] {vfx_p} (Cinema AAA VFX)")
            else:
                print(f"[CANH-BAO] Khong the nang cap V15 -> V15.1 trong {vfx_p}")
        else:
            patch_file(vfx_p, old_paint_anchor, v15_paint_block, "V15.1 CINEMA AAA VFX HON KY")

print("Hoan tat cap nhat Client V15 (Full V13 Hon Hoan + 5 He Hon Ky + 144 VFX HD khop Cap Bac Hon Hoan) cho Game1, Game2, Game3!")

# ==============================================================================
# PHAN 4 (V16): 2-PHASE TIMING (VONG HH + ANH TEN SKILL -> 380ms -> VFX HON KY TREN CUNG)
# ==============================================================================

v16_title_fields = """        private class TitleBanner
        {
            public int ownerId;
            public int tkId;
            public int ringSlot;
            public int tx, ty;
            public long startMs;
            public long durationMs;
        }
        private static readonly List<TitleBanner> titleBanners = new List<TitleBanner>();

        public static void SpawnSkillTitle(int ownerId, int tkId, int ringSlot, int tx, int ty)
        {
            long now = mSystem.currentTimeMillis();
            int rSlot = (ringSlot == 3 || ringSlot == 6 || ringSlot == 9 || ringSlot == 10) ? ringSlot : 10;
            int normTk = (tkId >= 2103 && tkId <= 2107) ? tkId : 0;
            // Tranh trung 2 banner cung luc (uu tien banner co He Hon Ky 2103..2107)
            for (int i = titleBanners.Count - 1; i >= 0; i--)
            {
                if (titleBanners[i].ownerId == ownerId && now - titleBanners[i].startMs < 350L)
                {
                    if (normTk == 0 && titleBanners[i].tkId >= 2103) return;
                    titleBanners.RemoveAt(i);
                }
            }
            titleBanners.Add(new TitleBanner
            {
                ownerId = ownerId,
                tkId = normTk,
                ringSlot = rSlot,
                tx = tx,
                ty = ty,
                startMs = now,
                durationMs = (rSlot >= 9) ? 1650L : 1400L
            });
            if (titleBanners.Count > 12) titleBanners.RemoveAt(0);
        }

        private static Image GetTitleTex(int tkId, int ringSlot)
        {
            string key = "t_" + tkId + "_s" + ringSlot;
            Image img;
            if (frameCache.TryGetValue(key, out img)) return img;
            img = GameCanvas.loadImage("/HonKyTitle/title_" + tkId + "_s" + ringSlot + ".png");
            if (img == null && tkId != 0)
                img = GameCanvas.loadImage("/HonKyTitle/title_0_s" + ringSlot + ".png");
            frameCache[key] = img;
            return img;
        }

        public static void PaintWorldEffectsTop(mGraphics g)
        {
            PaintWorldEffects(g, mSystem.currentTimeMillis());
        }

        private static Image GetHonKyTex(string key)"""

v16_spawn_vfx = """        public static void SpawnSkillVfx(int ownerId, int tkId, int tx, int ty, int ringSlot, int ringTier)
        {
            long now = mSystem.currentTimeMillis();
            int rTier = (ringTier < 1 || ringTier > 6) ? 6 : ringTier;
            int rSlot = (ringSlot == 3 || ringSlot == 6 || ringSlot == 9 || ringSlot == 10) ? ringSlot : 10;
            bool isGodGold10 = (rSlot == 10 && rTier == 6);
            long dur = (rSlot == 3) ? 900L : ((rSlot == 6) ? 1100L : ((rSlot == 9) ? 1350L : (isGodGold10 ? 1700L : 1450L)));
            // Phase 1 (0..380ms): Hien anh ten skill + bung Vong Hon Hoan truoc; Phase 2 (tu 380ms): VFX Hon Ky bung no tren lop tren cung!
            SpawnSkillTitle(ownerId, tkId, rSlot, tx, ty);
            ZeusHonHoanVfx.TriggerRingExpandIfIdle(ownerId, rSlot, rTier, tx, ty);
            effects.Add(new ActiveVfx { ownerId = ownerId, tkId = tkId, tx = tx, ty = ty, ringSlot = rSlot, ringTier = rTier, startMs = now + 380L, durationMs = dur });
            castStartMs[ownerId] = now;
            if (tkId == 2107) shieldUntil[ownerId] = now + (isGodGold10 ? 6000L : 3500L);
            Char meHk = Char.myCharz();
            if (meHk != null && meHk.charID == ownerId) ZeusSfx.PlayHonHoanSkill(rSlot);
            if (effects.Count > 24) effects.RemoveAt(0);
        }"""

v16_banner_paint = """            // ===== V16 ANH TEN SKILL NOI BAT (CUT-IN TREN LOP TREN CUNG) =====
            for (int i = titleBanners.Count - 1; i >= 0; i--)
            {
                TitleBanner tb = titleBanners[i];
                long dt = now - tb.startMs;
                if (dt < 0L) continue;
                if (dt >= tb.durationMs) { titleBanners.RemoveAt(i); continue; }
                Image tImg = GetTitleTex(tb.tkId, tb.ringSlot);
                if (tImg == null) continue;

                double prog = (double)dt / (double)tb.durationMs;
                int baseW = (tb.ringSlot == 10) ? 264 : ((tb.ringSlot == 9) ? 238 : 206);
                int baseH = (int)(baseW * 184.0 / 560.0);

                double scale = 1.0;
                int slideX = 0;
                int driftY = 0;
                if (dt < 180L)
                {
                    double p = dt / 180.0;
                    double ease = 1.0 - (1.0 - p) * (1.0 - p);
                    scale = 1.36 - 0.36 * ease;
                    slideX = (int)((1.0 - ease) * -85.0);
                }
                else if (prog < 0.76)
                {
                    scale = 1.0 + 0.035 * System.Math.Sin(dt * 0.018);
                }
                else
                {
                    double outP = (prog - 0.76) / 0.24;
                    scale = System.Math.Max(0.25, 1.0 - outP * 0.45);
                    driftY = -(int)(outP * 24.0);
                }

                int dw = (int)(baseW * scale);
                int dh = (int)(baseH * scale);
                int cx = tb.tx + slideX;
                int cy = tb.ty - 96 + driftY;

                // Giu banner nam gon trong man hinh nhin thay cua nguoi choi
                int minX = GameScr.cmx + dw / 2 + 6;
                int maxX = GameScr.cmx + GameCanvas.w - dw / 2 - 6;
                if (maxX > minX)
                {
                    if (cx < minX) cx = minX;
                    if (cx > maxX) cx = maxX;
                }
                int minY = GameScr.cmy + dh / 2 + 26;
                int maxY = GameScr.cmy + GameCanvas.h - dh / 2 - 58;
                if (maxY > minY)
                {
                    if (cy < minY) cy = minY;
                    if (cy > maxY) cy = maxY;
                }

                // V16 Anime HD: giu nguyen net ve tay khong de vach chu nhat tho
                g.drawImageScale(tImg, cx - dw / 2, cy - dh / 2, dw, dh, 0);
            }
            // ===== END V16 ANH TEN SKILL =====
"""

for g in GAMES:
    root = os.path.join("Assets", "Scripts", g)
    if not os.path.isdir(root):
        continue

    # 4a. GameScr.cs: goi PaintWorldEffectsTop(g) NGAY SAU ZeusHonHoanVfx.PaintWorldVfx(g) de nam tren lop tren cung
    gs_p = os.path.join(root, "GameScr.cs")
    patch_file(
        gs_p,
        "ZeusHonHoanVfx.PaintWorldVfx(g);\n                ZeusHudTheme.PaintExtraSkillButtons(g);",
        "ZeusHonHoanVfx.PaintWorldVfx(g);\n                ZeusThanKhiVfx.PaintWorldEffectsTop(g);\n                ZeusHudTheme.PaintExtraSkillButtons(g);",
        "ZeusThanKhiVfx.PaintWorldEffectsTop(g)"
    )

    # 4b. ZeusHonHoanVfx.cs: them TriggerRingExpandIfIdle + goi SpawnSkillTitle khi tung skill HH khong deo Hon Ky
    hh_vfx_p = os.path.join(root, "ZeusHonHoanVfx.cs")
    patch_file(
        hh_vfx_p,
        "        public static void SpawnSkillVfx(int ownerId, int skillSlot, int tier, int tx, int ty)",
        """        public static void TriggerRingExpandIfIdle(int ownerId, int skillSlot, int tier, int tx, int ty)
        {
            long now = mSystem.currentTimeMillis();
            for (int i = activeBursts.Count - 1; i >= 0; i--)
            {
                if (activeBursts[i].ownerId == ownerId && now - activeBursts[i].startMs < 350L) return;
            }
            SpawnSkillVfx(ownerId, skillSlot, tier, tx, ty);
        }

        public static void SpawnSkillVfx(int ownerId, int skillSlot, int tier, int tx, int ty)""",
        "TriggerRingExpandIfIdle"
    )
    patch_file(
        hh_vfx_p,
        "            activeBursts.Add(b);",
        "            activeBursts.Add(b);\n            ZeusThanKhiVfx.SpawnSkillTitle(ownerId, 0, skillSlot, tx, ty);",
        "ZeusThanKhiVfx.SpawnSkillTitle("
    )

    # 4c. ZeusThanKhiVfx.cs: bo PaintWorldEffects khoi PaintCharAura, them TitleBanner + delay 380ms
    tk_vfx_p = os.path.join(root, "ZeusThanKhiVfx.cs")
    if os.path.isfile(tk_vfx_p):
        t = open(tk_vfx_p, "r", encoding="utf-8", errors="ignore").read()
        # Bo PaintWorldEffects khoi PaintCharAura (chuyen sang GameScr.cs tren lop tren cung!)
        t = t.replace("            if (c == Char.myCharz()) PaintWorldEffects(g, now);", "            // V16: PaintWorldEffectsTop duoc goi trong GameScr.cs sau HonHoanVfx de nam tren lop tren cung")
        # Bo qua effect dang cho delay 380ms (dt < 0)
        t = t.replace(
            "                long dt = now - e.startMs;\n                if (dt >= e.durationMs) { effects.RemoveAt(i); continue; }",
            "                long dt = now - e.startMs;\n                if (dt < 0L) continue;\n                if (dt >= e.durationMs) { effects.RemoveAt(i); continue; }"
        )
        open(tk_vfx_p, "w", encoding="utf-8").write(t)

    patch_file(
        tk_vfx_p,
        "        private static Image GetHonKyTex(string key)",
        v16_title_fields,
        "SpawnSkillTitle"
    )
    if os.path.isfile(tk_vfx_p):
        t = open(tk_vfx_p, "r", encoding="utf-8", errors="ignore").read()
        if "startMs = now + 380L" not in t:
            t_new, n = re.subn(
                r"        public static void SpawnSkillVfx\(int ownerId, int tkId, int tx, int ty, int ringSlot, int ringTier\).*?        \}",
                v16_spawn_vfx,
                t,
                count=1,
                flags=re.S
            )
            if n == 1:
                open(tk_vfx_p, "w", encoding="utf-8").write(t_new)
                print(f"[DA-VA-V16] {tk_vfx_p} (delay 380ms + cut-in banner)")
            else:
                print(f"[CANH-BAO] Khong the cap nhat SpawnSkillVfx V16 trong {tk_vfx_p}")
        else:
            print(f"[OK-DA-VA] {tk_vfx_p} (V16 delay 380ms)")

    patch_file(
        tk_vfx_p,
        "            // 1. Giai doan 1 (Tu luc / Trieu hoi)",
        v16_banner_paint + "\n            // 1. Giai doan 1 (Tu luc / Trieu hoi)",
        "V16 ANH TEN SKILL NOI BAT"
    )

print("Hoan tat cap nhat Client V16 (2-Phase Cut-In + 96 Anh Ten Skill + VFX Hon Ky lop tren cung) cho Game1, Game2, Game3!")

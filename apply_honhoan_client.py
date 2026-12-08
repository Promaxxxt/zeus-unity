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

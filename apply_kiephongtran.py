#!/usr/bin/env python3
import os
import shutil

MARKER = "KiepHongTranService"

def backup_and_read(path):
    if not os.path.exists(path):
        print(f"[SKIP] Missing: {path}")
        return None
    bak = path + ".kht_bak"
    if not os.path.exists(bak):
        shutil.copy2(path, bak)
    with open(path, "r", encoding="utf-8", errors="ignore") as f:
        return f.read()

def write_file(path, content):
    with open(path, "w", encoding="utf-8") as f:
        f.write(content)
    print(f"[OK] Patched: {path}")

def patch_const_npc():
    p = "src/main/java/nro/consts/ConstNpc.java"
    s = backup_and_read(p)
    if s is None or "MENU_KHT_CHOOSE_BRANCH" in s:
        return
    target = "        public static final int MENU_SUMMON_BOSS_THIEN_KIEP_DAI = 11118;"
    add = target + "\n        public static final int MENU_KHT_CHOOSE_BRANCH = 11201;\n        public static final int MENU_KHT_COOK_BANH = 11202;"
    assert target in s, "ConstNpc anchor not found"
    write_file(p, s.replace(target, add, 1))

def patch_zone():
    p = "src/main/java/nro/models/map/Zone.java"
    s = backup_and_read(p)
    if s is None or MARKER in s:
        return
    old = "    private void infoPlayer(Player plReceive, Player plInfo) {\n        Message msg;"
    new = (
        "    public void infoPlayer(Player plReceive, Player plInfo) {\n"
        "        if (plInfo instanceof nro.models.boss.KiepHongTranBoss\n"
        "                && !nro.services.KiepHongTranService.gI().canSeeHiddenBoss(plReceive)) {\n"
        "            return;\n"
        "        }\n"
        "        Message msg;"
    )
    assert old in s, "Zone infoPlayer anchor not found"
    write_file(p, s.replace(old, new, 1))

def patch_player():
    p = "src/main/java/nro/models/player/Player.java"
    s = backup_and_read(p)
    if s is None or MARKER in s:
        return
    target = "                nro.services.ThanKhiService.gI().onPlayerTick(this);"
    add = target + "\n                nro.services.KiepHongTranService.gI().onPlayerTick(this);"
    assert target in s, "Player.update anchor not found"
    write_file(p, s.replace(target, add, 1))

def patch_inventory_service():
    p = "src/main/java/nro/services/InventoryService.java"
    s = backup_and_read(p)
    if s is None or MARKER in s:
        return
    target = "            nro.services.ThanKhiService.gI().syncAuraToMap(player);"
    add = target + "\n            nro.services.KiepHongTranService.gI().refreshHiddenBossesInZone(player);"
    assert target in s, "InventoryService.sendItemBody anchor not found"
    write_file(p, s.replace(target, add, 1))

def patch_fishing_service():
    p = "src/main/java/nro/services/FishingService.java"
    s = backup_and_read(p)
    if s is None or MARKER in s:
        return
    target = "        InventoryService.gI().addItemBag(pl, fish, 1);"
    add = target + "\n        nro.services.KiepHongTranService.gI().onFishCaught(pl, fish.template.id);"
    assert target in s, "FishingService.addItemBag anchor not found"
    write_file(p, s.replace(target, add, 1))

def patch_reward_service():
    p = "src/main/java/nro/services/RewardService.java"
    s = backup_and_read(p)
    if s is None or MARKER in s:
        return
    target = "if (MapService.gI().isMapDeVuong(mapid)) {"
    hook = (
        "// Kiếp Hồng Trần (Nhánh B Thủy Tinh): Farm nguyên liệu Bánh Chưng tại Núi Khỉ Đỏ (#79)\n"
        "                if (mapid == 79 && nro.services.KiepHongTranService.gI().canDropBanhChungMat(player)) {\n"
        "                    if (Util.isTrue(50, 100)) {\n"
        "                        int[] mats = {ConstItem.LA_DONG_2023, ConstItem.THIT_HEO_2023, ConstItem.GAO_NEP, ConstItem.DO_XANH};\n"
        "                        int matId = mats[Util.nextInt(0, mats.length - 1)];\n"
        "                        ItemMap itemMap = new ItemMap(mob.zone, matId, 1, x, yEnd, player.id);\n"
        "                        itemMap.options.add(new ItemOption(74, 0));\n"
        "                        list.add(itemMap);\n"
        "                    }\n"
        "                }\n"
        "                "
    ) + target
    assert target in s, "RewardService mapid anchor not found"
    write_file(p, s.replace(target, hook, 1))

def patch_npc_manager():
    p = "src/main/java/nro/models/npc/NpcManager.java"
    s = backup_and_read(p)
    if s is None or MARKER in s:
        return
    old = (
        "                if (npc.tempId == ConstNpc.NOI_BANH && Manager.EVENT_SEVER != ConstEvent.SU_KIEN_TET) {\n"
        "                   continue;\n"
        "                }\n"
        "                if (npc.tempId == ConstNpc.NOI_BANH && Manager.EVENT_SEVER != ConstEvent.SU_KIEN_HAI_TAC) {\n"
        "                    continue;\n"
        "                }"
    )
    # Normalize CRLF if present
    s_norm = s.replace("\r\n", "\n")
    new = (
        "                if (npc.tempId == ConstNpc.NOI_BANH\n"
        "                        && !nro.services.KiepHongTranService.gI().isBranchThuyTinh(player)\n"
        "                        && Manager.EVENT_SEVER != ConstEvent.SU_KIEN_TET\n"
        "                        && Manager.EVENT_SEVER != ConstEvent.SU_KIEN_HAI_TAC) {\n"
        "                    continue;\n"
        "                }"
    )
    assert old in s_norm, "NpcManager NOI_BANH anchor not found"
    write_file(p, s_norm.replace(old, new, 1))

def patch_npc_factory():
    p = "src/main/java/nro/models/npc/NpcFactory.java"
    s = backup_and_read(p)
    if s is None or MARKER in s:
        return
    s_norm = s.replace("\r\n", "\n")

    # 1. Add case ConstNpc.HUNG_VUONG right before case ConstNpc.NOI_BANH:
    target_nb = "                case ConstNpc.NOI_BANH:"
    hung_vuong_case = (
        "                case ConstNpc.HUNG_VUONG:\n"
        "                    npc = new Npc(mapId, status, cx, cy, tempId, avartar) {\n"
        "                        @Override\n"
        "                        public void openBaseMenu(Player player) {\n"
        "                            if (canOpenNpc(player)) {\n"
        "                                nro.services.KiepHongTranService.gI().openHungVuongMenu(player, this);\n"
        "                            }\n"
        "                        }\n"
        "                        @Override\n"
        "                        public void confirmMenu(Player player, int select) {\n"
        "                            if (canOpenNpc(player)) {\n"
        "                                nro.services.KiepHongTranService.gI().confirmHungVuongMenu(player, this, select);\n"
        "                            }\n"
        "                        }\n"
        "                    };\n"
        "                    break;\n"
    ) + target_nb
    assert target_nb in s_norm, "NpcFactory NOI_BANH anchor not found"
    s_norm = s_norm.replace(target_nb, hung_vuong_case, 1)

    # 2. In NOI_BANH openBaseMenu, if isBranchThuyTinh(player), show KHT cooking menu cleanly
    old_nb_open = (
        "                        @Override\n"
        "                        public void openBaseMenu(Player player) {\n"
        "                            if (canOpenNpc(player)) {"
    )
    # Find the one right after case ConstNpc.NOI_BANH:
    idx_nb = s_norm.find("                case ConstNpc.NOI_BANH:")
    idx_open = s_norm.find(old_nb_open, idx_nb)
    assert idx_open != -1, "NpcFactory NOI_BANH openBaseMenu not found"
    new_nb_open = (
        "                        @Override\n"
        "                        public void openBaseMenu(Player player) {\n"
        "                            if (canOpenNpc(player)) {\n"
        "                                if (nro.services.KiepHongTranService.gI().isBranchThuyTinh(player)) {\n"
        "                                    nro.services.KiepHongTranService.KhtState st = nro.services.KiepHongTranService.gI().getState(player);\n"
        "                                    this.createOtherMenu(player, ConstNpc.MENU_KHT_COOK_BANH,\n"
        "                                            \"NỒI BÁNH CHƯNG — KIẾP HỒNG TRẦN\\n\"\n"
        "                                            + \"Mặc Cải trang Thủy Tinh (#422) để nấu Bánh Chưng!\\n\"\n"
        "                                            + \"Mỗi cái tốn 5 Thịt Heo, 5 Gạo Nếp, 5 Đỗ Xanh, 5 Lá Dong.\\n\"\n"
        "                                            + \"Tiến độ hiện tại: \" + st.banhChungCount + \"/100\",\n"
        "                                            \"Nấu 1 Bánh\", \"Nấu 10 Bánh\", \"Nấu Tối Đa\", \"Đóng\");\n"
        "                                    return;\n"
        "                                }"
    )
    s_norm = s_norm[:idx_open] + new_nb_open + s_norm[idx_open + len(old_nb_open):]

    # 3. In NOI_BANH confirmMenu, handle MENU_KHT_COOK_BANH
    old_nb_confirm = "                                switch (player.iDMark.getIndexMenu()) {"
    idx_conf = s_norm.find(old_nb_confirm, idx_nb)
    assert idx_conf != -1, "NpcFactory NOI_BANH confirmMenu not found"
    new_nb_confirm = (
        "                                if (player.iDMark.getIndexMenu() == ConstNpc.MENU_KHT_COOK_BANH) {\n"
        "                                    if (select == 0) nro.services.KiepHongTranService.gI().cookBanhChungKht(player, 1);\n"
        "                                    else if (select == 1) nro.services.KiepHongTranService.gI().cookBanhChungKht(player, 10);\n"
        "                                    else if (select == 2) nro.services.KiepHongTranService.gI().cookBanhChungKht(player, 100);\n"
        "                                    return;\n"
        "                                }\n"
    ) + old_nb_confirm
    s_norm = s_norm[:idx_conf] + new_nb_confirm + s_norm[idx_conf + len(old_nb_confirm):]

    write_file(p, s_norm)

def patch_boss_factory():
    p = "src/main/java/nro/models/boss/BossFactory.java"
    s = backup_and_read(p)
    if s is None or MARKER in s:
        return
    s_norm = s.replace("\r\n", "\n")
    target = "                if (Manager.EVENT_SEVER == ConstEvent.SU_KIEN_TET) {"
    hook = (
        "                nro.services.KiepHongTranService.gI().initWorld();\n"
        "                nro.models.boss.KiepHongTranBoss.initHiddenBosses();\n"
    ) + target
    assert target in s_norm, "BossFactory initBoss anchor not found"
    write_file(p, s_norm.replace(target, hook, 1))

def patch_use_item():
    p = "src/main/java/nro/services/func/UseItem.java"
    s = backup_and_read(p)
    if s is None or MARKER in s:
        return
    s_norm = s.replace("\r\n", "\n")
    target = "                switch (item.template.id) {\n                    case ConstItem.GOI_10_RADA_DO_NGOC:"
    hook = (
        "                if (nro.services.KiepHongTranService.gI().handleUseItem(pl, item)) {\n"
        "                    return;\n"
        "                }\n"
    ) + target
    assert target in s_norm, "UseItem switch anchor not found"
    write_file(p, s_norm.replace(target, hook, 1))

def main():
    patch_const_npc()
    patch_zone()
    patch_player()
    patch_inventory_service()
    patch_fishing_service()
    patch_reward_service()
    patch_npc_manager()
    patch_npc_factory()
    patch_boss_factory()
    patch_use_item()
    print("=== DONE apply_kiephongtran.py ===")

if __name__ == "__main__":
    main()

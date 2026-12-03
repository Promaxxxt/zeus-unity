package nro.services;

import java.sql.Connection;
import java.sql.PreparedStatement;
import java.sql.ResultSet;
import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import java.util.concurrent.ConcurrentHashMap;
import nro.consts.ConstItem;
import nro.consts.ConstNpc;
import nro.jdbc.DBService;
import nro.models.boss.Boss;
import nro.models.boss.BossManager;
import nro.models.boss.KiepHongTranBoss;
import nro.models.boss.event.EscortMiNuong;
import nro.models.item.Item;
import nro.models.item.ItemOption;
import nro.models.npc.Npc;
import nro.models.npc.NpcFactory;
import nro.models.player.Player;
import nro.server.Client;
import nro.server.Manager;
import nro.server.io.Message;
import nro.services.func.ChangeMapService;
import nro.utils.Log;
import nro.utils.Util;
import org.json.JSONArray;

/**
 * Quan ly chuoi nhiem vu "Kiep Hong Tran - Ken Re Vua Hung & Cuoi Mi Nuong"
 */
public class KiepHongTranService {

    public static final int CAI_TRANG_SON_TINH = 421;
    public static final int CAI_TRANG_THUY_TINH = 422;

    public static final int ITEM_NGA_VOI = 2108;
    public static final int ITEM_CUA_GA = 2109;
    public static final int ITEM_HONG_MAO = 2110;
    public static final int ITEM_TRAI_TIM = 2111;
    public static final int ITEM_THIEP_MOI = 2112;
    public static final int ITEM_LI_XI = 2113;
    public static final int ITEM_TIN_VAT_MI_NUONG = 2114;

    public static final int STAGE_NONE = 0;
    public static final int STAGE_1_CHALLENGE = 1;
    public static final int STAGE_2_BOSS_SINH_LE = 2;
    public static final int STAGE_3_ESCORT = 3;
    public static final int STAGE_4_WEDDING = 4;
    public static final int STAGE_5_COMPLETED = 5;

    public static final int BRANCH_NONE = 0;
    public static final int BRANCH_SON_TINH = 1;
    public static final int BRANCH_THUY_TINH = 2;

    public static final int TARGET_FISH_PER_TYPE = 10;
    public static final int TARGET_BANH_CHUNG = 100;
    public static final int TARGET_HEARTS = 10;
    public static final int TARGET_GUESTS = 10;

    public static final int COST_MAT_PER_BANH = 5; // 5 moi loai nguyen lieu / 1 Banh Chung KHT

    private static final String[] FISH_NAMES = {
        "Cá vàng", "Cá linh quang", "Cá vảy bạc", "Cá mộc kình", "Cá băng kình",
        "Cá hỏa kình", "Cá ám kình", "Cá lồng đèn", "Cá thác bạc", "Cá rồng"
    };

    private static final KiepHongTranService INSTANCE = new KiepHongTranService();

    public static KiepHongTranService gI() {
        return INSTANCE;
    }

    public static class KhtState {
        public long playerId;
        public int stage;
        public int branch;
        public int[] fishCounts = new int[10]; // 1867..1876
        public int banhChungCount;
        public int bossSinhLeMask;
        public int heartCount;
        public List<Long> weddingGuests = new ArrayList<>();
        public long completedAt;
        public int rewardClaimed;
    }

    public static class ActiveWedding {
        public long groomId;
        public String groomName;
        public int mapId;
        public int zoneId;
        public long createdAtMs;
    }

    private final Map<Long, KhtState> cache = new ConcurrentHashMap<>();
    private final Map<Long, EscortMiNuong> activeEscorts = new ConcurrentHashMap<>();
    // Key: zoneId tai Dao Kame (Map 5)
    private final Map<Integer, ActiveWedding> activeWeddingsByZone = new ConcurrentHashMap<>();
    private final Map<Long, ActiveWedding> activeWeddingsByGroom = new ConcurrentHashMap<>();
    private volatile boolean worldInitialized = false;

    public void initWorld() {
        if (worldInitialized) {
            return;
        }
        worldInitialized = true;
        try {
            nro.models.map.Map mapKame = MapService.gI().getMapById(5);
            if (mapKame != null) {
                boolean hasHungVuong = false;
                for (Npc n : mapKame.npcs) {
                    if (n.tempId == ConstNpc.HUNG_VUONG) {
                        hasHungVuong = true;
                        break;
                    }
                }
                if (!hasHungVuong) {
                    Npc hv = NpcFactory.createNPC(5, 1, 830, 408, ConstNpc.HUNG_VUONG, 484);
                    if (hv != null) {
                        mapKame.npcs.add(hv);
                    }
                }
            }
        } catch (Exception e) {
            Log.error(KiepHongTranService.class, e);
        }
    }

    // ==================== DATABASE (KHONG DUNG TRY-WITH-RESOURCES) ====================

    public KhtState getState(Player player) {
        if (player == null || !player.isPl()) {
            return null;
        }
        KhtState st = cache.get(player.id);
        if (st != null) {
            return st;
        }
        st = loadFromDb(player.id);
        cache.put(player.id, st);
        return st;
    }

    private KhtState loadFromDb(long playerId) {
        KhtState st = new KhtState();
        st.playerId = playerId;
        PreparedStatement ps = null;
        ResultSet rs = null;
        try {
            Connection con = DBService.gI().getConnectionForGame();
            ps = con.prepareStatement("SELECT * FROM zeus_kiep_hong_tran WHERE player_id = ?");
            ps.setLong(1, playerId);
            rs = ps.executeQuery();
            if (rs.next()) {
                st.stage = rs.getInt("stage");
                st.branch = rs.getInt("branch");
                st.banhChungCount = rs.getInt("banh_chung_count");
                st.bossSinhLeMask = rs.getInt("boss_sinhle_mask");
                st.heartCount = rs.getInt("heart_count");
                st.completedAt = rs.getLong("completed_at");
                st.rewardClaimed = rs.getInt("reward_claimed");

                String fishStr = rs.getString("fish_counts");
                if (fishStr != null && fishStr.startsWith("[")) {
                    JSONArray arr = new JSONArray(fishStr);
                    for (int i = 0; i < 10 && i < arr.length(); i++) {
                        st.fishCounts[i] = arr.getInt(i);
                    }
                }
                String guestStr = rs.getString("wedding_guests");
                if (guestStr != null && guestStr.startsWith("[")) {
                    JSONArray garr = new JSONArray(guestStr);
                    for (int i = 0; i < garr.length(); i++) {
                        st.weddingGuests.add(garr.getLong(i));
                    }
                }
            }
        } catch (Exception e) {
            Log.error(KiepHongTranService.class, e);
        } finally {
            try { if (rs != null) rs.close(); } catch (Exception ignored) {}
            try { if (ps != null) ps.close(); } catch (Exception ignored) {}
        }
        return st;
    }

    public void saveState(KhtState st) {
        if (st == null) {
            return;
        }
        PreparedStatement ps = null;
        try {
            JSONArray fishArr = new JSONArray();
            for (int c : st.fishCounts) {
                fishArr.put(c);
            }
            JSONArray guestArr = new JSONArray();
            for (Long gid : st.weddingGuests) {
                guestArr.put(gid);
            }
            Connection con = DBService.gI().getConnectionForGame();
            ps = con.prepareStatement(
                    "REPLACE INTO zeus_kiep_hong_tran "
                    + "(player_id, stage, branch, fish_counts, banh_chung_count, boss_sinhle_mask, heart_count, wedding_guests, completed_at, reward_claimed) "
                    + "VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?)");
            ps.setLong(1, st.playerId);
            ps.setInt(2, st.stage);
            ps.setInt(3, st.branch);
            ps.setString(4, fishArr.toString());
            ps.setInt(5, st.banhChungCount);
            ps.setInt(6, st.bossSinhLeMask);
            ps.setInt(7, st.heartCount);
            ps.setString(8, guestArr.toString());
            ps.setLong(9, st.completedAt);
            ps.setInt(10, st.rewardClaimed);
            ps.executeUpdate();
        } catch (Exception e) {
            Log.error(KiepHongTranService.class, e);
        } finally {
            try { if (ps != null) ps.close(); } catch (Exception ignored) {}
        }
    }

    // ==================== KIEM TRA CAI TRANG & DIEU KIEN ====================

    public int getEquippedCaiTrangId(Player player) {
        if (player == null || player.inventory == null || player.inventory.itemsBody == null
                || player.inventory.itemsBody.size() <= 5) {
            return -1;
        }
        Item ct = player.inventory.itemsBody.get(5);
        if (ct != null && ct.isNotNullItem() && ct.template != null) {
            return ct.template.id;
        }
        return -1;
    }

    public boolean isWearingSonTinh(Player player) {
        return getEquippedCaiTrangId(player) == CAI_TRANG_SON_TINH;
    }

    public boolean isWearingThuyTinh(Player player) {
        return getEquippedCaiTrangId(player) == CAI_TRANG_THUY_TINH;
    }

    public boolean canSeeHiddenBoss(Player player) {
        if (player == null || !player.isPl()) {
            return false;
        }
        int ct = getEquippedCaiTrangId(player);
        return ct == CAI_TRANG_SON_TINH || ct == CAI_TRANG_THUY_TINH;
    }

    public boolean isBranchThuyTinh(Player player) {
        KhtState st = getState(player);
        return st != null && st.stage == STAGE_1_CHALLENGE && st.branch == BRANCH_THUY_TINH;
    }

    public boolean canDropBanhChungMat(Player player) {
        return isBranchThuyTinh(player) && isWearingThuyTinh(player);
    }

    public void refreshHiddenBossesInZone(Player player) {
        if (player == null || !player.isPl() || player.zone == null) {
            return;
        }
        boolean canSee = canSeeHiddenBoss(player);
        List<Player> bosses = player.zone.getBosses();
        for (Player b : bosses) {
            if (b instanceof KiepHongTranBoss) {
                if (canSee) {
                    player.zone.infoPlayer(player, b);
                } else {
                    try {
                        Message msg = new Message(-6);
                        msg.writer().writeInt((int) b.id);
                        player.sendMessage(msg);
                        msg.cleanup();
                    } catch (Exception ignored) {
                    }
                }
            }
        }
    }

    // ==================== GIAI DOAN 1: CAU CA & NAU BANH ====================

    public void onFishCaught(Player player, int fishTemplateId) {
        if (player == null || !player.isPl() || player.zone == null) {
            return;
        }
        if (player.zone.map.mapId != 174) {
            return;
        }
        KhtState st = getState(player);
        if (st == null || st.stage != STAGE_1_CHALLENGE || st.branch != BRANCH_SON_TINH) {
            return;
        }
        if (!isWearingSonTinh(player)) {
            return;
        }
        int idx = fishTemplateId - 1867;
        if (idx < 0 || idx >= 10) {
            return;
        }
        if (st.fishCounts[idx] < TARGET_FISH_PER_TYPE) {
            st.fishCounts[idx]++;
            saveState(st);
            Service.getInstance().sendThongBao(player,
                    "[Kiếp Hồng Trần] Đã câu " + FISH_NAMES[idx] + ": "
                    + st.fishCounts[idx] + "/" + TARGET_FISH_PER_TYPE);
            if (isStage1Done(st)) {
                Service.getInstance().sendThongBao(player,
                        "Đã câu đủ 10 loại Cá Vạn Cân (100/100)! Hãy về Đảo Kamê (#5) gặp Vua Hùng (#52)!");
            }
        }
    }

    public boolean isStage1Done(KhtState st) {
        if (st.branch == BRANCH_SON_TINH) {
            for (int c : st.fishCounts) {
                if (c < TARGET_FISH_PER_TYPE) {
                    return false;
                }
            }
            return true;
        } else if (st.branch == BRANCH_THUY_TINH) {
            return st.banhChungCount >= TARGET_BANH_CHUNG;
        }
        return false;
    }

    public void cookBanhChungKht(Player player, int times) {
        KhtState st = getState(player);
        if (st == null || st.stage != STAGE_1_CHALLENGE || st.branch != BRANCH_THUY_TINH) {
            Service.getInstance().sendThongBao(player, "Bạn chưa nhận nhánh Thủy Tinh của Kiếp Hồng Trần!");
            return;
        }
        if (!isWearingThuyTinh(player)) {
            Service.getInstance().sendThongBao(player, "Bạn phải mặc Cải trang Thủy Tinh (#422) để nấu bánh!");
            return;
        }
        int remain = TARGET_BANH_CHUNG - st.banhChungCount;
        if (remain <= 0) {
            Service.getInstance().sendThongBao(player, "Bạn đã nấu đủ 100/100 Bánh Chưng! Hãy gặp Vua Hùng (#52).");
            return;
        }
        Item thit = InventoryService.gI().findItemBagByTemp(player, ConstItem.THIT_HEO_2023);
        Item gao = InventoryService.gI().findItemBagByTemp(player, ConstItem.GAO_NEP);
        Item doXanh = InventoryService.gI().findItemBagByTemp(player, ConstItem.DO_XANH);
        Item laDong = InventoryService.gI().findItemBagByTemp(player, ConstItem.LA_DONG_2023);

        int qThit = thit != null ? thit.quantity : 0;
        int qGao = gao != null ? gao.quantity : 0;
        int qDo = doXanh != null ? doXanh.quantity : 0;
        int qLa = laDong != null ? laDong.quantity : 0;

        int maxByMat = Math.min(Math.min(qThit, qGao), Math.min(qDo, qLa)) / COST_MAT_PER_BANH;
        int canCook = Math.min(remain, Math.min(times, maxByMat));
        if (canCook <= 0) {
            Service.getInstance().sendThongBao(player,
                    "Không đủ nguyên liệu! Cần mỗi loại " + COST_MAT_PER_BANH
                    + " (Thịt Heo, Gạo Nếp, Đỗ Xanh, Lá Dong) tại Núi Khỉ Đỏ (#79).");
            return;
        }
        int sub = canCook * COST_MAT_PER_BANH;
        InventoryService.gI().subQuantityItemsBag(player, thit, sub);
        InventoryService.gI().subQuantityItemsBag(player, gao, sub);
        InventoryService.gI().subQuantityItemsBag(player, doXanh, sub);
        InventoryService.gI().subQuantityItemsBag(player, laDong, sub);
        InventoryService.gI().sendItemBags(player);

        st.banhChungCount += canCook;
        saveState(st);
        Service.getInstance().sendThongBao(player,
                "[Kiếp Hồng Trần] Nấu thành công +" + canCook + " Bánh Chưng! Tiến độ: "
                + st.banhChungCount + "/" + TARGET_BANH_CHUNG);
        if (st.banhChungCount >= TARGET_BANH_CHUNG) {
            Service.getInstance().sendThongBao(player,
                    "Đã nấu đủ 100/100 Bánh Chưng! Hãy về Đảo Kamê (#5) gặp Vua Hùng (#52)!");
        }
    }

    // ==================== GIAI DOAN 3: HO TONG MI NUONG ====================

    public void onPlayerTick(Player player) {
        if (player == null || !player.isPl()) {
            return;
        }
        EscortMiNuong escort = activeEscorts.get(player.id);
        if (escort != null) {
            escort.tickEscort();
        }
    }

    public void clearEscortRef(Player player) {
        if (player != null) {
            activeEscorts.remove(player.id);
        }
    }

    public void startEscortTrip(Player player) {
        KhtState st = getState(player);
        if (st == null || st.stage != STAGE_3_ESCORT) {
            Service.getInstance().sendThongBao(player, "Bạn chưa mở khóa Giai đoạn 3 (Hộ tống Mị Nương)!");
            return;
        }
        if (st.heartCount >= TARGET_HEARTS) {
            Service.getInstance().sendThongBao(player, "Bạn đã đủ 10/10 Trái Tim! Hãy nói chuyện lại với Vua Hùng (#52).");
            return;
        }
        if (activeEscorts.containsKey(player.id) || player.getEscortedBoss() != null) {
            Service.getInstance().sendThongBao(player, "Bạn đang hộ tống Mị Nương rồi! Hãy đưa nàng qua 3 hành tinh rồi về Đảo Kamê.");
            return;
        }
        EscortMiNuong mn = new EscortMiNuong(player);
        activeEscorts.put(player.id, mn);
        Service.getInstance().sendThongBao(player,
                "Bắt đầu hộ tống Công Chúa Mị Nương! Hãy đưa nàng dạo qua Trái Đất -> Namek -> Xayda rồi quay về Đảo Kamê (#5) trong 10 phút.");
    }

    public void onEscortTripCompleted(Player player) {
        if (player == null) {
            return;
        }
        activeEscorts.remove(player.id);
        KhtState st = getState(player);
        if (st == null || st.stage != STAGE_3_ESCORT) {
            return;
        }
        if (st.heartCount < TARGET_HEARTS) {
            st.heartCount++;
            saveState(st);
        }
        Item heart = ItemService.gI().createNewItem((short) ITEM_TRAI_TIM, 1);
        heart.itemOptions.add(new ItemOption(30, 0));
        InventoryService.gI().addItemBag(player, heart, 0);
        InventoryService.gI().sendItemBags(player);

        Service.getInstance().sendThongBao(player,
                "Hộ tống thành công! Nhận +1 Trái Tim Mị Nương (" + st.heartCount + "/" + TARGET_HEARTS + ").");
        if (st.heartCount >= TARGET_HEARTS) {
            Service.getInstance().sendThongBao(player,
                    "Bạn đã thu thập đủ 10/10 Trái Tim! Hãy gặp Vua Hùng (#52) để Dựng Rạp Cưới!");
        }
    }

    // ==================== GIAI DOAN 4: DUNG RAP CUOI & MOI 10 KHACH ====================

    public void startWeddingCeremony(Player groom) {
        KhtState st = getState(groom);
        if (st == null || st.stage != STAGE_4_WEDDING) {
            return;
        }
        if (groom.zone == null || groom.zone.map.mapId != 5) {
            Service.getInstance().sendThongBao(groom, "Hãy đứng tại Đảo Kamê (#5) để dựng Rạp Cưới!");
            return;
        }
        ActiveWedding existing = activeWeddingsByGroom.get(groom.id);
        if (existing != null) {
            Service.getInstance().sendThongBao(groom,
                    "Rạp Cưới của bạn đang mở tại Đảo Kamê Khu " + existing.zoneId
                    + " (" + st.weddingGuests.size() + "/" + TARGET_GUESTS + " khách)!");
            return;
        }
        ActiveWedding w = new ActiveWedding();
        w.groomId = groom.id;
        w.groomName = groom.name;
        w.mapId = 5;
        w.zoneId = groom.zone.zoneId;
        w.createdAtMs = System.currentTimeMillis();

        activeWeddingsByGroom.put(groom.id, w);
        activeWeddingsByZone.put(w.zoneId, w);

        Item thiep = ItemService.gI().createNewItem((short) ITEM_THIEP_MOI, 1);
        thiep.itemOptions.add(new ItemOption(30, 0));
        InventoryService.gI().addItemBag(groom, thiep, 0);
        InventoryService.gI().sendItemBags(groom);

        Service.getInstance().sendThongBaoAllPlayer(
                "[KÉN RỂ VUA HÙNG] Chú rể " + groom.name + " đang dựng Rạp Cưới với Công Chúa Mị Nương tại Đảo Kamê (Khu "
                + w.zoneId + ")! Anh em mau tới chúc phúc nhận Lì Xì Đám Cưới!");
    }

    public ActiveWedding getWeddingInZone(int mapId, int zoneId) {
        if (mapId != 5) {
            return null;
        }
        return activeWeddingsByZone.get(zoneId);
    }

    public ActiveWedding getAnyActiveWedding() {
        for (ActiveWedding w : activeWeddingsByGroom.values()) {
            return w;
        }
        return null;
    }

    public void blessWedding(Player guest, ActiveWedding w) {
        if (guest == null || !guest.isPl() || w == null) {
            return;
        }
        if (guest.id == w.groomId) {
            Service.getInstance().sendThongBao(guest, "Bạn là chú rể, hãy mời 10 người chơi khác tới chúc phúc!");
            return;
        }
        KhtState groomState = cache.get(w.groomId);
        if (groomState == null) {
            groomState = loadFromDb(w.groomId);
            cache.put(w.groomId, groomState);
        }
        if (groomState.stage != STAGE_4_WEDDING) {
            Service.getInstance().sendThongBao(guest, "Hôn lễ của " + w.groomName + " đã kết thúc!");
            return;
        }
        if (groomState.weddingGuests.contains(guest.id)) {
            Service.getInstance().sendThongBao(guest, "Bạn đã chúc phúc đám cưới của " + w.groomName + " rồi!");
            return;
        }
        if (InventoryService.gI().getCountEmptyBag(guest) < 1) {
            Service.getInstance().sendThongBao(guest, "Hành trang cần ít nhất 1 ô trống để nhận Lì Xì Đám Cưới!");
            return;
        }
        groomState.weddingGuests.add(guest.id);
        saveState(groomState);

        Item lixi = ItemService.gI().createNewItem((short) ITEM_LI_XI, 1);
        InventoryService.gI().addItemBag(guest, lixi, 0);
        InventoryService.gI().sendItemBags(guest);

        Service.getInstance().sendThongBao(guest,
                "Bạn đã chúc phúc đám cưới của " + w.groomName + " và nhận 1 Lì Xì Đám Cưới!");

        Player groom = Client.gI().getPlayer(w.groomId);
        if (groom != null) {
            Service.getInstance().sendThongBao(groom,
                    "Khách quý " + guest.name + " vừa chúc phúc lễ cưới! ("
                    + groomState.weddingGuests.size() + "/" + TARGET_GUESTS + ")");
            if (groomState.weddingGuests.size() >= TARGET_GUESTS) {
                Service.getInstance().sendThongBao(groom,
                        "Đã đủ 10/10 khách chúc phúc! Hãy nói chuyện với Vua Hùng (#52) để hoàn thành Hôn Lễ và đón Mị Nương!");
            }
        }
    }

    public void completeWedding(Player groom) {
        KhtState st = getState(groom);
        if (st == null || st.stage != STAGE_4_WEDDING) {
            return;
        }
        if (st.weddingGuests.size() < TARGET_GUESTS) {
            Service.getInstance().sendThongBao(groom,
                    "Cần đủ " + TARGET_GUESTS + " khách tham dự chúc phúc! Hiện tại: "
                    + st.weddingGuests.size() + "/" + TARGET_GUESTS);
            return;
        }
        if (InventoryService.gI().getCountEmptyBag(groom) < 1) {
            Service.getInstance().sendThongBao(groom, "Hành trang cần ít nhất 1 ô trống để nhận Tín Vật Phu Thê Mị Nương!");
            return;
        }

        st.stage = STAGE_5_COMPLETED;
        st.completedAt = System.currentTimeMillis();
        saveState(st);

        ActiveWedding w = activeWeddingsByGroom.remove(groom.id);
        if (w != null) {
            activeWeddingsByZone.remove(w.zoneId);
        }

        grantMiNuongReward(groom, st);
    }

    /**
     * Hook nhan thuong cuoi: Tín Vật Phu Thê Mị Nương (#2114)
     * Khi ghép file source Dong Hanh / De Tu Mi Nuong, chi can gan goi khoi tao De Tu vao day!
     */
    public void grantMiNuongReward(Player groom, KhtState st) {
        Item tinVat = ItemService.gI().createNewItem((short) ITEM_TIN_VAT_MI_NUONG, 1);
        tinVat.itemOptions.add(new ItemOption(30, 0));
        InventoryService.gI().addItemBag(groom, tinVat, 0);
        InventoryService.gI().sendItemBags(groom);

        Service.getInstance().sendThongBaoAllPlayer(
                "[CHÚC MỪNG HÔN LỄ] Tân Lang " + groom.name + " đã vượt qua Kiếp Hồng Trần và chính thức thành thân cùng Công Chúa Mị Nương!");
        Service.getInstance().sendThongBao(groom,
                "Chúc mừng! Bạn đã nhận Tín Vật Phu Thê Mị Nương! Hôn lễ Kiếp Hồng Trần hoàn tất.");
    }

    // ==================== USE ITEM (THIEP MOI & LI XI) ====================

    public boolean handleUseItem(Player pl, Item item) {
        if (pl == null || item == null || item.template == null) {
            return false;
        }
        if (item.template.id == ITEM_THIEP_MOI) {
            ActiveWedding w = getAnyActiveWedding();
            if (w == null) {
                Service.getInstance().sendThongBao(pl, "Hiện chưa có Rạp Cưới nào đang diễn ra tại Đảo Kamê!");
            } else {
                ChangeMapService.gI().changeMap(pl, 5, w.zoneId, 810, 408);
                Service.getInstance().sendThongBao(pl,
                        "Đã dịch chuyển tới Rạp Cưới của " + w.groomName + " (Đảo Kamê Khu " + w.zoneId + ")!");
            }
            return true;
        }
        if (item.template.id == ITEM_LI_XI) {
            InventoryService.gI().subQuantityItemsBag(pl, item, 1);
            InventoryService.gI().sendItemBags(pl);
            int gold = Util.nextInt(50_000_000, 150_000_000);
            int ruby = Util.nextInt(10, 30);
            pl.inventory.gold += gold;
            pl.inventory.ruby += ruby;
            Service.getInstance().sendMoney(pl);
            Service.getInstance().sendThongBao(pl,
                    "Mở Lì Xì Đám Cưới nhận được " + Util.numberToMoney(gold) + " Vàng và " + ruby + " Hồng Ngọc!");
            return true;
        }
        return false;
    }

    // ==================== MENU NPC HUNG VUONG (#52) ====================

    public void openHungVuongMenu(Player player, Npc npc) {
        if (player == null || !player.isPl()) {
            return;
        }
        KhtState st = getState(player);
        ActiveWedding zoneWedding = player.zone != null ? getWeddingInZone(player.zone.map.mapId, player.zone.zoneId) : null;

        if (st.stage == STAGE_NONE) {
            String msg = "Ta là Hùng Vương!\n"
                    + "Chuỗi nhiệm vụ: KIẾP HỒNG TRẦN — KÉN RỂ VUA HÙNG\n"
                    + "Điều kiện mở khóa: Học Viện Bậc 10 (Hiện tại: Bậc " + player.bacTuTien + ")\n"
                    + "Hoàn thành 4 thử thách sẽ rước được Công Chúa Mị Nương!";
            if (zoneWedding != null && zoneWedding.groomId != player.id) {
                npc.createOtherMenu(player, ConstNpc.BASE_MENU, msg,
                        "Nhận Nhiệm Vụ", "Chúc Phúc\nĐám Cưới", "Đóng");
            } else {
                npc.createOtherMenu(player, ConstNpc.BASE_MENU, msg,
                        "Nhận Nhiệm Vụ", "Đóng");
            }
            return;
        }

        if (st.stage == STAGE_1_CHALLENGE) {
            StringBuilder sb = new StringBuilder();
            if (st.branch == BRANCH_SON_TINH) {
                sb.append("GIAI ĐOẠN 1 — NHÁNH SƠN TINH (Mặc Cải trang #421)\n")
                  .append("Địa điểm: Đảo Câu Cá (Map #174)\n")
                  .append("Tiến độ câu 10 loại Cá (10 con/loại):\n");
                for (int i = 0; i < 10; i++) {
                    sb.append("- ").append(FISH_NAMES[i]).append(": ").append(st.fishCounts[i]).append("/10");
                    if (i % 2 == 1) sb.append("\n"); else sb.append("  ");
                }
            } else {
                sb.append("GIAI ĐOẠN 1 — NHÁNH THỦY TINH (Mặc Cải trang #422)\n")
                  .append("Farm nguyên liệu tại Núi Khỉ Đỏ (#79) và nấu tại Nồi Bánh (#66)\n")
                  .append("Tiến độ Bánh Chưng: ").append(st.banhChungCount).append("/").append(TARGET_BANH_CHUNG);
            }
            if (zoneWedding != null && zoneWedding.groomId != player.id) {
                npc.createOtherMenu(player, ConstNpc.BASE_MENU, sb.toString(),
                        "Nộp Giai Đoạn 1", "Chúc Phúc\nĐám Cưới", "Đóng");
            } else {
                npc.createOtherMenu(player, ConstNpc.BASE_MENU, sb.toString(),
                        "Nộp Giai Đoạn 1", "Đóng");
            }
            return;
        }

        if (st.stage == STAGE_2_BOSS_SINH_LE) {
            boolean hasNga = InventoryService.gI().findItemBagByTemp(player, ITEM_NGA_VOI) != null;
            boolean hasGa = InventoryService.gI().findItemBagByTemp(player, ITEM_CUA_GA) != null;
            boolean hasNgua = InventoryService.gI().findItemBagByTemp(player, ITEM_HONG_MAO) != null;
            String msg = "GIAI ĐOẠN 2 — SĂN 3 BOSS ẨN SÍNH LỄ\n"
                    + "Hãy mặc Cải trang Sơn Tinh (#421) hoặc Thủy Tinh (#422) để nhìn thấy & đánh 3 Boss ẩn (tỷ lệ rơi 5%):\n"
                    + "- Ngà Voi Chín Ngà: " + (hasNga ? "Đã có" : "Chưa có") + "\n"
                    + "- Cựa Gà Chín Cựa: " + (hasGa ? "Đã có" : "Chưa có") + "\n"
                    + "- Hồng Mao Chín Nhánh: " + (hasNgua ? "Đã có" : "Chưa có");
            if (zoneWedding != null && zoneWedding.groomId != player.id) {
                npc.createOtherMenu(player, ConstNpc.BASE_MENU, msg,
                        "Nộp Bộ Sính Lễ", "Chúc Phúc\nĐám Cưới", "Đóng");
            } else {
                npc.createOtherMenu(player, ConstNpc.BASE_MENU, msg,
                        "Nộp Bộ Sính Lễ", "Đóng");
            }
            return;
        }

        if (st.stage == STAGE_3_ESCORT) {
            String msg = "GIAI ĐOẠN 3 — HỘ TỐNG MỊ NƯƠNG (#82)\n"
                    + "Đưa Mị Nương dạo qua 3 hành tinh (Trái Đất -> Namek -> Xayda) rồi quay về Đảo Kamê (#5).\n"
                    + "Tiến độ Trái Tim: " + st.heartCount + "/" + TARGET_HEARTS;
            String btn = st.heartCount >= TARGET_HEARTS ? "Mở Khóa\nDựng Rạp Cưới" : "Bắt Đầu\nHộ Tống";
            if (zoneWedding != null && zoneWedding.groomId != player.id) {
                npc.createOtherMenu(player, ConstNpc.BASE_MENU, msg,
                        btn, "Chúc Phúc\nĐám Cưới", "Đóng");
            } else {
                npc.createOtherMenu(player, ConstNpc.BASE_MENU, msg,
                        btn, "Đóng");
            }
            return;
        }

        if (st.stage == STAGE_4_WEDDING) {
            ActiveWedding myW = activeWeddingsByGroom.get(player.id);
            String msg = "GIAI ĐOẠN 4 — DỰNG RẠP CƯỚI & MỜI 10 KHÁCH\n"
                    + "Trạng thái Rạp Cưới: " + (myW != null ? ("Đang mở tại Khu " + myW.zoneId) : "Chưa dựng") + "\n"
                    + "Khách thật đã chúc phúc: " + st.weddingGuests.size() + "/" + TARGET_GUESTS;
            String btn = st.weddingGuests.size() >= TARGET_GUESTS ? "Hoàn Thành\nHôn Lễ" : "Dựng Rạp Cưới\n& Gửi Thiệp";
            if (zoneWedding != null && zoneWedding.groomId != player.id) {
                npc.createOtherMenu(player, ConstNpc.BASE_MENU, msg,
                        btn, "Chúc Phúc\nĐám Cưới", "Đóng");
            } else {
                npc.createOtherMenu(player, ConstNpc.BASE_MENU, msg,
                        btn, "Đóng");
            }
            return;
        }

        // STAGE 5: Da hoan thanh
        String msg = "Chúc mừng Tân Lang " + player.name + "!\n"
                + "Bạn đã hoàn thành trọn vẹn Kiếp Hồng Trần & Cưới Công Chúa Mị Nương!";
        if (zoneWedding != null && zoneWedding.groomId != player.id) {
            npc.createOtherMenu(player, ConstNpc.BASE_MENU, msg,
                    "Chúc Phúc\nĐám Cưới", "Đóng");
        } else {
            npc.createOtherMenu(player, ConstNpc.BASE_MENU, msg, "Đóng");
        }
    }

    public void confirmHungVuongMenu(Player player, Npc npc, int select) {
        if (player == null || !player.isPl()) {
            return;
        }
        KhtState st = getState(player);
        ActiveWedding zoneWedding = player.zone != null ? getWeddingInZone(player.zone.map.mapId, player.zone.zoneId) : null;
        boolean hasGuestOption = zoneWedding != null && zoneWedding.groomId != player.id;

        if (player.iDMark.getIndexMenu() == ConstNpc.MENU_KHT_CHOOSE_BRANCH) {
            if (select == 0) {
                st.stage = STAGE_1_CHALLENGE;
                st.branch = BRANCH_SON_TINH;
                saveState(st);
                Service.getInstance().sendThongBao(player,
                        "Đã nhận Nhánh Sơn Tinh! Hãy mặc Cải trang #421 và câu đủ 10 loại Cá (10 con/loại) tại Map #174.");
            } else if (select == 1) {
                st.stage = STAGE_1_CHALLENGE;
                st.branch = BRANCH_THUY_TINH;
                saveState(st);
                Service.getInstance().sendThongBao(player,
                        "Đã nhận Nhánh Thủy Tinh! Hãy mặc Cải trang #422, farm nguyên liệu tại Núi Khỉ Đỏ (#79) và nấu 100 Bánh Chưng tại Nồi Bánh (#66).");
            }
            return;
        }

        if (player.iDMark.getIndexMenu() != ConstNpc.BASE_MENU) {
            return;
        }

        if (st.stage == STAGE_5_COMPLETED) {
            if (hasGuestOption && select == 0) {
                blessWedding(player, zoneWedding);
            }
            return;
        }

        if (hasGuestOption && select == 1) {
            blessWedding(player, zoneWedding);
            return;
        }

        if (select != 0) {
            return;
        }

        switch (st.stage) {
            case STAGE_NONE:
                if (player.bacTuTien < 10) {
                    Service.getInstance().sendThongBao(player,
                            "Chưa đủ điều kiện! Cần đạt Học Viện Bậc 10 (hiện tại: Bậc " + player.bacTuTien + ").");
                    return;
                }
                npc.createOtherMenu(player, ConstNpc.MENU_KHT_CHOOSE_BRANCH,
                        "Hãy chọn 1 trong 2 nhánh thử thách Giai đoạn 1:\n"
                        + "- Nhánh Sơn Tinh (#421): Câu 10 loại Cá Vạn Cân x10 con tại Map #174\n"
                        + "- Nhánh Thủy Tinh (#422): Farm Núi Khỉ Đỏ (#79) & nấu 100 Bánh Chưng tại Nồi Bánh (#66)",
                        "Nhánh Sơn Tinh", "Nhánh Thủy Tinh", "Suy nghĩ thêm");
                break;

            case STAGE_1_CHALLENGE:
                if (!isStage1Done(st)) {
                    Service.getInstance().sendThongBao(player, "Bạn chưa hoàn thành đủ chỉ tiêu Giai đoạn 1!");
                    return;
                }
                st.stage = STAGE_2_BOSS_SINH_LE;
                saveState(st);
                Service.getInstance().sendThongBao(player,
                        "Hoàn thành Giai đoạn 1! Mở khóa Giai đoạn 2: Mặc Cải trang #421/#422 đi săn 3 Boss ẩn lấy Sính Lễ!");
                break;

            case STAGE_2_BOSS_SINH_LE:
                Item nga = InventoryService.gI().findItemBagByTemp(player, ITEM_NGA_VOI);
                Item ga = InventoryService.gI().findItemBagByTemp(player, ITEM_CUA_GA);
                Item ngua = InventoryService.gI().findItemBagByTemp(player, ITEM_HONG_MAO);
                if (nga == null || ga == null || ngua == null) {
                    Service.getInstance().sendThongBao(player,
                            "Chưa đủ bộ 3 Sính Lễ (Ngà Voi Chín Ngà, Cựa Gà Chín Cựa, Hồng Mao Chín Nhánh)!");
                    return;
                }
                InventoryService.gI().subQuantityItemsBag(player, nga, 1);
                InventoryService.gI().subQuantityItemsBag(player, ga, 1);
                InventoryService.gI().subQuantityItemsBag(player, ngua, 1);
                InventoryService.gI().sendItemBags(player);

                st.bossSinhLeMask = 7;
                st.stage = STAGE_3_ESCORT;
                saveState(st);
                Service.getInstance().sendThongBao(player,
                        "Nộp Sính Lễ thành công! Mở khóa Giai đoạn 3: Hộ tống Công Chúa Mị Nương qua 3 hành tinh (10 lần).");
                break;

            case STAGE_3_ESCORT:
                if (st.heartCount >= TARGET_HEARTS) {
                    st.stage = STAGE_4_WEDDING;
                    saveState(st);
                    Service.getInstance().sendThongBao(player,
                            "Đủ 10/10 Trái Tim! Mở khóa Giai đoạn 4: Dựng Rạp Cưới & Mời 10 khách tham dự!");
                } else {
                    startEscortTrip(player);
                }
                break;

            case STAGE_4_WEDDING:
                if (st.weddingGuests.size() >= TARGET_GUESTS) {
                    completeWedding(player);
                } else {
                    startWeddingCeremony(player);
                }
                break;
        }
    }
}

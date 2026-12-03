package nro.models.boss.event;

import nro.consts.ConstPlayer;
import nro.models.boss.Boss;
import nro.models.boss.BossData;
import nro.models.boss.BossManager;
import nro.models.player.Player;
import nro.services.KiepHongTranService;
import nro.services.MapService;
import nro.services.Service;
import nro.utils.Util;

/**
 * NPC Ho tong Mi Nuong (#82: head 841, body 842, leg 843)
 * Ho tong qua 3 hanh tinh: Trai Dat -> Namek -> Xayda -> quay ve Dao Kame (#5).
 * Chong bug chay nhanh qua mat NPC, kiem tra khoang cach, gioi han thoi gian, chet/doi khu/thoat game.
 */
public class EscortMiNuong extends EscortedBoss {

    public static final long TRIP_TIMEOUT_MS = 10 * 60 * 1000L; // 10 phut / chuyen
    private static final int WARN_DIST = 350;
    private static final int FAIL_DIST = 700;

    public final long startTimeMs;
    public boolean visitedEarth = false;
    public boolean visitedNamek = false;
    public boolean visitedXayda = false;
    private long lastWarnMs = 0;
    private boolean finished = false;

    public EscortMiNuong(Player owner) {
        super((byte) -99, makeData());
        // Go khoi BossManager de khong bi thong bao boss toan server va khong leak RAM
        BossManager.gI().removeBoss(this);
        this.id = -960000 - (int) (Math.abs(owner.id) % 90000);
        this.startTimeMs = System.currentTimeMillis();
        this.changeStatus(DO_NOTHING);
        setEscort(owner);
        if (owner.zone != null) {
            this.location.x = owner.location.x + Util.nextInt(-20, 20);
            this.location.y = owner.location.y;
            MapService.gI().goToMap(this, owner.zone);
            owner.zone.load_Me_To_Another(this);
        }
    }

    private static BossData makeData() {
        return new BossData(
                "Mị Nương (Hộ tống)",
                ConstPlayer.TRAI_DAT,
                Boss.DAME_NORMAL,
                Boss.HP_NORMAL,
                1,
                new double[][]{{1_000_000_000D}},
                new short[]{841, 842, 843},
                new short[]{5},
                new int[][]{},
                BossData._10_PHUT
        );
    }

    @Override
    protected boolean useSpecialSkill() {
        return false;
    }

    @Override
    public void joinMap() {
        // Quan ly hoan toan boi joinMapEscort()
    }

    @Override
    public double injured(Player plAtt, double damage, boolean piercing, boolean isMobAttack) {
        return 0; // Khong the bi giet
    }

    @Override
    public void rewards(Player pl) {
    }

    @Override
    public void idle() {
    }

    @Override
    public void checkPlayerDie(Player pl) {
    }

    @Override
    public void initTalk() {
    }

    @Override
    public void joinMapEscort() {
        if (this.escort == null || this.escort.zone == null || this.finished) {
            return;
        }
        int mid = this.escort.zone.map.mapId;
        if (MapService.gI().isMapVS(mid) || this.escort.zone.map.isMapOffline) {
            Service.getInstance().sendThongBao(this.escort,
                    "Mị Nương không thể vào khu vực đặc biệt! Chuyến hộ tống đã hủy.");
            stopEscorting();
            return;
        }
        super.joinMapEscort();
        checkPlanetProgress(mid);
    }

    public void tickEscort() {
        if (this.finished || this.escort == null) {
            return;
        }
        long now = System.currentTimeMillis();
        if (now - this.startTimeMs > TRIP_TIMEOUT_MS) {
            Service.getInstance().sendThongBao(this.escort,
                    "Hết thời gian 10 phút hộ tống Mị Nương! Hãy gặp Vua Hùng (#52) để nhận lại chuyến mới.");
            stopEscorting();
            return;
        }
        if (this.escort.isDie()) {
            Service.getInstance().sendThongBao(this.escort,
                    "Bạn đã tử nạn khi hộ tống Mị Nương! Chuyến hộ tống thất bại.");
            stopEscorting();
            return;
        }
        if (this.zone == null || this.escort.zone == null || !this.zone.equals(this.escort.zone)) {
            Service.getInstance().sendThongBao(this.escort,
                    "Bạn đã lạc mất Mị Nương do đổi khu/map quá nhanh!");
            stopEscorting();
            return;
        }

        int dist = Util.getDistance(this, this.escort);
        if (dist > FAIL_DIST) {
            Service.getInstance().sendThongBao(this.escort,
                    "Bạn chạy quá xa khiến Mị Nương bị lạc! Chuyến hộ tống thất bại.");
            stopEscorting();
            return;
        }
        if (dist > WARN_DIST && now - lastWarnMs > 3000) {
            lastWarnMs = now;
            Service.getInstance().chat(this, "Chàng đi chậm thôi, thiếp theo không kịp!");
            Service.getInstance().sendThongBao(this.escort,
                    "Mị Nương đang tụt lại phía sau! Hãy đi chậm lại chờ nàng.");
        }

        // Di chuyen theo nguoi choi
        move();
        checkPlanetProgress(this.escort.zone.map.mapId);
    }

    private void checkPlanetProgress(int mapId) {
        if (this.escort == null || this.finished) {
            return;
        }
        boolean changed = false;
        // Trai Dat (ngoai tru Dao Kame #5 la diem xuat phat/ve dich)
        if (!visitedEarth && (mapId == 0 || mapId == 1 || mapId == 2 || mapId == 3 || mapId == 4 || mapId == 6 || mapId == 29 || mapId == 30)) {
            visitedEarth = true;
            changed = true;
            Service.getInstance().sendThongBao(this.escort,
                    "Mị Nương đã dạo qua Trái Đất! (" + getProgressText() + ")");
        }
        // Namek
        if (!visitedNamek && ((mapId >= 7 && mapId <= 13) || (mapId >= 31 && mapId <= 34))) {
            visitedNamek = true;
            changed = true;
            Service.getInstance().sendThongBao(this.escort,
                    "Mị Nương đã dạo qua hành tinh Namek! (" + getProgressText() + ")");
        }
        // Xayda
        if (!visitedXayda && ((mapId >= 14 && mapId <= 20) || (mapId >= 35 && mapId <= 38))) {
            visitedXayda = true;
            changed = true;
            Service.getInstance().sendThongBao(this.escort,
                    "Mị Nương đã dạo qua hành tinh Xayda! (" + getProgressText() + ")");
        }
        if (changed && visitedEarth && visitedNamek && visitedXayda) {
            Service.getInstance().sendThongBao(this.escort,
                    "Đã dạo đủ 3 hành tinh! Hãy đưa Mị Nương quay về Đảo Kamê (#5) gặp Vua Hùng để nhận Trái Tim!");
        }
        // Ve Dao Kame (#5) khi da du 3 hanh tinh -> Hoan thanh luot ho tong
        if (visitedEarth && visitedNamek && visitedXayda && mapId == 5) {
            Player owner = this.escort;
            stopEscorting();
            KiepHongTranService.gI().onEscortTripCompleted(owner);
        }
    }

    public String getProgressText() {
        return (visitedEarth ? "[TĐ:✓] " : "[TĐ:✗] ")
                + (visitedNamek ? "[NM:✓] " : "[NM:✗] ")
                + (visitedXayda ? "[XD:✓]" : "[XD:✗]");
    }

    @Override
    public void stopEscorting() {
        if (this.finished && this.escort == null) {
            return;
        }
        this.finished = true;
        Player owner = this.escort;
        this.escort = null;
        if (owner != null) {
            owner.setEscortedBoss(null);
            KiepHongTranService.gI().clearEscortRef(owner);
        }
        this.changeStatus(DO_NOTHING);
        if (this.zone != null) {
            MapService.gI().exitMap(this);
        }
        BossManager.gI().removeBoss(this);
    }
}

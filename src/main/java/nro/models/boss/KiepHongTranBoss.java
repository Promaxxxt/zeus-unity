package nro.models.boss;

import java.util.ArrayList;
import java.util.List;
import nro.consts.ConstPlayer;
import nro.models.item.ItemOption;
import nro.models.map.ItemMap;
import nro.models.player.Player;
import nro.models.skill.Skill;
import nro.services.KiepHongTranService;
import nro.services.Service;
import nro.utils.Util;

/**
 * 3 Boss an Sinh Le Vua Hung (Voi Chin Nga, Ga Chin Cua, Ngua Chin Hong Mao)
 * Chi hien thi / tuong tac / tan cong / roi sinh le 5% cho nguoi choi dang mac
 * Cai trang Son Tinh (#421) hoac Thuy Tinh (#422).
 */
public class KiepHongTranBoss extends Boss {

    public static final int BOSS_VOI_CHIN_NGA = -951;
    public static final int BOSS_GA_CHIN_CUA = -952;
    public static final int BOSS_NGUA_CHIN_HONG_MAO = -953;

    private final int dropItemId;

    public KiepHongTranBoss(int id, int dropItemId, BossData data) {
        super(id, data);
        this.dropItemId = dropItemId;
    }

    private static final short[] SPAWN_MAPS = new short[]{
        3, 4, 6, 10, 11, 12, 17, 18, 27, 28, 29, 30, 31, 32, 33, 34, 35, 36, 37, 79
    };

    public static BossData makeData(String name, short h, short b, short l) {
        return new BossData(
                name,
                ConstPlayer.XAYDA,
                Boss.DAME_NORMAL,
                Boss.HP_NORMAL,
                150000,
                new double[][]{{50_000_000_000D}},
                new short[]{h, b, l},
                SPAWN_MAPS,
                new int[][]{
                    {Skill.DRAGON, 7, 500},
                    {Skill.GALICK, 7, 500},
                    {Skill.DEMON, 7, 500},
                    {Skill.KAMEJOKO, 7, 1500},
                    {Skill.ANTOMIC, 7, 1500},
                    {Skill.MASENKO, 7, 1500}
                },
                BossData._10_PHUT
        );
    }

    public static void initHiddenBosses() {
        new KiepHongTranBoss(BOSS_VOI_CHIN_NGA, KiepHongTranService.ITEM_NGA_VOI,
                makeData("Voi Chín Ngà [Ẩn]", (short) 1333, (short) 1334, (short) 1335));
        new KiepHongTranBoss(BOSS_GA_CHIN_CUA, KiepHongTranService.ITEM_CUA_GA,
                makeData("Gà Chín Cựa [Ẩn]", (short) 1339, (short) 1340, (short) 1341));
        new KiepHongTranBoss(BOSS_NGUA_CHIN_HONG_MAO, KiepHongTranService.ITEM_HONG_MAO,
                makeData("Ngựa Chín Hồng Mao [Ẩn]", (short) 1336, (short) 1337, (short) 1338));
    }

    @Override
    protected boolean useSpecialSkill() {
        return false;
    }

    @Override
    public Player getPlayerAttack() throws Exception {
        if (this.zone == null) {
            return null;
        }
        List<Player> validTargets = new ArrayList<>();
        for (Player p : this.zone.getPlayers()) {
            if (p != null && p.isPl() && !p.isDie() && !p.isMiniPet
                    && (p.effectSkin == null || !p.effectSkin.isVoHinh)
                    && KiepHongTranService.gI().canSeeHiddenBoss(p)) {
                validTargets.add(p);
            }
        }
        if (validTargets.isEmpty()) {
            this.plAttack = null;
            return null;
        }
        if (this.plAttack != null && validTargets.contains(this.plAttack)) {
            return this.plAttack;
        }
        this.plAttack = validTargets.get(Util.nextInt(0, validTargets.size() - 1));
        return this.plAttack;
    }

    @Override
    public void initTalk() {
        this.textTalkMidle = new String[]{
            "Chỉ bậc hiền tài mặc cải trang Sơn Tinh hoặc Thủy Tinh mới thấy được ta!",
            "Muốn cưới Công Chúa Mị Nương, hãy vượt qua thử thách Sính Lễ!"
        };
    }

    @Override
    public double injured(Player plAtt, double damage, boolean piercing, boolean isMobAttack) {
        if (this.isDie()) {
            return 0;
        }
        if (plAtt != null && plAtt.isPl() && !KiepHongTranService.gI().canSeeHiddenBoss(plAtt)) {
            return 0;
        }
        return super.injured(plAtt, damage, piercing, isMobAttack);
    }

    @Override
    public void rewards(Player pl) {
        if (pl == null || !pl.isPl() || this.zone == null) {
            return;
        }
        if (!KiepHongTranService.gI().canSeeHiddenBoss(pl)) {
            return;
        }
        // Ty le roi vat pham sinh le: 5%
        if (Util.isTrue(5, 100)) {
            ItemMap itemMap = new ItemMap(this.zone, this.dropItemId, 1,
                    this.location.x, this.zone.map.yPhysicInTop(this.location.x, this.location.y - 24), pl.id);
            itemMap.options.add(new ItemOption(30, 0));
            Service.getInstance().dropItemMap(this.zone, itemMap);
            Service.getInstance().sendThongBao(pl,
                    "Chúc mừng! Bạn đã đánh rơi Sính Lễ quý hiếm từ " + this.name + "!");
        }
    }

    @Override
    public void idle() {
    }

    @Override
    public void checkPlayerDie(Player pl) {
    }
}

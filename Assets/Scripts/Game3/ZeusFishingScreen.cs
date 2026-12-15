using System;
using System.Collections.Generic;

namespace Game3
{
    public class ZeusFishingScr : mScreen
    {
        public class RodInfo
        {
            public int id;
            public string name;
            public short icon;
            public int durability;
            public int maxDurability;
            public int antiBreak;
            public int maxAntiBreak;
            public int baitNeed;
        }

        public class TopEntry
        {
            public string name;
            public long value;
        }

        private class FxParticle
        {
            public bool active;
            public float x, y, vx, vy;
            public int life, maxLife;
            public int color;
            public int size;
        }

        private static ZeusFishingScr _instance;
        public static ZeusFishingScr gI()
        {
            if (_instance == null) _instance = new ZeusFishingScr();
            return _instance;
        }

        // Assets
        private static Image bgCauCa, imgBobber, imgChest, imgKiBeam, imgLightning, imgKiAura;
        private static Image imgBtnCast, imgBtnPull, imgBtnAuto, imgBtnAutoOn;
        private static Image imgBtnKi, imgBtnTop, imgBtnUpg, imgBtnBaitThan, imgBtnBaitMa, imgBtnSwitch, imgBadgeCombo;
        private static Image[] imgRod = new Image[4];
        private static Image[] imgSplash = new Image[2];
        private static Image[,] imgFishAnim = new Image[4, 2];
        private static bool assetsLoaded;

        // Exact rod tip offsets (x1 logical pixels) for rod_0..3 (84x76)
        private static readonly int[] ROD_TIP_X = new int[] { 26, 11, 9, 7 };
        private static readonly int[] ROD_TIP_Y = new int[] { 8, 17, 32, 44 };

        private static void LoadAssets()
        {
            if (assetsLoaded) return;
            assetsLoaded = true;
            ZeusUI.Load();
            bgCauCa = GameCanvas.loadImage("/ZeusUI/cauca_bg.png");
            imgBobber = GameCanvas.loadImage("/ZeusUI/fish_bobber.png");
            imgChest = GameCanvas.loadImage("/ZeusUI/chest_abyss.png");
            imgKiBeam = GameCanvas.loadImage("/ZeusUI/ki_lightning.png");
            imgLightning = GameCanvas.loadImage("/ZeusUI/fx_lightning.png");
            imgKiAura = GameCanvas.loadImage("/ZeusUI/fx_ki_aura.png");
            imgBtnCast = GameCanvas.loadImage("/ZeusUI/btn_fish_cast.png");
            imgBtnPull = GameCanvas.loadImage("/ZeusUI/btn_fish_pull.png");
            imgBtnAuto = GameCanvas.loadImage("/ZeusUI/btn_fish_auto.png");
            imgBtnAutoOn = GameCanvas.loadImage("/ZeusUI/btn_fish_auto_on.png");
            imgBtnKi = GameCanvas.loadImage("/ZeusUI/btn_ki_burst.png");
            imgBtnTop = GameCanvas.loadImage("/ZeusUI/btn_top.png");
            imgBtnUpg = GameCanvas.loadImage("/ZeusUI/btn_upgrade.png");
            imgBtnBaitThan = GameCanvas.loadImage("/ZeusUI/btn_bait_than.png");
            imgBtnBaitMa = GameCanvas.loadImage("/ZeusUI/btn_bait_ma.png");
            imgBtnSwitch = GameCanvas.loadImage("/ZeusUI/btn_switch_rod.png");
            imgBadgeCombo = GameCanvas.loadImage("/ZeusUI/badge_combo.png");
            for (int i = 0; i < 4; i++)
            {
                imgRod[i] = GameCanvas.loadImage("/ZeusUI/rod_" + i + ".png");
                imgFishAnim[i, 0] = GameCanvas.loadImage("/ZeusUI/fish_t" + i + "_f0.png");
                imgFishAnim[i, 1] = GameCanvas.loadImage("/ZeusUI/fish_t" + i + "_f1.png");
            }
            imgSplash[0] = GameCanvas.loadImage("/ZeusUI/fx_splash_0.png");
            imgSplash[1] = GameCanvas.loadImage("/ZeusUI/fx_splash_1.png");
        }

        // Modes (Tabs)
        private const int MODE_FISH = 0;
        private const int MODE_UPGRADE = 1;
        private const int MODE_TOP = 2;
        private int viewMode = MODE_FISH;

        // Fishing States
        private const int ST_IDLE = 0;
        private const int ST_CASTING = 1;
        private const int ST_WAITING = 2;
        private const int ST_BITE = 3;
        private const int ST_REELING = 4;
        private const int ST_LANDING = 5;
        private const int ST_RESULT = 6;

        private int state = ST_IDLE;
        private bool autoMode = false;

        // Synced Server State
        private bool inFishingMap;
        private List<RodInfo> rods = new List<RodInfo>();
        private int selRodIdx = 0;
        private int selectedBaitId = 1932; // 1932=Moi Than, 1933=Moi Ma
        private int baitThanCount;
        private int baitMaCount;
        private int xuVangCount;
        private int nlZeusCount;
        private int comboStreak;
        private long tongCanNang;
        private int soLanCaRong;
        private int maxFishWeight;
        private string statusBanner = "Sẵn sàng! Bấm THẢ CẦN để chiến!";

        // Top Leaderboard state
        private int topTab = 0;
        private List<TopEntry> topList = new List<TopEntry>();

        // Mini-game & Animation state
        private long castStartMs, awaitingCastUntil;
        private int reelSeed, reelRandom;
        private bool wantBurst, reelAuto;
        private readonly System.Collections.Generic.List<sbyte> trace17 = new System.Collections.Generic.List<sbyte>();
        private int next17(int count)
        {
            reelRandom = unchecked(reelRandom * 1664525 + 1013904223);
            return (int)(((uint)reelRandom >> 1) % (uint)count);
        }
        private long stateStartMs;
        private int biteDelayMs = 2400;
        private int curFishTier = 0;
        private int curDifficulty = 1;

        private float barPos = 40f;
        private float barVel = 0f;
        private float barWidth = 30f;
        private float fishPos = 55f;
        private float fishTarget = 65f;
        private float fishSpeed = 1.2f;
        private float progress = 25f;
        private float visualRisePct = 0f;  // Smoothly tracks progress% (0..100) for rising fish
        private float tension = 0f;
        private float kiCharge = 0f;
        private int stunFrames = 0;
        private int kiVfxFrames = 0;
        private int lightningFrames = 0;
        private int splashFrames = 0;
        private int shakeFrames = 0;
        private bool usedKiBurst = false;
        private bool isHoldingNow = false;
        private int totalReelFrames = 0;
        private int inZoneFrames = 0;
        private bool fishThrashing = false;
        private int thrashTimer = 0;
        private int tickCount = 0;
        private bool sentFinish = false;
        private bool hasPendingResult = false;
        private Random rng = new Random();

        // Particle pool (water droplets, Ki sparks, lightning embers)
        private FxParticle[] particles = new FxParticle[28];

        // Result state
        private int resCode;
        private string resMessage = "";
        private int resFishId;
        private string resFishName = "";
        private short resFishIcon = -1;
        private int resFishTier;
        private int resWeight;
        private int resBonusPct;
        private int resMutationTiers;
        private bool resNewRecord;
        private bool resGotChest;
        private string resChestText = "";

        public ZeusFishingScr()
        {
            for (int i = 0; i < particles.Length; i++) particles[i] = new FxParticle();
        }

        private RodInfo CurRod()
        {
            if (rods.Count == 0) return null;
            if (selRodIdx < 0 || selRodIdx >= rods.Count) selRodIdx = 0;
            return rods[selRodIdx];
        }

        private void spawnBurst(float x, float y, int count, int color1, int color2, float spreadX, float upVel)
        {
            int spawned = 0;
            for (int i = 0; i < particles.Length && spawned < count; i++)
            {
                if (!particles[i].active)
                {
                    FxParticle p = particles[i];
                    p.active = true;
                    p.x = x + rng.Next(-6, 7);
                    p.y = y + rng.Next(-4, 5);
                    p.vx = (float)((rng.NextDouble() * 2.0 - 1.0) * spreadX);
                    p.vy = (float)(-upVel * (0.5 + rng.NextDouble() * 0.7));
                    p.maxLife = rng.Next(14, 28);
                    p.life = p.maxLife;
                    p.color = (spawned % 2 == 0) ? color1 : color2;
                    p.size = rng.Next(2, 4);
                    spawned++;
                }
            }
        }

        private void updateParticles()
        {
            for (int i = 0; i < particles.Length; i++)
            {
                FxParticle p = particles[i];
                if (!p.active) continue;
                p.x += p.vx;
                p.y += p.vy;
                p.vy += 0.22f; // gravity
                p.life--;
                if (p.life <= 0) p.active = false;
            }
        }

        public static void open()
        {
            LoadAssets();
            gI().viewMode = MODE_FISH;
            sendSimple(0);
            gI().switchToMe();
        }

        private static void sendSimple(sbyte sub)
        {
            Message m = null;
            try
            {
                m = new Message((sbyte)115);
                m.writer().writeByte(sub);
                Session_ME.gI().sendMessage(m);
            }
            catch (Exception) { }
            finally { if (m != null) m.cleanup(); }
        }

        private static void sendCast(short rodTempId, short baitTempId)
        {
            Message m = null;
            try
            {
                m = new Message((sbyte)115);
                m.writer().writeByte(6);
                m.writer().writeShort(rodTempId);
                m.writer().writeShort(baitTempId);
                Session_ME.gI().sendMessage(m);
            }
            catch (Exception) { }
            finally { if (m != null) m.cleanup(); }
        }

        private void sendFinish(sbyte outcome, short elapsedMs, bool usedKi)
        {
            Message m = null;
            try
            {
                m = new Message((sbyte)115);
                m.writer().writeByte(2);
                m.writer().writeByte(outcome);
                m.writer().writeShort(elapsedMs);
                m.writer().writeByte((sbyte)(usedKi ? 1 : 0));
                m.writer().writeInt(reelSeed);
                m.writer().writeShort((short)trace17.Count);
                foreach (sbyte input in trace17) m.writer().writeByte(input);
                m.writer().writeByte((sbyte)(reelAuto ? 1 : 0));
                Session_ME.gI().sendMessage(m);
            }
            catch (Exception) { }
            finally { if (m != null) m.cleanup(); }
        }

        private static void sendUpgrade(short rodTempId, sbyte upgType)
        {
            Message m = null;
            try
            {
                m = new Message((sbyte)115);
                m.writer().writeByte(4);
                m.writer().writeShort(rodTempId);
                m.writer().writeByte(upgType);
                Session_ME.gI().sendMessage(m);
            }
            catch (Exception) { }
            finally { if (m != null) m.cleanup(); }
        }

        private static void sendReqTop(sbyte boardType)
        {
            Message m = null;
            try
            {
                m = new Message((sbyte)115);
                m.writer().writeByte(5);
                m.writer().writeByte(boardType);
                Session_ME.gI().sendMessage(m);
            }
            catch (Exception) { }
            finally { if (m != null) m.cleanup(); }
        }

        public static void handleMessage(Message msg)
        {
            try
            {
                LoadAssets();
                ZeusFishingScr s = gI();
                sbyte sub = msg.reader().readByte();
                if (sub == 0)
                {
                    s.inFishingMap = msg.reader().readBoolean();
                    int rodCount = msg.reader().readByte();
                    int srvSelIdx = msg.reader().readByte();
                    s.rods.Clear();
                    for (int i = 0; i < rodCount; i++)
                    {
                        RodInfo r = new RodInfo();
                        r.id = msg.reader().readShort();
                        r.name = msg.reader().readUTF();
                        r.icon = msg.reader().readShort();
                        r.durability = msg.reader().readInt();
                        r.maxDurability = msg.reader().readInt();
                        r.antiBreak = msg.reader().readInt();
                        r.maxAntiBreak = msg.reader().readInt();
                        r.baitNeed = msg.reader().readInt();
                        s.rods.Add(r);
                    }
                    if (s.rods.Count > 0)
                        s.selRodIdx = System.Math.Max(0, System.Math.Min(s.rods.Count - 1, srvSelIdx));
                    s.baitThanCount = msg.reader().readInt();
                    s.baitMaCount = msg.reader().readInt();
                    s.xuVangCount = msg.reader().readInt();
                    s.nlZeusCount = msg.reader().readInt();
                    s.comboStreak = msg.reader().readByte();
                    s.tongCanNang = msg.reader().readLong();
                    s.soLanCaRong = msg.reader().readInt();
                    s.maxFishWeight = msg.reader().readInt();
                    s.statusBanner = msg.reader().readUTF();
                    if (GameCanvas.currentScreen != s)
                    {
                        s.state = ST_IDLE;
                        s.viewMode = MODE_FISH;
                        s.switchToMe();
                    }
                }
                else if (sub == 1)
                {
                    s.awaitingCastUntil = 0;
                    sbyte ok = msg.reader().readByte();
                    if (ok == 0)
                    {
                        s.statusBanner = msg.reader().readUTF();
                        s.state = ST_IDLE;
                        s.autoMode = false;
                    }
                    else
                    {
                        s.biteDelayMs = msg.reader().readShort();
                        s.curFishTier = msg.reader().readByte();
                        s.curDifficulty = msg.reader().readByte();
                        s.selectedBaitId = msg.reader().readShort();
                        s.baitThanCount = msg.reader().readInt();
                        s.baitMaCount = msg.reader().readInt();
                        s.reelRandom = s.reelSeed = msg.reader().readInt();
                        s.trace17.Clear(); s.wantBurst = false; s.reelAuto = s.autoMode;
                        s.castStartMs = mSystem.currentTimeMillis();
                        s.stateStartMs = s.castStartMs;
                        s.sentFinish = false;
                        s.hasPendingResult = false;
                        s.visualRisePct = 0f;
                        s.viewMode = MODE_FISH;
                        s.state = ST_CASTING;
                        s.statusBanner = "Vung cần thả phao xuống vực biển!";
                    }
                }
                else if (sub == 2)
                {
                    s.resCode = msg.reader().readByte();
                    s.resMessage = msg.reader().readUTF();
                    s.resFishId = msg.reader().readShort();
                    s.resFishName = msg.reader().readUTF();
                    s.resFishIcon = msg.reader().readShort();
                    s.resFishTier = msg.reader().readByte();
                    s.resWeight = msg.reader().readInt();
                    s.resBonusPct = msg.reader().readByte();
                    s.resMutationTiers = msg.reader().readByte();
                    s.resNewRecord = msg.reader().readBoolean();
                    s.resGotChest = msg.reader().readBoolean();
                    s.resChestText = msg.reader().readUTF();
                    s.comboStreak = msg.reader().readByte();
                    int newDur = msg.reader().readInt();
                    int newAnti = msg.reader().readInt();
                    RodInfo cr = s.CurRod();
                    if (cr != null) { cr.durability = newDur; cr.antiBreak = newAnti; }
                    s.baitThanCount = msg.reader().readInt();
                    s.baitMaCount = msg.reader().readInt();
                    s.xuVangCount = msg.reader().readInt();
                    s.nlZeusCount = msg.reader().readInt();
                    s.tongCanNang = msg.reader().readLong();
                    s.soLanCaRong = msg.reader().readInt();
                    s.maxFishWeight = msg.reader().readInt();
                    s.hasPendingResult = true;

                    if (s.resCode == 2)
                    {
                        // Play dramatic leap-out-of-water landing animation before showing card!
                        s.stateStartMs = mSystem.currentTimeMillis();
                        s.state = ST_LANDING;
                        s.splashFrames = 24;
                        s.lightningFrames = (s.resFishTier >= 2) ? 18 : 0;
                        s.shakeFrames = 14;
                        s.statusBanner = "KÉO CÁ LÊN KHỎI MẶT NƯỚC!";
                    }
                    else
                    {
                        s.stateStartMs = mSystem.currentTimeMillis();
                        s.state = ST_RESULT;
                        s.shakeFrames = 12;
                        s.statusBanner = (s.resCode == 1) ? "CÁ RỒNG GIẬT GÃY CẦN!" : "CÁ ĐÃ TUỘT MẤT!";
                    }
                }
                else if (sub == 5)
                {
                    s.topTab = msg.reader().readByte();
                    int cnt = msg.reader().readByte();
                    s.topList.Clear();
                    for (int i = 0; i < cnt; i++)
                    {
                        TopEntry te = new TopEntry();
                        te.name = msg.reader().readUTF();
                        te.value = msg.reader().readLong();
                        s.topList.Add(te);
                    }
                }
            }
            catch (Exception) { }
        }

        private void startReeling()
        {
            state = ST_REELING;
            stateStartMs = mSystem.currentTimeMillis();
            barPos = 40f;
            barVel = 0f;
            fishPos = 55f;
            fishTarget = 70f;
            progress = 18f;
            visualRisePct = 18f;
            tension = 0f;
            kiCharge = 0f;
            stunFrames = 0;
            kiVfxFrames = 0;
            usedKiBurst = false;
            totalReelFrames = 0;
            inZoneFrames = 0;
            fishThrashing = false;
            thrashTimer = 0;
            sentFinish = false;
            splashFrames = 18;
            shakeFrames = 10;

            if (curDifficulty <= 1) { barWidth = 34f; fishSpeed = 1.0f; }
            else if (curDifficulty == 2) { barWidth = 30f; fishSpeed = 1.45f; }
            else if (curDifficulty == 3) { barWidth = 26f; fishSpeed = 1.95f; }
            else { barWidth = 23f; fishSpeed = 2.45f; }

            if (curFishTier >= 3) lightningFrames = 16;
            statusBanner = curFishTier >= 3 ? "CÁ RỒNG PHẢN KHÁNG! GIỮ KÉO!" : "GIỮ NÚT BÁM CÁ & TÍCH KI!";
        }

        private void triggerKiBurst()
        {
            if (state != ST_REELING || kiCharge < 100f || sentFinish) return;
            kiCharge = 0f;
            usedKiBurst = true;
            stunFrames = 60;
            kiVfxFrames = 26;
            lightningFrames = 20;
            splashFrames = 22;
            shakeFrames = 16;
            fishThrashing = false;
            thrashTimer = 0;
            progress = System.Math.Min(100f, progress + 30f);
            tension = System.Math.Max(0f, tension - 30f);
            spawnBurst(155f, 82f, 16, 0x00F0FF, 0xFFE600, 4.2f, 4.0f);
            statusBanner = "BỘC PHÁ KI! CÁ BỊ CHOÁNG +30%!";
        }

        private void finishMiniGame(sbyte outcome)
        {
            if (sentFinish) return;
            sentFinish = true;
            long elapsed = mSystem.currentTimeMillis() - castStartMs;
            short elShort = unchecked((short)System.Math.Min(65535, System.Math.Max(0, elapsed)));
            sendFinish(outcome, elShort, usedKiBurst);
        }

        private void doCastNow()
        {
            RodInfo r = CurRod();
            if (r == null) { statusBanner = "Chưa có Cần Câu VIP!"; return; }
            long now17 = mSystem.currentTimeMillis();
            if (now17 < awaitingCastUntil) return;
            awaitingCastUntil = now17 + 12000;
            sendCast((short)r.id, (short)selectedBaitId);
        }

        public override void update()
        {
            GameScr.gI().update();
            tickCount++;
            long now = mSystem.currentTimeMillis();

            if (kiVfxFrames > 0) kiVfxFrames--;
            if (lightningFrames > 0) lightningFrames--;
            if (splashFrames > 0) splashFrames--;
            if (shakeFrames > 0) shakeFrames--;
            updateParticles();

            if (viewMode != MODE_FISH) return;

            if (state == ST_CASTING)
            {
                long el = now - stateStartMs;
                if (el >= 420)
                {
                    state = ST_WAITING;
                    stateStartMs = now;
                    splashFrames = 16;
                    spawnBurst(148f, 88f, 12, 0x80F4FF, 0xFFFFFF, 2.8f, 3.0f);
                    statusBanner = "Phao đã chạm nước... Chờ cá cắn!";
                }
            }
            else if (state == ST_WAITING)
            {
                if (now - stateStartMs >= biteDelayMs)
                {
                    state = ST_BITE;
                    stateStartMs = now;
                    splashFrames = 24;
                    shakeFrames = 12;
                    if (curFishTier >= 2) lightningFrames = 14;
                    spawnBurst(148f, 88f, 16, 0x74EBD5, 0xFFFFFF, 3.6f, 3.8f);
                    statusBanner = "CÁ CẮN CÂU! BẤM GIẬT NGAY!";
                }
            }
            else if (state == ST_BITE)
            {
                long elapsed = now - stateStartMs;
                if (tickCount % 8 == 0)
                {
                    spawnBurst(148f, 92f, 4, 0x80F4FF, 0xFFFFFF, 2.2f, 2.6f);
                }
                if (autoMode && elapsed >= 520)
                {
                    startReeling();
                }
                else if (elapsed >= 2400)
                {
                    statusBanner = "Giật chậm quá! Cá chạy mất rồi!";
                    finishMiniGame(0);
                }
            }
            else if (state == ST_REELING && !sentFinish)
            {
                if (trace17.Count >= 18000) { finishMiniGame(0); return; }
                totalReelFrames++;
                bool burst17 = kiCharge >= 100f && (autoMode || wantBurst);
                wantBurst = false;
                reelAuto = reelAuto || autoMode;

                if (stunFrames > 0)
                {
                    stunFrames--;
                    if (tickCount % 4 == 0)
                        spawnBurst(148f, 92f - (visualRisePct * 0.48f), 2, 0x00F0FF, 0xFFE600, 2.4f, 2.2f);
                }
                else
                {
                    if (System.Math.Abs(fishPos - fishTarget) < 3.5f || (totalReelFrames % (curDifficulty >= 3 ? 22 : 34) == 0))
                    {
                        fishTarget = 8 + next17(84);
                        if (curDifficulty >= 3 && next17(100) < (curDifficulty == 4 ? 38 : 20))
                        {
                            fishThrashing = true;
                            thrashTimer = 24;
                            splashFrames = 18;
                            shakeFrames = 10;
                            if (curDifficulty == 4) lightningFrames = 14;
                            spawnBurst(148f, 92f - (visualRisePct * 0.46f), 10, 0x74EBD5, 0xFFE600, 3.5f, 3.5f);
                        }
                    }
                    if (thrashTimer > 0)
                    {
                        thrashTimer--;
                        if (thrashTimer == 0) fishThrashing = false;
                    }
                    float curSpd = fishSpeed * (fishThrashing ? 1.55f : 1.0f);
                    if (fishPos < fishTarget) fishPos = System.Math.Min(fishTarget, fishPos + curSpd);
                    else fishPos = System.Math.Max(fishTarget, fishPos - curSpd);
                }

                int pw = 440, ph = 248;
                int px = (GameCanvas.w - pw) / 2;
                int py = (GameCanvas.h - ph) / 2;
                if (autoMode)
                {
                    isHoldingNow = (barPos < fishPos - 2f);

                }
                else
                {
                    bool onKiBtn = (kiCharge >= 100f && GameCanvas.isPointerHoldIn(px + pw / 2 - 52, py + 34, 104, 24));
                    isHoldingNow = !onKiBtn && GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(px, py + 24, pw, ph - 24);
                }

                if (burst17) triggerKiBurst();
                trace17.Add((sbyte)((isHoldingNow ? 1 : 0) + (burst17 ? 2 : 0)));
                if (isHoldingNow) barVel += 0.62f;
                else barVel -= 0.56f;
                barVel *= 0.86f;
                if (barVel > 3.6f) barVel = 3.6f;
                if (barVel < -3.6f) barVel = -3.6f;
                barPos += barVel;

                float halfW = barWidth * 0.5f;
                if (barPos < halfW) { barPos = halfW; barVel = 0f; }
                if (barPos > 100f - halfW) { barPos = 100f - halfW; barVel = 0f; }

                bool inside = System.Math.Abs(fishPos - barPos) <= halfW + 2.5f;
                if (inside)
                {
                    inZoneFrames++;
                    float gain = (curDifficulty == 4 ? 0.52f : (curDifficulty == 3 ? 0.62f : 0.78f));
                    progress += gain;
                    tension = System.Math.Max(0f, tension - 0.55f);
                    kiCharge = System.Math.Min(100f, kiCharge + 1.45f);
                    // Continuous water spray & golden Ki sparks as fish rises!
                    if (tickCount % 5 == 0)
                    {
                        float fyLocal = 96f - (visualRisePct * 0.48f);
                        spawnBurst(148f, fyLocal, 3, 0x80F4FF, 0xFFE600, 2.4f, 2.5f);
                    }
                    if (progress > 25f && progress < 88f && tickCount % 14 == 0) splashFrames = 10;
                }
                else
                {
                    progress = System.Math.Max(0f, progress - 0.24f);
                    tension += (curDifficulty >= 3 ? 0.66f : 0.44f);
                    if (tension > 65f && tickCount % 5 == 0)
                        spawnBurst(256f, 68f, 2, 0xFF4757, 0xFFA502, 2.0f, 2.2f);
                }

                // Smoothly sync fish vertical rise with exact progress%
                visualRisePct += (progress - visualRisePct) * 0.22f;

                if (progress >= 100f)
                {
                    progress = 100f;
                    visualRisePct = 100f;
                    sbyte outcome = 1;
                    if (!autoMode && totalReelFrames > 0)
                    {
                        float acc = (float)inZoneFrames / totalReelFrames;
                        if (acc >= 0.76f) outcome = 3;
                        else if (acc >= 0.56f) outcome = 2;
                    }
                    finishMiniGame(outcome);
                }
                else if (tension >= 100f)
                {
                    tension = 100f;
                    finishMiniGame(0);
                }
            }
            else if (state == ST_LANDING)
            {
                long el = now - stateStartMs;
                if (tickCount % 3 == 0)
                    spawnBurst(152f, 52f, 4, 0xFFE600, 0x00F0FF, 3.6f, 3.2f);
                if (el >= 620)
                {
                    state = ST_RESULT;
                    stateStartMs = now;
                    statusBanner = "KÉO CÁ THÀNH CÔNG!";
                }
            }
            else if (state == ST_RESULT)
            {
                if (autoMode && now - stateStartMs >= 1800)
                {
                    RodInfo cr = CurRod();
                    int totalBait = selectedBaitId == 1933 ? baitMaCount : baitThanCount;
                    if (inFishingMap && cr != null && cr.durability > 0 && totalBait >= cr.baitNeed)
                    {
                        doCastNow();
                    }
                    else
                    {
                        autoMode = false;
                        state = ST_IDLE;
                    }
                }
            }
        }

        private void drawCurvedLine(mGraphics g, int x1, int y1, int x2, int y2, int sag, int color)
        {
            g.setColor(color);
            int segs = 6;
            int prevX = x1, prevY = y1;
            for (int i = 1; i <= segs; i++)
            {
                float t = (float)i / segs;
                int nx = (int)(x1 + (x2 - x1) * t);
                int ny = (int)(y1 + (y2 - y1) * t + System.Math.Sin(t * System.Math.PI) * sag);
                g.drawLine(prevX, prevY, nx, ny);
                prevX = nx;
                prevY = ny;
            }
        }

        public override void paint(mGraphics g)
        {
            GameScr.gI().paint(g);
            int pw = 440, ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;

            int sx = (shakeFrames > 0 || (state == ST_REELING && fishThrashing)) ? ((tickCount % 2 == 0) ? 2 : -2) : 0;
            int sy = (shakeFrames > 0) ? ((tickCount % 3 == 0) ? 1 : -1) : 0;

            ZeusUI.DrawPanelBg(g, bgCauCa, px + sx, py + sy, pw, ph);

            // Top Buttons cleanly inside upper ocean frame (y = py + 32)
            if (comboStreak > 0)
                ZeusUI.DrawBtn(g, imgBadgeCombo, px + 40, py + 32, 80, 18, "COMBO x" + comboStreak);
            ZeusUI.DrawBtn(g, imgBtnTop, px + pw - 176, py + 32, 56, 18, viewMode == MODE_TOP ? "CÂU CÁ" : "TOP");
            ZeusUI.DrawBtn(g, imgBtnUpg, px + pw - 114, py + 32, 74, 18, viewMode == MODE_UPGRADE ? "CÂU CÁ" : "NÂNG CẦN");

            if (viewMode == MODE_UPGRADE)
            {
                paintUpgradeOverlay(g, px, py, pw, ph);
                paintBottomConsole(g, px, py, pw, ph);
                return;
            }
            if (viewMode == MODE_TOP)
            {
                paintTopOverlay(g, px, py, pw, ph);
                paintBottomConsole(g, px, py, pw, ph);
                return;
            }

            // ===== ANIMATED FISHING ROD ON RIGHT PIER =====
            int rodFrame = 0;
            int rodSwayY = (int)(System.Math.Sin(tickCount * 0.12) * 1.8);
            if (state == ST_CASTING)
            {
                long el = mSystem.currentTimeMillis() - stateStartMs;
                rodFrame = (el < 200) ? 1 : 0;
            }
            else if (state == ST_BITE)
            {
                rodFrame = (tickCount % 6 < 3) ? 2 : 1;
            }
            else if (state == ST_REELING)
            {
                if (fishThrashing || tension > 55f || (curFishTier >= 3 && isHoldingNow))
                    rodFrame = (tickCount % 4 < 2) ? 3 : 2;
                else if (isHoldingNow)
                    rodFrame = 2;
                else
                    rodFrame = 1;
            }
            else if (state == ST_LANDING)
            {
                rodFrame = 3;
            }

            int rodX = px + 312 + sx;
            int rodY = py + 62 + sy + rodSwayY;
            int tipX = rodX + ROD_TIP_X[rodFrame];
            int tipY = rodY + ROD_TIP_Y[rodFrame];

            if (lightningFrames > 0 && imgLightning != null)
            {
                int lx = px + 162 + ((tickCount % 2 == 0) ? 4 : -4);
                g.drawImage(imgLightning, lx, py + 34);
            }

            if (state == ST_IDLE)
            {
                if (imgRod[0] != null) g.drawImage(imgRod[0], rodX, rodY);
                ZeusUI.DrawHudBox(g, px + 46, py + 64, 248, 62, 0xF1C40F);
                mFont.tahoma_7b_yellow.drawString(g, "CÂU CÁ VẠN CÂN", px + 170, py + 71, mFont.CENTER);
                mFont.tahoma_7_white.drawString(g, "Mồi Thần: +15% KG  |  Mồi Ma: +Cá Hiếm/Rồng", px + 170, py + 89, mFont.CENTER);
                mFont.tahoma_7_white.drawString(g, "Kéo Perfect: +20% KG & cơ hội Rương Vực Sâu!", px + 170, py + 105, mFont.CENTER);
            }
            else if (state == ST_CASTING)
            {
                if (imgRod[rodFrame] != null) g.drawImage(imgRod[rodFrame], rodX, rodY);
                float t = System.Math.Min(1f, (float)(mSystem.currentTimeMillis() - stateStartMs) / 420f);
                int targetX = px + 186;
                int targetY = py + 108;
                int bx = (int)(tipX + (targetX - tipX) * t);
                int by = (int)(tipY + (targetY - tipY) * t - System.Math.Sin(t * System.Math.PI) * 38.0);
                drawCurvedLine(g, tipX, tipY, bx, by, 4, 0xE0F7FA);
                if (imgBobber != null)
                    g.drawImage(imgBobber, bx - imgBobber.getWidth() / 2, by - imgBobber.getHeight() / 2);
            }
            else if (state == ST_WAITING || state == ST_BITE)
            {
                int bobX = px + 186 + sx;
                int bobOffY = (state == ST_BITE) ? (8 + (tickCount % 4)) : (int)(System.Math.Sin(tickCount * 0.18) * 3.0);
                int bobY = py + 106 + bobOffY;

                int rip = (tickCount * 2) % 30;
                g.setColor(state == ST_BITE ? 0xFF6B6B : 0x74EBD5);
                g.drawRect(bobX - rip, bobY + 4 - rip / 4, rip * 2, System.Math.Max(2, rip / 2));

                if (splashFrames > 0 && imgSplash[tickCount % 2] != null)
                    g.drawImage(imgSplash[(tickCount / 3) % 2], bobX - 22, bobY - 12);

                drawCurvedLine(g, tipX, tipY, bobX, bobY - 6, state == ST_BITE ? 0 : 12, state == ST_BITE ? 0xFFE600 : 0xE0F7FA);
                if (imgBobber != null)
                    g.drawImage(imgBobber, bobX - imgBobber.getWidth() / 2, bobY - imgBobber.getHeight() / 2);
                if (imgRod[rodFrame] != null) g.drawImage(imgRod[rodFrame], rodX, rodY);

                if (state == ST_BITE)
                {
                    long rem = System.Math.Max(0, 2400 - (mSystem.currentTimeMillis() - stateStartMs));
                    int rw = (int)(146 * rem / 2400);
                    ZeusUI.DrawHudBox(g, px + 114, py + 54, 152, 20, 0xF1C40F);
                    mFont.tahoma_7b_yellow.drawString(g, "! CÁ CẮN CÂU ! GIẬT NGAY !", px + 190, py + 59, mFont.CENTER);
                    g.setColor(0x222222); g.fillRect(px + 117, py + 77, 146, 6);
                    g.setColor(0xFF4757); g.fillRect(px + 117, py + 77, rw, 6);
                }
            }
            else if (state == ST_REELING || state == ST_LANDING)
            {
                float rise = (state == ST_LANDING) ? 115f : visualRisePct;
                int fishSwayX = (int)(System.Math.Sin(tickCount * (fishThrashing ? 0.65 : 0.25)) * (fishThrashing ? 11.0 : 5.0));
                int fishCx = px + 186 + fishSwayX + sx;
                int waterSurfaceY = py + 116;
                int fishCy = (int)(py + 120 - (rise / 100f) * 62f) + sy;

                if ((kiCharge >= 100f || kiVfxFrames > 0 || stunFrames > 0) && imgKiAura != null)
                    g.drawImage(imgKiAura, fishCx - 26, fishCy - 26);

                int lineCol = (tension > 68f) ? 0xFF3838 : (kiVfxFrames > 0 ? 0x00F0FF : 0xFFF200);
                drawCurvedLine(g, tipX, tipY, fishCx + 14, fishCy, isHoldingNow ? 0 : 7, lineCol);

                int fTier = System.Math.Max(0, System.Math.Min(3, curFishTier));
                int fAnim = (stunFrames > 0) ? 0 : ((tickCount / (fishThrashing ? 2 : 5)) % 2);
                Image fImg = imgFishAnim[fTier, fAnim];
                if (fImg != null)
                    g.drawImage(fImg, fishCx - fImg.getWidth() / 2, fishCy - fImg.getHeight() / 2);

                if (splashFrames > 0 || (rise > 15f && rise < 85f))
                {
                    Image sp = imgSplash[(tickCount / 3) % 2];
                    if (sp != null) g.drawImage(sp, fishCx - 22, waterSurfaceY - 12);
                }

                if (imgRod[rodFrame] != null) g.drawImage(imgRod[rodFrame], rodX, rodY);

                if (kiVfxFrames > 0 && imgKiBeam != null)
                    g.drawImage(imgKiBeam, px + 96, fishCy - 16);

                if (state == ST_REELING)
                {
                    mFont.tahoma_7b_yellow.drawString(g, (int)progress + "%", fishCx, fishCy - 20, mFont.CENTER);

                    if (kiCharge >= 100f)
                        ZeusUI.DrawBtn(g, imgBtnKi, px + pw / 2 - 52, py + 34, 104, 22, "BỘC PHÁ KI!");

                    // Mini-game track neatly along bottom waterline (py + 126)
                    int barX = px + 52;
                    int barY = py + 125;
                    int barW = 248;
                    int barH = 14;

                    g.setColor(0x0D1B2A); g.fillRect(barX, barY, barW, barH);
                    g.setColor(stunFrames > 0 ? 0x00E5FF : (fishThrashing ? 0xFF4757 : 0xF1C40F));
                    g.drawRect(barX, barY, barW, barH);

                    int gzW = (int)(barWidth * barW / 100f);
                    int gzX = barX + (int)((barPos - barWidth * 0.5f) * barW / 100f);
                    bool inside = System.Math.Abs(fishPos - barPos) <= barWidth * 0.5f + 2.5f;
                    g.setColor(inside ? 0x2ECC71 : 0x1E8449);
                    g.fillRect(gzX, barY + 1, gzW, barH - 2);
                    g.setColor(0xA9DFBF);
                    g.drawRect(gzX, barY + 1, gzW, barH - 2);

                    int fMarkX = barX + (int)(fishPos * barW / 100f);
                    g.setColor(fTier >= 3 ? 0xFFE600 : 0xFFFFFF);
                    g.fillRect(fMarkX - 3, barY + 2, 6, barH - 4);

                    // Ki & Tension bars cleanly below track (py + 142)
                    int kW = 118;
                    g.setColor(0x111A28); g.fillRect(barX, py + 142, kW, 7);
                    g.setColor(kiCharge >= 100f ? 0xFFF200 : 0x00D2FF);
                    g.fillRect(barX + 1, py + 143, (int)((kW - 2) * System.Math.Min(100f, kiCharge) / 100f), 5);

                    int tX = barX + barW - kW;
                    g.setColor(0x111A28); g.fillRect(tX, py + 142, kW, 7);
                    g.setColor(tension > 68f ? 0xFF2E2E : 0xF39C12);
                    g.fillRect(tX + 1, py + 143, (int)((kW - 2) * System.Math.Min(100f, tension) / 100f), 5);
                }
            }
            else if (state == ST_RESULT)
            {
                if (imgRod[0] != null) g.drawImage(imgRod[0], rodX, rodY);
                int rx = px + 54, ry = py + 56, rw = 332, rh = 88;
                ZeusUI.DrawHudBox(g, rx, ry, rw, rh, resCode == 2 ? 0xF1C40F : 0xE74C3C);

                if (resCode == 2)
                {
                    if (resFishIcon > 0)
                        SmallImage.drawSmallImage(g, resFishIcon, rx + 30, ry + 44, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                    else
                    {
                        Image fi = imgFishAnim[System.Math.Max(0, System.Math.Min(3, resFishTier)), 0];
                        if (fi != null) g.drawImage(fi, rx + 12, ry + 32);
                    }
                    mFont.tahoma_7b_yellow.drawString(g, resFishName, rx + 58, ry + 10, mFont.LEFT);
                    string mutStr = resMutationTiers > 0 ? (" [ĐB x" + resMutationTiers + "]") : "";
                    string wStr = NinjaUtil.getMoneys(resWeight) + " KG" + mutStr + (resBonusPct > 0 ? (" (+" + resBonusPct + "%)") : "");
                    mFont.tahoma_7b_white.drawString(g, wStr, rx + 58, ry + 26, mFont.LEFT);
                    if (resNewRecord)
                        mFont.tahoma_7b_red.drawString(g, "★ KỶ LỤC CÁ NẶNG NHẤT MỚI! ★", rx + 58, ry + 42, mFont.LEFT);
                    else
                        mFont.tahoma_7_white.drawString(g, "Chuỗi Combo hiện tại: x" + comboStreak, rx + 58, ry + 42, mFont.LEFT);

                    if (resGotChest)
                    {
                        if (imgChest != null) g.drawImage(imgChest, rx + rw - 44, ry + 24);
                        mFont.tahoma_7b_yellow.drawString(g, "RƯƠNG VỰC SÂU: " + resChestText, rx + 58, ry + 60, mFont.LEFT);
                    }
                    else
                    {
                        mFont.tahoma_7_white.drawString(g, autoMode ? "Auto sẽ tự thả cần tiếp..." : "Bấm CÂU TIẾP bên dưới!", rx + 58, ry + 60, mFont.LEFT);
                    }
                }
                else
                {
                    mFont.tahoma_7b_red.drawString(g, resCode == 1 ? "CÁ RỒNG GIẬT GÃY CẦN!" : "CÁ ĐÃ TUỘT MẤT!", rx + rw / 2, ry + 14, mFont.CENTER);
                    string[] lines = mFont.tahoma_7_white.splitFontArray(resMessage, rw - 24);
                    for (int i = 0; i < lines.Length && i < 3; i++)
                        mFont.tahoma_7_white.drawString(g, lines[i], rx + rw / 2, ry + 34 + i * 14, mFont.CENTER);
                }
            }

            for (int i = 0; i < particles.Length; i++)
            {
                FxParticle p = particles[i];
                if (!p.active) continue;
                g.setColor(p.color);
                g.fillRect(px + (int)(p.x * 1.22f), py + (int)(p.y * 1.22f), p.size, p.size);
            }

            paintBottomConsole(g, px, py, pw, ph);
        }

        private void paintUpgradeOverlay(mGraphics g, int px, int py, int pw, int ph)
        {
            int ox = px + 46, oy = py + 54, ow = pw - 92, oh = 96;
            ZeusUI.DrawHudBox(g, ox, oy, ow, oh, 0xF39C12);

            RodInfo r = CurRod();
            mFont.tahoma_7b_yellow.drawString(g, "NÂNG CẤP CẦN CÂU VẠN CÂN", px + pw / 2, oy + 7, mFont.CENTER);
            if (r == null)
            {
                mFont.tahoma_7_white.drawString(g, "Bạn chưa có Cần Câu VIP trong hành trang!", px + pw / 2, oy + 42, mFont.CENTER);
                return;
            }
            mFont.tahoma_7_white.drawString(g, r.name + "  |  Bền: " + r.durability + "/" + r.maxDurability + "  |  Dẻo: " + r.antiBreak + "%/" + r.maxAntiBreak + "%", px + pw / 2, oy + 24, mFont.CENTER);
            mFont.tahoma_7_white.drawString(g, "Xu Vàng: " + NinjaUtil.getMoneys(xuVangCount) + "   |   NL Nats: " + NinjaUtil.getMoneys(nlZeusCount), px + pw / 2, oy + 40, mFont.CENTER);

            string durBtn = (r.durability >= r.maxDurability) ? "BỀN: TỐI ĐA" : "+100 BỀN (5k Xu)";
            string antiBtn = (r.antiBreak >= r.maxAntiBreak) ? "DẺO: TỐI ĐA" : "+10% DẺO (100k)";
            ZeusUI.DrawBtn(g, imgBtnCast, ox + 26, oy + 62, 112, 24, durBtn);
            ZeusUI.DrawBtn(g, imgBtnPull, ox + ow - 138, oy + 62, 112, 24, antiBtn);
        }

        private void paintTopOverlay(mGraphics g, int px, int py, int pw, int ph)
        {
            int ox = px + 46, oy = py + 54, ow = pw - 92, oh = 96;
            ZeusUI.DrawHudBox(g, ox, oy, ow, oh, 0xF1C40F);

            string[] tNames = new string[] { "Tổng KG", "Cá Rồng", "Cá Nặng" };
            for (int i = 0; i < 3; i++)
            {
                int tx = ox + 14 + i * 108;
                g.setColor(topTab == i ? 0xD35400 : 0x1E2D45);
                g.fillRect(tx, oy + 6, 100, 18);
                g.setColor(0xF1C40F);
                g.drawRect(tx, oy + 6, 100, 18);
                mFont.tahoma_7b_white.drawString(g, tNames[i], tx + 50, oy + 10, mFont.CENTER);
            }
            if (topList.Count == 0)
            {
                mFont.tahoma_7_white.drawString(g, "Chưa có dữ liệu bảng xếp hạng.", px + pw / 2, oy + 48, mFont.CENTER);
                return;
            }
            for (int i = 0; i < topList.Count && i < 4; i++)
            {
                TopEntry e = topList[i];
                string unit = topTab == 1 ? " con" : " KG";
                mFont.tahoma_7_white.drawString(g, "#" + (i + 1) + " " + e.name, ox + 16, oy + 30 + i * 15, mFont.LEFT);
                mFont.tahoma_7b_yellow.drawString(g, NinjaUtil.getMoneys(e.value) + unit, ox + ow - 16, oy + 30 + i * 15, mFont.RIGHT);
            }
        }

        private void paintBottomConsole(mGraphics g, int px, int py, int pw, int ph)
        {
            RodInfo r = CurRod();
            // 3 crisp, separated HUD cards inside the clean bottom deck (y = py+164 .. py+229)
            // Left Card: Rod & Bait (px+40 .. px+164)
            ZeusUI.DrawHudBox(g, px + 40, py + 164, 124, 65, 0x4A698A);
            if (r != null && r.icon > 0)
                SmallImage.drawSmallImage(g, r.icon, px + 60, py + 184, 0, mGraphics.VCENTER | mGraphics.HCENTER);
            if (rods.Count > 1)
                ZeusUI.DrawBtn(g, imgBtnSwitch, px + 44, py + 206, 56, 18, "ĐỔI CẦN");

            int dur = r != null ? r.durability : 0;
            int mDur = r != null ? r.maxDurability : 500;
            int anti = r != null ? r.antiBreak : 0;
            int mAnti = r != null ? r.maxAntiBreak : 20;
            int need = r != null ? r.baitNeed : 1;
            int curBaitCnt = selectedBaitId == 1933 ? baitMaCount : baitThanCount;
            mFont.tahoma_7_white.drawString(g, dur + "/" + mDur + " | " + anti + "%", px + 82, py + 169, mFont.LEFT);
            mFont.tahoma_7_white.drawString(g, "Mồi: " + curBaitCnt + "/" + need, px + 82, py + 183, mFont.LEFT);
            ZeusUI.DrawBtn(g, selectedBaitId == 1933 ? imgBtnBaitMa : imgBtnBaitThan,
                    px + 84, py + 206, 74, 18, selectedBaitId == 1933 ? "MỒI MA" : "MỒI THẦN");

            // Center Card: Status + Main Button + Auto (px+168 .. px+296)
            ZeusUI.DrawHudBox(g, px + 168, py + 164, 128, 65, 0xD4AF37);
            string shortBanner = statusBanner ?? "";
            if (shortBanner.Length > 24) shortBanner = shortBanner.Substring(0, 24) + "..";
            mFont.tahoma_7_white.drawString(g, shortBanner, px + 232, py + 167, mFont.CENTER);

            int btnX = px + 176;
            int btnY = py + 181;
            string btnLabel = "THẢ CẦN";
            Image btnImg = imgBtnCast;
            if (state == ST_CASTING || state == ST_WAITING) { btnLabel = "CHỜ CÁ..."; btnImg = imgBtnCast; }
            else if (state == ST_BITE) { btnLabel = "GIẬT CẦN!"; btnImg = imgBtnPull; }
            else if (state == ST_REELING || state == ST_LANDING) { btnLabel = "GIỮ KÉO!"; btnImg = imgBtnPull; }
            else if (state == ST_RESULT) { btnLabel = "CÂU TIẾP"; btnImg = imgBtnCast; }
            ZeusUI.DrawBtn(g, btnImg, btnX, btnY, 112, 24, btnLabel);
            ZeusUI.DrawBtn(g, autoMode ? imgBtnAutoOn : imgBtnAuto, px + 198, py + 208, 68, 18, autoMode ? "AUTO:ON" : "AUTO");

            // Right Card: Records (px+300 .. px+400)
            ZeusUI.DrawHudBox(g, px + 300, py + 164, 100, 65, 0x4A698A);
            mFont.tahoma_7b_yellow.drawString(g, "Max: " + NinjaUtil.getMoneys(maxFishWeight), px + 308, py + 171, mFont.LEFT);
            mFont.tahoma_7_white.drawString(g, "Tổng: " + NinjaUtil.getMoneys(tongCanNang), px + 308, py + 189, mFont.LEFT);
            mFont.tahoma_7_white.drawString(g, "Cá Rồng: " + soLanCaRong, px + 308, py + 207, mFont.LEFT);
        }

        public override void updateKey()
        {
            if (!GameCanvas.isPointerJustRelease) return;

            int pw = 440, ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;

            if (GameCanvas.isPointerHoldIn(px + pw - 34, py + 4, 32, 32))
            {
                GameCanvas.isPointerJustRelease = false;
                autoMode = false;
                if (awaitingCastUntil > 0 || state == ST_CASTING || state == ST_WAITING || state == ST_BITE || state == ST_REELING) sendSimple(3);
                awaitingCastUntil = 0;
                state = ST_IDLE;
                viewMode = MODE_FISH;
                GameScr.gI().switchToMe();
                return;
            }

            if (GameCanvas.isPointerHoldIn(px + pw - 176, py + 32, 56, 20))
            {
                GameCanvas.isPointerJustRelease = false;
                if (viewMode == MODE_TOP) viewMode = MODE_FISH;
                else { viewMode = MODE_TOP; sendReqTop((sbyte)topTab); }
                return;
            }

            if (GameCanvas.isPointerHoldIn(px + pw - 114, py + 32, 74, 20))
            {
                GameCanvas.isPointerJustRelease = false;
                if (viewMode == MODE_UPGRADE) viewMode = MODE_FISH;
                else { viewMode = MODE_UPGRADE; sendSimple(0); }
                return;
            }

            if (viewMode == MODE_UPGRADE)
            {
                int ox = px + 46, oy = py + 54, ow = pw - 92;
                RodInfo r = CurRod();
                if (r != null && GameCanvas.isPointerHoldIn(ox + 26, oy + 62, 112, 26))
                {
                    GameCanvas.isPointerJustRelease = false;
                    sendUpgrade((short)r.id, 0);
                    return;
                }
                if (r != null && GameCanvas.isPointerHoldIn(ox + ow - 138, oy + 62, 112, 26))
                {
                    GameCanvas.isPointerJustRelease = false;
                    sendUpgrade((short)r.id, 1);
                    return;
                }
            }

            if (viewMode == MODE_TOP)
            {
                int ox = px + 46, oy = py + 54;
                for (int i = 0; i < 3; i++)
                {
                    if (GameCanvas.isPointerHoldIn(ox + 14 + i * 108, oy + 6, 100, 20))
                    {
                        GameCanvas.isPointerJustRelease = false;
                        topTab = i;
                        sendReqTop((sbyte)i);
                        return;
                    }
                }
            }

            if (rods.Count > 1 && state == ST_IDLE && GameCanvas.isPointerHoldIn(px + 44, py + 206, 56, 20))
            {
                GameCanvas.isPointerJustRelease = false;
                selRodIdx = (selRodIdx + 1) % rods.Count;
                statusBanner = "Đổi sang: " + CurRod().name;
                return;
            }

            if ((state == ST_IDLE || state == ST_RESULT) && GameCanvas.isPointerHoldIn(px + 84, py + 206, 74, 20))
            {
                GameCanvas.isPointerJustRelease = false;
                selectedBaitId = (selectedBaitId == 1932) ? 1933 : 1932;
                statusBanner = selectedBaitId == 1932 ? "Mồi Thần (+15% KG)" : "Mồi Ma (+Cá Hiếm/Rồng)";
                return;
            }

            if (viewMode == MODE_FISH && state == ST_REELING && kiCharge >= 100f
                && GameCanvas.isPointerHoldIn(px + pw / 2 - 52, py + 34, 104, 24))
            {
                GameCanvas.isPointerJustRelease = false;
                wantBurst = true;
                return;
            }

            if (GameCanvas.isPointerHoldIn(px + 198, py + 208, 68, 20))
            {
                GameCanvas.isPointerJustRelease = false;
                autoMode = !autoMode;
                if (autoMode && (state == ST_IDLE || state == ST_RESULT))
                {
                    viewMode = MODE_FISH;
                    doCastNow();
                }
                return;
            }

            if (GameCanvas.isPointerHoldIn(px + 176, py + 181, 112, 26)
                || (viewMode == MODE_FISH && state == ST_BITE && GameCanvas.isPointerHoldIn(px + 34, py + 50, pw - 68, 105)))
            {
                GameCanvas.isPointerJustRelease = false;
                viewMode = MODE_FISH;
                if (state == ST_IDLE || state == ST_RESULT)
                {
                    doCastNow();
                }
                else if (state == ST_BITE)
                {
                    startReeling();
                }
                else if (state == ST_WAITING)
                {
                    sendSimple(3);
                    state = ST_IDLE;
                    statusBanner = "Đã thu cần. Bấm THẢ CẦN!";
                }
                return;
            }
        }
    }
}

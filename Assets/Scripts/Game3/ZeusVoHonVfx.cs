using System;
using System.Collections.Generic;

namespace Game3
{
    public static class ZeusVoHonVfx
    {
        public class VoHonState
        {
            public int voHonId;
            public int soulLevel;
        }

        private class AbsorbAnim
        {
            public int charId;
            public int slotIdx;
            public int tier;
            public bool success;
            public long startMs;
        }

        private class VoHonSkillAnim
        {
            public int charId;
            public int voHonId;
            public int evoTier;
            public int waveCount;
            public int streamsPerWave;
            public bool isCuuBao;
            public int tx;
            public int ty;
            public int targetType; // 0=none, 1=Mob, 2=Char/Boss
            public int targetId;
            public int startX;
            public int startY;
            public bool impactPosLocked;
            public int lockedX, lockedY;
            public bool castDirLocked;
            public int lockedCastDir;
            public int lockedStartX, lockedStartY;
            public int lockedAimX, lockedAimY;
            public int lastShockPhase;
            // Locked Kim Sac Than Long state (zero jitter / zero bouncing)
            public bool dragonLocked;
            public int dragonLockX;
            public int dragonLockY;
            public bool dragonMirror;
            public bool[] boomWaveInit = new bool[4];
            public int[] boomWaveCount = new int[4];
            public int[,] boomHitX = new int[4, 12];
            public int[,] boomHitY = new int[4, 12];
            public SwordStorm storm;
            public int[] slashX, slashY;
            public int slashCount;
            public bool apeInit;
            public double apeX, apeY;
            public int apeDir;
            public long apeLastMs;
            public long apePunchStartMs;
            public bool apePunching;
            public int apeLastHitCycle;
            public long apeHitMs;
            public int apeHitX, apeHitY;
            public int[] boundTypes, boundIds;
            public int boundCount;
            // Vo Tinh Kiem Skill 4 (Vo Anh Than Long Tram - 15 dashes + camera follow)
            public bool shActive;
            public int shCamX, shCamY;
            public int shLastDashIdx;
            public double shRetX, shRetY;
            public int[] shP0X, shP0Y, shP1X, shP1Y, shTX, shTY;
            public double[] shAng;
            public long[] shDashMs;
            // Hao Thien Chuy Skill 4 (Hao Thien Cuu Tuyet - rigged on player Char)
            public bool hmActive;
            public int hmCurX, hmCurY, hmCurDir, hmCurCf;
            public int hmGroundY;
            public int hmLastStrikeIdx;
            public int hmFromX, hmFromY, hmStandX, hmStandY, hmImpX, hmImpY;
            public long hmHitMs;
            public int hmHitX, hmHitY;
            public bool hmUltLanded;
            public long hmUltLandMs;
            public long startMs;
        }

        private static readonly Dictionary<int, VoHonState> charVoHones = new Dictionary<int, VoHonState>();
        private static readonly Dictionary<int, AbsorbAnim> activeAbsorbs = new Dictionary<int, AbsorbAnim>();
        private static readonly Dictionary<long, VoHonSkillAnim> activeSkills = new Dictionary<long, VoHonSkillAnim>();

        private static readonly Image[] vhImgs = new Image[6];
        private static readonly Image[] vhSkillImgs = new Image[6];
        private static readonly Image[,] vh1Frames = new Image[4, 8];
        private static readonly Image[,] vh2Frames = new Image[4, 8];
        private static readonly Image[,] vh3Frames = new Image[4, 8];
        private static readonly Image[,] vh4Frames = new Image[4, 8];
        private static readonly Image[,] vh5Frames = new Image[4, 8];
        private static readonly bool[] vh1Loaded = new bool[4];
        private static readonly bool[] vh2Loaded = new bool[4];
        private static readonly bool[] vh3Loaded = new bool[4];
        private static readonly bool[] vh4Loaded = new bool[4];
        private static readonly bool[] vh5Loaded = new bool[4];
        private static Image qiImg1 = null;
        private static Image qiImg3 = null;
        private static readonly Image[] swImgs = new Image[6];
        private static Image vh2S1SlashImg = null;
        private static Image vh2S1HitImg = null;
        private static Image vh2S3GiantImg = null;
        private static Image vh2S3ImpactImg = null;
        private static Image vh3S1HammerImg = null;
        private static Image vh3S1CraterImg = null;
        private static Image vh3S2WhirlImg = null;
        private static Image vh3S3PhantomImg = null;
        private static Image vh3S3BurstImg = null;
        private static Image vh3S3SwingImg = null;
        private static Image vh3S3BarrageImg = null;
        private static Image vh3S3SkybeamImg = null;
        private static Image vh1T1PagodaImg = null;
        private static Image vh1T2PagodaImg = null;
        private static Image vh1T3CuuBaoImg = null;
        private static Image vh1PillarImg = null;
        private static Image vh1BurstImg = null;
        private static Image vh1ShieldImg = null;
        private static bool vh1ArtLoaded = false;
        private static readonly Image[] vh1S4TowerFrames = new Image[8];
        private static Image vh1S4AngelFlyImg = null;
        private static Image vh1S4AngelAimImg = null;
        private static Image vh1S4ArrowImg = null;
        private static Image vh1S4OrbImg = null;
        private static Image vh1S4HitImg = null;
        private static Image vh1HealWaveImg = null;
        private static readonly Image[] vh1DragonFrames = new Image[24];
        private static readonly Image[] vh1BreathFrames = new Image[16];
        private static readonly Image[] vh1BoomFrames   = new Image[12];
        private static bool vh1S4ArtLoaded = false;
        private static readonly Image[] vh4S4SummonFrames = new Image[4];
        private static readonly Image[] vh4S4RunFrames = new Image[4];
        private static readonly Image[] vh4S4PunchDownFrames = new Image[4];
        private static readonly Image[] vh4S4PunchUpFrames = new Image[4];
        private static Image vh4S4BindImg = null;
        private static Image vh4S4HitImg = null;
        private static bool vh4S4ArtLoaded = false;
        private static readonly Image[] vh2S4MorphFrames = new Image[4];
        private static readonly Image[] vh2S4DashFrames = new Image[4];
        private static readonly Image[] vh2S4SheatheFrames = new Image[4];
        private static Image vh2S4SlashImg = null;
        private static Image vh2S4KengImg = null;
        private static Image vh2S4HitImg = null;
        private static bool vh2S4ArtLoaded = false;
        private static Image vh3S4HammerImg = null;
        private static Image vh3S4HammerUltImg = null;
        private static Image vh3S4ArcImg = null;
        private static Image vh3S4RingImg = null;
        private static Image vh3S4HitImg = null;
        private static Image vh3S4CraterImg = null;
        private static Image vh3S4PillarImg = null;
        private static bool vh3S4ArtLoaded = false;
        private static Image vh5S4WhiteTigerImg = null;
        private static Image vh5S4ShadowCatImg = null;
        private static readonly Image[] vh5S4UmFrames = new Image[4];
        private static Image vh5S4FusionRingImg = null;
        private static Image vh5S4ClawSlashImg = null;
        private static Image vh5S4BeamImg = null;
        private static Image vh5S4HitImg = null;
        private static bool vh5S4ArtLoaded = false;
        // 8 kieu vung bua Cuu Tuyet (goc start -> goc end tinh theo huong phai, -90 la thang dung tren dau, 0 la ngang phai, +40 la dap xuong dat)
        private static readonly double[] VH3_S4_START_DEG = { -145.0,  -20.0,  115.0, -155.0, -125.0,   95.0, -165.0, -210.0 };
        private static readonly double[] VH3_S4_END_DEG   = {   38.0,  135.0,  -55.0,   45.0,   52.0,  -72.0,   48.0,  150.0 };
        // 15 goc luot chem da dang (ngang, cheo xuong, cheo len, bo doc, cheo nguoc...)
        private static readonly double[] VH2_S4_ANGLES = {
            0.0, 2.65, -0.58, 3.14159, 0.72,
            -2.42, 1.52, -0.95, 2.25, 0.28,
            -2.85, 1.18, -1.48, 2.02, -0.35
        };
        private static Image vh5T1TigerImg = null;
        private static Image vh5T2TigerImg = null;
        private static Image vh5T3KingImg = null;
        private static Image vh5ClawImg = null;
        private static Image vh5RoarImg = null;
        private static Image vh5AuraImg = null;
        private static Image vh5S1BeamImg = null;
        private static Image vh5S2MeteorImg = null;
        private static Image vh5S2ExplodeImg = null;
        private static Image vh5S3DevourImg = null;
        private static bool vh5ArtLoaded = false;
        private static bool loaded = false;
        private static bool skillLoaded = false;
        private static bool qiLoaded = false;
        private static bool swLoaded = false;
        private static bool vh3ArtLoaded = false;

        private static readonly int[] TIER_COLORS = {
            0xFFFFFF, 0xF8FAFC, 0xFACC15, 0xA855F7, 0x312E81, 0xEF4444, 0xF59E0B
        };

        /// <summary>
        /// Ve anh can chuan tam (centerX, centerY) cho ca trans=0 (quay phai) va trans=2 (quay trai).
        /// </summary>
        private static void DrawCentered(mGraphics g, Image img, int centerX, int centerY, int w, int h, int trans)
        {
            if (img == null) return;
            if (trans != 0)
            {
                g.drawSkill(img, centerX, centerY, w, h, 1, 0, 0, 1, .5, .5, true);
                return;
            }
            int drawX = centerX - w / 2;
            int drawY = centerY - h / 2;
            g.drawImageScale(img, drawX, drawY, w, h, trans);
        }

        public static Image GetVoHonImg(int id)
        {
            if (id < 1 || id > 5) return null;
            if (!loaded)
            {
                loaded = true;
                for (int i = 1; i <= 5; i++)
                {
                    vhImgs[i] = GameCanvas.loadImage("/VoHon/vh_" + i + ".png");
                }
            }
            return vhImgs[id];
        }

        public static Image GetVoHonSkillImg(int id)
        {
            if (id < 1 || id > 5) return null;
            if (!skillLoaded)
            {
                skillLoaded = true;
                for (int i = 1; i <= 5; i++)
                {
                    vhSkillImgs[i] = GameCanvas.loadImage("/VoHon/vh_sk_" + i + ".png");
                }
            }
            return vhSkillImgs[id];
        }

        private static Image GetTierFrame(Image[,] cache, bool[] flags, string prefix, int tier, int f)
        {
            if (tier < 1 || tier > 3) tier = 1;
            if (f < 0) f = 0;
            if (f > 7) f = 7;
            if (!flags[tier])
            {
                flags[tier] = true;
                for (int i = 0; i < 8; i++)
                {
                    cache[tier, i] = GameCanvas.loadImage("/VoHon/" + prefix + "_t" + tier + "_f" + i + ".png");
                }
            }
            return cache[tier, f];
        }

        private static Image GetSwordQiImg(int tier)
        {
            if (!qiLoaded)
            {
                qiLoaded = true;
                qiImg1 = GameCanvas.loadImage("/VoHon/vh2_qi_1.png");
                qiImg3 = GameCanvas.loadImage("/VoHon/vh2_qi_3.png");
            }
            return (tier >= 3 && qiImg3 != null) ? qiImg3 : qiImg1;
        }

        private static void EnsureVh2ArtLoaded()
        {
            if (swLoaded) return;
            swLoaded = true;
            for (int i = 0; i < 6; i++)
            {
                swImgs[i] = GameCanvas.loadImage("/VoHon/vh2_sw_" + i + ".png");
            }
            vh2S1SlashImg = GameCanvas.loadImage("/VoHon/vh2_s1_slash.png");
            vh2S1HitImg = GameCanvas.loadImage("/VoHon/vh2_s1_hit.png");
            vh2S3GiantImg = GameCanvas.loadImage("/VoHon/vh2_s3_giant.png");
            vh2S3ImpactImg = GameCanvas.loadImage("/VoHon/vh2_s3_impact.png");
        }

        private static Image GetColorSwordImg(int idx)
        {
            EnsureVh2ArtLoaded();
            int k = ((idx % 6) + 6) % 6;
            if (swImgs[k] != null) return swImgs[k];
            for (int j = 0; j < swImgs.Length; j++)
                if (swImgs[j] != null) return swImgs[j];
            return GetVoHonImg(2);
        }

        private static void EnsureVh3ArtLoaded()
        {
            if (vh3ArtLoaded) return;
            vh3ArtLoaded = true;
            vh3S1HammerImg = GameCanvas.loadImage("/VoHon/vh3_s1_hammer.png");
            vh3S1CraterImg = GameCanvas.loadImage("/VoHon/vh3_s1_crater.png");
            vh3S2WhirlImg = GameCanvas.loadImage("/VoHon/vh3_s2_whirl.png");
            vh3S3PhantomImg = GameCanvas.loadImage("/VoHon/vh3_s3_phantom.png");
            vh3S3BurstImg = GameCanvas.loadImage("/VoHon/vh3_s3_burst.png");
            vh3S3SwingImg = GameCanvas.loadImage("/VoHon/vh3_s3_swing.png");
            vh3S3BarrageImg = GameCanvas.loadImage("/VoHon/vh3_s3_barrage.png");
            vh3S3SkybeamImg = GameCanvas.loadImage("/VoHon/vh3_s3_skybeam.png");
        }

        private static void EnsureVh1ArtLoaded()
        {
            if (vh1ArtLoaded) return;
            vh1ArtLoaded = true;
            vh1T1PagodaImg = GameCanvas.loadImage("/VoHon/vh1_t1_pagoda.png");
            vh1T2PagodaImg = GameCanvas.loadImage("/VoHon/vh1_t2_pagoda.png");
            vh1T3CuuBaoImg = GameCanvas.loadImage("/VoHon/vh1_t3_cuubao.png");
            vh1PillarImg   = GameCanvas.loadImage("/VoHon/vh1_pillar.png");
            vh1BurstImg    = GameCanvas.loadImage("/VoHon/vh1_burst.png");
            vh1ShieldImg   = GameCanvas.loadImage("/VoHon/vh1_shield.png");
            vh1HealWaveImg = GameCanvas.loadImage("/VoHon/vh1_heal_wave.png");
        }

        private static void EnsureVh1S4ArtLoaded()
        {
            if (vh1S4ArtLoaded) return;
            vh1S4ArtLoaded = true;
            for (int i = 0; i < 8; i++)
            {
                vh1S4TowerFrames[i] = GameCanvas.loadImage("/VoHon/vh1_s4_tower_f" + i + ".png");
            }
            vh1S4AngelFlyImg = GameCanvas.loadImage("/VoHon/vh1_s4_angel_fly.png");
            vh1S4AngelAimImg = GameCanvas.loadImage("/VoHon/vh1_s4_angel_aim.png");
            vh1S4ArrowImg    = GameCanvas.loadImage("/VoHon/vh1_s4_arrow.png");
            vh1S4OrbImg      = GameCanvas.loadImage("/VoHon/vh1_s4_orb.png");
            vh1S4HitImg      = GameCanvas.loadImage("/VoHon/vh1_s4_hit.png");
            for (int i = 0; i < 24; i++)
                vh1DragonFrames[i] = GameCanvas.loadImage("/VoHon/vh1_s4_dragon_f" + i + ".png");
            for (int i = 0; i < 16; i++)
                vh1BreathFrames[i] = GameCanvas.loadImage("/VoHon/vh1_s4_breath_f" + i + ".png");
            for (int i = 0; i < 12; i++)
                vh1BoomFrames[i]   = GameCanvas.loadImage("/VoHon/vh1_s4_boom_f" + i + ".png");
        }

        private static void EnsureVh4S4ArtLoaded()
        {
            if (vh4S4ArtLoaded) return;
            vh4S4ArtLoaded = true;
            for (int i = 0; i < 4; i++)
            {
                vh4S4SummonFrames[i]    = GameCanvas.loadImage("/VoHon/vh4_s4_summon_f" + i + ".png");
                vh4S4RunFrames[i]       = GameCanvas.loadImage("/VoHon/vh4_s4_run_f" + i + ".png");
                vh4S4PunchDownFrames[i] = GameCanvas.loadImage("/VoHon/vh4_s4_punch_down_f" + i + ".png");
                vh4S4PunchUpFrames[i]   = GameCanvas.loadImage("/VoHon/vh4_s4_punch_up_f" + i + ".png");
            }
            vh4S4BindImg = GameCanvas.loadImage("/VoHon/vh4_s4_bind.png");
            vh4S4HitImg  = GameCanvas.loadImage("/VoHon/vh4_s4_hit.png");
        }

        private static void EnsureVh2S4ArtLoaded()
        {
            if (vh2S4ArtLoaded) return;
            vh2S4ArtLoaded = true;
            for (int i = 0; i < 4; i++)
            {
                vh2S4MorphFrames[i]   = GameCanvas.loadImage("/VoHon/vh2_s4_morph_f" + i + ".png");
                vh2S4DashFrames[i]    = GameCanvas.loadImage("/VoHon/vh2_s4_dash_f" + i + ".png");
                vh2S4SheatheFrames[i] = GameCanvas.loadImage("/VoHon/vh2_s4_sheathe_f" + i + ".png");
            }
            vh2S4SlashImg = GameCanvas.loadImage("/VoHon/vh2_s4_slash.png");
            vh2S4KengImg  = GameCanvas.loadImage("/VoHon/vh2_s4_keng.png");
            vh2S4HitImg   = GameCanvas.loadImage("/VoHon/vh2_s4_hit.png");
        }

        private static void EnsureVh3S4ArtLoaded()
        {
            if (vh3S4ArtLoaded) return;
            vh3S4ArtLoaded = true;
            vh3S4HammerImg    = GameCanvas.loadImage("/VoHon/vh3_s4_hammer.png");
            vh3S4HammerUltImg = GameCanvas.loadImage("/VoHon/vh3_s4_hammer_ult.png");
            vh3S4ArcImg       = GameCanvas.loadImage("/VoHon/vh3_s4_arc.png");
            vh3S4RingImg      = GameCanvas.loadImage("/VoHon/vh3_s4_ring_shatter.png");
            vh3S4HitImg       = GameCanvas.loadImage("/VoHon/vh3_s4_hit.png");
            vh3S4CraterImg    = GameCanvas.loadImage("/VoHon/vh3_s4_crater.png");
            vh3S4PillarImg    = GameCanvas.loadImage("/VoHon/vh3_s4_pillar.png");
        }

        private static void EnsureVh5S4ArtLoaded()
        {
            if (vh5S4ArtLoaded) return;
            vh5S4ArtLoaded = true;
            vh5S4WhiteTigerImg = GameCanvas.loadImage("/VoHon/vh5_s4_white_tiger.png");
            vh5S4ShadowCatImg  = GameCanvas.loadImage("/VoHon/vh5_s4_shadow_cat.png");
            for (int i = 0; i < 4; i++)
            {
                vh5S4UmFrames[i] = GameCanvas.loadImage("/VoHon/vh5_s4_um_f" + i + ".png");
            }
            vh5S4FusionRingImg = GameCanvas.loadImage("/VoHon/vh5_s4_fusion_ring.png");
            vh5S4ClawSlashImg  = GameCanvas.loadImage("/VoHon/vh5_s4_claw_slash.png");
            vh5S4BeamImg       = GameCanvas.loadImage("/VoHon/vh5_s4_beam.png");
            vh5S4HitImg        = GameCanvas.loadImage("/VoHon/vh5_s4_hit.png");
        }

        public static bool ApplyCharSkillMotion(Char c)
        {
            if (c == null) return false;
            VoHonSkillAnim sk;
            if (!activeSkills.TryGetValue((long)c.charID * 5 + 4, out sk)) return false;
            if (sk.voHonId != 3 || sk.evoTier != 4) return false;
            long el = mSystem.currentTimeMillis() - sk.startMs;
            if (el < 0L || el > 4950L)
            {
                if (sk.hmActive)
                {
                    sk.hmActive = false;
                    c.cy = sk.hmGroundY;
                    c.cvx = 0; c.cvy = 0;
                    c.statusMe = 1;
                    c.cf = 0;
                }
                return false;
            }
            if (!sk.hmActive)
            {
                sk.hmActive = true;
                sk.hmCurX = c.cx;
                sk.hmCurY = c.cy;
                sk.hmGroundY = c.cy;
                sk.hmCurDir = (c.cdir >= 0) ? 1 : -1;
                sk.hmCurCf = 17;
                sk.hmLastStrikeIdx = -1;
                sk.hmFromX = c.cx; sk.hmFromY = c.cy;
                sk.hmStandX = c.cx; sk.hmStandY = c.cy;
                sk.hmImpX = c.cx + sk.hmCurDir * 56; sk.hmImpY = c.cy;
                sk.hmHitMs = -9999L;
                sk.hmUltLanded = false;
                sk.hmUltLandMs = -9999L;
            }
            c.cx = sk.hmCurX;
            c.cy = sk.hmCurY;
            c.cdir = sk.hmCurDir;
            c.cf = sk.hmCurCf;
            c.cvx = 0;
            c.cvy = 0;
            c.currentMovePoint = null;
            return true;
        }

        public static bool IsCharHiddenBySkill(int charId)
        {
            VoHonSkillAnim sk;
            if (!activeSkills.TryGetValue((long)charId * 5 + 4, out sk)) return false;
            if (sk.voHonId != 2 || sk.evoTier != 4) return false;
            long el = mSystem.currentTimeMillis() - sk.startMs;
            return el >= 0L && el < 5150L;
        }

        public static bool TryGetCameraOverride(int charId, out int camX, out int camY)
        {
            camX = 0; camY = 0;
            VoHonSkillAnim sk;
            if (!activeSkills.TryGetValue((long)charId * 5 + 4, out sk)) return false;
            long el = mSystem.currentTimeMillis() - sk.startMs;
            if (sk.voHonId == 2 && sk.evoTier == 4 && sk.shActive && el >= 0L && el < 5150L)
            {
                camX = sk.shCamX;
                camY = sk.shCamY;
                return true;
            }
            if (sk.voHonId == 3 && sk.evoTier == 4 && sk.hmActive && el >= 0L && el < 4950L)
            {
                camX = sk.hmCurX;
                camY = sk.hmCurY;
                return true;
            }
            return false;
        }

        private static void EnsureVh5ArtLoaded()
        {
            if (vh5ArtLoaded) return;
            vh5ArtLoaded = true;
            vh5T1TigerImg = GameCanvas.loadImage("/VoHon/vh5_t1_tiger.png");
            vh5T2TigerImg = GameCanvas.loadImage("/VoHon/vh5_t2_tiger.png");
            vh5T3KingImg  = GameCanvas.loadImage("/VoHon/vh5_t3_king.png");
            vh5ClawImg    = GameCanvas.loadImage("/VoHon/vh5_claw.png");
            vh5RoarImg    = GameCanvas.loadImage("/VoHon/vh5_roar.png");
            vh5AuraImg      = GameCanvas.loadImage("/VoHon/vh5_aura.png");
            vh5S1BeamImg    = GameCanvas.loadImage("/VoHon/vh5_s1_beam.png");
            vh5S2MeteorImg  = GameCanvas.loadImage("/VoHon/vh5_s2_meteor.png");
            vh5S2ExplodeImg = GameCanvas.loadImage("/VoHon/vh5_s2_explode.png");
            vh5S3DevourImg  = GameCanvas.loadImage("/VoHon/vh5_s3_devour.png");
        }

        public static void SetCharVoHon(int charId, int voHonId, int soulLevel)
        {
            VoHonState st;
            if (!charVoHones.TryGetValue(charId, out st))
            {
                st = new VoHonState();
                charVoHones[charId] = st;
            }
            st.voHonId = voHonId;
            st.soulLevel = soulLevel;
            Char me = Char.myCharz();
            if (me != null && charId == me.charID)
            {
                ZeusVoHonScr.myVoHonId = voHonId;
                ZeusVoHonScr.mySoulLevel = soulLevel;
            }
        }

        public static void onSyncMapChar(Message msg)
        {
            try
            {
                int charId = msg.reader().readInt();
                int voHonId = msg.reader().readByte();
                int soulLevel = msg.reader().readByte();
                SetCharVoHon(charId, voHonId, soulLevel);
            }
            catch (Exception) { }
        }

        public static void onVoHonSkill(Message msg)
        {
            try
            {
                int charId = msg.reader().readInt();
                int vhId = msg.reader().readByte();
                int evoTier = msg.reader().readByte();
                int waveCount = msg.reader().readByte();
                int streamsPerWave = msg.reader().readByte();
                bool isCuuBao = msg.reader().readByte() != 0;
                int tx = msg.reader().readShort();
                int ty = msg.reader().readShort();
                int targetType = 0;
                int targetId = -1;
                if (msg.reader().available() >= 5)
                {
                    targetType = msg.reader().readByte();
                    targetId = msg.reader().readInt();
                }

                VoHonSkillAnim anim = new VoHonSkillAnim();
                anim.charId = charId;
                anim.voHonId = vhId;
                anim.evoTier = (evoTier >= 1 && evoTier <= 4) ? evoTier : 1;
                anim.waveCount = (waveCount > 0) ? waveCount : 1;
                anim.streamsPerWave = streamsPerWave;
                anim.isCuuBao = isCuuBao;
                anim.tx = tx;
                anim.ty = ty;
                anim.targetType = targetType;
                anim.targetId = targetId;
                anim.startX = -1;
                anim.startY = -1;
                anim.lastShockPhase = -1;
                anim.startMs = mSystem.currentTimeMillis();
                ZeusSkillBannerVfx.SpawnVoHonTitle(charId, vhId, anim.evoTier, isCuuBao, tx, ty);
                Char meSfx = Char.myCharz();
                ZeusSfx.PlayVoHonSkill(vhId, anim.evoTier, meSfx != null && meSfx.charID == charId);
                if (activeSkills.Count > 32)
                {
                    List<long> stale = new List<long>();
                    foreach (var pair in activeSkills)
                        if (anim.startMs - pair.Value.startMs > 25000) stale.Add(pair.Key);
                    foreach (long key in stale) activeSkills.Remove(key);
                }
                activeSkills[(long)charId * 5 + anim.evoTier] = anim;
            }
            catch (Exception) { }
        }

        public static void onAbsorbCeremony(Message msg)
        {
            try
            {
                int charId = msg.reader().readInt();
                int slotIdx = msg.reader().readByte();
                int tier = msg.reader().readByte();
                bool success = msg.reader().readByte() != 0;

                AbsorbAnim anim = new AbsorbAnim();
                anim.charId = charId;
                anim.slotIdx = slotIdx;
                anim.tier = tier;
                anim.success = success;
                anim.startMs = mSystem.currentTimeMillis();
                activeAbsorbs[charId] = anim;

                Char me = Char.myCharz();
                if (me != null && me.charID == charId)
                {
                    try
                    {
                        if (GameCanvas.menu != null)
                        {
                            GameCanvas.menu.showMenu = false;
                        }
                        if (GameCanvas.panel != null)
                        {
                            GameCanvas.panel.isShow = false;
                            GameCanvas.panel.hide();
                        }
                        if (GameCanvas.panel2 != null)
                        {
                            GameCanvas.panel2.isShow = false;
                            GameCanvas.panel2.hide();
                        }
                        if (GameCanvas.currentScreen != GameScr.gI())
                        {
                            GameScr.gI().switchToMe();
                        }
                    }
                    catch (Exception) { }
                }
            }
            catch (Exception) { }
        }

        // ==================== COMBAT VFX PRIMITIVES ====================

        private static void TriggerShockOnce(Char c, VoHonSkillAnim sk, int phaseId, int strength)
        {
            if (sk.lastShockPhase == phaseId) return;
            sk.lastShockPhase = phaseId;
            Char me = Char.myCharz();
            if (me != null && (me.charID == c.charID || System.Math.Abs(me.cx - c.cx) < 420))
            {
                if (GameScr.shock_scr < strength) GameScr.shock_scr = strength;
            }
        }

        private static bool ResolveLiveTarget(Char c, VoHonSkillAnim sk, out int outX, out int outY)
        {
            int charDir = (c.cdir == 0) ? 1 : c.cdir;
            try
            {
                Char me = Char.myCharz();
                if (sk.targetType == 2 && me != null && sk.targetId == me.charID && c != me && !me.isDie && me.cHP > 0)
                {
                    outX = sk.tx = me.cx;
                    outY = sk.ty = me.cy - 26;
                    return true;
                }
                if (sk.targetType == 1 && sk.targetId >= 0 && GameScr.vMob != null)
                {
                    for (int i = 0; i < GameScr.vMob.size(); i++)
                    {
                        Mob m = (Mob)GameScr.vMob.elementAt(i);
                        if (m != null && m.mobId == sk.targetId && !m.isDie && m.status != 0 && m.status != 1 && m.hp > 0)
                        {
                            outX = m.x;
                            outY = m.y - 20;
                            sk.tx = outX;
                            sk.ty = outY;
                            return true;
                        }
                    }
                }
                else if (sk.targetType == 2 && sk.targetId != 0 && sk.targetId != -1 && GameScr.vCharInMap != null)
                {
                    for (int i = 0; i < GameScr.vCharInMap.size(); i++)
                    {
                        Char ch = (Char)GameScr.vCharInMap.elementAt(i);
                        if (ch != null && ch.charID == sk.targetId && !ch.isDie && ch.cHP > 0)
                        {
                            outX = ch.cx;
                            outY = ch.cy - 26;
                            sk.tx = outX;
                            sk.ty = outY;
                            return true;
                        }
                    }
                }

                // Neu muc tieu cu da chet hoac chua co -> tu khoa muc tieu song gan nhat trong 600px
                int bestDist = 600;
                bool found = false;
                int bx = 0, by = 0;
                if (GameScr.vCharInMap != null)
                {
                    for (int i = 0; i < GameScr.vCharInMap.size(); i++)
                    {
                        Char ch = (Char)GameScr.vCharInMap.elementAt(i);
                        if (ch == null || ch.charID == c.charID || ch.isDie || ch.cHP <= 0) continue;
                        if (ch.charID < 0 && ch.clanID == -100) continue; // bo qua pet mini
                        bool isBossOrEnemy = (ch.cTypePk == 5 || ch.cTypePk == 3);
                        if (!isBossOrEnemy) continue;
                        int dx = ch.cx - c.cx;
                        int dy = ch.cy - c.cy;
                        int d = (int)System.Math.Sqrt(dx * dx + dy * dy);
                        if (d < bestDist)
                        {
                            bestDist = d;
                            bx = ch.cx;
                            by = ch.cy - 26;
                            sk.targetType = 2;
                            sk.targetId = ch.charID;
                            found = true;
                        }
                    }
                }
                if (!found && GameScr.vMob != null)
                {
                    for (int i = 0; i < GameScr.vMob.size(); i++)
                    {
                        Mob m = (Mob)GameScr.vMob.elementAt(i);
                        if (m == null || m.isDie || m.status == 0 || m.status == 1 || m.hp <= 0) continue;
                        int dx = m.x - c.cx;
                        int dy = m.y - c.cy;
                        int d = (int)System.Math.Sqrt(dx * dx + dy * dy);
                        if (d < bestDist)
                        {
                            bestDist = d;
                            bx = m.x;
                            by = m.y - 20;
                            sk.targetType = 1;
                            sk.targetId = m.mobId;
                            found = true;
                        }
                    }
                }
                if (found)
                {
                    outX = bx;
                    outY = by;
                    sk.tx = bx;
                    sk.ty = by;
                    return true;
                }
            }
            catch (Exception) { }

            outX = (sk.tx >= 0) ? sk.tx : (c.cx + charDir * 175);
            outY = (sk.ty >= 0) ? sk.ty : (c.cy - 24);
            return false;
        }

        private static int CollectNearestEnemies(Char c, int maxCount, int maxDist, int[] outXs, int[] outYs)
        {
            List<int[]> list = new List<int[]>();
            try
            {
                if (GameScr.vCharInMap != null)
                {
                    for (int i = 0; i < GameScr.vCharInMap.size(); i++)
                    {
                        Char ch = (Char)GameScr.vCharInMap.elementAt(i);
                        if (ch == null || ch.charID == c.charID || ch.isDie || ch.cHP <= 0) continue;
                        if (ch.charID < 0 && ch.clanID == -100) continue;
                        if (ch.cTypePk != 5 && ch.cTypePk != 3) continue;
                        int dx = ch.cx - c.cx;
                        int dy = ch.cy - c.cy;
                        int d = (int)System.Math.Sqrt(dx * dx + dy * dy);
                        if (d <= maxDist)
                        {
                            list.Add(new int[] { d, ch.cx, ch.cy - 26 });
                        }
                    }
                }
                if (GameScr.vMob != null)
                {
                    for (int i = 0; i < GameScr.vMob.size(); i++)
                    {
                        Mob m = (Mob)GameScr.vMob.elementAt(i);
                        if (m == null || m.isDie || m.status == 0 || m.status == 1 || m.hp <= 0) continue;
                        int dx = m.x - c.cx;
                        int dy = m.y - c.cy;
                        int d = (int)System.Math.Sqrt(dx * dx + dy * dy);
                        if (d <= maxDist)
                        {
                            list.Add(new int[] { d, m.x, m.y - 20 });
                        }
                    }
                }
                list.Sort((a, b) => a[0].CompareTo(b[0]));
            }
            catch (Exception) { }

            int cnt = System.Math.Min(maxCount, list.Count);
            for (int i = 0; i < cnt; i++)
            {
                outXs[i] = list[i][1];
                outYs[i] = list[i][2];
            }
            return cnt;
        }

        private static void DrawEllipseRing(mGraphics g, int cx, int cy, int rx, int ry, int col, float alpha, int segs, double rotRad)
        {
            if (rx <= 1 || ry <= 1 || alpha <= 0.01f) return;
            g.setColor(col, alpha);
            double step = 6.2831853 / segs;
            int px = cx + (int)(System.Math.Cos(rotRad) * rx);
            int py = cy + (int)(System.Math.Sin(rotRad) * ry);
            for (int i = 1; i <= segs; i++)
            {
                double a = rotRad + i * step;
                int nx = cx + (int)(System.Math.Cos(a) * rx);
                int ny = cy + (int)(System.Math.Sin(a) * ry);
                g.drawLine(px, py, nx, ny);
                px = nx;
                py = ny;
            }
        }

        private static void DrawThickBeam(mGraphics g, int x0, int y0, int x1, int y1, int halfW, int outerCol, int coreCol, float alpha)
        {
            if (alpha <= 0.01f) return;
            g.setColor(outerCol, alpha * 0.65f);
            for (int k = -halfW; k <= halfW; k++)
            {
                g.drawLine(x0, y0 + k, x1, y1 + k);
                g.drawLine(x0 + k, y0, x1 + k, y1);
            }
            g.setColor(coreCol, System.Math.Min(1.0f, alpha * 0.98f));
            g.drawLine(x0, y0, x1, y1);
        }

        private static void DrawSlashMark(mGraphics g, int cx, int cy, int halfLen, double angRad, int outerCol, int coreCol, float alpha)
        {
            if (alpha <= 0.01f || halfLen <= 2) return;
            double dx = System.Math.Cos(angRad) * halfLen;
            double dy = System.Math.Sin(angRad) * halfLen;
            int x0 = cx - (int)dx;
            int y0 = cy - (int)dy;
            int x1 = cx + (int)dx;
            int y1 = cy + (int)dy;
            DrawThickBeam(g, x0, y0, x1, y1, 2, outerCol, coreCol, alpha);
        }

        private static void DrawClawTriple(mGraphics g, int cx, int cy, int len, double baseAng, int outerCol, int coreCol, float alpha)
        {
            double nx = -System.Math.Sin(baseAng);
            double ny = System.Math.Cos(baseAng);
            for (int k = -1; k <= 1; k++)
            {
                int ox = (int)(nx * k * 11.0);
                int oy = (int)(ny * k * 11.0);
                int l = (k == 0) ? len : (int)(len * 0.82);
                DrawSlashMark(g, cx + ox, cy + oy, l, baseAng, outerCol, coreCol, alpha);
            }
        }

        private static void DrawImpactBurst(mGraphics g, int x, int y, int r, int rays, int seed, int outerCol, int coreCol, float alpha)
        {
            if (alpha <= 0.01f || r <= 2) return;
            for (int i = 0; i < rays; i++)
            {
                double ang = (6.2831853 * i / rays) + (seed * 0.37);
                double len = r * (0.65 + 0.35 * System.Math.Abs(System.Math.Sin(seed + i * 2.1)));
                int ex = x + (int)(System.Math.Cos(ang) * len);
                int ey = y + (int)(System.Math.Sin(ang) * len);
                g.setColor(outerCol, alpha * 0.85f);
                g.drawLine(x, y, ex, ey);
                g.drawLine(x + 1, y, ex + 1, ey);
                int mx = x + (int)(System.Math.Cos(ang) * len * 0.55);
                int my = y + (int)(System.Math.Sin(ang) * len * 0.55);
                g.setColor(coreCol, System.Math.Min(1.0f, alpha));
                g.drawLine(x, y, mx, my);
            }
            int cr = System.Math.Max(3, r / 4);
            g.setColor(coreCol, alpha * 0.9f);
            g.fillRect(x - cr / 2, y - cr / 2, cr, cr);
        }

        private static void DrawJaggedBolt(mGraphics g, int x0, int y0, int x1, int y1, int seed, int outerCol, int innerCol, int width)
        {
            int segs = 9;
            int px = x0, py = y0;
            for (int i = 1; i <= segs; i++)
            {
                double t = (double)i / segs;
                int nx = x0 + (int)((x1 - x0) * t);
                int ny = y0 + (int)((y1 - y0) * t);
                if (i < segs)
                {
                    int jitter = (int)(System.Math.Sin(seed * 1.7 + i * 3.1) * 14.0);
                    nx += jitter;
                }
                if (nx == px) nx += 1;
                if (ny == py) ny += 1;

                g.setColor(outerCol, 0.85f);
                for (int w = -width; w <= width; w++)
                {
                    g.drawLine(px + w, py, nx + w, ny);
                }
                g.setColor(innerCol, 0.98f);
                g.drawLine(px, py, nx, ny);
                px = nx;
                py = ny;
            }
        }

        // ==================== 5 VO HON x 3 BAC: COMBAT SKILL VFX ====================

        // The server resolves one live enemy per wave and broadcasts changes on 126/18.
        public static void OnSkillTarget(Message msg)
        {
            int owner = msg.reader().readInt(), tier = msg.reader().readByte();
            int kind = msg.reader().readByte(), id = msg.reader().readInt();
            int x = msg.reader().readShort(), y = msg.reader().readShort();
            VoHonSkillAnim sk;
            if (tier < 1 || tier > 4 || !activeSkills.TryGetValue((long)owner * 5 + tier, out sk)) return;
            sk.targetType = kind;
            sk.targetId = id;
            if (x >= 0 && y >= 0) { sk.tx = x; sk.ty = y; }
        }

        // Cache formation geometry and impact points per cast. No per-frame lists or textures.
        private class SwordStorm
        {
            public const int Count = 50, WaveSize = 5, FirstHit = 1000, Gap = 350, Dive = 285;
            public const int LastHit = FirstHit + (Count / WaveSize - 1) * Gap;
            public const int End = LastHit + 550;
            private struct Blade
            {
                public double x, y, ax, ay, bx, by, size;
                public int arrive, delay, hit, color;
            }
            private readonly Blade[] blades = new Blade[Count];
            private readonly int[] hitX = new int[Count / WaveSize], hitY = new int[Count / WaveSize];
            private readonly bool[] locked = new bool[Count / WaveSize];
            private static readonly double[] spine = { .48, .49, .49, .395, .56, .405 };
            private double aimX, aimY;
            private long lastTime = -1;

            public SwordStorm(int x, int y)
            {
                aimX = x;
                aimY = y;
                double width = System.Math.Max(160, GameCanvas.w), height = System.Math.Max(140, GameCanvas.h);
                double span = System.Math.Min(177, width * .405);
                double middle = System.Math.Max(GameScr.cmx + span + 14, System.Math.Min(GameScr.cmx + width - span - 14, x));
                double room = System.Math.Min(217, System.Math.Max(94, y - GameScr.cmy - 12));
                double gap = System.Math.Min(31, (room - 48) / 5.0);
                double top = System.Math.Max(GameScr.cmy + 22, y - room + 16);
                for (int i = 0; i < Count; i++)
                {
                    int wave = i / WaveSize, row = i % WaveSize;
                    int col = (wave * 7 + row * 3) % 10;
                    double u = (col - 4.5 + ((row & 1) == 0 ? -.18 : .18)) / 4.7;
                    double theta = i * 2.3999632297; // golden angle: interleave all quadrants
                    double radius = System.Math.Min(430, width * .52) + (i % 7) * 9;
                    double dx = radius * System.Math.Cos(theta), dy = radius * .72 * System.Math.Sin(theta);
                    double turn = (row % 2 == 0 ? 1 : -1) * .42;
                    Blade b = new Blade();
                    b.x = middle + u * span * (1 - row * .055);
                    b.y = top + row * gap + u * u * gap * .96;
                    b.ax = middle + dx - b.x;
                    b.ay = top + gap * 2 + dy - b.y;
                    b.bx = b.ax * .4 - dy * turn;
                    b.by = b.ay * .4 + dx * turn;
                    b.size = System.Math.Min(43, System.Math.Max(22, gap * 1.34)) + (i % 3) - 1;
                    b.delay = (i * 47) % 135;
                    b.arrive = 345 + (i * 29) % 110;
                    b.hit = FirstHit + wave * Gap;
                    b.color = (wave + row * 5) % 6;
                    blades[i] = b;
                }
            }

            public void Paint(mGraphics g, Char owner, VoHonSkillAnim sk, long ms, int tx, int ty)
            {
                // Ease the turn when a new target is announced. Always land on the server point.
                double follow = lastTime < 0 ? 1 : 1 - System.Math.Exp(-System.Math.Max(0L, ms - lastTime) / 62.0);
                aimX += (tx - aimX) * follow;
                aimY += (ty - aimY) * follow;
                lastTime = ms;
                for (int wave = 0; wave < Count / WaveSize; wave++)
                {
                    long since = ms - FirstHit - wave * Gap;
                    if (since > 320 && locked[wave]) continue;
                    if (!locked[wave])
                    {
                        hitX[wave] = tx;
                        hitY[wave] = ty;
                        locked[wave] = since >= 0;
                    }
                    if (since > 320) continue;
                    for (int row = 0; row < WaveSize; row++)
                    {
                        int i = wave * WaveSize + row;
                        Blade b = blades[i];
                        if (ms < b.delay || since > 158) continue;
                        Image sword = GetColorSwordImg(b.color);
                        if (sword == null) continue;
                        double x = b.x, y = b.y;
                        double t = System.Math.Min(1, (ms - b.delay) / (double)(b.arrive - b.delay));
                        double v = 1 - t;
                        // Quadratic approach, derivative gives the direction through the curve.
                        x += v * v * b.ax + 2 * t * v * b.bx;
                        y += v * v * b.ay + 2 * t * v * b.by;
                        double heading = System.Math.Atan2(v * (b.by - b.ay) - t * b.by, v * (b.bx - b.ax) - t * b.bx);
                        double turn = System.Math.Min(1, System.Math.Max(0, (ms - b.arrive) / 134.0));
                        turn = turn * turn * (3 - 2 * turn);
                        double p = System.Math.Min(1, System.Math.Max(0, 1 + since / (double)Dive));
                        double fly = p * (.26 + .74 * p);
                        double sway = System.Math.Sin((System.Math.Min(ms, b.hit - Dive) - b.arrive) * .006 + i) * 2.1 * turn;
                        y += sway;
                        double lockOn = p * p;
                        double endX = aimX + (hitX[wave] - aimX) * lockOn + (row - 2) * 5;
                        double endY = aimY + (hitY[wave] - aimY) * lockOn + 6 + (row % 2) * 4;
                        double bend = (row - 2) * 6;
                        double dx = endX - b.x, dy = endY - y;
                        double diveAngle = System.Math.Atan2(dy * (.63 + .74 * fly), dx + bend * (1 - 2 * fly));
                        double delta = diveAngle - heading;
                        heading += turn * System.Math.Atan2(System.Math.Sin(delta), System.Math.Cos(delta));
                        double vx = System.Math.Cos(heading), vy = System.Math.Sin(heading);
                        x += fly * (dx + bend * (1 - fly));
                        y += fly * dy * (.63 + .37 * fly);
                        double size = b.size * (.7 + .3 * t + .25 * p);
                        double opacity = since > 0 ? 1 - since / 159.0 : System.Math.Min(1, t * 5);
                        double pivot = .5 + .42 * fly;
                        if (p > 0 && p < 1)
                        {
                            double trail = size * (.26 + p * .38);
                            g.drawSkill(sword, x - vx * trail, y - vy * trail, size, size, vx, vy, sword == swImgs[b.color] ? 0 : (sword == GetVoHonImg(2) ? -90 : 0), .32, pivot, spine[b.color]);
                        }
                        g.drawSkill(sword, x, y, size, size, vx, vy, sword == swImgs[b.color] ? 0 : (sword == GetVoHonImg(2) ? -90 : 0), opacity, pivot, spine[b.color]);
                    }
                    if (since < 0) continue;
                    double burst = since / 320.0;
                    double sz = 46 + 54 * burst;
                    g.drawSkill(vh2S1HitImg, hitX[wave], hitY[wave], sz, sz, 1, 0, wave * 37, 1 - burst);
                    TriggerShockOnce(owner, sk, 120 + wave, wave == 9 ? 6 : 2);
                }
                if (ms >= LastHit)
                {
                    double t = (ms - LastHit) / (double)(End - LastHit);
                    double sz = 90 + 118 * t;
                    g.drawSkill(vh2S3ImpactImg, hitX[9], hitY[9], sz, sz, 1, 0, 0, 1 - t);
                }
            }
        }

        private static void PaintVoHonSkill(mGraphics g, Char c, long now)
        {
            VoHonSkillAnim sk;
            for (int tier = 1; tier <= 4; tier++)
            {
                long key = (long)c.charID * 5 + tier;
                if (activeSkills.TryGetValue(key, out sk))
                    PaintCast(g, c, now, key, sk);
            }
        }

        private static void PaintCast(mGraphics g, Char c, long now, long castKey, VoHonSkillAnim sk)
        {
            if (c.isDie || now - sk.startMs > 25000) { activeSkills.Remove(castKey); return; }
            long elapsed = now - sk.startMs;

            int vhId = sk.voHonId;
            if (vhId < 1 || vhId > 5) return;

            if (sk.startX < 0)
            {
                sk.startX = c.cx;
                sk.startY = c.cy - 24;
            }

            int cx = c.cx;
            int cy = c.cy;
            int charDir = (c.cdir == 0) ? 1 : c.cdir;
            int tick = (int)(elapsed / 40L);

            int targetX, targetY;
            bool hasLiveEnemy = ResolveLiveTarget(c, sk, out targetX, out targetY);

            // =========================================================================
            // 1. THAT BAO / CUU BAO LUU LY THAP (V16 - 100% ANH VE SPRITE, KHONG VFX CODE):
            //    - Bac 1: That Bao Luu Ly Thap (7 tang ngoc luc bao + vang kim)
            //    - Bac 2: That Bao Quang Hoa (7 tang pha le cau vong + 7 bao chau)
            //    - Bac 3: Cuu Bao Luu Ly Thap (9 tang toi thuong vang tim + 9 bao chau)
            // =========================================================================
            // =========================================================================
            // 1D. CUU BAO LUU LY THAP — SKILL 4 (FLUID V2): KIM SAC THAN LONG PHAN THIEN
            //     24-frame Rong uon luon/gam khoa vi tri tren troi + 16-frame Lua cuon chay
            //     + 12-frame Vu no ghim co dinh tai diem cham (tuyet doi khong giat/nhay ca tung)
            // =========================================================================
            if (vhId == 1 && sk.evoTier == 4)
            {
                long totalDur = 5800L;
                if (elapsed > totalDur) { activeSkills.Remove(castKey); return; }
                EnsureVh1ArtLoaded();
                EnsureVh1S4ArtLoaded();

                // Gom cac muc tieu trong map (ban kinh 920px)
                int[] eXs = new int[20];
                int[] eYs = new int[20];
                int enemyCount = CollectNearestEnemies(c, 20, 920, eXs, eYs);

                // KHOA VI TRI & HUONG MAT RONG 1 LAN DUY NHAT LUC VUA CAST (khong nhay theo quai)
                if (!sk.dragonLocked)
                {
                    sk.dragonLocked = true;
                    sk.dragonLockX = cx;
                    sk.dragonLockY = cy - 156;
                    sk.dragonMirror = (charDir < 0);
                    if (enemyCount > 0)
                    {
                        double avgEx = 0;
                        for (int ei = 0; ei < enemyCount; ei++) avgEx += eXs[ei];
                        avgEx /= enemyCount;
                        sk.dragonMirror = (avgEx < cx);
                    }
                }

                double dragonX = sk.dragonLockX;
                double dragonY = sk.dragonLockY;
                bool dragonMirror = sk.dragonMirror;

                // Cot sang mo cong troi (0..1150ms)
                if (vh1PillarImg != null && elapsed < 1150L)
                {
                    double pA = (elapsed < 280L) ? (elapsed / 280.0) : System.Math.Max(0.0, 1.0 - (elapsed - 280.0) / 870.0);
                    g.drawSkill(vh1PillarImg, dragonX, dragonY + 45, 130 + pA * 55, 340, 1, 0, 0, pA * 0.88);
                }

                // Alpha xuat hien / tan bien muot (khong co gian/nhay)
                double dAlpha = 1.0;
                if (elapsed < 380L) dAlpha = elapsed / 380.0;
                else if (elapsed > 5100L) dAlpha = System.Math.Max(0.0, 1.0 - (elapsed - 5100.0) / 700.0);

                // Toa do mieng rong do chinh xac tung frame (khong bao gio phun tu nguc!)
                int dfi = System.Math.Min(23, (int)(elapsed * 24L / totalDur));
                double[] mouthOffX = { 0.27, 0.27, 0.26, 0.26, 0.26, 0.24, 0.22, 0.19, 0.16, 0.11, 0.07, 0.02, -0.02, -0.03, -0.03, -0.03, -0.03, -0.03, -0.02, 0.06, 0.14, 0.20, 0.24, 0.26 };
                double[] mouthOffY = { -0.24, -0.24, -0.24, -0.25, -0.25, -0.23, -0.20, -0.19, -0.18, -0.20, -0.22, -0.24, -0.25, -0.24, -0.24, -0.24, -0.24, -0.24, -0.24, -0.22, -0.20, -0.19, -0.18, -0.18 };
                double mouthX = dragonX + (dragonMirror ? -mouthOffX[dfi] : mouthOffX[dfi]) * 286.0;
                double mouthY = dragonY + mouthOffY[dfi] * 162.0;

                // Ve Kim Sac Than Long 24 frame TRUOC luong lua de lua phun ra phia truoc ham rong
                Image drgImg = vh1DragonFrames[dfi];
                if (drgImg != null && dAlpha > 0.02)
                {
                    g.drawSkill(drgImg, dragonX, dragonY, 286, 162, 1, 0, 0, dAlpha, .5, .5, dragonMirror);
                }

                // 4 dot khe lua khop server (1850 / 2500 / 3150 / 3800ms -> phun tu 1550 / 2200 / 2850 / 3500ms)
                long[] breathStart = { 1550L, 2200L, 2850L, 3500L };
                const long BREATH_DUR = 600L;
                const long BOOM_DUR   = 650L;

                int breathFrameIdx = (int)((elapsed / 45L) % 16L);
                Image breathImg = vh1BreathFrames[breathFrameIdx];

                for (int w = 0; w < 4; w++)
                {
                    long dtW = elapsed - breathStart[w];
                    if (dtW < 0L || dtW > BREATH_DUR + BOOM_DUR) continue;

                    // Chot toa do diem cham 1 LAN duy nhat khi bat dau dot lua -> lua & vu no khong giat!
                    if (!sk.boomWaveInit[w])
                    {
                        sk.boomWaveInit[w] = true;
                        int cnt = (enemyCount > 0) ? System.Math.Min(10, enemyCount) : 5;
                        sk.boomWaveCount[w] = cnt;
                        for (int k = 0; k < cnt; k++)
                        {
                            if (enemyCount > 0)
                            {
                                int ei = (k + w * 2) % enemyCount;
                                sk.boomHitX[w, k] = eXs[ei];
                                sk.boomHitY[w, k] = eYs[ei];
                            }
                            else
                            {
                                sk.boomHitX[w, k] = (int)(dragonX + (dragonMirror ? -1 : 1) * (95.0 + k * 58.0));
                                sk.boomHitY[w, k] = (int)(dragonY + 168.0);
                            }
                        }
                    }

                    int hitCnt = sk.boomWaveCount[w];

                    // Luong Long Tuc 16 frame cuon chay noi tu mieng rong -> diem cham
                    if (dtW <= BREATH_DUR && breathImg != null)
                    {
                        double bp = (double)dtW / (double)BREATH_DUR;
                        double bAlpha = (bp < 0.16) ? (bp / 0.16) : ((bp > 0.78) ? (1.0 - (bp - 0.78) / 0.22) : 1.0);
                        double reach = System.Math.Min(1.0, bp / 0.30);
                        for (int k = 0; k < hitCnt; k++)
                        {
                            double txB = sk.boomHitX[w, k];
                            double tyB = sk.boomHitY[w, k];
                            double dx = txB - mouthX;
                            double dy = tyB - mouthY;
                            double dist = System.Math.Sqrt(dx * dx + dy * dy);
                            if (dist < 28.0) dist = 28.0;
                            double curLen = dist * reach;
                            double midX = mouthX + dx * (reach * 0.5);
                            double midY = mouthY + dy * (reach * 0.5);
                            double thick = 52.0 + System.Math.Sin(bp * 3.14159) * 24.0;
                            g.drawSkill(breathImg, midX, midY, curLen, thick, dx, dy, 0, bAlpha * 0.96);
                        }
                    }

                    // Vu no Long Hoa 12 frame GHIM CO DINH tai diem cham (khop moc damage server +250ms)
                    if (dtW >= 240L)
                    {
                        long boomEl = dtW - 240L;
                        if (boomEl < BOOM_DUR)
                        {
                            TriggerShockOnce(c, sk, 60 + w, (w == 3) ? 10 : 6);
                            int bfi = System.Math.Min(11, (int)(boomEl * 12L / BOOM_DUR));
                            Image boomImg = vh1BoomFrames[bfi];
                            if (boomImg != null)
                            {
                                double bAlpha = (boomEl > BOOM_DUR - 140L) ? System.Math.Max(0.0, (double)(BOOM_DUR - boomEl) / 140.0) : 1.0;
                                for (int k = 0; k < hitCnt; k++)
                                {
                                    g.drawSkill(boomImg, sk.boomHitX[w, k], sk.boomHitY[w, k] - 12, 152, 152, 1, 0, 0, bAlpha);
                                }
                            }
                        }
                    }
                }



                if (elapsed < 4800L)
                {
                    mFont.tahoma_7b_yellow.drawString(g, "CỬU BẢO KIM LONG PHẦN THIÊN!", (int)dragonX, (int)(dragonY - 86), mFont.CENTER);
                }
                return;
            }

            // 1C. KY NANG 3 (KE THUA KY NANG 4 CU): CUU BAO 9 TANG + 9 THIEN THAN BAN 3 LOAT TEN
            if (vhId == 1 && sk.evoTier == 3)
            {
                long totalDur = 6400L;
                if (elapsed > totalDur) { activeSkills.Remove(castKey); return; }
                EnsureVh1S4ArtLoaded();

                // 1. Cuu Bao Luu Ly Thap xoay 3D phia sau nhan vat (khong dung do)
                int towerX = cx - charDir * 36;
                int towerBaseY = cy + 6;
                double towerAlpha = 1.0;
                double towerScale = 1.0;
                int towerRise = 0;
                if (elapsed < 550L)
                {
                    double p = (double)elapsed / 550.0;
                    double ease = 1.0 - (1.0 - p) * (1.0 - p);
                    towerAlpha = ease;
                    towerScale = 0.55 + 0.45 * ease;
                    towerRise = (int)((1.0 - ease) * 34.0);
                }
                else if (elapsed >= 5450L)
                {
                    double p = System.Math.Min(1.0, (double)(elapsed - 5450L) / 850.0);
                    towerAlpha = System.Math.Max(0.0, 1.0 - p);
                    towerScale = 1.0 - 0.25 * p;
                }

                int tw = (int)(152.0 * towerScale);
                int th = (int)(224.0 * towerScale);
                int bob = (int)(System.Math.Sin(elapsed * 0.0045) * 4.0);
                int towerCenterY = towerBaseY - th / 2 + towerRise + bob;

                int tf = (int)((elapsed / 95L) % 8L);
                Image tFrame = vh1S4TowerFrames[tf];
                if (tFrame == null)
                {
                    for (int fi = 0; fi < 8; fi++) if (vh1S4TowerFrames[fi] != null) { tFrame = vh1S4TowerFrames[fi]; break; }
                }
                if (tFrame != null && towerAlpha > 0.01)
                {
                    g.drawSkill(tFrame, towerX, towerCenterY, tw, th, 1, 0, 0, towerAlpha);
                }

                // Gom tat ca muc tieu song tren man hinh (Quai + Boss + PvP dich trong 620px)
                int[] eXs = new int[24];
                int[] eYs = new int[24];
                int enemyCount = CollectNearestEnemies(c, 24, 620, eXs, eYs);

                // Cac moc ban 3 loat ten: 2850ms, 3500ms, 4150ms (bay 260ms -> cham dich 3110/3760/4410ms khop server)
                long[] fireMs = { 2850L, 3500L, 4150L };
                const long ARROW_FLIGHT = 260L;

                // 2. 9 Thien Than Cam Cung bay ra tu 9 tang thap -> luon xoay vong -> giuong cung ban 3 loat -> hoa anh sang thu ve thap
                double[] angelX = new double[9];
                double[] angelY = new double[9];
                bool[] angelMirror = new bool[9];

                for (int i = 0; i < 9; i++)
                {
                    // Toa do tang thu i (0 = tang 1 duoi -> 8 = tang 9 dinh)
                    double tierX = towerX;
                    double tierY = towerCenterY + (th * 0.34) - i * (th * 0.085);
                    long emergeStart = 220L + i * 55L;
                    long emergeEnd = emergeStart + 560L;
                    if (elapsed < emergeStart) continue;

                    // Quyet dinh vi tri luon xoay vong 3D (elip quanh thap/nhan vat)
                    double baseAng = i * (6.2831853 / 9.0);
                    double orbitSpd = (i % 2 == 0) ? 0.0029 : -0.0025;
                    double orbAng = baseAng + (elapsed - emergeStart) * orbitSpd;
                    double radX = 82.0 + (i % 3) * 28.0;
                    double radY = 36.0 + (i % 3) * 14.0;
                    double orbX = towerX + System.Math.Cos(orbAng) * radX;
                    double orbY = towerCenterY - 12.0 + System.Math.Sin(orbAng) * radY - (i - 4) * 9.0;

                    // Vi tri dan doi hinh vong cung tren cao khi giuong cung nham ban
                    double aimSpan = -2.55 + (i / 8.0) * 1.96; // vong cung phia tren thap (-146 deg -> -34 deg)
                    double aimX = towerX + System.Math.Cos(aimSpan) * 118.0;
                    double aimY = towerCenterY - 26.0 + System.Math.Sin(aimSpan) * 76.0 + System.Math.Sin(elapsed * 0.007 + i) * 3.0;

                    double ax = orbX;
                    double ay = orbY;
                    double aAlpha = 1.0;
                    bool isAiming = false;
                    bool mirror = false;

                    if (elapsed < emergeEnd)
                    {
                        // Pha 1: Bay ra tu tang thu i cua thap
                        double p = (double)(elapsed - emergeStart) / (double)(emergeEnd - emergeStart);
                        double ease = 1.0 - (1.0 - p) * (1.0 - p);
                        ax = tierX + (orbX - tierX) * ease;
                        ay = tierY + (orbY - tierY) * ease - System.Math.Sin(p * 3.14159) * 18.0;
                        aAlpha = System.Math.Min(1.0, p * 2.2);
                        mirror = (orbX < tierX);
                        if (vh1S4OrbImg != null && p < 0.55)
                        {
                            double op = 1.0 - p / 0.55;
                            double osz = 26.0 + p * 34.0;
                            g.drawSkill(vh1S4OrbImg, tierX, tierY, osz, osz, 1, 0, i * 40, op * 0.9);
                        }
                    }
                    else if (elapsed < 2450L)
                    {
                        // Pha 2: Bay luon xoay vong ~2 giay quanh thap
                        ax = orbX;
                        ay = orbY;
                        double vx = -System.Math.Sin(orbAng) * orbitSpd;
                        mirror = (vx < 0);
                    }
                    else if (elapsed < 2750L)
                    {
                        // Chuyen muot tu bay luon sang vi tri giuong cung
                        double p = (double)(elapsed - 2450L) / 300.0;
                        double ease = p * p * (3.0 - 2.0 * p);
                        ax = orbX + (aimX - orbX) * ease;
                        ay = orbY + (aimY - orbY) * ease;
                        isAiming = (p >= 0.45);
                        int txAim = (enemyCount > 0) ? eXs[i % enemyCount] : (cx + charDir * 240);
                        mirror = (txAim < ax);
                    }
                    else if (elapsed < 4620L)
                    {
                        // Pha 3: Giuong cung nham tat ca muc tieu tren man hinh & ban 3 loat ten
                        ax = aimX;
                        ay = aimY;
                        isAiming = true;
                        int txAim = (enemyCount > 0) ? eXs[i % enemyCount] : (cx + charDir * 240);
                        mirror = (txAim < ax);
                    }
                    else if (elapsed < 5560L)
                    {
                        // Pha 4: Bien thanh anh sang thu ve dung 9 tang thap
                        double p = (double)(elapsed - 4620L) / 940.0;
                        if (p < 0.28)
                        {
                            // Thien than mo dan thanh qua cau anh sang
                            double fadeA = 1.0 - p / 0.28;
                            ax = aimX;
                            ay = aimY;
                            aAlpha = fadeA;
                            isAiming = true;
                            int txAim = (enemyCount > 0) ? eXs[i % enemyCount] : (cx + charDir * 240);
                            mirror = (txAim < ax);
                            if (vh1S4OrbImg != null)
                            {
                                double osz = 22.0 + (p / 0.28) * 36.0;
                                g.drawSkill(vh1S4OrbImg, aimX, aimY, osz, osz, 1, 0, elapsed * 0.25 + i * 40, p / 0.28);
                            }
                        }
                        else
                        {
                            // Qua cau anh sang bay xoan cong thu ve tang thu i cua thap
                            aAlpha = 0.0;
                            double rp = (p - 0.28) / 0.72;
                            double ease = rp * rp;
                            double bend = ((i % 2 == 0) ? 1.0 : -1.0) * 34.0 * System.Math.Sin(rp * 3.14159);
                            double lx = aimX + (tierX - aimX) * ease + bend;
                            double ly = aimY + (tierY - aimY) * ease - 22.0 * System.Math.Sin(rp * 3.14159);
                            if (vh1S4OrbImg != null)
                            {
                                double trailRp = System.Math.Max(0.0, rp - 0.12);
                                double te = trailRp * trailRp;
                                double tb = ((i % 2 == 0) ? 1.0 : -1.0) * 34.0 * System.Math.Sin(trailRp * 3.14159);
                                double tlx = aimX + (tierX - aimX) * te + tb;
                                double tly = aimY + (tierY - aimY) * te - 22.0 * System.Math.Sin(trailRp * 3.14159);
                                double oAlpha = (rp > 0.85) ? (1.0 - (rp - 0.85) / 0.15) : 1.0;
                                double osz = 44.0 * (1.0 - rp * 0.45);
                                g.drawSkill(vh1S4OrbImg, tlx, tly, osz * 0.72, osz * 0.72, 1, 0, elapsed * 0.3 + i * 30, oAlpha * 0.45);
                                g.drawSkill(vh1S4OrbImg, lx, ly, osz, osz, 1, 0, elapsed * 0.35 + i * 40, oAlpha);
                            }
                        }
                    }
                    else
                    {
                        aAlpha = 0.0;
                    }

                    angelX[i] = ax;
                    angelY[i] = ay;
                    angelMirror[i] = mirror;

                    if (aAlpha > 0.02)
                    {
                        Image aImg = isAiming ? (vh1S4AngelAimImg ?? vh1S4AngelFlyImg) : (vh1S4AngelFlyImg ?? vh1S4AngelAimImg);
                        if (aImg != null)
                        {
                            double aSz = isAiming ? 60.0 : 54.0;
                            g.drawSkill(aImg, ax, ay, aSz, aSz, 1, 0, 0, aAlpha, .5, .5, mirror);
                        }
                    }
                }

                // 3. Ve 3 loat ten than quang bay tu 9 Thien Than -> TAT CA muc tieu tren man hinh + hieu ung no trung don!
                for (int v = 0; v < 3; v++)
                {
                    long dtV = elapsed - fireMs[v];
                    if (dtV < 0L || dtV > ARROW_FLIGHT + 360L) continue;

                    int shotCount = (enemyCount > 9) ? enemyCount : 9;
                    if (dtV <= ARROW_FLIGHT)
                    {
                        double fp = (double)dtV / (double)ARROW_FLIGHT;
                        double ease = fp * (0.45 + 0.55 * fp);
                        for (int s = 0; s < shotCount; s++)
                        {
                            int ai = s % 9;
                            double sx = angelX[ai] + (angelMirror[ai] ? -14.0 : 14.0);
                            double sy = angelY[ai] - 4.0;
                            double txS, tyS;
                            if (enemyCount > 0)
                            {
                                int ei = (s + v * 3) % enemyCount;
                                txS = eXs[ei];
                                tyS = eYs[ei];
                            }
                            else
                            {
                                double fanAng = -0.35 + (s / 8.0) * 0.70;
                                txS = cx + charDir * (220.0 + (s % 3) * 55.0) * System.Math.Cos(fanAng);
                                tyS = cy - 24.0 + 110.0 * System.Math.Sin(fanAng);
                            }

                            // Lo sang o dau cung luc vua ban
                            if (vh1S4OrbImg != null && dtV < 120L && s < 9)
                            {
                                double mp = 1.0 - (double)dtV / 120.0;
                                g.drawSkill(vh1S4OrbImg, sx, sy, 32.0 * mp + 10.0, 32.0 * mp + 10.0, 1, 0, s * 45, mp * 0.85);
                            }

                            if (vh1S4ArrowImg != null)
                            {
                                double dx = txS - sx;
                                double dy = tyS - sy;
                                double px = sx + dx * ease;
                                double py = sy + dy * ease;
                                // Tan anh duoi mui ten
                                if (ease > 0.14)
                                {
                                    double p2 = ease - 0.14;
                                    g.drawSkill(vh1S4ArrowImg, sx + dx * p2, sy + dy * p2, 54, 24, dx, dy, 0, 0.35);
                                }
                                g.drawSkill(vh1S4ArrowImg, px, py, 66, 28, dx, dy, 0, 1.0);
                            }
                        }
                    }

                    // Hieu ung trung don no tung tren TAT CA muc tieu khi ten cham dich
                    if (dtV >= ARROW_FLIGHT - 20L)
                    {
                        TriggerShockOnce(c, sk, 40 + v, (v == 2) ? 10 : 6);
                        double hp = System.Math.Min(1.0, (double)(dtV - (ARROW_FLIGHT - 20L)) / 360.0);
                        if (vh1S4HitImg != null && hp < 1.0)
                        {
                            int hitTargets = (enemyCount > 0) ? enemyCount : 9;
                            double hAlpha = 1.0 - hp * hp;
                            double hSz = 44.0 + hp * 72.0;
                            for (int hIdx = 0; hIdx < hitTargets; hIdx++)
                            {
                                double hx, hy;
                                if (enemyCount > 0)
                                {
                                    hx = eXs[hIdx];
                                    hy = eYs[hIdx];
                                }
                                else
                                {
                                    double fanAng = -0.35 + (hIdx / 8.0) * 0.70;
                                    hx = cx + charDir * (220.0 + (hIdx % 3) * 55.0) * System.Math.Cos(fanAng);
                                    hy = cy - 24.0 + 110.0 * System.Math.Sin(fanAng);
                                }
                                g.drawSkill(vh1S4HitImg, hx, hy, hSz, hSz, 1, 0, v * 45 + hIdx * 23, hAlpha);
                            }
                        }
                    }
                }

                if (elapsed < 5200L)
                {
                    mFont.tahoma_7b_yellow.drawString(g, "CỬU BẢO THẦN VỰC — CỬU THIÊN THẦN TIỄN!", towerX, towerCenterY - th / 2 - 12, mFont.CENTER);
                }
                return;
            }

            if (vhId == 1)
            {
                EnsureVh1ArtLoaded();
                if (sk.evoTier == 1)
                {
                    // KN1: THAT BAO CAM LO — Hoi mau HP ban than & nguoi xung quanh (4s)
                    long totalDur = 4000L;
                    if (elapsed > totalDur) { activeSkills.Remove(castKey); return; }

                    if (vh1PillarImg != null && elapsed < 3200L)
                    {
                        double pA = (elapsed < 450L) ? (elapsed / 450.0) : ((elapsed > 2600L) ? System.Math.Max(0.0, 1.0 - (elapsed - 2600.0) / 600.0) : 1.0);
                        g.drawSkill(vh1PillarImg, cx, cy - 130, 130 * pA + 30, 310 * pA, 1, 0, 0, pA * 0.85);
                    }

                    // 2 dot song hoa sen hoi phuc lan toa ra ban kinh 420px
                    Image waveTex = vh1HealWaveImg ?? vh1BurstImg;
                    if (waveTex != null)
                    {
                        for (int w = 0; w < 2; w++)
                        {
                            long wStart = 250L + w * 1150L;
                            long dtW = elapsed - wStart;
                            if (dtW >= 0L && dtW < 1500L)
                            {
                                double wp = dtW / 1500.0;
                                double ease = 1.0 - (1.0 - wp) * (1.0 - wp);
                                double wSize = 90.0 + ease * 360.0;
                                g.drawSkill(waveTex, cx, cy - 10, wSize, wSize * 0.42, 1, 0, w * 30, 1.0 - wp * wp);
                            }
                        }
                    }

                    if (vh1T1PagodaImg != null && elapsed < 3600L)
                    {
                        double tA = (elapsed < 500L) ? (elapsed / 500.0) : ((elapsed > 3000L) ? System.Math.Max(0.0, 1.0 - (elapsed - 3000.0) / 600.0) : 1.0);
                        int floatBob = (int)(System.Math.Sin(elapsed * 0.0055) * 6.0);
                        g.drawSkill(vh1T1PagodaImg, cx, cy - 118 + floatBob, 150, 210, 1, 0, 0, tA);
                        mFont.tahoma_7_green.drawString(g, "THẤT BẢO CAM LỘ — HỒI MÁU TOÀN ĐỘI!", cx, cy - 235 + floatBob, mFont.CENTER);
                    }
                    return;
                }
                else
                {
                    // KN2: THAT BAO HO THE THAN TOC — Khien 5 giay (-80% ST & +50% toc danh/chay)
                    long totalDur = 5000L;
                    if (elapsed > totalDur) { activeSkills.Remove(castKey); return; }

                    if (vh1ShieldImg != null)
                    {
                        double sAlpha = (elapsed < 280L) ? (elapsed / 280.0) : ((elapsed > 4600L) ? System.Math.Max(0.0, 1.0 - (elapsed - 4600.0) / 400.0) : 0.92);
                        double pulse = System.Math.Sin(elapsed * 0.009) * 5.0;
                        double shSize = 104.0 + pulse;
                        g.drawSkill(vh1ShieldImg, cx, cy - 30, shSize, shSize, 1, 0, elapsed * 0.04, sAlpha);
                    }

                    // Vong khi luu than toc xoay nhanh duoi chan (+50% toc do)
                    Image spdTex = vh1HealWaveImg ?? vh1BurstImg;
                    if (spdTex != null)
                    {
                        double sw = 128.0 + System.Math.Sin(elapsed * 0.014) * 10.0;
                        g.drawSkill(spdTex, cx, cy + 2, sw, sw * 0.34, 1, 0, elapsed * 0.28, 0.72);
                    }

                    int rem = System.Math.Max(1, (int)((totalDur - elapsed + 999L) / 1000L));
                    mFont.tahoma_7b_yellow.drawString(g, "HỘ THỂ -80% ST | +50% TỐC " + rem + "s", cx, cy - 92, mFont.CENTER);
                    return;
                }
            }

            // =========================================================================
            // 2. VO TINH KIEM (V19 - GAP DOI THOI GIAN + CHEM THEM HIEU UNG ANH VE):
            //    - Bac 1: Vo Tinh Nhat Tram (~3.2s: 3 lop tan anh + hoi kiem + tia no kep)
            //    - Bac 2: Van Kiem Quy Tong (4.7s: 50 kiem bay xoay tran -> lao co tan anh -> no hoi tu)
            //    - Bac 3: Hon Kiem Tram (5.3s: 24 kiem hoi tu -> 6 kiem xoay quanh Dai Kiem -> bo dat + du chan 8 huong)
            // =========================================================================
            if (vhId == 2)
            {
                if (sk.evoTier == 4)
                {
                    // BAC 4: VO TINH KIEM — VO ANH THAN LONG TRAM (HOA THAN BONG ANH + 15 LAN LUOT + TRA KIEM + CAMERA LIA THEO)
                    const long MORPH_MS = 550L;
                    const long DASH_STEP_MS = 220L;
                    const int DASH_COUNT = 15;
                    const long DASH_END_MS = MORPH_MS + DASH_COUNT * DASH_STEP_MS; // 3850ms
                    const long RETURN_END_MS = DASH_END_MS + 300L;                  // 4150ms
                    const long TOTAL_DUR_MS = 5150L;                                // 4150..5150ms tra kiem + bien tro lai

                    if (elapsed > TOTAL_DUR_MS) { sk.shActive = false; activeSkills.Remove(castKey); return; }

                    EnsureVh2S4ArtLoaded();

                    if (!sk.shActive)
                    {
                        sk.shActive = true;
                        sk.shCamX = sk.startX;
                        sk.shCamY = sk.startY;
                        sk.shLastDashIdx = -1;
                        sk.shRetX = sk.startX;
                        sk.shRetY = sk.startY;
                        sk.shP0X = new int[DASH_COUNT];
                        sk.shP0Y = new int[DASH_COUNT];
                        sk.shP1X = new int[DASH_COUNT];
                        sk.shP1Y = new int[DASH_COUNT];
                        sk.shTX = new int[DASH_COUNT];
                        sk.shTY = new int[DASH_COUNT];
                        sk.shAng = new double[DASH_COUNT];
                        sk.shDashMs = new long[DASH_COUNT];
                        for (int i = 0; i < DASH_COUNT; i++) sk.shDashMs[i] = -9999L;
                    }

                    const double SH_SZ = 118.0;
                    const double SH_Y_OFF = 52.0;

                    // 1) Giai doan 0: Hoa than bong anh cam kiem (0..550ms)
                    if (elapsed < MORPH_MS)
                    {
                        sk.shCamX = sk.startX;
                        sk.shCamY = sk.startY;
                        int mf = (int)(elapsed * 4L / MORPH_MS);
                        if (mf > 3) mf = 3;
                        if (mf >= 2) TriggerShockOnce(c, sk, 2401, 5);
                        Image mImg = vh2S4MorphFrames[mf];
                        if (mImg != null)
                        {
                            g.drawSkill(mImg, sk.startX, sk.startY - SH_Y_OFF, SH_SZ, SH_SZ, 1, 0, 0, 1.0, .5, .5, c.cdir < 0);
                        }
                        return;
                    }

                    // 2) Giai doan 1: 15 lan luot bong anh ngang/doc/cheo lien hoan (550..3850ms)
                    if (elapsed < DASH_END_MS)
                    {
                        long dEl = elapsed - MORPH_MS;
                        int dIdx = (int)(dEl / DASH_STEP_MS);
                        if (dIdx >= DASH_COUNT) dIdx = DASH_COUNT - 1;
                        double localT = (dEl - dIdx * DASH_STEP_MS) / (double)DASH_STEP_MS;
                        if (localT < 0.0) localT = 0.0;
                        if (localT > 1.0) localT = 1.0;

                        // Khoi tao muc tieu & goc chem cho cu luot dIdx
                        if (dIdx != sk.shLastDashIdx)
                        {
                            sk.shLastDashIdx = dIdx;
                            int[] exs = new int[24];
                            int[] eys = new int[24];
                            int eCnt = CollectNearestEnemies(c, 24, 620, exs, eys);
                            int tx = sk.startX + (c.cdir >= 0 ? 140 : -140);
                            int ty = sk.startY - 24;
                            if (eCnt > 0)
                            {
                                int pick = dIdx % eCnt;
                                tx = exs[pick];
                                ty = eys[pick];
                            }
                            else if (sk.tx >= 0 && sk.ty >= 0)
                            {
                                tx = sk.tx;
                                ty = sk.ty - 20;
                            }

                            double ang = VH2_S4_ANGLES[dIdx % VH2_S4_ANGLES.Length];
                            double ca = System.Math.Cos(ang);
                            double sa = System.Math.Sin(ang);
                            double span = 148.0;
                            sk.shTX[dIdx] = tx;
                            sk.shTY[dIdx] = ty;
                            sk.shP0X[dIdx] = tx - (int)(ca * span);
                            sk.shP0Y[dIdx] = ty - (int)(sa * span);
                            sk.shP1X[dIdx] = tx + (int)(ca * span);
                            sk.shP1Y[dIdx] = ty + (int)(sa * span);
                            sk.shAng[dIdx] = ang;
                            sk.shDashMs[dIdx] = now;
                            sk.shRetX = sk.shP1X[dIdx];
                            sk.shRetY = sk.shP1Y[dIdx];
                            TriggerShockOnce(c, sk, 2410 + dIdx, (dIdx == DASH_COUNT - 1) ? 7 : 4);
                        }

                        // Ve vet chem rong & X-slash ton du cua cac cu luot gan nhat (luu lai 460ms)
                        for (int k = 0; k <= dIdx; k++)
                        {
                            long age = now - sk.shDashMs[k];
                            if (age < 0L || age > 460L) continue;
                            double fade = 1.0 - (age / 460.0);
                            double vx = sk.shP1X[k] - sk.shP0X[k];
                            double vy = sk.shP1Y[k] - sk.shP0Y[k];
                            double midX = (sk.shP0X[k] + sk.shP1X[k]) * 0.5;
                            double midY = (sk.shP0Y[k] + sk.shP1Y[k]) * 0.5;
                            if (vh2S4SlashImg != null)
                            {
                                g.drawSkill(vh2S4SlashImg, midX, midY, 290.0, 118.0, vx, vy, 0, fade * 0.92);
                            }
                            if (vh2S4HitImg != null && age >= 55L && age <= 340L)
                            {
                                double hp = (age - 55L) / 285.0;
                                double hSz = 78.0 + hp * 48.0;
                                g.drawSkill(vh2S4HitImg, sk.shTX[k], sk.shTY[k], hSz, hSz, 1, 0, (k * 37) % 360, (1.0 - hp) * 0.95);
                            }
                        }

                        // Vi tri bong anh hien tai (ease-out sieu toc) + cap nhat camera lia theo!
                        double ease = 1.0 - (1.0 - localT) * (1.0 - localT);
                        double curX = sk.shP0X[dIdx] + (sk.shP1X[dIdx] - sk.shP0X[dIdx]) * ease;
                        double curY = sk.shP0Y[dIdx] + (sk.shP1Y[dIdx] - sk.shP0Y[dIdx]) * ease;
                        sk.shCamX = (int)curX;
                        sk.shCamY = (int)(curY + 24.0);
                        sk.shRetX = curX;
                        sk.shRetY = curY;

                        double dvx = sk.shP1X[dIdx] - sk.shP0X[dIdx];
                        double dvy = sk.shP1Y[dIdx] - sk.shP0Y[dIdx];
                        bool mirror = (dvx < 0.0);

                        // Chon pose bong anh khop huong luot (ngang / cheo xuong / cheo len)
                        int poseIdx;
                        if (dvy > 55.0) poseIdx = 2;       // bo cheo xuong / doc xuong
                        else if (dvy < -55.0) poseIdx = 3; // vut cheo len / doc len
                        else poseIdx = (localT < 0.45) ? 0 : 1; // luot ngang + chem ngang

                        Image dashImg = vh2S4DashFrames[poseIdx];
                        if (dashImg != null)
                        {
                            // 3 tan anh mo dan phia sau bong anh
                            for (int tr = 3; tr >= 1; tr--)
                            {
                                double trT = ease - tr * 0.14;
                                if (trT < 0.0) continue;
                                double ax = sk.shP0X[dIdx] + dvx * trT;
                                double ay = sk.shP0Y[dIdx] + dvy * trT;
                                g.drawSkill(dashImg, ax, ay, SH_SZ, SH_SZ, 1, 0, 0, 0.42 - tr * 0.10, .5, .5, mirror);
                            }
                            g.drawSkill(dashImg, curX, curY, SH_SZ, SH_SZ, 1, 0, 0, 1.0, .5, .5, mirror);
                        }
                        return;
                    }

                    // 3) Giai doan 2: Bong anh lao nguoc ve vi tri cu (3850..4150ms)
                    if (elapsed < RETURN_END_MS)
                    {
                        double rt = (elapsed - DASH_END_MS) / (double)(RETURN_END_MS - DASH_END_MS);
                        double rease = 1.0 - (1.0 - rt) * (1.0 - rt);
                        double rx = sk.shRetX + (sk.startX - sk.shRetX) * rease;
                        double ry = sk.shRetY + ((sk.startY - SH_Y_OFF) - sk.shRetY) * rease;
                        sk.shCamX = (int)rx;
                        sk.shCamY = (int)(ry + SH_Y_OFF);

                        double rvx = sk.startX - sk.shRetX;
                        double rvy = (sk.startY - SH_Y_OFF) - sk.shRetY;
                        bool rmirror = (rvx < 0.0);

                        if (vh2S4SlashImg != null)
                        {
                            g.drawSkill(vh2S4SlashImg, rx, ry, 230.0, 92.0, rvx, rvy, 0, (1.0 - rt * 0.5) * 0.85);
                        }
                        Image retImg = vh2S4DashFrames[0];
                        if (retImg != null)
                        {
                            for (int tr = 2; tr >= 1; tr--)
                            {
                                double trT = rease - tr * 0.15;
                                if (trT < 0.0) continue;
                                double ax = sk.shRetX + rvx * trT;
                                double ay = sk.shRetY + rvy * trT;
                                g.drawSkill(retImg, ax, ay, SH_SZ, SH_SZ, 1, 0, 0, 0.36 - tr * 0.10, .5, .5, rmirror);
                            }
                            g.drawSkill(retImg, rx, ry, SH_SZ, SH_SZ, 1, 0, 0, 1.0, .5, .5, rmirror);
                        }
                        return;
                    }

                    // 4) Giai doan 3: Tra kiem vao vo ngau det + KENG loe sang -> bien tro lai nhan vat (4150..5150ms)
                    sk.shCamX = sk.startX;
                    sk.shCamY = sk.startY;
                    long sEl = elapsed - RETURN_END_MS; // 0..1000ms
                    int shFrame;
                    if (sEl < 250L) shFrame = 0;
                    else if (sEl < 500L) shFrame = 1;
                    else if (sEl < 770L) shFrame = 2; // KENG!
                    else shFrame = 3;                 // tan bien thanh suong rong -> nhan vat hien lai

                    double shAlpha = (sEl > 770L) ? System.Math.Max(0.0, 1.0 - (sEl - 770L) / 230.0) : 1.0;
                    Image shImg = vh2S4SheatheFrames[shFrame];
                    if (shImg != null && shAlpha > 0.02)
                    {
                        g.drawSkill(shImg, sk.startX, sk.startY - SH_Y_OFF, SH_SZ, SH_SZ, 1, 0, 0, shAlpha, .5, .5, c.cdir < 0);
                    }

                    // Hieu ung loe sang KENG tai chuoi kiem (500..840ms)
                    if (sEl >= 500L && sEl <= 840L && vh2S4KengImg != null)
                    {
                        TriggerShockOnce(c, sk, 2499, 6);
                        double kp = (sEl - 500L) / 340.0;
                        double kSz = 56.0 + System.Math.Sin(kp * 3.14159) * 118.0;
                        double kAlpha = 1.0 - kp * kp;
                        int hiltX = sk.startX + (c.cdir >= 0 ? 12 : -12);
                        int hiltY = sk.startY - 38;
                        g.drawSkill(vh2S4KengImg, hiltX, hiltY, kSz, kSz, 1, 0, kp * 45.0, kAlpha);
                    }
                    return;
                }

                EnsureVh2ArtLoaded();
                int faceDir = (hasLiveEnemy || sk.tx >= 0) ? ((targetX >= cx) ? 1 : -1) : charDir;
                int faceTrans = (faceDir < 0) ? 2 : 0;

                if (sk.evoTier == 1)
                {
                    // BAC 1: VO TINH NHAT TRAM — Gap doi thoi gian + 3 lop tan anh + kiem khi hoi anh!
                    // Keep the order stable for the whole sweep, even when a victim dies.
                    if (sk.slashX == null)
                    {
                        sk.slashX = new int[5];
                        sk.slashY = new int[5];
                        sk.slashCount = CollectNearestEnemies(c, 5, 540, sk.slashX, sk.slashY);
                        if (sk.slashCount == 0)
                        {
                            sk.slashCount = 1;
                            sk.slashX[0] = targetX;
                            sk.slashY[0] = targetY;
                        }
                    }
                    int[] exs = sk.slashX, eys = sk.slashY;
                    int cnt = sk.slashCount;
                    faceDir = exs[0] >= sk.startX ? 1 : -1;
                    faceTrans = faceDir < 0 ? 2 : 0;

                    long slashStart = 420L;
                    long segDur = 380L;
                    long totalDur = slashStart + cnt * segDur + 900L;
                    if (elapsed > totalDur) { activeSkills.Remove(castKey); return; }

                    // Pha vung kiem ngang tai nhan vat (0..720ms)
                    if (elapsed < 720L)
                    {
                        int sf = (elapsed < 220L) ? 2 : ((elapsed < 480L) ? 3 : 4);
                        Image swFr = GetTierFrame(vh2Frames, vh2Loaded, "vh2", 1, sf);
                        DrawCentered(g, swFr, cx + faceDir * 24, cy - 34, 164, 164, faceTrans);
                        if (elapsed >= 200L && vh2S1HitImg != null)
                        {
                            double sp = (double)(elapsed - 200L) / 520.0;
                            int fSz = 56 + (int)(sp * 64.0);
                            DrawCentered(g, vh2S1HitImg, cx + faceDir * 36, cy - 34, fSz, fSz, faceTrans);
                        }
                    }

                    // Vet kiem ve tay bay luot qua tung ke dich voi 3 lop tan anh + 1 thanh linh kiem bay kem
                    if (elapsed >= slashStart)
                    {
                        long flyEl = elapsed - slashStart;
                        Image slashImg = (vh2S1SlashImg != null) ? vh2S1SlashImg : GetSwordQiImg(1);

                        for (int i = 0; i < cnt; i++)
                        {
                            long s0 = i * segDur;
                            long s1 = s0 + segDur;
                            int px0 = (i == 0) ? (sk.startX + faceDir * System.Math.Min(28, System.Math.Abs(exs[0] - sk.startX) / 2)) : exs[i - 1];
                            int py0 = (i == 0) ? (sk.startY - 4) : eys[i - 1];
                            int px1 = exs[i];
                            int py1 = eys[i];

                            if (flyEl >= s0 && flyEl <= s1)
                            {
                                double t = (double)(flyEl - s0) / (double)segDur;
                                int curX = px0 + (int)((px1 - px0) * t);
                                int curY = py0 + (int)((py1 - py0) * t);
                                int vx = px1 - px0, vy = py1 - py0;

                                // 3 lop bong duoi bang anh vet kiem
                                if (t > 0.21 && slashImg != null)
                                {
                                    double t3 = t - 0.21;
                                    g.drawSkill(slashImg, px0 + (int)((px1 - px0) * t3), py0 + (int)((py1 - py0) * t3), 56, 46, vx, vy);
                                }
                                if (t > 0.14 && slashImg != null)
                                {
                                    double t2 = t - 0.14;
                                    g.drawSkill(slashImg, px0 + (int)((px1 - px0) * t2), py0 + (int)((py1 - py0) * t2), 76, 62, vx, vy);
                                }
                                if (t > 0.07 && slashImg != null)
                                {
                                    double t1 = t - 0.07;
                                    g.drawSkill(slashImg, px0 + (int)((px1 - px0) * t1), py0 + (int)((py1 - py0) * t1), 96, 78, vx, vy);
                                }
                                if (slashImg != null)
                                {
                                    g.drawSkill(slashImg, curX, curY, 122, 98, vx, vy);
                                }
                                // Linh kiem dong hanh luot ben canh vet chem
                                Image wingSw = GetColorSwordImg(i);
                                if (wingSw != null)
                                {
                                    int wy = curY + (int)(System.Math.Sin(t * 6.283) * 18.0);
                                    g.drawSkill(wingSw, curX, wy, 56, 56, vx, vy + 113.094 * System.Math.Cos(t * 6.283));
                                }
                            }

                            // No tia chem kep tai moi ke dich (keo dai 620ms)
                            if (flyEl >= s1 && flyEl <= s1 + 620L)
                            {
                                TriggerShockOnce(c, sk, 10 + i, 6);
                                long hEl = flyEl - s1;
                                if (vh2S1HitImg != null)
                                {
                                    double hp = System.Math.Min(1.0, (double)hEl / 420.0);
                                    int hSize = 58 + (int)(hp * 74.0);
                                    DrawCentered(g, vh2S1HitImg, px1, py1, hSize, hSize, 0);
                                    // Du chan tia chem thu 2 chem vao (220..620ms)
                                    if (hEl >= 220L)
                                    {
                                        double hp2 = (double)(hEl - 220L) / 400.0;
                                        int hSize2 = 46 + (int)(hp2 * 82.0);
                                        DrawCentered(g, vh2S1HitImg, px1, py1, hSize2, hSize2, 2);
                                    }
                                }
                            }
                        }

                        // Hieu ung ket lieu hoi kiem o muc tieu cuoi trong pha duoi
                        long endFly = cnt * segDur;
                        if (flyEl >= endFly + 120L && flyEl <= endFly + 780L && slashImg != null)
                        {
                            double ep = (double)(flyEl - endFly - 120L) / 660.0;
                            int fx = exs[cnt - 1];
                            int fy = eys[cnt - 1];
                            int sz = 92 + (int)(ep * 68.0);
                            g.drawSkill(slashImg, fx, fy, sz, sz * .8, sk.startX - fx, sk.startY - fy, 0, 1 - ep);
                        }
                    }

                    mFont.tahoma_7b_yellow.drawString(g, "VÔ TÌNH NHẤT TRẢM!", cx, cy - 102, mFont.CENTER);
                    return;
                }
                else if (sk.evoTier == 2)
                {
                    // 50 blades gather together before the first volley.
                    if (elapsed > SwordStorm.End) { activeSkills.Remove(castKey); return; }
                    if (sk.storm == null) sk.storm = new SwordStorm(targetX, targetY);
                    sk.storm.Paint(g, c, sk, elapsed, targetX, targetY);

                    mFont.tahoma_7b_yellow.drawString(g, "VẠN KIẾM QUY TÔNG (50 KIẾM)!", cx, cy - 106, mFont.CENTER);
                    return;
                }
                else
                {
                    // BAC 3: HON KIEM TRAM — Gap doi thoi gian (5.3s)!
                    // 24 Hon Kiem hoi tu -> Dai Hon Kiem + 6 kiem xoay ho ve -> Bo thang xuong -> No vo dat + Du chan 8 huong!
                    long totalDur = 5300L;
                    if (elapsed > totalDur) { activeSkills.Remove(castKey); return; }

                    int convX = targetX;
                    int swordH = System.Math.Max(106, System.Math.Min(342, GameCanvas.h * 61 / 100));
                    int swordW = swordH * 2 / 3;
                    int landY = targetY + 14 - swordH * 45 / 100;
                    int convY = landY - System.Math.Min(148, GameCanvas.h / 3);
                    Image giantSw = (vh2S3GiantImg != null) ? vh2S3GiantImg : GetTierFrame(vh2Frames, vh2Loaded, "vh2", 3, 2);
                    Image impactImg = (vh2S3ImpactImg != null) ? vh2S3ImpactImg : GetTierFrame(vh2Frames, vh2Loaded, "vh2", 3, 4);

                    // Pha 1 (0..1850ms): 24 thanh Hon Kiem bay xoan tu 4 phuong 8 huong ve diem hoi tu
                    if (elapsed < 1850L)
                    {
                        double p = (double)elapsed / 1850.0;
                        double ease = p * p;

                        for (int i = 0; i < 24; i++)
                        {
                            double baseAng = (i % 8) * 0.785398 + (i / 8) * 0.22;
                            double ang = baseAng + p * 1.45;
                            int startRad = 245 + (i / 8) * 50 + ((i * 17) % 30);
                            double curRad = startRad * (1.0 - ease);

                            int sx = convX + (int)(System.Math.Cos(ang) * curRad);
                            int sy = convY + (int)(System.Math.Sin(ang) * (curRad * 0.72));
                            int swSize = 44 + ((i * 13) % 36);
                            double dr = -2 * p * startRad;
                            double vx = dr * System.Math.Cos(ang) - 1.45 * curRad * System.Math.Sin(ang);
                            double vy = .72 * (dr * System.Math.Sin(ang) + 1.45 * curRad * System.Math.Cos(ang));

                            Image swImg = GetColorSwordImg(i % 6);
                            if (swImg != null)
                            {
                                g.drawSkill(swImg, sx, sy, swSize, swSize, vx, vy);
                            }
                        }

                        if (elapsed >= 1100L && vh2S1HitImg != null)
                        {
                            double cp = (double)(elapsed - 1100L) / 750.0;
                            int cSize = 54 + (int)(cp * 112.0);
                            DrawCentered(g, vh2S1HitImg, convX, convY, cSize, cSize, 0);
                        }
                    }

                    // Pha 2 (1700..2950ms): Ghep Dai Hon Kiem + 6 linh kiem xoay tron tụ linh quanh than kiem!
                    if (elapsed >= 1700L && elapsed < 2950L)
                    {
                        if (elapsed < 2100L)
                        {
                            TriggerShockOnce(c, sk, 30, 8);
                            if (vh2S1HitImg != null)
                            {
                                double fp = (double)(elapsed - 1700L) / 400.0;
                                int fSize = 115 + (int)(fp * 90.0);
                                DrawCentered(g, vh2S1HitImg, convX, convY, fSize, fSize, 0);
                            }
                        }

                        double growT = System.Math.Min(1.0, (double)(elapsed - 1700L) / 720.0);
                        int gw = (int)(swordW * (.38 + growT * .62));
                        int gh = (int)(swordH * (.38 + growT * .62));
                        int tremorX = (elapsed >= 2350L) ? (int)(System.Math.Sin(elapsed * 0.09) * 5.0) : 0;
                        DrawCentered(g, giantSw, convX + tremorX, convY, gw, gh, 0);

                        // 6 linh kiem bay xoay quanh Dai Hon Kiem khi dang nap nang luong
                        double orbit = elapsed * 0.011;
                        for (int k = 0; k < 6; k++)
                        {
                            double a = orbit + k * 1.0472;
                            int ox = convX + (int)(System.Math.Cos(a) * 98.0);
                            int oy = convY + (int)(System.Math.Sin(a) * 42.0);
                            Image orbSw = GetColorSwordImg(k);
                            if (orbSw != null)
                            {
                                g.drawSkill(orbSw, ox, oy, 52, 52, -98 * System.Math.Sin(a), 42 * System.Math.Cos(a));
                            }
                        }
                    }

                    // Pha 3 (2950..5300ms): BO THANG XUONG + NO VO DAT + DU CHAN KIEM KHI 8 HUONG!
                    if (elapsed >= 2950L)
                    {
                        if (elapsed < 3250L)
                        {
                            double dropT = (double)(elapsed - 2950L) / 300.0;
                            double ease = dropT * dropT;
                            int curY = convY + (int)((landY - convY) * ease);
                            if (dropT > 0.25)
                            {
                                double prevE = (dropT - 0.25) * (dropT - 0.25);
                                int prevY = convY + (int)((landY - convY) * prevE);
                                g.drawSkill(giantSw, targetX, prevY, swordW * .84, swordH * .84, 0, 1, 90, .35);
                            }
                            DrawCentered(g, giantSw, targetX, curY, swordW, swordH, 0);
                        }
                        else
                        {
                            if (!sk.impactPosLocked)
                            {
                                sk.impactPosLocked = true;
                                sk.lockedX = targetX;
                                sk.lockedY = targetY;
                            }
                            int hitX = sk.lockedX;
                            int hitY = sk.lockedY;
                            int hitLandY = hitY + 14 - swordH * 45 / 100;
                            TriggerShockOnce(c, sk, 31, 20);
                            long post = elapsed - 3250L;
                            float fade = System.Math.Max(0f, 1.0f - (float)post / 2050f);
                            int shakeX = (post < 680L) ? (int)(System.Math.Sin(post * 0.14) * 9.0 * fade) : 0;
                            int shakeY = (post < 680L) ? (int)(System.Math.Cos(post * 0.16) * 6.0 * fade) : 0;

                            if (post < 1550L)
                            {
                                DrawCentered(g, giantSw, hitX + shakeX, hitLandY + shakeY, swordW, swordH, 0);
                            }
                            if (post < 1400L)
                            {
                                double bp = (double)post / 1400.0;
                                int bSize = 195 + (int)(bp * 155.0);
                                DrawCentered(g, impactImg, hitX, hitY - 48, bSize, bSize, 0);
                            }
                            // Du chan thu 2 (650..1950ms sau khi cham dat): Song no phu + 6 tia kiem khi vang ra xung quanh!
                            if (post >= 650L && post < 1950L)
                            {
                                TriggerShockOnce(c, sk, 32, 12);
                                double sp = (double)(post - 650L) / 1300.0;
                                if (vh2S1HitImg != null)
                                {
                                    int sSize = 140 + (int)(sp * 145.0);
                                    DrawCentered(g, vh2S1HitImg, hitX, hitY - 32, sSize, sSize, 2);
                                }
                                if (vh2S1SlashImg != null)
                                {
                                    for (int k = 0; k < 6; k++)
                                    {
                                        double a = k * 1.0472 + 0.3;
                                        int rx = hitX + (int)(System.Math.Cos(a) * (45.0 + sp * 145.0));
                                        int ry = hitY - 26 + (int)(System.Math.Sin(a) * (24.0 + sp * 75.0));
                                        g.drawSkill(vh2S1SlashImg, rx, ry, 76, 62, 145 * System.Math.Cos(a), 75 * System.Math.Sin(a));
                                    }
                                }
                            }
                        }
                    }

                    int lblX = sk.impactPosLocked ? sk.lockedX : targetX;
                    int lblY = sk.impactPosLocked ? sk.lockedY : targetY;
                    mFont.tahoma_7_red.drawString(g, "HỒN KIẾM TRẢM!", lblX, lblY - 168, mFont.CENTER);
                    return;
                }
            }

            // =========================================================================
            // 3. HAO THIEN CHUY (V19 - GAP DOI THOI GIAN + CHEM THEM HIEU UNG ANH VE):
            //    - Bac 1: Dai Tu Di Chuy (3.9s: Tu set tren troi -> Giang co tan anh -> Bua cam dat + 2 dot sam no)
            //    - Bac 2: Hao Thien Cuu Tuyet (4.2s: Loc kep nguoc chieu + 4 bua huyen ao + no lien hoan + ket lieu)
            //    - Bac 3: Loan Phi Phong Chuy 81 duong chuy (6.58s: Vung chuy kem tan anh -> Bao 81 bua -> Cot set + 2 du chan)
            // =========================================================================
            if (vhId == 3)
            {
                if (sk.evoTier == 4)
                {
                    // BAC 4: HAO THIEN CHUY — HAO THIEN CUU TUYET (RIG CAN CHUY VAO TAY NHAN VAT + TU DI CHUYEN 9 BUA!)
                    const long CHARGE_MS = 750L;
                    const long STRIKE_STEP_MS = 350L;
                    const long STRIKE8_END_MS = CHARGE_MS + 8L * STRIKE_STEP_MS; // 3550ms
                    const long LEAP_END_MS = 4100L;                              // Nhay cao 155px len troi
                    const long SLAM_END_MS = 4380L;                              // Bo thang tu troi xuong dat
                    const long TOTAL_DUR_MS = 4950L;

                    if (elapsed > TOTAL_DUR_MS)
                    {
                        if (sk.hmActive)
                        {
                            sk.hmActive = false;
                            c.cy = sk.hmGroundY;
                            c.statusMe = 1;
                            c.cf = 0;
                        }
                        activeSkills.Remove(castKey);
                        return;
                    }

                    EnsureVh3S4ArtLoaded();

                    if (!sk.hmActive)
                    {
                        sk.hmActive = true;
                        sk.hmCurX = cx;
                        sk.hmCurY = cy;
                        sk.hmGroundY = cy;
                        sk.hmCurDir = (c.cdir >= 0) ? 1 : -1;
                        sk.hmCurCf = 17;
                        sk.hmLastStrikeIdx = -1;
                        sk.hmFromX = sk.startX; sk.hmFromY = sk.startY;
                        sk.hmStandX = sk.startX; sk.hmStandY = sk.startY;
                        sk.hmImpX = sk.startX + sk.hmCurDir * 56; sk.hmImpY = sk.startY;
                        sk.hmHitMs = -9999L;
                        sk.hmUltLanded = false;
                        sk.hmUltLandMs = -9999L;
                    }

                    // Helper tinh goc & ve Hao Thien Chuy RIG CHUAN vao ban tay nhan vat (pivot can chuy 0.50, 0.86)
                    double hammerDeg = -90.0; // -90 = thang dung len troi
                    double hammerScale = 1.0;
                    bool useUltHammer = false;
                    bool drawArc = false;
                    double arcDeg = 0.0;
                    double arcAlpha = 0.0;

                    // 1) Giai doan 1: TAC HOAN KHAI CHUY (0..750ms)
                    if (elapsed < CHARGE_MS)
                    {
                        double p = elapsed / (double)CHARGE_MS;
                        sk.hmCurX = sk.startX;
                        sk.hmCurY = sk.hmGroundY;
                        sk.hmCurCf = 17; // Tu the gong luc giuong chuy
                        hammerDeg = -112.0 + 22.0 * p;
                        hammerScale = 0.65 + 0.45 * p;

                        if (vh3S4RingImg != null)
                        {
                            // 2 vong hon hoan Tac Hoan xoay va vo tung quanh nhan vat
                            double r1 = 68.0 + p * 84.0;
                            double a1 = (p < 0.7) ? 0.95 : System.Math.Max(0.0, (1.0 - p) / 0.3);
                            g.drawSkill(vh3S4RingImg, sk.hmCurX, sk.hmCurY - 26, r1, r1, 1, 0, p * 180.0, a1);
                            if (p > 0.35)
                            {
                                double p2 = (p - 0.35) / 0.65;
                                double r2 = 52.0 + p2 * 110.0;
                                g.drawSkill(vh3S4RingImg, sk.hmCurX, sk.hmCurY - 26, r2, r2, 1, 0, -p2 * 220.0, (1.0 - p2) * 0.92);
                            }
                        }
                        if (p > 0.55) TriggerShockOnce(c, sk, 3401, 5);
                    }
                    // 2) Giai doan 2: 8 BUA CUU TUYET LIEN HOAN — TU LAO AP SAT & VUNG BUA TANG TIEN (750..3550ms)
                    else if (elapsed < STRIKE8_END_MS)
                    {
                        long bEl = elapsed - CHARGE_MS;
                        int bIdx = (int)(bEl / STRIKE_STEP_MS);
                        if (bIdx > 7) bIdx = 7;
                        double lt = (bEl - bIdx * STRIKE_STEP_MS) / (double)STRIKE_STEP_MS;
                        if (lt < 0.0) lt = 0.0;
                        if (lt > 1.0) lt = 1.0;

                        if (bIdx != sk.hmLastStrikeIdx)
                        {
                            sk.hmLastStrikeIdx = bIdx;
                            sk.hmFromX = sk.hmCurX;
                            sk.hmFromY = sk.hmCurY;
                            int tx, ty;
                            if (!ResolveLiveTarget(c, sk, out tx, out ty))
                            {
                                tx = sk.startX + sk.hmCurDir * (75 + (bIdx % 3) * 35);
                                ty = sk.hmGroundY;
                            }
                            int dir = (tx >= sk.hmCurX) ? 1 : -1;
                            if (System.Math.Abs(tx - sk.hmCurX) < 12) dir = (bIdx % 2 == 0) ? 1 : -1;
                            sk.hmCurDir = dir;
                            sk.hmImpX = tx;
                            sk.hmImpY = ty;
                            // Dung cach muc tieu 54px de dau chuy nen trung tam muc tieu!
                            sk.hmStandX = tx - dir * 54;
                            sk.hmStandY = ty;
                        }

                        // 0..32%: Nhan vat lao ap sat muc tieu + keo can chuy ra sau lay da
                        // 32..68%: Vung chuy cuc manh (co vet quet loi hoa)
                        // 68..100%: Dau chuy nen trung + no xung kich hac-loi
                        hammerScale = 1.05 + bIdx * 0.13; // Bua 1 (1.05x) -> Bua 8 (1.96x) cang bo cang to!
                        double sDeg = VH3_S4_START_DEG[bIdx];
                        double eDeg = VH3_S4_END_DEG[bIdx];

                        if (lt < 0.32)
                        {
                            double mt = lt / 0.32;
                            double me = 1.0 - (1.0 - mt) * (1.0 - mt);
                            sk.hmCurX = sk.hmFromX + (int)((sk.hmStandX - sk.hmFromX) * me);
                            sk.hmCurY = sk.hmFromY + (int)((sk.hmStandY - sk.hmFromY) * me);
                            sk.hmCurCf = (mt < 0.65) ? ((bIdx % 2 == 0) ? 2 : 3) : 13;
                            hammerDeg = sDeg - 14.0 * mt;
                        }
                        else if (lt < 0.68)
                        {
                            double st = (lt - 0.32) / 0.36;
                            double se = st * st * (3.0 - 2.0 * st);
                            sk.hmCurX = sk.hmStandX + sk.hmCurDir * (int)(se * 10.0);
                            sk.hmCurY = sk.hmStandY;
                            sk.hmCurCf = (st < 0.5) ? 14 : 18;
                            hammerDeg = sDeg + (eDeg - sDeg) * se;
                            drawArc = true;
                            arcDeg = hammerDeg;
                            arcAlpha = System.Math.Sin(st * 3.14159) * 0.95;
                        }
                        else
                        {
                            sk.hmCurX = sk.hmStandX + sk.hmCurDir * 10;
                            sk.hmCurY = sk.hmStandY;
                            sk.hmCurCf = 18;
                            hammerDeg = eDeg;
                            if (sk.hmHitMs < now - 260L)
                            {
                                sk.hmHitMs = now;
                                sk.hmHitX = sk.hmImpX;
                                sk.hmHitY = sk.hmImpY - 18;
                                TriggerShockOnce(c, sk, 3410 + bIdx, 4 + (bIdx / 2));
                            }
                        }
                    }
                    // 3) Giai doan 3: BUA THU 9 — LIET THIEN TUYET CHUY (NHAY CAO 155px + BO TROI GIANG!)
                    else
                    {
                        useUltHammer = true;
                        if (elapsed < LEAP_END_MS)
                        {
                            double pt = (elapsed - STRIKE8_END_MS) / (double)(LEAP_END_MS - STRIKE8_END_MS);
                            double jumpE = 1.0 - (1.0 - pt) * (1.0 - pt);
                            sk.hmCurX = sk.hmStandX;
                            sk.hmCurY = sk.hmStandY - (int)(jumpE * 155.0);
                            sk.hmCurCf = (pt < 0.72) ? 7 : 17; // Nhay len troi -> giuong cu chuy qua dau
                            hammerDeg = -135.0 + 35.0 * jumpE;
                            hammerScale = 1.96 + 0.78 * jumpE; // Phinh to thanh Cu Chuy khong lo 2.74x!
                            if (vh3S4RingImg != null)
                            {
                                g.drawSkill(vh3S4RingImg, sk.hmCurX, sk.hmCurY - 30, 88.0 + pt * 72.0, 88.0 + pt * 72.0, 1, 0, pt * 260.0, 0.85);
                            }
                        }
                        else if (elapsed < SLAM_END_MS)
                        {
                            double st = (elapsed - LEAP_END_MS) / (double)(SLAM_END_MS - LEAP_END_MS);
                            double slamE = st * st; // Roi tang toc cuc manh
                            sk.hmCurX = sk.hmStandX + sk.hmCurDir * (int)(slamE * 14.0);
                            sk.hmCurY = (sk.hmStandY - 155) + (int)(slamE * 155.0);
                            sk.hmCurCf = (st < 0.75) ? 12 : 18;
                            hammerDeg = -100.0 + 148.0 * slamE; // Bo manh tu tren dau (-100) xuong mat dat (+48)!
                            hammerScale = 2.74;
                            drawArc = true;
                            arcDeg = hammerDeg;
                            arcAlpha = 0.98;
                        }
                        else
                        {
                            sk.hmCurX = sk.hmStandX + sk.hmCurDir * 14;
                            sk.hmCurY = sk.hmStandY;
                            sk.hmCurCf = 18;
                            hammerDeg = 48.0;
                            hammerScale = 2.74;
                            if (!sk.hmUltLanded)
                            {
                                sk.hmUltLanded = true;
                                sk.hmUltLandMs = now;
                                TriggerShockOnce(c, sk, 3499, 12);
                            }
                        }
                    }

                    // Cap nhat vi tri/pose ngay tren Char de khop 100% khung hinh ve
                    c.cx = sk.hmCurX;
                    c.cy = sk.hmCurY;
                    c.cdir = sk.hmCurDir;
                    c.cf = sk.hmCurCf;

                    // 4) Ve Ho Nut Dung Nham + Cot Loi Hoa Bua Thu 9 (nam duoi & quanh diem nen)
                    if (sk.hmUltLanded)
                    {
                        long uAge = now - sk.hmUltLandMs;
                        double uDur = (double)(TOTAL_DUR_MS - SLAM_END_MS);
                        double up = System.Math.Min(1.0, System.Math.Max(0.0, uAge / uDur));
                        double uAlpha = (up < 0.65) ? 1.0 : System.Math.Max(0.0, (1.0 - up) / 0.35);
                        int crX = sk.hmCurX + sk.hmCurDir * 58;
                        int crY = sk.hmStandY;

                        if (vh3S4CraterImg != null && uAlpha > 0.02)
                        {
                            double cScale = 0.72 + System.Math.Min(1.0, up * 3.5) * 0.48;
                            g.drawSkill(vh3S4CraterImg, crX, crY - 22, 290.0 * cScale, 200.0 * cScale, 1, 0, 0, uAlpha);
                        }
                        if (vh3S4PillarImg != null && uAlpha > 0.02)
                        {
                            double pGrow = System.Math.Min(1.0, up * 5.0);
                            double pw = 165.0 + (1.0 - up) * 45.0;
                            double ph = 330.0 * pGrow;
                            g.drawSkill(vh3S4PillarImg, crX, crY - ph * 0.48, pw, ph, 1, 0, 0, uAlpha * 0.95);
                        }
                        if (vh3S4HitImg != null && up < 0.45)
                        {
                            double bp = up / 0.45;
                            double bSz = 120.0 + bp * 195.0;
                            g.drawSkill(vh3S4HitImg, crX, crY - 26, bSz, bSz, 1, 0, bp * 55.0, 1.0 - bp);
                        }
                    }

                    // 5) Ve Vet Quet Loi Hoa theo dung cung vung cua chuy
                    double radRight = hammerDeg * 3.14159265 / 180.0;
                    double radWorld = (sk.hmCurDir >= 0) ? radRight : (3.14159265 - radRight);
                    double dirVx = System.Math.Cos(radWorld);
                    double dirVy = System.Math.Sin(radWorld);
                    double handX = sk.hmCurX + sk.hmCurDir * 7.0;
                    double handY = sk.hmCurY - 22.0;

                    if (drawArc && vh3S4ArcImg != null && arcAlpha > 0.02)
                    {
                        double arcDist = 34.0 * hammerScale;
                        double arcSz = 115.0 * hammerScale;
                        g.drawSkill(vh3S4ArcImg, handX + dirVx * arcDist, handY + dirVy * arcDist, arcSz, arcSz, dirVx, dirVy, 0, arcAlpha, .5, .5, sk.hmCurDir < 0);
                    }

                    // 6) Ve HAO THIEN CHUY RIG TRUC TIEP VAO BAN TAY NHAN VAT (pivot can chuy = 0.50, 0.86)
                    Image hImg = (useUltHammer && vh3S4HammerUltImg != null) ? vh3S4HammerUltImg : vh3S4HammerImg;
                    if (hImg != null)
                    {
                        double hw = 74.0 * hammerScale;
                        double hh = 86.0 * hammerScale;
                        double fadeOut = (elapsed > TOTAL_DUR_MS - 260L) ? System.Math.Max(0.0, (TOTAL_DUR_MS - elapsed) / 260.0) : 1.0;
                        g.drawSkill(hImg, handX, handY, hw, hh, dirVx, dirVy, -90.0, fadeOut, 0.50, 0.86, sk.hmCurDir < 0);
                    }

                    // 7) Ve Hieu Ung No Xung Kich Hac-Loi cho 8 bua lien hoan
                    long hAge = now - sk.hmHitMs;
                    if (hAge >= 0L && hAge < 250L && vh3S4HitImg != null)
                    {
                        double hp = hAge / 250.0;
                        double hSz = (92.0 + sk.hmLastStrikeIdx * 12.0) * (0.75 + hp * 0.65);
                        g.drawSkill(vh3S4HitImg, sk.hmHitX, sk.hmHitY, hSz, hSz, 1, 0, (sk.hmLastStrikeIdx * 43) % 360, 1.0 - hp * hp);
                    }
                    return;
                }

                EnsureVh3ArtLoaded();
                int hammerH = System.Math.Max(112, System.Math.Min(348, GameCanvas.h * 66 / 100));
                int hammerW = hammerH * 2 / 3;
                int contact = hammerH * 35 / 100;
                int fall = System.Math.Min(176, GameCanvas.h * 40 / 100);
                Image giantHammer = (vh3S1HammerImg != null) ? vh3S1HammerImg : GetTierFrame(vh3Frames, vh3Loaded, "vh3", 1, 3);
                Image craterImg   = (vh3S1CraterImg != null) ? vh3S1CraterImg : GetTierFrame(vh3Frames, vh3Loaded, "vh3", 1, 5);
                Image whirlImg    = (vh3S2WhirlImg  != null) ? vh3S2WhirlImg  : GetTierFrame(vh3Frames, vh3Loaded, "vh3", 2, 3);
                Image phantomImg  = (vh3S3PhantomImg != null) ? vh3S3PhantomImg : GetTierFrame(vh3Frames, vh3Loaded, "vh3", 3, 3);
                Image burstImg    = (vh3S3BurstImg  != null) ? vh3S3BurstImg  : GetTierFrame(vh3Frames, vh3Loaded, "vh3", 3, 5);

                if (sk.evoTier == 1)
                {
                    // BAC 1: DAI TU DI CHUY — Gap doi thoi gian (3.9s)!
                    long dur = 3900L;
                    if (elapsed > dur) { activeSkills.Remove(castKey); return; }

                    int groundY = targetY + 18;
                    if (elapsed < 1250L)
                    {
                        if (elapsed < 620L)
                        {
                            // Bua hien hinh, phong to va tu sam set tren khong trung
                            double gT = (double)elapsed / 620.0;
                            int hw = (int)(hammerW * (.37 + gT * .53));
                            int hh = (int)(hammerH * (.37 + gT * .53));
                            if (burstImg != null && elapsed > 180L)
                            {
                                int cSz = 80 + (int)(gT * 110.0);
                                DrawCentered(g, burstImg, targetX, groundY - contact - fall, cSz, cSz, 0);
                            }
                            DrawCentered(g, giantHammer, targetX, groundY - contact - fall, hw, hh, 0);
                        }
                        else
                        {
                            // Bua lao tang toc giang thang xuong kem tan anh
                            double fallT = (double)(elapsed - 620L) / 630.0;
                            double ease = fallT * fallT;
                            int curY = (groundY - contact - fall) + (int)(ease * fall);
                            int hw = (int)(hammerW * (.90 + ease * .10));
                            int hh = (int)(hammerH * (.90 + ease * .10));
                            if (fallT > 0.22)
                            {
                                double pE = (fallT - 0.22) * (fallT - 0.22);
                                int prevY = (groundY - contact - fall) + (int)(pE * fall);
                                g.drawSkill(giantHammer, targetX, prevY, hammerW * .80, hammerH * .80, 0, 1, 90, .35);
                            }
                            DrawCentered(g, giantHammer, targetX, curY, hw, hh, 0);
                        }
                    }
                    else
                    {
                        // VA CHAM TROI GIANG (1250..3900ms): Khoa cung vi tri roi + Ho no nut dat + Bua cam rung tai ho!
                        if (!sk.impactPosLocked)
                        {
                            sk.impactPosLocked = true;
                            sk.lockedX = targetX;
                            sk.lockedY = targetY;
                        }
                        int hitX = sk.lockedX;
                        int hitGroundY = sk.lockedY + 18;
                        TriggerShockOnce(c, sk, 1, 16);
                        long post = elapsed - 1250L;
                        double pT = System.Math.Min(1.0, (double)post / 2200.0);
                        float fade = (float)(1.0 - pT);
                        int shakeX = (post < 750L) ? (int)(System.Math.Sin(post * 0.14) * 9.0 * fade) : 0;
                        int shakeY = (post < 750L) ? (int)(System.Math.Cos(post * 0.16) * 5.0 * fade) : 0;

                        int cSize = 190 + (int)(pT * 150.0);
                        DrawCentered(g, craterImg, hitX + shakeX, hitGroundY - 38 + shakeY, cSize, cSize, 0);

                        // Bua khong lo cam chat trong ho no rung manh (0..1450ms sau va cham)
                        if (post < 1450L)
                        {
                            DrawCentered(g, giantHammer, hitX + shakeX, hitGroundY - contact + shakeY, hammerW, hammerH, 0);
                        }

                        // Dot no sam set 1 (0..700ms)
                        if (post < 700L && burstImg != null)
                        {
                            double bT = (double)post / 700.0;
                            int bSize = 160 + (int)(bT * 135.0);
                            DrawCentered(g, burstImg, hitX, hitGroundY - 28, bSize, bSize, 0);
                        }
                        // Dot du chan sam set 2 (820..1750ms)
                        if (post >= 820L && post < 1750L && burstImg != null)
                        {
                            TriggerShockOnce(c, sk, 2, 10);
                            double bT2 = (double)(post - 820L) / 930.0;
                            int bSize2 = 135 + (int)(bT2 * 165.0);
                            DrawCentered(g, burstImg, hitX, hitGroundY - 34, bSize2, bSize2, 2);
                        }
                    }

                    int lblX3 = sk.impactPosLocked ? sk.lockedX : targetX;
                    int lblY3 = sk.impactPosLocked ? sk.lockedY : targetY;
                    mFont.tahoma_7_red.drawString(g, "ĐẠI TU DI CHÙY!", lblX3, lblY3 - 148, mFont.CENTER);
                    return;
                }
                else if (sk.evoTier == 2)
                {
                    // BAC 2: HAO THIEN CUU TUYET — Gap doi thoi gian (4.2s)!
                    // Con loc kep nguoc chieu + 4 hu anh bua lua quay quanh + 2 nhip sam no/vong + ket lieu bung no!
                    int spins = System.Math.Max(5, sk.waveCount);
                    long spinDur = 720L;
                    long spinTotal = spins * spinDur;
                    long totalDur = spinTotal + 600L;
                    if (elapsed > totalDur) { activeSkills.Remove(castKey); return; }

                    int curSpin = System.Math.Min(spins, (int)(elapsed / spinDur) + 1);
                    TriggerShockOnce(c, sk, 20 + curSpin, 7);

                    double spinPhase = (double)(elapsed % spinDur) / (double)spinDur;
                    int flip = (((int)(elapsed / 120L)) % 2 == 0) ? 0 : 2;
                    int pulse = (int)(System.Math.Sin(spinPhase * 3.1415926) * 38.0);

                    // Lop loc ngoai & lop loc trong nguoc chieu ruc lua
                    int ww = 248 + pulse;
                    int wh = 142 + (pulse / 2);
                    DrawCentered(g, whirlImg, cx, cy - 36, ww, wh, flip);
                    DrawCentered(g, whirlImg, cx, cy - 42, (int)(ww * 0.76), (int)(wh * 0.76), (flip == 0) ? 2 : 0);

                    // 4 hu anh bua lua (2 vong ngoai + 2 vong trong nguoc chieu)
                    double rot = elapsed * 0.015;
                    for (int k = 0; k < 4; k++)
                    {
                        bool inner = (k >= 2);
                        double a = (inner ? -rot * 1.35 : rot) + (k % 2) * 3.1415926 + (inner ? 1.5708 : 0.0);
                        double rx = inner ? 58.0 : 98.0;
                        double ry = inner ? 22.0 : 38.0;
                        int hx = cx + (int)(System.Math.Cos(a) * rx);
                        int hy = cy - 36 + (int)(System.Math.Sin(a) * ry);
                        int spin = inner ? -1 : 1;
                        int hSz = inner ? 82 : 102;
                        g.drawSkill(phantomImg, hx, hy, hSz, hSz, -spin * rx * System.Math.Sin(a), spin * ry * System.Math.Cos(a), -36);
                    }

                    // 2 nhip tia no sam chop trong moi vong xoay
                    if (burstImg != null)
                    {
                        if (spinPhase < 0.28)
                        {
                            int bSize = 95 + (int)((spinPhase / 0.28) * 145.0);
                            DrawCentered(g, burstImg, cx, cy - 30, bSize, bSize, 0);
                        }
                        else if (spinPhase >= 0.50 && spinPhase < 0.78)
                        {
                            int bSize = 90 + (int)(((spinPhase - 0.50) / 0.28) * 135.0);
                            DrawCentered(g, burstImg, cx, cy - 34, bSize, bSize, 2);
                        }
                    }

                    // Pha ket lieu (600ms cuoi): Ho no + tia sam bung ra khi ngung xoay!
                    if (elapsed >= spinTotal)
                    {
                        double fP = (double)(elapsed - spinTotal) / 600.0;
                        DrawCentered(g, craterImg, cx, cy - 22, 160 + (int)(fP * 95.0), 160 + (int)(fP * 95.0), 0);
                        if (burstImg != null)
                        {
                            DrawCentered(g, burstImg, cx, cy - 30, 145 + (int)(fP * 120.0), 145 + (int)(fP * 120.0), 0);
                        }
                    }

                    mFont.tahoma_7_red.drawString(g, "HẠO THIÊN CỬU TUYỆT (" + curSpin + "/" + spins + ")!", cx, cy - 114, mFont.CENTER);
                    return;
                }
                else
                {
                    // BAC 3: LOAN PHI PHONG CHUY (81 DUONG CHUY — Gap doi thoi gian 6.58s!):
                    int waves = System.Math.Max(9, sk.waveCount);
                    long waveDur = 520L;
                    long totalDur = waves * waveDur + 1900L;
                    if (elapsed > totalDur) { activeSkills.Remove(castKey); return; }

                    Image swingImg   = (vh3S3SwingImg   != null) ? vh3S3SwingImg   : phantomImg;
                    Image barrageImg = (vh3S3BarrageImg != null) ? vh3S3BarrageImg : phantomImg;
                    Image skybeamImg = (vh3S3SkybeamImg != null) ? vh3S3SkybeamImg : craterImg;

                    long finisherStart = (long)(waves - 1) * waveDur; // 4160ms
                    int curWave = System.Math.Min(waves, (int)(elapsed / waveDur) + 1);
                    int hitsShown = System.Math.Min(81, (int)(elapsed * 81L / (finisherStart + 520L)) + 1);

                    // Dot 1..4 (0..2080ms): Vung chuy vong cung 4 tan anh + 2 bua huyen ao quay kem + 2 nhip no
                    if (elapsed < 4L * waveDur)
                    {
                        TriggerShockOnce(c, sk, 40 + curWave, 6 + curWave);
                        long inW = elapsed % waveDur;
                        double wT = (double)inW / (double)waveDur;
                        int flip = (curWave % 2 == 0) ? 2 : 0;
                        int sSize = 195 + curWave * 16 + (int)(wT * 32.0);
                        DrawCentered(g, swingImg, targetX, targetY - 26, sSize, sSize, flip);

                        // 2 bua huyen ao bay vuot theo vong cung vung chuy
                        double a = wT * 3.1415926 * ((flip == 0) ? 1.0 : -1.0);
                        int hx = targetX + (int)(System.Math.Cos(a) * 94.0);
                        int hy = targetY - 30 + (int)(System.Math.Sin(a) * 42.0);
                        g.drawSkill(phantomImg, hx, hy, 96, 96, -94 * System.Math.Sin(a), 42 * System.Math.Cos(a), flip == 0 ? -36 : 144);

                        if (inW >= 180L && burstImg != null)
                        {
                            double bp = (double)(inW - 180L) / (double)(waveDur - 180L);
                            int bSize = 100 + curWave * 12 + (int)(bp * 75.0);
                            DrawCentered(g, burstImg, targetX, targetY - 10, bSize, bSize, flip);
                        }
                    }
                    // Dot 5..8 (2080..4160ms): Con bao 81 bua da huong + vong cung xen ke + tia no lien hoan!
                    else if (elapsed < finisherStart)
                    {
                        TriggerShockOnce(c, sk, 40 + curWave, 9 + (curWave - 4));
                        long inW = elapsed % waveDur;
                        double wT = (double)inW / (double)waveDur;
                        int flip = (((int)(elapsed / 160L)) % 2 == 0) ? 0 : 2;
                        int bSize = 242 + (curWave - 4) * 18 + (int)(System.Math.Sin(wT * 3.1415926) * 32.0);
                        DrawCentered(g, barrageImg, targetX, targetY - 34, bSize, bSize, flip);

                        if (wT > 0.25 && wT < 0.80)
                        {
                            DrawCentered(g, swingImg, targetX, targetY - 24, 210, 210, (flip == 0) ? 2 : 0);
                        }

                        if (inW >= 140L && burstImg != null)
                        {
                            double bp = (double)(inW - 140L) / (double)(waveDur - 140L);
                            int fSize = 120 + (int)(bp * 95.0);
                            DrawCentered(g, burstImg, targetX, targetY - 12, fSize, fSize, flip);
                        }
                    }

                    // DON KET LIEU THU 81 (4160..6580ms): Giang thang co tan anh + Cot set choc troi + Ho no + 2 du chan!
                    if (elapsed >= finisherStart)
                    {
                        long fEl = elapsed - finisherStart;
                        int groundY = targetY + 18;
                        if (fEl < 460L)
                        {
                            double dropT = (double)fEl / 460.0;
                            double ease = dropT * dropT;
                            int curY = (groundY - contact - fall) + (int)(ease * fall);
                            if (dropT > 0.22)
                            {
                                double pE = (dropT - 0.22) * (dropT - 0.22);
                                g.drawSkill(giantHammer, targetX, groundY - contact - fall + pE * fall, hammerW * .85, hammerH * .85, 0, 1, 90, .35);
                            }
                            DrawCentered(g, giantHammer, targetX, curY, hammerW, hammerH, 0);
                        }
                        else
                        {
                            TriggerShockOnce(c, sk, 81, 20);
                            long post = fEl - 460L;
                            double pT = System.Math.Min(1.0, (double)post / 1960.0);
                            float fade = (float)(1.0 - pT);
                            int shakeX = (post < 850L) ? (int)(System.Math.Sin(post * 0.15) * 10.0 * fade) : 0;
                            int shakeY = (post < 850L) ? (int)(System.Math.Cos(post * 0.17) * 6.0 * fade) : 0;

                            // Ho no nen dat + Cot set choc troi
                            DrawCentered(g, craterImg, targetX + shakeX, groundY - 34 + shakeY, 210 + (int)(pT * 110.0), 210 + (int)(pT * 110.0), 0);
                            int sbSize = 258 + (int)(pT * 110.0);
                            DrawCentered(g, skybeamImg, targetX + shakeX, groundY - 84 + shakeY, sbSize, sbSize, 0);

                            // Dot sam no 1 (0..780ms)
                            if (post < 780L && burstImg != null)
                            {
                                double bT = (double)post / 780.0;
                                int fSize = 190 + (int)(bT * 150.0);
                                DrawCentered(g, burstImg, targetX, groundY - 26, fSize, fSize, 0);
                            }
                            // Dot du chan sam no 2 (860..1720ms)
                            if (post >= 860L && post < 1720L && burstImg != null)
                            {
                                TriggerShockOnce(c, sk, 82, 14);
                                double bT2 = (double)(post - 860L) / 860.0;
                                int fSize2 = 165 + (int)(bT2 * 165.0);
                                DrawCentered(g, burstImg, targetX, groundY - 36, fSize2, fSize2, 2);
                            }
                        }
                    }

                    string hLabel = (hitsShown >= 81)
                        ? "LOẠN PHI PHONG CHÙY — ĐÒN THỨ 81!"
                        : ("LOẠN PHI PHONG CHÙY (" + hitsShown + "/81 CHÙY)!");
                    mFont.tahoma_7_red.drawString(g, hLabel, targetX, targetY - 160, mFont.CENTER);
                    return;
                }
            }

            // =========================================================================
            // 4. NHU COT THO NGOC (V19 - Giu bo cu + tang do song dong & gap doi Skill 3):
            // =========================================================================
            if (vhId == 4)
            {
                if (sk.evoTier == 4)
                {
                    // BAC 4: NHU COT THO NGOC — THAI THAN CU VIEN GIANG LAM (TROI 500px + TRIEU HOI 20s + DAM 200ms)
                    const long SUMMON_MS = 900L;
                    const long ACTIVE_END_MS = 10900L;
                    const long TOTAL_DUR_MS = 11600L;
                    if (elapsed > TOTAL_DUR_MS) { activeSkills.Remove(castKey); return; }

                    EnsureVh4S4ArtLoaded();

                    // 1) Khoi tao danh sach muc tieu bi troi (ban kinh 500px) + vi tri Cu Vien
                    if (!sk.apeInit)
                    {
                        sk.apeInit = true;
                        sk.apeX = sk.startX;
                        sk.apeY = sk.startY;
                        sk.apeDir = (c.cdir >= 0) ? 1 : -1;
                        sk.apeLastMs = now;
                        sk.apePunching = false;
                        sk.apeLastHitCycle = -1;
                        sk.apeHitMs = -1000L;
                        sk.boundTypes = new int[32];
                        sk.boundIds = new int[32];
                        sk.boundCount = 0;
                        try
                        {
                            if (GameScr.vMob != null)
                            {
                                for (int i = 0; i < GameScr.vMob.size() && sk.boundCount < 32; i++)
                                {
                                    Mob m = (Mob)GameScr.vMob.elementAt(i);
                                    if (m == null || m.isDie || m.status == 0 || m.status == 1 || m.hp <= 0) continue;
                                    int mdx = m.x - sk.startX, mdy = m.y - sk.startY;
                                    if (mdx * mdx + mdy * mdy <= 500 * 500)
                                    {
                                        sk.boundTypes[sk.boundCount] = 1;
                                        sk.boundIds[sk.boundCount] = m.mobId;
                                        sk.boundCount++;
                                    }
                                }
                            }
                            if (GameScr.vCharInMap != null)
                            {
                                for (int i = 0; i < GameScr.vCharInMap.size() && sk.boundCount < 32; i++)
                                {
                                    Char ch = (Char)GameScr.vCharInMap.elementAt(i);
                                    if (ch == null || ch.charID == c.charID || ch.isDie || ch.cHP <= 0) continue;
                                    if (ch.charID < 0 && ch.clanID == -100) continue;
                                    if (ch.cTypePk != 5 && ch.cTypePk != 3) continue;
                                    int cdx = ch.cx - sk.startX, cdy = ch.cy - sk.startY;
                                    if (cdx * cdx + cdy * cdy <= 500 * 500)
                                    {
                                        sk.boundTypes[sk.boundCount] = 2;
                                        sk.boundIds[sk.boundCount] = ch.charID;
                                        sk.boundCount++;
                                    }
                                }
                            }
                        }
                        catch (Exception) { }
                    }

                    // 2) Ve day leo anh sang troi quanh tat ca muc tieu bi troi con song (suot 20s)
                    bool hasTarget = false;
                    int tX = (int)sk.apeX, tY = (int)sk.apeY;
                    bool foundNearestFallback = false;
                    double nearestDistSq = 1e18;
                    int fbX = 0, fbY = 0;

                    double bindPulse = 1.0 + 0.05 * System.Math.Sin(elapsed * 0.010);
                    double bindAlpha = (elapsed < 200L) ? (elapsed / 200.0)
                        : ((elapsed > ACTIVE_END_MS) ? System.Math.Max(0.0, 1.0 - (elapsed - ACTIVE_END_MS) / 700.0) : 0.92);

                    for (int bi = 0; bi < sk.boundCount; bi++)
                    {
                        int bt = sk.boundTypes[bi];
                        int bid = sk.boundIds[bi];
                        bool alive = false;
                        int ex = 0, ey = 0;
                        if (bt == 1 && GameScr.vMob != null)
                        {
                            for (int i = 0; i < GameScr.vMob.size(); i++)
                            {
                                Mob m = (Mob)GameScr.vMob.elementAt(i);
                                if (m != null && m.mobId == bid && !m.isDie && m.status != 0 && m.status != 1 && m.hp > 0)
                                {
                                    alive = true; ex = m.x; ey = m.y; break;
                                }
                            }
                        }
                        else if (bt == 2 && GameScr.vCharInMap != null)
                        {
                            for (int i = 0; i < GameScr.vCharInMap.size(); i++)
                            {
                                Char ch = (Char)GameScr.vCharInMap.elementAt(i);
                                if (ch != null && ch.charID == bid && !ch.isDie && ch.cHP > 0)
                                {
                                    alive = true; ex = ch.cx; ey = ch.cy; break;
                                }
                            }
                        }
                        if (!alive) continue;

                        if (vh4S4BindImg != null && bindAlpha > 0.02)
                        {
                            g.drawSkill(vh4S4BindImg, ex, ey - 24, 58.0 * bindPulse, 72.0 * bindPulse, 1, 0, 0, bindAlpha);
                        }

                        if (sk.targetType == bt && sk.targetId == bid)
                        {
                            hasTarget = true; tX = ex; tY = ey;
                        }
                        double ddx = ex - sk.apeX, ddy = ey - sk.apeY;
                        double dsq = ddx * ddx + ddy * ddy;
                        if (dsq < nearestDistSq)
                        {
                            nearestDistSq = dsq; fbX = ex; fbY = ey; foundNearestFallback = true;
                        }
                    }

                    // Kiem tra target server gui neu chua nam trong boundList
                    if (!hasTarget && sk.targetType != 0 && sk.targetId != -1)
                    {
                        if (sk.targetType == 1 && GameScr.vMob != null)
                        {
                            for (int i = 0; i < GameScr.vMob.size(); i++)
                            {
                                Mob m = (Mob)GameScr.vMob.elementAt(i);
                                if (m != null && m.mobId == sk.targetId && !m.isDie && m.status != 0 && m.status != 1 && m.hp > 0)
                                {
                                    hasTarget = true; tX = m.x; tY = m.y; break;
                                }
                            }
                        }
                        else if (sk.targetType == 2 && GameScr.vCharInMap != null)
                        {
                            for (int i = 0; i < GameScr.vCharInMap.size(); i++)
                            {
                                Char ch = (Char)GameScr.vCharInMap.elementAt(i);
                                if (ch != null && ch.charID == sk.targetId && !ch.isDie && ch.cHP > 0)
                                {
                                    hasTarget = true; tX = ch.cx; tY = ch.cy; break;
                                }
                            }
                        }
                    }
                    if (!hasTarget && foundNearestFallback)
                    {
                        hasTarget = true; tX = fbX; tY = fbY;
                    }

                    double dt = (now - sk.apeLastMs) / 1000.0;
                    if (dt < 0.0) dt = 0.0;
                    if (dt > 0.15) dt = 0.15;
                    sk.apeLastMs = now;

                    const double APE_SIZE = 196.0;
                    const double APE_Y_OFF = 86.0; // Bottom-aligned anchor offset

                    // 3) Giai doan trieu hoi (0..900ms)
                    if (elapsed < SUMMON_MS)
                    {
                        int sf = (int)(elapsed * 4L / SUMMON_MS);
                        if (sf > 3) sf = 3;
                        if (sf >= 2) TriggerShockOnce(c, sk, 401, 7);
                        Image sImg = vh4S4SummonFrames[sf];
                        double sc = 0.72 + 0.28 * (elapsed / (double)SUMMON_MS);
                        if (sImg != null)
                        {
                            g.drawSkill(sImg, sk.apeX, sk.apeY - APE_Y_OFF * sc, APE_SIZE * sc, APE_SIZE * sc, 1, 0, 0, 1.0, .5, .5, sk.apeDir < 0);
                        }
                        return;
                    }

                    // 4) Giai doan tan bien (20.9s..21.6s)
                    if (elapsed > ACTIVE_END_MS)
                    {
                        double fade = System.Math.Max(0.0, 1.0 - (elapsed - ACTIVE_END_MS) / (double)(TOTAL_DUR_MS - ACTIVE_END_MS));
                        Image endImg = vh4S4SummonFrames[3];
                        if (endImg != null && fade > 0.02)
                        {
                            g.drawSkill(endImg, sk.apeX, sk.apeY - APE_Y_OFF - (1.0 - fade) * 18.0, APE_SIZE, APE_SIZE, 1, 0, 0, fade, .5, .5, sk.apeDir < 0);
                        }
                        return;
                    }

                    // 5) Giai doan san duoi & dam muc tieu (20s)
                    Image drawApe = vh4S4SummonFrames[3];
                    double drawOffsetY = 0.0;

                    if (hasTarget)
                    {
                        // Muc tieu o tren cao (bay) hay o duoi dat?
                        bool isAirborne = (tY < sk.apeY - 38.0);
                        int faceDir = (tX >= sk.apeX) ? 1 : -1;
                        double standX = tX - faceDir * 56.0;
                        double standY = isAirborne ? System.Math.Min(sk.startY, tY + 62.0) : tY;

                        double dxS = standX - sk.apeX;
                        double dyS = standY - sk.apeY;
                        double distStand = System.Math.Sqrt(dxS * dxS + dyS * dyS);
                        double dxT = tX - sk.apeX;
                        double dyT = tY - sk.apeY;
                        double distTarget = System.Math.Sqrt(dxT * dxT + dyT * dyT);

                        // Phai tiep can muc tieu moi duoc tung don dam!
                        if (distStand > 28.0 && distTarget > 88.0)
                        {
                            sk.apePunching = false;
                            double step = 760.0 * dt;
                            if (step >= distStand)
                            {
                                sk.apeX = standX;
                                sk.apeY = standY;
                            }
                            else
                            {
                                sk.apeX += (dxS / distStand) * step;
                                sk.apeY += (dyS / distStand) * step;
                            }
                            if (System.Math.Abs(dxS) > 3.0) sk.apeDir = (dxS >= 0.0) ? 1 : -1;

                            int rf = (int)((elapsed / 95L) % 4L);
                            drawApe = vh4S4RunFrames[rf];
                            drawOffsetY = -System.Math.Abs(System.Math.Sin(elapsed * 0.011)) * 20.0;
                        }
                        else
                        {
                            // Da tiep can -> dam lien tuc toc danh 200ms!
                            sk.apeDir = faceDir;
                            if (!sk.apePunching)
                            {
                                sk.apePunching = true;
                                sk.apePunchStartMs = now;
                                sk.apeLastHitCycle = -1;
                            }
                            long pEl = now - sk.apePunchStartMs;
                            int cycle = (int)(pEl / 200L);
                            int pf = (int)((pEl % 200L) / 50L);
                            if (pf < 0) pf = 0;
                            if (pf > 3) pf = 3;

                            // Muc tieu o tren khong -> dam len cao; muc tieu o duoi -> dam dam xuong dat!
                            drawApe = isAirborne ? vh4S4PunchUpFrames[pf] : vh4S4PunchDownFrames[pf];

                            if (pf >= 2 && cycle != sk.apeLastHitCycle)
                            {
                                sk.apeLastHitCycle = cycle;
                                sk.apeHitMs = now;
                                sk.apeHitX = tX;
                                sk.apeHitY = tY - 18;
                                if ((cycle % 3) == 0)
                                {
                                    TriggerShockOnce(c, sk, 500 + cycle, 4);
                                }
                            }
                        }
                    }
                    else
                    {
                        sk.apePunching = false;
                        drawApe = vh4S4SummonFrames[3];
                    }

                    if (drawApe != null)
                    {
                        g.drawSkill(drawApe, sk.apeX, sk.apeY - APE_Y_OFF + drawOffsetY, APE_SIZE, APE_SIZE, 1, 0, 0, 1.0, .5, .5, sk.apeDir < 0);
                    }

                    // 6) Hieu ung no xung kich khi cu dam trung muc tieu
                    long hitAge = now - sk.apeHitMs;
                    if (hitAge >= 0L && hitAge < 185L && vh4S4HitImg != null)
                    {
                        double hp = hitAge / 185.0;
                        double hSz = 78.0 + hp * 58.0;
                        double hAlpha = 1.0 - hp * hp;
                        g.drawSkill(vh4S4HitImg, sk.apeHitX, sk.apeHitY, hSz, hSz, 1, 0, (sk.apeLastHitCycle * 37) % 360, hAlpha);
                    }
                    return;
                }

                if (sk.evoTier == 1)
                {
                    // BAC 1: VO DICH KIM THAN — Giu chuan 5s khop server, them vong hao quang & 8 hat kim quang!
                    long dur = 5000L;
                    if (elapsed > dur) { activeSkills.Remove(castKey); return; }

                    int f = (elapsed < 450L) ? (int)(elapsed * 3L / 450L) : (3 + (int)((elapsed / 160L) % 5L));
                    if (f > 7) f = 7;
                    Image fr = GetTierFrame(vh4Frames, vh4Loaded, "vh4", 1, f);
                    DrawCentered(g, fr, cx, cy - 34, 152, 152, 0);

                    double rot = elapsed * 0.0065;
                    int pulse = (int)(System.Math.Sin(elapsed * 0.012) * 4.0);
                    int r = 38 + pulse;
                    g.setColor(0xFACC15, 0.16f);
                    g.fillRect(cx - r + 6, cy - 28 - r + 6, (r - 6) * 2, (r - 6) * 2);
                    DrawEllipseRing(g, cx, cy - 28, r, r + 4, 0xFACC15, 0.95f, 22, rot);
                    DrawEllipseRing(g, cx, cy - 28, r - 5, r - 1, 0xFFFFFF, 0.80f, 18, -rot * 1.4);
                    DrawEllipseRing(g, cx, cy - 28, r + 7, r + 10, 0xFEF08A, 0.45f, 20, rot * 0.7);
                    DrawEllipseRing(g, cx, cy - 2, 38, 14, 0xF59E0B, 0.90f, 18, rot * 1.8);

                    for (int k = 0; k < 8; k++)
                    {
                        double ph = ((elapsed + k * 140L) % 900L) / 900.0;
                        double a = rot * 2.0 + k * 0.7854;
                        int px = cx + (int)(System.Math.Cos(a) * 32.0);
                        int py = cy - 4 - (int)(ph * 68.0);
                        g.setColor(0xFEF08A, (float)(1.0 - ph));
                        g.fillRect(px - 2, py - 2, 4, 4);
                    }

                    int rem = System.Math.Max(1, (int)((dur - elapsed + 999L) / 1000L));
                    mFont.tahoma_7b_yellow.drawString(g, "VÔ ĐỊCH KIM THÂN (MIỄN 100% ST • " + rem + "s)!", cx, cy - 114, mFont.CENTER);
                    return;
                }
                else if (sk.evoTier == 2)
                {
                    // BAC 2: NHU COT TOA — Giu chuan 5s troi cung + them nhip song khoa xich & bung no moi 0.9s!
                    long dur = 5000L;
                    if (elapsed > dur) { activeSkills.Remove(castKey); return; }

                    double shootT = System.Math.Min(1.0, elapsed / 480.0);
                    int tipX = cx + (int)((targetX - cx) * shootT);
                    int tipY = (cy - 26) + (int)((targetY - (cy - 26)) * shootT);
                    for (int k = -1; k <= 1; k++)
                    {
                        int sy = cy - 26 + k * 10;
                        int ey = tipY + k * 12;
                        DrawJaggedBolt(g, cx, sy, tipX, ey, tick + k * 7, 0xEC4899, 0xFFFFFF, (elapsed < 1600L) ? 2 : 1);
                    }

                    if (elapsed >= 450L)
                    {
                        TriggerShockOnce(c, sk, 42, 7);
                        int f = (elapsed < 850L) ? (int)((elapsed - 450L) * 3L / 400L) : (3 + (int)((elapsed / 170L) % 5L));
                        if (f > 7) f = 7;
                        Image fr = GetTierFrame(vh4Frames, vh4Loaded, "vh4", 2, f);
                        DrawCentered(g, fr, targetX, targetY - 14, 158, 158, 0);

                        double rot = elapsed * 0.008;
                        DrawEllipseRing(g, targetX, targetY - 12, 34, 14, 0xEC4899, 0.95f, 18, rot);
                        DrawEllipseRing(g, targetX, targetY + 4, 38, 15, 0xF472B6, 0.90f, 18, -rot * 1.3);
                        DrawEllipseRing(g, targetX, targetY + 20, 32, 12, 0xFFFFFF, 0.80f, 16, rot * 1.6);

                        // Song khoa xich bung nhip moi 900ms
                        double waveP = (double)((elapsed - 450L) % 900L) / 900.0;
                        DrawEllipseRing(g, targetX, targetY + 2, 24 + (int)(waveP * 38.0), 10 + (int)(waveP * 18.0), 0xF472B6, (float)(0.85 * (1.0 - waveP)), 18, rot);

                        DrawThickBeam(g, targetX - 24, targetY - 22, targetX + 24, targetY + 18, 1, 0xEC4899, 0xFFFFFF, 0.85f);
                        DrawThickBeam(g, targetX + 24, targetY - 22, targetX - 24, targetY + 18, 1, 0xEC4899, 0xFFFFFF, 0.85f);
                    }

                    int rem = System.Math.Max(1, (int)((dur - elapsed + 999L) / 1000L));
                    mFont.tahoma_7b_yellow.drawString(g, "NHU CỐT TỎA (TRÓI CỨNG " + rem + "s)!", targetX, targetY - 104, mFont.CENTER);
                    return;
                }
                else
                {
                    // BAC 3: PHONG MA NHU HOAN — Gap doi thoi gian (3.7s) + 6 nhat cao lien hoan & song du chan!
                    long dur = 3700L;
                    if (elapsed > dur) { activeSkills.Remove(castKey); return; }

                    int faceDir = (hasLiveEnemy || sk.tx >= 0) ? ((targetX >= sk.startX) ? 1 : -1) : charDir;
                    int trans = (faceDir < 0) ? 2 : 0;

                    if (elapsed < 1100L)
                    {
                        float dashA = (elapsed < 480L) ? 0.95f : (1.0f - (elapsed - 480L) / 620f);
                        DrawThickBeam(g, sk.startX, sk.startY, targetX, targetY, 4, 0xEC4899, 0xFFFFFF, dashA);
                        DrawThickBeam(g, sk.startX, sk.startY - 10, targetX, targetY - 10, 2, 0xA855F7, 0xFCE7F3, dashA * 0.8f);
                    }

                    int f = System.Math.Min(7, (int)(elapsed * 8L / dur));
                    Image fr = GetTierFrame(vh4Frames, vh4Loaded, "vh4", 3, f);
                    int size = (f >= 2 && f <= 6) ? 218 : 185;
                    int shakeX = (f >= 2 && f <= 6) ? (int)(System.Math.Sin(elapsed * 0.16) * 8.0) : 0;
                    DrawCentered(g, fr, targetX + shakeX, targetY - 22, size, size, trans);

                    // 6 nhat cao lien hoan chia deu suot 3.7s
                    long[] clawTimes = { 350L, 760L, 1170L, 1580L, 1990L, 2400L };
                    double[] clawAngs = { 0.62, -0.62, 0.18, -0.25, 0.78, -0.78 };
                    int clawsDone = 0;
                    for (int k = 0; k < 6; k++)
                    {
                        long cEl = elapsed - clawTimes[k];
                        if (cEl < 0L) continue;
                        clawsDone = System.Math.Min(3, (k / 2) + 1);
                        if (cEl < 700L)
                        {
                            TriggerShockOnce(c, sk, 50 + k, 8 + k);
                            float ca = 1.0f - (float)cEl / 700f;
                            DrawClawTriple(g, targetX, targetY - 4, 50 + k * 6, clawAngs[k], 0xF43F5E, 0xFFFFFF, ca);
                            DrawImpactBurst(g, targetX, targetY - 4, 44 + k * 8, 8, k * 17 + tick, 0xEC4899, 0xFEF08A, ca * 0.9f);
                            DrawEllipseRing(g, targetX, targetY - 4, 28 + (int)((1.0f - ca) * 58.0f), 14 + (int)((1.0f - ca) * 28.0f), 0xF43F5E, ca * 0.7f, 16, elapsed * 0.01);
                        }
                    }

                    string pTxt = (clawsDone > 0) ? ("PHONG MA NHU HOÀN (-" + (clawsDone * 10) + "% HP)!") : "PHONG MA NHU HOÀN!";
                    mFont.tahoma_7_red.drawString(g, pTxt, targetX, targetY - 126, mFont.CENTER);
                    return;
                }
            }

            // =========================================================================
            // 5. BACH HO / DAI LUC KIM CUONG HO (V19 - GAP DOI THOI GIAN + CHEM THEM HIEU UNG ANH VE):
            //    - Bac 1: Bach Ho Liet Quang Ba (3.3s: Tu nang luong + gam -> Chum song nhip dap + 3 vu no doc duong!)
            //    - Bac 2: Bach Ho Luu Tinh Vu (4.9s: 2 dot Su Hong -> 18 Thien Thach Ho Viem 6 dot + vu no keo dai!)
            //    - Bac 3: Thon Thien Ho Vuong Tram (5.5s: Su Hong -> 5 luot xe mong vuot -> Ham rang + 2 du chan no!)
            // =========================================================================
            if (vhId == 5)
            {
                if (sk.evoTier == 4)
                {
                    // BAC 4: VO HON DUNG HOP KY — U MINH BACH HO (Kim Cuong Bach Ho + U Minh Linh Mieu)
                    const long FUSION_END_MS = 1350L;
                    const long ROAR_END_MS   = 2150L;
                    const long CLAW_END_MS   = 3950L;
                    const long BEAM_START_MS = 4250L;
                    const long BEAM_END_MS   = 5150L;
                    const long TOTAL_DUR_MS  = 5600L;

                    if (elapsed > TOTAL_DUR_MS) { activeSkills.Remove(castKey); return; }

                    EnsureVh5S4ArtLoaded();

                    int umFaceDir = (c.cdir >= 0) ? 1 : -1;
                    int tx, ty;
                    if (ResolveLiveTarget(c, sk, out tx, out ty))
                    {
                        umFaceDir = (tx >= cx) ? 1 : -1;
                    }
                    bool mirror = (umFaceDir < 0);
                    int centerX = cx;
                    int centerY = cy - 68;

                    // 1) Giai doan 1: Song Thu Xuat Hien & Dung Hop Am-Duong (0..1350ms)
                    if (elapsed < FUSION_END_MS)
                    {
                        double p = elapsed / (double)FUSION_END_MS;
                        double radius = 148.0 * (1.0 - p * p);
                        double swirlAng = p * 4.4;
                        double fadeMerge = (p < 0.80) ? 1.0 : System.Math.Max(0.0, (1.0 - p) / 0.20);

                        // Vong dung hop trang-tim xoay tang toc giua trung tam
                        if (vh5S4FusionRingImg != null)
                        {
                            double rSz = 78.0 + p * 168.0;
                            g.drawSkill(vh5S4FusionRingImg, centerX, centerY, rSz, rSz, 1, 0, p * 420.0, System.Math.Min(1.0, p * 1.6));
                        }

                        // Kim Cuong Bach Ho (trai) & U Minh Linh Mieu (phai) lao xoan oc vao nhau!
                        double bx = centerX - System.Math.Cos(swirlAng) * radius;
                        double by = centerY - System.Math.Sin(swirlAng) * (radius * 0.45);
                        double mx = centerX + System.Math.Cos(swirlAng) * radius;
                        double my = centerY + System.Math.Sin(swirlAng) * (radius * 0.45);

                        if (vh5S4WhiteTigerImg != null && fadeMerge > 0.02)
                        {
                            g.drawSkill(vh5S4WhiteTigerImg, bx, by, 142.0, 142.0, 1, 0, 0, fadeMerge, .5, .5, bx > centerX);
                        }
                        if (vh5S4ShadowCatImg != null && fadeMerge > 0.02)
                        {
                            g.drawSkill(vh5S4ShadowCatImg, mx, my, 128.0, 128.0, 1, 0, 0, fadeMerge, .5, .5, mx < centerX);
                        }
                        if (p > 0.85)
                        {
                            TriggerShockOnce(c, sk, 5401, 8);
                            if (vh5S4HitImg != null)
                            {
                                double bp = (p - 0.85) / 0.15;
                                g.drawSkill(vh5S4HitImg, centerX, centerY, 95.0 + bp * 155.0, 95.0 + bp * 155.0, 1, 0, bp * 60.0, 1.0);
                            }
                        }
                        return;
                    }

                    // 2) Giai doan 2: U Minh Bach Ho Giang Lam & Gam Uy Ap (1350..2150ms)
                    if (elapsed < ROAR_END_MS)
                    {
                        double p = (elapsed - FUSION_END_MS) / (double)(ROAR_END_MS - FUSION_END_MS);
                        Image umImg = (p < 0.42) ? vh5S4UmFrames[0] : vh5S4UmFrames[1];
                        double sc = 0.84 + 0.18 * System.Math.Min(1.0, p * 2.0);
                        if (vh5S4FusionRingImg != null && p < 0.70)
                        {
                            double rp = p / 0.70;
                            g.drawSkill(vh5S4FusionRingImg, centerX, centerY, 160.0 + rp * 160.0, 160.0 + rp * 160.0, 1, 0, rp * 220.0, (1.0 - rp) * 0.85);
                        }
                        if (umImg != null)
                        {
                            g.drawSkill(umImg, centerX, centerY - 6, 240.0 * sc, 240.0 * sc, 1, 0, 0, 1.0, .5, .5, mirror);
                        }
                        if (p >= 0.44)
                        {
                            TriggerShockOnce(c, sk, 5402, 9);
                            if (vh5S4HitImg != null)
                            {
                                double rp = (p - 0.44) / 0.56;
                                g.drawSkill(vh5S4HitImg, centerX, centerY - 12, 110.0 + rp * 210.0, 110.0 + rp * 210.0, 1, 0, rp * 45.0, (1.0 - rp) * 0.88);
                            }
                        }
                        return;
                    }

                    // 3) Giai doan 3: 3 Nhat U Minh Cu Trao Lien Hoan (2150..3950ms, moi dot 600ms)
                    if (elapsed < CLAW_END_MS)
                    {
                        long cEl = elapsed - ROAR_END_MS;
                        int wave = (int)(cEl / 600L);
                        if (wave > 2) wave = 2;
                        double wp = (cEl - wave * 600L) / 600.0;

                        // U Minh Bach Ho lao vo ve truoc khi cao
                        double lunge = System.Math.Sin(wp * 3.14159) * 34.0 * umFaceDir;
                        Image umImg = (wp < 0.72) ? vh5S4UmFrames[2] : vh5S4UmFrames[1];
                        if (umImg != null)
                        {
                            g.drawSkill(umImg, centerX + lunge, centerY - 6, 244.0, 244.0, 1, 0, 0, 1.0, .5, .5, mirror);
                        }

                        if (wp >= 0.25) TriggerShockOnce(c, sk, 5410 + wave, 7);

                        // Ve Cu Trao xe khong gian & no trung don tren toan bo ke dich trong 620px
                        int[] exs = new int[20];
                        int[] eys = new int[20];
                        int eCnt = CollectNearestEnemies(c, 20, 620, exs, eys);
                        double clawAng = (wave == 0) ? -22.0 : ((wave == 1) ? 28.0 : -8.0);
                        double clawAlpha = (wp < 0.20) ? (wp / 0.20) : System.Math.Max(0.0, 1.0 - (wp - 0.20) / 0.80);

                        if (vh5S4ClawSlashImg != null && clawAlpha > 0.02)
                        {
                            double cSz = 168.0 + wp * 64.0;
                            g.drawSkill(vh5S4ClawSlashImg, centerX + umFaceDir * 115, centerY + 12, cSz, cSz, 1, 0, clawAng, clawAlpha, .5, .5, mirror);
                        }
                        for (int ei = 0; ei < eCnt; ei++)
                        {
                            if (vh5S4ClawSlashImg != null && clawAlpha > 0.02)
                            {
                                g.drawSkill(vh5S4ClawSlashImg, exs[ei], eys[ei], 110.0 + wp * 32.0, 110.0 + wp * 32.0, 1, 0, clawAng + (ei % 3) * 18.0, clawAlpha * 0.92, .5, .5, (ei % 2 == 1) ^ mirror);
                            }
                            if (vh5S4HitImg != null && wp >= 0.28 && wp <= 0.88)
                            {
                                double hp = (wp - 0.28) / 0.60;
                                g.drawSkill(vh5S4HitImg, exs[ei], eys[ei], 74.0 + hp * 54.0, 74.0 + hp * 54.0, 1, 0, (wave * 40 + ei * 23) % 360, 1.0 - hp * hp);
                            }
                        }
                        return;
                    }

                    // 4) Giai doan 4: U MINH BACH HO PHA THIEN BA — Cu Phao Nang Luong xuyen man hinh (3950..5600ms)
                    double endFade = (elapsed > BEAM_END_MS) ? System.Math.Max(0.0, 1.0 - (elapsed - BEAM_END_MS) / (double)(TOTAL_DUR_MS - BEAM_END_MS)) : 1.0;
                    Image fireImg = (elapsed <= BEAM_END_MS) ? vh5S4UmFrames[3] : vh5S4UmFrames[1];
                    if (fireImg != null && endFade > 0.02)
                    {
                        g.drawSkill(fireImg, centerX, centerY - 6 - (1.0 - endFade) * 20.0, 246.0, 246.0, 1, 0, 0, endFade, .5, .5, mirror);
                    }

                    int mouthX = centerX + umFaceDir * 72;
                    int mouthY = centerY + 12;

                    if (elapsed < BEAM_START_MS)
                    {
                        // Tu cau nang luong trang-tim tai mieng ho (3950..4250ms)
                        double cp = (elapsed - CLAW_END_MS) / (double)(BEAM_START_MS - CLAW_END_MS);
                        if (vh5S4FusionRingImg != null)
                        {
                            double rSz = 128.0 * (1.0 - cp * 0.45);
                            g.drawSkill(vh5S4FusionRingImg, mouthX, mouthY, rSz, rSz, 1, 0, cp * 360.0, 0.95);
                        }
                    }
                    else if (elapsed <= BEAM_END_MS)
                    {
                        // Ban Cu Phao U Minh Pha Thien Ba! (4250..5150ms)
                        TriggerShockOnce(c, sk, 5499, 12);
                        double bp = (elapsed - BEAM_START_MS) / (double)(BEAM_END_MS - BEAM_START_MS);
                        double grow = System.Math.Min(1.0, bp * 5.0);
                        double bAlpha = (bp < 0.72) ? 1.0 : System.Math.Max(0.0, (1.0 - bp) / 0.28);
                        double bw = 560.0 * grow;
                        double bh = 210.0 * (0.85 + 0.18 * System.Math.Sin(bp * 22.0));

                        if (vh5S4BeamImg != null && bAlpha > 0.02)
                        {
                            // Pivot 0.04 theo chieu ngang de goc phao dinh chat vao mieng ho va phong dai ra 560px!
                            g.drawSkill(vh5S4BeamImg, mouthX, mouthY, bw, bh, umFaceDir, 0, 0, bAlpha, 0.04, 0.50, false);
                        }

                        // No xung kich lien hoan tren tat ca muc tieu trong tam 650px
                        int[] exs = new int[20];
                        int[] eys = new int[20];
                        int eCnt = CollectNearestEnemies(c, 20, 650, exs, eys);
                        if (vh5S4HitImg != null && bAlpha > 0.02)
                        {
                            double pulse = (elapsed % 180L) / 180.0;
                            for (int ei = 0; ei < eCnt; ei++)
                            {
                                g.drawSkill(vh5S4HitImg, exs[ei], eys[ei], 96.0 + pulse * 68.0, 96.0 + pulse * 68.0, 1, 0, (int)(elapsed * 0.3 + ei * 37) % 360, (1.0 - pulse * 0.5) * bAlpha);
                            }
                        }
                    }
                    return;
                }

                EnsureVh5ArtLoaded();
                int faceDir = (hasLiveEnemy || sk.tx >= 0) ? ((targetX >= cx) ? 1 : -1) : charDir;
                int faceTrans = (faceDir < 0) ? 2 : 0;

                if (sk.evoTier == 1)
                {
                    // BAC 1: BACH HO LIET QUANG BA — Gap doi thoi gian (3.3s)!
                    long dur = 3300L;
                    if (elapsed > dur) { activeSkills.Remove(castKey); return; }

                    if (!sk.castDirLocked)
                    {
                        sk.castDirLocked = true;
                        sk.lockedCastDir = faceDir;
                        sk.lockedStartX = cx;
                        sk.lockedStartY = cy;
                        sk.lockedAimX = hasLiveEnemy ? targetX : (cx + faceDir * 554);
                        sk.lockedAimY = hasLiveEnemy ? targetY : (cy - 36);
                    }
                    int bDir = sk.lockedCastDir;
                    int bTrans = (bDir < 0) ? 2 : 0;
                    int bCx = sk.lockedStartX;
                    int bCy = sk.lockedStartY;
                    int bTx = sk.lockedAimX;
                    int bTy = sk.lockedAimY;

                    // Pha 1 (0..820ms): Bach Ho Kim Cuong tu khi + vong gam nang luong truoc mat nhan vat
                    if (elapsed < 820L)
                    {
                        double p = System.Math.Min(1.0, (double)elapsed / 560.0);
                        if (vh5AuraImg != null)
                        {
                            int aSz = 110 + (int)(p * 65.0);
                            DrawCentered(g, vh5AuraImg, bCx + bDir * 28, bCy - 38, aSz, aSz, bTrans);
                        }
                        if (vh5RoarImg != null && elapsed >= 220L)
                        {
                            double rp = (double)(elapsed - 220L) / 600.0;
                            int rSz = 70 + (int)(rp * 130.0);
                            DrawCentered(g, vh5RoarImg, bCx + bDir * 44, bCy - 38, rSz, rSz, 0);
                        }
                        if (vh5T1TigerImg != null)
                        {
                            int tw = 118 + (int)(p * 62.0);
                            int th = (tw * 3) / 4;
                            DrawCentered(g, vh5T1TigerImg, bCx + bDir * (28 + (int)(p * 28.0)), bCy - 38, tw, th, bTrans);
                        }
                    }

                    // Pha 2 (620..3300ms): BACH HO LIET QUANG BA keo dai nhip dap + 3 vu no lien hoan doc chum song!
                    if (elapsed >= 620L && vh5S1BeamImg != null)
                    {
                        TriggerShockOnce(c, sk, 51, 13);
                        long bEl = elapsed - 620L;
                        double stretch = System.Math.Min(1.0, (double)bEl / 420.0);
                        double vx = bTx - bCx, vy = bTy - (bCy - 36);
                        double distance = System.Math.Sqrt(vx * vx + vy * vy);
                        if (distance < 1) { vx = bDir; vy = 0; distance = 1; }
                        double start = System.Math.Min(44, distance * .22);
                        double reach = System.Math.Max(distance + 20, 554);
                        int bw = (int)((reach - start) * stretch);
                        int bPulse = (int)(System.Math.Sin(bEl * 0.022) * 18.0);
                        int bh = (bEl > 2180L)
                            ? (int)(182.0 * System.Math.Max(0.2, 1.0 - (double)(bEl - 2180L) / 500.0))
                            : (182 + bPulse);
                        double bx = bCx + vx / distance * (start + bw * .5);
                        double by = bCy - 36 + vy / distance * (start + bw * .5);
                        g.drawSkill(vh5S1BeamImg, bx, by, bw, bh, vx, vy);

                        // 3 vu no lien hoan doc theo chum song phao nang luong!
                        if (vh5S2ExplodeImg != null)
                        {
                            long[] expTimes = { 240L, 860L, 1480L };
                            for (int k = 0; k < 3; k++)
                            {
                                long eEl = bEl - expTimes[k];
                                if (eEl >= 0L && eEl <= 820L)
                                {
                                    TriggerShockOnce(c, sk, 52 + k, 8);
                                    double ep = (double)eEl / 820.0;
                                    int eSize = 92 + k * 14 + (int)(ep * 98.0);
                                    double along = reach * (k + 1) / 3.0;
                                    int ex = bCx + (int)(vx * along / distance);
                                    int ey = bCy - 36 + (int)(vy * along / distance);
                                    DrawCentered(g, vh5S2ExplodeImg, ex, ey, eSize, eSize, (k % 2 == 0) ? 0 : 2);
                                }
                            }
                        }
                    }

                    mFont.tahoma_7b_yellow.drawString(g, "BẠCH HỔ LIỆT QUANG BA!", bCx, bCy - 110, mFont.CENTER);
                    return;
                }
                else if (sk.evoTier == 2)
                {
                    // BAC 2: BACH HO LUU TINH VU — Gap doi thoi gian (4.9s) + 18 Thien Thach Ho Viem (6 dot)!
                    long dur = 4900L;
                    if (elapsed > dur) { activeSkills.Remove(castKey); return; }

                    // 0..1350ms: Bach Ho Liet Diem nhay cao gam 2 dot Su Hong trieu hoi mua thien thach
                    if (elapsed < 1350L)
                    {
                        TriggerShockOnce(c, sk, 52, 11);
                        double rT = (double)elapsed / 1350.0;
                        if (vh5AuraImg != null)
                        {
                            int aSz = 140 + (int)(System.Math.Sin(rT * 3.1415926) * 65.0);
                            DrawCentered(g, vh5AuraImg, cx, cy - 72, aSz, aSz, 0);
                        }
                        if (vh5RoarImg != null)
                        {
                            if (elapsed < 760L)
                            {
                                int rSize = 110 + (int)((elapsed / 760.0) * 195.0);
                                DrawCentered(g, vh5RoarImg, cx, cy - 58, rSize, rSize, 0);
                            }
                            if (elapsed >= 520L)
                            {
                                int rSize2 = 120 + (int)(((elapsed - 520L) / 830.0) * 215.0);
                                DrawCentered(g, vh5RoarImg, cx, cy - 62, rSize2, rSize2, 2);
                            }
                        }
                        if (vh5T2TigerImg != null)
                        {
                            DrawCentered(g, vh5T2TigerImg, cx, cy - 72 - (int)(rT * 34.0), 178, 134, faceTrans);
                        }
                    }

                    // 480..4900ms: 6 dot x 3 = 18 Thien Thach Ho Viem KHOA VI TRI MAT DAT luc tung chieu (khong chay theo nhan vat)
                    int rainX = (sk.startX > 0) ? sk.startX : cx;
                    int rainY = (sk.startY > 0) ? sk.startY : cy;
                    int rainDir = (sk.tx >= 0 && sk.tx != rainX) ? ((sk.tx >= rainX) ? 1 : -1) : 1;
                    int[] offsets = { -195, -95, 15, 120, 210, -145, -35, 75, 175, -110, 40, 150, -175, -55, 65, 190, -125, 105 };
                    for (int i = 0; i < 18; i++)
                    {
                        int wave = i / 3;
                        long mStart = 480L + wave * 540L + (i % 3) * 135L;
                        long mEl = elapsed - mStart;
                        if (mEl < 0L) continue;

                        int landX = rainX + offsets[i] * rainDir;
                        int landY = rainY - 8 + ((i % 3) - 1) * 14;
                        long fallDur = 540L;

                        if (mEl <= fallDur)
                        {
                            double t = (double)mEl / (double)fallDur;
                            double ease = t * t;
                            int startX = landX - rainDir * 185;
                            int startY = landY - 275;
                            int curX = startX + (int)((landX - startX) * ease);
                            int curY = startY + (int)((landY - startY) * ease);
                            int mSize = 88 + (i % 3) * 14;
                            if (vh5S2MeteorImg != null)
                            {
                                if (t > 0.16)
                                {
                                    double pE = (t - 0.16) * (t - 0.16);
                                    g.drawSkill(vh5S2MeteorImg, startX + (int)((landX - startX) * pE), startY + (int)((landY - startY) * pE), (int)(mSize * 0.72), (int)(mSize * 0.72), landX - startX, landY - startY, 45);
                                }
                                g.drawSkill(vh5S2MeteorImg, curX, curY, mSize, mSize, landX - startX, landY - startY, 45);
                            }
                        }
                        else if (mEl <= fallDur + 760L)
                        {
                            TriggerShockOnce(c, sk, 53 + wave, 8);
                            if (vh5S2ExplodeImg != null)
                            {
                                double ep = (double)(mEl - fallDur) / 760.0;
                                int eSize = 110 + (int)(ep * 105.0);
                                DrawCentered(g, vh5S2ExplodeImg, landX, landY - 24, eSize, eSize, (i % 2 == 0) ? 0 : 2);
                            }
                        }
                    }

                    mFont.tahoma_7_red.drawString(g, "BẠCH HỔ LƯU TINH VŨ (18 THIÊN THẠCH)!", cx, cy - 132, mFont.CENTER);
                    return;
                }
                else
                {
                    // BAC 3: THON THIEN HO VUONG TRAM — Gap doi thoi gian (5.5s)!
                    // Su Hong -> 5 luot xe mong vuot da huong -> Bo lao -> Ham rang Thon Thien + 2 du chan no!
                    long dur = 5500L;
                    if (elapsed > dur) { activeSkills.Remove(castKey); return; }

                    int tx = targetX;
                    int ty = targetY - 12;

                    // Pha 1 (0..1100ms): Su Hong + Hao quang trieu hoi Than Thu Bach Ho Vuong co canh
                    if (elapsed < 1100L)
                    {
                        TriggerShockOnce(c, sk, 60, 12);
                        double p = (double)elapsed / 1100.0;
                        if (vh5AuraImg != null)
                        {
                            int aSz = 165 + (int)(System.Math.Sin(p * 3.1415926) * 65.0);
                            DrawCentered(g, vh5AuraImg, cx + faceDir * 24, cy - 86, aSz, aSz, 0);
                        }
                        if (vh5RoarImg != null)
                        {
                            int rSize = 125 + (int)(p * 215.0);
                            DrawCentered(g, vh5RoarImg, cx, cy - 52, rSize, rSize, 0);
                        }
                        if (vh5T3KingImg != null)
                        {
                            DrawCentered(g, vh5T3KingImg, cx + faceDir * 24, cy - 86 - (int)(System.Math.Sin(p * 3.1415926) * 14.0), 208, 156, faceTrans);
                        }
                    }

                    // Pha 2 (1050..3150ms): 5 nhat luot cao xe ngang-cheo lien hoan xuyen qua muc tieu!
                    for (int s = 0; s < 5; s++)
                    {
                        long sStart = 1050L + s * 390L;
                        long sEl = elapsed - sStart;
                        if (sEl < 0L || sEl > 560L) continue;

                        int dir = faceDir * ((s % 2 == 0) ? 1 : -1);
                        if (sEl < 310L && vh5T3KingImg != null)
                        {
                            double dp = (double)sEl / 310.0;
                            int dx0 = tx - dir * 190;
                            int dx1 = tx + dir * 155;
                            int dy0 = ty - 100 + (s % 3) * 38;
                            int dy1 = ty + 20 - (s % 3) * 20;
                            int bx = dx0 + (int)((dx1 - dx0) * dp);
                            int by = dy0 + (int)((dy1 - dy0) * dp);
                            DrawCentered(g, vh5T3KingImg, bx, by, 200, 150, (dir < 0) ? 2 : 0);
                        }
                        if (sEl >= 120L && vh5ClawImg != null)
                        {
                            TriggerShockOnce(c, sk, 61 + s, 9 + s);
                            double cp = (double)(sEl - 120L) / 440.0;
                            int cSize = 132 + s * 14 + (int)(cp * 68.0);
                            DrawCentered(g, vh5ClawImg, tx, ty - 6, cSize, cSize, (s % 2 == 0) ? 0 : 2);
                        }
                    }

                    // Pha 3 (3150..5500ms): DON KET LIEU — Bo lao co tan anh -> HAM RANG THON THIEN + 2 du chan no!
                    if (elapsed >= 3150L)
                    {
                        long fEl = elapsed - 3150L;
                        if (fEl < 420L)
                        {
                            double dp = (double)fEl / 420.0;
                            int ky = (ty - 205) + (int)(dp * dp * 168.0);
                            if (vh5T3KingImg != null)
                            {
                                if (dp > 0.22)
                                {
                                    double pE = (dp - 0.22) * (dp - 0.22);
                                    DrawCentered(g, vh5T3KingImg, tx, (ty - 205) + (int)(pE * 168.0), 205, 154, faceTrans);
                                }
                                DrawCentered(g, vh5T3KingImg, tx, ky, 248, 186, faceTrans);
                            }
                        }
                        else
                        {
                            TriggerShockOnce(c, sk, 68, 20);
                            long post = fEl - 420L;
                            double pT = System.Math.Min(1.0, (double)post / 1930.0);
                            float fade = (float)(1.0 - pT);
                            int shX = (post < 850L) ? (int)(System.Math.Sin(post * 0.16) * 10.0 * fade) : 0;
                            int shY = (post < 850L) ? (int)(System.Math.Cos(post * 0.18) * 7.0 * fade) : 0;

                            if (vh5S3DevourImg != null)
                            {
                                int dPulse = (int)(System.Math.Sin(post * 0.014) * 14.0);
                                int dSize = 222 + (int)(pT * 115.0) + dPulse;
                                DrawCentered(g, vh5S3DevourImg, tx + shX, ty - 18 + shY, dSize, dSize, 0);
                            }
                            // Dot no 1 (0..820ms)
                            if (post < 820L && vh5S2ExplodeImg != null)
                            {
                                double ep = (double)post / 820.0;
                                int eSize = 170 + (int)(ep * 140.0);
                                DrawCentered(g, vh5S2ExplodeImg, tx, ty - 10, eSize, eSize, 0);
                            }
                            // Dot du chan no 2 + Vong gam ket lieu (860..1850ms)
                            if (post >= 860L && post < 1850L)
                            {
                                TriggerShockOnce(c, sk, 69, 14);
                                double ep2 = (double)(post - 860L) / 990.0;
                                if (vh5S2ExplodeImg != null)
                                {
                                    int eSize2 = 155 + (int)(ep2 * 155.0);
                                    DrawCentered(g, vh5S2ExplodeImg, tx, ty - 16, eSize2, eSize2, 2);
                                }
                                if (vh5RoarImg != null)
                                {
                                    int rSize2 = 150 + (int)(ep2 * 180.0);
                                    DrawCentered(g, vh5RoarImg, tx, ty - 16, rSize2, rSize2, 0);
                                }
                            }
                        }
                    }

                    mFont.tahoma_7_red.drawString(g, "THÔN THIÊN HỔ VƯƠNG TRẢM!", tx, ty - 150, mFont.CENTER);
                    return;
                }
            }
        }

        private static void PaintAbsorbCeremony(mGraphics g, Char c, long now)
        {
            AbsorbAnim anim;
            if (!activeAbsorbs.TryGetValue(c.charID, out anim)) return;
            long elapsed = now - anim.startMs;
            long totalMs = anim.success ? 4000L : 5900L;
            if (elapsed > totalMs)
            {
                activeAbsorbs.Remove(c.charID);
                return;
            }

            EnsureVh1ArtLoaded();
            EnsureVh3ArtLoaded();
            int col = (anim.tier >= 1 && anim.tier <= 6) ? TIER_COLORS[anim.tier] : 0xF59E0B;
            int cx = c.cx;
            int cy = c.cy;
            int tick = (int)(elapsed / 45L);

            if (elapsed < 2400L)
            {
                // Bo han o vuong: dung anh vong ho the pha le nhip dap + tia linh luc hoi tu
                if (vh1ShieldImg != null)
                {
                    int pulse = (int)(System.Math.Sin(elapsed * 0.012) * 8.0);
                    int shSize = 92 + pulse;
                    DrawCentered(g, vh1ShieldImg, cx, cy - 28, shSize, shSize, 0);
                }
                for (int k = 0; k < 4; k++)
                {
                    double ang = elapsed * 0.008 + k * 1.5708;
                    int sx = cx + (int)(System.Math.Cos(ang) * 42.0);
                    int sy = cy - 30 + (int)(System.Math.Sin(ang) * 28.0);
                    DrawJaggedBolt(g, sx, sy, cx, cy - 26, tick + k * 13, col, 0xFFFFFF, 1);
                }
                mFont.tahoma_7b_yellow.drawString(g, "ĐANG HẤP THỤ VÒNG " + (anim.slotIdx + 1) + "...", cx, cy - 78, mFont.CENTER);
            }
            else if (anim.success)
            {
                // Bo han o vuong: dung cot thanh quang + vong no Quang Hoa ve tay!
                long e2 = elapsed - 2400L;
                double pT = System.Math.Min(1.0, (double)e2 / 1400.0);
                if (vh1PillarImg != null && e2 < 1400L)
                {
                    DrawCentered(g, vh1PillarImg, cx, cy - 120, 145, 280, 0);
                }
                if (vh1BurstImg != null && e2 < 1200L)
                {
                    int bSize = 80 + (int)(pT * 190.0);
                    DrawCentered(g, vh1BurstImg, cx, cy - 26, bSize, bSize, 0);
                }
                mFont.tahoma_7b_yellow.drawString(g, "HẤP THỤ THÀNH CÔNG!", cx, cy - 86 - (int)(e2 * 0.01), mFont.CENTER);
            }
            else
            {
                long e2 = elapsed - 2400L;
                if (e2 < 3000L)
                {
                    int strikeIdx = (int)(e2 / 300L);
                    long inStrike = e2 % 300L;
                    if (inStrike < 200L)
                    {
                        int skyY = cy - 260;
                        int offX = (int)(System.Math.Sin(strikeIdx * 2.3) * 14.0);
                        DrawJaggedBolt(g, cx + offX, skyY, cx, cy - 6, strikeIdx * 31 + tick, 0xDC2626, 0xFFFFFF, 3);
                        DrawJaggedBolt(g, cx - offX, skyY + 15, cx, cy - 12, strikeIdx * 17 + tick, 0x9333EA, 0xE0F2FE, 2);
                        if (vh3S3BurstImg != null)
                        {
                            int fSize = 68 + (int)(inStrike * 0.35);
                            DrawCentered(g, vh3S3BurstImg, cx, cy - 16, fSize, fSize, 0);
                        }
                    }
                    mFont.tahoma_7_red.drawString(g, "THIÊN LÔI TRỪNG PHẠT! (" + (strikeIdx + 1) + "/10)", cx, cy - 78, mFont.CENTER);
                }
                else
                {
                    mFont.tahoma_7_red.drawString(g, "HẤP THỤ THẤT BẠI!", cx, cy - 76, mFont.CENTER);
                }
            }
        }

        public static void PaintCharVoHon(mGraphics g, Char c)
        {
            if (c == null) return;
            long now = mSystem.currentTimeMillis();

            VoHonState st;
            int vhId = 0;
            if (charVoHones.TryGetValue(c.charID, out st))
            {
                vhId = st.voHonId;
            }
            else if (Char.myCharz() != null && c.charID == Char.myCharz().charID && ZeusVoHonScr.myVoHonId > 0)
            {
                vhId = ZeusVoHonScr.myVoHonId;
            }
            if (vhId >= 1 && vhId <= 5)
            {
                Image img = GetVoHonImg(vhId);
                if (img != null)
                {
                    int bob = (int)(System.Math.Sin(now * 0.0042 + (c.charID & 7)) * 4.5);
                    int dir = (c.cdir == 0) ? 1 : c.cdir;
                    int size = 38;
                    int centerX = c.cx + dir * 34;
                    int centerY = c.cy - 48 + bob;
                    DrawCentered(g, img, centerX, centerY, size, size, 0);
                }
            }

            PaintVoHonSkill(g, c, now);
            PaintAbsorbCeremony(g, c, now);
        }
    }
}

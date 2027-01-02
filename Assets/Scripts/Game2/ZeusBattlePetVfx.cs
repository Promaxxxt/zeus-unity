using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game2
{

// World-space Battle Pet Spine manager v4:
// - Full Tuyet_chieu Spine playback locked to ActiveAnimDuration (NEVER cut off by daiji/paobu/Danh_thuong!)
// - Curved multi-bolt homing skill barrage with guaranteed visible flight time even on close targets (Moc Nhan)
// - Unmissable vertical energy impact pillar + double shockwave ring + radial sparks directly on live Mob/Char
// - Automatically hidden inside CSBD maps 219..225
public static class ZeusBattlePetVfx
{
    private class WorldPet
    {
        public int ownerId;
        public int slotIdx;
        public int itemId;
        public string petKey;
        public string name;
        public int tier;
        public int level;
        public sbyte mode;

        public float wx;
        public float wy;
        public bool initializedPos;
        public bool facingLeft;

        // Combat animation lock
        public float actionTimer;
        public float skillLockTimer;
        public float chargeTimer;
        public float stepOffset;
        public float hopTimer;
        public float idleFidgetTimer = 5.0f;
        public int fidgetSide = 1;
        public float fidgetFaceTimer = 0f;
        public float glowTimer;

        // Speech bubble
        public string speech;
        public float speechTimer;

        public ZeusSpinePetInstance spine;
    }

    private class PetProjectile
    {
        public float x, y;
        public float startX, startY;
        public float targetX, targetY;
        public Mob targetMob;
        public Char targetChar;
        public bool isSkill;
        public bool primary;
        public float arcHeight;
        public float duration;
        public float age;
        public string dmgText;
        public readonly List<Vector2> trail = new List<Vector2>();
    }

    private class ImpactBurst
    {
        public float x, y;
        public float age;
        public float duration;
        public bool isSkill;
    }

    private static readonly Dictionary<long, WorldPet> _pets = new Dictionary<long, WorldPet>();

    // World Pet Squad Duel Invite & Live HP HUD state
    private static int _invOppId = 0;
    private static string _invOppName = "";
    private static int _invMyCnt = 0;
    private static int _invOppCnt = 0;
    private static long _invMyPow = 0;
    private static long _invOppPow = 0;
    private static float _invExpireAt = 0f;

    private static bool _duelActive = false;
    private static int _duelP1Id, _duelP2Id, _duelP1Alive, _duelP1Tot, _duelP2Alive, _duelP2Tot, _duelTurn;
    private static string _duelP1Name = "", _duelP2Name = "";
    private static long _duelP1Hp, _duelP1MaxHp, _duelP2Hp, _duelP2MaxHp;
    private static float _duelExpireAt = 0f;

    private static long PetMapKey(int ownerId, int slotIdx) { return (long)ownerId * 10L + (long)slotIdx; }

    public static void OnWorldDuelInvite(int oppId, string oppName, int myCnt, int oppCnt, long myPow, long oppPow)
    {
        _invOppId = oppId;
        _invOppName = oppName;
        _invMyCnt = myCnt;
        _invOppCnt = oppCnt;
        _invMyPow = myPow;
        _invOppPow = oppPow;
        _invExpireAt = Time.realtimeSinceStartup + 22f;
    }

    public static void OnWorldDuelHp(int p1Id, string p1Name, long p1Hp, long p1MaxHp, int p1Alive, int p1Tot,
                                     int p2Id, string p2Name, long p2Hp, long p2MaxHp, int p2Alive, int p2Tot, int turnNum)
    {
        _invExpireAt = 0f;
        _duelActive = true;
        _duelP1Id = p1Id; _duelP1Name = p1Name; _duelP1Hp = p1Hp; _duelP1MaxHp = System.Math.Max(1L, p1MaxHp);
        _duelP1Alive = p1Alive; _duelP1Tot = p1Tot;
        _duelP2Id = p2Id; _duelP2Name = p2Name; _duelP2Hp = p2Hp; _duelP2MaxHp = System.Math.Max(1L, p2MaxHp);
        _duelP2Alive = p2Alive; _duelP2Tot = p2Tot;
        _duelTurn = turnNum;
        _duelExpireAt = Time.realtimeSinceStartup + 8f;
    }

    public static void OnWorldDuelEnd(int p1Id, int p2Id, int winId, string winName, string loseName)
    {
        _duelActive = false;
        _invExpireAt = 0f;
    }
    private static readonly List<PetProjectile> _projectiles = new List<PetProjectile>();
    private static readonly List<ImpactBurst> _bursts = new List<ImpactBurst>();
    private static float _lastTime = -1f;
    private static Texture2D _glowTex;
    private static Texture2D _ringTex;
    private static Texture2D _pillarTex;

    private static void EnsureTex()
    {
        if (_glowTex == null)
        {
            const int sz = 48;
            _glowTex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
            float c = (sz - 1) * 0.5f;
            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    float dx = (x - c) / c;
                    float dy = (y - c) / c;
                    float d = (float)System.Math.Sqrt(dx * dx + dy * dy);
                    float a = (d >= 1f) ? 0f : (1f - d) * (1f - d);
                    _glowTex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            _glowTex.wrapMode = TextureWrapMode.Clamp;
            _glowTex.Apply();
        }
        if (_ringTex == null)
        {
            const int sz = 64;
            _ringTex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
            float c = (sz - 1) * 0.5f;
            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    float dx = (x - c) / c;
                    float dy = (y - c) / c;
                    float d = (float)System.Math.Sqrt(dx * dx + dy * dy);
                    float ring = (float)System.Math.Abs(d - 0.78f);
                    float a = (ring >= 0.20f) ? 0f : (1f - ring / 0.20f);
                    a = a * a;
                    _ringTex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            _ringTex.wrapMode = TextureWrapMode.Clamp;
            _ringTex.Apply();
        }
        if (_pillarTex == null)
        {
            const int w = 32;
            const int h = 64;
            _pillarTex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            float cx = (w - 1) * 0.5f;
            for (int y = 0; y < h; y++)
            {
                float ny = (float)y / (float)(h - 1);
                float vy = (ny < 0.15f) ? (ny / 0.15f) : ((ny > 0.75f) ? ((1f - ny) / 0.25f) : 1f);
                for (int x = 0; x < w; x++)
                {
                    float dx = (float)System.Math.Abs(x - cx) / cx;
                    float hx = (dx >= 1f) ? 0f : (1f - dx) * (1f - dx);
                    _pillarTex.SetPixel(x, y, new Color(1f, 1f, 1f, hx * vy));
                }
            }
            _pillarTex.wrapMode = TextureWrapMode.Clamp;
            _pillarTex.Apply();
        }
    }

    public static void ClearAll()
    {
        foreach (var kv in _pets)
        {
            if (kv.Value.spine != null) kv.Value.spine.Dispose();
        }
        _pets.Clear();
        _projectiles.Clear();
        _bursts.Clear();
    }

    public static void OnZoneSync(int ownerId, int itemId, string petKey, string name, int tier, int level, sbyte mode)
    {
        OnZoneSyncSlot(ownerId, 0, itemId, petKey, name, tier, level, mode);
        if (itemId <= 0)
        {
            for (int si = 1; si <= 4; si++) OnZoneSyncSlot(ownerId, si, 0, "", "", 0, 1, 0);
        }
    }

    public static void OnZoneSyncSlot(int ownerId, int slotIdx, int itemId, string petKey, string name, int tier, int level, sbyte mode)
    {
        long key = PetMapKey(ownerId, slotIdx);
        if (itemId <= 0 || string.IsNullOrEmpty(petKey))
        {
            if (_pets.TryGetValue(key, out WorldPet old))
            {
                if (old.spine != null) old.spine.Dispose();
                _pets.Remove(key);
            }
            return;
        }

        WorldPet wp;
        if (!_pets.TryGetValue(key, out wp))
        {
            wp = new WorldPet();
            wp.ownerId = ownerId;
            wp.slotIdx = slotIdx;
            _pets[key] = wp;
        }

        bool needReload = (wp.spine == null || wp.petKey != petKey || wp.tier != tier);
        wp.itemId = itemId;
        wp.petKey = petKey;
        wp.name = name;
        wp.tier = tier;
        wp.level = level;
        wp.mode = mode;

        if (needReload)
        {
            if (wp.spine != null) wp.spine.Dispose();
            #if UNITY_WEBGL
            if (slotIdx == 0 || ZeusBattlePetScr.IsShowAllSquadOnMap())
                wp.spine = new ZeusSpinePetInstance(petKey, tier, 256);
#else
            wp.spine = new ZeusSpinePetInstance(petKey, tier, 448);
#endif
        }
    }

    private static void ResolveLiveTarget(int tx, int ty, int ownerId, out Mob bestMob, out Char bestChar)
    {
        bestMob = null;
        bestChar = null;
        float bestD2 = 180f * 180f;
        try
        {
            MyVector vm = GameScr.vMob;
            if (vm != null)
            {
                int cnt = vm.size();
                for (int i = 0; i < cnt; i++)
                {
                    Mob m = vm.elementAt(i) as Mob;
                    if (m == null || m.status == 0 || m.status == 1 || m.hp <= 0) continue;
                    float dx = m.x - tx;
                    float dy = m.y - ty;
                    float d2 = dx * dx + dy * dy;
                    if (d2 < bestD2) { bestD2 = d2; bestMob = m; }
                }
            }
        }
        catch { }
        if (bestMob != null) return;

        try
        {
            MyVector vc = GameScr.vCharInMap;
            if (vc != null)
            {
                int cnt = vc.size();
                for (int i = 0; i < cnt; i++)
                {
                    Char c = vc.elementAt(i) as Char;
                    if (c == null || c.charID == ownerId || c.cHP <= 0) continue;
                    float dx = c.cx - tx;
                    float dy = c.cy - ty;
                    float d2 = dx * dx + dy * dy;
                    if (d2 < bestD2) { bestD2 = d2; bestChar = c; }
                }
            }
        }
        catch { }
    }

    private static void SpawnProjectile(float sx, float sy, float finalTx, float finalTy, Mob tm, Char tc, bool isSkill, bool primary, float arcHeight, string dmgText)
    {
        float dx = finalTx - sx;
        float dy = finalTy - sy;
        float dist = (float)System.Math.Sqrt(dx * dx + dy * dy);
        // Guarantee readable visible flight duration even on close targets (e.g. Moc Nhan 60px away)
        float dur = isSkill
            ? (float)System.Math.Max(0.36, System.Math.Min(0.68, dist / 420.0))
            : (float)System.Math.Max(0.22, System.Math.Min(0.48, dist / 520.0));

        PetProjectile proj = new PetProjectile();
        proj.x = sx;
        proj.y = sy;
        proj.startX = sx;
        proj.startY = sy;
        proj.targetX = finalTx;
        proj.targetY = finalTy;
        proj.targetMob = tm;
        proj.targetChar = tc;
        proj.isSkill = isSkill;
        proj.primary = primary;
        proj.arcHeight = arcHeight;
        proj.duration = dur;
        proj.age = 0f;
        proj.dmgText = primary ? dmgText : "";
        proj.trail.Add(new Vector2(sx, sy));
        _projectiles.Add(proj);
    }

    public static void OnPetAction(int ownerId, sbyte actType, int tx, int ty, string dmgText, string speech)
    {
        OnPetActionSlot(ownerId, 0, actType, tx, ty, dmgText, speech);
    }

    public static void OnPetActionSlot(int ownerId, int slotIdx, sbyte actType, int tx, int ty, string dmgText, string speech)
    {
        if (slotIdx > 0 && !ZeusBattlePetScr.IsShowAllSquadOnMap()) return;
        WorldPet wp;
        if (!_pets.TryGetValue(PetMapKey(ownerId, slotIdx), out wp))
        {
            if (!_pets.TryGetValue(PetMapKey(ownerId, 0), out wp)) return;
        }

        if (!string.IsNullOrEmpty(speech))
        {
            wp.speech = speech;
            wp.speechTimer = 4.0f;
        }

        if (actType == 1 || actType == 2)
        {
            bool isSkill = (actType == 2);
            Mob tm;
            Char tc;
            ResolveLiveTarget(tx, ty, ownerId, out tm, out tc);

            float finalTx = (tm != null) ? tm.x : ((tc != null) ? tc.cx : tx);
            float finalTy = (tm != null) ? (tm.y - tm.h * 0.45f) : ((tc != null) ? (tc.cy - 22f) : (ty - 18f));

            wp.facingLeft = (finalTx < wp.wx);
            wp.stepOffset = isSkill ? 14f : 8f;

            if (isSkill)
            {
                wp.chargeTimer = 0.35f;
                wp.glowTimer = 1.90f;
                if (wp.spine != null) wp.spine.PlayAnim("Tuyet_chieu", false);
                float animDur = (wp.spine != null && wp.spine.ActiveAnimDuration > 0.35f) ? wp.spine.ActiveAnimDuration : 1.95f;
                float lockDur = (float)System.Math.Min(2.80, System.Math.Max(1.80, (double)animDur + 0.12));
                wp.skillLockTimer = lockDur;
                wp.actionTimer = lockDur;
            }
            else
            {
                // NEVER cancel an active Tuyet_chieu animation with a basic attack!
                if (wp.skillLockTimer <= 0f)
                {
                    if (wp.spine != null) wp.spine.PlayAnim("Danh_thuong", false);
                    float animDur = (wp.spine != null && wp.spine.ActiveAnimDuration > 0.25f) ? wp.spine.ActiveAnimDuration : 0.72f;
                    wp.actionTimer = (float)System.Math.Min(1.10, System.Math.Max(0.62, (double)animDur + 0.05));
                }
            }

            if (finalTx > 0 && finalTy > 0)
            {
                float sx = wp.wx + (wp.facingLeft ? -14f : 14f);
                float sy = wp.wy - 24f;
                if (isSkill)
                {
                    // 3-bolt curved homing skill barrage so ultimate is unmissable at any range
                    SpawnProjectile(sx, sy, finalTx, finalTy, tm, tc, true, true, -34f, dmgText);
                    SpawnProjectile(sx, sy - 6f, finalTx, finalTy, tm, tc, true, false, -62f, "");
                    SpawnProjectile(sx, sy + 4f, finalTx, finalTy, tm, tc, true, false, 18f, "");
                }
                else
                {
                    SpawnProjectile(sx, sy, finalTx, finalTy, tm, tc, false, true, -12f, dmgText);
                }
            }
            return;
        }
        else if (actType == 3) // HoChu protect shield
        {
            wp.glowTimer = 1.8f;
            if (wp.spine != null) wp.spine.PlayAnim("Tuyet_chieu", false);
            float animDur = (wp.spine != null && wp.spine.ActiveAnimDuration > 0.35f) ? wp.spine.ActiveAnimDuration : 1.50f;
            wp.skillLockTimer = (float)System.Math.Max(1.30, (double)animDur);
            wp.actionTimer = wp.skillLockTimer;
            if (!string.IsNullOrEmpty(dmgText))
            {
                try { GameScr.startFlyText("Pet " + dmgText, (int)wp.wx, (int)(wp.wy - 48f), 0, -2, mFont.YELLOW); } catch { }
            }
        }
        else if (actType == 4) // Trick / lam tro
        {
            if (wp.skillLockTimer <= 0f)
            {
                wp.hopTimer = 0.8f;
                if (wp.spine != null) wp.spine.PlayAnim("paobu", false);
            }
        }
        else if (actType == 5) // Breakthrough
        {
            wp.glowTimer = 2.4f;
            wp.hopTimer = 0.95f;
            if (wp.spine != null) wp.spine.PlayAnim("Tuyet_chieu", false);
            float animDur = (wp.spine != null && wp.spine.ActiveAnimDuration > 0.35f) ? wp.spine.ActiveAnimDuration : 1.70f;
            wp.skillLockTimer = (float)System.Math.Max(1.60, (double)animDur);
            wp.actionTimer = wp.skillLockTimer;
            if (!string.IsNullOrEmpty(dmgText))
            {
                try { GameScr.startFlyText("Pet " + dmgText, (int)wp.wx, (int)(wp.wy - 52f), 0, -2, mFont.YELLOW); } catch { }
            }
        }
    }

    public static void OnPetSpeech(int ownerId, string speech)
    {
        WorldPet wp;
        if (!_pets.TryGetValue(PetMapKey(ownerId, 0), out wp)) return;
        wp.speech = speech;
        wp.speechTimer = 4.0f;
    }

    private static Char FindOwnerChar(int ownerId)
    {
        try
        {
            Char me = Char.myCharz();
            if (me != null && me.charID == ownerId) return me;
            MyVector v = GameScr.vCharInMap;
            if (v != null)
            {
                int cnt = v.size();
                for (int i = 0; i < cnt; i++)
                {
                    Char c = v.elementAt(i) as Char;
                    if (c != null && c.charID == ownerId) return c;
                }
            }
        }
        catch { }
        return null;
    }

    private static void TriggerProjectileImpact(PetProjectile p)
    {
        if (p.primary)
        {
            ImpactBurst b = new ImpactBurst();
            b.x = p.x;
            b.y = p.y;
            b.age = 0f;
            b.duration = p.isSkill ? 0.85f : 0.36f;
            b.isSkill = p.isSkill;
            _bursts.Add(b);

            try
            {
                if (p.targetMob != null && p.targetMob.status != 0 && p.targetMob.status != 1)
                {
                    p.targetMob.setInjure();
                }
                ServerEffect.addServerEffect(p.isSkill ? 60 : 59, (int)p.x, (int)p.y, 1);

                if (p.isSkill)
                {
                    MyVector vm = GameScr.vMob;
                    if (vm != null)
                    {
                        int hits = 0;
                        int cnt = vm.size();
                        for (int i = 0; i < cnt; i++)
                        {
                            Mob m = vm.elementAt(i) as Mob;
                            if (m == null || m == p.targetMob || m.status == 0 || m.status == 1 || m.hp <= 0) continue;
                            float dx = m.x - p.x;
                            float dy = (m.y - m.h * 0.45f) - p.y;
                            if (dx * dx + dy * dy <= 185f * 185f)
                            {
                                m.setInjure();
                                ServerEffect.addServerEffect(59, m.x, m.y - (int)(m.h * 0.45f), 1);
                                hits++;
                                if (hits >= 3) break;
                            }
                        }
                    }
                }
            }
            catch { }

            if (!string.IsNullOrEmpty(p.dmgText))
            {
                try
                {
                    GameScr.startFlyText("Pet " + p.dmgText, (int)p.x, (int)(p.y - 20f), 0, -2, p.isSkill ? mFont.RED : mFont.YELLOW);
                }
                catch { }
            }
        }
    }

    public static void PaintWorldPets(mGraphics g)
    {
        if (_pets.Count == 0 && _projectiles.Count == 0 && _bursts.Count == 0) return;
        try { if (TileMap.mapID >= 219 && TileMap.mapID <= 225) return; } catch { }
        if (UnityEngine.Event.current == null || UnityEngine.Event.current.type != UnityEngine.EventType.Repaint) return;
        EnsureTex();

        float now = Time.realtimeSinceStartup;
        float dt = (_lastTime < 0f) ? 0.016f : (float)System.Math.Min(0.05, System.Math.Max(0.001, (double)(now - _lastTime)));
        _lastTime = now;

        int zoom = mGraphics.zoomLevel;
        if (zoom < 1) zoom = 1;
        float sw = GameCanvas.w * zoom;
        float sh = GameCanvas.h * zoom;

        Color prev = GUI.color;

        // 1. Update & Draw Battle Pets hovering smoothly beside their owners
        foreach (var kv in _pets)
        {
            WorldPet wp = kv.Value;
            if (wp.slotIdx > 0 && !ZeusBattlePetScr.IsShowAllSquadOnMap()) continue;
            Char owner = FindOwnerChar(wp.ownerId);
            if (owner == null) continue;

            float bobY = (float)System.Math.Sin(now * 3.0 + wp.ownerId + wp.slotIdx * 1.35) * 4.5f;
            float sideDir = (owner.cdir == 1 ? -1f : 1f) * (wp.slotIdx == 0 ? wp.fidgetSide : 1);
            float fidgetShift = (wp.slotIdx == 0) ? 0f : (wp.fidgetSide * 12f);
            float offX = 42f * sideDir;
            float offY = -14f;
            if (wp.slotIdx == 1) { offX = 76f * sideDir + fidgetShift; offY = -24f; }
            else if (wp.slotIdx == 2) { offX = -48f * sideDir + fidgetShift; offY = -20f; }
            else if (wp.slotIdx == 3) { offX = 110f * sideDir + fidgetShift; offY = -10f; }
            else if (wp.slotIdx == 4) { offX = -84f * sideDir + fidgetShift; offY = -12f; }
            float desiredX = owner.cx + offX;
            float desiredY = owner.cy + offY + bobY;

            if (!wp.initializedPos)
            {
                wp.wx = desiredX;
                wp.wy = desiredY;
                wp.initializedPos = true;
            }

            if (wp.stepOffset > 0f)
                wp.stepOffset = (float)System.Math.Max(0.0, wp.stepOffset - dt * 36.0);
            if (wp.skillLockTimer > 0f)
                wp.skillLockTimer -= dt;

            if (wp.actionTimer > 0f || wp.skillLockTimer > 0f)
            {
                if (wp.actionTimer > 0f) wp.actionTimer -= dt;
                float dx = desiredX - wp.wx;
                float dy = desiredY - wp.wy;
                float spd = (float)System.Math.Min(1.0, dt * 8.0);
                wp.wx += dx * spd;
                wp.wy += dy * spd;
            }
            else
            {
                float dx = desiredX - wp.wx;
                float dy = desiredY - wp.wy;
                float dist = (float)System.Math.Sqrt(dx * dx + dy * dy);
                if (dist > 280f)
                {
                    wp.wx = desiredX;
                    wp.wy = desiredY;
                }
                else if (dist > 8f)
                {
                    float spd = (float)System.Math.Min(1.0, dt * 7.5);
                    wp.wx += dx * spd;
                    wp.wy += dy * spd;
                    wp.facingLeft = (dx < 0f);
                    if (wp.hopTimer <= 0f && wp.spine != null) wp.spine.PlayAnim("paobu", true);
                }
                else
                {
                    if (wp.fidgetFaceTimer > 0f) wp.fidgetFaceTimer -= dt;
                    else wp.facingLeft = (owner.cdir == -1);

                    wp.idleFidgetTimer -= dt;
                    if (wp.idleFidgetTimer <= 0f && wp.hopTimer <= 0f)
                    {
                        int seed = (int)(now * 1000f) + wp.ownerId * 31 + wp.slotIdx * 97;
                        int pick = System.Math.Abs(seed) % 3;
                        wp.idleFidgetTimer = 3.2f + (System.Math.Abs(seed / 7) % 35) * 0.1f;
                        if (pick == 0)
                        {
                            wp.hopTimer = 0.65f;
                            if (wp.spine != null) wp.spine.PlayAnim("paobu", false);
                        }
                        else if (pick == 1)
                        {
                            wp.fidgetSide = -wp.fidgetSide;
                        }
                        else
                        {
                            wp.facingLeft = !wp.facingLeft;
                            wp.fidgetFaceTimer = 1.6f;
                        }
                    }
                    else if (wp.hopTimer <= 0f && wp.spine != null)
                    {
                        wp.spine.PlayAnim("daiji", true);
                    }
                }
            }

            float hopY = 0f;
            if (wp.hopTimer > 0f)
            {
                wp.hopTimer -= dt;
                hopY = (float)System.Math.Abs(System.Math.Sin(wp.hopTimer * 10.0)) * 12f;
            }
            if (wp.chargeTimer > 0f) wp.chargeTimer -= dt;
            if (wp.glowTimer > 0f) wp.glowTimer -= dt;
            if (wp.speechTimer > 0f) wp.speechTimer -= dt;

            float lungeX = (wp.facingLeft ? -wp.stepOffset : wp.stepOffset);
            float drawWorldX = wp.wx + lungeX;
            float drawWorldY = wp.wy + 10f - hopY;

            float sx = (drawWorldX - GameScr.cmx) * zoom;
            float sy = (drawWorldY - GameScr.cmy) * zoom;
            float baseSize = 98f * zoom;
            if (sx + baseSize * 2.5f < -40f || sx - baseSize * 2.5f > sw + 40f || sy < -40f || sy - baseSize * 2.5f > sh + 40f) continue;

            // Skill charge-up halo right around the pet
            if ((wp.glowTimer > 0f || wp.chargeTimer > 0f) && _ringTex != null)
            {
                float pulse = 0.65f + (float)System.Math.Sin(now * 16.0) * 0.25f;
                float r = (36f + pulse * 14f) * zoom;
                GUI.color = new Color(1f, 0.80f, 0.22f, (float)System.Math.Min(0.92, wp.glowTimer * 0.70));
                GUI.DrawTexture(new Rect(sx - r, sy - 26f * zoom - r, r * 2f, r * 2f), _ringTex);
            }

            if (wp.spine != null && wp.spine.IsReady)
            {
                wp.spine.StepAndRender(dt, wp.facingLeft);
                float mult = wp.spine.RenderScaleMult;
                float drawSize = baseSize * mult;
                float footFrac = wp.spine.FootFrac;
                GUI.color = Color.white;
                GUI.DrawTexture(new Rect(sx - drawSize * 0.5f, sy - drawSize * footFrac, drawSize, drawSize), wp.spine.Texture);
            }

            int lxMap = (int)(drawWorldX - GameScr.cmx);
            int lyMap = (int)(drawWorldY - GameScr.cmy) - 50;
            string tag = wp.name + " Lv." + wp.level + (wp.tier > 0 ? (" +" + wp.tier) : "");
            mFont.tahoma_7_yellow.drawString(g, tag, lxMap, lyMap, mFont.CENTER, mFont.tahoma_7_grey);

            if (wp.speechTimer > 0f && !string.IsNullOrEmpty(wp.speech))
            {
                string[] slines = mFont.tahoma_7.splitFontArray(wp.speech, 118);
                if (slines == null || slines.Length == 0) slines = new string[] { wp.speech };
                int maxW = 36;
                for (int li = 0; li < slines.Length; li++)
                {
                    int lw = mFont.tahoma_7.getWidth(slines[li]);
                    if (lw > maxW) maxW = lw;
                }
                int bw = maxW + 14;
                int bh = slines.Length * 11 + 8;
                int bx = lxMap - bw / 2;
                int by = lyMap - bh - 7;
                g.setColor(0, 0.25f);
                g.fillRect(bx + 2, by + 2, bw - 2, bh - 1);
                g.setColor(0x7C6B51);
                g.fillRect(bx + 1, by + 1, bw - 2, bh - 2);
                g.setColor(0xFFFDF5);
                g.fillRect(bx + 2, by + 2, bw - 4, bh - 4);
                for (int li = 0; li < slines.Length; li++)
                    mFont.tahoma_7.drawString(g, slines[li], lxMap, by + 4 + li * 11, mFont.CENTER);
            }
        }

        // 2. Update & Draw Curved Homing Projectiles / Skill Comets
        for (int i = _projectiles.Count - 1; i >= 0; i--)
        {
            PetProjectile p = _projectiles[i];
            p.age += dt;

            if (p.targetMob != null && p.targetMob.status != 0 && p.targetMob.status != 1 && p.targetMob.hp > 0)
            {
                p.targetX = p.targetMob.x;
                p.targetY = p.targetMob.y - p.targetMob.h * 0.45f;
            }
            else if (p.targetChar != null && p.targetChar.cHP > 0)
            {
                p.targetX = p.targetChar.cx;
                p.targetY = p.targetChar.cy - 22f;
            }

            float u = p.age / p.duration;
            if (u >= 1.0f)
            {
                p.x = p.targetX;
                p.y = p.targetY;
                TriggerProjectileImpact(p);
                _projectiles.RemoveAt(i);
                continue;
            }

            // Smooth quadratic Bezier arc from Pet to live Target
            float inv = 1f - u;
            float midX = (p.startX + p.targetX) * 0.5f;
            float midY = (p.startY + p.targetY) * 0.5f + p.arcHeight;
            p.x = inv * inv * p.startX + 2f * inv * u * midX + u * u * p.targetX;
            p.y = inv * inv * p.startY + 2f * inv * u * midY + u * u * p.targetY;

            p.trail.Add(new Vector2(p.x, p.y));
            int maxTrail = p.isSkill ? 14 : 8;
            if (p.trail.Count > maxTrail) p.trail.RemoveAt(0);

            for (int t = 0; t < p.trail.Count; t++)
            {
                float frac = (float)(t + 1) / (float)p.trail.Count;
                float tsx = (p.trail[t].x - GameScr.cmx) * zoom;
                float tsy = (p.trail[t].y - GameScr.cmy) * zoom;
                float r = (p.isSkill ? 24f : 12f) * frac * zoom;
                if (p.isSkill)
                    GUI.color = new Color(1f, 0.42f + 0.50f * frac, 0.10f, 0.85f * frac);
                else
                    GUI.color = new Color(0.25f, 0.88f, 1f, 0.78f * frac);
                GUI.DrawTexture(new Rect(tsx - r, tsy - r, r * 2f, r * 2f), _glowTex);
            }

            float hx = (p.x - GameScr.cmx) * zoom;
            float hy = (p.y - GameScr.cmy) * zoom;
            float hr = (p.isSkill ? 30f : 15f) * zoom;
            GUI.color = p.isSkill ? new Color(1f, 0.88f, 0.20f, 0.98f) : new Color(0.55f, 0.96f, 1f, 0.95f);
            GUI.DrawTexture(new Rect(hx - hr, hy - hr, hr * 2f, hr * 2f), _glowTex);
            float cr = hr * 0.50f;
            GUI.color = Color.white;
            GUI.DrawTexture(new Rect(hx - cr, hy - cr, cr * 2f, cr * 2f), _glowTex);
        }

        // 3. Update & Draw Unmissable Impact Energy Pillars & Double Shockwave Rings
        for (int i = _bursts.Count - 1; i >= 0; i--)
        {
            ImpactBurst b = _bursts[i];
            b.age += dt;
            if (b.age >= b.duration)
            {
                _bursts.RemoveAt(i);
                continue;
            }
            float t = b.age / b.duration;
            float fade = 1f - t;
            float bx = (b.x - GameScr.cmx) * zoom;
            float by = (b.y - GameScr.cmy) * zoom;

            // Sky-to-ground glowing energy pillar for Skills
            if (b.isSkill && _pillarTex != null)
            {
                float pw = (54f * (1f - t * 0.55f)) * zoom;
                float ph = (175f * (0.65f + t * 0.35f)) * zoom;
                GUI.color = new Color(1f, 0.72f, 0.18f, fade * 0.90f);
                GUI.DrawTexture(new Rect(bx - pw * 0.5f, by - ph * 0.78f, pw, ph), _pillarTex);
                GUI.color = new Color(1f, 0.98f, 0.85f, fade * 0.95f);
                GUI.DrawTexture(new Rect(bx - pw * 0.22f, by - ph * 0.78f, pw * 0.44f, ph), _pillarTex);
            }

            // Core impact flash
            float fr = (b.isSkill ? (34f + t * 68f) : (16f + t * 28f)) * zoom;
            GUI.color = b.isSkill ? new Color(1f, 0.65f, 0.12f, fade * 0.95f) : new Color(0.45f, 0.92f, 1f, fade * 0.88f);
            GUI.DrawTexture(new Rect(bx - fr, by - fr, fr * 2f, fr * 2f), _glowTex);

            // Expanding shockwave ring(s)
            if (_ringTex != null)
            {
                float rr = (b.isSkill ? (20f + t * 124f) : (10f + t * 40f)) * zoom;
                GUI.color = b.isSkill ? new Color(1f, 0.92f, 0.38f, fade * 0.98f) : new Color(0.75f, 0.98f, 1f, fade * 0.80f);
                GUI.DrawTexture(new Rect(bx - rr, by - rr, rr * 2f, rr * 2f), _ringTex);

                if (b.isSkill)
                {
                    float rr2 = (12f + t * 76f) * zoom;
                    GUI.color = new Color(0.40f, 0.92f, 1f, fade * 0.85f);
                    GUI.DrawTexture(new Rect(bx - rr2, by - rr2, rr2 * 2f, rr2 * 2f), _ringTex);
                }
            }
        }

        GUI.color = prev;
        PaintWorldDuelHud(g, now);
    }

    private static void PaintWorldDuelHud(mGraphics g, float now)
    {
        if (GameCanvas.currentScreen != GameScr.gI()) return;
        int ox = g.getTranslateX();
        int oy = g.getTranslateY();
        g.translate(-ox, -oy);

        // 1. Live 2-Squad World Pet Duel HP Bar
        if (_duelActive && now < _duelExpireAt)
        {
            int bw = 280, bh = 42;
            int bx = (GameCanvas.w - bw) / 2;
            int by = 36;
            g.setColor(0x0D1526);
            g.fillRect(bx, by, bw, bh);
            g.setColor(0xFFD700);
            g.drawRect(bx, by, bw, bh);
            mFont.tahoma_7b_yellow.drawString(g, "ĐẠI CHIẾN ĐÀN PET • Lượt " + _duelTurn + "/50", bx + bw / 2, by + 3, mFont.CENTER);

            int barW = 116;
            int f1 = (int)System.Math.Max(0L, System.Math.Min((long)barW, (_duelP1Hp * barW) / _duelP1MaxHp));
            int f2 = (int)System.Math.Max(0L, System.Math.Min((long)barW, (_duelP2Hp * barW) / _duelP2MaxHp));

            mFont.tahoma_7_white.drawString(g, _duelP1Name + " (" + _duelP1Alive + "/" + _duelP1Tot + ")", bx + 6, by + 16, mFont.LEFT);
            g.setColor(0x331111); g.fillRect(bx + 6, by + 28, barW, 9);
            g.setColor(0x2ECC71); g.fillRect(bx + 6, by + 28, f1, 9);

            mFont.tahoma_7_white.drawString(g, _duelP2Name + " (" + _duelP2Alive + "/" + _duelP2Tot + ")", bx + bw - 6, by + 16, mFont.RIGHT);
            g.setColor(0x331111); g.fillRect(bx + bw - 6 - barW, by + 28, barW, 9);
            g.setColor(0xE74C3C); g.fillRect(bx + bw - 6 - f2, by + 28, f2, 9);

            mFont.tahoma_7b_yellow.drawString(g, "VS", bx + bw / 2, by + 26, mFont.CENTER);
        }
        else if (_duelActive && now >= _duelExpireAt)
        {
            _duelActive = false;
        }

        // 2. Confirm Invite Popup when 2 squads stand near >10s
        if (_invExpireAt > now && _invOppId > 0)
        {
            int pw = 248, ph = 86;
            int px = (GameCanvas.w - pw) / 2;
            int py = 46;
            g.setColor(0x111A2E);
            g.fillRect(px, py, pw, ph);
            g.setColor(0xFFA502);
            g.drawRect(px, py, pw, ph);
            int secLeft = (int)System.Math.Ceiling((double)(_invExpireAt - now));
            mFont.tahoma_7b_yellow.drawString(g, "ĐÀN PET GẠ CHIẾN! (" + secLeft + "s)", px + pw / 2, py + 6, mFont.CENTER);
            mFont.tahoma_7_white.drawString(g, "Đàn Pet (" + _invMyCnt + ") vs nhà " + _invOppName + " (" + _invOppCnt + ")", px + pw / 2, py + 22, mFont.CENTER);
            mFont.tahoma_7_green.drawString(g, "Bên thua sẽ bị đánh bay về nhà!", px + pw / 2, py + 36, mFont.CENTER);

            int b1x = px + 18, b2x = px + pw - 114, byBtn = py + 54, btnW = 96, btnH = 22;
            g.setColor(0x1E8449); g.fillRect(b1x, byBtn, btnW, btnH);
            g.setColor(0x58D68D); g.drawRect(b1x, byBtn, btnW, btnH);
            mFont.tahoma_7b_white.drawString(g, "Cho Chiến!", b1x + btnW / 2, byBtn + 5, mFont.CENTER);

            g.setColor(0x78281F); g.fillRect(b2x, byBtn, btnW, btnH);
            g.setColor(0xEC7063); g.drawRect(b2x, byBtn, btnW, btnH);
            mFont.tahoma_7b_white.drawString(g, "Bỏ Qua", b2x + btnW / 2, byBtn + 5, mFont.CENTER);

            if (GameCanvas.isPointerJustRelease)
            {
                if (GameCanvas.isPointerHoldIn(b1x, byBtn, btnW, btnH))
                {
                    ZeusBattlePetScr.SendWorldDuelResponse(_invOppId, true);
                    _invExpireAt = 0f;
                    GameCanvas.clearAllPointerEvent();
                }
                else if (GameCanvas.isPointerHoldIn(b2x, byBtn, btnW, btnH))
                {
                    ZeusBattlePetScr.SendWorldDuelResponse(_invOppId, false);
                    _invExpireAt = 0f;
                    GameCanvas.clearAllPointerEvent();
                }
            }
        }

        g.translate(ox, oy);
    }
}
}

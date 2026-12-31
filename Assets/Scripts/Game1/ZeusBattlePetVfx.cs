using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game1
{

// World-space Battle Pet Spine manager v3:
// - Smooth floating companion beside owner (never teleports randomly or launches off-screen)
// - Real homing projectiles & multi-layer skill comets that physically travel to live Mob/Char targets
// - Impact AoE shockwaves, hit sparks, mob setInjure() & ServerEffect on exact target hit
// - Automatically hidden inside CSBD maps 219..225
public static class ZeusBattlePetVfx
{
    private class WorldPet
    {
        public int ownerId;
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
        public float speed;
        public float age;
        public float maxAge;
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

    private static readonly Dictionary<int, WorldPet> _pets = new Dictionary<int, WorldPet>();
    private static readonly List<PetProjectile> _projectiles = new List<PetProjectile>();
    private static readonly List<ImpactBurst> _bursts = new List<ImpactBurst>();
    private static float _lastTime = -1f;
    private static Texture2D _glowTex;
    private static Texture2D _ringTex;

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
                    float ring = (float)System.Math.Abs(d - 0.80f);
                    float a = (ring >= 0.18f) ? 0f : (1f - ring / 0.18f);
                    a = a * a;
                    _ringTex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            _ringTex.wrapMode = TextureWrapMode.Clamp;
            _ringTex.Apply();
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
        if (itemId <= 0 || string.IsNullOrEmpty(petKey))
        {
            if (_pets.TryGetValue(ownerId, out WorldPet old))
            {
                if (old.spine != null) old.spine.Dispose();
                _pets.Remove(ownerId);
            }
            return;
        }

        WorldPet wp;
        if (!_pets.TryGetValue(ownerId, out wp))
        {
            wp = new WorldPet();
            wp.ownerId = ownerId;
            _pets[ownerId] = wp;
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
            wp.spine = new ZeusSpinePetInstance(petKey, tier, 448);
        }
    }

    private static void ResolveLiveTarget(int tx, int ty, int ownerId, out Mob bestMob, out Char bestChar)
    {
        bestMob = null;
        bestChar = null;
        float bestD2 = 160f * 160f;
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

    public static void OnPetAction(int ownerId, sbyte actType, int tx, int ty, string dmgText, string speech)
    {
        WorldPet wp;
        if (!_pets.TryGetValue(ownerId, out wp)) return;

        if (!string.IsNullOrEmpty(speech))
        {
            wp.speech = speech;
            wp.speechTimer = 4.0f;
        }

        if (actType == 1 || actType == 2) // Attack or Skill: stay beside owner, face target & fire homing projectile!
        {
            bool isSkill = (actType == 2);
            Mob tm;
            Char tc;
            ResolveLiveTarget(tx, ty, ownerId, out tm, out tc);

            float finalTx = (tm != null) ? tm.x : ((tc != null) ? tc.cx : tx);
            float finalTy = (tm != null) ? (tm.y - tm.h * 0.45f) : ((tc != null) ? (tc.cy - 22f) : (ty - 18f));

            wp.facingLeft = (finalTx < wp.wx);
            wp.stepOffset = isSkill ? 14f : 8f;
            wp.actionTimer = isSkill ? 1.05f : 0.52f;
            if (isSkill)
            {
                wp.chargeTimer = 0.24f;
                wp.glowTimer = 1.15f;
                if (wp.spine != null) wp.spine.PlayAnim("Tuyet_chieu", false);
            }
            else
            {
                if (wp.spine != null) wp.spine.PlayAnim("Danh_thuong", false);
            }

            if (finalTx > 0 && finalTy > 0)
            {
                float sx = wp.wx + (wp.facingLeft ? -18f : 18f);
                float sy = wp.wy - 22f;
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
                proj.speed = isSkill ? 580f : 490f;
                proj.age = 0f;
                proj.maxAge = 1.35f;
                proj.dmgText = dmgText;
                proj.trail.Add(new Vector2(sx, sy));
                _projectiles.Add(proj);
            }
            return;
        }
        else if (actType == 3) // HoChu protect shield
        {
            wp.actionTimer = 0.9f;
            wp.glowTimer = 1.6f;
            if (wp.spine != null) wp.spine.PlayAnim("Tuyet_chieu", false);
            if (!string.IsNullOrEmpty(dmgText))
            {
                try { GameScr.startFlyText("Pet " + dmgText, (int)wp.wx, (int)(wp.wy - 48f), 0, -2, mFont.YELLOW); } catch { }
            }
        }
        else if (actType == 4) // Trick / lam tro
        {
            wp.hopTimer = 0.8f;
            if (wp.spine != null) wp.spine.PlayAnim("paobu", false);
        }
        else if (actType == 5) // Breakthrough
        {
            wp.glowTimer = 2.4f;
            wp.hopTimer = 0.95f;
            if (wp.spine != null) wp.spine.PlayAnim("Tuyet_chieu", false);
            if (!string.IsNullOrEmpty(dmgText))
            {
                try { GameScr.startFlyText("Pet " + dmgText, (int)wp.wx, (int)(wp.wy - 52f), 0, -2, mFont.YELLOW); } catch { }
            }
        }
    }

    public static void OnPetSpeech(int ownerId, string speech)
    {
        WorldPet wp;
        if (!_pets.TryGetValue(ownerId, out wp)) return;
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
        ImpactBurst b = new ImpactBurst();
        b.x = p.x;
        b.y = p.y;
        b.age = 0f;
        b.duration = p.isSkill ? 0.55f : 0.30f;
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
                // AoE shockwave hit visual on nearby mobs (matches Server 180px AoE)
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

    public static void PaintWorldPets(mGraphics g)
    {
        if (_pets.Count == 0 && _projectiles.Count == 0 && _bursts.Count == 0) return;
        // Hide Spine pet inside CSBD maps 219..225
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
            Char owner = FindOwnerChar(wp.ownerId);
            if (owner == null) continue;

            float bobY = (float)System.Math.Sin(now * 3.0 + wp.ownerId) * 4.5f;
            float sideDir = (owner.cdir == 1 ? -1f : 1f) * wp.fidgetSide;
            float desiredX = owner.cx + sideDir * 42f;
            float desiredY = owner.cy - 14f + bobY;

            if (!wp.initializedPos)
            {
                wp.wx = desiredX;
                wp.wy = desiredY;
                wp.initializedPos = true;
            }

            if (wp.stepOffset > 0f)
            {
                wp.stepOffset = (float)System.Math.Max(0.0, wp.stepOffset - dt * 36.0);
            }

            if (wp.actionTimer > 0f)
            {
                wp.actionTimer -= dt;
                // Keep smoothly tethered to owner during attack/skill (NO teleporting across map or sky-launching!)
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
                        int seed = (int)(now * 1000f) + wp.ownerId * 31;
                        int pick = System.Math.Abs(seed) % 3;
                        wp.idleFidgetTimer = 6.0f + (System.Math.Abs(seed / 7) % 50) * 0.1f;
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
            float baseSize = 96f * zoom;
            if (sx + baseSize * 2f < -40f || sx - baseSize * 2f > sw + 40f || sy < -40f || sy - baseSize * 2f > sh + 40f) continue;

            // Skill charge-up halo right around the pet
            if ((wp.glowTimer > 0f || wp.chargeTimer > 0f) && _ringTex != null)
            {
                float pulse = 0.65f + (float)System.Math.Sin(now * 16.0) * 0.25f;
                float r = (30f + pulse * 10f) * zoom;
                GUI.color = new Color(1f, 0.78f, 0.22f, (float)System.Math.Min(0.85, wp.glowTimer * 0.65));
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

            // Crisp floating name tag
            int lxMap = (int)(drawWorldX - GameScr.cmx);
            int lyMap = (int)(drawWorldY - GameScr.cmy) - 50;
            string tag = wp.name + " Lv." + wp.level + (wp.tier > 0 ? (" +" + wp.tier) : "");
            mFont.tahoma_7_yellow.drawString(g, tag, lxMap, lyMap, mFont.CENTER, mFont.tahoma_7_grey);

            // Speech bubble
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

        // 2. Update & Draw Homing Projectiles / Skill Comets
        for (int i = _projectiles.Count - 1; i >= 0; i--)
        {
            PetProjectile p = _projectiles[i];
            p.age += dt;

            // Live homing tracking onto moving Mob or Boss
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

            float dx = p.targetX - p.x;
            float dy = p.targetY - p.y;
            float dist = (float)System.Math.Sqrt(dx * dx + dy * dy);
            float step = p.speed * dt;

            if (dist <= step + 12f || p.age >= p.maxAge)
            {
                p.x = p.targetX;
                p.y = p.targetY;
                TriggerProjectileImpact(p);
                _projectiles.RemoveAt(i);
                continue;
            }

            p.x += (dx / dist) * step;
            p.y += (dy / dist) * step;
            p.trail.Add(new Vector2(p.x, p.y));
            int maxTrail = p.isSkill ? 12 : 7;
            if (p.trail.Count > maxTrail) p.trail.RemoveAt(0);

            // Draw glowing comet trail
            for (int t = 0; t < p.trail.Count; t++)
            {
                float frac = (float)(t + 1) / (float)p.trail.Count;
                float tsx = (p.trail[t].x - GameScr.cmx) * zoom;
                float tsy = (p.trail[t].y - GameScr.cmy) * zoom;
                float r = (p.isSkill ? 18f : 10f) * frac * zoom;
                if (p.isSkill)
                    GUI.color = new Color(1f, 0.45f + 0.45f * frac, 0.12f, 0.72f * frac);
                else
                    GUI.color = new Color(0.32f, 0.85f, 1f, 0.65f * frac);
                GUI.DrawTexture(new Rect(tsx - r, tsy - r, r * 2f, r * 2f), _glowTex);
            }

            // Draw bright white-hot core head
            float hx = (p.x - GameScr.cmx) * zoom;
            float hy = (p.y - GameScr.cmy) * zoom;
            float hr = (p.isSkill ? 24f : 13f) * zoom;
            GUI.color = p.isSkill ? new Color(1f, 0.85f, 0.25f, 0.95f) : new Color(0.55f, 0.95f, 1f, 0.92f);
            GUI.DrawTexture(new Rect(hx - hr, hy - hr, hr * 2f, hr * 2f), _glowTex);
            float cr = hr * 0.48f;
            GUI.color = Color.white;
            GUI.DrawTexture(new Rect(hx - cr, hy - cr, cr * 2f, cr * 2f), _glowTex);
        }

        // 3. Update & Draw Impact Bursts & AoE Shockwave Rings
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
            float bx = (b.x - GameScr.cmx) * zoom;
            float by = (b.y - GameScr.cmy) * zoom;

            // Core impact flash
            float fr = (b.isSkill ? (24f + t * 52f) : (14f + t * 24f)) * zoom;
            GUI.color = b.isSkill ? new Color(1f, 0.68f, 0.15f, (1f - t) * 0.9f) : new Color(0.45f, 0.92f, 1f, (1f - t) * 0.85f);
            GUI.DrawTexture(new Rect(bx - fr, by - fr, fr * 2f, fr * 2f), _glowTex);

            // Expanding shockwave ring
            if (_ringTex != null)
            {
                float rr = (b.isSkill ? (16f + t * 96f) : (8f + t * 34f)) * zoom;
                GUI.color = b.isSkill ? new Color(1f, 0.92f, 0.45f, (1f - t) * 0.95f) : new Color(0.75f, 0.98f, 1f, (1f - t) * 0.75f);
                GUI.DrawTexture(new Rect(bx - rr, by - rr, rr * 2f, rr * 2f), _ringTex);
            }
        }

        GUI.color = prev;
    }
}
}

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game1
{



// World-space Battle Pet Spine manager: smooth follow, combat lunge, skill anim, speech bubbles & breakthrough glow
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

        // Combat lunge / trick state
        public float actionTimer;
        public float targetX;
        public float targetY;
        public bool hasLunge;
        public float hopTimer;
        public float idleFidgetTimer = 4.5f;
        public int fidgetSide = 1;
        public float fidgetFaceTimer = 0f;
        public float glowTimer;

        // Speech bubble
        public string speech;
        public float speechTimer;

        public ZeusSpinePetInstance spine;
    }

    private static readonly Dictionary<int, WorldPet> _pets = new Dictionary<int, WorldPet>();
    private static float _lastTime = -1f;
    private static Texture2D _whiteTex;

    private static void EnsureTex()
    {
        if (_whiteTex != null) return;
        int sz = 48;
        _whiteTex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
        float c = (sz - 1) * 0.5f;
        for (int y = 0; y < sz; y++)
        {
            for (int x = 0; x < sz; x++)
            {
                float dx = (x - c) / c;
                float dy = (y - c) / c;
                float d = (float)System.Math.Sqrt(dx * dx + dy * dy);
                float a = (d >= 1f) ? 0f : (1f - d) * (1f - d);
                _whiteTex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        }
        _whiteTex.wrapMode = TextureWrapMode.Clamp;
        _whiteTex.Apply();
    }

    public static void ClearAll()
    {
        foreach (var kv in _pets)
        {
            if (kv.Value.spine != null) kv.Value.spine.Dispose();
        }
        _pets.Clear();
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

    public static void OnPetAction(int ownerId, sbyte actType, int tx, int ty, string dmgText, string speech)
    {
        WorldPet wp;
        if (!_pets.TryGetValue(ownerId, out wp)) return;

        if (!string.IsNullOrEmpty(speech))
        {
            wp.speech = speech;
            wp.speechTimer = 4.2f;
        }

        if (actType == 1) // Danh_thuong
        {
            wp.actionTimer = 0.68f;
            wp.targetX = tx;
            wp.targetY = ty;
            wp.hasLunge = (tx > 0 && ty > 0);
            if (wp.hasLunge)
            {
                float ddx = wp.targetX - wp.wx;
                float ddy = wp.targetY - wp.wy;
                if (ddx * ddx + ddy * ddy > 140f * 140f)
                {
                    wp.wx = wp.targetX + (wp.wx < wp.targetX ? -56f : 56f);
                    wp.wy = wp.targetY;
                }
                wp.facingLeft = (wp.targetX < wp.wx);
            }
            if (wp.spine != null) wp.spine.PlayAnim("Danh_thuong", false);
        }
        else if (actType == 2) // Tuyet_chieu
        {
            wp.actionTimer = 1.15f;
            wp.targetX = tx;
            wp.targetY = ty;
            wp.hasLunge = (tx > 0 && ty > 0);
            wp.glowTimer = 1.25f;
            if (wp.hasLunge)
            {
                float ddx = wp.targetX - wp.wx;
                float ddy = wp.targetY - wp.wy;
                if (ddx * ddx + ddy * ddy > 120f * 120f)
                {
                    wp.wx = wp.targetX + (wp.wx < wp.targetX ? -48f : 48f);
                    wp.wy = wp.targetY;
                }
                wp.facingLeft = (wp.targetX < wp.wx);
            }
            if (wp.spine != null) wp.spine.PlayAnim("Tuyet_chieu", false);
        }
        else if (actType == 3) // HoChu protect shield
        {
            wp.actionTimer = 0.9f;
            wp.hasLunge = false;
            wp.glowTimer = 1.6f;
            if (wp.spine != null) wp.spine.PlayAnim("Tuyet_chieu", false);
        }
        else if (actType == 4) // Trick / lam tro
        {
            wp.hopTimer = 0.85f;
            if (wp.spine != null) wp.spine.PlayAnim("paobu", false);
        }
        else if (actType == 5) // Breakthrough
        {
            wp.glowTimer = 2.4f;
            wp.hopTimer = 1.0f;
            if (wp.spine != null) wp.spine.PlayAnim("Tuyet_chieu", false);
        }

        if (!string.IsNullOrEmpty(dmgText))
        {
            try
            {
                int fx = (actType == 3 || actType == 5) ? (int)wp.wx : tx;
                int fy = (actType == 3 || actType == 5) ? (int)(wp.wy - 48f) : (ty - 28);
                GameScr.startFlyText("Pet " + dmgText, fx, fy, 0, -2, mFont.YELLOW);
            }
            catch { }
        }
    }

    public static void OnPetSpeech(int ownerId, string speech)
    {
        WorldPet wp;
        if (!_pets.TryGetValue(ownerId, out wp)) return;
        wp.speech = speech;
        wp.speechTimer = 4.2f;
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

    public static void PaintWorldPets(mGraphics g)
    {
        if (_pets.Count == 0) return;
        if (UnityEngine.Event.current == null || UnityEngine.Event.current.type != UnityEngine.EventType.Repaint) return;
        EnsureTex();

        float now = Time.realtimeSinceStartup;
        float dt = (_lastTime < 0f) ? 0.016f : (float)System.Math.Min(0.05, System.Math.Max(0.001, (double)(now - _lastTime)));
        _lastTime = now;

        int zoom = mGraphics.zoomLevel;
        if (zoom < 1) zoom = 1;
        float sw = GameCanvas.w * zoom;
        float sh = GameCanvas.h * zoom;

        foreach (var kv in _pets)
        {
            WorldPet wp = kv.Value;
            Char owner = FindOwnerChar(wp.ownerId);
            if (owner == null) continue;

            // Desired follow position behind/beside owner
            float desiredX = owner.cx + (owner.cdir == 1 ? -38f : 38f) * wp.fidgetSide;
            float desiredY = owner.cy;

            if (!wp.initializedPos)
            {
                wp.wx = desiredX;
                wp.wy = desiredY;
                wp.initializedPos = true;
            }

            if (wp.actionTimer > 0f)
            {
                wp.actionTimer -= dt;
                if (wp.hasLunge)
                {
                    float lx = wp.targetX + (wp.wx < wp.targetX ? -22f : 22f);
                    float ly = wp.targetY;
                    wp.wx += (lx - wp.wx) * (float)System.Math.Min(1.0, dt * 22.0);
                    wp.wy += (ly - wp.wy) * (float)System.Math.Min(1.0, dt * 22.0);
                    wp.facingLeft = (wp.targetX < wp.wx);
                }
            }
            else
            {
                wp.hasLunge = false;
                float dx = desiredX - wp.wx;
                float dy = desiredY - wp.wy;
                float dist = (float)System.Math.Sqrt(dx * dx + dy * dy);
                if (dist > 260f)
                {
                    wp.wx = desiredX;
                    wp.wy = desiredY;
                }
                else if (dist > 6f)
                {
                    float spd = (float)System.Math.Min(1.0, dt * 6.5);
                    wp.wx += dx * spd;
                    wp.wy += dy * spd;
                    wp.facingLeft = (dx < 0f);
                    if (wp.hopTimer <= 0f) wp.spine.PlayAnim("paobu", true);
                }
                else
                {
                    if (wp.fidgetFaceTimer > 0f) wp.fidgetFaceTimer -= dt;
                    else wp.facingLeft = (owner.cdir == -1);

                    wp.idleFidgetTimer -= dt;
                    if (wp.idleFidgetTimer <= 0f && wp.hopTimer <= 0f)
                    {
                        int seed = (int)(now * 1000f) + wp.ownerId * 31;
                        int pick = System.Math.Abs(seed) % 4;
                        wp.idleFidgetTimer = 5.5f + (System.Math.Abs(seed / 7) % 50) * 0.1f;
                        if (pick == 0)
                        {
                            // Nhay nhot vui ve
                            wp.hopTimer = 0.72f;
                            if (wp.spine != null) wp.spine.PlayAnim("paobu", false);
                            if (wp.speechTimer <= 0f)
                            {
                                string[] lines = new string[] { "Hehe~", "Chu nhan oi!", "San sang chien!", "Hay da!" };
                                wp.speech = lines[System.Math.Abs(seed / 13) % lines.Length];
                                wp.speechTimer = 2.6f;
                            }
                        }
                        else if (pick == 1)
                        {
                            // Chay lon ton doi ben quanh chu
                            wp.fidgetSide = -wp.fidgetSide;
                        }
                        else if (pick == 2)
                        {
                            // Mua vo khoi dong tai cho
                            wp.actionTimer = 0.58f;
                            wp.hasLunge = false;
                            if (wp.spine != null) wp.spine.PlayAnim("Danh_thuong", false);
                        }
                        else
                        {
                            // Ngo nghieng hai ben
                            wp.facingLeft = !wp.facingLeft;
                            wp.fidgetFaceTimer = 1.8f;
                            wp.hopTimer = 0.38f;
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
                hopY = (float)System.Math.Abs(System.Math.Sin(wp.hopTimer * 11.0)) * 18f;
            }
            if (wp.glowTimer > 0f) wp.glowTimer -= dt;
            if (wp.speechTimer > 0f) wp.speechTimer -= dt;

            float sx = (wp.wx - GameScr.cmx) * zoom;
            float sy = (wp.wy + 11f - hopY - GameScr.cmy) * zoom;
            float baseSize = 102f * zoom;
            if (sx + baseSize * 2f < -40f || sx - baseSize * 2f > sw + 40f || sy < -40f || sy - baseSize * 2f > sh + 40f) continue;

            Color prev = GUI.color;


            // Target impact burst right on enemy when Pet strikes!
            if (wp.hasLunge && wp.actionTimer > 0.18f && wp.actionTimer < 0.95f && _whiteTex != null)
            {
                float tsx = (wp.targetX - GameScr.cmx) * zoom;
                float tsy = (wp.targetY - 22f - GameScr.cmy) * zoom;
                float pulse = 1f - System.Math.Abs(wp.actionTimer - 0.55f) * 2.2f;
                if (pulse > 0.05f)
                {
                    float r = (14f + (1f - pulse) * 24f) * zoom;
                    GUI.color = new Color(1f, 0.86f, 0.25f, pulse * 0.55f);
                    GUI.DrawTexture(new Rect(tsx - r, tsy - r, r * 2f, r * 2f), _whiteTex);
                }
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

            GUI.color = prev;

            // Name + Level + Breakthrough Stars tag above Pet
            int lxMap = (int)(wp.wx - GameScr.cmx);
            int lyMap = (int)(wp.wy + 11f - hopY - GameScr.cmy) - 54;
            string tag = wp.name + " Lv." + wp.level + (wp.tier > 0 ? (" +" + wp.tier) : "") + ((wp.spine != null && !wp.spine.IsReady && !string.IsNullOrEmpty(wp.spine.LastError)) ? (" [" + wp.spine.LastError + "]") : "");
            mFont.tahoma_7_yellow.drawString(g, tag, lxMap, lyMap, mFont.CENTER, mFont.tahoma_7_grey);

            // Rounded NRO-style cream speech bubble with auto-wrap & pointer tail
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
                // Subtle drop shadow
                g.setColor(0, 0.25f);
                g.fillRect(bx + 2, by + 2, bw - 2, bh - 1);
                // Rounded border (soft warm brown-gray)
                g.setColor(0x7C6B51);
                g.fillRect(bx + 2, by, bw - 4, bh);
                g.fillRect(bx, by + 2, bw, bh - 4);
                g.fillRect(bx + 1, by + 1, bw - 2, bh - 2);
                // Inner cream fill
                g.setColor(0xFFFDF5);
                g.fillRect(bx + 2, by + 1, bw - 4, bh - 2);
                g.fillRect(bx + 1, by + 2, bw - 2, bh - 4);
                // Pointer tail pointing down to Pet head
                g.setColor(0x7C6B51);
                g.fillRect(lxMap - 3, by + bh, 7, 1);
                g.fillRect(lxMap - 2, by + bh + 1, 5, 1);
                g.fillRect(lxMap - 1, by + bh + 2, 3, 1);
                g.fillRect(lxMap, by + bh + 3, 1, 1);
                g.setColor(0xFFFDF5);
                g.fillRect(lxMap - 2, by + bh - 1, 5, 2);
                g.fillRect(lxMap - 1, by + bh + 1, 3, 1);
                // Crisp dark NRO text
                for (int li = 0; li < slines.Length; li++)
                    mFont.tahoma_7.drawString(g, slines[li], lxMap, by + 4 + li * 11, mFont.CENTER);
            }
        }
    }
}
}

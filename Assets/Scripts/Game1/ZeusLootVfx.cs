using System;
using System.Collections.Generic;
using UnityEngine;

// He thong Auto Nhat Nhanh (main-thread 130ms) + Hieu ung bay cong vao phim Chuc Nang (x=175, y=15)
// + Am thanh combo nhac nhe + Hien thi Icon & So luong vat pham nhat duoc (tu gop combo)

namespace Game1
{
    public static class ZeusLootVfx
    {
        private class FlyingLoot
        {
            public float sx, sy;       // start screen coords
            public float cx, cy;       // bezier control point
            public float tx, ty;       // target HUD button coords
            public float t;            // 0..1
            public float duration;
            public int iconId;
            public string qtyLabel;
            public int accentHex;
        }

        private class LootToast
        {
            public int iconId;
            public string itemName;
            public long totalQty;
            public float timer;
            public float maxTimer;
            public float popScale;
            public int accentHex;
        }

        private class TrailSpark
        {
            public float x, y, vx, vy, size, life, maxLife;
            public int colorHex;
        }

        private static readonly List<FlyingLoot> _flyers = new List<FlyingLoot>();
        private static readonly List<LootToast> _toasts = new List<LootToast>();
        private static readonly List<TrailSpark> _sparks = new List<TrailSpark>();
        private static readonly Dictionary<int, Texture2D> _iconCache = new Dictionary<int, Texture2D>();

        private static Texture2D _sparkTex = null;
        private static float _lastTime = -1f;
        private static float _bagPulse = 0f;
        private static long _lastAutoPickMs = 0;
        private static long _lastSoundMs = 0;
        private static int _comboStep = 0;
        private static long _lastComboMs = 0;

        private static AudioSource _audioSrc = null;
        private static AudioClip _clipPop = null;
        private static AudioClip _clipArrive = null;
        private static System.Random _rng = new System.Random();

        // Vi tri tam phim Chuc Nang (Menu / Tui do) tren HUD top-left (x_Menu = 160, w=30, h=30)
        private const float TARGET_X = 175f;
        private const float TARGET_Y = 15f;

        // =========================================================================
        // PROCEDURAL LOOT AUDIO (Combo ascending chime, anti-spam)
        // =========================================================================
        private static void EnsureAudio()
        {
            try
            {
                if (_audioSrc == null)
                {
                    GameObject go = GameObject.Find("ZeusSfxHost");
                    if (go == null)
                    {
                        go = new GameObject("ZeusLootSfxHost");
                        UnityEngine.Object.DontDestroyOnLoad(go);
                    }
                    _audioSrc = go.AddComponent<AudioSource>();
                    _audioSrc.playOnAwake = false;
                    _audioSrc.spatialBlend = 0f;
                }
                if (_clipPop == null)
                {
                    _clipPop = BuildChime(880f, 1320f, 0.09f, 0.24f);
                }
                if (_clipArrive == null)
                {
                    _clipArrive = BuildChime(1174.66f, 1567.98f, 0.085f, 0.20f);
                }
            }
            catch { }
        }

        private static AudioClip BuildChime(float f1, float f2, float dur, float vol)
        {
            int sr = 22050;
            int len = (int)(sr * dur);
            if (len < 64) len = 64;
            float[] data = new float[len];
            double phase = 0.0;
            for (int i = 0; i < len; i++)
            {
                float p = i / (float)len;
                float f = f1 + (f2 - f1) * p;
                phase += 2.0 * System.Math.PI * f / sr;
                float env = (1f - p) * (1f - p * 0.4f);
                if (i < 50) env *= (i / 50f);
                data[i] = (float)System.Math.Sin(phase) * env * vol;
            }
            AudioClip c = AudioClip.Create("loot_chime", len, 1, sr, false);
            c.SetData(data, 0);
            return c;
        }

        private static void PlayLootSound(bool arrive)
        {
            long nowMs = mSystem.currentTimeMillis();
            if (!arrive && nowMs - _lastSoundMs < 70) return;
            if (!arrive) _lastSoundMs = nowMs;

            if (nowMs - _lastComboMs > 1800) _comboStep = 0;
            _lastComboMs = nowMs;
            if (!arrive) _comboStep = (_comboStep < 8) ? (_comboStep + 1) : 8;

            EnsureAudio();
            if (_audioSrc == null) return;
            try
            {
                float pitch = 0.96f + _comboStep * 0.045f;
                _audioSrc.pitch = arrive ? (pitch + 0.08f) : pitch;
                _audioSrc.PlayOneShot(arrive ? _clipArrive : _clipPop);
            }
            catch { }
        }

        // =========================================================================
        // TEXTURES & ICON HELPERS
        // =========================================================================
        private static Texture2D GetSparkTex()
        {
            if (_sparkTex != null) return _sparkTex;
            int sz = 16;
            Texture2D tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
            float c = (sz - 1) * 0.5f;
            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    float dx = (x - c) / c;
                    float dy = (y - c) / c;
                    float d = (float)System.Math.Sqrt(dx * dx + dy * dy);
                    float a = (d >= 1f) ? 0f : (1f - d) * (1f - d);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.Apply();
            _sparkTex = tex;
            return _sparkTex;
        }

        private static Texture2D GetIconTex(int iconId)
        {
            if (iconId <= 0) return null;
            Texture2D tex;
            if (_iconCache.TryGetValue(iconId, out tex) && tex != null) return tex;
            int z = mGraphics.zoomLevel;
            if (z < 1) z = 1;
            if (z > 4) z = 4;
            tex = Resources.Load<Texture2D>("x" + z + "/SmallImage/Small" + iconId);
            if (tex == null) tex = Resources.Load<Texture2D>("x2/SmallImage/Small" + iconId);
            if (tex == null) tex = Resources.Load<Texture2D>("x1/SmallImage/Small" + iconId);
            if (tex != null)
            {
                if (_iconCache.Count > 120) _iconCache.Clear();
                _iconCache[iconId] = tex;
            }
            return tex;
        }

        private static string FormatQty(long qty)
        {
            if (qty <= 0) return "+1";
            if (qty >= 1000000000L) return "+" + (qty / 1000000000.0).ToString("0.#") + "B";
            if (qty >= 1000000L) return "+" + (qty / 1000000.0).ToString("0.#") + "M";
            if (qty >= 10000L) return "+" + (qty / 1000.0).ToString("0.#") + "K";
            return "+" + qty;
        }

        private static Color HexToColor(int hex, float alpha)
        {
            return new Color(((hex >> 16) & 0xFF) / 255f, ((hex >> 8) & 0xFF) / 255f, (hex & 0xFF) / 255f, alpha);
        }

        // =========================================================================
        // PUBLIC HOOK: CALLED FROM Controller.cs (case -20: ITEMMAP_MYPICK)
        // =========================================================================
        public static void OnItemPicked(ItemMap itemMap, int qty)
        {
            if (itemMap == null || itemMap.template == null) return;
            try
            {
                int iconId = itemMap.template.iconID;
                string name = itemMap.template.name ?? "Vật phẩm";
                long realQty = (qty > 0) ? qty : 1;

                int accent = 0x38D996; // Emerald default
                if (itemMap.template.type == 9) accent = 0xF5C542;       // Gold
                else if (itemMap.template.type == 10) accent = 0x28C76F; // Gem
                else if (itemMap.template.type == 34) accent = 0xE55039; // Ruby
                else if (itemMap.template.type == 21 || itemMap.template.type == 72 || itemMap.template.type == 11) accent = 0xF5C542;

                // Convert world coordinates to screen coordinates
                float sx = itemMap.x - GameScr.cmx;
                float sy = itemMap.y - GameScr.cmy - 10f;
                if (sx < 8f || sx > GameCanvas.w - 8f || sy < 8f || sy > GameCanvas.h - 8f)
                {
                    sx = Char.myCharz().cx - GameScr.cmx;
                    sy = Char.myCharz().cy - GameScr.cmy - 24f;
                }
                sx = (float)System.Math.Max(16.0, System.Math.Min(GameCanvas.w - 16.0, sx));
                sy = (float)System.Math.Max(20.0, System.Math.Min(GameCanvas.h - 20.0, sy));

                // Spawn flying icon arc toward HUD function button (x=175, y=15)
                if (_flyers.Count >= 18) _flyers.RemoveAt(0);
                FlyingLoot fl = new FlyingLoot();
                fl.sx = sx;
                fl.sy = sy;
                fl.tx = TARGET_X;
                fl.ty = TARGET_Y;
                float midX = (sx + fl.tx) * 0.5f + (float)(_rng.NextDouble() * 54.0 - 27.0);
                float midY = (float)System.Math.Min(sy, fl.ty) - 28f - (float)(_rng.NextDouble() * 24.0);
                if (midY < 10f) midY = 10f;
                fl.cx = midX;
                fl.cy = midY;
                fl.t = 0f;
                fl.duration = 0.42f + (float)(_rng.NextDouble() * 0.10);
                fl.iconId = iconId;
                fl.qtyLabel = FormatQty(realQty);
                fl.accentHex = accent;
                _flyers.Add(fl);

                // Merge or add Loot Toast below HUD function button
                bool merged = false;
                for (int i = 0; i < _toasts.Count; i++)
                {
                    if (_toasts[i].iconId == iconId && _toasts[i].itemName == name && _toasts[i].timer > 0.35f)
                    {
                        _toasts[i].totalQty += realQty;
                        _toasts[i].timer = _toasts[i].maxTimer;
                        _toasts[i].popScale = 1.25f;
                        merged = true;
                        break;
                    }
                }
                if (!merged)
                {
                    if (_toasts.Count >= 4) _toasts.RemoveAt(0);
                    LootToast lt = new LootToast();
                    lt.iconId = iconId;
                    lt.itemName = name;
                    lt.totalQty = realQty;
                    lt.maxTimer = 2.6f;
                    lt.timer = lt.maxTimer;
                    lt.popScale = 1.25f;
                    lt.accentHex = accent;
                    _toasts.Add(lt);
                }

                PlayLootSound(false);
            }
            catch { }
        }

        // =========================================================================
        // MAIN-THREAD FAST AUTO-PICKUP (130ms interval, zero Thread.Sleep lag!)
        // =========================================================================
        public static void Update()
        {
            // Fast main-thread AutoNhat (replaces legacy 1000ms background Thread)
            if (GameScr.aNhat)
            {
                long nowMs = mSystem.currentTimeMillis();
                if (nowMs - _lastAutoPickMs >= 130)
                {
                    Char me = Char.myCharz();
                    if (me != null && me.statusMe != 14 && me.cHP > 0)
                    {
                        ItemMap best = null;
                        int bestDist = int.MaxValue;
                        for (int i = 0; i < GameScr.vItemMap.size(); i++)
                        {
                            ItemMap im = (ItemMap)GameScr.vItemMap.elementAt(i);
                            if (im == null || im.template == null) continue;
                            if (im.playerId != -1 && im.playerId != me.charID) continue;
                            if (im.countAutoPick >= 6) continue;
                            int dx = System.Math.Abs(im.x - me.cx);
                            int dy = System.Math.Abs(im.y - me.cy);
                            if (dx > 180 || dy > 140) continue;
                            int d = dx + dy;
                            if (d < bestDist)
                            {
                                bestDist = d;
                                best = im;
                            }
                        }
                        if (best != null)
                        {
                            _lastAutoPickMs = nowMs;
                            best.countAutoPick++;
                            me.itemFocus = best;
                            Service.gI().pickItem(best.itemMapID);
                        }
                    }
                }
            }

            // Step VFX animations
            float now = Time.realtimeSinceStartup;
            float dt = (_lastTime < 0f) ? 0.016f : (float)System.Math.Min(0.05, System.Math.Max(0.001, (double)(now - _lastTime)));
            _lastTime = now;

            if (_bagPulse > 0f)
            {
                _bagPulse -= dt * 3.8f;
                if (_bagPulse < 0f) _bagPulse = 0f;
            }

            for (int i = _flyers.Count - 1; i >= 0; i--)
            {
                FlyingLoot fl = _flyers[i];
                fl.t += dt / fl.duration;

                float u = 1f - fl.t;
                float px = u * u * fl.sx + 2f * u * fl.t * fl.cx + fl.t * fl.t * fl.tx;
                float py = u * u * fl.sy + 2f * u * fl.t * fl.cy + fl.t * fl.t * fl.ty;

                // Emit subtle sparkling trail dot
                if (_sparks.Count < 48 && _rng.Next(0, 100) < 55)
                {
                    TrailSpark sp = new TrailSpark();
                    sp.x = px + (float)(_rng.NextDouble() * 4.0 - 2.0);
                    sp.y = py + (float)(_rng.NextDouble() * 4.0 - 2.0);
                    sp.vx = (float)(_rng.NextDouble() * 20.0 - 10.0);
                    sp.vy = (float)(_rng.NextDouble() * 20.0 - 10.0);
                    sp.size = 4f + (float)(_rng.NextDouble() * 3.5);
                    sp.maxLife = 0.24f;
                    sp.life = sp.maxLife;
                    sp.colorHex = fl.accentHex;
                    _sparks.Add(sp);
                }

                if (fl.t >= 1f)
                {
                    _bagPulse = 1f;
                    PlayLootSound(true);
                    for (int k = 0; k < 6; k++)
                    {
                        double ang = _rng.NextDouble() * System.Math.PI * 2.0;
                        float spd = 25f + (float)(_rng.NextDouble() * 40.0);
                        TrailSpark sp = new TrailSpark();
                        sp.x = fl.tx;
                        sp.y = fl.ty;
                        sp.vx = (float)System.Math.Cos(ang) * spd;
                        sp.vy = (float)System.Math.Sin(ang) * spd;
                        sp.size = 5f + (float)(_rng.NextDouble() * 4.0);
                        sp.maxLife = 0.30f;
                        sp.life = sp.maxLife;
                        sp.colorHex = fl.accentHex;
                        _sparks.Add(sp);
                    }
                    _flyers.RemoveAt(i);
                }
            }

            for (int i = _sparks.Count - 1; i >= 0; i--)
            {
                TrailSpark sp = _sparks[i];
                sp.life -= dt;
                if (sp.life <= 0f) { _sparks.RemoveAt(i); continue; }
                sp.x += sp.vx * dt;
                sp.y += sp.vy * dt;
            }

            for (int i = _toasts.Count - 1; i >= 0; i--)
            {
                LootToast lt = _toasts[i];
                lt.timer -= dt;
                if (lt.popScale > 1f)
                {
                    lt.popScale -= dt * 1.8f;
                    if (lt.popScale < 1f) lt.popScale = 1f;
                }
                if (lt.timer <= 0f) _toasts.RemoveAt(i);
            }
        }

        // =========================================================================
        // HUD PAINT: CALLED FROM GameScr.cs paint() RIGHT BEFORE IconChucNang
        // =========================================================================
        public static void Paint(mGraphics g)
        {
            if (_flyers.Count == 0 && _toasts.Count == 0 && _sparks.Count == 0 && _bagPulse <= 0.01f) return;
            int z = mGraphics.zoomLevel < 1 ? 1 : mGraphics.zoomLevel;
            bool isRepaint = (UnityEngine.Event.current != null && UnityEngine.Event.current.type == UnityEngine.EventType.Repaint);

            // 1. Glow pulse ring right on the HUD Function button when item lands
            if (_bagPulse > 0.01f && isRepaint)
            {
                Texture2D sTex = GetSparkTex();
                Color prev = GUI.color;
                float sz = 26f + (1f - _bagPulse) * 18f;
                GUI.color = new Color(1f, 0.85f, 0.28f, _bagPulse * 0.72f);
                GUI.DrawTexture(new Rect((TARGET_X - sz * 0.5f) * z, (TARGET_Y - sz * 0.5f) * z, sz * z, sz * z), sTex);
                GUI.color = prev;
            }

            // 2. Trail & arrival circular sparks
            if (_sparks.Count > 0 && isRepaint)
            {
                Texture2D sTex = GetSparkTex();
                Color prev = GUI.color;
                for (int i = 0; i < _sparks.Count; i++)
                {
                    TrailSpark sp = _sparks[i];
                    float a = (float)System.Math.Max(0.0, System.Math.Min(1.0, (double)(sp.life / sp.maxLife)));
                    GUI.color = HexToColor(sp.colorHex, a);
                    float h = sp.size * 0.5f;
                    GUI.DrawTexture(new Rect((sp.x - h) * z, (sp.y - h) * z, sp.size * z, sp.size * z), sTex);
                }
                GUI.color = prev;
            }

            // 3. Flying item icons along smooth Bezier curve + qty badge
            for (int i = 0; i < _flyers.Count; i++)
            {
                FlyingLoot fl = _flyers[i];
                float u = 1f - fl.t;
                float px = u * u * fl.sx + 2f * u * fl.t * fl.cx + fl.t * fl.t * fl.tx;
                float py = u * u * fl.sy + 2f * u * fl.t * fl.cy + fl.t * fl.t * fl.ty;
                float sc = 1.05f - fl.t * 0.35f;
                float sz = 20f * sc;

                Texture2D iconTex = GetIconTex(fl.iconId);
                if (isRepaint)
                {
                    Texture2D sTex = GetSparkTex();
                    Color prev = GUI.color;
                    GUI.color = HexToColor(fl.accentHex, 0.55f);
                    GUI.DrawTexture(new Rect((px - sz * 0.72f) * z, (py - sz * 0.72f) * z, sz * 1.44f * z, sz * 1.44f * z), sTex);
                    if (iconTex != null)
                    {
                        GUI.color = Color.white;
                        GUI.DrawTexture(new Rect((px - sz * 0.5f) * z, (py - sz * 0.5f) * z, sz * z, sz * z), iconTex);
                    }
                    GUI.color = prev;
                }
                if (iconTex == null)
                {
                    SmallImage.drawSmallImage(g, fl.iconId, (int)px, (int)py, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                }
                mFont.tahoma_7b_yellow.drawString(g, fl.qtyLabel, (int)px, (int)(py - sz * 0.5f - 8f), mFont.CENTER);
            }

            // 4. Compact Loot Toast Stack right below the HUD Function button (x=156, y=34)
            if (_toasts.Count > 0)
            {
                int bx = 156;
                int by = 34;
                int bw = 134;
                int bh = 20;
                for (int i = 0; i < _toasts.Count; i++)
                {
                    LootToast lt = _toasts[i];
                    int ry = by + i * (bh + 2);
                    g.setColor(0, 0.62f);
                    g.fillRect(bx, ry, bw, bh);
                    g.setColor(lt.accentHex);
                    g.fillRect(bx, ry, 2, bh);
                    g.setColor(0x2B3A59);
                    g.drawRect(bx, ry, bw, bh);

                    Texture2D tIconTex = GetIconTex(lt.iconId);
                    if (isRepaint && tIconTex != null)
                    {
                        Color prev = GUI.color;
                        GUI.color = Color.white;
                        float isz = 15f * lt.popScale;
                        GUI.DrawTexture(new Rect((bx + 12f - isz * 0.5f) * z, (ry + 10f - isz * 0.5f) * z, isz * z, isz * z), tIconTex);
                        GUI.color = prev;
                    }
                    else if (tIconTex == null)
                    {
                        SmallImage.drawSmallImage(g, lt.iconId, bx + 12, ry + 10, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                    }

                    string shortName = lt.itemName;
                    if (shortName.Length > 13) shortName = shortName.Substring(0, 11) + "..";
                    mFont.tahoma_7_white.drawString(g, shortName, bx + 23, ry + 4, mFont.LEFT);
                    mFont.tahoma_7b_yellow.drawString(g, FormatQty(lt.totalQty), bx + bw - 5, ry + 4, mFont.RIGHT);
                }
            }
        }
    }
}

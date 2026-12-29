using System;
using System.Reflection;
using UnityEngine;

namespace Game2
{

// NroNats Special Map VFX: 16-Frame LED Firework Poles + 3D Dark-Fantasy Eye-Tracking Boss Eyes (100/200/300 mu)
// Pure Texture2D sprite animation (zero raw vector VFX), safe for Game1/Game2/Game3, APK, PC, iOS, WebGL.
public static class ZeusSpecialMapVfx
{
    private static bool _loaded;
    private static Texture2D _ledSheet1;
    private static Texture2D _ledSheet2;
    private static Texture2D _eyeRift;
    private static Texture2D _eyeIris;
    private static Texture2D _eyePupil;
    private static Texture2D _eyeSmoke;
    private static Texture2D _solidBlack;

    // Editable list of festive map IDs with 16-frame LED Firework Poles
    private static readonly int[] LedMapIds = new int[] { 24, 25, 26, 84, 92, 93, 94, 96, 97, 98, 99, 100, 102, 103, 129, 145, 154, 155 };

    private static int _activeTier = 0; // 0=off, 1=100mu, 2=200mu, 3=300mu
    private static int _manualTier = 0;
    private static float _manualUntil = 0f;
    private static float _tierTimer = 0f;
    private static float _bossAlpha = 0f;
    private static float _openMain = 0f;
    private static float _openSide = 0f;
    private static float _lastTime = -1f;
    private static float _scanAccum = 0f;

    // Independent smooth eye-tracking offsets for 3 eyes (0=center, 1=left, 2=right)
    private static readonly float[] _lookX = new float[3];
    private static readonly float[] _lookY = new float[3];

    // Cached reflection for BigDouble / huge HP exponent detection on Char
    private static bool _reflInit = false;
    private static FieldInfo[] _charHpFields = null;

    public static void TriggerBossEye(int tier, float durationSec = 12f)
    {
        if (tier < 1) { _manualTier = 0; _manualUntil = 0f; return; }
        if (tier > 3) tier = 3;
        _manualTier = tier;
        _manualUntil = Time.realtimeSinceStartup + durationSec;
    }

    private static void EnsureLoaded()
    {
        if (_loaded) return;
        _loaded = true;
        _ledSheet1 = Resources.Load<Texture2D>("ZeusSpecialMapEff/led_phao_hoa_1_16f");
        _ledSheet2 = Resources.Load<Texture2D>("ZeusSpecialMapEff/led_phao_hoa_2_16f");
        _eyeRift   = Resources.Load<Texture2D>("ZeusSpecialMapEff/dark_eye_rift");
        _eyeIris   = Resources.Load<Texture2D>("ZeusSpecialMapEff/dark_iris_abyss");
        _eyePupil  = Resources.Load<Texture2D>("ZeusSpecialMapEff/dark_pupil_eclipse");
        _eyeSmoke  = Resources.Load<Texture2D>("ZeusSpecialMapEff/dark_aura_smoke");
        _solidBlack = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        _solidBlack.SetPixel(0, 0, Color.white);
        _solidBlack.Apply();
    }

    private static void InitReflection()
    {
        if (_reflInit) return;
        _reflInit = true;
        try
        {
            Type ct = typeof(Char);
            FieldInfo[] all = ct.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            System.Collections.Generic.List<FieldInfo> matched = new System.Collections.Generic.List<FieldInfo>();
            for (int i = 0; i < all.Length; i++)
            {
                string n = all[i].Name.ToLowerInvariant();
                if (n.Contains("hp") && (n.Contains("big") || n.Contains("exp") || n.Contains("str") || n.Contains("full")))
                {
                    matched.Add(all[i]);
                }
            }
            _charHpFields = matched.ToArray();
        }
        catch { _charHpFields = new FieldInfo[0]; }
    }

    private static int ExtractExponent(object val)
    {
        if (val == null) return 0;
        if (val is int iv) return iv;
        if (val is long lv)
        {
            if (lv <= 0) return 0;
            return (int)System.Math.Floor(System.Math.Log10((double)lv));
        }
        if (val is double dv)
        {
            if (double.IsNaN(dv) || double.IsInfinity(dv) || dv <= 0) return 0;
            return (int)System.Math.Floor(System.Math.Log10(dv));
        }
        if (val is string sv)
        {
            return ParseExpFromString(sv);
        }
        // Check BigDouble-like struct/class with exp / exponent / e field
        try
        {
            Type t = val.GetType();
            FieldInfo fExp = t.GetField("exp") ?? t.GetField("exponent") ?? t.GetField("e") ?? t.GetField("Exp");
            if (fExp != null)
            {
                object ev = fExp.GetValue(val);
                if (ev is int ei) return ei;
                if (ev is long el) return (int)el;
                if (ev is double ed) return (int)ed;
            }
            string s = val.ToString();
            if (!string.IsNullOrEmpty(s)) return ParseExpFromString(s);
        }
        catch { }
        return 0;
    }

    private static int ParseExpFromString(string s)
    {
        if (string.IsNullOrEmpty(s)) return 0;
        // Match scientific e+NNN or 10^NNN
        int idx = s.IndexOf("e+", StringComparison.OrdinalIgnoreCase);
        if (idx >= 0)
        {
            int parsed = ReadLeadingInt(s, idx + 2);
            if (parsed > 0) return parsed;
        }
        idx = s.IndexOf("10^", StringComparison.OrdinalIgnoreCase);
        if (idx >= 0)
        {
            int parsed = ReadLeadingInt(s, idx + 3);
            if (parsed > 0) return parsed;
        }
        idx = s.IndexOf("e", StringComparison.OrdinalIgnoreCase);
        if (idx > 0 && idx + 1 < s.Length && char.IsDigit(s[idx + 1]))
        {
            int parsed = ReadLeadingInt(s, idx + 1);
            if (parsed >= 30) return parsed;
        }
        return 0;
    }

    private static int ReadLeadingInt(string s, int start)
    {
        int val = 0;
        bool any = false;
        for (int i = start; i < s.Length; i++)
        {
            char c = s[i];
            if (c >= '0' && c <= '9') { val = val * 10 + (c - '0'); any = true; }
            else break;
        }
        return any ? val : 0;
    }

    private static int DetectBossTierInMap()
    {
        float now = Time.realtimeSinceStartup;
        if (_manualTier > 0 && now < _manualUntil) return _manualTier;
        _manualTier = 0;

        InitReflection();
        int maxExp = 0;
        try
        {
            MyVector v = GameScr.vCharInMap;
            if (v == null) return 0;
            int cnt = v.size();
            for (int i = 0; i < cnt; i++)
            {
                Char c = v.elementAt(i) as Char;
                if (c == null || c.me) continue;
                // Only bosses (negative charID or cTypePk == 5) and alive
                bool isBoss = (c.charID < 0 || c.cTypePk == 5);
                if (!isBoss || c.cHP <= 0) continue;

                // Check custom BigDouble / string HP fields first
                if (_charHpFields != null)
                {
                    for (int k = 0; k < _charHpFields.Length; k++)
                    {
                        int e = ExtractExponent(_charHpFields[k].GetValue(c));
                        if (e > maxExp) maxExp = e;
                    }
                }
                // Fallback: check cName for "(100m)" or "10^100" tags if any
                if (maxExp < 100 && !string.IsNullOrEmpty(c.cName))
                {
                    int ne = ParseExpFromString(c.cName);
                    if (ne > maxExp) maxExp = ne;
                }
            }
        }
        catch { }

        if (maxExp >= 300) return 3;
        if (maxExp >= 200) return 2;
        if (maxExp >= 100) return 1;
        return 0;
    }

    private static bool IsLedMap(int mapId)
    {
        for (int i = 0; i < LedMapIds.Length; i++)
            if (LedMapIds[i] == mapId) return true;
        return false;
    }

    private static void StepAnimation()
    {
        float now = Time.realtimeSinceStartup;
        float dt = (_lastTime < 0f) ? 0.016f : System.Math.Min(0.05f, System.Math.Max(0.001f, now - _lastTime));
        _lastTime = now;

        _scanAccum += dt;
        if (_scanAccum >= 0.35f)
        {
            _scanAccum = 0f;
            int detected = DetectBossTierInMap();
            if (detected != _activeTier)
            {
                if (detected > 0 && _activeTier == 0) _tierTimer = 0f;
                _activeTier = detected;
            }
        }

        if (_activeTier > 0)
        {
            _tierTimer += dt;
            _bossAlpha = System.Math.Min(1f, _bossAlpha + dt * 1.8f);
            float p = System.Math.Min(1f, _tierTimer / 0.7f);
            float baseOpen = 1f - (1f - p) * (1f - p) * (1f - p);
            float bt = (_tierTimer > 0.7f) ? ((_tierTimer - 0.7f) % 5.5f) : 0f;
            float blink = (bt > 4.6f && bt < 4.92f)
                ? (1f - 0.88f * (float)System.Math.Sin(((bt - 4.6f) / 0.32f) * System.Math.PI))
                : 1f;
            _openMain = baseOpen * blink;

            if (_activeTier >= 3)
            {
                float t2 = System.Math.Max(0f, _tierTimer - 0.35f);
                float p2 = System.Math.Min(1f, t2 / 0.6f);
                _openSide = 1f - (1f - p2) * (1f - p2) * (1f - p2);
            }
            else _openSide = 0f;
        }
        else
        {
            _bossAlpha = System.Math.Max(0f, _bossAlpha - dt * 1.5f);
            _openMain = System.Math.Max(0f, _openMain - dt * 2.2f);
            _openSide = System.Math.Max(0f, _openSide - dt * 2.2f);
        }
    }

    // Call in GameScr.paint() right AFTER painting sky/parallax background and BEFORE foreground characters
    public static void PaintSkyAndLed(mGraphics g)
    {
        if (Event.current == null || Event.current.type != EventType.Repaint) return;
        EnsureLoaded();
        StepAnimation();

        int zoom = mGraphics.zoomLevel;
        if (zoom < 1) zoom = 1;
        float sw = Screen.width;
        float sh = Screen.height;
        float t = Time.realtimeSinceStartup;

        // 1. Paint 16-Frame LED Firework Poles on festive maps (world space)
        if (IsLedMap(TileMap.mapID) && _ledSheet1 != null && _ledSheet2 != null)
        {
            PaintLedPoles(t, zoom, sw, sh);
        }

        // 2. Paint 3D Dark-Fantasy Eye-Tracking Boss Eyes (100/200/300 mu)
        if (_bossAlpha > 0.01f && _eyeIris != null && _eyePupil != null && _eyeRift != null)
        {
            PaintBossEyes(t, zoom, sw, sh);
        }
    }

    private static void PaintLedPoles(float t, int zoom, float sw, float sh)
    {
        float dim = 1f - _bossAlpha * 0.55f;
        int baseFrame = ((int)(t * 11f)) % 16;
        int mapW = TileMap.pxw;
        int groundY = TileMap.pxh - 48;
        if (mapW < 300) mapW = 960;
        if (groundY < 160) groundY = 260;

        // Place 3 festive poles evenly spaced across the map
        float[] worldX = new float[] { mapW * 0.22f, mapW * 0.50f, mapW * 0.78f };
        int[] offsets = new int[] { 0, 5, 10 };
        float poleW = 90f * zoom;
        float poleH = 160f * zoom;

        Color prev = GUI.color;
        GUI.color = new Color(1f, 1f, 1f, dim);
        for (int i = 0; i < worldX.Length; i++)
        {
            Texture2D sheet = (i == 1) ? _ledSheet2 : _ledSheet1;
            float sx = (worldX[i] - GameScr.cmx) * zoom;
            float sy = (groundY - GameScr.cmy) * zoom;
            if (sx + poleW < -40f || sx - poleW > sw + 40f) continue;

            int f = (baseFrame + offsets[i]) % 16;
            Rect dst = new Rect(sx - poleW * 0.5f, sy - poleH, poleW, poleH);
            Rect uv = new Rect(f / 16f, 0f, 1f / 16f, 1f);
            GUI.DrawTextureWithTexCoords(dst, sheet, uv, true);
        }
        GUI.color = prev;
    }

    private static void PaintBossEyes(float t, int zoom, float sw, float sh)
    {
        // Get player screen position for real-time eye-tracking
        float px = sw * 0.5f;
        float py = sh * 0.72f;
        try
        {
            Char me = Char.myCharz();
            if (me != null)
            {
                px = (me.cx - GameScr.cmx) * zoom;
                py = (me.cy - GameScr.cmy) * zoom;
            }
        }
        catch { }

        // Subtle crimson abyssal tint over sky
        Color prev = GUI.color;
        if (_solidBlack != null)
        {
            GUI.color = new Color(0.28f, 0.02f, 0.08f, 0.42f * _bossAlpha);
            GUI.DrawTexture(new Rect(0, 0, sw, sh), _solidBlack);
        }

        float scaleBase = System.Math.Min(sw / 960f, sh / 540f);
        float dt = 0.016f;

        if (_activeTier == 1)
        {
            DrawSingleDarkEye(sw * 0.5f, sh * 0.34f, 180f * scaleBase, 90f * scaleBase, _openMain, t, 1, 0f, _bossAlpha, 0, px, py, dt);
        }
        else if (_activeTier == 2)
        {
            DrawSingleDarkEye(sw * 0.5f, sh * 0.34f, 220f * scaleBase, 105f * scaleBase, _openMain, t, 2, 0f, _bossAlpha, 0, px, py, dt);
        }
        else if (_activeTier >= 3)
        {
            DrawSingleDarkEye(sw * 0.20f, sh * 0.41f, 120f * scaleBase, 60f * scaleBase, _openSide, t + 1.3f, 2, -8f, _bossAlpha * 0.92f, 1, px, py, dt);
            DrawSingleDarkEye(sw * 0.80f, sh * 0.41f, 120f * scaleBase, 60f * scaleBase, _openSide, t + 2.7f, 2,  8f, _bossAlpha * 0.92f, 2, px, py, dt);
            DrawSingleDarkEye(sw * 0.50f, sh * 0.29f, 180f * scaleBase, 86f * scaleBase, _openMain, t,        2,  0f, _bossAlpha,         0, px, py, dt);
        }
        GUI.color = prev;
    }

    private static void DrawSingleDarkEye(
        float cx, float cy, float rx, float ry, float openAmt, float t,
        int mode, float tiltDeg, float alpha, int slot, float px, float py, float dt)
    {
        if (openAmt <= 0.02f || alpha <= 0.01f) return;

        // Compute smooth eye-tracking offset toward player (px, py)
        float dx = px - cx;
        float dy = py - cy;
        float dist = (float)System.Math.Sqrt(dx * dx + dy * dy);
        if (dist < 1f) dist = 1f;
        float strength = System.Math.Min(1f, dist / (rx * 1.4f));
        float maxOX = rx * (mode == 1 ? 0.32f : 0.22f);
        float maxOY = ry * 0.32f;
        float targetLx = (dx / dist) * maxOX * strength;
        float targetLy = (dy / dist) * maxOY * strength;

        float lerp = System.Math.Min(1f, dt * 7.5f);
        _lookX[slot] += (targetLx - _lookX[slot]) * lerp;
        _lookY[slot] += (targetLy - _lookY[slot]) * lerp;
        float lx = _lookX[slot];
        float ly = _lookY[slot];

        Matrix4x4 oldMat = GUI.matrix;

        // 1. Swirling dark qi smoke behind rift
        if (_eyeSmoke != null)
        {
            float sw2 = rx * 3.0f;
            float sh2 = ry * 3.3f;
            GUI.color = new Color(1f, 1f, 1f, alpha * System.Math.Min(1f, openAmt * 1.2f) * 0.65f);
            GUIUtility.RotateAroundPivot(tiltDeg + t * 14f, new Vector2(cx, cy));
            GUI.DrawTexture(new Rect(cx - sw2 * 0.5f, cy - sh2 * 0.5f, sw2, sh2), _eyeSmoke);
            GUI.matrix = oldMat;
        }

        // 2. Spinning fibrous violet nebula iris (scaled vertically by openAmt + 55% tracking parallax)
        float irisW = rx * 1.95f;
        float irisH = ry * 2.05f * openAmt;
        float ix = cx + lx * 0.55f;
        float iy = cy + ly * 0.55f;
        GUI.color = new Color(1f, 1f, 1f, alpha * 0.92f);
        GUIUtility.RotateAroundPivot(tiltDeg + t * 22f, new Vector2(ix, iy));
        GUI.DrawTexture(new Rect(ix - irisW * 0.5f, iy - irisH * 0.5f, irisW, irisH), _eyeIris);
        GUI.matrix = oldMat;

        // 3. Black-hole golden-vein pupil(s) (100% tracking lock on player!)
        float pulse = 1f + 0.05f * (float)System.Math.Sin(t * 3.8f);
        GUI.color = new Color(1f, 1f, 1f, alpha);
        if (mode == 1)
        {
            float ps = ry * 1.75f * pulse;
            float ph = ps * openAmt;
            float ux = cx + lx;
            float uy = cy + ly;
            GUIUtility.RotateAroundPivot(tiltDeg + t * 11f, new Vector2(ux, uy));
            GUI.DrawTexture(new Rect(ux - ps * 0.5f, uy - ph * 0.5f, ps, ph), _eyePupil);
            GUI.matrix = oldMat;
        }
        else
        {
            float orb = t * 0.45f;
            float p1x = cx - rx * 0.19f + lx + (float)System.Math.Cos(orb) * 3f;
            float p1y = cy + ly + (float)System.Math.Sin(orb) * 2.5f;
            float p2x = cx + rx * 0.24f + lx - (float)System.Math.Cos(orb) * 3f;
            float p2y = cy + ly - (float)System.Math.Sin(orb) * 2.5f;
            float ps1 = ry * 1.52f * pulse;
            float ps2 = ry * 1.05f * (1f + 0.05f * (float)System.Math.Cos(t * 4.2f));

            GUIUtility.RotateAroundPivot(tiltDeg + t * 14f, new Vector2(p1x, p1y));
            GUI.DrawTexture(new Rect(p1x - ps1 * 0.5f, p1y - ps1 * 0.5f * openAmt, ps1, ps1 * openAmt), _eyePupil);
            GUI.matrix = oldMat;

            GUIUtility.RotateAroundPivot(tiltDeg - t * 20f, new Vector2(p2x, p2y));
            GUI.DrawTexture(new Rect(p2x - ps2 * 0.5f, p2y - ps2 * 0.5f * openAmt, ps2, ps2 * openAmt), _eyePupil);
            GUI.matrix = oldMat;
        }

        // 4. Shattered obsidian-blood dimensional rift eyelid frame
        float rw = rx * 2.65f;
        float rh = ry * 2.82f * (0.28f + 0.72f * openAmt);
        GUI.color = new Color(1f, 1f, 1f, alpha * 0.96f);
        GUIUtility.RotateAroundPivot(tiltDeg, new Vector2(cx, cy));
        GUI.DrawTexture(new Rect(cx - rw * 0.5f, cy - rh * 0.5f, rw, rh), _eyeRift);
        GUI.matrix = oldMat;
    }
}
}

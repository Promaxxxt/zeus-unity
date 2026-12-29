using System;
using UnityEngine;

namespace Game1
{

// NroNats Special Map VFX v2:
// 1) 16-Frame Animated LED Firework Poles on dark-background maps (world layer, after TileMap.paintTilemap)
// 2) 3D Dark-Fantasy Eye-Tracking Boss Eyes for Bosses with BigDouble HP >= 10^100 / 10^200 / 10^300 (sky layer)
// Zero reflection, direct BigDouble.e check, GameCanvas.w/h * zoomLevel coordinate space (Game1/Game2/Game3 safe).
public static class ZeusSpecialMapVfx
{
    private static bool _loaded;
    private static Texture2D _ledSheet1;
    private static Texture2D _ledSheet2;
    private static Texture2D _eyeRift;
    private static Texture2D _eyeIris;
    private static Texture2D _eyePupil;
    private static Texture2D _eyeSmoke;
    private static Texture2D _solidWhite;

    // Dark-background maps for 16-frame LED Firework Poles
    private static readonly int[] LedMapIds = new int[]
    {
        24, 25, 26, 84,
        92, 93, 94, 96, 97, 98, 99, 100, 102, 103,
        129, 145, 154, 155
    };

    private static int _activeTier = 0; // 0=off, 1=100mu, 2=200mu, 3=300mu
    private static int _manualTier = 0;
    private static float _manualUntil = 0f;
    private static float _tierTimer = 0f;
    private static float _bossAlpha = 0f;
    private static float _openMain = 0f;
    private static float _openSide = 0f;
    private static float _lastTime = -1f;
    private static float _scanAccum = 0f;
    private static int _lastSteppedFrame = -1;

    // Cached LED pole ground positions per mapID
    private static int _cachedLedMapId = -999;
    private static float[] _poleWorldX = null;
    private static float[] _poleGroundY = null;

    // Independent smooth eye-tracking offsets for 3 eyes (0=center, 1=left, 2=right)
    private static readonly float[] _lookX = new float[3];
    private static readonly float[] _lookY = new float[3];

    public static void TriggerBossEye(int tier, float durationSec = 12f)
    {
        if (tier < 1) { _manualTier = 0; _manualUntil = 0f; return; }
        if (tier > 3) tier = 3;
        _manualTier = tier;
        _manualUntil = Time.realtimeSinceStartup + durationSec;
    }

    private static Texture2D LoadTex(string path)
    {
        Texture2D tex = Resources.Load<Texture2D>(path);
        if (tex != null)
        {
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
        }
        return tex;
    }

    private static void EnsureLoaded()
    {
        if (_loaded) return;
        _loaded = true;
        _ledSheet1 = LoadTex("ZeusSpecialMapEff/led_phao_hoa_1_16f");
        _ledSheet2 = LoadTex("ZeusSpecialMapEff/led_phao_hoa_2_16f");
        _eyeRift   = LoadTex("ZeusSpecialMapEff/dark_eye_rift");
        _eyeIris   = LoadTex("ZeusSpecialMapEff/dark_iris_abyss");
        _eyePupil  = LoadTex("ZeusSpecialMapEff/dark_pupil_eclipse");
        _eyeSmoke  = LoadTex("ZeusSpecialMapEff/dark_aura_smoke");
        _solidWhite = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        _solidWhite.SetPixel(0, 0, Color.white);
        _solidWhite.Apply();
    }

    private static int DetectBossTierInMap()
    {
        float now = Time.realtimeSinceStartup;
        if (_manualTier > 0 && now < _manualUntil) return _manualTier;
        _manualTier = 0;

        long maxExp = 0L;
        try
        {
            MyVector v = GameScr.vCharInMap;
            if (v == null) return 0;
            int cnt = v.size();
            for (int i = 0; i < cnt; i++)
            {
                Char c = v.elementAt(i) as Char;
                if (c == null || c.me) continue;

                // Living boss check (negative charID or cTypePk == 5)
                bool isBoss = (c.charID < 0 || c.cTypePk == 5);
                if (!isBoss) continue;
                if (c.cHP.m <= 0.0) continue;

                // Direct BigDouble exponent read (zero reflection, IL2CPP-safe)
                long eFull = (c.cHPFull.m > 0.0) ? c.cHPFull.e : 0L;
                long eCur  = (c.cHP.m > 0.0) ? c.cHP.e : 0L;
                long eBest = (eFull > eCur) ? eFull : eCur;
                if (eBest > maxExp) maxExp = eBest;
            }
        }
        catch { }

        if (maxExp >= 300L) return 3;
        if (maxExp >= 200L) return 2;
        if (maxExp >= 100L) return 1;
        return 0;
    }

    private static bool IsLedMap(int mapId)
    {
        for (int i = 0; i < LedMapIds.Length; i++)
            if (LedMapIds[i] == mapId) return true;
        return false;
    }

    private static void StepAnimationOncePerFrame()
    {
        int fc = Time.frameCount;
        if (_lastSteppedFrame == fc) return;
        _lastSteppedFrame = fc;

        float now = Time.realtimeSinceStartup;
        float dt = (_lastTime < 0f) ? 0.016f : (float)System.Math.Min(0.05, System.Math.Max(0.001, (double)(now - _lastTime)));
        _lastTime = now;

        _scanAccum += dt;
        if (_scanAccum >= 0.30f)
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
            _bossAlpha = (float)System.Math.Min(1.0, _bossAlpha + dt * 1.8);
            float p = (float)System.Math.Min(1.0, _tierTimer / 0.7);
            float baseOpen = 1f - (1f - p) * (1f - p) * (1f - p);
            float bt = (_tierTimer > 0.7f) ? ((_tierTimer - 0.7f) % 5.5f) : 0f;
            float blink = (bt > 4.6f && bt < 4.92f)
                ? (1f - 0.88f * (float)System.Math.Sin(((bt - 4.6f) / 0.32f) * System.Math.PI))
                : 1f;
            _openMain = baseOpen * blink;

            if (_activeTier >= 3)
            {
                float t2 = (float)System.Math.Max(0.0, _tierTimer - 0.35);
                float p2 = (float)System.Math.Min(1.0, t2 / 0.6);
                _openSide = 1f - (1f - p2) * (1f - p2) * (1f - p2);
            }
            else _openSide = 0f;
        }
        else
        {
            _bossAlpha = (float)System.Math.Max(0.0, _bossAlpha - dt * 1.5);
            _openMain  = (float)System.Math.Max(0.0, _openMain - dt * 2.2);
            _openSide  = (float)System.Math.Max(0.0, _openSide - dt * 2.2);
        }
    }

    private static float FindGroundY(int wx, int fallbackY)
    {
        try
        {
            int pxh = TileMap.pxh;
            if (pxh < 120) return fallbackY;
            // Scan downward from upper-middle to find the first solid top floor tile (T_TOP = 2)
            for (int y = 48; y < pxh - 12; y += 12)
            {
                if ((TileMap.tileTypeAtPixel(wx, y) & 2) == 2)
                {
                    return (float)((y / 24) * 24);
                }
            }
        }
        catch { }
        return (float)fallbackY;
    }

    private static void BuildLedPositionsForCurrentMap()
    {
        int mapId = TileMap.mapID;
        if (_cachedLedMapId == mapId && _poleWorldX != null) return;
        _cachedLedMapId = mapId;

        int mapW = TileMap.pxw;
        int mapH = TileMap.pxh;
        if (mapW < 360) mapW = 960;
        if (mapH < 180) mapH = 360;
        int fallbackY = mapH - 24;

        // Place 1 pole every ~320px (minimum 3, maximum 6) so dark maps always show poles in view
        int count = mapW / 320;
        if (count < 3) count = 3;
        if (count > 6) count = 6;

        _poleWorldX = new float[count];
        _poleGroundY = new float[count];
        float margin = 120f;
        float span = (float)System.Math.Max(120.0, mapW - margin * 2f);
        for (int i = 0; i < count; i++)
        {
            float frac = (count == 1) ? 0.5f : ((float)i / (float)(count - 1));
            int wx = (int)(margin + span * frac);
            _poleWorldX[i] = wx;
            _poleGroundY[i] = FindGroundY(wx, fallbackY);
        }
    }

    // Backwards-compatible wrapper if older hook exists
    public static void PaintSkyAndLed(mGraphics g)
    {
        PaintSkyBossEyes(g);
    }

    // HOOK 1: Call in GameScr.paint(mGraphics g) right AFTER GameCanvas.paintBGGameScr(g);
    public static void PaintSkyBossEyes(mGraphics g)
    {
        if (Event.current == null || Event.current.type != EventType.Repaint) return;
        EnsureLoaded();
        StepAnimationOncePerFrame();

        if (_bossAlpha <= 0.01f || _eyeIris == null || _eyePupil == null || _eyeRift == null) return;

        int zoom = mGraphics.zoomLevel;
        if (zoom < 1) zoom = 1;
        float sw = GameCanvas.w * zoom;
        float sh = GameCanvas.h * zoom;
        float t = Time.realtimeSinceStartup;

        PaintBossEyesInternal(t, zoom, sw, sh);
    }

    // HOOK 2: Call in GameScr.paint(mGraphics g) right AFTER TileMap.paintTilemap(g); (before vCharInMap)
    public static void PaintWorldLedPoles(mGraphics g)
    {
        if (Event.current == null || Event.current.type != EventType.Repaint) return;
        if (!IsLedMap(TileMap.mapID)) return;
        EnsureLoaded();
        StepAnimationOncePerFrame();

        if (_ledSheet1 == null || _ledSheet2 == null) return;

        int zoom = mGraphics.zoomLevel;
        if (zoom < 1) zoom = 1;
        float sw = GameCanvas.w * zoom;
        float sh = GameCanvas.h * zoom;
        float t = Time.realtimeSinceStartup;

        BuildLedPositionsForCurrentMap();
        if (_poleWorldX == null) return;

        float dim = 1f - _bossAlpha * 0.45f;
        int baseFrame = ((int)(t * 11f)) % 16;
        float poleW = 104f * zoom;
        float poleH = 186f * zoom;

        Color prev = GUI.color;
        GUI.color = new Color(1f, 1f, 1f, dim);
        for (int i = 0; i < _poleWorldX.Length; i++)
        {
            Texture2D sheet = ((i % 2) == 1) ? _ledSheet2 : _ledSheet1;
            float sx = (_poleWorldX[i] - GameScr.cmx) * zoom;
            float sy = (_poleGroundY[i] - GameScr.cmy) * zoom;
            if (sx + poleW < -40f || sx - poleW > sw + 40f) continue;
            if (sy < -40f || sy - poleH > sh + 40f) continue;

            int f = (baseFrame + i * 5) % 16;
            Rect dst = new Rect(sx - poleW * 0.5f, sy - poleH, poleW, poleH);
            Rect uv = new Rect(f / 16f, 0f, 1f / 16f, 1f);
            GUI.DrawTextureWithTexCoords(dst, sheet, uv, true);
        }
        GUI.color = prev;
    }

    private static void PaintBossEyesInternal(float t, int zoom, float sw, float sh)
    {
        // Player screen position in GameCanvas * zoom space for real-time eye-tracking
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

        // Subtle crimson abyssal veil over sky
        Color prev = GUI.color;
        if (_solidWhite != null)
        {
            GUI.color = new Color(0.28f, 0.02f, 0.08f, 0.38f * _bossAlpha);
            GUI.DrawTexture(new Rect(0f, 0f, sw, sh), _solidWhite);
        }

        float scaleBase = (float)System.Math.Min(sw / 960.0, sh / 540.0);
        float dt = 0.016f;

        if (_activeTier == 1)
        {
            DrawSingleDarkEye(sw * 0.50f, sh * 0.30f, 185f * scaleBase, 92f * scaleBase, _openMain, t, 1, 0f, _bossAlpha, 0, px, py, dt);
        }
        else if (_activeTier == 2)
        {
            DrawSingleDarkEye(sw * 0.50f, sh * 0.30f, 225f * scaleBase, 108f * scaleBase, _openMain, t, 2, 0f, _bossAlpha, 0, px, py, dt);
        }
        else if (_activeTier >= 3)
        {
            DrawSingleDarkEye(sw * 0.21f, sh * 0.37f, 125f * scaleBase, 62f * scaleBase, _openSide, t + 1.3f, 2, -8f, _bossAlpha * 0.92f, 1, px, py, dt);
            DrawSingleDarkEye(sw * 0.79f, sh * 0.37f, 125f * scaleBase, 62f * scaleBase, _openSide, t + 2.7f, 2,  8f, _bossAlpha * 0.92f, 2, px, py, dt);
            DrawSingleDarkEye(sw * 0.50f, sh * 0.26f, 185f * scaleBase, 88f * scaleBase, _openMain, t,        2,  0f, _bossAlpha,         0, px, py, dt);
        }
        GUI.color = prev;
    }

    private static void DrawSingleDarkEye(
        float cx, float cy, float rx, float ry, float openAmt, float t,
        int mode, float tiltDeg, float alpha, int slot, float px, float py, float dt)
    {
        if (openAmt <= 0.02f || alpha <= 0.01f) return;

        // Smooth eye-tracking toward player (px, py)
        float dx = px - cx;
        float dy = py - cy;
        float dist = (float)System.Math.Sqrt(dx * dx + dy * dy);
        if (dist < 1f) dist = 1f;
        float strength = (float)System.Math.Min(1.0, dist / (rx * 1.4));
        float maxOX = rx * (mode == 1 ? 0.32f : 0.22f);
        float maxOY = ry * 0.32f;
        float targetLx = (dx / dist) * maxOX * strength;
        float targetLy = (dy / dist) * maxOY * strength;

        float lerp = (float)System.Math.Min(1.0, dt * 7.5);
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
            GUI.color = new Color(1f, 1f, 1f, alpha * (float)System.Math.Min(1.0, openAmt * 1.2) * 0.65f);
            GUIUtility.RotateAroundPivot(tiltDeg + t * 14f, new Vector2(cx, cy));
            GUI.DrawTexture(new Rect(cx - sw2 * 0.5f, cy - sh2 * 0.5f, sw2, sh2), _eyeSmoke);
            GUI.matrix = oldMat;
        }

        // 2. Spinning fibrous violet nebula iris (55% parallax tracking)
        float irisW = rx * 1.95f;
        float irisH = ry * 2.05f * openAmt;
        float ix = cx + lx * 0.55f;
        float iy = cy + ly * 0.55f;
        GUI.color = new Color(1f, 1f, 1f, alpha * 0.92f);
        GUIUtility.RotateAroundPivot(tiltDeg + t * 22f, new Vector2(ix, iy));
        GUI.DrawTexture(new Rect(ix - irisW * 0.5f, iy - irisH * 0.5f, irisW, irisH), _eyeIris);
        GUI.matrix = oldMat;

        // 3. Black-hole golden-vein pupil(s) (100% tracking lock on player)
        float pulse = 1f + 0.05f * (float)System.Math.Sin(t * 3.8);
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
            float ps2 = ry * 1.05f * (1f + 0.05f * (float)System.Math.Cos(t * 4.2));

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

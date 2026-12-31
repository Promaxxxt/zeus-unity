using System;
using System.Collections.Generic;
using UnityEngine;

// Mini-Game May Gap Thu Arcade HD 60 FPS (cmd = 122, sub = 20 / 21):
// - Nen tu kinh Arcade HD + vien qua Gachapon tron 3D + cang thep xoay chong rang cua
// - Am thanh Arcade tong hop truc tiep bang Unity AudioClip (khong can file wav ngoai)
// - Vat ly thuc: quan tinh xe cau + con lac day cap manh + canh chuan tam (lech tam de truot / tha cho trong 100% xit!)
namespace Game2
{
public class ZeusClawMachineScr : mScreen
{
    private static ZeusClawMachineScr _instance;
    public static ZeusClawMachineScr gI()
    {
        if (_instance == null) _instance = new ZeusClawMachineScr();
        return _instance;
    }

    public class ClawReward
    {
        public int itemId;
        public int iconId;
        public int qty;
        public sbyte grade; // 0=Xit, 1=Phu, 2=Hiem, 3=Than Thu / Tran Phai
        public string name;
    }

    private class PrizeCapsule
    {
        public float x, y, vx, vy;
        public float homeY;
        public int iconId;
        public int shellHex;
        public bool grabbed;
    }

    private class Spark
    {
        public float x, y, vx, vy, size, life, maxLife;
        public int colorHex;
    }

    // Machine & Server state
    private static int _mode = 0; // 0 = Pet Machine, 1 = Toy Machine
    private static int _coinPet = 0;
    private static int _coinToy = 0;
    private static int _pityPet = 0;
    private static int _pityToy = 0;
    private const int PITY_MAX = 12;

    // Claw state machine
    // 0=IDLE, 1=WAIT_SRV, 2=DROPPING, 3=CLAMPING, 4=LIFTING, 5=CARRY_CHUTE, 6=RELEASE, 7=SHOW_MODAL, 8=AUTO_AIM
    private static int _state = 0;
    private static float _stateTimer = 0f;
    private static bool _isX10Mode = false;
    private static int _missStyle = 0; // 0 = mid-air slip, 1 = whiff at bottom
    private static int _lastAimQuality = 2; // 0=empty, 1=edge, 2=center
    private static float _slipTargetRope = 58f;
    private static bool _slippedNow = false;

    // Real Claw Physics (in cabinet local coords: x in [0..CAB_W], y in [0..CAB_H])
    private static float _trolleyX = 210f;
    private static float _trolleyVx = 0f;
    private static float _targetAimX = -1f;
    private static float _preDropTargetX = 210f;
    private static int _holdDir = 0;
    private static float _ropeLen = 22f;
    private static float _dropTargetRope = 104f;
    private static float _swingAngle = 0f;
    private static float _swingVel = 0f;
    private static float _prongOpen = 0.25f;
    private static float _lastTime = -1f;
    private static float _motorTickCooldown = 0f;

    // Active grabbed / falling capsule & floating status text
    private static PrizeCapsule _grabbedCap = null;
    private static PrizeCapsule _fallingCap = null;
    private static string _floatText = "";
    private static float _floatTimer = 0f;
    private static float _floatX = 210f;
    private static float _floatY = 76f;
    private static int _floatColorType = 0;

    private static readonly List<PrizeCapsule> _capsules = new List<PrizeCapsule>();
    private class ClawHistoryEntry
    {
        public string name;
        public int qty;
        public sbyte grade;
        public int mode;
    }

    private static readonly List<ClawReward> _lastRewards = new List<ClawReward>();
    private static readonly List<ClawHistoryEntry> _history = new List<ClawHistoryEntry>();
    private static bool _historyCommitted = true;
    private static readonly List<Spark> _sparks = new List<Spark>();
    private static Texture2D _roundBtnTex = null;
    private static Texture2D _glossTex = null;
    private static readonly Dictionary<int, Texture2D> _iconCache = new Dictionary<int, Texture2D>();

    // Procedural & Resource Textures
    private static Texture2D _bgTex = null;
    private static bool _bgTriedLoad = false;
    private static Texture2D _sparkTex = null;
    private static Texture2D _orbShellTex = null;
    private static Texture2D _orbGlassTex = null;
    private static Texture2D _metalTex = null;
    private static Texture2D _jointTex = null;
    private static System.Random _rng = new System.Random();

    // Synthesized Arcade Audio
    private static bool _sfxEnabled = true;
    private static AudioSource _audioSrc = null;
    private static AudioClip _clipCoin = null;
    private static AudioClip _clipTick = null;
    private static AudioClip _clipDrop = null;
    private static AudioClip _clipClamp = null;
    private static AudioClip _clipMiss = null;
    private static AudioClip _clipWin = null;
    private static AudioClip _clipJackpot = null;

    // Layout constants aligned to HD claw_cabinet_bg.png (chute on left, velvet stage on right)
    private const int PW = 460;
    private const int PH = 248;
    private const int CAB_W = 304;
    private const int CAB_H = 166;
    private const float RAIL_Y = 16f;
    private const float FLOOR_Y = 144f;
    private const float CHUTE_X = 66f;
    private const float MIN_AIM_X = 148f;
    private const float MAX_AIM_X = 282f;

    // =========================================================================
    // PROCEDURAL ARCADE AUDIO ENGINE (100% self-contained, works on Android/PC)
    // =========================================================================
    private static void EnsureAudio()
    {
        if (!_sfxEnabled) return;
        try
        {
            if (_audioSrc == null)
            {
                GameObject go = new GameObject("ZeusClawSfxPlayer");
                UnityEngine.Object.DontDestroyOnLoad(go);
                _audioSrc = go.AddComponent<AudioSource>();
                _audioSrc.playOnAwake = false;
                _audioSrc.spatialBlend = 0f;
            }
            if (_clipCoin == null) _clipCoin = BuildToneSeq(new float[] { 1318f, 1760f }, new float[] { 0.065f, 0.14f }, 0.28f, false);
            if (_clipTick == null) _clipTick = BuildToneSeq(new float[] { 210f }, new float[] { 0.025f }, 0.14f, true);
            if (_clipDrop == null) _clipDrop = BuildSweep(520f, 230f, 0.32f, 0.20f);
            if (_clipClamp == null) _clipClamp = BuildToneSeq(new float[] { 150f, 920f }, new float[] { 0.04f, 0.055f }, 0.28f, true);
            if (_clipMiss == null) _clipMiss = BuildSweep(640f, 185f, 0.42f, 0.26f);
            if (_clipWin == null) _clipWin = BuildToneSeq(new float[] { 523.25f, 659.25f, 783.99f, 1046.5f }, new float[] { 0.07f, 0.07f, 0.07f, 0.20f }, 0.28f, false);
            if (_clipJackpot == null) _clipJackpot = BuildToneSeq(new float[] { 523.25f, 659.25f, 783.99f, 987.77f, 1046.5f, 1318.5f, 1567.98f }, new float[] { 0.06f, 0.06f, 0.06f, 0.06f, 0.07f, 0.08f, 0.28f }, 0.32f, false);
        }
        catch { }
    }

    private static AudioClip BuildToneSeq(float[] freqs, float[] durs, float vol, bool square)
    {
        int sr = 22050;
        float total = 0f;
        for (int i = 0; i < durs.Length; i++) total += durs[i];
        int len = (int)(sr * total);
        if (len < 64) len = 64;
        float[] data = new float[len];
        int pos = 0;
        for (int n = 0; n < freqs.Length; n++)
        {
            int seg = (int)(sr * durs[n]);
            float f = freqs[n];
            for (int i = 0; i < seg && pos < len; i++, pos++)
            {
                float t = i / (float)sr;
                float env = 1f - (i / (float)seg);
                if (i < 60) env *= (i / 60f);
                float s = (float)System.Math.Sin(2.0 * System.Math.PI * f * t);
                if (square) s = (s >= 0f ? 0.7f : -0.7f) * 0.6f + s * 0.4f;
                data[pos] = s * env * vol;
            }
        }
        AudioClip c = AudioClip.Create("claw_sfx", len, 1, sr, false);
        c.SetData(data, 0);
        return c;
    }

    private static AudioClip BuildSweep(float fStart, float fEnd, float dur, float vol)
    {
        int sr = 22050;
        int len = (int)(sr * dur);
        float[] data = new float[len];
        double phase = 0.0;
        for (int i = 0; i < len; i++)
        {
            float p = i / (float)len;
            float f = fStart + (fEnd - fStart) * p;
            phase += 2.0 * System.Math.PI * f / sr;
            float env = (1f - p * 0.85f);
            if (i < 80) env *= (i / 80f);
            data[i] = (float)System.Math.Sin(phase) * env * vol;
        }
        AudioClip c = AudioClip.Create("claw_sweep", len, 1, sr, false);
        c.SetData(data, 0);
        return c;
    }

    private static void PlaySfx(AudioClip clip, float pitch)
    {
        if (!_sfxEnabled) return;
        EnsureAudio();
        if (_audioSrc == null || clip == null) return;
        try
        {
            _audioSrc.pitch = pitch;
            _audioSrc.PlayOneShot(clip);
        }
        catch { }
    }

    // =========================================================================
    // NETWORK HANDLERS
    // =========================================================================
    public static void OnOpenMsg(Message msg)
    {
        try
        {
            _coinPet = msg.reader().readInt();
            _coinToy = msg.reader().readInt();
            _pityPet = msg.reader().readByte();
            _pityToy = msg.reader().readByte();
            if (_state != 0 && _state != 7)
            {
                _state = 0;
                _grabbedCap = null;
                _fallingCap = null;
            }
            if (_trolleyX < MIN_AIM_X) _trolleyX = 210f;
            if (_capsules.Count == 0) PopulateCapsules();
            gI().switchToMe();
        }
        catch { }
    }

    public static void OnRollResult(Message msg)
    {
        try
        {
            int rMode = msg.reader().readByte();
            _mode = (rMode == 1) ? 1 : 0;
            _coinPet = msg.reader().readInt();
            _coinToy = msg.reader().readInt();
            _pityPet = msg.reader().readByte();
            _pityToy = msg.reader().readByte();
            int cnt = msg.reader().readByte();
            _lastRewards.Clear();
            for (int i = 0; i < cnt; i++)
            {
                ClawReward r = new ClawReward();
                r.itemId = msg.reader().readInt();
                r.iconId = msg.reader().readInt();
                r.qty = msg.reader().readInt();
                r.grade = msg.reader().readByte();
                r.name = msg.reader().readUTF();
                _lastRewards.Add(r);
            }

            if (_lastRewards.Count == 0)
            {
                _state = 0;
                return;
            }

            _isX10Mode = (_lastRewards.Count > 1);
            _historyCommitted = false;
            _slippedNow = false;
            _grabbedCap = null;
            _fallingCap = null;
            _stateTimer = 0f;

            if (_isX10Mode)
            {
                _dropTargetRope = 98f;
            }
            else
            {
                // If aim was completely off-target (aimQuality == 0), always whiff at bottom!
                _missStyle = (_lastAimQuality == 0) ? 1 : ((_rng.Next(0, 100) < 68) ? 0 : 1);
                _slipTargetRope = 42f + (float)(_rng.NextDouble() * 34.0);
                _dropTargetRope = 104f;
            }

            // Never drop into the prize chute: auto-glide into prize stage first if parked over chute
            if (_trolleyX < MIN_AIM_X)
            {
                _preDropTargetX = 162f + (float)(_rng.NextDouble() * 110.0);
                _state = 8; // AUTO_AIM
            }
            else
            {
                _state = 2; // DROPPING
                PlaySfx(_clipDrop, _isX10Mode ? 1.3f : 1.0f);
            }
        }
        catch
        {
            _state = 0;
        }
    }

    private static int ComputeAimQuality(out float distOut)
    {
        // Predict exact horizontal claw tip position factoring in current pendulum swing!
        float tipX = _trolleyX + (float)System.Math.Sin(_swingAngle) * 84f;
        PrizeCapsule near = FindNearestCapsule(tipX);
        if (near == null)
        {
            distOut = 999f;
            return 0;
        }
        distOut = (float)System.Math.Abs(near.x - tipX);
        if (distOut <= 11f) return 2; // Dead-center lock!
        if (distOut <= 21f) return 1; // Edge grab (high slip chance)
        return 0;                     // Empty gap (100% miss!)
    }

    private static void SendRoll(int times)
    {
        if (_state != 0 && _state != 7) return;
        int curCoins = (_mode == 0) ? _coinPet : _coinToy;
        if (curCoins < times)
        {
            ShowFloat(_mode == 0 ? "Thiếu Xu Gắp Pet!" : "Thiếu Xu Gắp Đồ Chơi!", 210f, 74f, 2);
            PlaySfx(_clipMiss, 1.25f);
            return;
        }

        float dist;
        int aimQ = (times >= 10 || _trolleyX < MIN_AIM_X) ? 2 : ComputeAimQuality(out dist);
        _lastAimQuality = aimQ;

        _state = 1; // WAIT_SERVER
        _stateTimer = 0f;
        _holdDir = 0;
        _targetAimX = -1f;
        PlaySfx(_clipCoin, 1.0f);
        try
        {
            Message m = new Message((sbyte)122);
            m.writer().writeByte((sbyte)21);
            m.writer().writeByte((sbyte)_mode);
            m.writer().writeByte((sbyte)times);
            m.writer().writeByte((sbyte)aimQ);
            Session_ME.gI().sendMessage(m);
            m.cleanup();
        }
        catch
        {
            _state = 0;
        }
    }

    private static void PopulateCapsules()
    {
        _capsules.Clear();
        int[] petIcons = new int[] { 26000, 26001, 26002, 26003, 26062, 26066, 26068, 26072, 26010, 26009 };
        int[] toyIcons = new int[] { 26011, 26018, 26025, 26033, 26040, 26048, 26055, 26060, 26010, 26009 };
        int[] shells = new int[] { 0xE55039, 0xF5C542, 0x2ECC71, 0x9B59B6, 0x3498DB, 0xE67E22 };
        int[] src = (_mode == 0) ? petIcons : toyIcons;

        // 7 capsules arranged naturally on the luxury velvet stage (x = 156..278) with subtle real gaps!
        float[] xs = new float[] { 158f, 186f, 214f, 244f, 274f, 174f, 258f };
        float[] ys = new float[] { FLOOR_Y - 11f, FLOOR_Y - 11f, FLOOR_Y - 11f, FLOOR_Y - 11f, FLOOR_Y - 11f, FLOOR_Y - 29f, FLOOR_Y - 29f };
        for (int i = 0; i < xs.Length; i++)
        {
            PrizeCapsule c = new PrizeCapsule();
            c.x = xs[i];
            c.homeY = ys[i];
            c.y = c.homeY;
            c.vx = 0f;
            c.vy = 0f;
            c.iconId = src[i % src.Length];
            c.shellHex = shells[i % shells.Length];
            c.grabbed = false;
            _capsules.Add(c);
        }
    }

    // =========================================================================
    // PROCEDURAL HD TEXTURES (Round 3D Gachapon Orbs + Metallic Claw + Sparks)
    // =========================================================================
    private static Texture2D GetBgTex()
    {
        if (!_bgTriedLoad)
        {
            _bgTriedLoad = true;
            _bgTex = Resources.Load<Texture2D>("ZeusClawMachine/claw_cabinet_bg");
        }
        return _bgTex;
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
        if (tex != null) _iconCache[iconId] = tex;
        return tex;
    }

    private static Texture2D GetSparkTex()
    {
        if (_sparkTex != null) return _sparkTex;
        int sz = 20;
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

    private static void EnsureOrbTextures()
    {
        if (_orbShellTex != null && _orbGlassTex != null) return;
        int sz = 64;
        Texture2D shell = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
        Texture2D glass = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
        float c = (sz - 1) * 0.5f;
        float rMax = c - 1.5f;

        for (int y = 0; y < sz; y++)
        {
            for (int x = 0; x < sz; x++)
            {
                // Note: Texture2D y=0 is bottom in Unity, GUI.DrawTexture flips y so y=sz-1 is top
                float dx = (x - c) / rMax;
                float dy = (y - c) / rMax;
                float d = (float)System.Math.Sqrt(dx * dx + dy * dy);

                if (d > 1.03f)
                {
                    shell.SetPixel(x, y, Color.clear);
                    glass.SetPixel(x, y, Color.clear);
                    continue;
                }
                float aa = (d <= 0.94f) ? 1f : (float)System.Math.Max(0.0, (1.03 - d) / 0.09);

                // Colored lower gachapon shell + dark tinted interior + crisp rim
                float rim = (d > 0.84f) ? 1f : 0f;
                float shade = 0.45f + 0.55f * (float)System.Math.Max(0.0, 1.0 - d * 0.65);
                if (dy < -0.05f)
                {
                    // Bottom colored hemisphere
                    shell.SetPixel(x, y, new Color(shade, shade, shade, 0.86f * aa));
                }
                else
                {
                    // Upper translucent chamber with tinted rim
                    float aTop = (rim > 0.5f) ? 0.92f : 0.24f;
                    shell.SetPixel(x, y, new Color(shade, shade, shade, aTop * aa));
                }

                // Specular glass reflection dome drawn OVER the item icon
                float sx = (dx + 0.30f) / 0.38f;
                float sy = (dy - 0.38f) / 0.22f;
                float sd = (float)System.Math.Sqrt(sx * sx + sy * sy);
                float spec = (sd < 1f) ? (1f - sd) * (1f - sd) * 0.72f : 0f;
                float rimLight = (d > 0.86f && dy > 0f) ? 0.38f : 0f;
                float seam = (System.Math.Abs(dy + 0.05f) < 0.045f && d < 0.95f) ? 0.25f : 0f;
                float ga = (float)System.Math.Min(1.0, (spec + rimLight + seam) * aa);
                glass.SetPixel(x, y, new Color(1f, 1f, 1f, ga));
            }
        }
        shell.wrapMode = TextureWrapMode.Clamp;
        glass.wrapMode = TextureWrapMode.Clamp;
        shell.Apply();
        glass.Apply();
        _orbShellTex = shell;
        _orbGlassTex = glass;
    }

    private static void EnsureMetalTextures()
    {
        if (_metalTex != null && _jointTex != null) return;
        Texture2D m = new Texture2D(1, 8, TextureFormat.RGBA32, false);
        float[] grad = new float[] { 0.45f, 0.72f, 0.95f, 1.0f, 0.88f, 0.65f, 0.48f, 0.32f };
        for (int y = 0; y < 8; y++) m.SetPixel(0, y, new Color(grad[y], grad[y], grad[y], 1f));
        m.wrapMode = TextureWrapMode.Clamp;
        m.Apply();
        _metalTex = m;

        int sz = 16;
        Texture2D j = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
        float c = (sz - 1) * 0.5f;
        for (int y = 0; y < sz; y++)
        {
            for (int x = 0; x < sz; x++)
            {
                float dx = (x - c) / c;
                float dy = (y - c) / c;
                float d = (float)System.Math.Sqrt(dx * dx + dy * dy);
                float a = (d > 1f) ? 0f : (d > 0.82f ? (1f - d) / 0.18f : 1f);
                float hi = (float)System.Math.Max(0.35, 1.0 - System.Math.Sqrt((dx + 0.25f) * (dx + 0.25f) + (dy - 0.25f) * (dy - 0.25f)) * 0.7);
                j.SetPixel(x, y, new Color(hi, hi, hi, a));
            }
        }
        j.wrapMode = TextureWrapMode.Clamp;
        j.Apply();
        _jointTex = j;
    }

    private static void DrawSmoothBar(float x1, float y1, float x2, float y2, float thickness, Color col)
    {
        if (UnityEngine.Event.current == null || UnityEngine.Event.current.type != UnityEngine.EventType.Repaint) return;
        EnsureMetalTextures();
        int z = mGraphics.zoomLevel < 1 ? 1 : mGraphics.zoomLevel;
        float dx = x2 - x1;
        float dy = y2 - y1;
        float len = (float)System.Math.Sqrt(dx * dx + dy * dy);
        if (len < 0.5f) return;
        float deg = (float)(System.Math.Atan2(dy, dx) * 180.0 / System.Math.PI);

        Matrix4x4 prevM = GUI.matrix;
        Color prevC = GUI.color;
        GUIUtility.RotateAroundPivot(deg, new Vector2(x1 * z, y1 * z));
        GUI.color = col;
        GUI.DrawTexture(new Rect(x1 * z, (y1 - thickness * 0.5f) * z, len * z, thickness * z), _metalTex);
        GUI.matrix = prevM;
        GUI.color = prevC;
    }

    private static void DrawJoint(float cx, float cy, float radius, Color col)
    {
        if (UnityEngine.Event.current == null || UnityEngine.Event.current.type != UnityEngine.EventType.Repaint) return;
        EnsureMetalTextures();
        int z = mGraphics.zoomLevel < 1 ? 1 : mGraphics.zoomLevel;
        Color prevC = GUI.color;
        GUI.color = col;
        GUI.DrawTexture(new Rect((cx - radius) * z, (cy - radius) * z, radius * 2f * z, radius * 2f * z), _jointTex);
        GUI.color = prevC;
    }

    private static Color HexToColor(int hex, float alpha)
    {
        return new Color(((hex >> 16) & 0xFF) / 255f, ((hex >> 8) & 0xFF) / 255f, (hex & 0xFF) / 255f, alpha);
    }

    private static void SpawnBurst(float x, float y, int colorHex, int count)
    {
        for (int i = 0; i < count; i++)
        {
            double ang = _rng.NextDouble() * System.Math.PI * 2.0;
            float spd = 30f + (float)(_rng.NextDouble() * 88.0);
            Spark s = new Spark();
            s.x = x;
            s.y = y;
            s.vx = (float)System.Math.Cos(ang) * spd;
            s.vy = (float)System.Math.Sin(ang) * spd - 26f;
            s.size = 4f + (float)(_rng.NextDouble() * 6.0);
            s.maxLife = 0.45f + (float)(_rng.NextDouble() * 0.4f);
            s.life = s.maxLife;
            s.colorHex = colorHex;
            _sparks.Add(s);
        }
    }

    private static void ShowFloat(string txt, float x, float y, int colorType)
    {
        _floatText = txt;
        _floatX = x;
        _floatY = y;
        _floatColorType = colorType;
        _floatTimer = 1.45f;
    }

    private static PrizeCapsule FindNearestCapsule(float tipX)
    {
        PrizeCapsule best = null;
        float bestDist = 99999f;
        for (int i = 0; i < _capsules.Count; i++)
        {
            PrizeCapsule c = _capsules[i];
            if (c.grabbed) continue;
            float d = (float)System.Math.Abs(c.x - tipX);
            if (d < bestDist)
            {
                bestDist = d;
                best = c;
            }
        }
        return best;
    }

    // =========================================================================
    // 60 FPS REAL PHYSICS ENGINE
    // =========================================================================
    private static void StepPhysics(float dt)
    {
        if (_motorTickCooldown > 0f) _motorTickCooldown -= dt;

        if (_floatTimer > 0f)
        {
            _floatTimer -= dt;
            _floatY -= 18f * dt;
        }

        for (int i = _sparks.Count - 1; i >= 0; i--)
        {
            Spark s = _sparks[i];
            s.life -= dt;
            if (s.life <= 0f) { _sparks.RemoveAt(i); continue; }
            s.x += s.vx * dt;
            s.y += s.vy * dt;
            s.vy += 120f * dt;
        }

        for (int i = 0; i < _capsules.Count; i++)
        {
            PrizeCapsule c = _capsules[i];
            if (c.grabbed) continue;
            if (System.Math.Abs(c.vx) > 0.5f || System.Math.Abs(c.vy) > 0.5f || c.y < c.homeY - 0.5f)
            {
                c.vy += 560f * dt;
                c.x += c.vx * dt;
                c.y += c.vy * dt;
                if (c.x < MIN_AIM_X - 4f) { c.x = MIN_AIM_X - 4f; c.vx = -c.vx * 0.5f; }
                if (c.x > CAB_W - 18f) { c.x = CAB_W - 18f; c.vx = -c.vx * 0.5f; }
                if (c.y >= c.homeY)
                {
                    c.y = c.homeY;
                    if (c.vy > 45f) c.vy = -c.vy * 0.38f;
                    else c.vy = 0f;
                    c.vx *= 0.72f;
                }
            }
        }

        if (_fallingCap != null)
        {
            _fallingCap.vy += 620f * dt;
            _fallingCap.x += _fallingCap.vx * dt;
            _fallingCap.y += _fallingCap.vy * dt;
            if (_fallingCap.x < MIN_AIM_X - 6f) { _fallingCap.x = MIN_AIM_X - 6f; _fallingCap.vx = -_fallingCap.vx * 0.5f; }
            if (_fallingCap.x > CAB_W - 18f) { _fallingCap.x = CAB_W - 18f; _fallingCap.vx = -_fallingCap.vx * 0.5f; }
            if (_fallingCap.y >= FLOOR_Y - 12f)
            {
                _fallingCap.y = FLOOR_Y - 12f;
                if (_fallingCap.vy > 55f)
                {
                    _fallingCap.vy = -_fallingCap.vy * 0.44f;
                    _fallingCap.vx *= 0.75f;
                    PlaySfx(_clipTick, 1.6f);
                }
                else
                {
                    _fallingCap.vy = 0f;
                    _fallingCap.vx *= 0.6f;
                }
            }
        }

        float trolleyAx = 0f;
        if (_state == 0)
        {
            float maxSpd = 136f;
            float accel = 520f;
            if (_holdDir != 0)
            {
                _targetAimX = -1f;
                trolleyAx = _holdDir * accel;
                _trolleyVx += trolleyAx * dt;
                if (_trolleyVx > maxSpd) { _trolleyVx = maxSpd; trolleyAx = 0f; }
                if (_trolleyVx < -maxSpd) { _trolleyVx = -maxSpd; trolleyAx = 0f; }
            }
            else if (_targetAimX >= 0f)
            {
                float diff = _targetAimX - _trolleyX;
                if (System.Math.Abs(diff) < 3f)
                {
                    _targetAimX = -1f;
                    trolleyAx = -_trolleyVx * 9f;
                    _trolleyVx *= (float)System.Math.Max(0.0, 1.0 - 9.0 * dt);
                }
                else
                {
                    float desired = (diff > 0f ? 1f : -1f) * (float)System.Math.Min(maxSpd, System.Math.Abs(diff) * 4.5f);
                    trolleyAx = (desired - _trolleyVx) * 9.5f;
                    _trolleyVx += trolleyAx * dt;
                }
            }
            else
            {
                float prevVx = _trolleyVx;
                _trolleyVx *= (float)System.Math.Max(0.0, 1.0 - 7.5 * dt);
                if (System.Math.Abs(_trolleyVx) < 1f) _trolleyVx = 0f;
                trolleyAx = (_trolleyVx - prevVx) / (float)System.Math.Max(0.001, dt);
            }

            if (System.Math.Abs(_trolleyVx) > 25f && _motorTickCooldown <= 0f)
            {
                PlaySfx(_clipTick, 0.92f + (float)(_rng.NextDouble() * 0.16));
                _motorTickCooldown = 0.085f;
            }

            float nextX = _trolleyX + _trolleyVx * dt;
            if (nextX < MIN_AIM_X)
            {
                nextX = MIN_AIM_X;
                trolleyAx = -_trolleyVx * 11f;
                _trolleyVx = 0f;
            }
            else if (nextX > MAX_AIM_X)
            {
                nextX = MAX_AIM_X;
                trolleyAx = -_trolleyVx * 11f;
                _trolleyVx = 0f;
            }
            _trolleyX = nextX;
            _ropeLen += (22f - _ropeLen) * (float)System.Math.Min(1.0, dt * 8.0);
            _prongOpen += (0.25f - _prongOpen) * (float)System.Math.Min(1.0, dt * 8.0);
        }
        else if (_state == 1)
        {
            _stateTimer += dt;
            _trolleyVx *= (float)System.Math.Max(0.0, 1.0 - 9.0 * dt);
            if (_stateTimer > 4.0f) _state = 0;
        }
        else if (_state == 2)
        {
            float prevVx = _trolleyVx;
            _trolleyVx *= (float)System.Math.Max(0.0, 1.0 - 10.0 * dt);
            trolleyAx = (_trolleyVx - prevVx) / (float)System.Math.Max(0.001, dt);
            _prongOpen = (float)System.Math.Min(1.0, _prongOpen + dt * 3.8);
            float dropSpd = _isX10Mode ? 245f : 138f;
            _ropeLen += dropSpd * dt;
            if (_ropeLen >= _dropTargetRope)
            {
                _ropeLen = _dropTargetRope;
                _state = 3; // CLAMPING
                _stateTimer = 0f;
                PlaySfx(_clipClamp, 1.0f);

                if (_isX10Mode)
                {
                    SpawnBurst(_trolleyX, RAIL_Y + _ropeLen, 0xF5C542, 24);
                }
                else if (_lastRewards.Count > 0)
                {
                    ClawReward r0 = _lastRewards[0];
                    float tipX = _trolleyX + (float)System.Math.Sin(_swingAngle) * _ropeLen;
                    PrizeCapsule near = FindNearestCapsule(tipX);
                    if (r0.grade == 0 && _missStyle == 1)
                    {
                        if (near != null && System.Math.Abs(near.x - tipX) < 32f)
                        {
                            near.vx = (near.x >= tipX ? 1f : -1f) * 70f;
                            near.vy = -90f;
                        }
                        ShowFloat(_lastAimQuality == 0 ? "LỆCH TÂM! XỊT!" : "GẮP XỊT!", tipX, RAIL_Y + _ropeLen - 16f, 2);
                        PlaySfx(_clipMiss, 1.0f);
                    }
                    else
                    {
                        _grabbedCap = new PrizeCapsule();
                        _grabbedCap.x = tipX;
                        _grabbedCap.y = RAIL_Y + _ropeLen + 11f;
                        _grabbedCap.iconId = (r0.iconId > 0) ? r0.iconId : (near != null ? near.iconId : 26000);
                        _grabbedCap.shellHex = (r0.grade == 3) ? 0xE55039 : (r0.grade == 2 ? 0xF5C542 : 0x2ECC71);
                        _grabbedCap.grabbed = true;
                    }
                }
            }
        }
        else if (_state == 3)
        {
            _stateTimer += dt;
            _prongOpen = (float)System.Math.Max(0.08, _prongOpen - dt * 4.6);
            if (_stateTimer >= (_isX10Mode ? 0.14f : 0.30f))
            {
                _state = 4; // LIFTING
                _stateTimer = 0f;
            }
        }
        else if (_state == 4)
        {
            float liftSpd = _isX10Mode ? 265f : 92f;
            _ropeLen -= liftSpd * dt;

            if (!_isX10Mode && _lastRewards.Count > 0 && _lastRewards[0].grade == 0 && _missStyle == 0 && !_slippedNow)
            {
                // Tense wobble while lifting before slipping out of the prongs!
                _swingVel += (float)(_rng.NextDouble() * 2.0 - 1.0) * 5.2f * dt;
                if (_ropeLen <= _slipTargetRope)
                {
                    _slippedNow = true;
                    _prongOpen = 0.62f;
                    if (_grabbedCap != null)
                    {
                        _fallingCap = _grabbedCap;
                        _fallingCap.grabbed = false;
                        _fallingCap.vx = (float)(_rng.NextDouble() * 68.0 - 34.0);
                        _fallingCap.vy = 24f;
                        _grabbedCap = null;
                    }
                    ShowFloat("TUỘT TAY RỒI!", _trolleyX, RAIL_Y + _ropeLen, 2);
                    PlaySfx(_clipMiss, 0.95f);
                }
            }

            if (_ropeLen <= 22f)
            {
                _ropeLen = 22f;
                if (_isX10Mode)
                {
                    bool hasJackpot = false;
                    for (int k = 0; k < _lastRewards.Count; k++) if (_lastRewards[k].grade >= 3) hasJackpot = true;
                    PlaySfx(hasJackpot ? _clipJackpot : _clipWin, 1.0f);
                    CommitHistoryIfNeeded(); _state = 7;
                    _stateTimer = 0f;
                }
                else if (_grabbedCap == null)
                {
                    CommitHistoryIfNeeded(); _state = 7;
                    _stateTimer = 0f;
                }
                else
                {
                    _state = 5; // CARRY_CHUTE
                    _stateTimer = 0f;
                }
            }
        }
        else if (_state == 5)
        {
            float diff = CHUTE_X - _trolleyX;
            if (System.Math.Abs(diff) < 3f)
            {
                _trolleyX = CHUTE_X;
                trolleyAx = -_trolleyVx * 9f;
                _trolleyVx = 0f;
                _state = 6; // RELEASE into metallic chute!
                _stateTimer = 0f;
            }
            else
            {
                float desired = (diff > 0f ? 1f : -1f) * (float)System.Math.Min(122f, System.Math.Abs(diff) * 4.5f);
                trolleyAx = (desired - _trolleyVx) * 8f;
                _trolleyVx += trolleyAx * dt;
                _trolleyX += _trolleyVx * dt;
            }
        }
        else if (_state == 6)
        {
            _stateTimer += dt;
            _prongOpen = (float)System.Math.Min(1.0, _prongOpen + dt * 5.0);
            if (_grabbedCap != null)
            {
                _grabbedCap.vy += 540f * dt;
                _grabbedCap.y += _grabbedCap.vy * dt;
                if (_grabbedCap.y >= FLOOR_Y - 6f)
                {
                    bool isJp = (_lastRewards.Count > 0 && _lastRewards[0].grade == 3);
                    SpawnBurst(CHUTE_X, FLOOR_Y - 12f, isJp ? 0xF5C542 : 0x28C76F, isJp ? 32 : 22);
                    PlaySfx(isJp ? _clipJackpot : _clipWin, 1.0f);
                    _grabbedCap = null;
                    CommitHistoryIfNeeded(); _state = 7;
                    _stateTimer = 0f;
                }
            }
            else if (_stateTimer > 0.35f)
            {
                CommitHistoryIfNeeded(); _state = 7;
                _stateTimer = 0f;
            }
        }
        else if (_state == 8)
        {
            float diff = _preDropTargetX - _trolleyX;
            if (System.Math.Abs(diff) < 3f)
            {
                _trolleyX = _preDropTargetX;
                trolleyAx = -_trolleyVx * 9f;
                _trolleyVx = 0f;
                _state = 2;
                _stateTimer = 0f;
                PlaySfx(_clipDrop, _isX10Mode ? 1.3f : 1.0f);
            }
            else
            {
                float desired = (diff > 0f ? 1f : -1f) * (float)System.Math.Min(175f, System.Math.Abs(diff) * 5.2f);
                trolleyAx = (desired - _trolleyVx) * 9f;
                _trolleyVx += trolleyAx * dt;
                _trolleyX += _trolleyVx * dt;
            }
        }

        // Livelier real coupled pendulum equation (inertia + gravity + damping)
        float effL = (float)System.Math.Max(22.0, (double)_ropeLen);
        float grav = 310f;
        float pendAcc = -(trolleyAx / effL) * 0.82f * (float)System.Math.Cos(_swingAngle)
                        - (grav / effL) * (float)System.Math.Sin(_swingAngle)
                        - 1.65f * _swingVel;
        _swingVel += pendAcc * dt;
        _swingAngle += _swingVel * dt;
        if (_swingAngle > 0.48f) { _swingAngle = 0.48f; _swingVel *= -0.35f; }
        if (_swingAngle < -0.48f) { _swingAngle = -0.48f; _swingVel *= -0.35f; }

        if (_grabbedCap != null && _state != 6)
        {
            _grabbedCap.x = _trolleyX + (float)System.Math.Sin(_swingAngle) * (_ropeLen + 11f);
            _grabbedCap.y = RAIL_Y + (float)System.Math.Cos(_swingAngle) * (_ropeLen + 11f);
        }
    }

    // =========================================================================
    // UI RENDERING
    // =========================================================================
    private static void CommitHistoryIfNeeded()
    {
        if (_historyCommitted || _lastRewards.Count == 0) return;
        _historyCommitted = true;
        for (int i = 0; i < _lastRewards.Count; i++)
        {
            ClawReward r = _lastRewards[i];
            ClawHistoryEntry he = new ClawHistoryEntry();
            he.name = string.IsNullOrEmpty(r.name) ? (r.grade == 0 ? "Gắp xịt" : "Quà") : r.name;
            he.qty = r.qty;
            he.grade = r.grade;
            he.mode = _mode;
            _history.Insert(0, he);
            if (_history.Count > 30) _history.RemoveAt(_history.Count - 1);
        }
    }

    private static void EnsureUiTextures()
    {
        if (_roundBtnTex == null)
        {
            int sz = 32;
            float rad = 7.5f;
            _roundBtnTex = new Texture2D(sz, sz, TextureFormat.ARGB32, false);
            _roundBtnTex.filterMode = FilterMode.Bilinear;
            _roundBtnTex.wrapMode = TextureWrapMode.Clamp;
            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    float dx = 0f, dy = 0f;
                    if (x < rad) dx = rad - x;
                    else if (x > sz - 1 - rad) dx = x - (sz - 1 - rad);
                    if (y < rad) dy = rad - y;
                    else if (y > sz - 1 - rad) dy = y - (sz - 1 - rad);
                    float dist = (float)System.Math.Sqrt(dx * dx + dy * dy);
                    float a = 1f;
                    if (dist > rad) a = 0f;
                    else if (dist > rad - 1.2f) a = (rad - dist) / 1.2f;
                    _roundBtnTex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            _roundBtnTex.Apply();
        }
        if (_glossTex == null)
        {
            _glossTex = new Texture2D(4, 16, TextureFormat.ARGB32, false);
            _glossTex.filterMode = FilterMode.Bilinear;
            _glossTex.wrapMode = TextureWrapMode.Clamp;
            for (int y = 0; y < 16; y++)
            {
                // y=15 is top in Unity Texture2D
                float t = y / 15f;
                float a = t * t * 0.28f;
                for (int x = 0; x < 4; x++)
                    _glossTex.SetPixel(x, y, new Color(1f, 0.98f, 0.92f, a));
            }
            _glossTex.Apply();
        }
    }

    private static void DrawWoodPanel(mGraphics g, int x, int y, int w, int h)
    {
        // Soft drop shadow
        g.setColor(0, 0.45f);
        g.fillRect(x + 3, y + 3, w, h);
        // Outer dark walnut border
        g.setColor(0x1D0F07);
        g.fillRect(x, y, w, h);
        // Main warm wood fill
        g.setColor(0x472A17);
        g.fillRect(x + 2, y + 2, w - 4, h - 4);
        // Top & left warm bevel highlight
        g.setColor(0x784C2B);
        g.fillRect(x + 2, y + 2, w - 4, 2);
        g.fillRect(x + 2, y + 2, 2, h - 4);
        // Bottom & right wood shadow
        g.setColor(0x2B170B);
        g.fillRect(x + 2, y + h - 4, w - 4, 2);
        g.fillRect(x + w - 4, y + 2, 2, h - 4);
        // Subtle antique-brass inner frame
        g.setColor(0xB58438);
        g.drawRect(x + 4, y + 4, w - 9, h - 9);
        // 4 corner brass rivets
        DrawRivet(g, x + 6, y + 6);
        DrawRivet(g, x + w - 10, y + 6);
        DrawRivet(g, x + 6, y + h - 10);
        DrawRivet(g, x + w - 10, y + h - 10);
    }

    private static void DrawRivet(mGraphics g, int x, int y)
    {
        g.setColor(0x241208);
        g.fillRect(x, y, 4, 4);
        g.setColor(0xD4A146);
        g.fillRect(x, y, 3, 3);
        g.setColor(0xFFF0B8);
        g.fillRect(x, y, 1, 1);
    }

    private static void DrawInsetBox(mGraphics g, int x, int y, int w, int h)
    {
        g.setColor(0x28170D);
        g.fillRect(x, y, w, h);
        // Inner recessed shadow (top & left)
        g.setColor(0x160B05);
        g.fillRect(x, y, w, 1);
        g.fillRect(x, y, 1, h);
        // Inner warm rim (bottom & right)
        g.setColor(0x694225);
        g.fillRect(x, y + h - 1, w, 1);
        g.fillRect(x + w - 1, y, 1, h);
    }

    private static void DrawGameBtn(mGraphics g, int x, int y, int w, int h, int faceHex, int lipHex, int borderHex, string label, bool pressed, bool boldYellow)
    {
        int z = mGraphics.zoomLevel < 1 ? 1 : mGraphics.zoomLevel;
        int pressOff = pressed ? 2 : 0;
        int lipH = 3;
        int faceH = h - lipH;
        if (faceH < 10) faceH = h;

        if (UnityEngine.Event.current != null && UnityEngine.Event.current.type == UnityEngine.EventType.Repaint)
        {
            EnsureUiTextures();
            Color prev = GUI.color;

            // Dark crisp outline
            GUI.color = HexToColor(borderHex, 1f);
            GUI.DrawTexture(new Rect((x - 1) * z, (y + pressOff - 1) * z, (w + 2) * z, (h - pressOff + 2) * z), _roundBtnTex);

            // 3D physical bottom extrusion lip
            if (!pressed)
            {
                GUI.color = HexToColor(lipHex, 1f);
                GUI.DrawTexture(new Rect(x * z, (y + lipH) * z, w * z, faceH * z), _roundBtnTex);
            }

            // Main tactile button face
            GUI.color = HexToColor(faceHex, 1f);
            GUI.DrawTexture(new Rect(x * z, (y + pressOff) * z, w * z, faceH * z), _roundBtnTex);

            // Subtle upper specular sheen
            GUI.color = Color.white;
            GUI.DrawTexture(new Rect((x + 2) * z, (y + pressOff + 1) * z, (w - 4) * z, (faceH * 0.45f) * z), _glossTex);

            GUI.color = prev;
        }
        else
        {
            g.setColor(lipHex);
            g.fillRect(x, y + lipH, w, faceH);
            g.setColor(faceHex);
            g.fillRect(x, y + pressOff, w, faceH);
            g.setColor(borderHex);
            g.drawRect(x, y + pressOff, w, faceH);
        }

        mFont f = boldYellow ? mFont.tahoma_7b_yellow : mFont.tahoma_7_white;
        f.drawString(g, label, x + w / 2, y + pressOff + (faceH - 11) / 2, mFont.CENTER);
    }

    private static void DrawFlatBtn(mGraphics g, int x, int y, int w, int h, int bgHex, int borderHex, string label, bool boldYellow)
    {
        g.setColor(bgHex);
        g.fillRect(x, y, w, h);
        // Top subtle highlight bevel
        g.setColor(0xFFFFFF);
        g.setColor(borderHex);
        g.drawRect(x, y, w, h);
        (boldYellow ? mFont.tahoma_7b_yellow : mFont.tahoma_7_white).drawString(g, label, x + w / 2, y + (h - 11) / 2, mFont.CENTER);
    }

    private static void DrawCapsule(mGraphics g, int cabX, int cabY, PrizeCapsule c, bool highlighted)
    {
        if (UnityEngine.Event.current == null || UnityEngine.Event.current.type != UnityEngine.EventType.Repaint) return;
        EnsureOrbTextures();
        int z = mGraphics.zoomLevel < 1 ? 1 : mGraphics.zoomLevel;
        float cx = cabX + c.x;
        float cy = cabY + c.y;
        float r = 13.5f;

        Color prev = GUI.color;
        // Soft ground shadow
        if (!c.grabbed)
        {
            GUI.color = new Color(0f, 0f, 0f, 0.45f);
            GUI.DrawTexture(new Rect((cx - r * 0.85f) * z, (cy + r * 0.55f) * z, r * 1.7f * z, 5f * z), _sparkTex != null ? _sparkTex : GetSparkTex());
        }
        // Highlight outer aura when claw aim is locked dead-center!
        if (highlighted)
        {
            GUI.color = new Color(1f, 0.86f, 0.28f, 0.58f);
            GUI.DrawTexture(new Rect((cx - r - 4f) * z, (cy - r - 4f) * z, (r + 4f) * 2f * z, (r + 4f) * 2f * z), GetSparkTex());
        }
        // 3D Round Gachapon Shell
        GUI.color = HexToColor(c.shellHex, 1f);
        GUI.DrawTexture(new Rect((cx - r) * z, (cy - r) * z, r * 2f * z, r * 2f * z), _orbShellTex);

        // Crisp Pet / Toy Icon inside the orb
        Texture2D tex = GetIconTex(c.iconId);
        if (tex != null)
        {
            GUI.color = Color.white;
            GUI.DrawTexture(new Rect((cx - 9.5f) * z, (cy - 9.5f) * z, 19f * z, 19f * z), tex);
        }

        // Translucent glossy glass highlight dome over the icon
        GUI.color = Color.white;
        GUI.DrawTexture(new Rect((cx - r) * z, (cy - r) * z, r * 2f * z, r * 2f * z), _orbGlassTex);
        GUI.color = prev;
    }

    public override void update()
    {
        GameScr.gI().update();
        if (_state == 0)
        {
            int px = (GameCanvas.w - PW) / 2;
            int py = (GameCanvas.h - PH) / 2;
            int cabX = px + 10, cabY = py + 36;
            int rx = cabX + CAB_W + 8;
            int ctrlY = py + 132;
            int rw = PW - (rx - px) - 10;
            int bw2 = (rw - 6) / 2;

            if (GameCanvas.keyHold[4]) _holdDir = -1;
            else if (GameCanvas.keyHold[6]) _holdDir = 1;
            else if (GameCanvas.isPointerDown)
            {
                if (GameCanvas.isPointerHoldIn(rx, ctrlY, bw2, 24)) _holdDir = -1;
                else if (GameCanvas.isPointerHoldIn(rx + bw2 + 6, ctrlY, rw - bw2 - 6, 24)) _holdDir = 1;
                else
                {
                    _holdDir = 0;
                    // Smooth direct drag-to-aim over the prize stage
                    if (GameCanvas.isPointerHoldIn(cabX + 120, cabY + 10, CAB_W - 124, CAB_H - 12))
                    {
                        float localX = GameCanvas.px - cabX;
                        if (localX < MIN_AIM_X) localX = MIN_AIM_X;
                        if (localX > MAX_AIM_X) localX = MAX_AIM_X;
                        _targetAimX = localX;
                    }
                }
            }
            else
            {
                _holdDir = 0;
            }
        }
        else
        {
            _holdDir = 0;
        }
    }

    public override void paint(mGraphics g)
    {
        GameScr.gI().paint(g);
        g.setColor(0, 0.72f);
        g.fillRect(0, 0, GameCanvas.w, GameCanvas.h);

        float now = Time.realtimeSinceStartup;
        float dt = (_lastTime < 0f) ? 0.016f : (float)System.Math.Min(0.05, System.Math.Max(0.001, (double)(now - _lastTime)));
        _lastTime = now;
        if (_capsules.Count == 0) PopulateCapsules();
        StepPhysics(dt);

        int px = (GameCanvas.w - PW) / 2;
        int py = (GameCanvas.h - PH) / 2;
        int z = mGraphics.zoomLevel < 1 ? 1 : mGraphics.zoomLevel;

        // Warm 2D Handcrafted NRO Wood & Brass Arcade Frame
        DrawWoodPanel(g, px, py, PW, PH);

        // Top Header Strip (recessed warm wood header)
        g.setColor(0x321D10);
        g.fillRect(px + 6, py + 5, PW - 12, 26);
        g.setColor(0x6B4223);
        g.fillRect(px + 6, py + 31, PW - 12, 1);

        // 2 Machine Tabs + Sound Toggle + Close X (Tactile 3D Push Buttons)
        DrawGameBtn(g, px + 10, py + 7, 186, 22,
            _mode == 0 ? 0xC63B27 : 0x5A3A24,
            _mode == 0 ? 0x7A1E11 : 0x331F12,
            0x1F0F06, "MÁY GẮP THÚ SIÊU CẤP", _mode == 0, _mode == 0);

        DrawGameBtn(g, px + 202, py + 7, 108, 22,
            _mode == 1 ? 0x2B7A78 : 0x5A3A24,
            _mode == 1 ? 0x174847 : 0x331F12,
            0x1F0F06, "ĐỒ CHƠI (" + _coinToy + ")", _mode == 1, _mode == 1);

        DrawGameBtn(g, px + 362, py + 7, 62, 22,
            _sfxEnabled ? 0x5B7B32 : 0x5A4638,
            _sfxEnabled ? 0x374D1C : 0x36281E,
            0x1F0F06, _sfxEnabled ? "Âm: Bật" : "Âm: Tắt", false, false);

        DrawGameBtn(g, px + PW - 30, py + 7, 22, 22,
            0xB83227, 0x6E1A13, 0x1F0F06, "X", false, true);

        // ============================================================
        // LEFT: 2D HAND-PAINTED ARCADE CABINET (304 x 166)
        // ============================================================
        int cabX = px + 10;
        int cabY = py + 36;

        Texture2D bg = GetBgTex();
        if (bg != null && UnityEngine.Event.current != null && UnityEngine.Event.current.type == UnityEngine.EventType.Repaint)
        {
            Color prev = GUI.color;
            GUI.color = Color.white;
            GUI.DrawTexture(new Rect(cabX * z, cabY * z, CAB_W * z, CAB_H * z), bg);
            GUI.color = prev;
        }
        else
        {
            g.setColor(0xE8DEC8);
            g.fillRect(cabX, cabY, CAB_W, CAB_H);
        }

        // Clean brushed-steel gantry rail
        DrawSmoothBar(cabX + 8f, cabY + RAIL_Y, cabX + CAB_W - 8f, cabY + RAIL_Y, 4.2f, new Color(0.74f, 0.78f, 0.84f, 0.95f));

        // Live aim check (NO dashed guide line!)
        float curAimDist;
        int curAimQ = ComputeAimQuality(out curAimDist);
        PrizeCapsule lockedCap = null;
        if (_state == 0 && _trolleyX >= MIN_AIM_X && curAimQ == 2)
        {
            float aimTipX = _trolleyX + (float)System.Math.Sin(_swingAngle) * 84f;
            lockedCap = FindNearestCapsule(aimTipX);
        }

        // Draw 3D Round Gachapon Capsules on quilted cushion
        for (int i = 0; i < _capsules.Count; i++)
        {
            DrawCapsule(g, cabX, cabY, _capsules[i], _capsules[i] == lockedCap);
        }
        if (_fallingCap != null) DrawCapsule(g, cabX, cabY, _fallingCap, false);
        if (_grabbedCap != null) DrawCapsule(g, cabX, cabY, _grabbedCap, false);

        // --- SMOOTH ANTI-ALIASED METALLIC CRANE & 2-PRONG CLAW ---
        float tx = cabX + _trolleyX;
        float ty = cabY + RAIL_Y;
        float clawX = tx + (float)System.Math.Sin(_swingAngle) * _ropeLen;
        float clawY = ty + (float)System.Math.Cos(_swingAngle) * _ropeLen;

        // Swinging steel cable
        DrawSmoothBar(tx, ty + 3f, clawX, clawY, 2.2f, new Color(0.35f, 0.38f, 0.44f, 0.95f));

        // Trolley carriage on gantry rail
        DrawSmoothBar(tx - 11f, ty, tx + 11f, ty, 8.5f, new Color(0.88f, 0.65f, 0.22f, 1f));
        DrawJoint(tx - 7f, ty - 2f, 2.6f, new Color(0.28f, 0.22f, 0.16f, 1f));
        DrawJoint(tx + 7f, ty - 2f, 2.6f, new Color(0.28f, 0.22f, 0.16f, 1f));

        // 2 Articulated Prongs
        float openRad = 0.24f + _prongOpen * 0.74f;
        float arm1 = 13.5f;
        float arm2 = 12.5f;

        float lAng1 = _swingAngle - openRad;
        float lMidX = clawX + (float)System.Math.Sin(lAng1) * arm1;
        float lMidY = clawY + (float)System.Math.Cos(lAng1) * arm1;
        float lTipX = lMidX + (float)System.Math.Sin(lAng1 + 0.68f) * arm2;
        float lTipY = lMidY + (float)System.Math.Cos(lAng1 + 0.68f) * arm2;
        DrawSmoothBar(clawX - 3f, clawY + 2f, lMidX, lMidY, 3.0f, new Color(0.86f, 0.64f, 0.22f, 1f));
        DrawSmoothBar(lMidX, lMidY, lTipX, lTipY, 2.6f, new Color(0.88f, 0.91f, 0.95f, 1f));
        DrawJoint(lMidX, lMidY, 2.4f, new Color(0.85f, 0.26f, 0.20f, 1f));

        float rAng1 = _swingAngle + openRad;
        float rMidX = clawX + (float)System.Math.Sin(rAng1) * arm1;
        float rMidY = clawY + (float)System.Math.Cos(rAng1) * arm1;
        float rTipX = rMidX + (float)System.Math.Sin(rAng1 - 0.68f) * arm2;
        float rTipY = rMidY + (float)System.Math.Cos(rAng1 - 0.68f) * arm2;
        DrawSmoothBar(clawX + 3f, clawY + 2f, rMidX, rMidY, 3.0f, new Color(0.86f, 0.64f, 0.22f, 1f));
        DrawSmoothBar(rMidX, rMidY, rTipX, rTipY, 2.6f, new Color(0.88f, 0.91f, 0.95f, 1f));
        DrawJoint(rMidX, rMidY, 2.4f, new Color(0.85f, 0.26f, 0.20f, 1f));

        // Central swivel hub
        DrawJoint(clawX, clawY, 5.2f, new Color(0.85f, 0.24f, 0.18f, 1f));
        DrawJoint(clawX, clawY, 2.5f, new Color(0.98f, 0.82f, 0.30f, 1f));

        // Circular radial sparks
        if (_sparks.Count > 0 && UnityEngine.Event.current != null && UnityEngine.Event.current.type == UnityEngine.EventType.Repaint)
        {
            Texture2D sTex = GetSparkTex();
            Color prevC = GUI.color;
            for (int i = 0; i < _sparks.Count; i++)
            {
                Spark sp = _sparks[i];
                float a = (float)System.Math.Max(0.0, System.Math.Min(1.0, (double)(sp.life / sp.maxLife)));
                GUI.color = HexToColor(sp.colorHex, a);
                float half = sp.size * 0.5f;
                GUI.DrawTexture(new Rect((cabX + sp.x - half) * z, (cabY + sp.y - half) * z, sp.size * z, sp.size * z), sTex);
            }
            GUI.color = prevC;
        }

        // Floating status text
        if (_floatTimer > 0f && !string.IsNullOrEmpty(_floatText))
        {
            mFont ff = (_floatColorType == 2) ? mFont.tahoma_7b_red : (_floatColorType == 1 ? mFont.tahoma_7b_yellow : mFont.tahoma_7_white);
            ff.drawString(g, _floatText, cabX + (int)_floatX, cabY + (int)_floatY, mFont.CENTER);
        }

        // Clean warm wood & brass cabinet border
        g.setColor(0x1D0F07);
        g.drawRect(cabX - 1, cabY - 1, CAB_W + 2, CAB_H + 2);
        g.setColor(0xC69342);
        g.drawRect(cabX, cabY, CAB_W, CAB_H);

        // Bottom Pity & Aim Status Bar
        int hy = cabY + CAB_H + 6;
        DrawInsetBox(g, cabX, hy, CAB_W, 32);
        int pity = (_mode == 0) ? _pityPet : _pityToy;
        mFont.tahoma_7b_yellow.drawString(g, "Bảo hiểm: " + pity + "/" + PITY_MAX, cabX + 8, hy + 4, mFont.LEFT);
        if (_state == 0)
        {
            string aimHint = (curAimQ == 2) ? "Trúng tâm - Thả ngay!" : (curAimQ == 1 ? "Hơi lệch mép" : "Đang ở chỗ trống");
            (curAimQ == 2 ? mFont.tahoma_7_green : (curAimQ == 1 ? mFont.tahoma_7_yellow : mFont.tahoma_7_grey)).drawString(g, aimHint, cabX + CAB_W - 8, hy + 4, mFont.RIGHT);
        }
        else
        {
            mFont.tahoma_7_grey.drawString(g, "Giữ << >> hoặc vuốt tủ canh càng", cabX + CAB_W - 8, hy + 4, mFont.RIGHT);
        }

        int pbx = cabX + 8, pby = hy + 18, pbw = CAB_W - 16;
        g.setColor(0x180C06);
        g.fillRect(pbx, pby, pbw, 8);
        int fillW = (int)((pbw - 2) * System.Math.Min(1.0, pity / (double)PITY_MAX));
        if (fillW > 0)
        {
            g.setColor(pity >= PITY_MAX - 1 ? 0xE04832 : 0xE8A82E);
            g.fillRect(pbx + 1, pby + 1, fillW, 6);
        }
        g.setColor(0x7D522B);
        g.drawRect(pbx, pby, pbw, 8);

        // ============================================================
        // RIGHT: COIN COUNTER + GẮP HISTORY + 3D ARCADE CONTROLS
        // ============================================================
        int rx = cabX + CAB_W + 8;
        int ry = cabY;
        int rw = PW - (rx - px) - 10;

        // Coin strip (compact 24px)
        DrawInsetBox(g, rx, ry, rw, 24);
        int coinIcon = (_mode == 0) ? 26073 : 26074;
        int curCoin = (_mode == 0) ? _coinPet : _coinToy;
        if (UnityEngine.Event.current != null && UnityEngine.Event.current.type == UnityEngine.EventType.Repaint)
        {
            Texture2D cTex = GetIconTex(coinIcon);
            if (cTex != null)
            {
                Color prev = GUI.color;
                GUI.color = Color.white;
                GUI.DrawTexture(new Rect((rx + 5) * z, (ry + 3) * z, 18 * z, 18 * z), cTex);
                GUI.color = prev;
            }
        }
        mFont.tahoma_7b_yellow.drawString(g, (_mode == 0 ? "Xu Pet: " : "Xu ĐC: ") + curCoin, rx + 26, ry + 6, mFont.LEFT);

        // LỊCH SỬ GẮP Box (replaces all drop-rate lines!)
        int histY = ry + 28;
        int histH = 64;
        DrawInsetBox(g, rx, histY, rw, histH);
        mFont.tahoma_7b_yellow.drawString(g, "LỊCH SỬ GẮP", rx + rw / 2, histY + 3, mFont.CENTER);
        g.setColor(0x5A3920);
        g.fillRect(rx + 6, histY + 15, rw - 12, 1);

        if (_history.Count == 0)
        {
            mFont.tahoma_7_grey.drawString(g, "Chưa có lượt gắp", rx + rw / 2, histY + 32, mFont.CENTER);
        }
        else
        {
            int shown = 0;
            for (int i = 0; i < _history.Count && shown < 4; i++)
            {
                ClawHistoryEntry he = _history[i];
                int lineY = histY + 18 + shown * 11;
                string lineTxt;
                mFont hf;
                if (he.grade == 0)
                {
                    lineTxt = "- Gắp xịt";
                    hf = mFont.tahoma_7_grey;
                }
                else
                {
                    string nm = he.name;
                    if (nm.Length > 13) nm = nm.Substring(0, 11) + "..";
                    lineTxt = (he.grade >= 3 ? "* " : "+ ") + nm + (he.qty > 1 ? (" x" + he.qty) : "");
                    hf = (he.grade >= 3) ? mFont.tahoma_7b_red : (he.grade == 2 ? mFont.tahoma_7_yellow : mFont.tahoma_7_green);
                }
                hf.drawString(g, lineTxt, rx + 5, lineY, mFont.LEFT);
                shown++;
            }
        }

        // Left / Right Directional Controls (Tactile 3D Bronze Push Buttons)
        int ctrlY = py + 132;
        int bw2 = (rw - 6) / 2;
        DrawGameBtn(g, rx, ctrlY, bw2, 24,
            _holdDir == -1 ? 0xA87432 : 0x6E4826,
            _holdDir == -1 ? 0x6B471A : 0x3D2512,
            0x1F0F06, "<< TRÁI", _holdDir == -1, _holdDir == -1);
        DrawGameBtn(g, rx + bw2 + 6, ctrlY, rw - bw2 - 6, 24,
            _holdDir == 1 ? 0xA87432 : 0x6E4826,
            _holdDir == 1 ? 0x6B471A : 0x3D2512,
            0x1F0F06, "PHẢI >>", _holdDir == 1, _holdDir == 1);

        // Big GRAB x1 Arcade Push Button (Warm Glossy Red-Vermilion)
        bool idle = (_state == 0);
        DrawGameBtn(g, rx, ctrlY + 30, rw, 36,
            idle ? 0xC93828 : 0x544238,
            idle ? 0x7A1C12 : 0x332721,
            0x1F0F06, idle ? "THẢ CÀNG (1 XU)" : "ĐANG GẮP...", !idle, idle);

        // Quick GRAB x10 Arcade Push Button (Warm Golden-Amber)
        DrawGameBtn(g, rx, ctrlY + 72, rw, 32,
            idle ? 0xC47B1B : 0x544238,
            idle ? 0x754509 : 0x332721,
            0x1F0F06, "GẮP NHANH x10", !idle, idle);

        if (_state == 7)
        {
            PaintResultModal(g, px + 44, py + 32, PW - 88, PH - 54);
        }
    }

    private static void PaintResultModal(mGraphics g, int x, int y, int w, int h)
    {
        g.setColor(0, 0.72f);
        g.fillRect(0, 0, GameCanvas.w, GameCanvas.h);
        DrawWoodPanel(g, x, y, w, h);

        int z = mGraphics.zoomLevel < 1 ? 1 : mGraphics.zoomLevel;
        if (_lastRewards.Count == 1)
        {
            ClawReward r = _lastRewards[0];
            if (r.grade == 0)
            {
                mFont.tahoma_7b_red.drawString(g, "TIẾC QUÁ! GẮP XỊT RỒI!", x + w / 2, y + 26, mFont.CENTER);
                string subMsg = (_lastAimQuality == 0) ? "Thả vào chỗ trống nên không trúng viên quà nào!" : "Càng kẹp trượt tay! Điểm bảo hiểm Pity đã +1.";
                mFont.tahoma_7_white.drawString(g, subMsg, x + w / 2, y + 54, mFont.CENTER);
                int pity = (_mode == 0) ? _pityPet : _pityToy;
                mFont.tahoma_7_yellow.drawString(g, "Tiến độ bảo hiểm: " + pity + "/" + PITY_MAX + " (đủ " + PITY_MAX + " chắc chắn trúng!)", x + w / 2, y + 74, mFont.CENTER);
            }
            else
            {
                string head = (r.grade == 3) ? "*** NỔ HŨ SIÊU HIẾM! ***" : (r.grade == 2 ? "CHÚC MỪNG TRÚNG LỚN!" : "GẮP THÀNH CÔNG!");
                mFont.tahoma_7b_yellow.drawString(g, head, x + w / 2, y + 14, mFont.CENTER);
                int ix = x + w / 2 - 22;
                int iy = y + 36;
                g.setColor(r.grade == 3 ? 0xE04832 : (r.grade == 2 ? 0xE8A82E : 0x5B9B3A));
                g.fillRect(ix - 2, iy - 2, 48, 48);
                DrawInsetBox(g, ix, iy, 44, 44);
                if (UnityEngine.Event.current != null && UnityEngine.Event.current.type == UnityEngine.EventType.Repaint)
                {
                    Texture2D tex = GetIconTex(r.iconId);
                    if (tex != null)
                    {
                        Color prev = GUI.color;
                        GUI.color = Color.white;
                        GUI.DrawTexture(new Rect((ix + 4) * z, (iy + 4) * z, 36 * z, 36 * z), tex);
                        GUI.color = prev;
                    }
                }
                mFont.tahoma_7b_yellow.drawString(g, r.name + " x" + r.qty, x + w / 2, y + 92, mFont.CENTER);
                mFont.tahoma_7_green.drawString(g, "Đã gửi thẳng vào Hành Trang!", x + w / 2, y + 108, mFont.CENTER);
            }
        }
        else
        {
            mFont.tahoma_7b_yellow.drawString(g, "KẾT QUẢ GẮP NHANH x10", x + w / 2, y + 9, mFont.CENTER);
            int cols = 5;
            int cellW = (w - 28 - (cols - 1) * 4) / cols;
            int cellH = 54;
            for (int i = 0; i < _lastRewards.Count && i < 10; i++)
            {
                ClawReward r = _lastRewards[i];
                int col = i % cols;
                int row = i / cols;
                int cx = x + 14 + col * (cellW + 4);
                int cy = y + 26 + row * (cellH + 4);
                int bdr = (r.grade == 3) ? 0xE04832 : (r.grade == 2 ? 0xE8A82E : (r.grade == 1 ? 0x5B9B3A : 0x5C4433));
                DrawInsetBox(g, cx, cy, cellW, cellH);
                g.setColor(bdr);
                g.drawRect(cx, cy, cellW, cellH);

                if (r.grade == 0)
                {
                    mFont.tahoma_7b_red.drawString(g, "XỊT", cx + cellW / 2, cy + 15, mFont.CENTER);
                    mFont.tahoma_7_grey.drawString(g, "Trượt tay", cx + cellW / 2, cy + 31, mFont.CENTER);
                }
                else
                {
                    if (UnityEngine.Event.current != null && UnityEngine.Event.current.type == UnityEngine.EventType.Repaint)
                    {
                        Texture2D tex = GetIconTex(r.iconId);
                        if (tex != null)
                        {
                            Color prev = GUI.color;
                            GUI.color = Color.white;
                            GUI.DrawTexture(new Rect((cx + (cellW - 26) / 2) * z, (cy + 4) * z, 26 * z, 26 * z), tex);
                            GUI.color = prev;
                        }
                    }
                    string sn = r.name;
                    if (sn.Length > 10) sn = sn.Substring(0, 8) + "..";
                    (r.grade >= 2 ? mFont.tahoma_7_yellow : mFont.tahoma_7_white).drawString(g, sn, cx + cellW / 2, cy + 31, mFont.CENTER);
                    mFont.tahoma_7_green.drawString(g, "x" + r.qty, cx + cellW / 2, cy + 42, mFont.CENTER);
                }
            }
        }

        DrawGameBtn(g, x + w / 2 - 104, y + h - 30, 98, 22, 0xC93828, 0x7A1C12, 0x1F0F06, _isX10Mode ? "GẮP x10 TIẾP" : "GẮP TIẾP", false, true);
        DrawGameBtn(g, x + w / 2 + 6, y + h - 30, 98, 22, 0x6E4826, 0x3D2512, 0x1F0F06, "ĐÓNG LẠI", false, false);
    }

    public override void updateKey()
    {
        int px = (GameCanvas.w - PW) / 2;
        int py = (GameCanvas.h - PH) / 2;

        if (GameCanvas.keyPressed[15])
        {
            GameCanvas.clearKeyPressed();
            if (_state == 7) { _state = 0; if (_trolleyX < MIN_AIM_X) _targetAimX = 210f; return; }
            GameScr.gI().switchToMe();
            return;
        }
        if (_state == 0 && GameCanvas.keyPressed[5])
        {
            GameCanvas.clearKeyPressed();
            SendRoll(1);
            return;
        }

        if (!GameCanvas.isPointerJustRelease) return;

        if (_state == 7)
        {
            int mx = px + 44, my = py + 32, mw = PW - 88, mh = PH - 54;
            if (GameCanvas.isPointerHoldIn(mx + mw / 2 - 104, my + mh - 30, 98, 22))
            {
                _state = 0;
                SendRoll(_isX10Mode ? 10 : 1);
                GameCanvas.clearAllPointerEvent();
                return;
            }
            if (GameCanvas.isPointerHoldIn(mx + mw / 2 + 6, my + mh - 30, 98, 22) || !GameCanvas.isPointerHoldIn(mx, my, mw, mh))
            {
                _state = 0;
                _fallingCap = null;
                if (_trolleyX < MIN_AIM_X) _targetAimX = 210f;
                GameCanvas.clearAllPointerEvent();
                return;
            }
            return;
        }

        // Audio toggle
        if (GameCanvas.isPointerHoldIn(px + 362, py + 7, 62, 22))
        {
            _sfxEnabled = !_sfxEnabled;
            if (_sfxEnabled) PlaySfx(_clipCoin, 1.0f);
            GameCanvas.clearAllPointerEvent();
            return;
        }

        // Close X
        if (GameCanvas.isPointerHoldIn(px + PW - 32, py + 5, 26, 26))
        {
            _state = 0;
            GameScr.gI().switchToMe();
            GameCanvas.clearAllPointerEvent();
            return;
        }

        if (_state == 0)
        {
            if (GameCanvas.isPointerHoldIn(px + 10, py + 7, 186, 22))
            {
                if (_mode != 0) { _mode = 0; PopulateCapsules(); PlaySfx(_clipTick, 1.2f); }
                GameCanvas.clearAllPointerEvent();
                return;
            }
            if (GameCanvas.isPointerHoldIn(px + 202, py + 7, 108, 22))
            {
                if (_mode != 1) { _mode = 1; PopulateCapsules(); PlaySfx(_clipTick, 1.2f); }
                GameCanvas.clearAllPointerEvent();
                return;
            }
        }

        int cabX = px + 10, cabY = py + 36;
        if (_state == 0 && GameCanvas.isPointerHoldIn(cabX + 120, cabY + 10, CAB_W - 124, CAB_H - 12))
        {
            float localX = GameCanvas.px - cabX;
            if (localX < MIN_AIM_X) localX = MIN_AIM_X;
            if (localX > MAX_AIM_X) localX = MAX_AIM_X;
            _targetAimX = localX;
            GameCanvas.clearAllPointerEvent();
            return;
        }

        int rx = cabX + CAB_W + 8;
        int rw = PW - (rx - px) - 10;
        int ctrlY = py + 132;

        if (_state == 0 && GameCanvas.isPointerHoldIn(rx, ctrlY + 30, rw, 36))
        {
            SendRoll(1);
            GameCanvas.clearAllPointerEvent();
            return;
        }
        if (_state == 0 && GameCanvas.isPointerHoldIn(rx, ctrlY + 72, rw, 32))
        {
            SendRoll(10);
            GameCanvas.clearAllPointerEvent();
            return;
        }
    }
}

}

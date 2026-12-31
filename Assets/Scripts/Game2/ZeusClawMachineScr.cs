using System;
using System.Collections.Generic;
using UnityEngine;

// Mini-Game May Gap Thu Arcade 60 FPS (cmd = 122, sub = 20 / 21):
// - Vat ly thuc: quan tinh xe cau + con lac day cap + 2 cang kep dong/mo + truot tay roi tu do & bat day (Gap Xit!)
// - 2 che do may: May Gap Pet Do (Xu 2423) & May Gap Do Choi Pet (Xu 2424)
// - Ho tro Gap Tay (x1) & Gap Nhanh (x10) co bao hiem Pity 10/10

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

        // Claw state machine
        // 0=IDLE, 1=WAIT_SRV, 2=DROPPING, 3=CLAMPING, 4=LIFTING, 5=CARRY_CHUTE, 6=RELEASE, 7=SHOW_MODAL
        private static int _state = 0;
        private static float _stateTimer = 0f;
        private static bool _isX10Mode = false;
        private static int _missStyle = 0; // 0 = mid-air slip, 1 = whiff at bottom
        private static float _slipTargetRope = 58f;
        private static bool _slippedNow = false;

        // Real Claw Physics (in cabinet local coords: x in [0..cabW], y in [0..cabH])
        private static float _trolleyX = 180f;
        private static float _trolleyVx = 0f;
        private static float _targetAimX = -1f; // >=0 when user tapped cabinet to glide
        private static int _holdDir = 0;        // -1 left, +1 right, 0 none
        private static float _ropeLen = 20f;
        private static float _dropTargetRope = 104f;
        private static float _swingAngle = 0f;  // radians
        private static float _swingVel = 0f;
        private static float _prongOpen = 0.25f; // 0=closed, 1=wide open
        private static float _lastTime = -1f;

        // Active grabbed / falling capsule & floating status text
        private static PrizeCapsule _grabbedCap = null;
        private static PrizeCapsule _fallingCap = null;
        private static string _floatText = "";
        private static float _floatTimer = 0f;
        private static float _floatX = 180f;
        private static float _floatY = 80f;
        private static int _floatColorType = 0; // 0=white, 1=gold, 2=red

        private static readonly List<PrizeCapsule> _capsules = new List<PrizeCapsule>();
        private static readonly List<ClawReward> _lastRewards = new List<ClawReward>();
        private static readonly List<Spark> _sparks = new List<Spark>();
        private static readonly Dictionary<int, Texture2D> _iconCache = new Dictionary<int, Texture2D>();
        private static Texture2D _sparkTex = null;
        private static System.Random _rng = new System.Random();

        // Layout constants (cabinet sits inside 460x248 glass panel)
        private const int PW = 460;
        private const int PH = 248;
        private const int CAB_W = 304;
        private const int CAB_H = 166;
        private const float RAIL_Y = 14f;
        private const float FLOOR_Y = 144f;
        private const float CHUTE_X = 32f;
        private const float MIN_TROLLEY_X = 28f;
        private const float MAX_TROLLEY_X = 278f;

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
                if (_isX10Mode)
                {
                    // Quick arcade burst straight into 10-slot modal after fast drop
                    _state = 2;
                    _stateTimer = 0f;
                    _dropTargetRope = 98f;
                    _slippedNow = false;
                    _grabbedCap = null;
                    _fallingCap = null;
                }
                else
                {
                    ClawReward r0 = _lastRewards[0];
                    _missStyle = (_rng.Next(0, 100) < 65) ? 0 : 1; // 65% dramatic mid-air slip, 35% bottom whiff
                    _slipTargetRope = 42f + (float)(_rng.NextDouble() * 34.0);
                    _slippedNow = false;
                    _grabbedCap = null;
                    _fallingCap = null;
                    _dropTargetRope = 104f;
                    _state = 2; // Start DROPPING!
                    _stateTimer = 0f;
                }
            }
            catch
            {
                _state = 0;
            }
        }

        private static void SendRoll(int times)
        {
            if (_state != 0 && _state != 7) return;
            int curCoins = (_mode == 0) ? _coinPet : _coinToy;
            if (curCoins < times)
            {
                ShowFloat(_mode == 0 ? "Thiếu Xu Gắp Pet!" : "Thiếu Xu Gắp Đồ Chơi!", _trolleyX, 74f, 2);
                return;
            }
            _state = 1; // WAIT_SERVER
            _stateTimer = 0f;
            _holdDir = 0;
            _targetAimX = -1f;
            try
            {
                Message m = new Message((sbyte)122);
                m.writer().writeByte((sbyte)21);
                m.writer().writeByte((sbyte)_mode);
                m.writer().writeByte((sbyte)times);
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
            int[] petIcons = new int[] { 26000, 26001, 26002, 26003, 26004, 26062, 26066, 26068, 26071, 26072, 26010, 26009 };
            int[] toyIcons = new int[] { 26011, 26015, 26020, 26025, 26030, 26035, 26040, 26045, 26050, 26058, 26010, 26009 };
            int[] shells = new int[] { 0xE55039, 0xF5C542, 0x38ADA9, 0x9B59B6, 0x3498DB, 0xE67E22 };
            int[] src = (_mode == 0) ? petIcons : toyIcons;

            // Place 12 capsules in 2 staggered layers in the prize pit (x: 78..282, avoiding chute on left)
            for (int i = 0; i < 12; i++)
            {
                PrizeCapsule c = new PrizeCapsule();
                int row = (i < 6) ? 0 : 1;
                int col = i % 6;
                c.x = 84f + col * 36f + (row == 1 ? 16f : 0f);
                c.homeY = (row == 0) ? (FLOOR_Y - 12f) : (FLOOR_Y - 28f);
                c.y = c.homeY;
                c.vx = 0f;
                c.vy = 0f;
                c.iconId = src[i % src.Length];
                c.shellHex = shells[i % shells.Length];
                c.grabbed = false;
                _capsules.Add(c);
            }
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

        private static void SpawnBurst(float x, float y, int colorHex, int count)
        {
            for (int i = 0; i < count; i++)
            {
                double ang = _rng.NextDouble() * System.Math.PI * 2.0;
                float spd = 30f + (float)(_rng.NextDouble() * 85.0);
                Spark s = new Spark();
                s.x = x;
                s.y = y;
                s.vx = (float)System.Math.Cos(ang) * spd;
                s.vy = (float)System.Math.Sin(ang) * spd - 25f;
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
            _floatTimer = 1.4f;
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

        private static void StepPhysics(float dt)
        {
            // Update floating text
            if (_floatTimer > 0f)
            {
                _floatTimer -= dt;
                _floatY -= 18f * dt;
            }

            // Update circular sparks
            for (int i = _sparks.Count - 1; i >= 0; i--)
            {
                Spark s = _sparks[i];
                s.life -= dt;
                if (s.life <= 0f) { _sparks.RemoveAt(i); continue; }
                s.x += s.vx * dt;
                s.y += s.vy * dt;
                s.vy += 120f * dt;
            }

            // Update loose / bouncing capsules in prize pit
            for (int i = 0; i < _capsules.Count; i++)
            {
                PrizeCapsule c = _capsules[i];
                if (c.grabbed) continue;
                if (System.Math.Abs(c.vx) > 0.5f || System.Math.Abs(c.vy) > 0.5f || c.y < c.homeY - 0.5f)
                {
                    c.vy += 560f * dt;
                    c.x += c.vx * dt;
                    c.y += c.vy * dt;
                    if (c.x < 74f) { c.x = 74f; c.vx = -c.vx * 0.5f; }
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

            // Update slipped falling capsule (independent copy if needed)
            if (_fallingCap != null)
            {
                _fallingCap.vy += 600f * dt;
                _fallingCap.x += _fallingCap.vx * dt;
                _fallingCap.y += _fallingCap.vy * dt;
                if (_fallingCap.x < 74f) { _fallingCap.x = 74f; _fallingCap.vx = -_fallingCap.vx * 0.5f; }
                if (_fallingCap.x > CAB_W - 18f) { _fallingCap.x = CAB_W - 18f; _fallingCap.vx = -_fallingCap.vx * 0.5f; }
                if (_fallingCap.y >= FLOOR_Y - 12f)
                {
                    _fallingCap.y = FLOOR_Y - 12f;
                    if (_fallingCap.vy > 55f)
                    {
                        _fallingCap.vy = -_fallingCap.vy * 0.42f;
                        _fallingCap.vx *= 0.75f;
                    }
                    else
                    {
                        _fallingCap.vy = 0f;
                        _fallingCap.vx *= 0.6f;
                    }
                }
            }

            // --- HORIZONTAL TROLLEY ACCELERATION & PENDULUM COUPLING ---
            float trolleyAx = 0f;
            if (_state == 0)
            {
                // Manual aiming via hold buttons or tap-to-aim
                float maxSpd = 128f;
                float accel = 460f;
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
                        trolleyAx = -_trolleyVx * 8f;
                        _trolleyVx *= (float)System.Math.Max(0.0, 1.0 - 8.0 * dt);
                    }
                    else
                    {
                        float desired = (diff > 0f ? 1f : -1f) * (float)System.Math.Min(maxSpd, System.Math.Abs(diff) * 4.2f);
                        trolleyAx = (desired - _trolleyVx) * 9f;
                        _trolleyVx += trolleyAx * dt;
                    }
                }
                else
                {
                    // Smooth brake friction
                    float prevVx = _trolleyVx;
                    _trolleyVx *= (float)System.Math.Max(0.0, 1.0 - 7.5 * dt);
                    if (System.Math.Abs(_trolleyVx) < 1f) _trolleyVx = 0f;
                    trolleyAx = (_trolleyVx - prevVx) / (float)System.Math.Max(0.001, dt);
                }

                float nextX = _trolleyX + _trolleyVx * dt;
                if (nextX < MIN_TROLLEY_X)
                {
                    nextX = MIN_TROLLEY_X;
                    trolleyAx = -_trolleyVx * 10f;
                    _trolleyVx = 0f;
                }
                else if (nextX > MAX_TROLLEY_X)
                {
                    nextX = MAX_TROLLEY_X;
                    trolleyAx = -_trolleyVx * 10f;
                    _trolleyVx = 0f;
                }
                _trolleyX = nextX;
                _ropeLen += (20f - _ropeLen) * (float)System.Math.Min(1.0, dt * 8.0);
                _prongOpen += (0.25f - _prongOpen) * (float)System.Math.Min(1.0, dt * 8.0);
            }
            else if (_state == 1)
            {
                // Waiting for server response (timeout safety 4s)
                _stateTimer += dt;
                _trolleyVx *= (float)System.Math.Max(0.0, 1.0 - 9.0 * dt);
                if (_stateTimer > 4.0f) _state = 0;
            }
            else if (_state == 2)
            {
                // DROPPING cable + opening prongs wide
                float prevVx = _trolleyVx;
                _trolleyVx *= (float)System.Math.Max(0.0, 1.0 - 10.0 * dt);
                trolleyAx = (_trolleyVx - prevVx) / (float)System.Math.Max(0.001, dt);
                _prongOpen = (float)System.Math.Min(1.0, _prongOpen + dt * 3.8);
                float dropSpd = _isX10Mode ? 240f : 138f;
                _ropeLen += dropSpd * dt;
                if (_ropeLen >= _dropTargetRope)
                {
                    _ropeLen = _dropTargetRope;
                    _state = 3; // CLAMPING
                    _stateTimer = 0f;

                    if (_isX10Mode)
                    {
                        SpawnBurst(_trolleyX, RAIL_Y + _ropeLen, 0xF5C542, 22);
                    }
                    else if (_lastRewards.Count > 0)
                    {
                        ClawReward r0 = _lastRewards[0];
                        float tipX = _trolleyX + (float)System.Math.Sin(_swingAngle) * _ropeLen;
                        PrizeCapsule near = FindNearestCapsule(tipX);
                        if (r0.grade == 0 && _missStyle == 1)
                        {
                            // Bottom whiff! Nudge nearby capsule sideways, grab nothing
                            if (near != null)
                            {
                                near.vx = (near.x >= tipX ? 1f : -1f) * 65f;
                                near.vy = -85f;
                            }
                            ShowFloat("GẮP XỊT!", tipX, RAIL_Y + _ropeLen - 16f, 2);
                        }
                        else
                        {
                            // Grab a capsule (either true prize or soon-to-slip capsule!)
                            _grabbedCap = new PrizeCapsule();
                            _grabbedCap.x = tipX;
                            _grabbedCap.y = RAIL_Y + _ropeLen + 10f;
                            _grabbedCap.iconId = (r0.iconId > 0) ? r0.iconId : (near != null ? near.iconId : 26000);
                            _grabbedCap.shellHex = (r0.grade == 3) ? 0xE55039 : (r0.grade == 2 ? 0xF5C542 : 0x38ADA9);
                            _grabbedCap.grabbed = true;
                        }
                    }
                }
            }
            else if (_state == 3)
            {
                // CLAMPING prongs shut with suspense pause
                _stateTimer += dt;
                _prongOpen = (float)System.Math.Max(0.08, _prongOpen - dt * 4.5);
                if (_stateTimer >= (_isX10Mode ? 0.14f : 0.28f))
                {
                    _state = 4; // LIFTING
                    _stateTimer = 0f;
                }
            }
            else if (_state == 4)
            {
                // LIFTING cable back up
                float liftSpd = _isX10Mode ? 260f : 96f;
                _ropeLen -= liftSpd * dt;

                // Dramatic mid-air slip for Miss Style 0!
                if (!_isX10Mode && _lastRewards.Count > 0 && _lastRewards[0].grade == 0 && _missStyle == 0 && !_slippedNow)
                {
                    // Nervous wobble as it lifts
                    _swingVel += (float)(_rng.NextDouble() * 2.0 - 1.0) * 4.2f * dt;
                    if (_ropeLen <= _slipTargetRope)
                    {
                        _slippedNow = true;
                        _prongOpen = 0.55f; // Prongs loosen slightly!
                        if (_grabbedCap != null)
                        {
                            _fallingCap = _grabbedCap;
                            _fallingCap.grabbed = false;
                            _fallingCap.vx = (float)(_rng.NextDouble() * 60.0 - 30.0);
                            _fallingCap.vy = 20f;
                            _grabbedCap = null;
                        }
                        ShowFloat("TUỘT TAY!", _trolleyX, RAIL_Y + _ropeLen, 2);
                    }
                }

                if (_ropeLen <= 20f)
                {
                    _ropeLen = 20f;
                    if (_isX10Mode)
                    {
                        _state = 7; // Show 10-slot modal
                        _stateTimer = 0f;
                    }
                    else if (_grabbedCap == null)
                    {
                        // Missed -> return smoothly to IDLE after brief beat
                        _state = 7;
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
                // CARRY prize to Chute on left (with real trolley velocity so pendulum swings!)
                float diff = CHUTE_X - _trolleyX;
                if (System.Math.Abs(diff) < 3f)
                {
                    _trolleyX = CHUTE_X;
                    trolleyAx = -_trolleyVx * 9f;
                    _trolleyVx = 0f;
                    _state = 6; // RELEASE into chute!
                    _stateTimer = 0f;
                }
                else
                {
                    float desired = (diff > 0f ? 1f : -1f) * (float)System.Math.Min(115f, System.Math.Abs(diff) * 4.5f);
                    trolleyAx = (desired - _trolleyVx) * 8f;
                    _trolleyVx += trolleyAx * dt;
                    _trolleyX += _trolleyVx * dt;
                }
            }
            else if (_state == 6)
            {
                // RELEASE capsule into chute with spark celebration!
                _stateTimer += dt;
                _prongOpen = (float)System.Math.Min(1.0, _prongOpen + dt * 5.0);
                if (_grabbedCap != null)
                {
                    _grabbedCap.vy += 520f * dt;
                    _grabbedCap.y += _grabbedCap.vy * dt;
                    if (_grabbedCap.y >= FLOOR_Y - 6f)
                    {
                        int burstCol = (_lastRewards.Count > 0 && _lastRewards[0].grade == 3) ? 0xF5C542 : 0x28C76F;
                        SpawnBurst(CHUTE_X, FLOOR_Y - 12f, burstCol, 24);
                        _grabbedCap = null;
                        _state = 7; // SHOW_MODAL
                        _stateTimer = 0f;
                    }
                }
                else if (_stateTimer > 0.35f)
                {
                    _state = 7;
                    _stateTimer = 0f;
                }
            }

            // --- REAL PENDULUM CABLE SWING EQUATION ---
            // d2(theta)/dt2 = -(a_trolley / L) * cos(theta) - (g / L) * sin(theta) - damping * d(theta)/dt
            float effL = (float)System.Math.Max(22.0, (double)_ropeLen);
            float grav = 280f;
            float pendAcc = -(trolleyAx / effL) * 0.55f * (float)System.Math.Cos(_swingAngle)
                            - (grav / effL) * (float)System.Math.Sin(_swingAngle)
                            - 2.2f * _swingVel;
            _swingVel += pendAcc * dt;
            _swingAngle += _swingVel * dt;
            if (_swingAngle > 0.42f) { _swingAngle = 0.42f; _swingVel *= -0.3f; }
            if (_swingAngle < -0.42f) { _swingAngle = -0.42f; _swingVel *= -0.3f; }

            // Keep grabbed capsule locked to claw tip
            if (_grabbedCap != null && _state != 6)
            {
                _grabbedCap.x = _trolleyX + (float)System.Math.Sin(_swingAngle) * (_ropeLen + 11f);
                _grabbedCap.y = RAIL_Y + (float)System.Math.Cos(_swingAngle) * (_ropeLen + 11f);
            }
        }

        private static void DrawFlatBtn(mGraphics g, int x, int y, int w, int h, int bgHex, int borderHex, string label, bool boldYellow)
        {
            g.setColor(bgHex);
            g.fillRect(x, y, w, h);
            g.setColor(borderHex);
            g.drawRect(x, y, w, h);
            (boldYellow ? mFont.tahoma_7b_yellow : mFont.tahoma_7_white).drawString(g, label, x + w / 2, y + (h - 11) / 2, mFont.CENTER);
        }

        private static void DrawThickLine(mGraphics g, float x1, float y1, float x2, float y2, int colorHex)
        {
            g.setColor(colorHex);
            int steps = (int)System.Math.Max(4.0, System.Math.Sqrt((x2 - x1) * (x2 - x1) + (y2 - y1) * (y2 - y1)) / 2.0);
            for (int i = 0; i <= steps; i++)
            {
                float t = i / (float)steps;
                int px = (int)(x1 + (x2 - x1) * t);
                int py = (int)(y1 + (y2 - y1) * t);
                g.fillRect(px - 1, py - 1, 2, 2);
            }
        }

        private static void DrawCapsule(mGraphics g, int cabX, int cabY, PrizeCapsule c)
        {
            int cx = cabX + (int)c.x;
            int cy = cabY + (int)c.y;
            int sz = 24;

            // Glowing capsule shell rim
            g.setColor(c.shellHex);
            g.fillRect(cx - sz / 2 - 1, cy - sz / 2 - 1, sz + 2, sz + 2);
            g.setColor(0x0E1526);
            g.fillRect(cx - sz / 2 + 1, cy - sz / 2 + 1, sz - 2, sz - 2);

            if (UnityEngine.Event.current != null && UnityEngine.Event.current.type == UnityEngine.EventType.Repaint)
            {
                Texture2D tex = GetIconTex(c.iconId);
                if (tex != null)
                {
                    int z = mGraphics.zoomLevel < 1 ? 1 : mGraphics.zoomLevel;
                    Color prev = GUI.color;
                    GUI.color = Color.white;
                    GUI.DrawTexture(new Rect((cx - 10) * z, (cy - 10) * z, 20 * z, 20 * z), tex);
                    GUI.color = prev;
                }
            }
        }

        public override void update()
        {
            GameScr.gI().update();
            // Continuous hold support for Left / Right buttons
            if (_state == 0 && GameCanvas.isPointerDown)
            {
                int px = (GameCanvas.w - PW) / 2;
                int py = (GameCanvas.h - PH) / 2;
                int rx = px + 10 + CAB_W + 8;
                int ctrlY = py + 114;
                int rw = PW - (rx - px) - 10;
                int bw2 = (rw - 6) / 2;
                if (GameCanvas.isPointerHoldIn(rx, ctrlY, bw2, 28)) _holdDir = -1;
                else if (GameCanvas.isPointerHoldIn(rx + bw2 + 6, ctrlY, rw - bw2 - 6, 28)) _holdDir = 1;
                else _holdDir = 0;
            }
            else
            {
                _holdDir = 0;
            }
        }

        public override void paint(mGraphics g)
        {
            GameScr.gI().paint(g);
            g.setColor(0, 0.74f);
            g.fillRect(0, 0, GameCanvas.w, GameCanvas.h);

            float now = Time.realtimeSinceStartup;
            float dt = (_lastTime < 0f) ? 0.016f : (float)System.Math.Min(0.05, System.Math.Max(0.001, (double)(now - _lastTime)));
            _lastTime = now;
            if (_capsules.Count == 0) PopulateCapsules();
            StepPhysics(dt);

            int px = (GameCanvas.w - PW) / 2;
            int py = (GameCanvas.h - PH) / 2;

            // Outer Dark Arcade Glass Frame
            g.setColor(0x0C1220);
            g.fillRect(px, py, PW, PH);
            g.setColor(0xC9A24D);
            g.drawRect(px, py, PW, PH);

            // Top Header Bar (28px)
            g.setColor(0x141E33);
            g.fillRect(px + 1, py + 1, PW - 2, 27);
            g.setColor(0x2B3A59);
            g.fillRect(px + 1, py + 28, PW - 2, 1);

            mFont.tahoma_7b_yellow.drawString(g, "MÁY GẮP THÚ ARCADE", px + 10, py + 8, mFont.LEFT);

            // 2 Machine Tabs + Close X
            DrawFlatBtn(g, px + 160, py + 4, 126, 20, _mode == 0 ? 0x6B1D1D : 0x101829, _mode == 0 ? 0xF5C542 : 0x334669, "MÁY PET ĐỎ (" + _coinPet + ")", _mode == 0);
            DrawFlatBtn(g, px + 290, py + 4, 138, 20, _mode == 1 ? 0x1D4E6B : 0x101829, _mode == 1 ? 0xF5C542 : 0x334669, "MÁY ĐỒ CHƠI (" + _coinToy + ")", _mode == 1);
            DrawFlatBtn(g, px + PW - 24, py + 4, 20, 20, 0x3A1818, 0xC94A4A, "X", false);

            // ============================================================
            // LEFT: ARCADE GLASS CABINET (304 x 166)
            // ============================================================
            int cabX = px + 10;
            int cabY = py + 36;

            // Cabinet backdrop
            g.setColor(_mode == 0 ? 0x130E1D : 0x0D1826);
            g.fillRect(cabX, cabY, CAB_W, CAB_H);
            // Subtle vertical glass sheen stripes
            g.setColor(0x1B253D);
            g.fillRect(cabX + 64, cabY + 1, 2, CAB_H - 2);
            g.fillRect(cabX + 180, cabY + 1, 2, CAB_H - 2);

            // Top steel gantry rail
            g.setColor(0x2F3F5E);
            g.fillRect(cabX + 2, cabY + (int)RAIL_Y - 4, CAB_W - 4, 6);
            g.setColor(0x95A5A6);
            g.fillRect(cabX + 2, cabY + (int)RAIL_Y - 2, CAB_W - 4, 2);

            // Prize Chute (left drop box)
            g.setColor(0x090D17);
            g.fillRect(cabX + 4, cabY + 114, 58, CAB_H - 116);
            g.setColor(0xF5C542);
            g.drawRect(cabX + 4, cabY + 114, 58, CAB_H - 116);
            mFont.tahoma_7_yellow.drawString(g, "MÁNG", cabX + 33, cabY + 124, mFont.CENTER);
            mFont.tahoma_7_green.drawString(g, "QUÀ", cabX + 33, cabY + 137, mFont.CENTER);

            // Prize pit floor
            g.setColor(0x1E2B45);
            g.fillRect(cabX + 64, cabY + (int)FLOOR_Y, CAB_W - 66, CAB_H - (int)FLOOR_Y - 1);
            g.setColor(0x4A6491);
            g.fillRect(cabX + 64, cabY + (int)FLOOR_Y, CAB_W - 66, 2);

            // Draw Prize Capsules in pit
            for (int i = 0; i < _capsules.Count; i++)
            {
                DrawCapsule(g, cabX, cabY, _capsules[i]);
            }
            if (_fallingCap != null) DrawCapsule(g, cabX, cabY, _fallingCap);
            if (_grabbedCap != null) DrawCapsule(g, cabX, cabY, _grabbedCap);

            // --- DRAW PHYSICS CRANE: TROLLEY + SWINGING CABLE + 2 ARTICULATED PRONGS ---
            float tx = cabX + _trolleyX;
            float ty = cabY + RAIL_Y;
            float clawX = tx + (float)System.Math.Sin(_swingAngle) * _ropeLen;
            float clawY = ty + (float)System.Math.Cos(_swingAngle) * _ropeLen;

            // Trolley block on rail
            g.setColor(0xC9A24D);
            g.fillRect((int)tx - 10, (int)ty - 6, 20, 10);
            g.setColor(0xF5C542);
            g.drawRect((int)tx - 10, (int)ty - 6, 20, 10);

            // Swinging steel cable
            DrawThickLine(g, tx, ty + 4f, clawX, clawY, 0xD0D7DE);

            // Claw swivel hub
            g.setColor(0xE55039);
            g.fillRect((int)clawX - 5, (int)clawY - 4, 10, 8);
            g.setColor(0xF5C542);
            g.drawRect((int)clawX - 5, (int)clawY - 4, 10, 8);

            // 2 Mechanical Prongs (left & right articulated joints)
            float openRad = 0.25f + _prongOpen * 0.72f;
            float arm1 = 13f;
            float arm2 = 12f;
            // Left prong
            float lAng1 = _swingAngle - openRad;
            float lMidX = clawX + (float)System.Math.Sin(lAng1) * arm1;
            float lMidY = clawY + (float)System.Math.Cos(lAng1) * arm1;
            float lTipX = lMidX + (float)System.Math.Sin(lAng1 + 0.65f) * arm2;
            float lTipY = lMidY + (float)System.Math.Cos(lAng1 + 0.65f) * arm2;
            DrawThickLine(g, clawX - 3f, clawY + 3f, lMidX, lMidY, 0xF5C542);
            DrawThickLine(g, lMidX, lMidY, lTipX, lTipY, 0xFFFFFF);

            // Right prong
            float rAng1 = _swingAngle + openRad;
            float rMidX = clawX + (float)System.Math.Sin(rAng1) * arm1;
            float rMidY = clawY + (float)System.Math.Cos(rAng1) * arm1;
            float rTipX = rMidX + (float)System.Math.Sin(rAng1 - 0.65f) * arm2;
            float rTipY = rMidY + (float)System.Math.Cos(rAng1 - 0.65f) * arm2;
            DrawThickLine(g, clawX + 3f, clawY + 3f, rMidX, rMidY, 0xF5C542);
            DrawThickLine(g, rMidX, rMidY, rTipX, rTipY, 0xFFFFFF);

            // Circular radial sparks (ZERO square rectangles!)
            if (_sparks.Count > 0 && UnityEngine.Event.current != null && UnityEngine.Event.current.type == UnityEngine.EventType.Repaint)
            {
                Texture2D sTex = GetSparkTex();
                int zs = mGraphics.zoomLevel < 1 ? 1 : mGraphics.zoomLevel;
                Color prevC = GUI.color;
                for (int i = 0; i < _sparks.Count; i++)
                {
                    Spark sp = _sparks[i];
                    float a = (float)System.Math.Max(0.0, System.Math.Min(1.0, (double)(sp.life / sp.maxLife)));
                    float cr = ((sp.colorHex >> 16) & 0xFF) / 255f;
                    float cg = ((sp.colorHex >> 8) & 0xFF) / 255f;
                    float cb = (sp.colorHex & 0xFF) / 255f;
                    GUI.color = new Color(cr, cg, cb, a);
                    float half = sp.size * 0.5f;
                    GUI.DrawTexture(new Rect((cabX + sp.x - half) * zs, (cabY + sp.y - half) * zs, sp.size * zs, sp.size * zs), sTex);
                }
                GUI.color = prevC;
            }

            // Floating status text (TUOT TAY! / GAP XIT!)
            if (_floatTimer > 0f && !string.IsNullOrEmpty(_floatText))
            {
                mFont ff = (_floatColorType == 2) ? mFont.tahoma_7b_red : (_floatColorType == 1 ? mFont.tahoma_7b_yellow : mFont.tahoma_7_white);
                ff.drawString(g, _floatText, cabX + (int)_floatX, cabY + (int)_floatY, mFont.CENTER);
            }

            // Cabinet glass border
            g.setColor(0xC9A24D);
            g.drawRect(cabX, cabY, CAB_W, CAB_H);

            // Bottom hint strip below cabinet
            int hy = cabY + CAB_H + 5;
            g.setColor(0x101829);
            g.fillRect(cabX, hy, CAB_W, 33);
            g.setColor(0x283858);
            g.drawRect(cabX, hy, CAB_W, 33);
            int pity = (_mode == 0) ? _pityPet : _pityToy;
            mFont.tahoma_7_yellow.drawString(g, "Bảo hiểm chắc trúng: " + pity + "/10", cabX + 8, hy + 4, mFont.LEFT);
            mFont.tahoma_7_grey.drawString(g, "Giữ ◄ ► hoặc chạm tủ để canh cẩu!", cabX + CAB_W - 8, hy + 4, mFont.RIGHT);
            // Pity progress bar
            int pbx = cabX + 8, pby = hy + 18, pbw = CAB_W - 16;
            g.setColor(0x090E1A);
            g.fillRect(pbx, pby, pbw, 9);
            int fillW = (int)((pbw - 2) * System.Math.Min(1.0, pity / 10.0));
            if (fillW > 0)
            {
                g.setColor(pity >= 9 ? 0xE55039 : 0xF5C542);
                g.fillRect(pbx + 1, pby + 1, fillW, 7);
            }
            g.setColor(0x3B4E73);
            g.drawRect(pbx, pby, pbw, 9);

            // ============================================================
            // RIGHT: ARCADE CONTROL PANEL (128px wide)
            // ============================================================
            int rx = cabX + CAB_W + 8;
            int ry = cabY;
            int rw = PW - (rx - px) - 10;

            // Coin & Rates Info Box
            g.setColor(0x101829);
            g.fillRect(rx, ry, rw, 72);
            g.setColor(0x283858);
            g.drawRect(rx, ry, rw, 72);

            int coinIcon = (_mode == 0) ? 26073 : 26074;
            int curCoin = (_mode == 0) ? _coinPet : _coinToy;
            if (UnityEngine.Event.current != null && UnityEngine.Event.current.type == UnityEngine.EventType.Repaint)
            {
                Texture2D cTex = GetIconTex(coinIcon);
                if (cTex != null)
                {
                    int zc = mGraphics.zoomLevel < 1 ? 1 : mGraphics.zoomLevel;
                    Color prev = GUI.color;
                    GUI.color = Color.white;
                    GUI.DrawTexture(new Rect((rx + 7) * zc, (ry + 7) * zc, 22 * zc, 22 * zc), cTex);
                    GUI.color = prev;
                }
            }
            mFont.tahoma_7b_yellow.drawString(g, _mode == 0 ? "Xu Gắp Pet" : "Xu Đồ Chơi", rx + 33, ry + 6, mFont.LEFT);
            mFont.tahoma_7_green.drawString(g, "Đang có: " + curCoin, rx + 33, ry + 18, mFont.LEFT);

            if (_mode == 0)
            {
                mFont.tahoma_7_white.drawString(g, "• 25% Pet Đỏ (20)", rx + 7, ry + 34, mFont.LEFT);
                mFont.tahoma_7_white.drawString(g, "• 47% Đá & Thịt", rx + 7, ry + 45, mFont.LEFT);
                mFont.tahoma_7_grey.drawString(g, "• 28% Gắp xịt", rx + 7, ry + 56, mFont.LEFT);
            }
            else
            {
                mFont.tahoma_7_white.drawString(g, "• 32% Đồ Chơi (51)", rx + 7, ry + 34, mFont.LEFT);
                mFont.tahoma_7_white.drawString(g, "• 42% Đá & Thịt", rx + 7, ry + 45, mFont.LEFT);
                mFont.tahoma_7_grey.drawString(g, "• 26% Gắp xịt", rx + 7, ry + 56, mFont.LEFT);
            }

            // Left / Right Directional Controls
            int ctrlY = py + 114;
            int bw2 = (rw - 6) / 2;
            DrawFlatBtn(g, rx, ctrlY, bw2, 28, _holdDir == -1 ? 0x263B63 : 0x16223A, _holdDir == -1 ? 0xF5C542 : 0x4A6491, "◄ TRÁI", _holdDir == -1);
            DrawFlatBtn(g, rx + bw2 + 6, ctrlY, rw - bw2 - 6, 28, _holdDir == 1 ? 0x263B63 : 0x16223A, _holdDir == 1 ? 0xF5C542 : 0x4A6491, "PHẢI ►", _holdDir == 1);

            // Big GRAB x1 Button
            bool idle = (_state == 0);
            DrawFlatBtn(g, rx, ctrlY + 36, rw, 36, idle ? 0x7A1E1E : 0x262633, idle ? 0xF5C542 : 0x4A4A5E, idle ? "GẮP NGAY (1 XU)" : "ĐANG GẮP...", idle);

            // Quick GRAB x10 Button
            DrawFlatBtn(g, rx, ctrlY + 78, rw, 32, idle ? 0x5A216E : 0x262633, idle ? 0xF5C542 : 0x4A4A5E, "GẮP NHANH x10", idle);

            // Reward Result Modal
            if (_state == 7)
            {
                PaintResultModal(g, px + 44, py + 32, PW - 88, PH - 54);
            }
        }

        private static void PaintResultModal(mGraphics g, int x, int y, int w, int h)
        {
            g.setColor(0, 0.72f);
            g.fillRect(0, 0, GameCanvas.w, GameCanvas.h);
            g.setColor(0x0E1526);
            g.fillRect(x, y, w, h);
            g.setColor(0xF5C542);
            g.drawRect(x, y, w, h);

            if (_lastRewards.Count == 1)
            {
                ClawReward r = _lastRewards[0];
                if (r.grade == 0)
                {
                    mFont.tahoma_7b_red.drawString(g, "TIẾC QUÁ! GẮP XỊT RỒI!", x + w / 2, y + 26, mFont.CENTER);
                    mFont.tahoma_7_white.drawString(g, "Càng kẹp trượt tay! Điểm bảo hiểm Pity đã +1.", x + w / 2, y + 54, mFont.CENTER);
                    int pity = (_mode == 0) ? _pityPet : _pityToy;
                    mFont.tahoma_7_yellow.drawString(g, "Tiến độ bảo hiểm: " + pity + "/10 (đủ 10 chắc chắn trúng!)", x + w / 2, y + 74, mFont.CENTER);
                }
                else
                {
                    string head = (r.grade == 3) ? "★ NỔ HŨ SIÊU HIẾM! ★" : (r.grade == 2 ? "CHÚC MỪNG TRÚNG LỚN!" : "GẮP THÀNH CÔNG!");
                    mFont.tahoma_7b_yellow.drawString(g, head, x + w / 2, y + 14, mFont.CENTER);
                    int ix = x + w / 2 - 22;
                    int iy = y + 36;
                    g.setColor(r.grade == 3 ? 0xE55039 : (r.grade == 2 ? 0xF5C542 : 0x28C76F));
                    g.fillRect(ix - 2, iy - 2, 48, 48);
                    g.setColor(0x141E33);
                    g.fillRect(ix, iy, 44, 44);
                    if (UnityEngine.Event.current != null && UnityEngine.Event.current.type == UnityEngine.EventType.Repaint)
                    {
                        Texture2D tex = GetIconTex(r.iconId);
                        if (tex != null)
                        {
                            int z = mGraphics.zoomLevel < 1 ? 1 : mGraphics.zoomLevel;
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
                mFont.tahoma_7b_yellow.drawString(g, "KẾT QUẢ GẮP NHANH x10", x + w / 2, y + 8, mFont.CENTER);
                int cols = 5;
                int cellW = (w - 24 - (cols - 1) * 4) / cols;
                int cellH = 56;
                for (int i = 0; i < _lastRewards.Count && i < 10; i++)
                {
                    ClawReward r = _lastRewards[i];
                    int col = i % cols;
                    int row = i / cols;
                    int cx = x + 12 + col * (cellW + 4);
                    int cy = y + 26 + row * (cellH + 4);
                    int bdr = (r.grade == 3) ? 0xE55039 : (r.grade == 2 ? 0xF5C542 : (r.grade == 1 ? 0x28C76F : 0x3A4559));
                    g.setColor(r.grade == 0 ? 0x101522 : 0x16223A);
                    g.fillRect(cx, cy, cellW, cellH);
                    g.setColor(bdr);
                    g.drawRect(cx, cy, cellW, cellH);

                    if (r.grade == 0)
                    {
                        mFont.tahoma_7b_red.drawString(g, "XỊT", cx + cellW / 2, cy + 16, mFont.CENTER);
                        mFont.tahoma_7_grey.drawString(g, "Trượt tay", cx + cellW / 2, cy + 32, mFont.CENTER);
                    }
                    else
                    {
                        if (UnityEngine.Event.current != null && UnityEngine.Event.current.type == UnityEngine.EventType.Repaint)
                        {
                            Texture2D tex = GetIconTex(r.iconId);
                            if (tex != null)
                            {
                                int z = mGraphics.zoomLevel < 1 ? 1 : mGraphics.zoomLevel;
                                Color prev = GUI.color;
                                GUI.color = Color.white;
                                GUI.DrawTexture(new Rect((cx + (cellW - 26) / 2) * z, (cy + 5) * z, 26 * z, 26 * z), tex);
                                GUI.color = prev;
                            }
                        }
                        string sn = r.name;
                        if (sn.Length > 10) sn = sn.Substring(0, 8) + "..";
                        (r.grade >= 2 ? mFont.tahoma_7_yellow : mFont.tahoma_7_white).drawString(g, sn, cx + cellW / 2, cy + 33, mFont.CENTER);
                        mFont.tahoma_7_green.drawString(g, "x" + r.qty, cx + cellW / 2, cy + 44, mFont.CENTER);
                    }
                }
            }

            // Modal Buttons: GAP TIEP & DONG
            DrawFlatBtn(g, x + w / 2 - 104, y + h - 28, 98, 22, 0x6B1D1D, 0xF5C542, _isX10Mode ? "GẮP x10 TIẾP" : "GẮP TIẾP", true);
            DrawFlatBtn(g, x + w / 2 + 6, y + h - 28, 98, 22, 0x1A253D, 0xC9A24D, "ĐÓNG LẠI", false);
        }

        public override void updateKey()
        {
            int px = (GameCanvas.w - PW) / 2;
            int py = (GameCanvas.h - PH) / 2;

            if (GameCanvas.keyPressed[15])
            {
                GameCanvas.clearKeyPressed();
                if (_state == 7) { _state = 0; return; }
                GameScr.gI().switchToMe();
                return;
            }

            if (!GameCanvas.isPointerJustRelease) return;

            // Result Modal buttons
            if (_state == 7)
            {
                int mx = px + 44, my = py + 32, mw = PW - 88, mh = PH - 54;
                if (GameCanvas.isPointerHoldIn(mx + mw / 2 - 104, my + mh - 28, 98, 22))
                {
                    _state = 0;
                    SendRoll(_isX10Mode ? 10 : 1);
                    GameCanvas.clearAllPointerEvent();
                    return;
                }
                if (GameCanvas.isPointerHoldIn(mx + mw / 2 + 6, my + mh - 28, 98, 22) || !GameCanvas.isPointerHoldIn(mx, my, mw, mh))
                {
                    _state = 0;
                    _fallingCap = null;
                    GameCanvas.clearAllPointerEvent();
                    return;
                }
                return;
            }

            // Close X
            if (GameCanvas.isPointerHoldIn(px + PW - 26, py + 2, 24, 24))
            {
                _state = 0;
                GameScr.gI().switchToMe();
                GameCanvas.clearAllPointerEvent();
                return;
            }

            // Switch Machine Tabs (only when idle)
            if (_state == 0)
            {
                if (GameCanvas.isPointerHoldIn(px + 160, py + 4, 126, 20))
                {
                    if (_mode != 0) { _mode = 0; PopulateCapsules(); }
                    GameCanvas.clearAllPointerEvent();
                    return;
                }
                if (GameCanvas.isPointerHoldIn(px + 290, py + 4, 138, 20))
                {
                    if (_mode != 1) { _mode = 1; PopulateCapsules(); }
                    GameCanvas.clearAllPointerEvent();
                    return;
                }
            }

            int cabX = px + 10, cabY = py + 36;
            // Tap inside glass cabinet to glide trolley smoothly to that X!
            if (_state == 0 && GameCanvas.isPointerHoldIn(cabX + 64, cabY + 12, CAB_W - 68, CAB_H - 16))
            {
                float localX = GameCanvas.px - cabX;
                if (localX < MIN_TROLLEY_X) localX = MIN_TROLLEY_X;
                if (localX > MAX_TROLLEY_X) localX = MAX_TROLLEY_X;
                _targetAimX = localX;
                GameCanvas.clearAllPointerEvent();
                return;
            }

            int rx = cabX + CAB_W + 8;
            int rw = PW - (rx - px) - 10;
            int ctrlY = py + 114;

            // GRAB x1
            if (_state == 0 && GameCanvas.isPointerHoldIn(rx, ctrlY + 36, rw, 36))
            {
                SendRoll(1);
                GameCanvas.clearAllPointerEvent();
                return;
            }
            // GRAB x10
            if (_state == 0 && GameCanvas.isPointerHoldIn(rx, ctrlY + 78, rw, 32))
            {
                SendRoll(10);
                GameCanvas.clearAllPointerEvent();
                return;
            }
        }
    }
}

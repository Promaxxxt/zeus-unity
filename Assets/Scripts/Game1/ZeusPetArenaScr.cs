using System;
using System.Collections.Generic;
using UnityEngine;

// Dau Truong Pet 1v1 v2 (Spine 60 FPS, Cut-in Tuyet Chieu, VFX Particles, Buff/Debuff HUD,
// Soi so sanh 8 chi so, Che do Auto/Thu Cong, Nhat ky tran dau, Bang Tong Ket & BXH Top Pet)

namespace Game1
{
    public class ZeusPetArenaScr : mScreen
    {
        private static ZeusPetArenaScr _instance;
        public static ZeusPetArenaScr gI()
        {
            if (_instance == null) _instance = new ZeusPetArenaScr();
            return _instance;
        }

        public class ArenaEntry
        {
            public string ownerName;
            public int petItemId;
            public int heroCode;
            public string petKey;
            public string petName;
            public int level;
            public int tier;
            public long hp;
            public long atk;
            public long def;
            public int crit;
            public int dodge;
            public int acc;
            public int aspd;
            public int rageStart;
            public long power;
            public int arenaScore;
            public int arenaWins;
            public bool isAi;
            public string difficultyTag;
        }

        private class Fighter
        {
            public string label;
            public int petItemId;
            public int heroCode;
            public string petKey;
            public int level;
            public int tier;
            public long maxHp, hp, displayHp, shield;
            public long baseAtk, atk, def;
            public int crit, dodge, acc, aspd;
            public int rage;
            public int stunTurns;
            public int bleedTurns;
            public long bleedDmg;
            public int dmgRedTurns;
            public int dmgRedPct;
            public int hotTurns;
            public bool marked;
            public bool stealth;
            public bool blockNext;
            public bool usedLowHpTrigger;
            public bool usedRevive;

            // Visual & motion state
            public float posX;          // -1 = home left, +1 = home right
            public float knockbackX;    // recoil offset
            public float hitFlashTimer; // white/red hit flash

            // Match stats for Summary Modal
            public long statDmgDealt;
            public long statHealDone;
            public int statCrits;
            public int statDodges;
            public int statUlts;
        }

        private class FloatTxt
        {
            public string text;
            public float x, y, timer, maxTimer;
            public int colorType; // 0=white, 1=yellow(crit), 2=green(heal), 3=red(skill/status), 4=cyan(shield)
        }

        private class VfxParticle
        {
            public float x, y, vx, vy, size, life, maxLife;
            public int colorHex;
        }

        public class ArenaLogEntry
        {
            public string opponentName;
            public int foePetId;
            public bool won;
            public int scoreDelta;
            public int timeAgoSec;
        }

        // Endgame v3 Arena Milestones & History
        private static int _myArenaScore = 0;
        private static int _myArenaWins = 0;
        private static int _myArenaStreak = 0;
        private static int _myClaimedMask = 0;
        private static readonly List<ArenaLogEntry> _arenaHistory = new List<ArenaLogEntry>();
        private static readonly int[] _mScores = new int[] { 100, 300, 600, 1000, 1500 };
        private static readonly int[] _mFood   = new int[] { 5, 12, 25, 40, 80 };
        private static readonly int[] _mStone  = new int[] { 3, 8, 15, 25, 50 };

        // UI & Navigation State
        private static int _tab = 0; // 0 = Dau 1v1, 1 = BXH Pet, 2 = Moc & Lich Su
        private static bool _inBattle = false;
        private static bool _battleFinished = false;
        private static bool _playerWon = false;
        private static int _speedMult = 1; // 1, 2, 3
        private static bool _autoUlt = true; // true = AUTO, false = THU CONG
        private static bool _manualUltQueued = false;
        private static int _turnNum = 0;
        private static int _listPage = 0;
        private static int _bxhPage = 0;
        private static bool _matchReported = false;

        // Popups
        private static ArenaEntry _inspectTarget = null;
        private static bool _showLogPopup = false;
        private static int _logScroll = 0;

        // Cut-in & Banner & Shake
        private static string _bannerText = "";
        private static float _bannerTimer = 0f;
        private static string _cutinName = "";
        private static string _cutinQuote = "";
        private static int _cutinPetItemId = 0;
        private static int _cutinColorHex = 0xF5C542;
        private static float _cutinTimer = 0f;
        private static float _shakeTimer = 0f;
        private static float _shakeAmp = 0f;
        private static float _ringWaveTimer = 0f;
        private static float _ringWaveX = 0f;
        private static int _ringWaveColor = 0xF5C542;
        private static string _logLine = "Chon doi thu de bat dau Dau Pet 1v1!";

        private static readonly List<ArenaEntry> _serverEntries = new List<ArenaEntry>();
        private static readonly List<ArenaEntry> _opponents = new List<ArenaEntry>();
        private static readonly List<FloatTxt> _floats = new List<FloatTxt>();
        private static readonly List<VfxParticle> _particles = new List<VfxParticle>();
        private static readonly List<string> _battleLogs = new List<string>();
        private static readonly Dictionary<int, Texture2D> _avatarCache = new Dictionary<int, Texture2D>();
        private static Texture2D _arenaBgTex = null;
        private static bool _arenaBgTried = false;
        private static Texture2D _shadowTex = null;

        private static Texture2D GetArenaBg()
        {
            if (!_arenaBgTried)
            {
                _arenaBgTried = true;
                _arenaBgTex = Resources.Load<Texture2D>("ZeusPetArena/pet_arena_bg");
            }
            return _arenaBgTex;
        }

        private static Texture2D _sparkTex;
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

        private static Texture2D GetShadowTex()
        {
            if (_shadowTex != null) return _shadowTex;
            int w = 48, h = 16;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = (x - cx) / cx;
                    float dy = (y - cy) / cy;
                    float d = (float)System.Math.Sqrt(dx * dx + dy * dy);
                    float a = (d >= 1f) ? 0f : (1f - d * d) * 0.55f;
                    tex.SetPixel(x, y, new Color(0f, 0f, 0f, a));
                }
            }
            tex.Apply();
            _shadowTex = tex;
            return _shadowTex;
        }

        private static Fighter _me;
        private static Fighter _foe;
        private static ArenaEntry _curOpponent;
        private static ZeusSpinePetInstance _mySpine;
        private static ZeusSpinePetInstance _foeSpine;
        private static float _lastTime = -1f;
        private static float _stepTimer = 0f;
        private static int _phase = 0; // 0=pick turn, 1=dash+attack, 2=return
        private static bool _meTurnNow = true;
        private static bool _roundSecondPending = false;
        private static bool _secondIsMe = false;
        private static bool _pendingUseUlt = false;
        private static bool _impactPending = false;
        private static float _impactTimer = 0f;
        private static System.Random _rng = new System.Random();

        public static void OpenFromPetScr()
        {
            _tab = 0;
            _inBattle = false;
            _battleFinished = false;
            _inspectTarget = null;
            _showLogPopup = false;
            _listPage = 0;
            _bxhPage = 0;
            _logLine = "Chon doi thu de bat dau Dau Pet 1v1!";
            BuildOpponentsList();
            RequestArenaData();
            gI().switchToMe();
        }

        private static void RequestArenaData()
        {
            try
            {
                Message m = new Message((sbyte)122);
                m.writer().writeByte((sbyte)10);
                Session_ME.gI().sendMessage(m);
                m.cleanup();
            }
            catch { }
        }

        private static void ReportBattleResult(bool won, bool isAi, string oppName, int foePetId)
        {
            if (_matchReported) return;
            _matchReported = true;
            try
            {
                Message m = new Message((sbyte)122);
                m.writer().writeByte((sbyte)11);
                m.writer().writeByte((sbyte)(won ? 1 : 0));
                m.writer().writeByte((sbyte)(isAi ? 1 : 0));
                m.writer().writeUTF(string.IsNullOrEmpty(oppName) ? "Đối Thủ" : oppName);
                m.writer().writeInt(foePetId);
                Session_ME.gI().sendMessage(m);
                m.cleanup();
            }
            catch { }
        }

        private static void RequestClaimMilestone(int idx)
        {
            try
            {
                Message m = new Message((sbyte)122);
                m.writer().writeByte((sbyte)12);
                m.writer().writeByte((sbyte)idx);
                Session_ME.gI().sendMessage(m);
                m.cleanup();
            }
            catch { }
        }

        private static bool HasClaimableMilestone()
        {
            for (int i = 0; i < _mScores.Length; i++)
            {
                if (_myArenaScore >= _mScores[i] && (_myClaimedMask & (1 << i)) == 0) return true;
            }
            return false;
        }

        private static string FmtAgo(int sec)
        {
            if (sec < 60) return sec + "s";
            if (sec < 3600) return (sec / 60) + "p";
            if (sec < 86400) return (sec / 3600) + "h";
            return (sec / 86400) + "d";
        }

        public static void OnArenaData(Message msg)
        {
            try
            {
                _serverEntries.Clear();
                int cnt = msg.reader().readByte();
                for (int i = 0; i < cnt; i++)
                {
                    ArenaEntry e = new ArenaEntry();
                    e.ownerName = msg.reader().readUTF();
                    e.petItemId = msg.reader().readInt();
                    e.heroCode = msg.reader().readInt();
                    e.petKey = msg.reader().readUTF();
                    e.petName = msg.reader().readUTF();
                    e.level = msg.reader().readInt();
                    e.tier = msg.reader().readByte();
                    e.hp = msg.reader().readLong();
                    e.atk = msg.reader().readLong();
                    e.def = msg.reader().readLong();
                    e.crit = msg.reader().readInt();
                    e.dodge = msg.reader().readInt();
                    e.acc = msg.reader().readInt();
                    e.aspd = msg.reader().readInt();
                    e.rageStart = msg.reader().readInt();
                    e.power = msg.reader().readLong();
                    e.arenaScore = msg.reader().readInt();
                    e.arenaWins = msg.reader().readInt();
                    e.isAi = false;
                    e.difficultyTag = "PVP";
                    _serverEntries.Add(e);
                }
                try
                {
                    _myArenaScore = msg.reader().readInt();
                    _myArenaWins = msg.reader().readInt();
                    _myArenaStreak = msg.reader().readInt();
                    _myClaimedMask = msg.reader().readInt();
                    _arenaHistory.Clear();
                    int logCnt = msg.reader().readByte();
                    for (int i = 0; i < logCnt; i++)
                    {
                        ArenaLogEntry lg = new ArenaLogEntry();
                        lg.opponentName = msg.reader().readUTF();
                        lg.foePetId = msg.reader().readInt();
                        lg.won = msg.reader().readBoolean();
                        lg.scoreDelta = msg.reader().readInt();
                        lg.timeAgoSec = msg.reader().readInt();
                        _arenaHistory.Add(lg);
                    }
                }
                catch { }
                BuildOpponentsList();
            }
            catch { }
        }

        private static int GetHeroCodeFromItemId(int itemId)
        {
            switch (itemId)
            {
                case 2350: return 301;
                case 2351: return 102;
                case 2352: return 101;
                case 2353: return 401;
                case 2354: return 505;
                case 2355: return 201;
                case 2356: return 202;
                case 2357: return 303;
                case 2358: return 402;
                case 2412: return 110;
                case 2413: return 210;
                case 2414: return 310;
                case 2415: return 410;
                case 2416: return 501;
                case 2417: return 510;
                case 2418: return 601;
                case 2419: return 602;
                case 2420: return 610;
                case 2421: return 801;
                case 2422: return 802;
                default: return 301;
            }
        }

        private static int GetIconIdFromPetItem(int petItemId)
        {
            if (petItemId >= 2350 && petItemId <= 2358) return 26000 + (petItemId - 2350);
            if (petItemId >= 2412 && petItemId <= 2422) return 26062 + (petItemId - 2412);
            return 26000;
        }

        private static Texture2D GetPetAvatar(int petItemId)
        {
            int iconId = GetIconIdFromPetItem(petItemId);
            Texture2D tex;
            if (_avatarCache.TryGetValue(iconId, out tex) && tex != null) return tex;
            int z = mGraphics.zoomLevel;
            if (z < 1) z = 1;
            if (z > 4) z = 4;
            tex = Resources.Load<Texture2D>("x" + z + "/SmallImage/Small" + iconId);
            if (tex == null) tex = Resources.Load<Texture2D>("x2/SmallImage/Small" + iconId);
            if (tex == null) tex = Resources.Load<Texture2D>("x1/SmallImage/Small" + iconId);
            if (tex != null) _avatarCache[iconId] = tex;
            return tex;
        }

        private static int GetHeroThemeColor(int heroCode)
        {
            switch (heroCode)
            {
                case 301: return 0xF5C542; // Ngo Khong - Vang Kim
                case 102: return 0xFF4757; // Lu Bo - Do Lua
                case 101: return 0x2ED573; // Quan Vu - Thanh Long
                case 401: return 0x1E90FF; // Gia Cat Luong - Bat Quai Lam
                case 505: return 0xC56CF0; // Cleopatra - Tim Hoang Gia
                case 201: return 0xFFA502; // Ly Tieu Long - Cam Long Quyen
                case 202: return 0x3742FA; // Sieu Nhan - Xanh Cong Ly
                case 303: return 0x9B59B6; // Nguoi Doi - Tim Dem
                case 402: return 0xFF6B81; // Cau Be Nhen
                case 110: return 0xFF6348; // Long Ky Si - Lua Rong
                case 210: return 0x7BED9F; // Gau Truc - Tre Xanh
                case 310: return 0xFF4757; // Cun Cua May - Do Mau
                case 410: return 0x70A1FF; // Cun Am Duong - Bang Lam
                case 501: return 0xFECA57; // Athena - Anh Sang Vang
                case 510: return 0x48DBFB; // Nu Hoang Bang Gia - Bang Ngoc
                case 601: return 0xE67E22; // Tuu Thon Dong Tu - Quy Hoa
                case 602: return 0x00D2D3; // Nguoi Sat - Plasma
                case 610: return 0x54A0FF; // Cho Chien Co - Khong Kich
                case 801: return 0x1DD1A1; // Chien Binh Nam - Bao Tu
                case 802: return 0xEE5253; // Phu Thuy Do - Ma Thuat Do
                default: return 0xF5C542;
            }
        }

        private static string GetUltName(int heroCode)
        {
            switch (heroCode)
            {
                case 301: return "Đại Náo Thiên Cung";
                case 102: return "Thiên Hạ Vô Song";
                case 101: return "Thanh Long Yển Nguyệt";
                case 401: return "Đông Phong Phá";
                case 505: return "Lời Nguyền Pharaoh";
                case 201: return "Loạn Vũ Côn Nhị Khúc";
                case 202: return "Chính Nghĩa Giáng Thế";
                case 303: return "Bão Gotham";
                case 402: return "Bom Nhện";
                case 110: return "Đột Kích Lửa Rồng";
                case 210: return "Búa Tre Chấn Địa";
                case 310: return "Lưỡi Cưa Địa Ngục";
                case 410: return "Sắc Lệnh";
                case 501: return "Nữ Thần Chúc Phúc";
                case 510: return "Tuyết Trắng";
                case 601: return "Bom Rượu Mạnh";
                case 602: return "Hỏa Lực Toàn Khai";
                case 610: return "Tên Lửa Tối Thượng";
                case 801: return "Bom Bào Tử";
                case 802: return "Thiên Thạch Hỗn Mang";
                default: return "Tuyệt Chiêu";
            }
        }

        private static string GetUltDesc(int heroCode)
        {
            switch (heroCode)
            {
                case 301: return "180% Công + Đánh dấu (+30% ST) + Khiên 200% Công & chặn 1 đòn";
                case 102: return "270% Công sát thương chuẩn xuyên giáp (có thể Chí Mạng) + Khiên";
                case 101: return "300% Công + Chảy máu 40% x3 lượt (HP<30% đầy Nộ +100% Công)";
                case 401: return "5 đòn x50% Công + 20% miễn ST + khởi đầu +50 Nộ";
                case 505: return "180% Công + 25% Choáng + Hồi sinh 1 lần 30% HP";
                case 201: return "350% Công + càng mất HP đánh càng mạnh (HP<30% hồi 15% x3 lượt)";
                case 202: return "220% Công + 25% Choáng + đánh thường tự hồi máu (HP<30% hồi 40%)";
                case 303: return "340% Công (+20% Crit) + trừ 40 Nộ địch + Tàng hình (+40% Công)";
                case 402: return "250% Công + 30% Choáng + 25% phản Choáng khi bị đánh";
                case 110: return "280% Công + Khiên 16% HP + 25% Choáng";
                case 210: return "210% Công + Khiên kiên cường + Đánh thường kèm 15% HP chuẩn";
                case 310: return "310% Công + Hút máu 35% (50% khi tung Tuyệt Chiêu)";
                case 410: return "300% Công + Khiên Kết Giới 30% HP + 35% Đóng Băng";
                case 501: return "Hồi 240% Công HP + Xóa khống chế + Đánh hồi máu & tăng Công";
                case 510: return "Xóa khống chế + Khiên 180% Công + Cuối lượt hồi 10% HP";
                case 601: return "300% Công + Tăng 60% ST lên địch dính khống chế/chảy máu";
                case 602: return "Liên xạ 4 phát 320% Công (+12% Crit) + Tích tầng Plasma tăng Công";
                case 610: return "Bắn loạt tên lửa 300% Công + Trừ 30 Nộ & 30% Choáng";
                case 801: return "300% Công + Hồi 10% HP tối đa sau mỗi hành động";
                case 802: return "260% Công + 35% Câm lặng trừ 35 Nộ + Hút máu 30% ST";
                default: return "Tung tuyệt chiêu gây sát thương lớn";
            }
        }

        private static string GetUltQuote(int heroCode)
        {
            switch (heroCode)
            {
                case 301: return "Lão Tôn đến đây, ăn một gậy này!";
                case 102: return "Phương Thiên Họa Kích, ai dám cản đường!";
                case 101: return "Thanh Long xuất trận, trảm tận tà ma!";
                case 401: return "Gió Đông đã nổi, Bát Quái khai trận!";
                case 505: return "Quỳ xuống trước lời nguyền sa mạc!";
                case 201: return "Ataa! Loạn vũ côn nhị khúc!";
                case 202: return "Ánh sáng công lý sẽ chiến thắng!";
                case 303: return "Bóng đêm Gotham nuốt chửng ngươi!";
                case 402: return "Dính tơ nhện rồi thì đừng hòng chạy!";
                case 110: return "Ngọn lửa rồng thiêng thiêu rụi tất cả!";
                case 210: return "Ăn một búa tre rung chuyển đất trời!";
                case 310: return "Lưỡi cưa địa ngục không tha một ai!";
                case 410: return "Sắc lệnh Âm Dương, đóng băng!";
                case 501: return "Ánh sáng trí tuệ ban phúc lành!";
                case 510: return "Bão tuyết vĩnh cửu bao phủ chiến trường!";
                case 601: return "Hồ lô Quỷ Vương, nếm mùi rượu mạnh!";
                case 602: return "Hỏa lực toàn khai, phóng toàn bộ tên lửa!";
                case 610: return "Khóa mục tiêu! Không kích tối thượng!";
                case 801: return "Bom bào tử bùng nổ!";
                case 802: return "Thiên thạch hỗn mang giáng xuống!";
                default: return "Xuất chiêu!";
            }
        }

        private static void BuildOpponentsList()
        {
            _opponents.Clear();
            string myName = (Char.myCharz() != null && Char.myCharz().cName != null) ? Char.myCharz().cName : "";

            // 1. Real server players (skip self)
            for (int i = 0; i < _serverEntries.Count; i++)
            {
                ArenaEntry e = _serverEntries[i];
                if (!string.IsNullOrEmpty(myName) && e.ownerName == myName) continue;
                _opponents.Add(e);
            }

            // 2. Smart scaling AI sparring partners (De / Ngang / Kho / Boss)
            long baseHp = System.Math.Max(600L, ZeusBattlePetScr.petHp);
            long baseAtk = System.Math.Max(70L, ZeusBattlePetScr.petAtk);
            long baseDef = System.Math.Max(30L, ZeusBattlePetScr.petDef);
            int baseLv = System.Math.Max(10, ZeusBattlePetScr.petLevel);
            int baseTier = System.Math.Max(0, ZeusBattlePetScr.petTier);

            object[][] aiSpecs = new object[][]
            {
                new object[] { "AI Tập Sự", 2358, 402, "402_Nguoi_Nhen", "Cậu Bé Nhện", 0.80, "DỄ", 0 },
                new object[] { "AI Võ Thánh", 2352, 101, "101_Quan_Vu", "Quan Vũ", 0.96, "NGANG", 0 },
                new object[] { "AI Ngọa Long", 2353, 401, "401_Gia_Cat_Luong", "Gia Cát Lượng", 1.04, "NGANG", 50 },
                new object[] { "AI Chiến Thần", 2351, 102, "102_Lu_Bo", "Lữ Bố", 1.18, "KHÓ", 20 },
                new object[] { "AI Đại Thánh", 2350, 301, "301_Ngo_Khong", "Tôn Ngộ Không", 1.32, "BOSS", 30 },
                new object[] { "AI Kỵ Sĩ Đêm", 2357, 303, "303_Cho_Doi", "Cún Người Dơi", 1.24, "KHÓ", 25 }
            };

            for (int i = 0; i < aiSpecs.Length; i++)
            {
                double mult = (double)aiSpecs[i][5];
                ArenaEntry ai = new ArenaEntry();
                ai.ownerName = (string)aiSpecs[i][0];
                ai.petItemId = (int)aiSpecs[i][1];
                ai.heroCode = (int)aiSpecs[i][2];
                ai.petKey = (string)aiSpecs[i][3];
                ai.petName = (string)aiSpecs[i][4];
                ai.level = System.Math.Max(5, (int)(baseLv * mult));
                ai.tier = System.Math.Min(4, baseTier + (mult > 1.15 ? 1 : 0));
                ai.hp = (long)(baseHp * mult);
                ai.atk = (long)(baseAtk * mult);
                ai.def = (long)(baseDef * mult);
                ai.crit = System.Math.Min(75, 12 + (int)(mult * 15));
                ai.dodge = System.Math.Min(45, 6 + (int)(mult * 6));
                ai.acc = 100;
                ai.aspd = 98 + i * 5;
                ai.rageStart = (int)aiSpecs[i][7];
                ai.power = (long)(ai.hp * 0.25 + ai.atk * 4.0 + ai.def * 2.5 + ai.crit * 35 + ai.dodge * 25 + ai.aspd * 10);
                ai.arenaScore = 100 + i * 45;
                ai.arenaWins = 3 + i * 4;
                ai.isAi = true;
                ai.difficultyTag = (string)aiSpecs[i][6];
                _opponents.Add(ai);
            }
        }

        private static void DisposeSpines()
        {
            if (_mySpine != null) { try { _mySpine.Dispose(); } catch { } _mySpine = null; }
            if (_foeSpine != null) { try { _foeSpine.Dispose(); } catch { } _foeSpine = null; }
        }

        private static void AddLog(string line)
        {
            _logLine = line;
            _battleLogs.Add("L" + _turnNum + ": " + line);
            if (_battleLogs.Count > 60) _battleLogs.RemoveAt(0);
        }

        private static void SpawnFloat(string txt, float xNorm, int colorType)
        {
            FloatTxt ft = new FloatTxt();
            ft.text = txt;
            ft.x = xNorm + (float)((_rng.NextDouble() - 0.5) * 0.14);
            ft.y = (float)(-_rng.Next(0, 14));
            ft.maxTimer = 1.15f;
            ft.timer = ft.maxTimer;
            ft.colorType = colorType;
            _floats.Add(ft);
            if (_floats.Count > 20) _floats.RemoveAt(0);
        }

        private static void SpawnParticles(float xNorm, int count, int colorHex, bool riseOnly)
        {
            for (int i = 0; i < count; i++)
            {
                if (_particles.Count >= 48) _particles.RemoveAt(0);
                VfxParticle p = new VfxParticle();
                p.x = xNorm + (float)((_rng.NextDouble() - 0.5) * 0.16);
                p.y = (float)(-_rng.Next(6, 36));
                if (riseOnly)
                {
                    p.vx = (float)((_rng.NextDouble() - 0.5) * 0.25);
                    p.vy = -(float)(26.0 + _rng.NextDouble() * 34.0);
                }
                else
                {
                    double ang = _rng.NextDouble() * 6.28318;
                    double spd = 35.0 + _rng.NextDouble() * 75.0;
                    p.vx = (float)(System.Math.Cos(ang) * spd * 0.0085);
                    p.vy = (float)(System.Math.Sin(ang) * spd);
                }
                p.size = (float)(2.5 + _rng.NextDouble() * 3.5);
                p.maxLife = (float)(0.35 + _rng.NextDouble() * 0.35);
                p.life = p.maxLife;
                p.colorHex = colorHex;
                _particles.Add(p);
            }
        }

        private static void TriggerShake(float amp, float duration)
        {
            if (amp >= _shakeAmp || _shakeTimer <= 0f)
            {
                _shakeAmp = amp;
                _shakeTimer = duration;
            }
        }

        private static void TriggerCutin(Fighter f)
        {
            _cutinName = GetUltName(f.heroCode).ToUpper();
            _cutinQuote = GetUltQuote(f.heroCode);
            _cutinPetItemId = f.petItemId;
            _cutinColorHex = GetHeroThemeColor(f.heroCode);
            _cutinTimer = 0.62f;
        }

        private static void StartBattle(ArenaEntry opp)
        {
            if (!ZeusBattlePetScr.hasActivePet || string.IsNullOrEmpty(ZeusBattlePetScr.petKey))
            {
                _logLine = "Hãy đeo Pet Chiến Đấu vào ô Pet trước khi vào Đấu Trường!";
                return;
            }

            DisposeSpines();
            _inspectTarget = null;
            _showLogPopup = false;
            _curOpponent = opp;
            _inBattle = true;
            _battleFinished = false;
            _playerWon = false;
            _matchReported = false;
            _manualUltQueued = false;
            _turnNum = 0;
            _phase = 0;
            _pendingUseUlt = false;
            _impactPending = false;
            _impactTimer = 0f;
            _stepTimer = 0.45f;
            _lastTime = -1f;
            _floats.Clear();
            _particles.Clear();
            _battleLogs.Clear();
            _bannerText = "TRẬN ĐẤU BẮT ĐẦU!";
            _bannerTimer = 1.1f;
            _cutinTimer = 0f;
            _shakeTimer = 0f;
            _ringWaveTimer = 0f;

            _me = new Fighter();
            _me.label = ZeusBattlePetScr.petName + " Lv." + ZeusBattlePetScr.petLevel;
            _me.petItemId = ZeusBattlePetScr.petItemId;
            _me.heroCode = GetHeroCodeFromItemId(ZeusBattlePetScr.petItemId);
            _me.petKey = ZeusBattlePetScr.petKey;
            _me.level = ZeusBattlePetScr.petLevel;
            _me.tier = ZeusBattlePetScr.petTier;
            _me.maxHp = System.Math.Max(200L, ZeusBattlePetScr.petHp);
            _me.hp = _me.maxHp;
            _me.displayHp = _me.maxHp;
            _me.baseAtk = System.Math.Max(20L, ZeusBattlePetScr.petAtk);
            _me.atk = _me.baseAtk;
            _me.def = System.Math.Max(5L, ZeusBattlePetScr.petDef);
            _me.crit = ZeusBattlePetScr.petCrit;
            _me.dodge = ZeusBattlePetScr.petDodge;
            _me.acc = ZeusBattlePetScr.petAcc;
            _me.aspd = System.Math.Max(50, ZeusBattlePetScr.petAspd);
            _me.rage = System.Math.Min(100, System.Math.Max(0, ZeusBattlePetScr.petRageStart));
            _me.posX = -1f;

            _foe = new Fighter();
            _foe.label = opp.petName + " Lv." + opp.level;
            _foe.petItemId = opp.petItemId;
            _foe.heroCode = opp.heroCode;
            _foe.petKey = opp.petKey;
            _foe.level = opp.level;
            _foe.tier = opp.tier;
            _foe.maxHp = System.Math.Max(200L, opp.hp);
            _foe.hp = _foe.maxHp;
            _foe.displayHp = _foe.maxHp;
            _foe.baseAtk = System.Math.Max(20L, opp.atk);
            _foe.atk = _foe.baseAtk;
            _foe.def = System.Math.Max(5L, opp.def);
            _foe.crit = opp.crit;
            _foe.dodge = opp.dodge;
            _foe.acc = opp.acc;
            _foe.aspd = System.Math.Max(50, opp.aspd);
            _foe.rage = System.Math.Min(100, System.Math.Max(0, opp.rageStart));
            _foe.posX = 1f;

            ApplyStartPassives(_me, _foe);
            ApplyStartPassives(_foe, _me);

            _mySpine = new ZeusSpinePetInstance(_me.petKey, _me.tier, 512);
            _foeSpine = new ZeusSpinePetInstance(_foe.petKey, _foe.tier, 512);

            AddLog(_me.label + " đối đầu " + _foe.label + "!");
        }

        private static void ApplyStartPassives(Fighter self, Fighter enemy)
        {
            if (self.heroCode == 301) // Ton Ngo Khong
            {
                self.blockNext = true;
                self.shield += self.atk * 2;
            }
            else if (self.heroCode == 401) // Gia Cat Luong
            {
                self.rage = System.Math.Min(100, self.rage + 50);
            }
            else if (self.heroCode == 202) // Cun Sieu Nhan: giam 25% Cong dich
            {
                enemy.atk = System.Math.Max(10L, (long)(enemy.atk * 0.75));
            }
            else if (self.heroCode == 102) // Lu Bo: khien khoi dau
            {
                self.shield += (long)(self.maxHp * 0.12);
            }
            else if (self.heroCode == 410) // Cun Am Duong: Ket Gioi 30% HP
            {
                self.shield += (long)(self.maxHp * 0.30);
            }
            else if (self.heroCode == 210) // Gau Truc: Kien Cuong
            {
                self.dmgRedTurns = 3;
                self.dmgRedPct = 25;
            }
        }

        // Phase 0: Start-of-turn HoT/Bleed/Stun check & decide Normal vs Ult (NO attack damage yet!)
        private static bool PrepareFighterTurn(bool isMe, out bool useUltOut)
        {
            useUltOut = false;
            Fighter atkF = isMe ? _me : _foe;
            Fighter defF = isMe ? _foe : _me;
            float atkX = isMe ? -0.65f : 0.65f;
            if (atkF == null || defF == null || atkF.hp <= 0 || defF.hp <= 0) return false;

            if (atkF.hotTurns > 0)
            {
                atkF.hotTurns--;
                long h = System.Math.Max(1L, (long)(atkF.maxHp * 0.15));
                atkF.hp = System.Math.Min(atkF.maxHp, atkF.hp + h);
                atkF.statHealDone += h;
                SpawnFloat("+" + FmtNum(h), atkX, 2);
                SpawnParticles(atkX, 7, 0x28C76F, true);
            }

            if (atkF.bleedTurns > 0)
            {
                atkF.bleedTurns--;
                long bd = System.Math.Max(1L, atkF.bleedDmg);
                atkF.hp = System.Math.Max(0L, atkF.hp - bd);
                defF.statDmgDealt += bd;
                SpawnFloat("CHẢY MÁU -" + FmtNum(bd), atkX, 3);
                SpawnParticles(atkX, 6, 0xE53935, false);
                if (atkF.hp <= 0)
                {
                    CheckReviveOrLowHp(atkF, atkX);
                    if (atkF.hp <= 0) { FinishBattle(!isMe); return false; }
                }
            }

            if (atkF.stunTurns > 0)
            {
                atkF.stunTurns--;
                SpawnFloat("BỊ CHOÁNG!", atkX, 3);
                AddLog(atkF.label + " bị choáng, mất lượt!");
                return false;
            }

            bool canUlt = (atkF.rage >= 100);
            if (canUlt)
            {
                if (isMe)
                {
                    if (_autoUlt || _manualUltQueued) { useUltOut = true; _manualUltQueued = false; }
                }
                else
                {
                    useUltOut = true;
                }
            }
            return true;
        }

        // Phase 2 start: Play Spine attack/skill animation at strike distance (NO damage yet!)
        private static float StartStrikeAnimation(bool isMe, bool useUlt)
        {
            Fighter atkF = isMe ? _me : _foe;
            ZeusSpinePetInstance atkSpine = isMe ? _mySpine : _foeSpine;
            if (atkF == null) return 0.9f;

            if (useUlt)
            {
                atkF.rage = 0;
                atkF.statUlts++;
                if (atkSpine != null) atkSpine.PlayAnim("Tuyet_chieu", false);
                TriggerCutin(atkF);
                float dur = (atkSpine != null && atkSpine.ActiveAnimDuration > 0.4f) ? atkSpine.ActiveAnimDuration : 1.55f;
                return (float)System.Math.Min(2.45, System.Math.Max(1.45, (double)dur + 0.10));
            }
            else
            {
                atkF.rage = System.Math.Min(100, atkF.rage + 50);
                if (atkSpine != null) atkSpine.PlayAnim("Danh_thuong", false);
                float dur = (atkSpine != null && atkSpine.ActiveAnimDuration > 0.35f) ? atkSpine.ActiveAnimDuration : 0.90f;
                return (float)System.Math.Min(1.35, System.Math.Max(0.82, (double)dur + 0.08));
            }
        }

        // Phase 2 impact moment (55% into animation): NOW apply damage, hit-flash, knockback, particles!
        private static void ApplyFighterImpact(bool isMe, bool useUlt)
        {
            Fighter atkF = isMe ? _me : _foe;
            Fighter defF = isMe ? _foe : _me;
            float atkX = isMe ? 0.36f : -0.36f;
            float defX = isMe ? 0.80f : -0.80f;
            if (atkF == null || defF == null || atkF.hp <= 0 || defF.hp <= 0) return;

            if (useUlt)
            {
                TriggerShake(5.5f, 0.32f);
                _ringWaveTimer = 0.42f;
                _ringWaveX = defX;
                _ringWaveColor = GetHeroThemeColor(atkF.heroCode);
                SpawnParticles(defX, 18, GetHeroThemeColor(atkF.heroCode), false);
            }
            else
            {
                SpawnParticles(defX, 8, 0xFFD32A, false);
            }

            ApplyDamageCore(isMe, useUlt, atkF, defF, atkX, defX);
        }

        // Instant full turn used ONLY by SkipBattleToEnd()
        private static void ExecuteFighterTurn(bool isMe)
        {
            bool useUlt;
            if (!PrepareFighterTurn(isMe, out useUlt)) return;
            Fighter atkF = isMe ? _me : _foe;
            Fighter defF = isMe ? _foe : _me;
            if (useUlt) { atkF.rage = 0; atkF.statUlts++; }
            else { atkF.rage = System.Math.Min(100, atkF.rage + 50); }
            ApplyDamageCore(isMe, useUlt, atkF, defF, isMe ? -0.65f : 0.65f, isMe ? 0.65f : -0.65f);
        }

        private static void ApplyDamageCore(bool isMe, bool useUlt, Fighter atkF, Fighter defF, float atkX, float defX)
        {
            if (atkF == null || defF == null || atkF.hp <= 0 || defF.hp <= 0) return;

            // Dynamic ATK scaling (Ly Tieu Long passive: lost 1% HP => +2% ATK; Stealth +50% ATK)
            long effAtk = atkF.atk;
            if (atkF.heroCode == 201)
            {
                double lostPct = 100.0 * (1.0 - ((double)atkF.hp / (double)System.Math.Max(1L, atkF.maxHp)));
                effAtk = (long)(effAtk * (1.0 + lostPct * 0.02));
            }
            if (atkF.stealth)
            {
                effAtk = (long)(effAtk * 1.50);
                atkF.stealth = false;
            }

            // Dodge check
            int dodgeChance = System.Math.Max(0, System.Math.Min(55, defF.dodge - (atkF.acc - 100)));
            if (!useUlt && _rng.Next(100) < dodgeChance)
            {
                defF.statDodges++;
                SpawnFloat("NÉ ĐÒN!", defX, 0);
                AddLog(defF.label + " né gọn đòn của " + atkF.label + "!");
                return;
            }

            // Block check (Ngo Khong Phap Tuong Thien Dia)
            if (defF.blockNext)
            {
                defF.blockNext = false;
                SpawnFloat("CHẶN ĐÒN!", defX, 4);
                SpawnParticles(defX, 10, 0x48DBFB, true);
                AddLog(defF.label + " kích Pháp Tướng chặn hoàn toàn đòn đánh!");
                return;
            }

            // Gia Cat Luong 20% immune
            if (defF.heroCode == 401 && _rng.Next(100) < 20)
            {
                SpawnFloat("MIỄN ST!", defX, 4);
                AddLog(defF.label + " kích Kỳ Môn Bát Trận miễn sát thương!");
                return;
            }

            // Skill multiplier & true damage
            double mult = 1.0;
            bool trueDmg = false;
            int extraCrit = 0;

            if (useUlt)
            {
                switch (atkF.heroCode)
                {
                    case 301: mult = 1.80; defF.marked = true; atkF.shield += effAtk * 2; SpawnParticles(atkX, 8, 0x48DBFB, true); break;
                    case 102: mult = 2.70; trueDmg = true; atkF.shield += (long)(atkF.maxHp * 0.10); break;
                    case 101: mult = 3.00; defF.bleedTurns = 3; defF.bleedDmg = (long)(effAtk * 0.40); break;
                    case 401: mult = 2.50; break;
                    case 505: mult = 1.80; if (_rng.Next(100) < 25) defF.stunTurns = 1; break;
                    case 201: mult = 3.50; break;
                    case 202: mult = 2.20; if (_rng.Next(100) < 25) defF.stunTurns = 1; break;
                    case 303: mult = 3.40; extraCrit = 20; defF.rage = System.Math.Max(0, defF.rage - 40); break;
                    case 402: mult = 2.50; if (_rng.Next(100) < 30) defF.stunTurns = 1; break;
                    case 110: mult = 2.80; atkF.shield += (long)(atkF.maxHp * 0.16); if (_rng.Next(100) < 25) defF.stunTurns = 1; break;
                    case 210: mult = 2.10; atkF.shield += (long)(atkF.maxHp * 0.18); atkF.dmgRedTurns = 2; atkF.dmgRedPct = 30; break;
                    case 310: mult = 3.10; break;
                    case 410: mult = 3.00; atkF.shield += (long)(atkF.maxHp * 0.25); if (_rng.Next(100) < 35) defF.stunTurns = 1; break;
                    case 501: mult = 1.60; { long h501 = effAtk * 2 + effAtk / 2; atkF.hp = System.Math.Min(atkF.maxHp, atkF.hp + h501); atkF.statHealDone += h501; SpawnFloat("+" + FmtNum(h501), atkX, 2); } break;
                    case 510: mult = 2.00; atkF.shield += (long)(effAtk * 1.8); break;
                    case 601: mult = (defF.stunTurns > 0 || defF.bleedTurns > 0) ? 4.20 : 3.00; break;
                    case 602: mult = 3.20; extraCrit = 12; atkF.atk = (long)(atkF.atk * 1.10); break;
                    case 610: mult = 3.00; defF.rage = System.Math.Max(0, defF.rage - 30); if (_rng.Next(100) < 30) defF.stunTurns = 1; break;
                    case 801: mult = 3.00; break;
                    case 802: mult = 2.60; if (_rng.Next(100) < 35) defF.rage = System.Math.Max(0, defF.rage - 35); break;
                    default: mult = 2.20; break;
                }
            }
            else
            {
                // Normal attack special passives
                if (atkF.heroCode == 303) mult = 1.80; // Bac Thay Truy Dau
                if (atkF.heroCode == 201) // Thon Quyen: hoi 15% HP da mat
                {
                    long heal = System.Math.Max(1L, (long)((atkF.maxHp - atkF.hp) * 0.15));
                    atkF.hp = System.Math.Min(atkF.maxHp, atkF.hp + heal);
                    atkF.statHealDone += heal;
                    SpawnFloat("+" + FmtNum(heal), atkX, 2);
                    SpawnParticles(atkX, 6, 0x28C76F, true);
                }
                if (atkF.heroCode == 202) // Suc Manh Sieu Cun: hoi 200% Cong
                {
                    long heal = System.Math.Max(1L, effAtk * 2);
                    atkF.hp = System.Math.Min(atkF.maxHp, atkF.hp + heal);
                    atkF.statHealDone += heal;
                    SpawnFloat("+" + FmtNum(heal), atkX, 2);
                    SpawnParticles(atkX, 6, 0x28C76F, true);
                }
                if (atkF.heroCode == 101) // Quan Vu chay mau
                {
                    defF.bleedTurns = System.Math.Max(defF.bleedTurns, 2);
                    defF.bleedDmg = System.Math.Max(defF.bleedDmg, (long)(effAtk * 0.30));
                }
            }

            // Compute raw damage
            double raw = effAtk * mult;
            if (!trueDmg)
            {
                double defRed = defF.def / (double)(defF.def + 180.0 + atkF.level * 12.0);
                raw *= (1.0 - System.Math.Min(0.65, defRed));
            }
            if (defF.marked) raw *= 1.30;
            if (defF.heroCode == 401) raw *= 0.80; // Ngoa Long -20% ST nhan
            if (defF.dmgRedTurns > 0) raw *= (1.0 - defF.dmgRedPct / 100.0);

            bool isCrit = (_rng.Next(100) < System.Math.Min(95, atkF.crit + extraCrit));
            if (isCrit)
            {
                raw *= 1.65;
                atkF.statCrits++;
                if (!useUlt) TriggerShake(3.0f, 0.18f);
                SpawnParticles(defX, 10, 0xF5C542, false);
            }

            long finalDmg = System.Math.Max(1L, (long)raw);
            atkF.statDmgDealt += finalDmg;

            // Absorb shield first
            long remain = finalDmg;
            if (defF.shield > 0)
            {
                long abs = System.Math.Min(defF.shield, remain);
                defF.shield -= abs;
                remain -= abs;
                if (abs > 0) SpawnFloat("KHIÊN -" + FmtNum(abs), defX, 4);
            }
            if (remain > 0)
            {
                defF.hp = System.Math.Max(0L, defF.hp - remain);
                defF.rage = System.Math.Min(100, defF.rage + 20);
            }

            // Hit reaction on defender
            defF.hitFlashTimer = 0.22f;
            defF.knockbackX = isMe ? 0.16f : -0.16f;

            string dmgTag = (isCrit ? "CHÍ MẠNG! -" : "-") + FmtNum(finalDmg);
            SpawnFloat(dmgTag, defX, isCrit ? 1 : (useUlt ? 3 : 0));
            AddLog(atkF.label + (useUlt ? (" tung [" + GetUltName(atkF.heroCode) + "] ") : " đánh ") + "gây " + FmtNum(finalDmg) + (isCrit ? " (CHÍ MẠNG!)" : ""));

            // Counter-stun passive (Cau Be Nhen: 25% phan choang)
            if (defF.hp > 0 && defF.heroCode == 402 && _rng.Next(100) < 25)
            {
                atkF.stunTurns = 1;
                SpawnFloat("PHẢN CHOÁNG!", atkX, 3);
            }

            // Lifesteal & post-action heal passives (310, 802, 510, 801)
            if (atkF.heroCode == 310 && finalDmg > 0)
            {
                long ls = System.Math.Min(atkF.maxHp - atkF.hp, (long)(finalDmg * (useUlt ? 0.50 : 0.35)));
                if (ls > 0) { atkF.hp += ls; atkF.statHealDone += ls; SpawnFloat("+" + FmtNum(ls), atkX, 2); }
            }
            else if (atkF.heroCode == 802 && finalDmg > 0)
            {
                long ls = System.Math.Min(atkF.maxHp - atkF.hp, (long)(finalDmg * 0.30));
                if (ls > 0) { atkF.hp += ls; atkF.statHealDone += ls; SpawnFloat("+" + FmtNum(ls), atkX, 2); }
            }
            else if (atkF.heroCode == 510 && atkF.hp > 0)
            {
                long h = System.Math.Max(1L, (long)(atkF.maxHp * 0.15));
                atkF.hp = System.Math.Min(atkF.maxHp, atkF.hp + h);
                atkF.statHealDone += h;
                SpawnFloat("+" + FmtNum(h), atkX, 2);
            }
            else if (atkF.heroCode == 801 && atkF.hp > 0)
            {
                long h = System.Math.Max(1L, (long)(atkF.maxHp * 0.10));
                atkF.hp = System.Math.Min(atkF.maxHp, atkF.hp + h);
                atkF.statHealDone += h;
                SpawnFloat("+" + FmtNum(h), atkX, 2);
            }

            // End of turn passives
            if (atkF.heroCode == 402 && _rng.Next(100) < 30)
            {
                atkF.rage = System.Math.Min(100, atkF.rage + 50);
                SpawnFloat("+50 NỘ", atkX, 1);
            }
            if (atkF.dmgRedTurns > 0) atkF.dmgRedTurns--;

            // Low-HP / Revive checks
            CheckReviveOrLowHp(defF, defX);
            if (defF.hp <= 0)
            {
                FinishBattle(isMe);
            }
        }

        private static void CheckReviveOrLowHp(Fighter f, float xPos)
        {
            if (f.hp <= 0)
            {
                if (f.heroCode == 505 && !f.usedRevive) // Cleopatra Hoi Sinh
                {
                    f.usedRevive = true;
                    f.hp = System.Math.Max(1L, (long)(f.maxHp * 0.30));
                    f.statHealDone += f.hp;
                    SpawnFloat("HỒI SINH!", xPos, 2);
                    SpawnParticles(xPos, 16, 0xC56CF0, true);
                    AddLog(f.label + " Hồi Sinh Từ Cõi Chết với 30% HP!");
                }
                return;
            }

            if (!f.usedLowHpTrigger && f.hp * 100L <= f.maxHp * 30L)
            {
                f.usedLowHpTrigger = true;
                if (f.heroCode == 101) // Quan Vu Ham Ruou
                {
                    f.stunTurns = 0;
                    f.rage = 100;
                    f.atk = f.baseAtk * 2;
                    f.aspd += 100;
                    SpawnFloat("HÂM RƯỢU +100% CÔNG!", xPos, 1);
                    SpawnParticles(xPos, 12, 0x2ED573, true);
                    AddLog(f.label + " kích Hâm Rượu: đầy Nộ, +100% Công!");
                }
                else if (f.heroCode == 201) // Ly Tieu Long
                {
                    f.hotTurns = 3;
                    SpawnFloat("MÃNH LONG QUÁ GIANG!", xPos, 2);
                    SpawnParticles(xPos, 10, 0x28C76F, true);
                }
                else if (f.heroCode == 202) // Cun Sieu Nhan Than The Thep
                {
                    long heal = (long)(f.maxHp * 0.40);
                    f.hp = System.Math.Min(f.maxHp, f.hp + heal);
                    f.statHealDone += heal;
                    f.dmgRedTurns = 3;
                    f.dmgRedPct = 50;
                    SpawnFloat("THÂN THỂ THÉP +" + FmtNum(heal), xPos, 2);
                    SpawnParticles(xPos, 12, 0x3742FA, true);
                }
                else if (f.heroCode == 303) // Cun Nguoi Doi Nguy Trang
                {
                    f.stealth = true;
                    long heal = (long)(f.maxHp * 0.20);
                    f.hp = System.Math.Min(f.maxHp, f.hp + heal);
                    f.statHealDone += heal;
                    SpawnFloat("NGỤY TRANG +50% CÔNG!", xPos, 1);
                    SpawnParticles(xPos, 12, 0x9B59B6, true);
                }
            }
        }

        private static void FinishBattle(bool won)
        {
            _battleFinished = true;
            _playerWon = won;
            _bannerText = won ? "★ CHIẾN THẮNG ★" : "✖ THẤT BẠI ✖";
            _bannerTimer = 5f;
            AddLog(won ? "CHIẾN THẮNG! Đang gửi kết quả & nhận thưởng..." : "THẤT BẠI! Hãy nâng cấp Pet hoặc đeo đồ chơi trấn phái!");
            if (_curOpponent != null) ReportBattleResult(won, _curOpponent.isAi, _curOpponent.ownerName + " (" + _curOpponent.petName + ")", _curOpponent.petItemId);
        }

        private static void StepBattleLogic(float dt)
        {
            float effDt = dt * _speedMult;

            // Smooth HP trail bars
            if (_me != null && _me.displayHp > _me.hp)
            {
                long diff = _me.displayHp - _me.hp;
                long step = System.Math.Max(1L, (long)(diff * effDt * 5.0));
                _me.displayHp = System.Math.Max(_me.hp, _me.displayHp - step);
            }
            else if (_me != null) _me.displayHp = _me.hp;

            if (_foe != null && _foe.displayHp > _foe.hp)
            {
                long diff = _foe.displayHp - _foe.hp;
                long step = System.Math.Max(1L, (long)(diff * effDt * 5.0));
                _foe.displayHp = System.Math.Max(_foe.hp, _foe.displayHp - step);
            }
            else if (_foe != null) _foe.displayHp = _foe.hp;

            // Knockback & hit flash decay
            if (_me != null)
            {
                _me.knockbackX *= (float)System.Math.Max(0.0, 1.0 - effDt * 10.0);
                if (_me.hitFlashTimer > 0f) _me.hitFlashTimer -= dt;
            }
            if (_foe != null)
            {
                _foe.knockbackX *= (float)System.Math.Max(0.0, 1.0 - effDt * 10.0);
                if (_foe.hitFlashTimer > 0f) _foe.hitFlashTimer -= dt;
            }

            // Shake, cut-in, ring wave, banner
            if (_shakeTimer > 0f) _shakeTimer -= dt;
            if (_cutinTimer > 0f) _cutinTimer -= dt;
            if (_ringWaveTimer > 0f) _ringWaveTimer -= dt;
            if (_bannerTimer > 0f) _bannerTimer -= dt;

            // Floating combat numbers
            for (int i = _floats.Count - 1; i >= 0; i--)
            {
                _floats[i].timer -= dt;
                _floats[i].y -= dt * 24f;
                if (_floats[i].timer <= 0f) _floats.RemoveAt(i);
            }

            // Particles
            for (int i = _particles.Count - 1; i >= 0; i--)
            {
                VfxParticle p = _particles[i];
                p.life -= dt;
                p.x += p.vx * dt;
                p.y += p.vy * dt;
                if (p.life <= 0f) _particles.RemoveAt(i);
            }

            if (!_inBattle || _battleFinished) return;

            // Smooth dash positions: Phase 1 (Dash In) & Phase 2 (Strike at target!) stand right in front of defender (+0.36 / -0.36)
            bool atStrike = (_phase == 1 || _phase == 2);
            float targetMe = (atStrike && _meTurnNow) ? 0.36f : -1f;
            float targetFoe = (atStrike && !_meTurnNow) ? -0.36f : 1f;
            float lerp = (float)System.Math.Min(1.0, effDt * 12.0);
            _me.posX += (targetMe - _me.posX) * lerp;
            _foe.posX += (targetFoe - _foe.posX) * lerp;

            // Delayed impact moment inside Phase 2 (damage hits ONLY after swing/skill reaches target!)
            if (_phase == 2 && _impactPending)
            {
                _impactTimer -= effDt;
                if (_impactTimer <= 0f)
                {
                    _impactPending = false;
                    ApplyFighterImpact(_meTurnNow, _pendingUseUlt);
                    if (_battleFinished) return;
                }
            }

            _stepTimer -= effDt;
            if (_stepTimer > 0f) return;

            if (_phase == 0)
            {
                if (!_roundSecondPending)
                {
                    _turnNum++;
                    if (_turnNum > 20)
                    {
                        FinishBattle(_me.hp * _foe.maxHp >= _foe.hp * _me.maxHp);
                        return;
                    }
                    bool meFirst = (_me.aspd >= _foe.aspd);
                    _meTurnNow = meFirst;
                    _secondIsMe = !meFirst;
                    _roundSecondPending = true;
                }
                else
                {
                    _meTurnNow = _secondIsMe;
                    _roundSecondPending = false;
                }

                if (!PrepareFighterTurn(_meTurnNow, out _pendingUseUlt))
                {
                    // Stunned or died to bleed -> brief pause then next turn
                    _phase = 0;
                    _stepTimer = 0.50f;
                    return;
                }

                // Phase 1: Dash in to exact strike distance with run anim (NO damage yet!)
                _phase = 1;
                ZeusSpinePetInstance curSp = _meTurnNow ? _mySpine : _foeSpine;
                if (curSp != null) curSp.PlayAnim("paobu", true);
                _stepTimer = 0.24f;
            }
            else if (_phase == 1)
            {
                // Phase 2: Play full Danh_thuong / Tuyet_chieu right in front of target; damage lands at 55% of anim!
                _phase = 2;
                float fullDur = StartStrikeAnimation(_meTurnNow, _pendingUseUlt);
                _impactPending = true;
                _impactTimer = fullDur * (_pendingUseUlt ? 0.52f : 0.56f);
                _stepTimer = fullDur;
            }
            else if (_phase == 2)
            {
                // Safety: if impact hasn't fired yet, fire before dashing back
                if (_impactPending)
                {
                    _impactPending = false;
                    ApplyFighterImpact(_meTurnNow, _pendingUseUlt);
                    if (_battleFinished) return;
                }
                // Phase 3: Dash back to home position
                _phase = 3;
                ZeusSpinePetInstance curSp = _meTurnNow ? _mySpine : _foeSpine;
                if (curSp != null) curSp.PlayAnim("paobu", true);
                _stepTimer = 0.24f;
            }
            else
            {
                // Back at home -> idle
                ZeusSpinePetInstance curSp = _meTurnNow ? _mySpine : _foeSpine;
                if (curSp != null) curSp.PlayAnim("daiji", true);
                _phase = 0;
                _stepTimer = 0.14f;
            }
        }

        private static void SkipBattleToEnd()
        {
            if (!_inBattle || _battleFinished) return;
            bool savedAuto = _autoUlt;
            _autoUlt = true;
            int guard = 0;
            while (!_battleFinished && guard < 120)
            {
                guard++;
                _turnNum++;
                if (_turnNum > 20) { FinishBattle(_me.hp * _foe.maxHp >= _foe.hp * _me.maxHp); break; }
                bool meFirst = (_me.aspd >= _foe.aspd);
                ExecuteFighterTurn(meFirst);
                if (_me.hp <= 0 || _foe.hp <= 0) { FinishBattle(_me.hp > 0); break; }
                ExecuteFighterTurn(!meFirst);
                if (_me.hp <= 0 || _foe.hp <= 0) { FinishBattle(_me.hp > 0); break; }
            }
            _autoUlt = savedAuto;
            _cutinTimer = 0f;
            _shakeTimer = 0f;
        }

        private static string FmtNum(long v)
        {
            if (v >= 1000000L) return (v / 1000000.0).ToString("0.0") + "M";
            if (v >= 10000L) return (v / 1000.0).ToString("0.0") + "K";
            return v.ToString();
        }

        private static void DrawAvatarBox(mGraphics g, int petItemId, int x, int y, int sz, int borderHex)
        {
            g.setColor(0x24160F);
            g.fillRect(x, y, sz, sz);
            if (UnityEngine.Event.current != null && UnityEngine.Event.current.type == UnityEngine.EventType.Repaint)
            {
                Texture2D tex = GetPetAvatar(petItemId);
                if (tex != null)
                {
                    int z = mGraphics.zoomLevel;
                    if (z < 1) z = 1;
                    Color prev = GUI.color;
                    GUI.color = Color.white;
                    GUI.DrawTexture(new Rect((x + 1) * z, (y + 1) * z, (sz - 2) * z, (sz - 2) * z), tex);
                    GUI.color = prev;
                }
            }
            g.setColor(borderHex);
            g.drawRect(x, y, sz, sz);
        }

        public override void update()
        {
            GameScr.gI().update();
        }

        public override void paint(mGraphics g)
        {
            GameScr.gI().paint(g);
            g.setColor(0, 0.72f);
            g.fillRect(0, 0, GameCanvas.w, GameCanvas.h);

            int pw = 460;
            int ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;

            // Sleek Thin-Border Dark Glass Frame (maximizes Colosseum viewport!)
            g.setColor(0x1B100B);
            g.fillRect(px, py, pw, ph);
            g.setColor(0xC9A24D);
            g.drawRect(px, py, pw, ph);
            g.setColor(0x141E33);
            g.fillRect(px + 1, py + 1, pw - 2, 26);
            g.setColor(0x2B3A59);
            g.fillRect(px + 1, py + 27, pw - 2, 1);

            string sub = _inBattle
                ? ("ĐẤU TRƯỜNG PET 1v1  •  Lượt " + _turnNum + "/20  •  x" + _speedMult)
                : ("ĐẤU TRƯỜNG PET  •  Điểm: " + _myArenaScore + "  •  Chuỗi: " + _myArenaStreak + "W  •  LC: " + FmtNum(ZeusBattlePetScr.petPower));
            mFont.tahoma_7b_yellow.drawString(g, sub, px + 10, py + 8, mFont.LEFT);
            g.setColor(0x3A1818);
            g.fillRect(px + pw - 24, py + 4, 20, 19);
            g.setColor(0xC94A4A);
            g.drawRect(px + pw - 24, py + 4, 20, 19);
            mFont.tahoma_7_white.drawString(g, "X", px + pw - 14, py + 8, mFont.CENTER);

            int bx = px + 8;
            int by = py + 32;
            int bw = pw - 16;
            int bh = ph - 40;

            if (_inBattle)
            {
                PaintBattleArena(g, bx, by, bw, bh);
                if (_showLogPopup) PaintLogPopup(g, px + 34, py + 38, pw - 68, ph - 58);
                return;
            }

            // 3 Clean Tabs + Back
            string mTabLbl = HasClaimableMilestone() ? "MỐC & LỊCH SỬ (!)" : "MỐC & LỊCH SỬ";
            ZeusPetUiTheme.DrawRpgBtn(g, bx, by, 108, 20, (_tab == 0 ? 1 : 0) == 1 ? ZeusPetUiTheme.BTN_CRIMSON : ZeusPetUiTheme.BTN_WOOD, "ĐẤU PET 1v1", (_tab == 0 ? 1 : 0) == 1);
            ZeusPetUiTheme.DrawRpgBtn(g, bx + 112, by, 108, 20, (_tab == 1 ? 1 : 0) == 1 ? ZeusPetUiTheme.BTN_CRIMSON : ZeusPetUiTheme.BTN_WOOD, "BXH TOP PET", (_tab == 1 ? 1 : 0) == 1);
            ZeusPetUiTheme.DrawRpgBtn(g, bx + 224, by, 134, 20, (_tab == 2 ? 1 : 0) == 1 ? ZeusPetUiTheme.BTN_CRIMSON : ZeusPetUiTheme.BTN_WOOD, mTabLbl, (_tab == 2 ? 1 : 0) == 1);
            ZeusPetUiTheme.DrawRpgBtn(g, bx + bw - 78, by, 78, 20, (0) == 1 ? ZeusPetUiTheme.BTN_CRIMSON : ZeusPetUiTheme.BTN_WOOD, "QUAY LẠI", (0) == 1);

            int listY = by + 24;
            int listH = bh - 24;
            g.setColor(0x1B100B);
            g.fillRect(bx, listY, bw, listH);
            g.setColor(0xD4AF37);
            g.drawRect(bx, listY, bw, listH);

            if (_tab == 0)
            {
                int perPage = 4;
                int totalPages = System.Math.Max(1, (_opponents.Count + perPage - 1) / perPage);
                if (_listPage >= totalPages) _listPage = totalPages - 1;
                if (_listPage < 0) _listPage = 0;

                int start = _listPage * perPage;
                int end = System.Math.Min(_opponents.Count, start + perPage);
                int ry = listY + 5;
                for (int i = start; i < end; i++)
                {
                    ArenaEntry e = _opponents[i];
                    g.setColor(e.isAi ? 0x152038 : 0x261E14);
                    g.fillRect(bx + 6, ry, bw - 12, 33);
                    g.setColor(e.isAi ? 0x4A6491 : 0xF5C542);
                    g.drawRect(bx + 6, ry, bw - 12, 33);

                    DrawAvatarBox(g, e.petItemId, bx + 10, ry + 3, 27, GetHeroThemeColor(e.heroCode));

                    string tag = "[" + (string.IsNullOrEmpty(e.difficultyTag) ? (e.isAi ? "AI" : "PVP") : e.difficultyTag) + "] ";
                    mFont.tahoma_7b_yellow.drawString(g, tag + e.petName + " Lv." + e.level + " (+" + e.tier + ")", bx + 42, ry + 3, mFont.LEFT);
                    mFont.tahoma_7_white.drawString(g, e.ownerName + " • LC:" + FmtNum(e.power) + " • HP:" + FmtNum(e.hp) + " • Tốc:" + e.aspd, bx + 42, ry + 17, mFont.LEFT);

                    ZeusPetUiTheme.DrawRpgBtn(g, bx + bw - 108, ry + 6, 42, 21, (0) == 1 ? ZeusPetUiTheme.BTN_CRIMSON : ZeusPetUiTheme.BTN_WOOD, "SOI", (0) == 1);
                    ZeusPetUiTheme.DrawRpgBtn(g, bx + bw - 62, ry + 6, 52, 21, (1) == 1 ? ZeusPetUiTheme.BTN_CRIMSON : ZeusPetUiTheme.BTN_WOOD, "ĐẤU", (1) == 1);
                    ry += 35;
                }
                if (totalPages > 1)
                {
                    ZeusPetUiTheme.DrawRpgBtn(g, bx + 8, listY + listH - 21, 62, 18, (0) == 1 ? ZeusPetUiTheme.BTN_CRIMSON : ZeusPetUiTheme.BTN_WOOD, "< TRƯỚC", (0) == 1);
                    mFont.tahoma_7_yellow.drawString(g, "Trang " + (_listPage + 1) + " / " + totalPages, bx + bw / 2, listY + listH - 18, mFont.CENTER);
                    ZeusPetUiTheme.DrawRpgBtn(g, bx + bw - 70, listY + listH - 21, 62, 18, (0) == 1 ? ZeusPetUiTheme.BTN_CRIMSON : ZeusPetUiTheme.BTN_WOOD, "SAU >", (0) == 1);
                }
            }
            else if (_tab == 1)
            {
                // BXH TOP PET
                mFont.tahoma_7b_yellow.drawString(g, "TOP", bx + 16, listY + 5, mFont.CENTER);
                mFont.tahoma_7b_yellow.drawString(g, "CHỦ NHÂN & PET", bx + 54, listY + 5, mFont.LEFT);
                mFont.tahoma_7b_yellow.drawString(g, "LỰC CHIẾN", bx + 220, listY + 5, mFont.LEFT);
                mFont.tahoma_7b_yellow.drawString(g, "ĐIỂM", bx + 318, listY + 5, mFont.RIGHT);
                g.setColor(0x8C6239);
                g.fillRect(bx + 6, listY + 18, bw - 12, 1);

                if (_serverEntries.Count == 0)
                {
                    mFont.tahoma_7_white.drawString(g, "Đang tải BXH Top Pet từ máy chủ...", bx + bw / 2, listY + 64, mFont.CENTER);
                }
                else
                {
                    int perBxh = 6;
                    int totalBxhPages = System.Math.Max(1, (_serverEntries.Count + perBxh - 1) / perBxh);
                    if (_bxhPage >= totalBxhPages) _bxhPage = totalBxhPages - 1;
                    int st = _bxhPage * perBxh;
                    int en = System.Math.Min(_serverEntries.Count, st + perBxh);
                    int ry = listY + 22;
                    for (int i = st; i < en; i++)
                    {
                        ArenaEntry e = _serverEntries[i];
                        g.setColor((i % 2 == 0) ? 0x2B1B14 : 0x21140E);
                        g.fillRect(bx + 6, ry, bw - 12, 20);
                        mFont rFont = (i == 0) ? mFont.tahoma_7b_yellow : (i <= 2 ? mFont.tahoma_7_yellow : mFont.tahoma_7_white);
                        rFont.drawString(g, "#" + (i + 1), bx + 16, ry + 4, mFont.CENTER);
                        DrawAvatarBox(g, e.petItemId, bx + 30, ry + 1, 18, GetHeroThemeColor(e.heroCode));
                        rFont.drawString(g, e.ownerName + " (" + e.petName + " +" + e.tier + ")", bx + 54, ry + 4, mFont.LEFT);
                        mFont.tahoma_7_green.drawString(g, FmtNum(e.power), bx + 220, ry + 4, mFont.LEFT);
                        mFont.tahoma_7_white.drawString(g, e.arenaScore + " (" + e.arenaWins + "W)", bx + 318, ry + 4, mFont.RIGHT);
                        ZeusPetUiTheme.DrawRpgBtn(g, bx + bw - 56, ry + 2, 46, 16, (1) == 1 ? ZeusPetUiTheme.BTN_CRIMSON : ZeusPetUiTheme.BTN_WOOD, "ĐẤU", (1) == 1);
                        ry += 21;
                    }
                    if (totalBxhPages > 1)
                    {
                        ZeusPetUiTheme.DrawRpgBtn(g, bx + 8, listY + listH - 20, 56, 17, (0) == 1 ? ZeusPetUiTheme.BTN_CRIMSON : ZeusPetUiTheme.BTN_WOOD, "< TRƯỚC", (0) == 1);
                        mFont.tahoma_7_yellow.drawString(g, "Trang " + (_bxhPage + 1) + "/" + totalBxhPages, bx + bw / 2, listY + listH - 17, mFont.CENTER);
                        ZeusPetUiTheme.DrawRpgBtn(g, bx + bw - 64, listY + listH - 20, 56, 17, (0) == 1 ? ZeusPetUiTheme.BTN_CRIMSON : ZeusPetUiTheme.BTN_WOOD, "SAU >", (0) == 1);
                    }
                }
            }

            else
            {
                PaintMilestonesAndHistoryTab(g, bx, listY, bw, listH);
            }

            if (_inspectTarget != null)
            {
                PaintInspectPopup(g, px + 30, py + 34, pw - 60, ph - 50, _inspectTarget);
            }
        }

        private static void PaintMilestonesAndHistoryTab(mGraphics g, int bx, int listY, int bw, int listH)
        {
            int colW = (bw - 18) / 2;
            int lx = bx + 6;
            int rx = lx + colW + 6;
            int cy = listY + 5;
            int ch = listH - 10;

            // Left Card: 5 Arena Score Milestones
            g.setColor(0x291911);
            g.fillRect(lx, cy, colW, ch);
            g.setColor(0x7A5533);
            g.drawRect(lx, cy, colW, ch);
            mFont.tahoma_7b_yellow.drawString(g, "MỐC ĐIỂM (" + _myArenaScore + "đ • " + _myArenaWins + "W)", lx + 6, cy + 5, mFont.LEFT);

            int ry = cy + 21;
            for (int i = 0; i < _mScores.Length; i++)
            {
                bool claimed = ((_myClaimedMask & (1 << i)) != 0);
                bool canClaim = (!claimed && _myArenaScore >= _mScores[i]);
                g.setColor(canClaim ? 0x1A3D2F : 0x1E120C);
                g.fillRect(lx + 4, ry, colW - 8, 26);
                g.setColor(canClaim ? 0x28C76F : 0x7A5533);
                g.drawRect(lx + 4, ry, colW - 8, 26);

                mFont.tahoma_7b_yellow.drawString(g, "Mốc " + _mScores[i] + " điểm", lx + 9, ry + 2, mFont.LEFT);
                mFont.tahoma_7_white.drawString(g, "+" + _mFood[i] + " Thịt, +" + _mStone[i] + " Đá ĐP", lx + 9, ry + 13, mFont.LEFT);

                int btnX = lx + colW - 58;
                int btnY = ry + 4;
                int btnBg = claimed ? 0x1B2436 : (canClaim ? 0x226B44 : 0x161F30);
                int btnBd = claimed ? 0x3B4B6B : (canClaim ? 0xF5C542 : 0x2F3F5E);
                string btnTxt = claimed ? "ĐÃ NHẬN" : (canClaim ? "NHẬN" : "CHƯA ĐỦ");
                g.setColor(btnBg);
                g.fillRect(btnX, btnY, 50, 18);
                g.setColor(btnBd);
                g.drawRect(btnX, btnY, 50, 18);
                (canClaim ? mFont.tahoma_7b_yellow : mFont.tahoma_7_grey).drawString(g, btnTxt, btnX + 25, btnY + 3, mFont.CENTER);
                ry += 29;
            }

            // Right Card: Last 8 Arena Match Logs + Win Streak info
            g.setColor(0x291911);
            g.fillRect(rx, cy, colW, ch);
            g.setColor(0x7A5533);
            g.drawRect(rx, cy, colW, ch);
            mFont.tahoma_7b_yellow.drawString(g, "LỊCH SỬ ĐẤU (" + _arenaHistory.Count + "/8)", rx + 6, cy + 5, mFont.LEFT);
            mFont.tahoma_7_green.drawString(g, "Chuỗi: " + _myArenaStreak + "W", rx + colW - 6, cy + 5, mFont.RIGHT);

            int hy = cy + 21;
            if (_arenaHistory.Count == 0)
            {
                mFont.tahoma_7_grey.drawString(g, "Chưa có trận đấu nào được ghi nhận.", rx + colW / 2, cy + 68, mFont.CENTER);
            }
            else
            {
                for (int i = 0; i < _arenaHistory.Count && i < 8; i++)
                {
                    ArenaLogEntry lg = _arenaHistory[i];
                    g.setColor((i % 2 == 0) ? 0x152036 : 0x101829);
                    g.fillRect(rx + 4, hy, colW - 8, 16);
                    (lg.won ? mFont.tahoma_7_green : mFont.tahoma_7b_red).drawString(g, lg.won ? "[T]" : "[B]", rx + 7, hy + 2, mFont.LEFT);
                    string nm = lg.opponentName ?? "Đối thủ";
                    if (nm.Length > 18) nm = nm.Substring(0, 16) + "..";
                    mFont.tahoma_7_white.drawString(g, nm, rx + 26, hy + 2, mFont.LEFT);
                    string sc = lg.won ? ("+" + lg.scoreDelta + "đ") : "0đ";
                    (lg.won ? mFont.tahoma_7_yellow : mFont.tahoma_7_grey).drawString(g, sc + " • " + FmtAgo(lg.timeAgoSec), rx + colW - 7, hy + 2, mFont.RIGHT);
                    hy += 17;
                }
            }
            mFont.tahoma_7_yellow.drawString(g, "Chuỗi >=3 thắng: +5đ & +1 Đá ĐP/trận!", rx + colW / 2, cy + ch - 14, mFont.CENTER);
        }

        private static void PaintInspectPopup(mGraphics g, int x, int y, int w, int h, ArenaEntry opp)
        {
            g.setColor(0, 0.72f);
            g.fillRect(0, 0, GameCanvas.w, GameCanvas.h);
            g.setColor(0x0E1526);
            g.fillRect(x, y, w, h);
            g.setColor(0xF5C542);
            g.drawRect(x, y, w, h);
            g.drawRect(x + 2, y + 2, w - 4, h - 4);

            mFont.tahoma_7b_yellow.drawString(g, "SO SÁNH CHỈ SỐ TRƯỚC TRẬN", x + w / 2, y + 7, mFont.CENTER);

            // Header: My Pet vs Opponent
            DrawAvatarBox(g, ZeusBattlePetScr.petItemId, x + 12, y + 24, 30, 0x28C76F);
            mFont.tahoma_7b_yellow.drawString(g, ZeusBattlePetScr.petName, x + 46, y + 25, mFont.LEFT);
            mFont.tahoma_7_green.drawString(g, "LC: " + FmtNum(ZeusBattlePetScr.petPower), x + 46, y + 38, mFont.LEFT);

            mFont.tahoma_7b_red.drawString(g, "VS", x + w / 2, y + 31, mFont.CENTER);

            DrawAvatarBox(g, opp.petItemId, x + w - 42, y + 24, 30, 0xE53935);
            mFont.tahoma_7b_yellow.drawString(g, opp.petName, x + w - 46, y + 25, mFont.RIGHT);
            mFont.tahoma_7_yellow.drawString(g, "LC: " + FmtNum(opp.power), x + w - 46, y + 38, mFont.RIGHT);

            // 8 Stats comparison table (2 columns x 4 rows)
            int sy = y + 60;
            g.setColor(0x141F36);
            g.fillRect(x + 10, sy, w - 20, 74);
            g.setColor(0x3B4E73);
            g.drawRect(x + 10, sy, w - 20, 74);

            PaintCompareRow(g, x + 16, sy + 5, 162, "HP", FmtNum(ZeusBattlePetScr.petHp), FmtNum(opp.hp), ZeusBattlePetScr.petHp >= opp.hp);
            PaintCompareRow(g, x + w / 2 + 6, sy + 5, 162, "Công", FmtNum(ZeusBattlePetScr.petAtk), FmtNum(opp.atk), ZeusBattlePetScr.petAtk >= opp.atk);

            PaintCompareRow(g, x + 16, sy + 22, 162, "Giáp", FmtNum(ZeusBattlePetScr.petDef), FmtNum(opp.def), ZeusBattlePetScr.petDef >= opp.def);
            PaintCompareRow(g, x + w / 2 + 6, sy + 22, 162, "Tốc", ZeusBattlePetScr.petAspd.ToString(), opp.aspd.ToString(), ZeusBattlePetScr.petAspd >= opp.aspd);

            PaintCompareRow(g, x + 16, sy + 39, 162, "Crit", ZeusBattlePetScr.petCrit + "%", opp.crit + "%", ZeusBattlePetScr.petCrit >= opp.crit);
            PaintCompareRow(g, x + w / 2 + 6, sy + 39, 162, "Né", ZeusBattlePetScr.petDodge + "%", opp.dodge + "%", ZeusBattlePetScr.petDodge >= opp.dodge);

            PaintCompareRow(g, x + 16, sy + 56, 162, "C.Xác", ZeusBattlePetScr.petAcc + "%", opp.acc + "%", ZeusBattlePetScr.petAcc >= opp.acc);
            PaintCompareRow(g, x + w / 2 + 6, sy + 56, 162, "Nộ đầu", ZeusBattlePetScr.petRageStart.ToString(), opp.rageStart.ToString(), ZeusBattlePetScr.petRageStart >= opp.rageStart);

            // Enemy Ultimate info
            int uy = sy + 80;
            mFont.tahoma_7b_yellow.drawString(g, "Tuyệt chiêu địch: " + GetUltName(opp.heroCode), x + 12, uy, mFont.LEFT);
            mFont.tahoma_7_white.drawString(g, GetUltDesc(opp.heroCode), x + 12, uy + 13, mFont.LEFT);

            // Buttons
            ZeusPetUiTheme.DrawRpgBtn(g, x + w / 2 - 102, y + h - 28, 96, 22, (1) == 1 ? ZeusPetUiTheme.BTN_CRIMSON : ZeusPetUiTheme.BTN_WOOD, "THÁCH ĐẤU", (1) == 1);
            ZeusPetUiTheme.DrawRpgBtn(g, x + w / 2 + 6, y + h - 28, 96, 22, (0) == 1 ? ZeusPetUiTheme.BTN_CRIMSON : ZeusPetUiTheme.BTN_WOOD, "ĐÓNG LẠI", (0) == 1);
        }

        private static void PaintCompareRow(mGraphics g, int x, int y, int w, string stat, string myVal, string foeVal, bool meHigher)
        {
            mFont.tahoma_7_white.drawString(g, stat + ":", x, y, mFont.LEFT);
            (meHigher ? mFont.tahoma_7_green : mFont.tahoma_7b_red).drawString(g, myVal, x + 46, y, mFont.LEFT);
            mFont.tahoma_7_white.drawString(g, "vs", x + 100, y, mFont.CENTER);
            mFont.tahoma_7_yellow.drawString(g, foeVal, x + w - 4, y, mFont.RIGHT);
        }

        private static void PaintLogPopup(mGraphics g, int x, int y, int w, int h)
        {
            g.setColor(0, 0.72f);
            g.fillRect(0, 0, GameCanvas.w, GameCanvas.h);
            g.setColor(0x0D1322);
            g.fillRect(x, y, w, h);
            g.setColor(0xF5C542);
            g.drawRect(x, y, w, h);
            mFont.tahoma_7b_yellow.drawString(g, "NHẬT KÝ CHIẾN ĐẤU (" + _battleLogs.Count + " pha)", x + w / 2, y + 7, mFont.CENTER);

            int maxLines = 10;
            int start = System.Math.Max(0, _battleLogs.Count - maxLines - _logScroll);
            int end = System.Math.Min(_battleLogs.Count, start + maxLines);
            int ly = y + 26;
            for (int i = start; i < end; i++)
            {
                string ln = _battleLogs[i];
                if (ln.Length > 58) ln = ln.Substring(0, 56) + "..";
                mFont f = ln.Contains("CHÍ MẠNG") ? mFont.tahoma_7b_yellow : (ln.Contains("CHIẾN THẮNG") ? mFont.tahoma_7_green : mFont.tahoma_7_white);
                f.drawString(g, ln, x + 10, ly, mFont.LEFT);
                ly += 15;
            }
            ZeusPetUiTheme.DrawRpgBtn(g, x + w / 2 - 48, y + h - 26, 96, 20, (0) == 1 ? ZeusPetUiTheme.BTN_CRIMSON : ZeusPetUiTheme.BTN_WOOD, "ĐÓNG LOG", (0) == 1);
        }

        private static void PaintBattleArena(mGraphics g, int bx, int by, int bw, int bh)
        {
            float now = Time.realtimeSinceStartup;
            float dt = (_lastTime < 0f) ? 0.016f : (float)System.Math.Min(0.05, System.Math.Max(0.001, (double)(now - _lastTime)));
            _lastTime = now;
            StepBattleLogic(dt);

            // Screen shake offset
            int sx = 0, sy = 0;
            if (_shakeTimer > 0f)
            {
                sx = (int)((_rng.NextDouble() * 2.0 - 1.0) * _shakeAmp);
                sy = (int)((_rng.NextDouble() * 2.0 - 1.0) * _shakeAmp);
            }

            int ax = bx + sx;
            int ay = by + sy;

            // Illustrated Royal Colosseum Arena Stage (fallback to drawn stage if texture missing)
            Texture2D bgTex = GetArenaBg();
            if (bgTex != null)
            {
                g.setColor(0x0A1020);
                g.fillRect(ax, ay, bw, bh);
                if (UnityEngine.Event.current != null && UnityEngine.Event.current.type == UnityEngine.EventType.Repaint)
                {
                    int zBg = mGraphics.zoomLevel;
                    if (zBg < 1) zBg = 1;
                    Color prevBg = GUI.color;
                    GUI.color = Color.white;
                    GUI.DrawTexture(new Rect((ax + 1) * zBg, (ay + 1) * zBg, (bw - 2) * zBg, (bh - 28) * zBg), bgTex, ScaleMode.StretchToFill);
                    GUI.color = prevBg;
                }
                // Subtle dark top strip behind HUD so HP/Rage bars are ultra readable
                g.setColor(0, 0.42f);
                g.fillRect(ax + 1, ay + 1, bw - 2, 42);
            }
            else
            {
                g.setColor(0x0A1020);
                g.fillRect(ax, ay, bw, bh);
                g.setColor(0x111D38);
                g.fillRect(ax + 2, ay + 2, bw - 4, 88);
                g.setColor(0x1D2D4F);
                g.fillRect(ax + 2, ay + 112, bw - 4, 52);
                g.setColor(0xD4AF37);
                g.fillRect(ax + 2, ay + 112, bw - 4, 2);
            }

            g.setColor(0xD4AF37);
            g.drawRect(ax, ay, bw, bh);

            // Top HUD: My Pet vs Enemy Pet (Avatar + HP + Trail + Shield + Rage + Status Badges)
            PaintFighterHud(g, _me, ax + 6, ay + 4, 172, true);
            PaintFighterHud(g, _foe, ax + bw - 178, ay + 4, 172, false);

            // Center VS + Turn badge
            g.setColor(0x182138);
            g.fillRect(ax + bw / 2 - 18, ay + 6, 36, 26);
            g.setColor(0xF5C542);
            g.drawRect(ax + bw / 2 - 18, ay + 6, 36, 26);
            mFont.tahoma_7b_red.drawString(g, "VS", ax + bw / 2, ay + 8, mFont.CENTER);
            mFont.tahoma_7_yellow.drawString(g, "L" + _turnNum, ax + bw / 2, ay + 19, mFont.CENTER);

            // Soft radial oval ground shadows on the Colosseum stone floor
            int centerX = ax + bw / 2;
            int groundY = ay + 160;
            if (UnityEngine.Event.current != null && UnityEngine.Event.current.type == UnityEngine.EventType.Repaint)
            {
                Texture2D shTex = GetShadowTex();
                int zSh = mGraphics.zoomLevel;
                if (zSh < 1) zSh = 1;
                Color prevSh = GUI.color;
                GUI.color = Color.white;
                if (_me != null)
                {
                    float mx = centerX + (_me.posX + _me.knockbackX) * 90f;
                    GUI.DrawTexture(new Rect((mx - 24f) * zSh, (groundY - 6f) * zSh, 48f * zSh, 12f * zSh), shTex);
                }
                if (_foe != null)
                {
                    float fx = centerX + (_foe.posX + _foe.knockbackX) * 90f;
                    GUI.DrawTexture(new Rect((fx - 24f) * zSh, (groundY - 6f) * zSh, 48f * zSh, 12f * zSh), shTex);
                }
                GUI.color = prevSh;
            }

            // Ultimate VFX rendered cleanly by Spine 3.8 (no crude rectangle ring)

            // Render both Spine Pets live at 60 FPS!
            if (UnityEngine.Event.current != null && UnityEngine.Event.current.type == UnityEngine.EventType.Repaint)
            {
                int zoom = mGraphics.zoomLevel;
                if (zoom < 1) zoom = 1;
                Color prev = GUI.color;

                // Step both Spines first, then draw defender behind attacker so Ultimate VFX renders fully in front!
                if (_mySpine != null && _mySpine.IsReady && _me != null) _mySpine.StepAndRender(dt * _speedMult, false);
                if (_foeSpine != null && _foeSpine.IsReady && _foe != null) _foeSpine.StepAndRender(dt * _speedMult, true);

                for (int pass = 0; pass < 2; pass++)
                {
                    bool drawMe = (_meTurnNow && (_phase == 1 || _phase == 2)) ? (pass == 1) : (pass == 0);
                    ZeusSpinePetInstance sp = drawMe ? _mySpine : _foeSpine;
                    Fighter f = drawMe ? _me : _foe;
                    if (sp == null || !sp.IsReady || f == null) continue;
                    float mult = sp.RenderScaleMult;
                    float drawSz = 116f * mult;
                    float footFrac = sp.FootFrac;
                    float fx = centerX + (f.posX + f.knockbackX) * 86f;
                    if (f.hitFlashTimer > 0f) GUI.color = new Color(1f, 0.45f, 0.45f, 1f);
                    else if (f.stealth) GUI.color = new Color(0.8f, 0.75f, 1f, 0.55f);
                    else GUI.color = Color.white;
                    GUI.DrawTexture(new Rect((fx - drawSz * 0.5f) * zoom, (groundY - drawSz * footFrac) * zoom, drawSz * zoom, drawSz * zoom), sp.Texture);
                }
                GUI.color = prev;
            }

            // Soft circular glow sparks (zero sharp squares)
            if (_particles.Count > 0 && UnityEngine.Event.current != null && UnityEngine.Event.current.type == UnityEngine.EventType.Repaint)
            {
                Texture2D spTex = GetSparkTex();
                if (spTex != null)
                {
                    int zP = mGraphics.zoomLevel;
                    if (zP < 1) zP = 1;
                    Color prevP = GUI.color;
                    for (int i = 0; i < _particles.Count; i++)
                    {
                        VfxParticle p = _particles[i];
                        float frac = System.Math.Max(0f, System.Math.Min(1f, p.life / p.maxLife));
                        float pxp = centerX + p.x * 115f;
                        float pyp = groundY - 26 + p.y;
                        float psz = System.Math.Max(3f, p.size * 1.8f * frac);
                        float cr = ((p.colorHex >> 16) & 0xFF) / 255f;
                        float cg = ((p.colorHex >> 8) & 0xFF) / 255f;
                        float cb = (p.colorHex & 0xFF) / 255f;
                        GUI.color = new Color(cr, cg, cb, frac * 0.85f);
                        GUI.DrawTexture(new Rect((pxp - psz * 0.5f) * zP, (pyp - psz * 0.5f) * zP, psz * zP, psz * zP), spTex);
                    }
                    GUI.color = prevP;
                }
            }

            // Stun indicator overhead
            if (_me != null && _me.stunTurns > 0)
                mFont.tahoma_7b_yellow.drawString(g, "✦ CHOÁNG ✦", centerX + (int)(_me.posX * 90f), groundY - 82, mFont.CENTER);
            if (_foe != null && _foe.stunTurns > 0)
                mFont.tahoma_7b_yellow.drawString(g, "✦ CHOÁNG ✦", centerX + (int)(_foe.posX * 90f), groundY - 82, mFont.CENTER);

            // Floating combat numbers
            for (int i = 0; i < _floats.Count; i++)
            {
                FloatTxt ft = _floats[i];
                int fx = centerX + (int)(ft.x * 125f);
                int fy = ay + 84 + (int)ft.y;
                mFont fnt = (ft.colorType == 1) ? mFont.tahoma_7b_yellow
                    : (ft.colorType == 2 ? mFont.tahoma_7_green
                    : (ft.colorType == 3 ? mFont.tahoma_7b_red : mFont.tahoma_7_white));
                fnt.drawString(g, ft.text, fx, fy, mFont.CENTER);
            }

            // Clean floating Ultimate Skill Title (no rectangle banner box)
            if (_cutinTimer > 0f && !_battleFinished)
            {
                int cy = ay + 44;
                mFont.tahoma_7b_yellow.drawString(g, "✦ " + _cutinName + " ✦", ax + bw / 2, cy, mFont.CENTER, mFont.tahoma_7b_dark);
                if (!string.IsNullOrEmpty(_cutinQuote))
                    mFont.tahoma_7_white.drawString(g, _cutinQuote, ax + bw / 2, cy + 12, mFont.CENTER, mFont.tahoma_7b_dark);
            }

            // Bottom Controls Bar
            g.setColor(0x090D18);
            g.fillRect(bx + 2, by + bh - 28, bw - 4, 26);

            if (!_battleFinished)
            {
                // Manual Ultimate button when in Manual mode and Rage == 100
                bool ultReady = (!_autoUlt && _me != null && _me.rage >= 100);
                if (ultReady)
                {
                    ZeusPetUiTheme.DrawRpgBtn(g, bx + 6, by + bh - 25, 118, 20, (1) == 1 ? ZeusPetUiTheme.BTN_CRIMSON : ZeusPetUiTheme.BTN_WOOD, "★ TUNG NỘ 100% ★", (1) == 1);
                }
                else
                {
                    string shortLog = _logLine;
                    if (shortLog.Length > 28) shortLog = shortLog.Substring(0, 26) + "..";
                    mFont.tahoma_7_white.drawString(g, shortLog, bx + 8, by + bh - 20, mFont.LEFT);
                }

                ZeusPetUiTheme.DrawRpgBtn(g, bx + bw - 196, by + bh - 25, 42, 20, (_autoUlt ? 2 : 0) == 1 ? ZeusPetUiTheme.BTN_CRIMSON : ZeusPetUiTheme.BTN_WOOD, _autoUlt ? "AUTO" : "TAY", (_autoUlt ? 2 : 0) == 1);
                ZeusPetUiTheme.DrawRpgBtn(g, bx + bw - 150, by + bh - 25, 34, 20, (_speedMult > 1 ? 1 : 0) == 1 ? ZeusPetUiTheme.BTN_CRIMSON : ZeusPetUiTheme.BTN_WOOD, "x" + _speedMult, (_speedMult > 1 ? 1 : 0) == 1);
                ZeusPetUiTheme.DrawRpgBtn(g, bx + bw - 112, by + bh - 25, 48, 20, (0) == 1 ? ZeusPetUiTheme.BTN_CRIMSON : ZeusPetUiTheme.BTN_WOOD, "LOG", (0) == 1);
                ZeusPetUiTheme.DrawRpgBtn(g, bx + bw - 60, by + bh - 25, 54, 20, (0) == 1 ? ZeusPetUiTheme.BTN_CRIMSON : ZeusPetUiTheme.BTN_WOOD, "BỎ QUA", (0) == 1);
            }
            else
            {
                // Victory / Defeat Detailed Summary Modal
                PaintVictoryModal(g, bx + 20, by + 30, bw - 40, bh - 40);
            }
        }

        private static void PaintVictoryModal(mGraphics g, int x, int y, int w, int h)
        {
            g.setColor(0, 0.72f);
            g.fillRect(x - 16, y - 24, w + 32, h + 34);
            g.setColor(0x0E1528);
            g.fillRect(x, y, w, h);
            g.setColor(_playerWon ? 0x28C76F : 0xE53935);
            g.drawRect(x, y, w, h);
            g.drawRect(x + 2, y + 2, w - 4, h - 4);

            mFont titleF = _playerWon ? mFont.tahoma_7b_yellow : mFont.tahoma_7b_red;
            titleF.drawString(g, _playerWon ? "★ CHIẾN THẮNG ĐẤU TRƯỜNG ★" : "✖ THẤT BẠI - CỐ GẮNG LẦN SAU ✖", x + w / 2, y + 7, mFont.CENTER);
            mFont.tahoma_7_white.drawString(g, "Tổng số lượt: " + _turnNum + "  •  " + (_playerWon ? ("+" + (_curOpponent != null && _curOpponent.isAi ? "15" : "25") + " điểm BXH & +1 Thịt Nướng") : "Không mất điểm BXH"), x + w / 2, y + 21, mFont.CENTER);

            // Two-column combat summary
            int sy = y + 36;
            g.setColor(0x141F36);
            g.fillRect(x + 8, sy, w - 16, 78);
            g.setColor(0x3B4E73);
            g.drawRect(x + 8, sy, w - 16, 78);

            int col1 = x + 16;
            int col2 = x + w / 2 + 8;
            mFont.tahoma_7_green.drawString(g, "PET CỦA BẠN", col1, sy + 4, mFont.LEFT);
            mFont.tahoma_7_yellow.drawString(g, "ĐỐI THỦ", col2, sy + 4, mFont.LEFT);

            if (_me != null && _foe != null)
            {
                mFont.tahoma_7_white.drawString(g, "Sát thương: " + FmtNum(_me.statDmgDealt), col1, sy + 18, mFont.LEFT);
                mFont.tahoma_7_white.drawString(g, "Sát thương: " + FmtNum(_foe.statDmgDealt), col2, sy + 18, mFont.LEFT);

                mFont.tahoma_7_white.drawString(g, "HP đã hồi: " + FmtNum(_me.statHealDone), col1, sy + 32, mFont.LEFT);
                mFont.tahoma_7_white.drawString(g, "HP đã hồi: " + FmtNum(_foe.statHealDone), col2, sy + 32, mFont.LEFT);

                mFont.tahoma_7_white.drawString(g, "Chí mạng: " + _me.statCrits + "  •  Né: " + _me.statDodges, col1, sy + 46, mFont.LEFT);
                mFont.tahoma_7_white.drawString(g, "Chí mạng: " + _foe.statCrits + "  •  Né: " + _foe.statDodges, col2, sy + 46, mFont.LEFT);

                mFont.tahoma_7_white.drawString(g, "Tuyệt chiêu: " + _me.statUlts + " lần", col1, sy + 60, mFont.LEFT);
                mFont.tahoma_7_white.drawString(g, "Tuyệt chiêu: " + _foe.statUlts + " lần", col2, sy + 60, mFont.LEFT);
            }

            // 3 Action Buttons
            int btnY = y + h - 27;
            ZeusPetUiTheme.DrawRpgBtn(g, x + 14, btnY, 96, 21, (2) == 1 ? ZeusPetUiTheme.BTN_CRIMSON : ZeusPetUiTheme.BTN_WOOD, "ĐẤU LẠI", (2) == 1);
            ZeusPetUiTheme.DrawRpgBtn(g, x + w / 2 - 48, btnY, 96, 21, (0) == 1 ? ZeusPetUiTheme.BTN_CRIMSON : ZeusPetUiTheme.BTN_WOOD, "NHẬT KÝ", (0) == 1);
            ZeusPetUiTheme.DrawRpgBtn(g, x + w - 110, btnY, 96, 21, (1) == 1 ? ZeusPetUiTheme.BTN_CRIMSON : ZeusPetUiTheme.BTN_WOOD, "VỀ SẢNH", (1) == 1);
        }

        private static void PaintFighterHud(mGraphics g, Fighter f, int x, int y, int w, bool isLeft)
        {
            if (f == null) return;
            int avSz = 28;
            int avX = isLeft ? x : (x + w - avSz);
            int barX = isLeft ? (x + avSz + 4) : x;
            int barW = w - avSz - 4;

            DrawAvatarBox(g, f.petItemId, avX, y, avSz, GetHeroThemeColor(f.heroCode));
            mFont.tahoma_7b_yellow.drawString(g, f.label, isLeft ? barX : (barX + barW), y - 1, isLeft ? mFont.LEFT : mFont.RIGHT);

            // HP bar with smooth yellow damage trail + cyan shield overlay
            int hy = y + 11;
            g.setColor(0x161B28);
            g.fillRect(barX, hy, barW, 10);

            int trailW = (int)((barW - 2) * System.Math.Min(1.0, System.Math.Max(0.0, (double)f.displayHp / (double)System.Math.Max(1L, f.maxHp))));
            if (trailW > 0)
            {
                g.setColor(0xF6B93B);
                g.fillRect(barX + 1, hy + 1, trailW, 8);
            }
            int hpW = (int)((barW - 2) * System.Math.Min(1.0, System.Math.Max(0.0, (double)f.hp / (double)System.Math.Max(1L, f.maxHp))));
            if (hpW > 0)
            {
                g.setColor(isLeft ? 0x28C76F : 0xE53935);
                g.fillRect(barX + 1, hy + 1, hpW, 8);
            }
            if (f.shield > 0)
            {
                int shW = (int)((barW - 2) * System.Math.Min(1.0, (double)f.shield / (double)System.Math.Max(1L, f.maxHp)));
                if (shW > 0)
                {
                    g.setColor(0x48DBFB);
                    g.fillRect(barX + 1, hy + 1, shW, 3);
                }
            }
            g.setColor(0xD4AF37);
            g.drawRect(barX, hy, barW, 10);
            string hpTxt = FmtNum(f.hp) + (f.shield > 0 ? ("+" + FmtNum(f.shield)) : ("/" + FmtNum(f.maxHp)));
            mFont.tahoma_7_white.drawString(g, hpTxt, barX + barW / 2, hy, mFont.CENTER);

            // Rage bar (0..100)
            int ry = hy + 12;
            g.setColor(0x161B28);
            g.fillRect(barX, ry, barW, 6);
            int rW = (int)((barW - 2) * System.Math.Min(1.0, System.Math.Max(0.0, f.rage / 100.0)));
            if (rW > 0)
            {
                g.setColor(f.rage >= 100 ? 0xFFEAA7 : 0xF5B041);
                g.fillRect(barX + 1, ry + 1, rW, 4);
            }
            g.setColor(0x8C7335);
            g.drawRect(barX, ry, barW, 6);

            // Buff / Debuff badges right below Rage bar
            string badges = "";
            if (f.shield > 0) badges += "[KHIÊN] ";
            if (f.stunTurns > 0) badges += "[CHOÁNG] ";
            if (f.bleedTurns > 0) badges += "[MÁU] ";
            if (f.blockNext) badges += "[CHẶN] ";
            if (f.marked) badges += "[DẤU] ";
            if (f.stealth) badges += "[ẨN] ";
            if (f.dmgRedTurns > 0) badges += "[GIÁP] ";
            if (f.hotTurns > 0) badges += "[HỒI] ";
            if (badges.Length > 0)
            {
                mFont.tahoma_7_yellow.drawString(g, badges.Trim(), isLeft ? x : (x + w), ry + 8, isLeft ? mFont.LEFT : mFont.RIGHT);
            }
        }

        public override void updateKey()
        {
            int pw = 460;
            int ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;
            int bx = px + 8;
            int by = py + 32;
            int bw = pw - 16;
            int bh = ph - 40;

            if (GameCanvas.keyPressed[15])
            {
                GameCanvas.clearKeyPressed();
                if (_showLogPopup) { _showLogPopup = false; return; }
                if (_inspectTarget != null) { _inspectTarget = null; return; }
                if (_inBattle) { _inBattle = false; DisposeSpines(); return; }
                DisposeSpines();
                ZeusBattlePetScr.gI().switchToMe();
                return;
            }

            if (!GameCanvas.isPointerJustRelease) return;

            // Log popup buttons
            if (_showLogPopup)
            {
                int lx = px + 34, ly = py + 38, lw = pw - 68, lh = ph - 58;
                if (GameCanvas.isPointerHoldIn(lx + lw / 2 - 48, ly + lh - 26, 96, 20) || !GameCanvas.isPointerHoldIn(lx, ly, lw, lh))
                {
                    _showLogPopup = false;
                    GameCanvas.clearAllPointerEvent();
                    return;
                }
                return;
            }

            // Inspect popup buttons
            if (_inspectTarget != null)
            {
                int ix = px + 30, iy = py + 34, iw = pw - 60, ih = ph - 50;
                if (GameCanvas.isPointerHoldIn(ix + iw / 2 - 102, iy + ih - 28, 96, 22))
                {
                    ArenaEntry t = _inspectTarget;
                    _inspectTarget = null;
                    StartBattle(t);
                    GameCanvas.clearAllPointerEvent();
                    return;
                }
                if (GameCanvas.isPointerHoldIn(ix + iw / 2 + 6, iy + ih - 28, 96, 22) || !GameCanvas.isPointerHoldIn(ix, iy, iw, ih))
                {
                    _inspectTarget = null;
                    GameCanvas.clearAllPointerEvent();
                    return;
                }
                return;
            }

            // Close X button
            if (GameCanvas.isPointerHoldIn(px + pw - 36, py + 4, 34, 34))
            {
                _inBattle = false;
                DisposeSpines();
                ZeusBattlePetScr.gI().switchToMe();
                GameCanvas.clearAllPointerEvent();
                return;
            }

            if (_inBattle)
            {
                if (!_battleFinished)
                {
                    // Manual Ult button
                    if (!_autoUlt && _me != null && _me.rage >= 100 && GameCanvas.isPointerHoldIn(bx + 6, by + bh - 25, 118, 20))
                    {
                        _manualUltQueued = true;
                        AddLog("Đã nạp lệnh TUNG TUYỆT CHIÊU ở lượt tiếp theo!");
                        GameCanvas.clearAllPointerEvent();
                        return;
                    }
                    // AUTO / TAY
                    if (GameCanvas.isPointerHoldIn(bx + bw - 196, by + bh - 25, 42, 20))
                    {
                        _autoUlt = !_autoUlt;
                        GameCanvas.clearAllPointerEvent();
                        return;
                    }
                    // x1 / x2 / x3
                    if (GameCanvas.isPointerHoldIn(bx + bw - 150, by + bh - 25, 34, 20))
                    {
                        _speedMult = (_speedMult >= 3) ? 1 : (_speedMult + 1);
                        GameCanvas.clearAllPointerEvent();
                        return;
                    }
                    // LOG
                    if (GameCanvas.isPointerHoldIn(bx + bw - 112, by + bh - 25, 48, 20))
                    {
                        _showLogPopup = true;
                        _logScroll = 0;
                        GameCanvas.clearAllPointerEvent();
                        return;
                    }
                    // BO QUA
                    if (GameCanvas.isPointerHoldIn(bx + bw - 60, by + bh - 25, 54, 20))
                    {
                        SkipBattleToEnd();
                        GameCanvas.clearAllPointerEvent();
                        return;
                    }
                }
                else
                {
                    int mx = bx + 20, my = by + 30, mw = bw - 40, mh = bh - 40;
                    int btnY = my + mh - 27;
                    if (GameCanvas.isPointerHoldIn(mx + 14, btnY, 96, 21) && _curOpponent != null)
                    {
                        StartBattle(_curOpponent);
                        GameCanvas.clearAllPointerEvent();
                        return;
                    }
                    if (GameCanvas.isPointerHoldIn(mx + mw / 2 - 48, btnY, 96, 21))
                    {
                        _showLogPopup = true;
                        _logScroll = 0;
                        GameCanvas.clearAllPointerEvent();
                        return;
                    }
                    if (GameCanvas.isPointerHoldIn(mx + mw - 110, btnY, 96, 21))
                    {
                        _inBattle = false;
                        DisposeSpines();
                        RequestArenaData();
                        GameCanvas.clearAllPointerEvent();
                        return;
                    }
                }
                return;
            }

            // 3 Tabs + Back
            if (GameCanvas.isPointerHoldIn(bx, by, 108, 20))
            {
                _tab = 0;
                GameCanvas.clearAllPointerEvent();
                return;
            }
            if (GameCanvas.isPointerHoldIn(bx + 112, by, 108, 20))
            {
                _tab = 1;
                RequestArenaData();
                GameCanvas.clearAllPointerEvent();
                return;
            }
            if (GameCanvas.isPointerHoldIn(bx + 224, by, 134, 20))
            {
                _tab = 2;
                RequestArenaData();
                GameCanvas.clearAllPointerEvent();
                return;
            }
            if (GameCanvas.isPointerHoldIn(bx + bw - 78, by, 78, 20))
            {
                DisposeSpines();
                ZeusBattlePetScr.gI().switchToMe();
                GameCanvas.clearAllPointerEvent();
                return;
            }

            int listY = by + 24;
            int listH = bh - 24;

            if (_tab == 0)
            {
                int perPage = 4;
                int totalPages = System.Math.Max(1, (_opponents.Count + perPage - 1) / perPage);

                if (totalPages > 1 && GameCanvas.isPointerHoldIn(bx + 8, listY + listH - 21, 62, 18))
                {
                    if (_listPage > 0) _listPage--;
                    GameCanvas.clearAllPointerEvent();
                    return;
                }
                if (totalPages > 1 && GameCanvas.isPointerHoldIn(bx + bw - 70, listY + listH - 21, 62, 18))
                {
                    if (_listPage < totalPages - 1) _listPage++;
                    GameCanvas.clearAllPointerEvent();
                    return;
                }

                int start = _listPage * perPage;
                int end = System.Math.Min(_opponents.Count, start + perPage);
                int ry = listY + 5;
                for (int i = start; i < end; i++)
                {
                    if (GameCanvas.isPointerHoldIn(bx + bw - 108, ry + 6, 42, 21))
                    {
                        _inspectTarget = _opponents[i];
                        GameCanvas.clearAllPointerEvent();
                        return;
                    }
                    if (GameCanvas.isPointerHoldIn(bx + bw - 62, ry + 6, 52, 21))
                    {
                        StartBattle(_opponents[i]);
                        GameCanvas.clearAllPointerEvent();
                        return;
                    }
                    ry += 35;
                }
            }
            else if (_tab == 1)
            {
                int perBxh = 6;
                int totalBxhPages = System.Math.Max(1, (_serverEntries.Count + perBxh - 1) / perBxh);
                if (totalBxhPages > 1 && GameCanvas.isPointerHoldIn(bx + 8, listY + listH - 20, 56, 17))
                {
                    if (_bxhPage > 0) _bxhPage--;
                    GameCanvas.clearAllPointerEvent();
                    return;
                }
                if (totalBxhPages > 1 && GameCanvas.isPointerHoldIn(bx + bw - 64, listY + listH - 20, 56, 17))
                {
                    if (_bxhPage < totalBxhPages - 1) _bxhPage++;
                    GameCanvas.clearAllPointerEvent();
                    return;
                }
                int st = _bxhPage * perBxh;
                int en = System.Math.Min(_serverEntries.Count, st + perBxh);
                int ry = listY + 22;
                for (int i = st; i < en; i++)
                {
                    if (GameCanvas.isPointerHoldIn(bx + bw - 56, ry + 2, 46, 16))
                    {
                        _inspectTarget = _serverEntries[i];
                        GameCanvas.clearAllPointerEvent();
                        return;
                    }
                    ry += 21;
                }
            }
            else
            {
                int colW = (bw - 18) / 2;
                int lx = bx + 6;
                int cy = listY + 5;
                int ry = cy + 21;
                for (int i = 0; i < _mScores.Length; i++)
                {
                    bool claimed = ((_myClaimedMask & (1 << i)) != 0);
                    bool canClaim = (!claimed && _myArenaScore >= _mScores[i]);
                    if (canClaim && GameCanvas.isPointerHoldIn(lx + colW - 58, ry + 4, 50, 18))
                    {
                        RequestClaimMilestone(i);
                        GameCanvas.clearAllPointerEvent();
                        return;
                    }
                    ry += 29;
                }
            }
        }
    }
}

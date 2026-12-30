using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game1
{

// Dau Truong Pet 1v1 (Spine 60 FPS theo luot chuan XDogs) + BXH Top Luc Chien Pet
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
    }

    private class Fighter
    {
        public string label;
        public int heroCode;
        public string petKey;
        public int tier;
        public long maxHp, hp, shield;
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
        public float posX; // -1 = home left, +1 = home right
    }

    private class FloatTxt
    {
        public string text;
        public float x, y, timer;
        public int colorType; // 0=white, 1=yellow(crit), 2=green(heal), 3=red(skill/status)
    }

    // State
    private static int _tab = 0; // 0 = Dau 1v1, 1 = BXH Pet
    private static bool _inBattle = false;
    private static bool _battleFinished = false;
    private static bool _playerWon = false;
    private static int _speedMult = 1; // 1 or 2
    private static int _turnNum = 0;
    private static int _listPage = 0;
    private static bool _matchReported = false;
    private static string _bannerText = "";
    private static float _bannerTimer = 0f;
    private static string _logLine = "Chon doi thu de bat dau Dau Pet 1v1!";

    private static readonly List<ArenaEntry> _serverEntries = new List<ArenaEntry>();
    private static readonly List<ArenaEntry> _opponents = new List<ArenaEntry>();
    private static readonly List<FloatTxt> _floats = new List<FloatTxt>();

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
    private static System.Random _rng = new System.Random();

    public static void OpenFromPetScr()
    {
        _tab = 0;
        _inBattle = false;
        _battleFinished = false;
        _listPage = 0;
        _logLine = "Chon doi thu de bat dau Dau Pet 1v1!";
        BuildOpponentsList();
        RequestArenaData();
        gI().switchToMe();
    }

    private static void RequestArenaData()
    {
        try
        {
            Message m = new Message(122);
            m.writer().writeByte(10);
            Session_ME.gI().sendMessage(m);
            m.cleanup();
        }
        catch { }
    }

    private static void ReportBattleResult(bool won, bool isAi)
    {
        if (_matchReported) return;
        _matchReported = true;
        try
        {
            Message m = new Message(122);
            m.writer().writeByte(11);
            m.writer().writeBoolean(won);
            m.writer().writeBoolean(isAi);
            Session_ME.gI().sendMessage(m);
            m.cleanup();
        }
        catch { }
    }

    public static void OnArenaData(Message msg)
    {
        try
        {
            int cnt = msg.reader().readByte();
            _serverEntries.Clear();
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
                _serverEntries.Add(e);
            }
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
            default: return 301;
        }
    }

    private static string GetSkillNameByHero(int h)
    {
        switch (h)
        {
            case 301: return "ĐẠI NÁO THIÊN CUNG!";
            case 102: return "THIÊN HẠ VÔ SONG!";
            case 101: return "THANH LONG YỂN NGUYỆT!";
            case 401: return "ĐÔNG PHONG PHÁ!";
            case 505: return "LỜI NGUYỀN PHARAOH!";
            case 201: return "LOẠN VŨ CÔN NHỊ KHÚC!";
            case 202: return "CHÍNH NGHĨA GIÁNG THẾ!";
            case 303: return "BÃO GOTHAM!";
            case 402: return "BOM NHỆN!";
            default: return "TUYỆT CHIÊU!";
        }
    }

    private static void BuildOpponentsList()
    {
        _opponents.Clear();
        string myName = (Char.myCharz() != null && Char.myCharz().cName != null) ? Char.myCharz().cName : "";
        for (int i = 0; i < _serverEntries.Count; i++)
        {
            if (_serverEntries[i].ownerName != myName)
                _opponents.Add(_serverEntries[i]);
        }

        // Luon co san cac Chien Than AI (scaled theo luc chien Pet cua minh) de test & luyen tap ngay!
        long refHp = System.Math.Max(200L, ZeusBattlePetScr.petHp);
        long refAtk = System.Math.Max(20L, ZeusBattlePetScr.petAtk);
        long refDef = System.Math.Max(10L, ZeusBattlePetScr.petDef);
        int refLv = System.Math.Max(1, ZeusBattlePetScr.petLevel);
        int refTier = System.Math.Max(0, ZeusBattlePetScr.petTier);

        string[,] aiDefs = new string[,] {
            { "AI Tập Sự", "201_Kungfu_Dai_Hiep", "Lý Tiểu Long", "201", "85" },
            { "AI Siêu Anh Hùng", "202_Sieu_Nhan", "Cún Siêu Nhân", "202", "95" },
            { "AI Bóng Đêm", "303_Cho_Doi", "Cún Người Dơi", "303", "100" },
            { "AI Tơ Nhện", "402_Nguoi_Nhen", "Cậu Bé Nhện", "402", "102" },
            { "AI Võ Thánh", "101_Quan_Vu", "Võ Thánh Quan Vũ", "101", "108" },
            { "AI Quân Sư", "401_Gia_Cat_Luong", "Quân Sư Gia Cát", "401", "110" },
            { "AI Nữ Hoàng", "505_Cleopatra", "Nữ Hoàng Cleopatra", "505", "112" },
            { "AI Chiến Thần", "102_Lu_Bo", "Chiến Thần Lữ Bố", "102", "118" },
            { "AI Đại Thánh", "301_Ngo_Khong", "Tôn Ngộ Không", "301", "122" }
        };

        for (int i = 0; i < aiDefs.GetLength(0); i++)
        {
            int pct = int.Parse(aiDefs[i, 4]);
            ArenaEntry ai = new ArenaEntry();
            ai.ownerName = aiDefs[i, 0];
            ai.petKey = aiDefs[i, 1];
            ai.petName = aiDefs[i, 2];
            ai.heroCode = int.Parse(aiDefs[i, 3]);
            ai.level = refLv;
            ai.tier = System.Math.Min(3, refTier);
            ai.hp = System.Math.Max(180L, (refHp * pct) / 100L);
            ai.atk = System.Math.Max(18L, (refAtk * pct) / 100L);
            ai.def = System.Math.Max(8L, (refDef * pct) / 100L);
            ai.crit = System.Math.Max(5, ZeusBattlePetScr.petCrit);
            ai.dodge = System.Math.Max(3, ZeusBattlePetScr.petDodge);
            ai.acc = System.Math.Max(95, ZeusBattlePetScr.petAcc);
            ai.aspd = System.Math.Max(95, ZeusBattlePetScr.petAspd + (pct - 100) / 3);
            ai.rageStart = 0;
            ai.power = System.Math.Max(1000L, (ZeusBattlePetScr.petPower * pct) / 100L);
            ai.arenaScore = 1000 + i * 50;
            ai.arenaWins = i * 2;
            ai.isAi = true;
            _opponents.Add(ai);
        }
    }

    private static void DisposeSpines()
    {
        if (_mySpine != null) { _mySpine.Dispose(); _mySpine = null; }
        if (_foeSpine != null) { _foeSpine.Dispose(); _foeSpine = null; }
    }

    private static void StartBattle(ArenaEntry opp)
    {
        DisposeSpines();
        _curOpponent = opp;
        _inBattle = true;
        _battleFinished = false;
        _playerWon = false;
        _matchReported = false;
        _turnNum = 0;
        _phase = 0;
        _stepTimer = 0.65f;
        _roundSecondPending = false;
        _bannerText = "BẮT ĐẦU ĐẤU PET!";
        _bannerTimer = 1.2f;
        _floats.Clear();

        _me = new Fighter();
        _me.label = ZeusBattlePetScr.petName;
        _me.heroCode = GetHeroCodeFromItemId(ZeusBattlePetScr.petItemId);
        _me.petKey = ZeusBattlePetScr.petKey;
        _me.tier = ZeusBattlePetScr.petTier;
        _me.maxHp = System.Math.Max(200L, ZeusBattlePetScr.petHp);
        _me.hp = _me.maxHp;
        _me.baseAtk = System.Math.Max(20L, ZeusBattlePetScr.petAtk);
        _me.atk = _me.baseAtk;
        _me.def = System.Math.Max(10L, ZeusBattlePetScr.petDef);
        _me.crit = ZeusBattlePetScr.petCrit;
        _me.dodge = ZeusBattlePetScr.petDodge;
        _me.acc = ZeusBattlePetScr.petAcc;
        _me.aspd = ZeusBattlePetScr.petAspd;
        _me.rage = System.Math.Min(100, System.Math.Max(0, ZeusBattlePetScr.petRageStart));
        _me.posX = -1f;

        _foe = new Fighter();
        _foe.label = opp.petName;
        _foe.heroCode = opp.heroCode;
        _foe.petKey = opp.petKey;
        _foe.tier = opp.tier;
        _foe.maxHp = System.Math.Max(200L, opp.hp);
        _foe.hp = _foe.maxHp;
        _foe.baseAtk = System.Math.Max(20L, opp.atk);
        _foe.atk = _foe.baseAtk;
        _foe.def = System.Math.Max(10L, opp.def);
        _foe.crit = opp.crit;
        _foe.dodge = opp.dodge;
        _foe.acc = opp.acc;
        _foe.aspd = opp.aspd;
        _foe.rage = System.Math.Min(100, System.Math.Max(0, opp.rageStart));
        _foe.posX = 1f;

        // Cun Sieu Nhan passive: -25% enemy Atk while alive
        if (_me.heroCode == 202) _foe.atk = System.Math.Max(10L, (_foe.atk * 75L) / 100L);
        if (_foe.heroCode == 202) _me.atk = System.Math.Max(10L, (_me.atk * 75L) / 100L);

        _mySpine = new ZeusSpinePetInstance(_me.petKey, _me.tier, 320);
        _foeSpine = new ZeusSpinePetInstance(_foe.petKey, _foe.tier, 320);
        _logLine = _me.label + " VS " + _foe.label + " (" + opp.ownerName + ")";
    }

    private static void AddFloat(bool onMe, string txt, int colType)
    {
        FloatTxt ft = new FloatTxt();
        ft.text = txt;
        ft.x = onMe ? -0.55f : 0.55f;
        ft.y = 0f;
        ft.timer = 1.15f;
        ft.colorType = colType;
        _floats.Add(ft);
    }

    private static void ApplyStartOfTurnPassives(Fighter f, Fighter enemy, bool isMe)
    {
        // Gia Cat Luong: +50 No dau luot
        if (f.heroCode == 401)
        {
            f.rage = System.Math.Min(100, f.rage + 50);
            AddFloat(isMe, "+50 Nộ", 1);
        }
        // Cun Nguoi Doi: Tang hinh + hoi 20% HP dau luot (moi 2 luot)
        if (f.heroCode == 303 && _turnNum % 2 == 1)
        {
            f.stealth = true;
            long h = System.Math.Max(10L, (f.maxHp * 20L) / 100L);
            f.hp = System.Math.Min(f.maxHp, f.hp + h);
            AddFloat(isMe, "Tàng hình +" + FmtNum(h), 2);
        }
        // Ngo Khong: danh dau dich (+30% ST nhan)
        if (f.heroCode == 301) enemy.marked = true;

        // HoT (Ly Tieu Long Manh Long Qua Giang)
        if (f.hotTurns > 0)
        {
            f.hotTurns--;
            long h = System.Math.Max(10L, (f.maxHp * 15L) / 100L);
            f.hp = System.Math.Min(f.maxHp, f.hp + h);
            AddFloat(isMe, "+" + FmtNum(h) + " HP", 2);
        }

        // Bleed (Quan Vu Chay Mau)
        if (f.bleedTurns > 0 && f.bleedDmg > 0)
        {
            f.bleedTurns--;
            DealDamage(enemy, f, !isMe, f.bleedDmg, true, false, "Chảy máu");
        }
        if (f.dmgRedTurns > 0) f.dmgRedTurns--;
    }

    private static void CheckLowHpTriggers(Fighter f, bool isMe)
    {
        if (f.hp <= 0 || f.usedLowHpTrigger) return;
        if (f.hp * 100L >= f.maxHp * 30L) return;

        if (f.heroCode == 101) // Quan Vu: Ham Ruou
        {
            f.usedLowHpTrigger = true;
            f.stunTurns = 0;
            f.rage = 100;
            f.atk = f.atk * 2L;
            f.aspd += 100;
            AddFloat(isMe, "HÂM RƯỢU! +100% CÔNG", 1);
            _logLine = f.label + " kích Hâm Rượu: Đầy Nộ +100% Công!";
        }
        else if (f.heroCode == 201) // Ly Tieu Long: Manh Long Qua Giang
        {
            f.usedLowHpTrigger = true;
            f.hotTurns = 3;
            AddFloat(isMe, "MÃNH LONG QUÁ GIANG!", 2);
        }
        else if (f.heroCode == 202) // Cun Sieu Nhan: Than The Thep
        {
            f.usedLowHpTrigger = true;
            long h = (f.maxHp * 40L) / 100L;
            f.hp = System.Math.Min(f.maxHp, f.hp + h);
            f.dmgRedTurns = 3;
            f.dmgRedPct = 50;
            AddFloat(isMe, "THÂN THỂ THÉP +" + FmtNum(h), 2);
        }
    }

    private static void DealDamage(Fighter att, Fighter def, bool attIsMe, long rawDmg, bool trueDmg, bool canCrit, string tag)
    {
        bool defIsMe = !attIsMe;
        if (def.hp <= 0) return;

        // Ngo Khong Bua Ho Than: chan 1 don
        if (def.blockNext && !trueDmg)
        {
            def.blockNext = false;
            AddFloat(defIsMe, "CHẶN ĐÒN!", 2);
            return;
        }
        // Gia Cat Luong Ky Mon Bat Tran: 20% mien nhiem ST
        if (def.heroCode == 401 && _rng.Next(100) < 20)
        {
            AddFloat(defIsMe, "BÁT TRẬN MIỄN ST!", 2);
            return;
        }

        // Dodge check
        int hitChance = System.Math.Min(100, System.Math.Max(35, att.acc - def.dodge));
        if (!trueDmg && _rng.Next(100) >= hitChance)
        {
            AddFloat(defIsMe, "NÉ TRÁNH!", 0);
            return;
        }

        long dmg = rawDmg;
        if (!trueDmg)
        {
            double defFactor = 100.0 / (100.0 + def.def * 0.85);
            dmg = (long)(dmg * defFactor);
        }
        if (def.marked) dmg = (dmg * 130L) / 100L;
        if (def.dmgRedTurns > 0 && def.dmgRedPct > 0) dmg = (dmg * (100 - def.dmgRedPct)) / 100L;
        if (def.heroCode == 401) dmg = (dmg * 80L) / 100L; // Ngoa Long -20% ST

        bool isCrit = false;
        if (canCrit)
        {
            int cRate = att.crit + ((att.heroCode == 303 && tag == "SKILL") ? 30 : 0);
            if (_rng.Next(100) < System.Math.Min(95, cRate))
            {
                isCrit = true;
                double cMult = 1.65 + (att.heroCode == 303 ? att.crit * 0.005 : 0.0);
                dmg = (long)(dmg * cMult);
            }
        }
        if (dmg < 1L) dmg = 1L;

        // Absorb by shield first
        if (def.shield > 0)
        {
            if (def.shield >= dmg)
            {
                def.shield -= dmg;
                AddFloat(defIsMe, "Khiên -" + FmtNum(dmg), 0);
                return;
            }
            else
            {
                dmg -= def.shield;
                def.shield = 0;
            }
        }

        def.hp -= dmg;
        if (def.hp < 0) def.hp = 0;

        // PvP Rage gain when losing HP (+20 No)
        def.rage = System.Math.Min(100, def.rage + 20);
        AddFloat(defIsMe, (isCrit ? "CRIT -" : "-") + FmtNum(dmg), isCrit ? 1 : (trueDmg ? 3 : 0));

        // Cau Be Nhen Phuc Kich: bi danh 25% phan Choang
        if (def.heroCode == 402 && def.hp > 0 && _rng.Next(100) < 25)
        {
            att.stunTurns = 1;
            AddFloat(attIsMe, "PHẢN CHOÁNG!", 3);
        }

        CheckLowHpTriggers(def, defIsMe);

        // Cleopatra Hoi Sinh 1 lan voi 30% HP!
        if (def.hp <= 0 && def.heroCode == 505 && !def.usedRevive)
        {
            def.usedRevive = true;
            def.hp = System.Math.Max(50L, (def.maxHp * 30L) / 100L);
            AddFloat(defIsMe, "HỒI SINH +30% HP!", 2);
            _logLine = def.label + " kích Hồi Sinh Từ Cõi Chết!";
        }
    }

    private static void ExecuteFighterTurn(bool attIsMe)
    {
        Fighter att = attIsMe ? _me : _foe;
        Fighter def = attIsMe ? _foe : _me;
        ZeusSpinePetInstance sp = attIsMe ? _mySpine : _foeSpine;

        if (att.hp <= 0 || def.hp <= 0) return;

        ApplyStartOfTurnPassives(att, def, attIsMe);
        if (att.hp <= 0 || def.hp <= 0) return;

        if (att.stunTurns > 0)
        {
            att.stunTurns--;
            AddFloat(attIsMe, "BỊ CHOÁNG!", 3);
            _logLine = att.label + " bị Choáng, mất lượt!";
            return;
        }

        // Ly Tieu Long Tiet Quyen Dao: mat 1% HP tang 2% Cong
        long effAtk = att.atk;
        if (att.heroCode == 201)
        {
            long lostPct = ((att.maxHp - att.hp) * 100L) / System.Math.Max(1L, att.maxHp);
            effAtk = (att.atk * (100L + lostPct * 2L)) / 100L;
        }
        if (att.stealth)
        {
            effAtk = (effAtk * 150L) / 100L;
            att.stealth = false;
        }

        bool useSkill = (att.rage >= 100);
        if (useSkill)
        {
            att.rage = 0;
            if (sp != null) sp.PlayAnim("Tuyet_chieu", false);
            _bannerText = att.label + ": " + GetSkillNameByHero(att.heroCode);
            _bannerTimer = 1.1f;

            long mult = 220;
            bool isTrue = false;
            switch (att.heroCode)
            {
                case 301: mult = 180; att.blockNext = true; att.shield += effAtk * 2L; break;
                case 102: mult = 270; isTrue = true; att.shield += effAtk; break;
                case 101: mult = 300; def.bleedTurns = 3; def.bleedDmg = (effAtk * 40L) / 100L; break;
                case 401: mult = 250; break;
                case 505: mult = 180; if (_rng.Next(100) < 20) { def.stunTurns = 1; AddFloat(!attIsMe, "CHOÁNG!", 3); } break;
                case 201: mult = 350; break;
                case 202: mult = 220; if (_rng.Next(100) < 25) { def.stunTurns = 1; AddFloat(!attIsMe, "CHOÁNG!", 3); } break;
                case 303: mult = 500; def.rage = System.Math.Max(0, def.rage - 50); AddFloat(!attIsMe, "-50 Nộ", 3); break;
                case 402: mult = 250; if (_rng.Next(100) < 30) { def.stunTurns = 1; AddFloat(!attIsMe, "CHOÁNG!", 3); } break;
            }
            long raw = (effAtk * mult) / 100L;
            DealDamage(att, def, attIsMe, raw, isTrue, true, "SKILL");
            _logLine = att.label + " tung " + GetSkillNameByHero(att.heroCode);
        }
        else
        {
            if (sp != null) sp.PlayAnim("Danh_thuong", false);
            att.rage = System.Math.Min(100, att.rage + 35); // Tich No khi danh thuong PvP
            long mult = (att.heroCode == 303) ? 180 : 100;
            if (att.heroCode == 301) { att.blockNext = true; att.shield += effAtk * 2L; }
            else if (att.heroCode == 102) { att.shield += effAtk; }
            else if (att.heroCode == 101) { def.bleedTurns = 3; def.bleedDmg = (effAtk * 40L) / 100L; }
            else if (att.heroCode == 202)
            {
                long h = effAtk * 2L;
                att.hp = System.Math.Min(att.maxHp, att.hp + h);
                AddFloat(attIsMe, "+" + FmtNum(h) + " HP", 2);
            }
            DealDamage(att, def, attIsMe, (effAtk * mult) / 100L, false, true, "ATK");
            _logLine = att.label + " đánh thường (+35 Nộ)";
        }

        // Ly Tieu Long Thon Quyen: hoi 15% HP da mat sau moi don
        if (att.heroCode == 201 && att.hp > 0)
        {
            long h = ((att.maxHp - att.hp) * 15L) / 100L;
            if (h > 0) { att.hp = System.Math.Min(att.maxHp, att.hp + h); AddFloat(attIsMe, "+" + FmtNum(h), 2); }
        }
        // Cau Be Nhen The Chat Nhen: cuoi luot 30% hoi 50 No
        if (att.heroCode == 402 && _rng.Next(100) < 30)
        {
            att.rage = System.Math.Min(100, att.rage + 50);
            AddFloat(attIsMe, "+50 Nộ", 1);
        }
    }

    private static void FinishBattle(bool playerWon)
    {
        _battleFinished = true;
        _playerWon = playerWon;
        _me.posX = -1f;
        _foe.posX = 1f;
        _bannerText = playerWon ? "CHIẾN THẮNG! (+25 ĐIỂM)" : "THẤT BẠI! CỐ GẮNG LẦN SAU";
        _bannerTimer = 99f;
        _logLine = playerWon ? ("Chúc mừng! " + _me.label + " đã hạ gục " + _foe.label + "!") : (_foe.label + " mạnh quá, hãy nâng cấp Pet / Đồ Chơi!");
        ReportBattleResult(playerWon, _curOpponent != null && _curOpponent.isAi);
    }

    private static void StepBattleLogic(float dt)
    {
        if (!_inBattle || _battleFinished || _me == null || _foe == null) return;

        float sdt = dt * _speedMult;
        if (_bannerTimer > 0f) _bannerTimer -= dt;
        for (int i = _floats.Count - 1; i >= 0; i--)
        {
            _floats[i].timer -= dt;
            _floats[i].y -= dt * 28f;
            if (_floats[i].timer <= 0f) _floats.RemoveAt(i);
        }

        // Smooth dash animation
        float targetMe = (_phase == 1 && _meTurnNow) ? 0.35f : -1f;
        float targetFoe = (_phase == 1 && !_meTurnNow) ? -0.35f : 1f;
        _me.posX += (targetMe - _me.posX) * (float)System.Math.Min(1.0, sdt * 10.0);
        _foe.posX += (targetFoe - _foe.posX) * (float)System.Math.Min(1.0, sdt * 10.0);

        _stepTimer -= sdt;
        if (_stepTimer > 0f) return;

        if (_me.hp <= 0 || _foe.hp <= 0)
        {
            FinishBattle(_me.hp > 0);
            return;
        }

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
                _meTurnNow = (_me.aspd >= _foe.aspd);
                _secondIsMe = !_meTurnNow;
                _roundSecondPending = true;
            }
            else
            {
                _meTurnNow = _secondIsMe;
                _roundSecondPending = false;
            }
            _phase = 1;
            ExecuteFighterTurn(_meTurnNow);
            _stepTimer = 0.85f;
        }
        else if (_phase == 1)
        {
            _phase = 2;
            _stepTimer = 0.35f;
        }
        else
        {
            _phase = 0;
            _stepTimer = 0.15f;
        }
    }

    private static void SkipBattleToEnd()
    {
        if (!_inBattle || _battleFinished) return;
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
    }

    private static string FmtNum(long v)
    {
        if (v >= 1000000L) return (v / 1000000.0).ToString("0.0") + "M";
        if (v >= 10000L) return (v / 1000.0).ToString("0.0") + "K";
        return v.ToString();
    }

    public override void update()
    {
        GameScr.gI().update();
    }

    public override void paint(mGraphics g)
    {
        GameScr.gI().paint(g);
        g.setColor(0, 0.70f);
        g.fillRect(0, 0, GameCanvas.w, GameCanvas.h);

        int pw = 428;
        int ph = 268;
        int px = (GameCanvas.w - pw) / 2;
        int py = (GameCanvas.h - ph) / 2;

        string sub = _inBattle
            ? ("Lượt " + _turnNum + "/20  •  Tốc độ x" + _speedMult)
            : ("Lực chiến Pet của bạn: " + FmtNum(ZeusBattlePetScr.petPower));
        ZeusUI.DrawDragonFrame(g, false, px, py, "ĐẤU TRƯỜNG PET 1v1", sub);

        int bx = px + 18;
        int by = py + 48;
        int bw = pw - 36;
        int bh = 190;

        if (_inBattle)
        {
            PaintBattleArena(g, bx, by, bw, bh);
            return;
        }

        // 2 Tabs: DAU 1v1 | BXH PET
        ZeusUI.DrawDragonBtn(g, bx, by, 120, 20, _tab == 0 ? 1 : 0, "ĐẤU PET 1v1");
        ZeusUI.DrawDragonBtn(g, bx + 126, by, 120, 20, _tab == 1 ? 1 : 0, "BXH TOP PET");
        ZeusUI.DrawDragonBtn(g, bx + bw - 82, by, 82, 20, 0, "QUAY LẠI");

        int listY = by + 24;
        int listH = bh - 24;
        g.setColor(0x0E1424);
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
            int ry = listY + 6;
            for (int i = start; i < end; i++)
            {
                ArenaEntry e = _opponents[i];
                g.setColor(e.isAi ? 0x162036 : 0x241D14);
                g.fillRect(bx + 6, ry, bw - 12, 32);
                g.setColor(e.isAi ? 0x4A608A : 0xF5C542);
                g.drawRect(bx + 6, ry, bw - 12, 32);

                string tag = e.isAi ? "[AI] " : "[PVP] ";
                mFont.tahoma_7b_yellow.drawString(g, tag + e.petName + " Lv." + e.level + " (+" + e.tier + ")", bx + 12, ry + 3, mFont.LEFT);
                mFont.tahoma_7_white.drawString(g, "Chủ: " + e.ownerName + " • LC: " + FmtNum(e.power) + " • HP: " + FmtNum(e.hp), bx + 12, ry + 16, mFont.LEFT);
                ZeusUI.DrawDragonBtn(g, bx + bw - 82, ry + 5, 70, 22, 1, "THÁCH ĐẤU");
                ry += 35;
            }
            if (totalPages > 1)
            {
                ZeusUI.DrawDragonBtn(g, bx + 8, listY + listH - 22, 62, 18, 0, "< TRƯỚC");
                mFont.tahoma_7_yellow.drawString(g, "Trang " + (_listPage + 1) + " / " + totalPages, bx + bw / 2, listY + listH - 19, mFont.CENTER);
                ZeusUI.DrawDragonBtn(g, bx + bw - 70, listY + listH - 22, 62, 18, 0, "SAU >");
            }
        }
        else
        {
            // BXH TOP PET
            mFont.tahoma_7b_yellow.drawString(g, "TOP", bx + 18, listY + 5, mFont.CENTER);
            mFont.tahoma_7b_yellow.drawString(g, "CHỦ NHÂN", bx + 44, listY + 5, mFont.LEFT);
            mFont.tahoma_7b_yellow.drawString(g, "PET", bx + 150, listY + 5, mFont.LEFT);
            mFont.tahoma_7b_yellow.drawString(g, "LỰC CHIẾN", bx + 275, listY + 5, mFont.LEFT);
            mFont.tahoma_7b_yellow.drawString(g, "ĐIỂM", bx + bw - 14, listY + 5, mFont.RIGHT);
            g.setColor(0x3B4C73);
            g.fillRect(bx + 6, listY + 18, bw - 12, 1);

            if (_serverEntries.Count == 0)
            {
                mFont.tahoma_7_white.drawString(g, "Đang tải BXH Pet từ máy chủ...", bx + bw / 2, listY + 60, mFont.CENTER);
            }
            else
            {
                int ry = listY + 22;
                int maxR = System.Math.Min(8, _serverEntries.Count);
                for (int i = 0; i < maxR; i++)
                {
                    ArenaEntry e = _serverEntries[i];
                    g.setColor((i % 2 == 0) ? 0x151E32 : 0x111829);
                    g.fillRect(bx + 6, ry, bw - 12, 16);
                    mFont rFont = (i == 0) ? mFont.tahoma_7b_yellow : mFont.tahoma_7_white;
                    rFont.drawString(g, "#" + (i + 1), bx + 18, ry + 2, mFont.CENTER);
                    rFont.drawString(g, e.ownerName, bx + 44, ry + 2, mFont.LEFT);
                    mFont.tahoma_7_yellow.drawString(g, e.petName + " +" + e.tier, bx + 150, ry + 2, mFont.LEFT);
                    mFont.tahoma_7_green.drawString(g, FmtNum(e.power), bx + 275, ry + 2, mFont.LEFT);
                    mFont.tahoma_7_white.drawString(g, e.arenaScore.ToString(), bx + bw - 14, ry + 2, mFont.RIGHT);
                    ry += 17;
                }
            }
        }
    }

    private static void PaintBattleArena(mGraphics g, int bx, int by, int bw, int bh)
    {
        float now = Time.realtimeSinceStartup;
        float dt = (_lastTime < 0f) ? 0.016f : (float)System.Math.Min(0.05, System.Math.Max(0.001, (double)(now - _lastTime)));
        _lastTime = now;
        StepBattleLogic(dt);

        // Arena backdrop
        g.setColor(0x0D1322);
        g.fillRect(bx, by, bw, bh);
        g.setColor(0x1B2945);
        g.fillRect(bx + 2, by + 115, bw - 4, 48);
        g.setColor(0xD4AF37);
        g.drawRect(bx, by, bw, bh);

        // Top HUD: My Pet HP/Rage (left) vs Enemy Pet HP/Rage (right)
        PaintFighterHud(g, _me, bx + 8, by + 6, 165, true);
        PaintFighterHud(g, _foe, bx + bw - 173, by + 6, 165, false);
        mFont.tahoma_7b_red.drawString(g, "VS", bx + bw / 2, by + 14, mFont.CENTER);

        // Render both Spine Pets live at 60 FPS!
        if (UnityEngine.Event.current != null && UnityEngine.Event.current.type == UnityEngine.EventType.Repaint)
        {
            int zoom = mGraphics.zoomLevel;
            if (zoom < 1) zoom = 1;
            Color prev = GUI.color;
            GUI.color = Color.white;
            int centerX = bx + bw / 2;
            int groundY = by + 146;

            if (_mySpine != null && _mySpine.IsReady && _me != null)
            {
                _mySpine.StepAndRender(dt * _speedMult, false);
                float mult = _mySpine.RenderScaleMult;
                float drawSz = 92f * mult;
                float footFrac = (mult > 1.5f) ? 0.705f : 0.91f;
                float fx = centerX + _me.posX * 92f;
                GUI.DrawTexture(new Rect((fx - drawSz * 0.5f) * zoom, (groundY - drawSz * footFrac) * zoom, drawSz * zoom, drawSz * zoom), _mySpine.Texture);
            }
            if (_foeSpine != null && _foeSpine.IsReady && _foe != null)
            {
                _foeSpine.StepAndRender(dt * _speedMult, true);
                float mult = _foeSpine.RenderScaleMult;
                float drawSz = 92f * mult;
                float footFrac = (mult > 1.5f) ? 0.705f : 0.91f;
                float fx = centerX + _foe.posX * 92f;
                GUI.DrawTexture(new Rect((fx - drawSz * 0.5f) * zoom, (groundY - drawSz * footFrac) * zoom, drawSz * zoom, drawSz * zoom), _foeSpine.Texture);
            }
            GUI.color = prev;
        }

        // Floating combat numbers
        int midX = bx + bw / 2;
        for (int i = 0; i < _floats.Count; i++)
        {
            FloatTxt ft = _floats[i];
            int fx = midX + (int)(ft.x * 130f);
            int fy = by + 84 + (int)ft.y;
            mFont fnt = (ft.colorType == 1) ? mFont.tahoma_7b_yellow : (ft.colorType == 2 ? mFont.tahoma_7_green : (ft.colorType == 3 ? mFont.tahoma_7b_red : mFont.tahoma_7_white));
            fnt.drawString(g, ft.text, fx, fy, mFont.CENTER);
        }

        // Skill / Result Banner
        if (_bannerTimer > 0f && !string.IsNullOrEmpty(_bannerText))
        {
            g.setColor(0x161B28);
            g.fillRect(bx + 54, by + 46, bw - 108, 20);
            g.setColor(_battleFinished ? (_playerWon ? 0x28C76F : 0xE53935) : 0xF5C542);
            g.drawRect(bx + 54, by + 46, bw - 108, 20);
            mFont.tahoma_7b_yellow.drawString(g, _bannerText, bx + bw / 2, by + 50, mFont.CENTER);
        }

        // Bottom log & controls
        g.setColor(0x090D18);
        g.fillRect(bx + 2, by + bh - 28, bw - 4, 26);
        mFont.tahoma_7_white.drawString(g, _logLine, bx + 8, by + bh - 21, mFont.LEFT);

        if (!_battleFinished)
        {
            ZeusUI.DrawDragonBtn(g, bx + bw - 126, by + bh - 25, 42, 20, _speedMult == 2 ? 1 : 0, "x" + _speedMult);
            ZeusUI.DrawDragonBtn(g, bx + bw - 80, by + bh - 25, 74, 20, 0, "BỎ QUA");
        }
        else
        {
            ZeusUI.DrawDragonBtn(g, bx + bw - 156, by + bh - 25, 72, 20, 2, "ĐẤU LẠI");
            ZeusUI.DrawDragonBtn(g, bx + bw - 80, by + bh - 25, 74, 20, 1, "THOÁT");
        }
    }

    private static void PaintFighterHud(mGraphics g, Fighter f, int x, int y, int w, bool isLeft)
    {
        if (f == null) return;
        mFont.tahoma_7b_yellow.drawString(g, f.label, isLeft ? x : (x + w), y, isLeft ? mFont.LEFT : mFont.RIGHT);
        // HP bar
        int hy = y + 12;
        g.setColor(0x161B28);
        g.fillRect(x, hy, w, 10);
        int hpW = (int)((w - 2) * System.Math.Min(1.0, System.Math.Max(0.0, (double)f.hp / (double)System.Math.Max(1L, f.maxHp))));
        if (hpW > 0)
        {
            g.setColor(isLeft ? 0x28C76F : 0xE53935);
            g.fillRect(x + 1, hy + 1, hpW, 8);
        }
        g.setColor(0xD4AF37);
        g.drawRect(x, hy, w, 10);
        mFont.tahoma_7_white.drawString(g, FmtNum(f.hp) + "/" + FmtNum(f.maxHp), x + w / 2, hy, mFont.CENTER);

        // Rage (No 0/100) bar
        int ry = hy + 12;
        g.setColor(0x161B28);
        g.fillRect(x, ry, w, 7);
        int rW = (int)((w - 2) * System.Math.Min(1.0, System.Math.Max(0.0, f.rage / 100.0)));
        if (rW > 0)
        {
            g.setColor(0xF5B041);
            g.fillRect(x + 1, ry + 1, rW, 5);
        }
        g.setColor(0x8C7335);
        g.drawRect(x, ry, w, 7);
    }

    public override void updateKey()
    {
        int pw = 428;
        int ph = 268;
        int px = (GameCanvas.w - pw) / 2;
        int py = (GameCanvas.h - ph) / 2;
        int bx = px + 18;
        int by = py + 48;
        int bw = pw - 36;
        int bh = 190;

        if (GameCanvas.keyPressed[15])
        {
            GameCanvas.clearKeyPressed();
            if (_inBattle) { _inBattle = false; DisposeSpines(); return; }
            DisposeSpines();
            ZeusBattlePetScr.gI().switchToMe();
            return;
        }

        if (!GameCanvas.isPointerJustRelease) return;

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
                if (GameCanvas.isPointerHoldIn(bx + bw - 126, by + bh - 25, 42, 20))
                {
                    _speedMult = (_speedMult == 1) ? 2 : 1;
                    GameCanvas.clearAllPointerEvent();
                    return;
                }
                if (GameCanvas.isPointerHoldIn(bx + bw - 80, by + bh - 25, 74, 20))
                {
                    SkipBattleToEnd();
                    GameCanvas.clearAllPointerEvent();
                    return;
                }
            }
            else
            {
                if (GameCanvas.isPointerHoldIn(bx + bw - 156, by + bh - 25, 72, 20) && _curOpponent != null)
                {
                    StartBattle(_curOpponent);
                    GameCanvas.clearAllPointerEvent();
                    return;
                }
                if (GameCanvas.isPointerHoldIn(bx + bw - 80, by + bh - 25, 74, 20))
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

        // Tabs
        if (GameCanvas.isPointerHoldIn(bx, by, 120, 20))
        {
            _tab = 0;
            GameCanvas.clearAllPointerEvent();
            return;
        }
        if (GameCanvas.isPointerHoldIn(bx + 126, by, 120, 20))
        {
            _tab = 1;
            RequestArenaData();
            GameCanvas.clearAllPointerEvent();
            return;
        }
        if (GameCanvas.isPointerHoldIn(bx + bw - 82, by, 82, 20))
        {
            DisposeSpines();
            ZeusBattlePetScr.gI().switchToMe();
            GameCanvas.clearAllPointerEvent();
            return;
        }

        if (_tab == 0)
        {
            int listY = by + 24;
            int listH = bh - 24;
            int perPage = 4;
            int totalPages = System.Math.Max(1, (_opponents.Count + perPage - 1) / perPage);

            if (totalPages > 1 && GameCanvas.isPointerHoldIn(bx + 8, listY + listH - 22, 62, 18))
            {
                if (_listPage > 0) _listPage--;
                GameCanvas.clearAllPointerEvent();
                return;
            }
            if (totalPages > 1 && GameCanvas.isPointerHoldIn(bx + bw - 70, listY + listH - 22, 62, 18))
            {
                if (_listPage < totalPages - 1) _listPage++;
                GameCanvas.clearAllPointerEvent();
                return;
            }

            int start = _listPage * perPage;
            int end = System.Math.Min(_opponents.Count, start + perPage);
            int ry = listY + 6;
            for (int i = start; i < end; i++)
            {
                if (GameCanvas.isPointerHoldIn(bx + bw - 82, ry + 5, 70, 22))
                {
                    StartBattle(_opponents[i]);
                    GameCanvas.clearAllPointerEvent();
                    return;
                }
                ry += 35;
            }
        }
    }
}
}

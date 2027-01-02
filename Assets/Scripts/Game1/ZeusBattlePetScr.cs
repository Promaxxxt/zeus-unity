using System;
using System.Collections.Generic;
using UnityEngine;

// Giao dien Nuoi Pet Chien Dau v3 (cmd = 122):
// - 4 Tab phang gon gang: TONG QUAN (Ghep Sao Pet 0..5*) | KY NANG & DO (Ghep Sao Do Choi 0..5*) | SUU TAM (Do Giam 20 Pet) | DAU PET

namespace Game1
{
    public class ZeusBattlePetScr : mScreen
    {
        private static ZeusBattlePetScr _instance;
        public static ZeusBattlePetScr gI()
        {
            if (_instance == null) _instance = new ZeusBattlePetScr();
            return _instance;
        }

        public static void OpenSquadTab()
        {
            _uiTab = 3;
            sendAction(0, 0);
            gI().switchToMe();
        }

        public class BagToyInfo
        {
            public int itemId;
            public string name;
            public string desc;
            public int qty;
        }

        public class CodexPetEntry
        {
            public int itemId;
            public string name;
            public string rarity;
            public bool unlocked;
            public int petStar;
            public int level;
        }

        public static bool hasActivePet = false;
        public static int petItemId = 0;
        public static string petKey = "";
        public static string petName = "";
        public static string petRarity = "";
        public static string petSkillName = "";
        public static int petLevel = 1;
        public static int petLevelCap = 20;
        public static long petExp = 0;
        public static long petExpNeed = 500;
        public static int petTier = 0;
        public static int petMaxTier = 5;
        public static sbyte petMode = 0;
        public static int petAffection = 0;
        public static int bonusStatPct = 0;
        public static int bonusCrit = 0;
        public static int foodCount = 0;
        public static int stoneCount = 0;
        public static int stoneNeed = 5;

        // 8 independent Pet stats + Power
        public static long petHp = 200;
        public static long petAtk = 20;
        public static long petDef = 10;
        public static int petCrit = 1;
        public static int petDodge = 3;
        public static int petAcc = 95;
        public static int petAspd = 100;
        public static int petRageStart = 0;
        public static long petPower = 0;

        // Toy slot
        public static int equippedToyId = 0;
        public static string equippedToyName = "";
        public static string equippedToyDesc = "";
        public static readonly List<BagToyInfo> bagToys = new List<BagToyInfo>();
        private static bool showToyPopup = false;
        private static int toyPopupPage = 0;
        public static sbyte equippedToyExState = 0;
        public static string equippedToyExLine = "";
        public static string[] petSkillNames = new string[4] { "", "", "", "" };
        public static string[] petSkillDescs = new string[4] { "", "", "", "" };

        // Endgame v3: Pet Star, Toy Star, Codex 20/20
        public static int petStar = 0;
        public static int samePetBagQty = 0;
        public static int petStarStoneNeed = 5;
        public static int equippedToyStar = 0;
        public static int sameToyBagQty = 0;
        public static int codexCount = 0;
        public static int codexMasterPct = 0;
        public static int codexMasterCrit = 0;

        // Squad & Visual Tier v5 fields
        public class SquadSlotInfo
        {
            public int itemId;
            public string petKey;
            public string name;
            public int level;
            public int visualTier;
            public long power;
        }
        public class BagPetOption
        {
            public int itemId;
            public string name;
            public int level;
            public int tier;
        }
        public static int petVisualTier = -1;
        public static int unlockedSlots = 1;
        public static int slotTicketCount = 0;
        public static readonly SquadSlotInfo[] squadSlots = new SquadSlotInfo[5];
        public static readonly List<BagPetOption> bagPets = new List<BagPetOption>();
        public static int pickingSlotIdx = -1; // 1..4 when choosing a bag pet for slot 2..5
        private static int _showAllSquadPref = -1; // -1=unset, 1=show all 5, 0=only slot 1

        public static bool IsShowAllSquadOnMap()
        {
            if (_showAllSquadPref < 0)
            {
                int v = -1;
                try { v = Rms.loadRMSInt("zeus_pet_show5"); } catch { }
                #if UNITY_WEBGL
                _showAllSquadPref = (v == 1) ? 1 : 0;
#else
                _showAllSquadPref = (v == 0) ? 0 : 1;
#endif
            }
            return _showAllSquadPref != 0;
        }

        public static void ToggleShowAllSquadOnMap()
        {
            bool next = !IsShowAllSquadOnMap();
            _showAllSquadPref = next ? 1 : 0;
            try { Rms.saveRMSInt("zeus_pet_show5", _showAllSquadPref); } catch { }
            GameScr.info1.addInfo(next ? "Đã BẬT hiển thị cả 5 Pet ngoài map!" : "Đã TẮT: ngoài map chỉ hiện 1 Pet Slot 1!", 0);
        }
        public static int bagPetPopupPage = 0;

        public static int GetEffectiveVisualTier()
        {
            return (petVisualTier >= 0 && petVisualTier <= petTier) ? petVisualTier : petTier;
        }

        public static void SendUnlockSlot()
        {
            try
            {
                Message m = new Message((sbyte)122);
                m.writer().writeByte(13);
                Session_ME.gI().sendMessage(m);
                m.cleanup();
            }
            catch { }
        }

        public static void SendSetLineupSlot(int slotIdx, int itemId)
        {
            try
            {
                Message m = new Message((sbyte)122);
                m.writer().writeByte(14);
                m.writer().writeByte((sbyte)slotIdx);
                m.writer().writeInt(itemId);
                Session_ME.gI().sendMessage(m);
                m.cleanup();
            }
            catch { }
        }

        public static void SendSetVisualTier(int itemId, int vTier)
        {
            try
            {
                Message m = new Message((sbyte)122);
                m.writer().writeByte(15);
                m.writer().writeInt(itemId);
                m.writer().writeByte((sbyte)vTier);
                Session_ME.gI().sendMessage(m);
                m.cleanup();
            }
            catch { }
        }

        public static void SendWorldDuelResponse(int oppId, bool accept)
        {
            try
            {
                Message m = new Message((sbyte)122);
                m.writer().writeByte(41);
                m.writer().writeInt(oppId);
                m.writer().writeBoolean(accept);
                Session_ME.gI().sendMessage(m);
                m.cleanup();
            }
            catch { }
        }
        public static int codexPetPct = 0;
        public static readonly List<CodexPetEntry> codexEntries = new List<CodexPetEntry>();

        private static ZeusSpinePetInstance _previewSpine;
        private static string _previewKey = "";
        private static int _previewTier = -1;
        private static float _previewLastTime = -1f;

        // Clean Modern UI state (0 = Tong Quan, 1 = Ky Nang & Do Choi, 2 = Suu Tam 20 Pet)
        private static int _uiTab = 0;
        private static readonly Dictionary<int, Texture2D> _toyTexCache = new Dictionary<int, Texture2D>();
        private static readonly Dictionary<int, Texture2D> _petIconCache = new Dictionary<int, Texture2D>();

        public static void open()
        {
            ZeusUI.Load();
            showToyPopup = false;
            toyPopupPage = 0;
            if (_uiTab < 0 || _uiTab > 2) _uiTab = 0;
            sendAction(0, 0);
            if (_uiTab == 2) sendAction(9, 0);
            gI().switchToMe();
        }

        public static void sendAction(sbyte sub, sbyte arg)
        {
            try
            {
                Message m = new Message((sbyte)122);
                m.writer().writeByte(sub);
                if (sub == 1 || sub == 3) m.writer().writeByte(arg);
                Session_ME.gI().sendMessage(m);
                m.cleanup();
            }
            catch { }
        }

        public static void sendEquipToy(int toyId)
        {
            try
            {
                Message m = new Message((sbyte)122);
                m.writer().writeByte((sbyte)5);
                m.writer().writeInt(toyId);
                Session_ME.gI().sendMessage(m);
                m.cleanup();
            }
            catch { }
        }

        public static void onMessage(Message msg)
        {
            try
            {
                sbyte sub = msg.reader().readByte();
                if (sub == 0)
                {
                    hasActivePet = msg.reader().readBoolean();
                    if (hasActivePet)
                    {
                        petItemId = msg.reader().readInt();
                        petKey = msg.reader().readUTF();
                        petName = msg.reader().readUTF();
                        petRarity = msg.reader().readUTF();
                        petSkillName = msg.reader().readUTF();
                        petLevel = msg.reader().readInt();
                        petLevelCap = msg.reader().readInt();
                        petExp = msg.reader().readLong();
                        petExpNeed = msg.reader().readLong();
                        petTier = msg.reader().readByte();
                        petMaxTier = msg.reader().readByte();
                        petMode = msg.reader().readByte();
                        petAffection = msg.reader().readInt();
                        bonusStatPct = msg.reader().readInt();
                        bonusCrit = msg.reader().readInt();
                        foodCount = msg.reader().readInt();
                        stoneCount = msg.reader().readInt();
                        stoneNeed = msg.reader().readInt();

                        petHp = msg.reader().readLong();
                        petAtk = msg.reader().readLong();
                        petDef = msg.reader().readLong();
                        petCrit = msg.reader().readInt();
                        petDodge = msg.reader().readInt();
                        petAcc = msg.reader().readInt();
                        petAspd = msg.reader().readInt();
                        petRageStart = msg.reader().readInt();
                        petPower = msg.reader().readLong();

                        equippedToyId = msg.reader().readInt();
                        equippedToyName = msg.reader().readUTF();
                        equippedToyDesc = msg.reader().readUTF();

                        bagToys.Clear();
                        int btCnt = msg.reader().readByte();
                        for (int i = 0; i < btCnt; i++)
                        {
                            BagToyInfo bi = new BagToyInfo();
                            bi.itemId = msg.reader().readInt();
                            bi.name = msg.reader().readUTF();
                            bi.desc = msg.reader().readUTF();
                            bi.qty = msg.reader().readInt();
                            bagToys.Add(bi);
                        }
                        equippedToyExState = 0;
                        equippedToyExLine = "";
                        try
                        {
                            equippedToyExState = msg.reader().readByte();
                            equippedToyExLine = msg.reader().readUTF();
                            for (int k = 0; k < 4; k++)
                            {
                                petSkillNames[k] = msg.reader().readUTF();
                                petSkillDescs[k] = msg.reader().readUTF();
                            }
                        }
                        catch { }

                        // Endgame v3 tail fields
                        try
                        {
                            petStar = msg.reader().readByte();
                            samePetBagQty = msg.reader().readInt();
                            petStarStoneNeed = msg.reader().readInt();
                            equippedToyStar = msg.reader().readByte();
                            sameToyBagQty = msg.reader().readInt();
                            codexCount = msg.reader().readByte();
                            codexMasterPct = msg.reader().readInt();
                            codexMasterCrit = msg.reader().readInt();
                        }
                        catch { }

                        // Squad & Visual Tier v5 tail
                        petVisualTier = -1;
                        unlockedSlots = 1;
                        slotTicketCount = 0;
                        bagPets.Clear();
                        for (int si = 0; si < 5; si++) squadSlots[si] = null;
                        try
                        {
                            petVisualTier = msg.reader().readByte();
                            unlockedSlots = System.Math.Max(1, System.Math.Min(5, (int)msg.reader().readByte()));
                            slotTicketCount = msg.reader().readInt();
                            int sqCnt = msg.reader().readByte();
                            for (int si = 0; si < sqCnt && si < 5; si++)
                            {
                                SquadSlotInfo ssi = new SquadSlotInfo();
                                ssi.itemId = msg.reader().readInt();
                                ssi.petKey = msg.reader().readUTF();
                                ssi.name = msg.reader().readUTF();
                                ssi.level = msg.reader().readInt();
                                ssi.visualTier = msg.reader().readByte();
                                ssi.power = msg.reader().readLong();
                                squadSlots[si] = ssi;
                            }
                            int bpCnt = msg.reader().readByte();
                            for (int bi = 0; bi < bpCnt; bi++)
                            {
                                BagPetOption bpo = new BagPetOption();
                                bpo.itemId = msg.reader().readInt();
                                bpo.name = msg.reader().readUTF();
                                bpo.level = msg.reader().readInt();
                                bpo.tier = msg.reader().readByte();
                                bagPets.Add(bpo);
                            }
                        }
                        catch { }
                    }
                }
                else if (sub == 1)
                {
                    int ownerId = msg.reader().readInt();
                    int itemId = msg.reader().readInt();
                    if (itemId > 0)
                    {
                        string pKey = msg.reader().readUTF();
                        string pName = msg.reader().readUTF();
                        int pTier = msg.reader().readByte();
                        int pLevel = msg.reader().readInt();
                        sbyte pMode = msg.reader().readByte();
                        ZeusBattlePetVfx.OnZoneSync(ownerId, itemId, pKey, pName, pTier, pLevel, pMode);
                        // Read extra squad pets (slot 1..4)
                        int extraCnt = 0;
                        try { extraCnt = msg.reader().readByte(); } catch { extraCnt = 0; }
                        for (int si = 1; si <= 4; si++)
                        {
                            if (si <= extraCnt)
                            {
                                int eId = msg.reader().readInt();
                                string eKey = msg.reader().readUTF();
                                string eName = msg.reader().readUTF();
                                int eTier = msg.reader().readByte();
                                int eLv = msg.reader().readInt();
                                sbyte eMode = msg.reader().readByte();
                                ZeusBattlePetVfx.OnZoneSyncSlot(ownerId, si, eId, eKey, eName, eTier, eLv, eMode);
                            }
                            else
                            {
                                ZeusBattlePetVfx.OnZoneSyncSlot(ownerId, si, 0, "", "", 0, 1, 0);
                            }
                        }
                        Char me = Char.myCharz();
                        if (me != null && me.charID == ownerId)
                        {
                            hasActivePet = true;
                            petItemId = itemId;
                            petKey = pKey;
                            petName = pName;
                            petTier = pTier;
                            petLevel = pLevel;
                            petMode = pMode;
                        }
                    }
                    else
                    {
                        ZeusBattlePetVfx.OnZoneSync(ownerId, 0, "", "", 0, 1, 0);
                        Char me = Char.myCharz();
                        if (me != null && me.charID == ownerId) hasActivePet = false;
                    }
                }
                else if (sub == 2)
                {
                    int ownerId = msg.reader().readInt();
                    sbyte actType = msg.reader().readByte();
                    int tx = msg.reader().readShort();
                    int ty = msg.reader().readShort();
                    string dmg = msg.reader().readUTF();
                    string sp = msg.reader().readUTF();
                    int slotIdx = 0;
                    try { slotIdx = msg.reader().readByte(); } catch { slotIdx = 0; }
                    ZeusBattlePetVfx.OnPetActionSlot(ownerId, slotIdx, actType, tx, ty, dmg, sp);
                }
                else if (sub == 3)
                {
                    int ownerId = msg.reader().readInt();
                    string sp = msg.reader().readUTF();
                    ZeusBattlePetVfx.OnPetSpeech(ownerId, sp);
                }
                else if (sub == 9)
                {
                    codexCount = msg.reader().readByte();
                    codexMasterPct = msg.reader().readInt();
                    codexMasterCrit = msg.reader().readInt();
                    codexPetPct = msg.reader().readInt();
                    codexEntries.Clear();
                    int cnt = msg.reader().readByte();
                    for (int i = 0; i < cnt; i++)
                    {
                        CodexPetEntry ce = new CodexPetEntry();
                        ce.itemId = msg.reader().readInt();
                        ce.name = msg.reader().readUTF();
                        ce.rarity = msg.reader().readUTF();
                        ce.unlocked = msg.reader().readBoolean();
                        ce.petStar = msg.reader().readByte();
                        ce.level = msg.reader().readInt();
                        codexEntries.Add(ce);
                    }
                }
                else if (sub == 10)
                {
                    ZeusPetArenaScr.OnArenaData(msg);
                }
                else if (sub == 20)
                {
                    ZeusClawMachineScr.OnOpenMsg(msg);
                }
                else if (sub == 21)
                {
                    ZeusClawMachineScr.OnRollResult(msg);
            }
            else if (sub == 30)
            {
                ZeusCsbdStormHud.OnStormMsg(msg);
                }
                else if (sub == 40)
                {
                    int oppId = msg.reader().readInt();
                    string oppName = msg.reader().readUTF();
                    int myCnt = msg.reader().readByte();
                    int oppCnt = msg.reader().readByte();
                    long myPow = msg.reader().readLong();
                    long oppPow = msg.reader().readLong();
                    ZeusBattlePetVfx.OnWorldDuelInvite(oppId, oppName, myCnt, oppCnt, myPow, oppPow);
                }
                else if (sub == 42)
                {
                    int p1Id = msg.reader().readInt();
                    string p1Name = msg.reader().readUTF();
                    long p1Hp = msg.reader().readLong();
                    long p1MaxHp = msg.reader().readLong();
                    int p1Alive = msg.reader().readByte();
                    int p1Total = msg.reader().readByte();
                    int p2Id = msg.reader().readInt();
                    string p2Name = msg.reader().readUTF();
                    long p2Hp = msg.reader().readLong();
                    long p2MaxHp = msg.reader().readLong();
                    int p2Alive = msg.reader().readByte();
                    int p2Total = msg.reader().readByte();
                    int turnNum = msg.reader().readByte();
                    ZeusBattlePetVfx.OnWorldDuelHp(p1Id, p1Name, p1Hp, p1MaxHp, p1Alive, p1Total, p2Id, p2Name, p2Hp, p2MaxHp, p2Alive, p2Total, turnNum);
                }
                else if (sub == 43)
                {
                    int p1Id = msg.reader().readInt();
                    int p2Id = msg.reader().readInt();
                    int winId = msg.reader().readInt();
                    string winName = msg.reader().readUTF();
                    string loseName = msg.reader().readUTF();
                    ZeusBattlePetVfx.OnWorldDuelEnd(p1Id, p2Id, winId, winName, loseName);
                }
            }
            catch { }
        }

        public static void PaintHudButton(mGraphics g) { }
        public static bool UpdateHudButton() { return false; }

        public override void update()
        {
            GameScr.gI().update();
        }

        private static void EnsurePreviewSpine()
        {
            if (!hasActivePet || string.IsNullOrEmpty(petKey)) return;
            int effTier = GetEffectiveVisualTier();
            if (_previewSpine == null || _previewKey != petKey || _previewTier != effTier)
            {
                if (_previewSpine != null) _previewSpine.Dispose();
                _previewSpine = new ZeusSpinePetInstance(petKey, effTier, 256);
                _previewKey = petKey;
                _previewTier = effTier;
            }
        }

        private static Texture2D GetToyTex(int toyItemId)
        {
            if (toyItemId < 2361 || toyItemId > 2411) return null;
            int iconId = 26011 + (toyItemId - 2361);
            Texture2D tex;
            if (_toyTexCache.TryGetValue(iconId, out tex) && tex != null) return tex;
            int z = mGraphics.zoomLevel;
            if (z < 1) z = 1;
            if (z > 4) z = 4;
            tex = Resources.Load<Texture2D>("x" + z + "/SmallImage/Small" + iconId);
            if (tex == null) tex = Resources.Load<Texture2D>("x2/SmallImage/Small" + iconId);
            if (tex == null) tex = Resources.Load<Texture2D>("x1/SmallImage/Small" + iconId);
            if (tex != null) _toyTexCache[iconId] = tex;
            return tex;
        }

        private static int GetPetIconId(int itemId)
        {
            if (itemId >= 2350 && itemId <= 2358) return 26000 + (itemId - 2350);
            if (itemId >= 2412 && itemId <= 2422) return 26062 + (itemId - 2412);
            return 26000;
        }

        private static Texture2D GetPetIconTex(int itemId)
        {
            int iconId = GetPetIconId(itemId);
            Texture2D tex;
            if (_petIconCache.TryGetValue(iconId, out tex) && tex != null) return tex;
            int z = mGraphics.zoomLevel;
            if (z < 1) z = 1;
            if (z > 4) z = 4;
            tex = Resources.Load<Texture2D>("x" + z + "/SmallImage/Small" + iconId);
            if (tex == null) tex = Resources.Load<Texture2D>("x2/SmallImage/Small" + iconId);
            if (tex == null) tex = Resources.Load<Texture2D>("x1/SmallImage/Small" + iconId);
            if (tex != null) _petIconCache[iconId] = tex;
            return tex;
        }

        private static void DrawFlatBtn(mGraphics g, int x, int y, int w, int h, int bgHex, int borderHex, string label, bool boldYellow)
    {
        ZeusPetUiTheme.DrawRpgBtn(g, x, y, w, h, ZeusPetUiTheme.MapHexToStyle(bgHex), label, boldYellow);
    }

        private static string FmtCompact(long v)
        {
            if (v >= 1000000L) return (v / 1000000.0).ToString("0.0") + "M";
            if (v >= 10000L) return (v / 1000.0).ToString("0.0") + "K";
            return v.ToString();
        }

        private static string FormatStars(int stars)
    {
        if (stars <= 0) return "0★";
        if (stars <= 5)
        {
            string s = "";
            for (int i = 0; i < stars; i++) s += "★";
            return s;
        }
        return "★ " + stars + " / 50";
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

            // Sleek Dark Glass Panel with thin 1px gold border
            g.setColor(0x0C1220);
            g.fillRect(px, py, pw, ph);
            g.setColor(0xC9A24D);
            g.drawRect(px, py, pw, ph);

            // Clean 28px Top Header Bar
            g.setColor(0x331E13);
            g.fillRect(px + 1, py + 1, pw - 2, 27);
            g.setColor(0x6E4B2B);
            g.fillRect(px + 1, py + 28, pw - 2, 1);

            string title = hasActivePet ? petName : "NUÔI PET";
            if (title.Length > 15) title = title.Substring(0, 13) + "..";
            mFont.tahoma_7b_yellow.drawString(g, title, px + 8, py + 8, mFont.LEFT);

            // 5 Clean Flat Navigation Tabs + Close X
            int tx = px + 128;
            DrawFlatBtn(g, tx, py + 4, 58, 20, _uiTab == 0 ? 0x263B63 : 0x24160F, _uiTab == 0 ? 0xF5C542 : 0x8C6239, "TỔNG QUAN", _uiTab == 0);
            DrawFlatBtn(g, tx + 60, py + 4, 54, 20, _uiTab == 3 ? 0x1D5E43 : 0x24160F, _uiTab == 3 ? 0x55EE99 : 0x8C6239, "ĐỘI HÌNH", _uiTab == 3);
            DrawFlatBtn(g, tx + 116, py + 4, 54, 20, _uiTab == 1 ? 0x263B63 : 0x24160F, _uiTab == 1 ? 0xF5C542 : 0x8C6239, "KỸ NĂNG", _uiTab == 1);
            DrawFlatBtn(g, tx + 172, py + 4, 54, 20, _uiTab == 2 ? 0x263B63 : 0x24160F, _uiTab == 2 ? 0xF5C542 : 0x8C6239, "SƯU TẦM", _uiTab == 2);
            DrawFlatBtn(g, tx + 228, py + 4, 54, 20, 0x5C1B1B, 0xE55039, "ĐẤU PET", true);
            DrawFlatBtn(g, px + pw - 24, py + 4, 20, 20, 0x3A1818, 0xC94A4A, "X", false);

            // TAB 2: Full-width Pet Codex (works even if player hasn't equipped a Pet yet!)
            if (_uiTab == 2)
            {
                PaintCodexTab(g, px + 10, py + 35, pw - 20, ph - 43);
                return;
            }

            if (!hasActivePet)
            {
                mFont.tahoma_7b_yellow.drawString(g, "BẠN CHƯA ĐEO PET CHIẾN ĐẤU", px + pw / 2, py + 95, mFont.CENTER);
                mFont.tahoma_7_white.drawString(g, "Hãy mở Hành Trang và đeo 1 Pet Chiến Đấu vào ô Pet trước.", px + pw / 2, py + 115, mFont.CENTER);
                DrawFlatBtn(g, px + pw / 2 - 48, py + 145, 96, 24, 0x263B63, 0xC9A24D, "ĐÓNG LẠI", true);
                return;
            }

            // ============================================================
            // LEFT COLUMN (156px): Clean Pet Spine Stage + Flat Mode Bar
            // ============================================================
            int lx = px + 10;
            int ly = py + 36;
            int lw = 156;
            int stageH = 174;

            g.setColor(0x24160F);
            g.fillRect(lx, ly, lw, stageH);
            g.setColor(0x7A5533);
            g.drawRect(lx, ly, lw, stageH);

            // Top badges inside stage: Level & Tier + Pet Stars
            mFont.tahoma_7_yellow.drawString(g, "Lv." + petLevel + "/" + petLevelCap, lx + 6, ly + 5, mFont.LEFT);
            mFont.tahoma_7_green.drawString(g, "Bậc " + petTier + "/" + petMaxTier, lx + lw - 6, ly + 5, mFont.RIGHT);
            mFont.tahoma_7b_yellow.drawString(g, FormatStars(petStar), lx + lw / 2, ly + 17, mFont.CENTER);

            // Live 60 FPS Spine Preview
            EnsurePreviewSpine();
            if (_previewSpine != null && _previewSpine.IsReady && UnityEngine.Event.current != null && UnityEngine.Event.current.type == UnityEngine.EventType.Repaint)
            {
                int zoom = mGraphics.zoomLevel;
                if (zoom < 1) zoom = 1;
                float now = Time.realtimeSinceStartup;
                float dt = (_previewLastTime < 0f) ? 0.016f : (float)System.Math.Min(0.05, System.Math.Max(0.001, (double)(now - _previewLastTime)));
                _previewLastTime = now;
                _previewSpine.StepAndRender(dt, false);
                float drawSz = 122f;
                float dx = lx + (lw - drawSz) * 0.5f;
                float dy = ly + 24f;
                Color prev = GUI.color;
                GUI.color = Color.white;
                GUI.DrawTexture(new Rect(dx * zoom, dy * zoom, drawSz * zoom, drawSz * zoom), _previewSpine.Texture);
                GUI.color = prev;
            }

            // Visual tier selector when petTier > 0 (chon ngoai hinh sau dot pha)
            if (petTier > 0)
            {
                int vy = ly + stageH - 42;
                g.setColor(0x1C2A44);
                g.fillRect(lx + 4, vy, lw - 8, 17);
                g.setColor(0xD4AF37);
                g.drawRect(lx + 4, vy, lw - 8, 17);
                int curV = GetEffectiveVisualTier();
                mFont.tahoma_7_yellow.drawString(g, "<", lx + 12, vy + 3, mFont.CENTER);
                mFont.tahoma_7_white.drawString(g, "Hình: Bậc " + curV + "/" + petTier, lx + lw / 2, vy + 3, mFont.CENTER);
                mFont.tahoma_7_yellow.drawString(g, ">", lx + lw - 12, vy + 3, mFont.CENTER);
            }

            // Subtle affection hint at bottom of stage -> 5-slot Squad bar
            g.setColor(0x172238);
            g.fillRect(lx + 1, ly + stageH - 22, lw - 2, 21);
            int swSlot = (lw - 10) / 5;
            for (int si = 0; si < 5; si++)
            {
                int sx = lx + 4 + si * swSlot;
                int sy = ly + stageH - 20;
                bool unlocked = (si < unlockedSlots);
                SquadSlotInfo ssi = squadSlots[si];
                bool filled = (unlocked && ssi != null && ssi.itemId > 0);
                g.setColor(!unlocked ? 0x2B2222 : (filled ? 0x1E4A36 : 0x22304A));
                g.fillRect(sx, sy, swSlot - 2, 18);
                g.setColor(!unlocked ? 0x884444 : (filled ? 0x55EE99 : 0x6688AA));
                g.drawRect(sx, sy, swSlot - 2, 18);
                string lbl = !unlocked ? ("K" + (si + 1)) : (filled ? ("P" + (si + 1)) : ("+" + (si + 1)));
                mFont.tahoma_7_white.drawString(g, lbl, sx + (swSlot - 2) / 2, sy + 3, mFont.CENTER);
            }

            // Sleek 22px Segmented Combat Mode Bar below stage (CONG | THU | NGHI)
            int my = ly + stageH + 6;
            int mw = (lw - 4) / 3;
            DrawFlatBtn(g, lx, my, mw, 22, petMode == 0 ? 0x6B1D1D : 0x291810, petMode == 0 ? 0xF5C542 : 0x6E4B2B, "CÔNG", petMode == 0);
            DrawFlatBtn(g, lx + mw + 2, my, mw, 22, petMode == 1 ? 0x1D4E6B : 0x291810, petMode == 1 ? 0xF5C542 : 0x6E4B2B, "THỦ", petMode == 1);
            DrawFlatBtn(g, lx + (mw + 2) * 2, my, lw - (mw + 2) * 2, 22, petMode == 2 ? 0x354059 : 0x291810, petMode == 2 ? 0xF5C542 : 0x6E4B2B, "NGHỈ", petMode == 2);

            // ============================================================
            // RIGHT COLUMN (276px): Clean Tabbed Content
            // ============================================================
            int rx = lx + lw + 10;
            int ry = ly;
            int rw = pw - (rx - px) - 10;
            int rh = ph - 46;

            if (_uiTab == 0)
            {
                // --- CARD 1: Power + 8 Independent Stats + Master Passive ---
                int c1h = 112;
                g.setColor(0x24160F);
                g.fillRect(rx, ry, rw, c1h);
                g.setColor(0x7A5533);
                g.drawRect(rx, ry, rw, c1h);

                g.setColor(0x3B2316);
                g.fillRect(rx + 1, ry + 1, rw - 2, 20);
                mFont.tahoma_7b_yellow.drawString(g, "LỰC CHIẾN: " + FmtCompact(petPower), rx + 8, ry + 5, mFont.LEFT);
                mFont.tahoma_7_green.drawString(g, "Chủ +" + bonusStatPct + "% • +" + bonusCrit + "% Crit", rx + rw - 8, ry + 5, mFont.RIGHT);

                int colL = rx + 10;
                int colR = rx + rw / 2 + 6;
                int sy = ry + 26;
                mFont.tahoma_7_white.drawString(g, "HP: " + FmtCompact(petHp), colL, sy, mFont.LEFT);
                mFont.tahoma_7_yellow.drawString(g, "Dame: " + FmtCompact(petAtk), colR, sy, mFont.LEFT);
                sy += 17;
                mFont.tahoma_7_white.drawString(g, "Giáp: " + FmtCompact(petDef), colL, sy, mFont.LEFT);
                mFont.tahoma_7_yellow.drawString(g, "Nộ đầu: " + petRageStart + "/100", colR, sy, mFont.LEFT);
                sy += 17;
                mFont.tahoma_7_white.drawString(g, "Chí mạng: " + petCrit + "%", colL, sy, mFont.LEFT);
                mFont.tahoma_7_white.drawString(g, "Né đòn: " + petDodge + "%", colR, sy, mFont.LEFT);
                sy += 17;
                mFont.tahoma_7_white.drawString(g, "Chính xác: " + petAcc + "%", colL, sy, mFont.LEFT);
                mFont.tahoma_7_green.drawString(g, "Tốc đánh: " + (petAspd / 100.0).ToString("0.00"), colR, sy, mFont.LEFT);

                g.setColor(0x23314D);
                g.fillRect(rx + 8, ry + c1h - 19, rw - 16, 1);
                mFont.tahoma_7_grey.drawString(g, "Sưu tầm: " + codexCount + "/20 (+" + codexMasterPct + "% Chủ) • Ghép Sao: cần 1 Pet + " + petStarStoneNeed + " Đá", rx + 8, ry + c1h - 15, mFont.LEFT);

                // --- CARD 2: Feed, Breakthrough & Pet Star-Up ---
                int c2y = ry + c1h + 6;
                int c2h = rh - c1h - 6;
                g.setColor(0x24160F);
                g.fillRect(rx, c2y, rw, c2h);
                g.setColor(0x7A5533);
                g.drawRect(rx, c2y, rw, c2h);

                mFont.tahoma_7_white.drawString(g, "Thịt: " + FmtCompact(foodCount), rx + 8, c2y + 7, mFont.LEFT);
                mFont.tahoma_7_yellow.drawString(g, "Đá: " + stoneCount + "/" + stoneNeed, rx + rw / 2, c2y + 7, mFont.CENTER);
                mFont.tahoma_7_green.drawString(g, "Pet trùng: " + samePetBagQty, rx + rw - 8, c2y + 7, mFont.RIGHT);

                // Clean EXP Bar
                int ex = rx + 8, ey = c2y + 23, ew = rw - 16;
                g.setColor(0x090E1A);
                g.fillRect(ex, ey, ew, 12);
                int expW = (int)((ew - 2) * System.Math.Min(1.0, System.Math.Max(0.0, (double)petExp / (double)System.Math.Max(1L, petExpNeed))));
                if (expW > 0)
                {
                    g.setColor(0x28C76F);
                    g.fillRect(ex + 1, ey + 1, expW, 10);
                }
                g.setColor(0x3B4E73);
                g.drawRect(ex, ey, ew, 12);
                mFont.tahoma_7_white.drawString(g, FmtCompact(petExp) + " / " + FmtCompact(petExpNeed) + " EXP", ex + ew / 2, ey + 1, mFont.CENTER);

                // 4 aligned action buttons: AN x1 | AN x10 | DOT PHA | GHEP SAO
                int by = c2y + c2h - 30;
                int bw4 = (rw - 28) / 4;
                bool canBt = (petTier < petMaxTier && petLevel >= petLevelCap && stoneCount >= stoneNeed);
                string btTxt = (petTier >= petMaxTier) ? "MAX BẬC" : ("ĐỘT +" + (petTier + 1));
                bool canStar = (petStar < 50 && samePetBagQty >= 1 && stoneCount >= petStarStoneNeed);
                string starTxt = (petStar >= 50) ? "MAX 50★" : ("SAO +" + (petStar + 1));

                DrawFlatBtn(g, rx + 8, by, bw4, 24, 0x1A4D3E, 0x28C76F, "ĂN x1", false);
                DrawFlatBtn(g, rx + 12 + bw4, by, bw4, 24, 0x1A4D3E, 0x28C76F, "ĂN x10", false);
                DrawFlatBtn(g, rx + 16 + bw4 * 2, by, bw4, 24, canBt ? 0x6B4B14 : 0x1A2233, canBt ? 0xF5C542 : 0x3B4B6B, btTxt, canBt);
                DrawFlatBtn(g, rx + 20 + bw4 * 3, by, rw - 28 - bw4 * 3, 24, canStar ? 0x5A216E : 0x1A2233, canStar ? 0xF5C542 : 0x3B4B6B, starTxt, canStar);
            }
            else if (_uiTab == 3)
            {
                PaintSquadTab(g, rx, ry, rw, rh);
            }
            else
            {
                // --- TAB 1: EQUIPPED TOY (WITH STAR-UP) + ALL 4 XDOGS SKILLS ---
                int toyH = 66;
                g.setColor(0x24160F);
                g.fillRect(rx, ry, rw, toyH);
                g.setColor(equippedToyExState == 1 ? 0xF5C542 : 0x7A5533);
                g.drawRect(rx, ry, rw, toyH);

                // Toy Icon box
                g.setColor(0x3B2316);
                g.fillRect(rx + 8, ry + 13, 38, 38);
                if (equippedToyId > 0 && UnityEngine.Event.current != null && UnityEngine.Event.current.type == UnityEngine.EventType.Repaint)
                {
                    Texture2D tTex = GetToyTex(equippedToyId);
                    if (tTex != null)
                    {
                        int zt = mGraphics.zoomLevel < 1 ? 1 : mGraphics.zoomLevel;
                        Color prev = GUI.color;
                        GUI.color = Color.white;
                        GUI.DrawTexture(new Rect((rx + 10) * zt, (ry + 15) * zt, 34 * zt, 34 * zt), tTex);
                        GUI.color = prev;
                    }
                }
                g.setColor(0xC9A24D);
                g.drawRect(rx + 8, ry + 13, 38, 38);

                if (equippedToyId > 0)
                {
                    string tTitle = equippedToyName + " " + FormatStars(equippedToyStar);
                    if (tTitle.Length > 26) tTitle = tTitle.Substring(0, 24) + "..";
                    mFont.tahoma_7b_yellow.drawString(g, tTitle, rx + 51, ry + 6, mFont.LEFT);
                    string starPct = (equippedToyStar > 0) ? (" (+" + (equippedToyStar * 25) + "%)") : "";
                    string dLine = equippedToyDesc + starPct;
                    if (dLine.Length > 31) dLine = dLine.Substring(0, 29) + "..";
                    mFont.tahoma_7_white.drawString(g, dLine, rx + 51, ry + 20, mFont.LEFT);
                    if (equippedToyExState == 1)
                        mFont.tahoma_7_green.drawString(g, "★ KÍCH ẨN: " + (equippedToyExLine.Length > 20 ? equippedToyExLine.Substring(0, 18) + ".." : equippedToyExLine), rx + 51, ry + 34, mFont.LEFT);
                    else if (equippedToyExState == 2)
                        mFont.tahoma_7_grey.drawString(g, "Dòng ẩn chưa kích (sai tướng)", rx + 51, ry + 34, mFont.LEFT);
                    else
                        mFont.tahoma_7_grey.drawString(g, "Đồ chơi dùng chung mọi Pet", rx + 51, ry + 34, mFont.LEFT);
                    mFont.tahoma_7_yellow.drawString(g, "Đồ trùng: " + sameToyBagQty + " • +25%/★", rx + 51, ry + 48, mFont.LEFT);
                }
                else
                {
                    mFont.tahoma_7_yellow.drawString(g, "Chưa đeo Đồ Chơi Pet", rx + 51, ry + 15, mFont.LEFT);
                    mFont.tahoma_7_grey.drawString(g, "Đeo đồ trấn phái để kích dòng ẩn!", rx + 51, ry + 31, mFont.LEFT);
                }

                // Stacked 2 clean buttons on right of Toy card: DOI/THAO & GHEP SAO DO CHOI
                DrawFlatBtn(g, rx + rw - 68, ry + 8, 62, 22, 0x263B63, 0xC9A24D, "ĐỔI / THÁO", true);
                bool canToyStar = (equippedToyId > 0 && equippedToyStar < 5 && sameToyBagQty >= 1);
                string toyStarLbl = (equippedToyId <= 0) ? "GHÉP ★" : ((equippedToyStar >= 5) ? "MAX 5★" : ("GHÉP +" + (equippedToyStar + 1) + "★"));
                DrawFlatBtn(g, rx + rw - 68, ry + 35, 62, 22, canToyStar ? 0x5A216E : 0x1A2233, canToyStar ? 0xF5C542 : 0x3B4B6B, toyStarLbl, canToyStar);

                // 4 XDogs Skills card right below
                int skY = ry + toyH + 6;
                int skH = rh - toyH - 6;
                g.setColor(0x24160F);
                g.fillRect(rx, skY, rw, skH);
                g.setColor(0x7A5533);
                g.drawRect(rx, skY, rw, skH);

                int sy = skY + 6;
                for (int k = 0; k < 4; k++)
                {
                    string sn = (petSkillNames != null && k < petSkillNames.Length && !string.IsNullOrEmpty(petSkillNames[k])) ? petSkillNames[k] : ("Kỹ năng " + (k + 1));
                    string sd = (petSkillDescs != null && k < petSkillDescs.Length && !string.IsNullOrEmpty(petSkillDescs[k])) ? petSkillDescs[k] : "";
                    if (sd.Length > 48) sd = sd.Substring(0, 46) + "..";
                    string tag = (k == 0) ? "[CHỦ ĐỘNG] " : ("[BỊ ĐỘNG " + k + "] ");
                    (k == 0 ? mFont.tahoma_7b_yellow : mFont.tahoma_7_yellow).drawString(g, tag + sn, rx + 10, sy, mFont.LEFT);
                    mFont.tahoma_7_white.drawString(g, sd, rx + 10, sy + 12, mFont.LEFT);
                    sy += 30;
                }
            }

            // Clean Paginated Toy Picker Popup
            if (showToyPopup)
            {
                PaintCleanToyPopup(g, px + 54, py + 24, pw - 108, ph - 48);
            }
            if (pickingSlotIdx >= 1 && pickingSlotIdx <= 4)
            {
                PaintSquadPickerPopup(g, px, py, pw, ph);
            }
        }

        private static void PaintCodexTab(mGraphics g, int x, int y, int w, int h)
        {
            // Top summary banner
            g.setColor(0x331E13);
            g.fillRect(x, y, w, 22);
            g.setColor(0x6E4B2B);
            g.drawRect(x, y, w, 22);
            mFont.tahoma_7b_yellow.drawString(g, "ĐỒ GIÁM SƯU TẦM: " + codexCount + "/20 PET", x + 8, y + 5, mFont.LEFT);
            mFont.tahoma_7_green.drawString(g, "Chủ +" + codexMasterPct + "% • +" + codexMasterCrit + "% Crit • Pet +" + codexPetPct + "%", x + w - 8, y + 5, mFont.RIGHT);

            // 4 Milestone badges row
            int my = y + 26;
            int pw4 = (w - 9) / 4;
            int[] mReq = new int[] { 5, 10, 15, 20 };
            string[] mLbl = new string[] { "5 Pet: +10% Chủ", "10 Pet: +20% Chủ", "15 Pet: +35% Chủ", "20 Pet: +50% Chủ" };
            for (int i = 0; i < 4; i++)
            {
                bool ok = (codexCount >= mReq[i]);
                int mx = x + i * (pw4 + 3);
                g.setColor(ok ? 0x1A4231 : 0x24160F);
                g.fillRect(mx, my, pw4, 18);
                g.setColor(ok ? 0x28C76F : 0x6E4B2B);
                g.drawRect(mx, my, pw4, 18);
                (ok ? mFont.tahoma_7b_yellow : mFont.tahoma_7_grey).drawString(g, (ok ? "✓ " : "") + mLbl[i], mx + pw4 / 2, my + 3, mFont.CENTER);
            }

            // 5 columns x 4 rows grid of all 20 Battle Pets
            int gy = my + 23;
            if (codexEntries.Count == 0)
            {
                mFont.tahoma_7_white.drawString(g, "Đang tải Bảng Sưu Tầm 20 Pet từ máy chủ...", x + w / 2, gy + 58, mFont.CENTER);
                return;
            }

            int cols = 5;
            int cellW = (w - (cols - 1) * 4) / cols;
            int cellH = 36;
            for (int i = 0; i < codexEntries.Count && i < 20; i++)
            {
                CodexPetEntry ce = codexEntries[i];
                int col = i % cols;
                int row = i / cols;
                int cx = x + col * (cellW + 4);
                int cy = gy + row * (cellH + 3);

                g.setColor(ce.unlocked ? 0x362216 : 0x1A100B);
                g.fillRect(cx, cy, cellW, cellH);
                int bdr = 0x25324D;
                if (ce.unlocked)
                {
                    if (!string.IsNullOrEmpty(ce.rarity) && ce.rarity.Contains("Thần")) bdr = 0xE55039;
                    else if (!string.IsNullOrEmpty(ce.rarity) && ce.rarity.Contains("Truyền")) bdr = 0xB366FF;
                    else bdr = 0xF5C542;
                }
                g.setColor(bdr);
                g.drawRect(cx, cy, cellW, cellH);

                // Pet Avatar (28x28)
                if (UnityEngine.Event.current != null && UnityEngine.Event.current.type == UnityEngine.EventType.Repaint)
                {
                    Texture2D pTex = GetPetIconTex(ce.itemId);
                    if (pTex != null)
                    {
                        int z = mGraphics.zoomLevel < 1 ? 1 : mGraphics.zoomLevel;
                        Color prev = GUI.color;
                        GUI.color = ce.unlocked ? Color.white : new Color(0.28f, 0.28f, 0.34f, 0.78f);
                        GUI.DrawTexture(new Rect((cx + 3) * z, (cy + 4) * z, 28 * z, 28 * z), pTex);
                        GUI.color = prev;
                    }
                }

                string nm = ce.name;
                if (nm.Length > 10) nm = nm.Substring(0, 9) + "..";
                (ce.unlocked ? mFont.tahoma_7_yellow : mFont.tahoma_7_grey).drawString(g, nm, cx + 33, cy + 4, mFont.LEFT);
                if (ce.unlocked)
                {
                    mFont.tahoma_7_white.drawString(g, "Lv." + ce.level, cx + 33, cy + 15, mFont.LEFT);
                    mFont.tahoma_7_green.drawString(g, FormatStars(ce.petStar), cx + 33, cy + 25, mFont.LEFT);
                }
                else
                {
                    mFont.tahoma_7_grey.drawString(g, "Chưa mở", cx + 33, cy + 19, mFont.LEFT);
                }
            }
        }

        private static void PaintCleanToyPopup(mGraphics g, int x, int y, int w, int h)
        {
            g.setColor(0, 0.72f);
            g.fillRect(0, 0, GameCanvas.w, GameCanvas.h);
            g.setColor(0x24160F);
            g.fillRect(x, y, w, h);
            g.setColor(0xC9A24D);
            g.drawRect(x, y, w, h);

            mFont.tahoma_7b_yellow.drawString(g, "CHỌN ĐỒ CHƠI PET (" + bagToys.Count + " món)", x + w / 2, y + 7, mFont.CENTER);

            int ry = y + 26;
            if (equippedToyId > 0)
            {
                DrawFlatBtn(g, x + 10, ry, w - 20, 21, 0x5C1B1B, 0xE55039, "THÁO: " + equippedToyName, false);
                ry += 26;
            }

            int perPage = (equippedToyId > 0) ? 4 : 5;
            int totalPages = System.Math.Max(1, (bagToys.Count + perPage - 1) / perPage);
            if (toyPopupPage >= totalPages) toyPopupPage = totalPages - 1;
            if (toyPopupPage < 0) toyPopupPage = 0;

            if (bagToys.Count == 0)
            {
                mFont.tahoma_7_white.drawString(g, "Hành trang chưa có Đồ Chơi Pet nào.", x + w / 2, ry + 32, mFont.CENTER);
            }
            else
            {
                int st = toyPopupPage * perPage;
                int en = System.Math.Min(bagToys.Count, st + perPage);
                for (int i = st; i < en; i++)
                {
                    BagToyInfo bi = bagToys[i];
                    g.setColor(0x16223A);
                    g.fillRect(x + 10, ry, w - 20, 26);
                    g.setColor(0x3B4E73);
                    g.drawRect(x + 10, ry, w - 20, 26);
                    mFont.tahoma_7b_yellow.drawString(g, bi.name + " (x" + bi.qty + ")", x + 16, ry + 2, mFont.LEFT);
                    string dd = bi.desc.Length > 44 ? bi.desc.Substring(0, 42) + ".." : bi.desc;
                    mFont.tahoma_7_white.drawString(g, dd, x + 16, ry + 14, mFont.LEFT);
                    ry += 29;
                }
            }

            if (totalPages > 1)
            {
                DrawFlatBtn(g, x + 10, y + h - 26, 60, 20, 0x1A253D, 0x4A608A, "< TRƯỚC", false);
                mFont.tahoma_7_yellow.drawString(g, (toyPopupPage + 1) + "/" + totalPages, x + w / 2, y + h - 21, mFont.CENTER);
                DrawFlatBtn(g, x + w - 70, y + h - 26, 60, 20, 0x1A253D, 0x4A608A, "SAU >", false);
            }
            else
            {
                DrawFlatBtn(g, x + w / 2 - 44, y + h - 26, 88, 20, 0x1A253D, 0xC9A24D, "ĐÓNG", false);
            }
        }

        private static int FindSlotOfBagPet(int itemId)
        {
            for (int si = 0; si < 5; si++)
            {
                if (squadSlots[si] != null && squadSlots[si].itemId == itemId) return si + 1;
            }
            return 0;
        }

        private static void PaintSquadTab(mGraphics g, int rx, int ry, int rw, int rh)
        {
            int activeCnt = 0;
            long totalPow = 0;
            for (int si = 0; si < 5; si++)
            {
                if (si < unlockedSlots && squadSlots[si] != null && squadSlots[si].itemId > 0)
                {
                    activeCnt++;
                    totalPow += squadSlots[si].power;
                }
            }
            g.setColor(0x24160F);
            g.fillRect(rx, ry, rw, 22);
            g.setColor(0x7A5533);
            g.drawRect(rx, ry, rw, 22);
            mFont.tahoma_7b_yellow.drawString(g, activeCnt + "/" + unlockedSlots + " Slot • LC " + FmtCompact(totalPow) + " • KU:" + slotTicketCount, rx + 6, ry + 5, mFont.LEFT);
            bool showAll = IsShowAllSquadOnMap();
            DrawFlatBtn(g, rx + rw - 82, ry + 2, 80, 18, showAll ? 0x1E5E43 : 0x4A2B18, showAll ? 0x55EE99 : 0xF5C542, showAll ? "5 PET: BẬT" : "CHỈ 1 PET", showAll);

            int cardY = ry + 26;
            int cardH = 32;
            for (int si = 0; si < 5; si++)
            {
                bool unlocked = (si < unlockedSlots);
                SquadSlotInfo ssi = squadSlots[si];
                bool filled = (unlocked && ssi != null && ssi.itemId > 0);

                int bg = !unlocked ? 0x261717 : (filled ? (si == 0 ? 0x292313 : 0x162922) : 0x182133);
                int bd = !unlocked ? 0x6E3333 : (filled ? (si == 0 ? 0xF5C542 : 0x4BD88B) : 0x4A648C);
                g.setColor(bg);
                g.fillRect(rx, cardY, rw, cardH);
                g.setColor(bd);
                g.drawRect(rx, cardY, rw, cardH);

                g.setColor(!unlocked ? 0x4D1F1F : (filled ? (si == 0 ? 0x8A6314 : 0x1E5E43) : 0x253854));
                g.fillRect(rx + 4, cardY + 4, 22, 24);
                g.setColor(bd);
                g.drawRect(rx + 4, cardY + 4, 22, 24);
                string bTxt = !unlocked ? "K" + (si + 1) : ("#" + (si + 1));
                mFont.tahoma_7b_yellow.drawString(g, bTxt, rx + 15, cardY + 10, mFont.CENTER);

                if (filled)
                {
                    string nm = ssi.name;
                    if (nm.Length > 18) nm = nm.Substring(0, 16) + "..";
                    (si == 0 ? mFont.tahoma_7b_yellow : mFont.tahoma_7_yellow).drawString(g, nm, rx + 31, cardY + 4, mFont.LEFT);
                    mFont.tahoma_7_white.drawString(g, "Lv." + ssi.level + " • Bậc " + ssi.visualTier + " • LC " + FmtCompact(ssi.power), rx + 31, cardY + 17, mFont.LEFT);
                    if (si == 0)
                    {
                        DrawFlatBtn(g, rx + rw - 66, cardY + 6, 60, 20, 0x5C4312, 0xF5C542, "CHỦ LỰC", true);
                    }
                    else
                    {
                        DrawFlatBtn(g, rx + rw - 82, cardY + 6, 38, 20, 0x1D4E6B, 0x62B6FF, "ĐỔI", true);
                        DrawFlatBtn(g, rx + rw - 41, cardY + 6, 36, 20, 0x5C1B1B, 0xFF7777, "THÁO", false);
                    }
                }
                else if (unlocked)
                {
                    mFont.tahoma_7_white.drawString(g, "Slot " + (si + 1) + " đang trống", rx + 31, cardY + 4, mFont.LEFT);
                    mFont.tahoma_7_grey.drawString(g, "Gắn Pet trong Hành Trang để cùng đánh!", rx + 31, cardY + 17, mFont.LEFT);
                    DrawFlatBtn(g, rx + rw - 76, cardY + 6, 70, 20, 0x1E5E43, 0x55EE99, "+ GẮN PET", true);
                }
                else
                {
                    mFont.tahoma_7_grey.drawString(g, "Slot " + (si + 1) + " chưa mở khóa", rx + 31, cardY + 4, mFont.LEFT);
                    mFont.tahoma_7_yellow.drawString(g, "Cần 1 Khế Ước Đội Hình (#2425)", rx + 31, cardY + 17, mFont.LEFT);
                    bool canOpen = (slotTicketCount > 0 && si == unlockedSlots);
                    DrawFlatBtn(g, rx + rw - 76, cardY + 6, 70, 20, canOpen ? 0x6B4B12 : 0x2B2222, canOpen ? 0xF5C542 : 0x775555, "MỞ KHÓA", canOpen);
                }
                cardY += cardH + 4;
            }
        }

        private static bool HandleSquadTabClick(int rx, int ry, int rw, int rh)
        {
            if (GameCanvas.isPointerHoldIn(rx + rw - 84, ry, 84, 22))
            {
                ToggleShowAllSquadOnMap();
                GameCanvas.clearAllPointerEvent();
                return true;
            }
            int cardY = ry + 26;
            int cardH = 32;
            for (int si = 0; si < 5; si++)
            {
                if (GameCanvas.isPointerHoldIn(rx, cardY, rw, cardH))
                {
                    bool unlocked = (si < unlockedSlots);
                    SquadSlotInfo ssi = squadSlots[si];
                    bool filled = (unlocked && ssi != null && ssi.itemId > 0);
                    if (si == 0)
                    {
                        GameScr.info1.addInfo("Slot 1 là Pet đang đeo trên người!", 0);
                    }
                    else if (!unlocked)
                    {
                        SendUnlockSlot();
                    }
                    else if (filled)
                    {
                        if (GameCanvas.isPointerHoldIn(rx + rw - 41, cardY + 4, 38, 24))
                        {
                            SendSetLineupSlot(si, 0);
                        }
                        else
                        {
                            pickingSlotIdx = si;
                            bagPetPopupPage = 0;
                        }
                    }
                    else
                    {
                        pickingSlotIdx = si;
                        bagPetPopupPage = 0;
                    }
                    GameCanvas.clearAllPointerEvent();
                    return true;
                }
                cardY += cardH + 4;
            }
            return false;
        }

        private static void PaintSquadPickerPopup(mGraphics g, int px, int py, int pw, int ph)
        {
            int x = px + 46, y = py + 20, w = pw - 92, h = ph - 40;
            g.setColor(0x0E1626);
            g.fillRect(x, y, w, h);
            g.setColor(0xD4AF37);
            g.drawRect(x, y, w, h);
            g.setColor(0x1C2B45);
            g.fillRect(x + 1, y + 1, w - 2, 22);
            mFont.tahoma_7b_yellow.drawString(g, "CHỌN PET CHO SLOT " + (pickingSlotIdx + 1) + " (" + bagPets.Count + " Pet trong túi)", x + w / 2, y + 6, mFont.CENTER);

            int popY = y + 27;
            bool curHasPet = (pickingSlotIdx >= 1 && pickingSlotIdx < 5 && squadSlots[pickingSlotIdx] != null && squadSlots[pickingSlotIdx].itemId > 0);
            if (curHasPet)
            {
                DrawFlatBtn(g, x + 10, popY, w - 20, 20, 0x552222, 0xFF7777, "[ Tháo Pet khỏi Slot " + (pickingSlotIdx + 1) + " ]", false);
                popY += 24;
            }

            int perPage = curHasPet ? 4 : 5;
            int totalPages = System.Math.Max(1, (bagPets.Count + perPage - 1) / perPage);
            if (bagPetPopupPage >= totalPages) bagPetPopupPage = totalPages - 1;
            if (bagPetPopupPage < 0) bagPetPopupPage = 0;
            int start = bagPetPopupPage * perPage;

            if (bagPets.Count == 0)
            {
                mFont.tahoma_7_white.drawString(g, "Chưa có Pet Chiến Đấu nào khác trong Hành Trang!", x + w / 2, popY + 26, mFont.CENTER);
                mFont.tahoma_7_grey.drawString(g, "Gắp thêm Pet tại Máy Gắp Thú để lập đội hình 5 Pet.", x + w / 2, popY + 42, mFont.CENTER);
            }
            for (int i = start; i < bagPets.Count && i < start + perPage; i++)
            {
                BagPetOption bpo = bagPets[i];
                int inSlot = FindSlotOfBagPet(bpo.itemId);
                g.setColor(inSlot > 0 ? 0x1E2F26 : 0x182640);
                g.fillRect(x + 10, popY, w - 20, 25);
                g.setColor(inSlot > 0 ? 0x55EE99 : 0x4FA8FF);
                g.drawRect(x + 10, popY, w - 20, 25);
                mFont.tahoma_7b_yellow.drawString(g, bpo.name, x + 16, popY + 3, mFont.LEFT);
                mFont.tahoma_7_white.drawString(g, "Lv." + bpo.level + " • Đột phá Bậc " + bpo.tier, x + 16, popY + 14, mFont.LEFT);
                if (inSlot > 0)
                {
                    DrawFlatBtn(g, x + w - 78, popY + 3, 62, 19, 0x4A3A14, 0xF5C542, "Ở SLOT " + inSlot, true);
                }
                else
                {
                    DrawFlatBtn(g, x + w - 78, popY + 3, 62, 19, 0x1E5E43, 0x55EE99, "+ CHỌN", true);
                }
                popY += 28;
            }

            if (totalPages > 1)
            {
                DrawFlatBtn(g, x + 10, y + h - 24, 58, 19, 0x1A253D, 0x4A608A, "< TRƯỚC", false);
                mFont.tahoma_7_yellow.drawString(g, "Trang " + (bagPetPopupPage + 1) + "/" + totalPages, x + w / 2 - 18, y + h - 19, mFont.CENTER);
                DrawFlatBtn(g, x + w - 134, y + h - 24, 58, 19, 0x1A253D, 0x4A608A, "SAU >", false);
            }
            DrawFlatBtn(g, x + w - 68, y + h - 24, 58, 19, 0x3A1818, 0xC94A4A, "ĐÓNG", false);
        }

        public override void updateKey()
        {
            int pw = 460;
            int ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;

            if (GameCanvas.keyPressed[15])
            {
                GameCanvas.clearKeyPressed();
                if (showToyPopup) { showToyPopup = false; return; }
                GameScr.gI().switchToMe();
                return;
            }
            if (!GameCanvas.isPointerJustRelease) return;

            // Squad pet picker popup clicks
            if (pickingSlotIdx >= 1 && pickingSlotIdx <= 4)
            {
                int x = px + 46, y = py + 20, w = pw - 92, h = ph - 40;
                int popY = y + 27;
                bool curHasPet = (squadSlots[pickingSlotIdx] != null && squadSlots[pickingSlotIdx].itemId > 0);
                if (curHasPet)
                {
                    if (GameCanvas.isPointerHoldIn(x + 10, popY, w - 20, 20))
                    {
                        SendSetLineupSlot(pickingSlotIdx, 0);
                        pickingSlotIdx = -1;
                        GameCanvas.clearAllPointerEvent();
                        return;
                    }
                    popY += 24;
                }
                int perPage = curHasPet ? 4 : 5;
                int totalPages = System.Math.Max(1, (bagPets.Count + perPage - 1) / perPage);
                if (totalPages > 1)
                {
                    if (GameCanvas.isPointerHoldIn(x + 10, y + h - 24, 58, 19))
                    {
                        if (bagPetPopupPage > 0) bagPetPopupPage--;
                        GameCanvas.clearAllPointerEvent();
                        return;
                    }
                    if (GameCanvas.isPointerHoldIn(x + w - 134, y + h - 24, 58, 19))
                    {
                        if (bagPetPopupPage < totalPages - 1) bagPetPopupPage++;
                        GameCanvas.clearAllPointerEvent();
                        return;
                    }
                }
                int start = bagPetPopupPage * perPage;
                for (int i = start; i < bagPets.Count && i < start + perPage; i++)
                {
                    if (GameCanvas.isPointerHoldIn(x + 10, popY, w - 20, 25))
                    {
                        SendSetLineupSlot(pickingSlotIdx, bagPets[i].itemId);
                        pickingSlotIdx = -1;
                        GameCanvas.clearAllPointerEvent();
                        return;
                    }
                    popY += 28;
                }
                if (GameCanvas.isPointerHoldIn(x + w - 68, y + h - 24, 58, 19) || !GameCanvas.isPointerHoldIn(x, y, w, h))
                {
                    pickingSlotIdx = -1;
                    GameCanvas.clearAllPointerEvent();
                    return;
                }
                return;
            }

            // Visual tier arrows & 5-slot squad bar clicks (left stage area)
            if (hasActivePet && !showToyPopup)
            {
                int _slx = px + 10, _sly = py + 32, _slw = 152, _sStageH = 166;
                if (petTier > 0)
                {
                    int vy = _sly + _sStageH - 42;
                    if (GameCanvas.isPointerHoldIn(_slx + 4, vy, 28, 17))
                    {
                        int nextV = GetEffectiveVisualTier() - 1;
                        if (nextV < 0) nextV = petTier;
                        SendSetVisualTier(petItemId, nextV);
                        GameCanvas.clearAllPointerEvent();
                        return;
                    }
                    if (GameCanvas.isPointerHoldIn(_slx + _slw - 32, vy, 28, 17))
                    {
                        int nextV = GetEffectiveVisualTier() + 1;
                        if (nextV > petTier) nextV = 0;
                        SendSetVisualTier(petItemId, nextV);
                        GameCanvas.clearAllPointerEvent();
                        return;
                    }
                }
                int swSlot = (_slw - 10) / 5;
                for (int si = 0; si < 5; si++)
                {
                    int sx = _slx + 4 + si * swSlot;
                    int sy = _sly + _sStageH - 20;
                    if (GameCanvas.isPointerHoldIn(sx, sy, swSlot - 2, 18))
                    {
                        if (si == 0)
                        {
                            GameScr.info1.addInfo("Slot 1 là Pet đang đeo trên người!", 0);
                        }
                        else if (si >= unlockedSlots)
                        {
                            SendUnlockSlot();
                        }
                        else
                        {
                            pickingSlotIdx = si;
                            bagPetPopupPage = 0;
                        }
                        GameCanvas.clearAllPointerEvent();
                        return;
                    }
                }
            }

                        // Toy popup clicks
            if (showToyPopup)
            {
                int x = px + 54, y = py + 24, w = pw - 108, h = ph - 48;
                int popY = y + 26;
                if (equippedToyId > 0)
                {
                    if (GameCanvas.isPointerHoldIn(x + 10, popY, w - 20, 21))
                    {
                        sendAction(6, 0);
                        showToyPopup = false;
                        GameCanvas.clearAllPointerEvent();
                        return;
                    }
                    popY += 26;
                }
                int perPage = (equippedToyId > 0) ? 4 : 5;
                int totalPages = System.Math.Max(1, (bagToys.Count + perPage - 1) / perPage);
                if (totalPages > 1)
                {
                    if (GameCanvas.isPointerHoldIn(x + 10, y + h - 26, 60, 20))
                    {
                        if (toyPopupPage > 0) toyPopupPage--;
                        GameCanvas.clearAllPointerEvent();
                        return;
                    }
                    if (GameCanvas.isPointerHoldIn(x + w - 70, y + h - 26, 60, 20))
                    {
                        if (toyPopupPage < totalPages - 1) toyPopupPage++;
                        GameCanvas.clearAllPointerEvent();
                        return;
                    }
                }
                else if (GameCanvas.isPointerHoldIn(x + w / 2 - 44, y + h - 26, 88, 20))
                {
                    showToyPopup = false;
                    GameCanvas.clearAllPointerEvent();
                    return;
                }

                int st = toyPopupPage * perPage;
                int en = System.Math.Min(bagToys.Count, st + perPage);
                for (int i = st; i < en; i++)
                {
                    if (GameCanvas.isPointerHoldIn(x + 10, popY, w - 20, 26))
                    {
                        sendEquipToy(bagToys[i].itemId);
                        showToyPopup = false;
                        GameCanvas.clearAllPointerEvent();
                        return;
                    }
                    popY += 29;
                }
                if (!GameCanvas.isPointerHoldIn(x, y, w, h))
                {
                    showToyPopup = false;
                    GameCanvas.clearAllPointerEvent();
                }
                return;
            }

            // Header tabs & Close X
            int tx = px + 128;
            if (GameCanvas.isPointerHoldIn(px + pw - 26, py + 2, 24, 24))
            {
                GameScr.gI().switchToMe();
                GameCanvas.clearAllPointerEvent();
                return;
            }
            if (GameCanvas.isPointerHoldIn(tx, py + 4, 58, 20))
            {
                _uiTab = 0;
                GameCanvas.clearAllPointerEvent();
                return;
            }
            if (GameCanvas.isPointerHoldIn(tx + 60, py + 4, 54, 20))
            {
                _uiTab = 3;
                GameCanvas.clearAllPointerEvent();
                return;
            }
            if (GameCanvas.isPointerHoldIn(tx + 116, py + 4, 54, 20))
            {
                _uiTab = 1;
                GameCanvas.clearAllPointerEvent();
                return;
            }
            if (GameCanvas.isPointerHoldIn(tx + 172, py + 4, 54, 20))
            {
                _uiTab = 2;
                sendAction(9, 0);
                GameCanvas.clearAllPointerEvent();
                return;
            }
            if (GameCanvas.isPointerHoldIn(tx + 228, py + 4, 54, 20))
            {
                ZeusPetArenaScr.OpenFromPetScr();
                GameCanvas.clearAllPointerEvent();
                return;
            }

            if (_uiTab == 2) return;

            if (!hasActivePet)
            {
                if (GameCanvas.isPointerHoldIn(px + pw / 2 - 48, py + 145, 96, 24))
                {
                    GameScr.gI().switchToMe();
                    GameCanvas.clearAllPointerEvent();
                }
                return;
            }

            int lx = px + 10, ly = py + 36, lw = 156, stageH = 174;
            // Tap Pet stage to play trick
            if (GameCanvas.isPointerHoldIn(lx, ly, lw, stageH))
            {
                if (_previewSpine != null) _previewSpine.PlayAnim("paobu", false);
                sendAction(4, 0);
                GameCanvas.clearAllPointerEvent();
                return;
            }
            // Combat Mode segmented bar
            int my = ly + stageH + 6;
            int mw = (lw - 4) / 3;
            if (GameCanvas.isPointerHoldIn(lx, my, mw, 22)) { sendAction(3, 0); GameCanvas.clearAllPointerEvent(); return; }
            if (GameCanvas.isPointerHoldIn(lx + mw + 2, my, mw, 22)) { sendAction(3, 1); GameCanvas.clearAllPointerEvent(); return; }
            if (GameCanvas.isPointerHoldIn(lx + (mw + 2) * 2, my, lw - (mw + 2) * 2, 22)) { sendAction(3, 2); GameCanvas.clearAllPointerEvent(); return; }

            int rx = lx + lw + 10, ry = ly, rw = pw - (rx - px) - 10, rh = ph - 46;
            if (_uiTab == 0)
            {
                int c1h = 112;
                int c2y = ry + c1h + 6;
                int c2h = rh - c1h - 6;
                int by = c2y + c2h - 30;
                int bw4 = (rw - 28) / 4;
                if (GameCanvas.isPointerHoldIn(rx + 8, by, bw4, 24)) { sendAction(1, 1); GameCanvas.clearAllPointerEvent(); return; }
                if (GameCanvas.isPointerHoldIn(rx + 12 + bw4, by, bw4, 24)) { sendAction(1, 10); GameCanvas.clearAllPointerEvent(); return; }
                if (GameCanvas.isPointerHoldIn(rx + 16 + bw4 * 2, by, bw4, 24)) { sendAction(2, 0); GameCanvas.clearAllPointerEvent(); return; }
                if (GameCanvas.isPointerHoldIn(rx + 20 + bw4 * 3, by, rw - 28 - bw4 * 3, 24)) { sendAction(7, 0); GameCanvas.clearAllPointerEvent(); return; }
            }
            else if (_uiTab == 3)
            {
                if (HandleSquadTabClick(rx, ry, rw, rh)) return;
            }
            else
            {
                // DOI / THAO button or Toy Icon
                if (GameCanvas.isPointerHoldIn(rx + rw - 68, ry + 8, 62, 22) || GameCanvas.isPointerHoldIn(rx + 8, ry + 13, 40, 40))
                {
                    showToyPopup = true;
                    toyPopupPage = 0;
                    GameCanvas.clearAllPointerEvent();
                    return;
                }
                // GHEP SAO DO CHOI button
                if (GameCanvas.isPointerHoldIn(rx + rw - 68, ry + 35, 62, 22))
                {
                    sendAction(8, 0);
                    GameCanvas.clearAllPointerEvent();
                    return;
                }
            }
        }
    }
}

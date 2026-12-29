using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game3
{

// Giao dien Nuoi Pet Chien Dau 3 cot v2 (cmd = 122):
// Cot 1 (Trai): Pet Spine 60 FPS (daiji) + O Deo Do Choi + Nut lam tro
// Cot 2 (Giua): Cap do, thanh EXP, cho an x1/x10, dot pha Skin, che do chien dau
// Cot 3 (Phai): Luc chien Pet, 8 chi so doc lap (HP/Dame/Giap/No PvP/Crit/Ne/Chinh Xac/Toc Danh) & Bi dong Chu nhan
public class ZeusBattlePetScr : mScreen
{
    private static ZeusBattlePetScr _instance;
    public static ZeusBattlePetScr gI()
    {
        if (_instance == null) _instance = new ZeusBattlePetScr();
        return _instance;
    }

    public class BagToyInfo
    {
        public int itemId;
        public string name;
        public string desc;
        public int qty;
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
    private static bool _showToyPopup = false;

    private static ZeusSpinePetInstance _previewSpine;
    private static string _previewKey = "";
    private static int _previewTier = -1;
    private static float _previewLastTime = -1f;

    public static void open()
    {
        ZeusUI.Load();
        _showToyPopup = false;
        sendAction(0, 0);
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
                ZeusBattlePetVfx.OnPetAction(ownerId, actType, tx, ty, dmg, sp);
            }
            else if (sub == 3)
            {
                int ownerId = msg.reader().readInt();
                string sp = msg.reader().readUTF();
                ZeusBattlePetVfx.OnPetSpeech(ownerId, sp);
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
        if (_previewSpine == null || _previewKey != petKey || _previewTier != petTier)
        {
            if (_previewSpine != null) _previewSpine.Dispose();
            _previewSpine = new ZeusSpinePetInstance(petKey, petTier, 256);
            _previewKey = petKey;
            _previewTier = petTier;
        }
    }

    private static int GetRarityColor()
    {
        if (!string.IsNullOrEmpty(petRarity))
        {
            if (petRarity.Contains("Thần")) return 0xD9381E;
            if (petRarity.Contains("Truyền")) return 0x8E35D8;
        }
        return 0x1E88E5;
    }

    private static string FmtNum(long v)
    {
        if (v >= 1000000L) return (v / 1000000.0).ToString("0.0") + "M";
        if (v >= 10000L) return (v / 1000.0).ToString("0.0") + "K";
        return v.ToString();
    }

    public override void paint(mGraphics g)
    {
        GameScr.gI().paint(g);
        g.setColor(0, 0.62f);
        g.fillRect(0, 0, GameCanvas.w, GameCanvas.h);

        int pw = 428;
        int ph = 268;
        int px = (GameCanvas.w - pw) / 2;
        int py = (GameCanvas.h - ph) / 2;

        string subTitle = hasActivePet
            ? (petRarity + "  •  Skin Bậc " + petTier + "/" + petMaxTier + "  •  Cấp " + petLevel + "/" + petLevelCap)
            : "Đeo Pet Chiến Đấu vào ô Pet để mở khóa";
        ZeusUI.DrawDragonFrame(g, false, px, py, "NUÔI PET CHIẾN ĐẤU", subTitle);

        if (!hasActivePet)
        {
            int emptyX = px + 34;
            int emptyY = py + 76;
            int emptyW = pw - 68;
            int emptyH = 138;
            g.setColor(0x111726);
            g.fillRect(emptyX, emptyY, emptyW, emptyH);
            g.setColor(0xD4AF37);
            g.drawRect(emptyX, emptyY, emptyW, emptyH);
            mFont.tahoma_7b_yellow.drawString(g, "CHƯA ĐEO PET CHIẾN ĐẤU", px + pw / 2, emptyY + 22, mFont.CENTER);
            mFont.tahoma_7_white.drawString(g, "Hãy trang bị 1 trong 9 Pet Chiến Đấu đặc biệt vào ô Pet", px + pw / 2, emptyY + 48, mFont.CENTER);
            mFont.tahoma_7_white.drawString(g, "(Ngộ Không, Lữ Bố, Quan Vũ, Gia Cát, Cleopatra...)", px + pw / 2, emptyY + 64, mFont.CENTER);
            mFont.tahoma_7_yellow.drawString(g, "Chỉ số riêng • Ô Đồ Chơi • Đột phá Skin • Sẵn sàng Đấu Pet", px + pw / 2, emptyY + 90, mFont.CENTER);
            ZeusUI.DrawDragonBtn(g, px + pw / 2 - 58, emptyY + 108, 116, 22, 1, "ĐÓNG LẠI");
            return;
        }

        int colY = py + 52;
        int colH = 198;

        // ============================================================
        // CỘT 1 (TRÁI): SÂN KHẤU PET + Ô ĐEO ĐỒ CHƠI + LÀM TRÒ
        // ============================================================
        int c1x = px + 18;
        int c1w = 122;
        int stageH = 134;
        g.setColor(0x0D1220);
        g.fillRect(c1x, colY, c1w, stageH);
        g.setColor(0x1A233A);
        g.fillRect(c1x + 2, colY + 2, c1w - 4, stageH - 4);
        g.setColor(0x2A3A5C);
        g.fillRect(c1x + 14, colY + stageH - 32, c1w - 28, 8);
        g.setColor(0xD4AF37);
        g.drawRect(c1x, colY, c1w, stageH);

        // Rarity badge
        g.setColor(GetRarityColor());
        g.fillRect(c1x + 5, colY + 4, 58, 13);
        g.setColor(0xFFD966);
        g.drawRect(c1x + 5, colY + 4, 58, 13);
        mFont.tahoma_7_white.drawString(g, petRarity, c1x + 34, colY + 5, mFont.CENTER);

        // Tier stars
        int starX = c1x + c1w - 6;
        for (int s = petMaxTier; s >= 1; s--)
        {
            g.setColor(petTier >= s ? 0xFFD54F : 0x3A4358);
            g.fillRect(starX - 6, colY + 7, 6, 6);
            starX -= 8;
        }

        // Live 60 FPS Spine Pet (daiji)
        EnsurePreviewSpine();
        if (_previewSpine != null && _previewSpine.IsReady && UnityEngine.Event.current != null && UnityEngine.Event.current.type == UnityEngine.EventType.Repaint)
        {
            float now = Time.realtimeSinceStartup;
            float dt = (_previewLastTime < 0f) ? 0.016f : (float)System.Math.Min(0.05, System.Math.Max(0.001, (double)(now - _previewLastTime)));
            _previewLastTime = now;
            _previewSpine.StepAndRender(dt, false);

            int zoom = mGraphics.zoomLevel;
            if (zoom < 1) zoom = 1;
            Color prev = GUI.color;
            GUI.color = Color.white;
            int drawSz = 94;
            int dx = c1x + (c1w - drawSz) / 2;
            GUI.DrawTexture(new Rect(dx * zoom, (colY + 14) * zoom, drawSz * zoom, drawSz * zoom), _previewSpine.Texture);
            GUI.color = prev;
        }

        g.setColor(0x090D18);
        g.fillRect(c1x + 2, colY + stageH - 22, c1w - 4, 20);
        mFont.tahoma_7b_yellow.drawString(g, petName, c1x + c1w / 2, colY + stageH - 20, mFont.CENTER);

        // Ô ĐEO ĐỒ CHƠI (ngay dưới sân khấu Pet)
        int toyY = colY + stageH + 4;
        int toyH = 38;
        g.setColor(0x141A2C);
        g.fillRect(c1x, toyY, c1w, toyH);
        g.setColor(equippedToyId > 0 ? 0xF5C542 : 0x52658C);
        g.drawRect(c1x, toyY, c1w, toyH);
        if (equippedToyId > 0)
        {
            mFont.tahoma_7_yellow.drawString(g, "Đồ chơi: " + equippedToyName, c1x + c1w / 2, toyY + 3, mFont.CENTER);
            string shortDesc = equippedToyDesc.Length > 24 ? equippedToyDesc.Substring(0, 24) + ".." : equippedToyDesc;
            mFont.tahoma_7_white.drawString(g, shortDesc, c1x + c1w / 2, toyY + 15, mFont.CENTER);
            mFont.tahoma_7_green.drawString(g, "[Chạm để Đổi / Tháo]", c1x + c1w / 2, toyY + 26, mFont.CENTER);
        }
        else
        {
            mFont.tahoma_7b_yellow.drawString(g, "Ô ĐỒ CHƠI (TRỐNG)", c1x + c1w / 2, toyY + 5, mFont.CENTER);
            mFont.tahoma_7_white.drawString(g, "Chạm để đeo (" + bagToys.Count + " có sẵn)", c1x + c1w / 2, toyY + 19, mFont.CENTER);
        }

        // Nút làm trò
        ZeusUI.DrawDragonBtn(g, c1x, toyY + toyH + 4, c1w, 18, 0, "CHỌC LÀM TRÒ ♥" + petAffection);

        // ============================================================
        // CỘT 2 (GIỮA): CẤP ĐỘ, EXP, CHO ĂN, ĐỘT PHÁ & CHẾ ĐỘ
        // ============================================================
        int c2x = c1x + c1w + 6;
        int c2w = 136;
        ZeusUI.DrawParchmentBox(g, c2x, colY, c2w, colH);

        g.setColor(0x161E32);
        g.fillRect(c2x + 4, colY + 4, c2w - 8, 16);
        g.setColor(0xD4AF37);
        g.drawRect(c2x + 4, colY + 4, c2w - 8, 16);
        mFont.tahoma_7b_yellow.drawString(g, "CẤP ĐỘ & NUÔI PET", c2x + c2w / 2, colY + 6, mFont.CENTER);

        int y2 = colY + 25;
        mFont.tahoma_7b_dark.drawString(g, "Cấp " + petLevel + " / " + petLevelCap, c2x + 7, y2, mFont.LEFT);
        mFont.tahoma_7b_red.drawString(g, "Bậc " + petTier + "/" + petMaxTier, c2x + c2w - 7, y2, mFont.RIGHT);
        y2 += 14;

        int barW = c2w - 14;
        g.setColor(0x161B28);
        g.fillRect(c2x + 7, y2, barW, 13);
        int fillW = (petExpNeed > 0) ? (int)((barW - 2) * System.Math.Min(1.0, (double)petExp / (double)petExpNeed)) : 0;
        if (fillW > 0)
        {
            g.setColor(0x28C76F);
            g.fillRect(c2x + 8, y2 + 1, fillW, 11);
            g.setColor(0x6EE7B7);
            g.fillRect(c2x + 8, y2 + 1, fillW, 3);
        }
        g.setColor(0xD4AF37);
        g.drawRect(c2x + 7, y2, barW, 13);
        mFont.tahoma_7_white.drawString(g, petExp + " / " + petExpNeed, c2x + c2w / 2, y2 + 1, mFont.CENTER);
        y2 += 18;

        g.setColor(0x141B2D);
        g.fillRect(c2x + 6, y2, c2w - 12, 30);
        g.setColor(0x52658C);
        g.drawRect(c2x + 6, y2, c2w - 12, 30);
        mFont.tahoma_7_yellow.drawString(g, "Thịt nướng: " + foodCount + " (+500 EXP)", c2x + c2w / 2, y2 + 3, mFont.CENTER);
        mFont.tahoma_7_white.drawString(g, "Đá đột phá: " + stoneCount + " / " + stoneNeed, c2x + c2w / 2, y2 + 16, mFont.CENTER);
        y2 += 35;

        int feedW = (c2w - 16) / 2;
        ZeusUI.DrawDragonBtn(g, c2x + 6, y2, feedW, 24, 2, "CHO ĂN x1");
        ZeusUI.DrawDragonBtn(g, c2x + 10 + feedW, y2, feedW, 24, 2, "CHO ĂN x10");
        y2 += 28;

        int canBt = (petTier < petMaxTier && petLevel >= petLevelCap && stoneCount >= stoneNeed) ? 1 : 0;
        string btLbl = (petTier >= petMaxTier) ? "ĐÃ ĐỘT PHÁ TỐI ĐA" : ("ĐỘT PHÁ SKIN +" + (petTier + 1));
        ZeusUI.DrawDragonBtn(g, c2x + 6, y2, c2w - 12, 24, canBt, btLbl);
        y2 += 30;

        mFont.tahoma_7b_dark.drawString(g, "CHẾ ĐỘ CHIẾN ĐẤU", c2x + c2w / 2, y2, mFont.CENTER);
        y2 += 13;
        int mw = (c2w - 18) / 3;
        ZeusUI.DrawDragonBtn(g, c2x + 6, y2, mw, 22, petMode == 0 ? 1 : 0, "CÔNG");
        ZeusUI.DrawDragonBtn(g, c2x + 9 + mw, y2, mw, 22, petMode == 1 ? 1 : 0, "THỦ");
        ZeusUI.DrawDragonBtn(g, c2x + 12 + mw * 2, y2, mw, 22, petMode == 2 ? 1 : 0, "NGHỈ");

        // ============================================================
        // CỘT 3 (PHẢI): LỰC CHIẾN + 8 CHỈ SỐ RIÊNG + BỊ ĐỘNG CHỦ NHÂN
        // ============================================================
        int c3x = c2x + c2w + 6;
        int c3w = 122;
        g.setColor(0x0E1424);
        g.fillRect(c3x, colY, c3w, colH);
        g.setColor(0x182238);
        g.fillRect(c3x + 2, colY + 2, c3w - 4, colH - 4);
        g.setColor(0xD4AF37);
        g.drawRect(c3x, colY, c3w, colH);

        // Header Lực Chiến Pet
        g.setColor(0x281B0E);
        g.fillRect(c3x + 4, colY + 4, c3w - 8, 17);
        g.setColor(0xF5C542);
        g.drawRect(c3x + 4, colY + 4, c3w - 8, 17);
        mFont.tahoma_7b_yellow.drawString(g, "LỰC CHIẾN: " + FmtNum(petPower), c3x + c3w / 2, colY + 6, mFont.CENTER);

        // 8 chỉ số riêng của Pet (2 cột gọn đẹp)
        int y3 = colY + 26;
        int lx = c3x + 6;
        int rx = c3x + c3w / 2 + 2;
        mFont.tahoma_7_white.drawString(g, "HP: " + FmtNum(petHp), lx, y3, mFont.LEFT);
        mFont.tahoma_7_yellow.drawString(g, "Dame: " + FmtNum(petAtk), rx, y3, mFont.LEFT);
        y3 += 13;
        mFont.tahoma_7_white.drawString(g, "Giáp: " + FmtNum(petDef), lx, y3, mFont.LEFT);
        mFont.tahoma_7_yellow.drawString(g, "Nộ: " + petRageStart + "/100", rx, y3, mFont.LEFT);
        y3 += 13;
        mFont.tahoma_7_white.drawString(g, "Crit: " + petCrit + "%", lx, y3, mFont.LEFT);
        mFont.tahoma_7_white.drawString(g, "Né: " + petDodge + "%", rx, y3, mFont.LEFT);
        y3 += 13;
        mFont.tahoma_7_white.drawString(g, "C.Xác: " + petAcc + "%", lx, y3, mFont.LEFT);
        mFont.tahoma_7_green.drawString(g, "Tốc: " + (petAspd / 100.0).ToString("0.00"), rx, y3, mFont.LEFT);
        y3 += 14;
        mFont.tahoma_7_grey.drawString(g, "(Nộ tích khi đánh/mất HP PvP)", c3x + c3w / 2, y3, mFont.CENTER);
        y3 += 14;

        // Divider + Bị động cộng Chủ Nhân
        g.setColor(0x3B4C73);
        g.fillRect(c3x + 6, y3, c3w - 12, 1);
        y3 += 5;
        mFont.tahoma_7b_yellow.drawString(g, "BỊ ĐỘNG CHỦ NHÂN", c3x + c3w / 2, y3, mFont.CENTER);
        y3 += 13;
        mFont.tahoma_7_green.drawString(g, "+" + bonusStatPct + "% HP / KI / SĐ", c3x + c3w / 2, y3, mFont.CENTER);
        y3 += 12;
        mFont.tahoma_7_green.drawString(g, "+" + bonusCrit + "% Chí Mạng", c3x + c3w / 2, y3, mFont.CENTER);
        y3 += 12;
        mFont.tahoma_7_white.drawString(g, "(Nhân thêm vào Pet cũ)", c3x + c3w / 2, y3, mFont.CENTER);
        y3 += 15;

        // Tuyệt chiêu
        g.setColor(0x3B4C73);
        g.fillRect(c3x + 6, y3, c3w - 12, 1);
        y3 += 5;
        mFont.tahoma_7b_yellow.drawString(g, "TUYỆT CHIÊU", c3x + c3w / 2, y3, mFont.CENTER);
        y3 += 12;
        mFont.tahoma_7_yellow.drawString(g, petSkillName, c3x + c3w / 2, y3, mFont.CENTER);
        y3 += 12;
        int shieldPct = System.Math.Min(55, 25 + petTier * 5);
        mFont.tahoma_7_white.drawString(g, "2.4x AoE • Khiên -" + shieldPct + "%", c3x + c3w / 2, y3, mFont.CENTER);

        // ============================================================
        // POPUP CHỌN / THÁO ĐỒ CHƠI PET
        // ============================================================
        if (_showToyPopup)
        {
            g.setColor(0, 0.55f);
            g.fillRect(px, py, pw, ph);
            int popW = 248;
            int popH = 178;
            int popX = (GameCanvas.w - popW) / 2;
            int popY = (GameCanvas.h - popH) / 2;
            g.setColor(0x101728);
            g.fillRect(popX, popY, popW, popH);
            g.setColor(0xF5C542);
            g.drawRect(popX, popY, popW, popH);
            mFont.tahoma_7b_yellow.drawString(g, "CHỌN ĐỒ CHƠI CHO PET", popX + popW / 2, popY + 7, mFont.CENTER);

            int ry = popY + 24;
            if (equippedToyId > 0)
            {
                ZeusUI.DrawDragonBtn(g, popX + 12, ry, popW - 24, 22, 1, "THÁO: " + equippedToyName);
                ry += 26;
            }
            if (bagToys.Count == 0)
            {
                mFont.tahoma_7_white.drawString(g, "Chưa có Đồ Chơi Pet trong hành trang", popX + popW / 2, ry + 18, mFont.CENTER);
                mFont.tahoma_7_yellow.drawString(g, "(ID: 2361 - 2365)", popX + popW / 2, ry + 34, mFont.CENTER);
            }
            else
            {
                int maxShow = System.Math.Min(4, bagToys.Count);
                for (int i = 0; i < maxShow; i++)
                {
                    BagToyInfo bt = bagToys[i];
                    g.setColor(0x1B2640);
                    g.fillRect(popX + 12, ry, popW - 24, 26);
                    g.setColor(0x5B74A8);
                    g.drawRect(popX + 12, ry, popW - 24, 26);
                    mFont.tahoma_7_yellow.drawString(g, bt.name + " (x" + bt.qty + ")", popX + 18, ry + 2, mFont.LEFT);
                    mFont.tahoma_7_white.drawString(g, bt.desc, popX + 18, ry + 13, mFont.LEFT);
                    ry += 29;
                }
            }
            ZeusUI.DrawDragonBtn(g, popX + popW / 2 - 44, popY + popH - 25, 88, 20, 0, "ĐÓNG");
        }
    }

    public override void updateKey()
    {
        int pw = 428;
        int ph = 268;
        int px = (GameCanvas.w - pw) / 2;
        int py = (GameCanvas.h - ph) / 2;

        if (GameCanvas.keyPressed[15])
        {
            GameCanvas.clearKeyPressed();
            if (_showToyPopup) { _showToyPopup = false; return; }
            GameScr.gI().switchToMe();
            return;
        }

        if (!GameCanvas.isPointerJustRelease) return;

        // Popup Đồ Chơi click handling
        if (_showToyPopup)
        {
            int popW = 248;
            int popH = 178;
            int popX = (GameCanvas.w - popW) / 2;
            int popY = (GameCanvas.h - popH) / 2;

            if (GameCanvas.isPointerHoldIn(popX + popW / 2 - 44, popY + popH - 25, 88, 20) ||
                !GameCanvas.isPointerHoldIn(popX, popY, popW, popH))
            {
                _showToyPopup = false;
                GameCanvas.clearAllPointerEvent();
                return;
            }
            int ry = popY + 24;
            if (equippedToyId > 0)
            {
                if (GameCanvas.isPointerHoldIn(popX + 12, ry, popW - 24, 22))
                {
                    sendAction(6, 0);
                    _showToyPopup = false;
                    GameCanvas.clearAllPointerEvent();
                    return;
                }
                ry += 26;
            }
            int maxShow = System.Math.Min(4, bagToys.Count);
            for (int i = 0; i < maxShow; i++)
            {
                if (GameCanvas.isPointerHoldIn(popX + 12, ry, popW - 24, 26))
                {
                    sendEquipToy(bagToys[i].itemId);
                    _showToyPopup = false;
                    GameCanvas.clearAllPointerEvent();
                    return;
                }
                ry += 29;
            }
            GameCanvas.clearAllPointerEvent();
            return;
        }

        // Close X button
        if (GameCanvas.isPointerHoldIn(px + pw - 36, py + 4, 34, 34))
        {
            GameScr.gI().switchToMe();
            GameCanvas.clearAllPointerEvent();
            return;
        }

        if (!hasActivePet)
        {
            int emptyY = py + 76;
            if (GameCanvas.isPointerHoldIn(px + pw / 2 - 58, emptyY + 108, 116, 22))
            {
                GameScr.gI().switchToMe();
                GameCanvas.clearAllPointerEvent();
            }
            return;
        }

        int colY = py + 52;
        int c1x = px + 18;
        int c1w = 122;
        int stageH = 134;
        int toyY = colY + stageH + 4;
        int toyH = 38;

        // Touch Pet stage or Trick button
        if (GameCanvas.isPointerHoldIn(c1x, colY, c1w, stageH) ||
            GameCanvas.isPointerHoldIn(c1x, toyY + toyH + 4, c1w, 18))
        {
            sendAction(4, 0);
            if (_previewSpine != null) _previewSpine.PlayAnim("paobu", false);
            GameCanvas.clearAllPointerEvent();
            return;
        }

        // Touch Toy Slot -> open Toy Popup
        if (GameCanvas.isPointerHoldIn(c1x, toyY, c1w, toyH))
        {
            _showToyPopup = true;
            GameCanvas.clearAllPointerEvent();
            return;
        }

        int c2x = c1x + c1w + 6;
        int c2w = 136;
        int yFeed = colY + 25 + 14 + 18 + 35;
        int feedW = (c2w - 16) / 2;

        if (GameCanvas.isPointerHoldIn(c2x + 6, yFeed, feedW, 24))
        {
            sendAction(1, 1);
            GameCanvas.clearAllPointerEvent();
            return;
        }
        if (GameCanvas.isPointerHoldIn(c2x + 10 + feedW, yFeed, feedW, 24))
        {
            sendAction(1, 10);
            GameCanvas.clearAllPointerEvent();
            return;
        }

        int yBt = yFeed + 28;
        if (GameCanvas.isPointerHoldIn(c2x + 6, yBt, c2w - 12, 24))
        {
            sendAction(2, 0);
            GameCanvas.clearAllPointerEvent();
            return;
        }

        int yMode = yBt + 30 + 13;
        int mw = (c2w - 18) / 3;
        for (int mIdx = 0; mIdx < 3; mIdx++)
        {
            int mx = c2x + 6 + mIdx * (mw + 3);
            if (GameCanvas.isPointerHoldIn(mx, yMode, mw, 22))
            {
                sendAction(3, (sbyte)mIdx);
                GameCanvas.clearAllPointerEvent();
                return;
            }
        }
    }
}
}

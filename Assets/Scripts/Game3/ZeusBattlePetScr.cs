using System;
using UnityEngine;

namespace Game3
{

// Giao dien Nuoi Pet Chien Dau 3 cot (cmd = 122):
// Cot 1 (Trai): Pet Spine 60 FPS tu the dung (daiji) + cham lam tro
// Cot 2 (Giua): Cap do, thanh EXP, cho an x1/x10, dot pha Skin, che do chien dau
// Cot 3 (Phai): Chi so Pet, chi so cong Chu nhan & ky nang
public class ZeusBattlePetScr : mScreen
{
    private static ZeusBattlePetScr _instance;
    public static ZeusBattlePetScr gI()
    {
        if (_instance == null) _instance = new ZeusBattlePetScr();
        return _instance;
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
    public static int petAtkPct = 0;
    public static int foodCount = 0;
    public static int stoneCount = 0;
    public static int stoneNeed = 5;

    private static ZeusSpinePetInstance _previewSpine;
    private static string _previewKey = "";
    private static int _previewTier = -1;
    private static float _previewLastTime = -1f;

    public static void open()
    {
        ZeusUI.Load();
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
                    petAtkPct = msg.reader().readInt();
                    foodCount = msg.reader().readInt();
                    stoneCount = msg.reader().readInt();
                    stoneNeed = msg.reader().readInt();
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

    private static string GetModeLabel()
    {
        if (petMode == 1) return "Bảo vệ chủ";
        if (petMode == 2) return "Đang nghỉ";
        return "Tấn công";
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
            mFont.tahoma_7_yellow.drawString(g, "Tự chiến đấu • Bảo vệ chủ • Đột phá đổi Skin • Biết nói chuyện", px + pw / 2, emptyY + 90, mFont.CENTER);
            ZeusUI.DrawDragonBtn(g, px + pw / 2 - 58, emptyY + 108, 116, 22, 1, "ĐÓNG LẠI");
            return;
        }

        // === 3-COLUMN LAYOUT (total width = 122 + 6 + 136 + 6 + 122 = 392px inside 428px) ===
        int colY = py + 52;
        int colH = 198;

        // ============================================================
        // CỘT 1 (TRÁI): SÂN KHẤU PET TƯ THẾ ĐỨNG (SPINE 60 FPS)
        // ============================================================
        int c1x = px + 18;
        int c1w = 122;
        int stageH = 172;
        g.setColor(0x0D1220);
        g.fillRect(c1x, colY, c1w, stageH);
        g.setColor(0x1A233A);
        g.fillRect(c1x + 2, colY + 2, c1w - 4, stageH - 4);
        // Pedestal floor glow
        g.setColor(0x2A3A5C);
        g.fillRect(c1x + 14, colY + stageH - 42, c1w - 28, 10);
        g.setColor(0xD4AF37);
        g.drawRect(c1x, colY, c1w, stageH);

        // Rarity badge top-left
        g.setColor(GetRarityColor());
        g.fillRect(c1x + 5, colY + 5, 58, 13);
        g.setColor(0xFFD966);
        g.drawRect(c1x + 5, colY + 5, 58, 13);
        mFont.tahoma_7_white.drawString(g, petRarity, c1x + 34, colY + 6, mFont.CENTER);

        // Tier stars top-right
        int starX = c1x + c1w - 6;
        for (int s = petMaxTier; s >= 1; s--)
        {
            bool unlocked = (petTier >= s);
            g.setColor(unlocked ? 0xFFD54F : 0x3A4358);
            g.fillRect(starX - 6, colY + 8, 6, 6);
            starX -= 8;
        }

        // Live 60 FPS Spine Pet standing pose (daiji)
        EnsurePreviewSpine();
        if (_previewSpine != null && _previewSpine.IsReady && Event.current != null && Event.current.type == EventType.Repaint)
        {
            float now = Time.realtimeSinceStartup;
            float dt = (_previewLastTime < 0f) ? 0.016f : (float)System.Math.Min(0.05, System.Math.Max(0.001, (double)(now - _previewLastTime)));
            _previewLastTime = now;
            _previewSpine.StepAndRender(dt, false);

            int zoom = mGraphics.zoomLevel;
            if (zoom < 1) zoom = 1;
            Color prev = GUI.color;
            GUI.color = Color.white;
            int drawSz = c1w - 10;
            GUI.DrawTexture(new Rect((c1x + 5) * zoom, (colY + 20) * zoom, drawSz * zoom, drawSz * zoom), _previewSpine.Texture);
            GUI.color = prev;
        }

        // Pet name banner at bottom of stage
        g.setColor(0x090D18);
        g.fillRect(c1x + 2, colY + stageH - 28, c1w - 4, 26);
        mFont.tahoma_7b_yellow.drawString(g, petName, c1x + c1w / 2, colY + stageH - 26, mFont.CENTER);
        mFont.tahoma_7_white.drawString(g, "Chạm Pet làm trò • ♥" + petAffection, c1x + c1w / 2, colY + stageH - 13, mFont.CENTER);

        // Trick button under stage
        ZeusUI.DrawDragonBtn(g, c1x, colY + stageH + 4, c1w, 22, 0, "CHỌC LÀM TRÒ");

        // ============================================================
        // CỘT 2 (GIỮA): CẤP ĐỘ, THANH KINH NGHIỆM, CHO ĂN & ĐỘT PHÁ
        // ============================================================
        int c2x = c1x + c1w + 6;
        int c2w = 136;
        ZeusUI.DrawParchmentBox(g, c2x, colY, c2w, colH);

        // Header strip
        g.setColor(0x161E32);
        g.fillRect(c2x + 4, colY + 4, c2w - 8, 16);
        g.setColor(0xD4AF37);
        g.drawRect(c2x + 4, colY + 4, c2w - 8, 16);
        mFont.tahoma_7b_yellow.drawString(g, "CẤP ĐỘ & NUÔI PET", c2x + c2w / 2, colY + 6, mFont.CENTER);

        int y2 = colY + 25;
        mFont.tahoma_7b_dark.drawString(g, "Cấp " + petLevel + " / " + petLevelCap, c2x + 7, y2, mFont.LEFT);
        mFont.tahoma_7b_red.drawString(g, "Bậc " + petTier + "/" + petMaxTier, c2x + c2w - 7, y2, mFont.RIGHT);
        y2 += 14;

        // Glossy EXP Bar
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

        // Material box (Thịt nướng + Đá đột phá)
        g.setColor(0x141B2D);
        g.fillRect(c2x + 6, y2, c2w - 12, 30);
        g.setColor(0x52658C);
        g.drawRect(c2x + 6, y2, c2w - 12, 30);
        mFont.tahoma_7_yellow.drawString(g, "Thịt nướng: " + foodCount + " (+500 EXP)", c2x + c2w / 2, y2 + 3, mFont.CENTER);
        mFont.tahoma_7_white.drawString(g, "Đá đột phá: " + stoneCount + " / " + stoneNeed, c2x + c2w / 2, y2 + 16, mFont.CENTER);
        y2 += 35;

        // Feed x1 & Feed x10 buttons
        int feedW = (c2w - 16) / 2;
        ZeusUI.DrawDragonBtn(g, c2x + 6, y2, feedW, 24, 2, "CHO ĂN x1");
        ZeusUI.DrawDragonBtn(g, c2x + 10 + feedW, y2, feedW, 24, 2, "CHO ĂN x10");
        y2 += 28;

        // Breakthrough button
        int canBt = (petTier < petMaxTier && petLevel >= petLevelCap && stoneCount >= stoneNeed) ? 1 : 0;
        string btLbl = (petTier >= petMaxTier) ? "ĐÃ ĐỘT PHÁ TỐI ĐA" : ("ĐỘT PHÁ SKIN +" + (petTier + 1));
        ZeusUI.DrawDragonBtn(g, c2x + 6, y2, c2w - 12, 24, canBt, btLbl);
        y2 += 30;

        // Combat Mode label + 3 buttons
        mFont.tahoma_7b_dark.drawString(g, "CHẾ ĐỘ CHIẾN ĐẤU", c2x + c2w / 2, y2, mFont.CENTER);
        y2 += 13;
        int mw = (c2w - 18) / 3;
        ZeusUI.DrawDragonBtn(g, c2x + 6, y2, mw, 22, petMode == 0 ? 1 : 0, "CÔNG");
        ZeusUI.DrawDragonBtn(g, c2x + 9 + mw, y2, mw, 22, petMode == 1 ? 1 : 0, "THỦ");
        ZeusUI.DrawDragonBtn(g, c2x + 12 + mw * 2, y2, mw, 22, petMode == 2 ? 1 : 0, "NGHỈ");

        // ============================================================
        // CỘT 3 (PHẢI): BẢNG CHỈ SỐ PET & CỘNG CHỦ NHÂN
        // ============================================================
        int c3x = c2x + c2w + 6;
        int c3w = 122;
        g.setColor(0x0E1424);
        g.fillRect(c3x, colY, c3w, colH);
        g.setColor(0x182238);
        g.fillRect(c3x + 2, colY + 2, c3w - 4, colH - 4);
        g.setColor(0xD4AF37);
        g.drawRect(c3x, colY, c3w, colH);

        // Header strip
        g.setColor(0x281B0E);
        g.fillRect(c3x + 4, colY + 4, c3w - 8, 16);
        g.setColor(0xF5C542);
        g.drawRect(c3x + 4, colY + 4, c3w - 8, 16);
        mFont.tahoma_7b_yellow.drawString(g, "CHỈ SỐ PET", c3x + c3w / 2, colY + 6, mFont.CENTER);

        int y3 = colY + 25;
        // Block 1: Pet Combat Stats
        g.setColor(0x121A2C);
        g.fillRect(c3x + 5, y3, c3w - 10, 44);
        g.setColor(0x3B4E73);
        g.drawRect(c3x + 5, y3, c3w - 10, 44);
        mFont.tahoma_7_yellow.drawString(g, "CHIẾN LỰC PET", c3x + c3w / 2, y3 + 3, mFont.CENTER);
        mFont.tahoma_7_white.drawString(g, "• SĐ Pet: " + petAtkPct + "% Chủ", c3x + 9, y3 + 16, mFont.LEFT);
        mFont.tahoma_7_white.drawString(g, "• Trạng thái: " + GetModeLabel(), c3x + 9, y3 + 29, mFont.LEFT);
        y3 += 49;

        // Block 2: Passive Master Buffs
        g.setColor(0x121A2C);
        g.fillRect(c3x + 5, y3, c3w - 10, 68);
        g.setColor(0x3B4E73);
        g.drawRect(c3x + 5, y3, c3w - 10, 68);
        mFont.tahoma_7_yellow.drawString(g, "CỘNG CHỦ NHÂN", c3x + c3w / 2, y3 + 3, mFont.CENTER);
        mFont.tahoma_7_green2.drawString(g, "• +" + bonusStatPct + "% HP tối đa", c3x + 9, y3 + 16, mFont.LEFT);
        mFont.tahoma_7_green2.drawString(g, "• +" + bonusStatPct + "% KI tối đa", c3x + 9, y3 + 28, mFont.LEFT);
        mFont.tahoma_7_green2.drawString(g, "• +" + bonusStatPct + "% Sức đánh", c3x + 9, y3 + 40, mFont.LEFT);
        mFont.tahoma_7_yellow.drawString(g, "• +" + bonusCrit + "% Chí mạng", c3x + 9, y3 + 52, mFont.LEFT);
        y3 += 73;

        // Block 3: Pet Skills
        g.setColor(0x1C1429);
        g.fillRect(c3x + 5, y3, c3w - 10, 44);
        g.setColor(0xA855F7);
        g.drawRect(c3x + 5, y3, c3w - 10, 44);
        mFont.tahoma_7_yellow.drawString(g, "KỸ NĂNG ĐẶC BIỆT", c3x + c3w / 2, y3 + 3, mFont.CENTER);
        mFont.tahoma_7_white.drawString(g, petSkillName, c3x + c3w / 2, y3 + 16, mFont.CENTER);
        mFont.tahoma_7_green2.drawString(g, "Hộ Chủ: Khiên + Hồi HP", c3x + c3w / 2, y3 + 29, mFont.CENTER);
    }

    public override void updateKey()
    {
        if (!ZeusUI.IsTap()) return;

        int pw = 428;
        int ph = 268;
        int px = (GameCanvas.w - pw) / 2;
        int py = (GameCanvas.h - ph) / 2;

        // Close button top-right
        if (GameCanvas.isPointerHoldIn(px + pw - 46, py + 6, 46, 46))
        {
            ZeusSfx.PlayClick();
            GameScr.gI().switchToMe();
            GameCanvas.clearAllPointerEvent();
            return;
        }

        if (!hasActivePet)
        {
            if (GameCanvas.isPointerHoldIn(px + pw / 2 - 58, py + 184, 116, 22))
            {
                ZeusSfx.PlayClick();
                GameScr.gI().switchToMe();
                GameCanvas.clearAllPointerEvent();
            }
            return;
        }

        int colY = py + 52;
        int c1x = px + 18;
        int c1w = 122;
        int stageH = 172;
        int c2x = c1x + c1w + 6;
        int c2w = 136;

        // Column 1: Tap Spine Pet preview or trick button
        if (GameCanvas.isPointerHoldIn(c1x, colY, c1w, stageH + 26))
        {
            ZeusSfx.PlayClick();
            if (_previewSpine != null) _previewSpine.PlayAnim("Tuyet_chieu", false);
            sendAction(4, 0);
            GameCanvas.clearAllPointerEvent();
            return;
        }

        // Column 2: Feed x1 / x10 (y2 = colY + 25 + 14 + 18 + 35 = colY + 92)
        int feedY = colY + 92;
        int feedW = (c2w - 16) / 2;
        if (GameCanvas.isPointerHoldIn(c2x + 6, feedY, feedW, 24))
        {
            ZeusSfx.PlayClick();
            sendAction(1, 1);
            GameCanvas.clearAllPointerEvent();
            return;
        }
        if (GameCanvas.isPointerHoldIn(c2x + 10 + feedW, feedY, feedW, 24))
        {
            ZeusSfx.PlayClick();
            sendAction(1, 10);
            GameCanvas.clearAllPointerEvent();
            return;
        }

        // Breakthrough button (y = feedY + 28 = colY + 120)
        int btY = feedY + 28;
        if (GameCanvas.isPointerHoldIn(c2x + 6, btY, c2w - 12, 24))
        {
            ZeusSfx.PlayClick();
            sendAction(2, 0);
            GameCanvas.clearAllPointerEvent();
            return;
        }

        // 3 Mode buttons (y = btY + 30 + 13 = colY + 163)
        int modeY = btY + 43;
        int mw = (c2w - 18) / 3;
        if (GameCanvas.isPointerHoldIn(c2x + 6, modeY, mw, 22)) { ZeusSfx.PlayClick(); sendAction(3, 0); GameCanvas.clearAllPointerEvent(); return; }
        if (GameCanvas.isPointerHoldIn(c2x + 9 + mw, modeY, mw, 22)) { ZeusSfx.PlayClick(); sendAction(3, 1); GameCanvas.clearAllPointerEvent(); return; }
        if (GameCanvas.isPointerHoldIn(c2x + 12 + mw * 2, modeY, mw, 22)) { ZeusSfx.PlayClick(); sendAction(3, 2); GameCanvas.clearAllPointerEvent(); return; }
    }
}
}

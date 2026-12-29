using System;
using UnityEngine;

namespace Game3
{

// Giao dien Nuoi Pet Chien Dau (cmd = 122), mo tu nut Nuoi Pet trong IconChucNang (duoi Tai Xiu, phai Hon Ky)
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
    private static float _pulseTimer = 0f;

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

    // No-op stubs kept for safety if old hook exists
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
            int bx = px + 34;
            int by = py + 76;
            int emptyW = pw - 68;
            int bh = 138;
            g.setColor(0x111726);
            g.fillRect(bx, by, emptyW, bh);
            g.setColor(0xD4AF37);
            g.drawRect(bx, by, emptyW, bh);
            mFont.tahoma_7b_yellow.drawString(g, "CHƯA ĐEO PET CHIẾN ĐẤU", px + pw / 2, by + 22, mFont.CENTER);
            mFont.tahoma_7_white.drawString(g, "Hãy trang bị 1 trong 9 Pet Chiến Đấu đặc biệt vào ô Pet", px + pw / 2, by + 48, mFont.CENTER);
            mFont.tahoma_7_white.drawString(g, "(Ngộ Không, Lữ Bố, Quan Vũ, Gia Cát, Cleopatra...)", px + pw / 2, by + 64, mFont.CENTER);
            mFont.tahoma_7_yellow.drawString(g, "Tự chiến đấu • Bảo vệ chủ • Đột phá đổi Skin • Biết nói chuyện", px + pw / 2, by + 90, mFont.CENTER);
            ZeusUI.DrawDragonBtn(g, px + pw / 2 - 58, by + 108, 116, 22, 1, "ĐÓNG LẠI");
            return;
        }

        // === LEFT PANEL: ROYAL DARK STAGE + LIVE 60FPS SPINE PET ===
        int lx = px + 18;
        int ly = py + 52;
        int lw = 154;
        int lh = 172;
        g.setColor(0x0E1322);
        g.fillRect(lx, ly, lw, lh);
        g.setColor(0x1B243B);
        g.fillRect(lx + 2, ly + 2, lw - 4, lh - 4);
        // Subtle pedestal glow bar at bottom of stage
        g.setColor(0x283654);
        g.fillRect(lx + 18, ly + lh - 44, lw - 36, 12);
        g.setColor(0xD4AF37);
        g.drawRect(lx, ly, lw, lh);

        // Rarity pill top-left
        g.setColor(GetRarityColor());
        g.fillRect(lx + 6, ly + 6, 70, 14);
        g.setColor(0xFFD966);
        g.drawRect(lx + 6, ly + 6, 70, 14);
        mFont.tahoma_7_white.drawString(g, petRarity, lx + 41, ly + 7, mFont.CENTER);

        // Breakthrough Tier Stars top-right
        int starX = lx + lw - 10;
        for (int s = petMaxTier; s >= 1; s--)
        {
            bool unlocked = (petTier >= s);
            g.setColor(unlocked ? 0xFFD54F : 0x3A4358);
            g.fillRect(starX - 7, ly + 9, 7, 7);
            g.setColor(unlocked ? 0xFFF3B0 : 0x202636);
            g.drawRect(starX - 7, ly + 9, 7, 7);
            starX -= 10;
        }

        // Live 60 FPS Spine preview
        EnsurePreviewSpine();
        if (_previewSpine != null && _previewSpine.IsReady && Event.current != null && Event.current.type == EventType.Repaint)
        {
            float now = Time.realtimeSinceStartup;
            float dt = (_previewLastTime < 0f) ? 0.016f : (float)System.Math.Min(0.05, System.Math.Max(0.001, (double)(now - _previewLastTime)));
            _previewLastTime = now;
            _pulseTimer += dt;
            _previewSpine.StepAndRender(dt, false);

            int zoom = mGraphics.zoomLevel;
            if (zoom < 1) zoom = 1;
            Color prev = GUI.color;
            GUI.color = Color.white;
            int drawSz = lw - 16;
            GUI.DrawTexture(new Rect((lx + 8) * zoom, (ly + 14) * zoom, drawSz * zoom, drawSz * zoom), _previewSpine.Texture);
            GUI.color = prev;
        }

        // Pet name banner at bottom of stage
        g.setColor(0x0B0F1A);
        g.fillRect(lx + 2, ly + lh - 28, lw - 4, 26);
        mFont.tahoma_7b_yellow.drawString(g, petName, lx + lw / 2, ly + lh - 26, mFont.CENTER);
        mFont.tahoma_7_white.drawString(g, "Chạm Pet để làm trò • ♥" + petAffection, lx + lw / 2, ly + lh - 13, mFont.CENTER);

        // === RIGHT PANEL: STATS CARDS + EXP BAR + MODE SELECTOR ===
        int rx = lx + lw + 10;
        int ry = ly;
        int rw = pw - (rx - px) - 18;
        int rh = 140;
        ZeusUI.DrawParchmentBox(g, rx, ry, rw, rh);

        int ty = ry + 7;
        mFont.tahoma_7b_yellow.drawString(g, "Cấp " + petLevel + " / " + petLevelCap, rx + 8, ty, mFont.LEFT);
        mFont.tahoma_7_yellow.drawString(g, "Skin Bậc " + petTier + "/" + petMaxTier, rx + rw - 8, ty, mFont.RIGHT);
        ty += 14;

        // Glossy EXP Bar
        int barW = rw - 16;
        g.setColor(0x161B28);
        g.fillRect(rx + 8, ty, barW, 12);
        int fillW = (petExpNeed > 0) ? (int)((barW - 2) * System.Math.Min(1.0, (double)petExp / (double)petExpNeed)) : 0;
        if (fillW > 0)
        {
            g.setColor(0x28C76F);
            g.fillRect(rx + 9, ty + 1, fillW, 10);
            g.setColor(0x6EE7B7);
            g.fillRect(rx + 9, ty + 1, fillW, 3);
        }
        g.setColor(0xD4AF37);
        g.drawRect(rx + 8, ty, barW, 12);
        mFont.tahoma_7_white.drawString(g, "EXP: " + petExp + " / " + petExpNeed, rx + 8 + barW / 2, ty + 1, mFont.CENTER);
        ty += 16;

        // 2 Mini Stat Cards side-by-side
        int cw = (rw - 20) / 2;
        int ch = 40;
        // Card 1: Master Bonus
        g.setColor(0x141B2D);
        g.fillRect(rx + 8, ty, cw, ch);
        g.setColor(0x4C5F87);
        g.drawRect(rx + 8, ty, cw, ch);
        mFont.tahoma_7_yellow.drawString(g, "CỘNG CHỦ NHÂN", rx + 8 + cw / 2, ty + 3, mFont.CENTER);
        mFont.tahoma_7_white.drawString(g, "+" + bonusStatPct + "% HP/KI/SĐ", rx + 8 + cw / 2, ty + 15, mFont.CENTER);
        mFont.tahoma_7_white.drawString(g, "+" + bonusCrit + "% Chí mạng", rx + 8 + cw / 2, ty + 26, mFont.CENTER);

        // Card 2: Pet Power
        int c2x = rx + 12 + cw;
        g.setColor(0x141B2D);
        g.fillRect(c2x, ty, cw, ch);
        g.setColor(0x4C5F87);
        g.drawRect(c2x, ty, cw, ch);
        mFont.tahoma_7_yellow.drawString(g, "CHIẾN LỰC PET", c2x + cw / 2, ty + 3, mFont.CENTER);
        mFont.tahoma_7_white.drawString(g, "SĐ: " + petAtkPct + "% Chủ", c2x + cw / 2, ty + 15, mFont.CENTER);
        mFont.tahoma_7_white.drawString(g, "Thịt:" + foodCount + " | Đá:" + stoneCount + "/" + stoneNeed, c2x + cw / 2, ty + 26, mFont.CENTER);
        ty += ch + 5;

        // Skill Highlight Strip
        g.setColor(0x1C1429);
        g.fillRect(rx + 8, ty, rw - 16, 16);
        g.setColor(0xA855F7);
        g.drawRect(rx + 8, ty, rw - 16, 16);
        mFont.tahoma_7_yellow.drawString(g, "Tuyệt chiêu: " + petSkillName, rx + rw / 2, ty + 3, mFont.CENTER);
        ty += 21;

        // 3 Mode Toggle Buttons
        int mw = (rw - 24) / 3;
        ZeusUI.DrawDragonBtn(g, rx + 8, ty, mw, 21, petMode == 0 ? 1 : 0, "TẤN CÔNG");
        ZeusUI.DrawDragonBtn(g, rx + 12 + mw, ty, mw, 21, petMode == 1 ? 1 : 0, "BẢO VỆ");
        ZeusUI.DrawDragonBtn(g, rx + 16 + mw * 2, ty, mw, 21, petMode == 2 ? 1 : 0, "NGHỈ");

        // === BOTTOM ACTION DOCK ===
        int by1 = ry + rh + 6;
        int bw = (rw - 8) / 2;
        ZeusUI.DrawDragonBtn(g, rx, by1, bw, 24, 2, "CHO ĂN x1");
        ZeusUI.DrawDragonBtn(g, rx + bw + 8, by1, bw, 24, 2, "CHO ĂN x10");

        int by2 = py + ph - 34;
        ZeusUI.DrawDragonBtn(g, lx, by2, lw, 22, 0, "CHỌC LÀM TRÒ");
        int canBt = (petTier < petMaxTier && petLevel >= petLevelCap && stoneCount >= stoneNeed) ? 1 : 0;
        string btLbl = (petTier >= petMaxTier) ? "ĐÃ ĐỘT PHÁ TỐI ĐA" : ("ĐỘT PHÁ SKIN BẬC " + (petTier + 1));
        ZeusUI.DrawDragonBtn(g, rx, by2, rw, 22, canBt, btLbl);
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

        int lx = px + 18;
        int ly = py + 52;
        int lw = 154;
        int lh = 172;
        int rx = lx + lw + 10;
        int ry = ly;
        int rw = pw - (rx - px) - 18;
        int rh = 140;

        // Tap Spine Pet preview or bottom trick button
        int by2 = py + ph - 34;
        if (GameCanvas.isPointerHoldIn(lx, ly, lw, lh) || GameCanvas.isPointerHoldIn(lx, by2, lw, 22))
        {
            ZeusSfx.PlayClick();
            if (_previewSpine != null) _previewSpine.PlayAnim("Tuyet_chieu", false);
            sendAction(4, 0);
            GameCanvas.clearAllPointerEvent();
            return;
        }

        // 3 Mode buttons (ty = ry + 7 + 14 + 16 + 45 + 21 = ry + 103)
        int ty = ry + 103;
        int mw = (rw - 24) / 3;
        if (GameCanvas.isPointerHoldIn(rx + 8, ty, mw, 21)) { ZeusSfx.PlayClick(); sendAction(3, 0); GameCanvas.clearAllPointerEvent(); return; }
        if (GameCanvas.isPointerHoldIn(rx + 12 + mw, ty, mw, 21)) { ZeusSfx.PlayClick(); sendAction(3, 1); GameCanvas.clearAllPointerEvent(); return; }
        if (GameCanvas.isPointerHoldIn(rx + 16 + mw * 2, ty, mw, 21)) { ZeusSfx.PlayClick(); sendAction(3, 2); GameCanvas.clearAllPointerEvent(); return; }

        // Feed x1 / x10
        int by1 = ry + rh + 6;
        int bw = (rw - 8) / 2;
        if (GameCanvas.isPointerHoldIn(rx, by1, bw, 24)) { ZeusSfx.PlayClick(); sendAction(1, 1); GameCanvas.clearAllPointerEvent(); return; }
        if (GameCanvas.isPointerHoldIn(rx + bw + 8, by1, bw, 24)) { ZeusSfx.PlayClick(); sendAction(1, 10); GameCanvas.clearAllPointerEvent(); return; }

        // Breakthrough button
        if (GameCanvas.isPointerHoldIn(rx, by2, rw, 22)) { ZeusSfx.PlayClick(); sendAction(2, 0); GameCanvas.clearAllPointerEvent(); return; }
    }
}
}

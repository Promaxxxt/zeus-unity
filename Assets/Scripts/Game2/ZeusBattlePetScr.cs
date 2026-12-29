using System;
using UnityEngine;

namespace Game2
{

// UI Nuoi Pet Chien Dau (cmd = 122), chi mo khoa nut HUD khi dang deo Pet dac biet o o 7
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
            if (sub == 0) // UI data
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
            else if (sub == 1) // Zone sync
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
            else if (sub == 2) // Combat / Trick / Breakthrough action
            {
                int ownerId = msg.reader().readInt();
                sbyte actType = msg.reader().readByte();
                int tx = msg.reader().readShort();
                int ty = msg.reader().readShort();
                string dmg = msg.reader().readUTF();
                string sp = msg.reader().readUTF();
                ZeusBattlePetVfx.OnPetAction(ownerId, actType, tx, ty, dmg, sp);
            }
            else if (sub == 3) // Speech bubble
            {
                int ownerId = msg.reader().readInt();
                string sp = msg.reader().readUTF();
                ZeusBattlePetVfx.OnPetSpeech(ownerId, sp);
            }
        }
        catch { }
    }

    // Floating HUD button (ONLY visible when wearing a Battle Pet in slot 7)
    private static int HudBtnX() { return GameCanvas.w - 78; }
    private static int HudBtnY() { return 66; }

    public static void PaintHudButton(mGraphics g)
    {
        if (!hasActivePet) return;
        int bx = HudBtnX();
        int by = HudBtnY();
        ZeusUI.DrawDragonBtn(g, bx, by, 72, 22, 1, "NUÔI PET");
    }

    public static bool UpdateHudButton()
    {
        if (!hasActivePet) return false;
        int bx = HudBtnX();
        int by = HudBtnY();
        if (GameCanvas.isPointerJustRelease && GameCanvas.isPointerHoldIn(bx, by, 72, 22))
        {
            open();
            GameCanvas.clearAllPointerEvent();
            return true;
        }
        return false;
    }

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

    public override void paint(mGraphics g)
    {
        GameScr.gI().paint(g);
        g.setColor(0, 0.55f);
        g.fillRect(0, 0, GameCanvas.w, GameCanvas.h);

        int pw = 420;
        int ph = 264;
        int px = (GameCanvas.w - pw) / 2;
        int py = (GameCanvas.h - ph) / 2;

        string subTitle = hasActivePet
            ? (petRarity + " • Bậc " + petTier + "/" + petMaxTier + " • Lv." + petLevel + "/" + petLevelCap)
            : "Hãy đeo Pet Chiến Đấu vào ô Pet để mở khóa";
        ZeusUI.DrawDragonFrame(g, false, px, py, "NUÔI PET CHIẾN ĐẤU", subTitle);

        if (!hasActivePet)
        {
            mFont.tahoma_7b_yellow.drawString(g, "Chưa đeo Pet Chiến Đấu ở ô Pet!", px + pw / 2, py + 120, mFont.CENTER);
            return;
        }

        // Left Spine Live Preview Box
        int lx = px + 18;
        int ly = py + 54;
        int lw = 148;
        int lh = 166;
        ZeusUI.DrawParchmentBox(g, lx, ly, lw, lh);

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
            GUI.DrawTexture(new Rect((lx + 6) * zoom, (ly + 4) * zoom, (lw - 12) * zoom, (lw - 12) * zoom), _previewSpine.Texture);
            GUI.color = prev;
        }
        mFont.tahoma_7b_yellow.drawString(g, petName, lx + lw / 2, ly + lh - 22, mFont.CENTER);
        mFont.tahoma_7_white.drawString(g, "Chạm Pet để làm trò!", lx + lw / 2, ly + lh - 11, mFont.CENTER);

        // Right Stats & Controls Box
        int rx = lx + lw + 10;
        int ry = ly;
        int rw = pw - (rx - px) - 18;
        int rh = 132;
        ZeusUI.DrawParchmentBox(g, rx, ry, rw, rh);

        int ty = ry + 8;
        mFont.tahoma_7b_yellow.drawString(g, "Cấp " + petLevel + "/" + petLevelCap + "  |  Bậc Skin: " + petTier + "/" + petMaxTier, rx + 8, ty, mFont.LEFT);
        ty += 15;
        // EXP Bar
        int barW = rw - 16;
        g.setColor(0x222633);
        g.fillRect(rx + 8, ty, barW, 10);
        int fillW = (petExpNeed > 0) ? (int)(barW * System.Math.Min(1.0, (double)petExp / (double)petExpNeed)) : 0;
        g.setColor(0x38D46A);
        g.fillRect(rx + 8, ty, fillW, 10);
        mFont.tahoma_7_white.drawString(g, "EXP: " + petExp + " / " + petExpNeed, rx + 8 + barW / 2, ty, mFont.CENTER);
        ty += 16;

        mFont.tahoma_7_white.drawString(g, "Cộng Chủ: +" + bonusStatPct + "% HP/KI/SĐ  |  +" + bonusCrit + "% Chí mạng", rx + 8, ty, mFont.LEFT);
        ty += 14;
        mFont.tahoma_7_white.drawString(g, "SĐ Pet: " + petAtkPct + "% SĐ Chủ  |  Thân thiết: " + petAffection, rx + 8, ty, mFont.LEFT);
        ty += 14;
        mFont.tahoma_7_yellow.drawString(g, "Tuyệt chiêu: " + petSkillName, rx + 8, ty, mFont.LEFT);
        ty += 15;
        mFont.tahoma_7_white.drawString(g, "Thịt Nướng: " + foodCount + "  |  Đá Đột Phá: " + stoneCount + "/" + stoneNeed, rx + 8, ty, mFont.LEFT);
        ty += 18;

        // 3 Mode buttons inside right box
        int mw = (rw - 24) / 3;
        ZeusUI.DrawDragonBtn(g, rx + 8, ty, mw, 20, petMode == 0 ? 1 : 0, "TẤN CÔNG");
        ZeusUI.DrawDragonBtn(g, rx + 12 + mw, ty, mw, 20, petMode == 1 ? 1 : 0, "BẢO VỆ");
        ZeusUI.DrawDragonBtn(g, rx + 16 + mw * 2, ty, mw, 20, petMode == 2 ? 1 : 0, "NGHỈ");

        // Bottom Action Buttons
        int by = ry + rh + 8;
        int bw = (rw - 8) / 2;
        ZeusUI.DrawDragonBtn(g, rx, by, bw, 24, 2, "CHO ĂN x1");
        ZeusUI.DrawDragonBtn(g, rx + bw + 8, by, bw, 24, 2, "CHO ĂN x10");

        int by2 = py + ph - 34;
        ZeusUI.DrawDragonBtn(g, lx, by2, lw, 22, 0, "CHỌC LÀM TRÒ");
        int canBt = (petTier < petMaxTier && petLevel >= petLevelCap && stoneCount >= stoneNeed) ? 1 : 0;
        string btLbl = (petTier >= petMaxTier) ? "ĐÃ ĐỘT PHÁ MAX" : ("ĐỘT PHÁ SKIN BẬC " + (petTier + 1));
        ZeusUI.DrawDragonBtn(g, rx, by2, rw, 22, canBt, btLbl);
    }

    public override void updateKey()
    {
        if (!ZeusUI.IsTap()) return;

        int pw = 420;
        int ph = 264;
        int px = (GameCanvas.w - pw) / 2;
        int py = (GameCanvas.h - ph) / 2;

        // Close button (top-right of DragonFrame)
        if (GameCanvas.isPointerHoldIn(px + pw - 44, py + 6, 44, 44))
        {
            GameScr.gI().switchToMe();
            GameCanvas.clearAllPointerEvent();
            return;
        }
        if (!hasActivePet) return;

        int lx = px + 18;
        int ly = py + 54;
        int lw = 148;
        int lh = 166;
        int rx = lx + lw + 10;
        int ry = ly;
        int rw = pw - (rx - px) - 18;
        int rh = 132;

        // Tap Pet preview or bottom trick button -> poke trick!
        int by2 = py + ph - 34;
        if (GameCanvas.isPointerHoldIn(lx, ly, lw, lh) || GameCanvas.isPointerHoldIn(lx, by2, lw, 22))
        {
            if (_previewSpine != null) _previewSpine.PlayAnim("Tuyet_chieu", false);
            sendAction(4, 0);
            GameCanvas.clearAllPointerEvent();
            return;
        }

        // Mode buttons
        int ty = ry + 100;
        int mw = (rw - 24) / 3;
        if (GameCanvas.isPointerHoldIn(rx + 8, ty, mw, 20)) { sendAction(3, 0); GameCanvas.clearAllPointerEvent(); return; }
        if (GameCanvas.isPointerHoldIn(rx + 12 + mw, ty, mw, 20)) { sendAction(3, 1); GameCanvas.clearAllPointerEvent(); return; }
        if (GameCanvas.isPointerHoldIn(rx + 16 + mw * 2, ty, mw, 20)) { sendAction(3, 2); GameCanvas.clearAllPointerEvent(); return; }

        // Feed buttons
        int by = ry + rh + 8;
        int bw = (rw - 8) / 2;
        if (GameCanvas.isPointerHoldIn(rx, by, bw, 24)) { sendAction(1, 1); GameCanvas.clearAllPointerEvent(); return; }
        if (GameCanvas.isPointerHoldIn(rx + bw + 8, by, bw, 24)) { sendAction(1, 10); GameCanvas.clearAllPointerEvent(); return; }

        // Breakthrough button
        if (GameCanvas.isPointerHoldIn(rx, by2, rw, 22)) { sendAction(2, 0); GameCanvas.clearAllPointerEvent(); return; }
    }
}
}

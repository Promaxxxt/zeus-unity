using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game2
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
    private static bool showToyPopup = false;
    private static bool _showSkillPopup = false;
    private static int toyPopupPage = 0;
    public static sbyte equippedToyExState = 0;
    public static string equippedToyExLine = "";
    public static string[] petSkillNames = new string[4] { "", "", "", "" };
    public static string[] petSkillDescs = new string[4] { "", "", "", "" };

    private static ZeusSpinePetInstance _previewSpine;
    private static string _previewKey = "";
    private static int _previewTier = -1;
    private static float _previewLastTime = -1f;

    public static void open()
    {
        ZeusUI.Load();
        showToyPopup = false;
        toyPopupPage = 0;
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
            else if (sub == 10)
            {
                ZeusPetArenaScr.OnArenaData(msg);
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

    // Clean Modern UI state (0 = Tong Quan, 1 = Ky Nang & Do Choi)
    private static int _uiTab = 0;
    private static readonly Dictionary<int, Texture2D> _toyTexCache = new Dictionary<int, Texture2D>();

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

    private static void DrawFlatBtn(mGraphics g, int x, int y, int w, int h, int bgHex, int borderHex, string label, bool boldYellow)
    {
        g.setColor(bgHex);
        g.fillRect(x, y, w, h);
        g.setColor(borderHex);
        g.drawRect(x, y, w, h);
        (boldYellow ? mFont.tahoma_7b_yellow : mFont.tahoma_7_white).drawString(g, label, x + w / 2, y + (h - 11) / 2, mFont.CENTER);
    }

    private static string FmtCompact(long v)
    {
        if (v >= 1000000L) return (v / 1000000.0).ToString("0.0") + "M";
        if (v >= 10000L) return (v / 1000.0).ToString("0.0") + "K";
        return v.ToString();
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

        // Sleek Dark Glass Panel with thin 1px gold border (ZERO thick DragonFrame!)
        g.setColor(0x0C1220);
        g.fillRect(px, py, pw, ph);
        g.setColor(0xC9A24D);
        g.drawRect(px, py, pw, ph);

        // Clean 28px Top Header Bar
        g.setColor(0x141E33);
        g.fillRect(px + 1, py + 1, pw - 2, 27);
        g.setColor(0x2B3A59);
        g.fillRect(px + 1, py + 28, pw - 2, 1);

        string title = hasActivePet ? (petName + "  •  " + petRarity) : "NUÔI PET CHIẾN ĐẤU";
        mFont.tahoma_7b_yellow.drawString(g, title, px + 10, py + 8, mFont.LEFT);

        // 3 Clean Flat Navigation Tabs + Close X
        int tx = px + 190;
        DrawFlatBtn(g, tx, py + 4, 74, 20, _uiTab == 0 ? 0x263B63 : 0x101829, _uiTab == 0 ? 0xF5C542 : 0x334669, "TỔNG QUAN", _uiTab == 0);
        DrawFlatBtn(g, tx + 78, py + 4, 92, 20, _uiTab == 1 ? 0x263B63 : 0x101829, _uiTab == 1 ? 0xF5C542 : 0x334669, "KỸ NĂNG & ĐỒ", _uiTab == 1);
        DrawFlatBtn(g, tx + 174, py + 4, 66, 20, 0x5C1B1B, 0xE55039, "ĐẤU PET", true);
        DrawFlatBtn(g, px + pw - 24, py + 4, 20, 20, 0x3A1818, 0xC94A4A, "X", false);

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

        g.setColor(0x101829);
        g.fillRect(lx, ly, lw, stageH);
        g.setColor(0x283858);
        g.drawRect(lx, ly, lw, stageH);

        // Top badges inside stage: Level & Tier stars
        mFont.tahoma_7_yellow.drawString(g, "Lv." + petLevel + "/" + petLevelCap, lx + 7, ly + 6, mFont.LEFT);
        mFont.tahoma_7_green.drawString(g, "Bậc " + petTier + "/" + petMaxTier, lx + lw - 7, ly + 6, mFont.RIGHT);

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
            float drawSz = 124f;
            float dx = lx + (lw - drawSz) * 0.5f;
            float dy = ly + 18f;
            Color prev = GUI.color;
            GUI.color = Color.white;
            GUI.DrawTexture(new Rect(dx * zoom, dy * zoom, drawSz * zoom, drawSz * zoom), _previewSpine.Texture);
            GUI.color = prev;
        }

        // Subtle affection hint at bottom of stage (tap Pet directly to play trick - no cluttered button!)
        g.setColor(0x172238);
        g.fillRect(lx + 1, ly + stageH - 22, lw - 2, 21);
        mFont.tahoma_7_white.drawString(g, "♥ " + FmtCompact(petAffection) + " • Chạm Pet làm trò", lx + lw / 2, ly + stageH - 17, mFont.CENTER);

        // Sleek 22px Segmented Combat Mode Bar below stage (CONG | THU | NGHI)
        int my = ly + stageH + 6;
        int mw = (lw - 4) / 3;
        DrawFlatBtn(g, lx, my, mw, 22, petMode == 0 ? 0x6B1D1D : 0x121A2C, petMode == 0 ? 0xF5C542 : 0x2B3A59, "CÔNG", petMode == 0);
        DrawFlatBtn(g, lx + mw + 2, my, mw, 22, petMode == 1 ? 0x1D4E6B : 0x121A2C, petMode == 1 ? 0xF5C542 : 0x2B3A59, "THỦ", petMode == 1);
        DrawFlatBtn(g, lx + (mw + 2) * 2, my, lw - (mw + 2) * 2, 22, petMode == 2 ? 0x354059 : 0x121A2C, petMode == 2 ? 0xF5C542 : 0x2B3A59, "NGHỈ", petMode == 2);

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
            int c1h = 114;
            g.setColor(0x101829);
            g.fillRect(rx, ry, rw, c1h);
            g.setColor(0x283858);
            g.drawRect(rx, ry, rw, c1h);

            g.setColor(0x18243D);
            g.fillRect(rx + 1, ry + 1, rw - 2, 20);
            mFont.tahoma_7b_yellow.drawString(g, "LỰC CHIẾN PET: " + FmtCompact(petPower), rx + 10, ry + 5, mFont.LEFT);
            mFont.tahoma_7_green.drawString(g, "Chủ +" + bonusStatPct + "% • +" + bonusCrit + "% Crit", rx + rw - 8, ry + 5, mFont.RIGHT);

            int colL = rx + 10;
            int colR = rx + rw / 2 + 6;
            int sy = ry + 28;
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
            mFont.tahoma_7_grey.drawString(g, "Nội tại chủ: +" + bonusStatPct + "% HP/KI/SĐ & +" + bonusCrit + "% Crit (cộng dồn Pet cũ)", rx + 10, ry + c1h - 15, mFont.LEFT);

            // --- CARD 2: Feed & Breakthrough (Clean EXP bar + 3 crisp buttons) ---
            int c2y = ry + c1h + 8;
            int c2h = rh - c1h - 8;
            g.setColor(0x101829);
            g.fillRect(rx, c2y, rw, c2h);
            g.setColor(0x283858);
            g.drawRect(rx, c2y, rw, c2h);

            mFont.tahoma_7_white.drawString(g, "Thịt Nướng: " + FmtCompact(foodCount), rx + 10, c2y + 7, mFont.LEFT);
            mFont.tahoma_7_yellow.drawString(g, "Đá Đột Phá: " + stoneCount + "/" + stoneNeed, rx + rw - 10, c2y + 7, mFont.RIGHT);

            // Clean EXP Bar
            int ex = rx + 10, ey = c2y + 23, ew = rw - 20;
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

            // Only 3 clean primary action buttons in one aligned row
            int by = c2y + c2h - 32;
            int bw3 = (rw - 28) / 3;
            bool canBt = (petTier < petMaxTier && petLevel >= petLevelCap && stoneCount >= stoneNeed);
            string btTxt = (petTier >= petMaxTier) ? "TỐI ĐA" : ("ĐỘT PHÁ +" + (petTier + 1));
            DrawFlatBtn(g, rx + 10, by, bw3, 24, 0x1A4D3E, 0x28C76F, "ĂN x1", false);
            DrawFlatBtn(g, rx + 14 + bw3, by, bw3, 24, 0x1A4D3E, 0x28C76F, "ĂN x10", false);
            DrawFlatBtn(g, rx + 18 + bw3 * 2, by, rw - 28 - bw3 * 2, 24, canBt ? 0x6B4B14 : 0x1A2233, canBt ? 0xF5C542 : 0x3B4B6B, btTxt, canBt);
        }
        else
        {
            // --- TAB 1: EQUIPPED TOY + ALL 4 XDOGS SKILLS DIRECTLY VISIBLE ---
            int toyH = 62;
            g.setColor(0x101829);
            g.fillRect(rx, ry, rw, toyH);
            g.setColor(equippedToyExState == 1 ? 0xF5C542 : 0x283858);
            g.drawRect(rx, ry, rw, toyH);

            // Toy Icon box
            g.setColor(0x18243D);
            g.fillRect(rx + 8, ry + 11, 38, 38);
            if (equippedToyId > 0 && UnityEngine.Event.current != null && UnityEngine.Event.current.type == UnityEngine.EventType.Repaint)
            {
                Texture2D tTex = GetToyTex(equippedToyId);
                if (tTex != null)
                {
                    int zt = mGraphics.zoomLevel < 1 ? 1 : mGraphics.zoomLevel;
                    Color prev = GUI.color;
                    GUI.color = Color.white;
                    GUI.DrawTexture(new Rect((rx + 10) * zt, (ry + 13) * zt, 34 * zt, 34 * zt), tTex);
                    GUI.color = prev;
                }
            }
            g.setColor(0xC9A24D);
            g.drawRect(rx + 8, ry + 11, 38, 38);

            if (equippedToyId > 0)
            {
                mFont.tahoma_7b_yellow.drawString(g, equippedToyName, rx + 52, ry + 7, mFont.LEFT);
                string dLine = equippedToyDesc.Length > 34 ? equippedToyDesc.Substring(0, 32) + ".." : equippedToyDesc;
                mFont.tahoma_7_white.drawString(g, dLine, rx + 52, ry + 21, mFont.LEFT);
                if (equippedToyExState == 1)
                    mFont.tahoma_7_green.drawString(g, "★ ĐÃ KÍCH DÒNG ẨN: " + (equippedToyExLine.Length > 24 ? equippedToyExLine.Substring(0, 22) + ".." : equippedToyExLine), rx + 52, ry + 36, mFont.LEFT);
                else if (equippedToyExState == 2)
                    mFont.tahoma_7_grey.drawString(g, "Dòng ẩn chưa kích (sai tướng)", rx + 52, ry + 36, mFont.LEFT);
                else
                    mFont.tahoma_7_grey.drawString(g, "Đồ chơi dùng chung mọi Pet", rx + 52, ry + 36, mFont.LEFT);
            }
            else
            {
                mFont.tahoma_7_yellow.drawString(g, "Chưa đeo Đồ Chơi Pet", rx + 52, ry + 14, mFont.LEFT);
                mFont.tahoma_7_grey.drawString(g, "Đeo đồ chơi trấn phái để kích dòng ẩn!", rx + 52, ry + 30, mFont.LEFT);
            }
            DrawFlatBtn(g, rx + rw - 66, ry + 19, 58, 22, 0x263B63, 0xC9A24D, "ĐỔI / THÁO", true);

            // 4 XDogs Skills card right below
            int skY = ry + toyH + 8;
            int skH = rh - toyH - 8;
            g.setColor(0x101829);
            g.fillRect(rx, skY, rw, skH);
            g.setColor(0x283858);
            g.drawRect(rx, skY, rw, skH);

            int sy = skY + 7;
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

        // Clean Paginated Toy Picker Popup (only when user taps DOI / THAO)
        if (showToyPopup)
        {
            PaintCleanToyPopup(g, px + 54, py + 24, pw - 108, ph - 48);
        }
    }

    private static void PaintCleanToyPopup(mGraphics g, int x, int y, int w, int h)
    {
        g.setColor(0, 0.72f);
        g.fillRect(0, 0, GameCanvas.w, GameCanvas.h);
        g.setColor(0x0E1526);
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
        int tx = px + 190;
        if (GameCanvas.isPointerHoldIn(px + pw - 26, py + 2, 24, 24))
        {
            GameScr.gI().switchToMe();
            GameCanvas.clearAllPointerEvent();
            return;
        }
        if (GameCanvas.isPointerHoldIn(tx, py + 4, 74, 20))
        {
            _uiTab = 0;
            GameCanvas.clearAllPointerEvent();
            return;
        }
        if (GameCanvas.isPointerHoldIn(tx + 78, py + 4, 92, 20))
        {
            _uiTab = 1;
            GameCanvas.clearAllPointerEvent();
            return;
        }
        if (GameCanvas.isPointerHoldIn(tx + 174, py + 4, 66, 20))
        {
            ZeusPetArenaScr.OpenFromPetScr();
            GameCanvas.clearAllPointerEvent();
            return;
        }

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
            int c1h = 114;
            int c2y = ry + c1h + 8;
            int c2h = rh - c1h - 8;
            int by = c2y + c2h - 32;
            int bw3 = (rw - 28) / 3;
            if (GameCanvas.isPointerHoldIn(rx + 10, by, bw3, 24)) { sendAction(1, 1); GameCanvas.clearAllPointerEvent(); return; }
            if (GameCanvas.isPointerHoldIn(rx + 14 + bw3, by, bw3, 24)) { sendAction(1, 10); GameCanvas.clearAllPointerEvent(); return; }
            if (GameCanvas.isPointerHoldIn(rx + 18 + bw3 * 2, by, rw - 28 - bw3 * 2, 24)) { sendAction(2, 0); GameCanvas.clearAllPointerEvent(); return; }
        }
        else
        {
            if (GameCanvas.isPointerHoldIn(rx + rw - 66, ry + 19, 58, 22) || GameCanvas.isPointerHoldIn(rx + 8, ry + 11, 44, 44))
            {
                showToyPopup = true;
                toyPopupPage = 0;
                GameCanvas.clearAllPointerEvent();
                return;
            }
        }
    }
}
}

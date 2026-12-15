using System;
using System.Collections.Generic;

namespace Game1
{
    public static class ZeusUI
    {
        public static Image bgBangTin, bgTaiXiu, bgRuong, bgKhamNgoc, bgPTN, bgDragon2Col, bgDragon1Col, bgDragonKhamNgoc, bgDragonTaiXiu, bgDragonPtn, imgRadarEmpty;
        public static Image btnGold, btnRed, btnBlue, btnGreen, btnPurple, btnClose, btnTab, btnTabSel, diceSlot;
        public static Image neonSlotNormal, neonSlotSelected, neonSlotVip, neonSlotLocked;
        private static bool loaded;

        public static void Load()
        {
            if (loaded) return;
            loaded = true;
            bgBangTin = GameCanvas.loadImage("/ZeusUI/bangtin_bg.png");
            bgTaiXiu = GameCanvas.loadImage("/ZeusUI/taixiu_bg.png");
            bgRuong = GameCanvas.loadImage("/ZeusUI/ruongsuutam_bg.png");
            bgKhamNgoc = GameCanvas.loadImage("/ZeusUI/khamngoc_bg.png");
            bgPTN = GameCanvas.loadImage("/ZeusUI/phongthinghiem_bg.png");
            btnGold = GameCanvas.loadImage("/ZeusUI/btn_fish_cast.png");
            btnRed = GameCanvas.loadImage("/ZeusUI/btn_fish_pull.png");
            btnBlue = GameCanvas.loadImage("/ZeusUI/btn_fish_auto.png");
            btnGreen = GameCanvas.loadImage("/ZeusUI/btn_vip_checkin.png");
            btnPurple = GameCanvas.loadImage("/ZeusUI/btn_bait_ma.png");
            btnClose = GameCanvas.loadImage("/ZeusUI/btn_close.png");
            btnTab = GameCanvas.loadImage("/ZeusUI/btn_switch_rod.png");
            btnTabSel = GameCanvas.loadImage("/ZeusUI/btn_upgrade.png");
            diceSlot = GameCanvas.loadImage("/ZeusUI/dice_slot.png");
            bgDragon2Col = GameCanvas.loadImage("/ZeusUI/zeus_dragon_2col.png");
            bgDragon1Col = GameCanvas.loadImage("/ZeusUI/zeus_dragon_1col.png");
            imgRadarEmpty = GameCanvas.loadImage("/ZeusUI/zeus_radar_empty.png");
            bgDragonKhamNgoc = GameCanvas.loadImage("/ZeusUI/zeus_dragon_khamngoc.png");
            bgDragonTaiXiu = GameCanvas.loadImage("/ZeusUI/zeus_dragon_taixiu.png");
            bgDragonPtn = GameCanvas.loadImage("/ZeusUI/zeus_dragon_ptn.png");
            neonSlotNormal = GameCanvas.loadImage("/ZeusUI/neon_slot_normal.png");
            neonSlotSelected = GameCanvas.loadImage("/ZeusUI/neon_slot_selected.png");
            neonSlotVip = GameCanvas.loadImage("/ZeusUI/neon_slot_vip.png");
            neonSlotLocked = GameCanvas.loadImage("/ZeusUI/neon_slot_locked.png");
        }

        public static bool IsTap()
        {
            bool _tap = (GameCanvas.isPointerJustRelease
                && System.Math.Abs(GameCanvas.px - GameCanvas.pxFirst) <= 12
                && System.Math.Abs(GameCanvas.py - GameCanvas.pyFirst) <= 12); if (_tap) ZeusSfx.PlayClick(); return _tap;
        }

        public static void DrawPanelBg(mGraphics g, Image bg, int px, int py, int pw, int ph)
        {
            if (bg != null) g.drawImage(bg, px, py);
            else
            {
                g.setColor(0x121B2E); g.fillRect(px, py, pw, ph);
                g.setColor(0xF1C40F); g.drawRect(px, py, pw, ph);
            }
            if (btnClose != null) g.drawImage(btnClose, px + pw - 28, py + 10);
            else
            {
                g.setColor(0xC0392B); g.fillRect(px + pw - 28, py + 10, 20, 20);
                mFont.tahoma_7b_white.drawString(g, "X", px + pw - 18, py + 15, mFont.CENTER);
            }
        }

        public static void DrawHudBox(mGraphics g, int x, int y, int w, int h, int borderColor)
        {
            g.setColor(0x10223D);
            g.fillRect(x, y, w, h);
            g.setColor(borderColor);
            g.drawRect(x, y, w, h);
        }

        public static void DrawDragonFrame(mGraphics g, bool twoCol, int px, int py, string title, string subtitle)
        {
            Image fr = twoCol ? bgDragon2Col : bgDragon1Col;
            if (fr != null)
            {
                g.drawImage(fr, px, py);
            }
            else
            {
                DrawPanelBg(g, bgBangTin, px, py, 440, 248);
            }
            mFont.tahoma_7b_dark.drawString(g, title, px + 84, py + 15, mFont.LEFT);
            if (!string.IsNullOrEmpty(subtitle))
            {
                mFont.tahoma_7.drawString(g, subtitle, px + 84, py + 29, mFont.LEFT);
                g.setColor(0x5A4326);
                g.fillRect(px + 84, py + 41, 148, 1);
            }
        }

        public static void DrawParchmentBox(mGraphics g, int x, int y, int w, int h)
        {
            g.setColor(0x1C150E); g.fillRect(x, y, w, h);
            g.setColor(0xC99945); g.fillRect(x + 1, y + 1, w - 2, h - 2);
            g.setColor(0xF7E8C8); g.fillRect(x + 2, y + 2, w - 4, h - 4);
            g.setColor(0xFFF6DF); g.fillRect(x + 2, y + 2, w - 4, 2);
        }

        public static void DrawNeonSlot(mGraphics g, int cx, int cy, int style)
        {
            Image img = (style == 1) ? neonSlotSelected : (style == 2 ? neonSlotVip : (style == 3 ? neonSlotLocked : neonSlotNormal));
            if (img != null)
            {
                g.drawImage(img, cx, cy, mGraphics.VCENTER | mGraphics.HCENTER);
            }
        }

        public static void DrawDragonBtn(mGraphics g, int x, int y, int w, int h, int style, string label)
        {
            // Mẫu 1: Neon Huyền Ngọc & Vàng Rồng (Dark glossy glass + bright neon rim + outer glow + gold corners)
            int glowOuter, rimNeon, bgDark, bgGloss;
            mFont fnt = mFont.tahoma_7b_white;
            if (style == 1) // Fiery Crimson-Gold Neon (Attack / Primary)
            {
                glowOuter = 0x7A1C14; rimNeon = 0xFF7B29; bgDark = 0x3D0B10; bgGloss = 0x6B1820; fnt = mFont.tahoma_7b_yellow;
            }
            else if (style == 2) // Emerald-Cyan Jade Neon (Skill / Confirm / Go)
            {
                glowOuter = 0x0B5E52; rimNeon = 0x2AF5C8; bgDark = 0x0B2B29; bgGloss = 0x164E49; fnt = mFont.tahoma_7b_white;
            }
            else if (style == 3 || style == 4) // Golden Dragon Neon (Ultimate / VIP)
            {
                glowOuter = 0x7A540E; rimNeon = 0xFFD84D; bgDark = 0x3A2408; bgGloss = 0x613D0E; fnt = mFont.tahoma_7b_yellow;
            }
            else // Dark Slate-Gold Neon (Upgrade / Default Tab)
            {
                glowOuter = 0x4A4636; rimNeon = 0xD4C28A; bgDark = 0x1D252C; bgGloss = 0x303D47; fnt = mFont.tahoma_7_white;
            }

            // Soft outer neon halo
            g.setColor(glowOuter);
            g.drawRect(x - 1, y - 1, w + 1, h + 1);
            // Dark glossy glass interior
            g.setColor(bgDark);
            g.fillRect(x + 1, y + 1, w - 2, h - 2);
            // Top glass sheen highlight
            g.setColor(bgGloss);
            g.fillRect(x + 2, y + 2, w - 4, System.Math.Max(2, (h - 4) / 2));
            // Luminous neon inner border
            g.setColor(rimNeon);
            g.drawRect(x, y, w - 1, h - 1);
            // Ornate gold corner accents
            g.setColor(0xF5D06B);
            g.fillRect(x, y, 2, 2);
            g.fillRect(x + w - 2, y, 2, 2);
            g.fillRect(x, y + h - 2, 2, 2);
            g.fillRect(x + w - 2, y + h - 2, 2, 2);

            if (!string.IsNullOrEmpty(label))
            {
                int cy = y + (h - 10) / 2;
                mFont.tahoma_7b_dark.drawString(g, label, x + w / 2 + 1, cy + 1, mFont.CENTER);
                fnt.drawString(g, label, x + w / 2, cy, mFont.CENTER);
            }
        }

        public static void DrawFlatBtn(mGraphics g, int x, int y, int w, int h, int bgHex, int borderHex, string label)
        {
            g.setColor(bgHex); g.fillRect(x, y, w, h);
            g.setColor(borderHex); g.drawRect(x, y, w, h);
            mFont.tahoma_7b_white.drawString(g, label, x + w / 2, y + (h - 10) / 2, mFont.CENTER);
        }

        public static void DrawBtn(mGraphics g, Image img, int x, int y, int w, int h, string label)
        {
            if (img != null)
            {
                g.drawImage(img, x, y);
                int bw = img.getWidth();
                int bh = img.getHeight();
                mFont.tahoma_7b_white.drawString(g, label, x + bw / 2, y + (bh - 10) / 2, mFont.CENTER);
            }
            else
            {
                g.setColor(0x2E86DE); g.fillRect(x, y, w, h);
                g.setColor(0xF1C40F); g.drawRect(x, y, w, h);
                mFont.tahoma_7b_white.drawString(g, label, x + w / 2, y + (h - 10) / 2, mFont.CENTER);
            }
        }

        public static string ItemName(int tempId)
        {
            try
            {
                ItemTemplate t = ItemTemplates.get((short)tempId);
                if (t != null && !string.IsNullOrEmpty(t.name)) return t.name;
            }
            catch (Exception) { }
            return "Item #" + tempId;
        }

        public static short ItemIcon(int tempId)
        {
            try
            {
                ItemTemplate t = ItemTemplates.get((short)tempId);
                if (t != null) return t.iconID;
            }
            catch (Exception) { }
            return -1;
        }
    }

    // ==================== 1. BẢNG TIN (104) - CÓ KÉO LƯỚT NỘI DUNG ====================
    public class ZeusBangTinScr : mScreen
    {
        public class Entry { public int id; public string title; public string info; }
        private static ZeusBangTinScr _instance;
        public static List<Entry> items = new List<Entry>();
        private int sel = 0;
        private int leftPage = 0;
        private int scrollY = 0;
        private int maxScrollY = 0;
        private bool dragging = false;
        private int lastDragY = 0;

        public static ZeusBangTinScr gI() { if (_instance == null) _instance = new ZeusBangTinScr(); return _instance; }
        public static void open() { ZeusUI.Load(); Service.gI().loadBangTin(); gI().scrollY = 0; gI().leftPage = 0; gI().switchToMe(); }

        public static void onMessage(Message msg)
        {
            try
            {
                msg.reader().readByte();
                int size = msg.reader().readUnsignedByte();
                List<Entry> list = new List<Entry>();
                for (int i = 0; i < size; i++)
                {
                    Entry e = new Entry();
                    e.id = msg.reader().readInt();
                    e.title = msg.reader().readUTF();
                    e.info = msg.reader().readUTF();
                    list.Add(e);
                }
                items = list;
                gI().sel = 0;
                gI().leftPage = 0;
                gI().scrollY = 0;
            }
            catch (Exception) { }
        }

        public override void update()
        {
            GameScr.gI().update();
            int pw = 440, ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;
            int rx = px + 172, ry = py + 64, rw = 222, rh = 156;
            if (GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(rx, ry, rw, rh))
            {
                if (!dragging) { dragging = true; lastDragY = GameCanvas.py; }
                else
                {
                    int dy = GameCanvas.py - lastDragY;
                    if (System.Math.Abs(dy) >= 1)
                    {
                        scrollY = System.Math.Max(0, System.Math.Min(maxScrollY, scrollY - dy));
                        lastDragY = GameCanvas.py;
                    }
                }
            }
            else dragging = false;
        }

        public override void paint(mGraphics g)
        {
            GameScr.gI().paint(g);
            int pw = 440, ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;
            ZeusUI.DrawDragonFrame(g, true, px, py, "BẢNG TIN MÁY CHỦ", "NRONATS");

            int lx = px + 46, ly = py + 64, lw = 114;
            int rx = px + 172, ry = py + 64, rw = 222, rh = 156;

            if (items.Count == 0)
            {
                ZeusUI.DrawParchmentBox(g, rx, ry, rw, rh);
                mFont.tahoma_7b_dark.drawString(g, "Chưa có bảng tin nào.", rx + rw / 2, ry + 68, mFont.CENTER);
                if (GameScr.info1 != null) GameScr.info1.paint(g);
                return;
            }
            if (sel >= items.Count) sel = 0;

            int perPage = 6;
            int totalPages = System.Math.Max(1, (items.Count + perPage - 1) / perPage);
            if (leftPage >= totalPages) leftPage = totalPages - 1;
            if (leftPage < 0) leftPage = 0;
            int startIdx = leftPage * perPage;

            for (int i = 0; i < perPage && startIdx + i < items.Count; i++)
            {
                int realIdx = startIdx + i;
                int iy = ly + i * 22;
                string t = (items[realIdx].title ?? ("Tin #" + (realIdx + 1))).Replace("\r", "").Replace("\n", " ");
                if (t.Length > 15) t = t.Substring(0, 14) + "..";
                ZeusUI.DrawDragonBtn(g, lx, iy, lw, 19, realIdx == sel ? 1 : 0, t);
            }

            if (totalPages > 1)
            {
                int pyNav = ly + 136;
                ZeusUI.DrawDragonBtn(g, lx, pyNav, 28, 17, 0, "<");
                mFont.tahoma_7b_white.drawString(g, (leftPage + 1) + "/" + totalPages, lx + lw / 2, pyNav + 4, mFont.CENTER);
                ZeusUI.DrawDragonBtn(g, lx + lw - 28, pyNav, 28, 17, 0, ">");
            }

            // Right Parchment Sheet
            ZeusUI.DrawParchmentBox(g, rx, ry, rw, rh);
            Entry cur = items[sel];
            ZeusUI.DrawDragonBtn(g, rx + 7, ry + 7, 30, 15, 1, "MỚI");
            string hdr = (cur.title ?? "").Replace("\r", "").Replace("\n", " ");
            if (hdr.Length > 26) hdr = hdr.Substring(0, 25) + "..";
            mFont.tahoma_7b_dark.drawString(g, hdr, rx + 42, ry + 10, mFont.LEFT);
            g.setColor(0x5A4326);
            g.fillRect(rx + 8, ry + 26, rw - 16, 1);

            int viewY = ry + 31;
            int viewH = rh - 37;
            string rawInfo = (cur.info ?? "").Replace("\r", "").Trim();
            while (rawInfo.IndexOf("\n\n") >= 0) rawInfo = rawInfo.Replace("\n\n", "\n");
            string[] lines = mFont.tahoma_7.splitFontArray(rawInfo, rw - 24);
            int totalH = lines.Length * 13 + 8;
            maxScrollY = System.Math.Max(0, totalH - viewH);
            if (scrollY > maxScrollY) scrollY = maxScrollY;

            g.setClip(rx + 6, viewY, rw - 16, viewH);
            for (int i = 0; i < lines.Length; i++)
            {
                int dy = viewY + i * 13 - scrollY;
                if (dy > viewY - 14 && dy < viewY + viewH)
                    mFont.tahoma_7.drawString(g, lines[i], rx + 9, dy, mFont.LEFT);
            }
            g.setClip(0, 0, GameCanvas.w, GameCanvas.h);

            if (maxScrollY > 0)
            {
                g.setColor(0x2B3A3E); g.fillRect(rx + rw - 9, viewY, 4, viewH);
                int thumbH = System.Math.Max(18, viewH * viewH / System.Math.Max(1, totalH));
                int thumbY = viewY + (int)((viewH - thumbH) * (float)scrollY / maxScrollY);
                g.setColor(0xE8B43C); g.fillRect(rx + rw - 9, thumbY, 4, thumbH);
            }
            if (GameScr.info1 != null) GameScr.info1.paint(g);
        }

        public override void updateKey()
        {
            if (ChatPopup.serverChatPopUp != null) { ChatPopup.serverChatPopUp.updateKey(); if (GameCanvas.isPointerJustRelease) { if (ChatPopup.serverChatPopUp.cmdNextLine != null) ChatPopup.serverChatPopUp.cmdNextLine.performAction(); else ChatPopup.serverChatPopUp = null; GameCanvas.isPointerJustRelease = false; } return; }
            if (ChatPopup.currChatPopup != null) { ChatPopup.currChatPopup.updateKey(); if (GameCanvas.isPointerJustRelease) { if (ChatPopup.currChatPopup.cmdNextLine != null) ChatPopup.currChatPopup.cmdNextLine.performAction(); else ChatPopup.currChatPopup = null; GameCanvas.isPointerJustRelease = false; } return; }
            if (!GameCanvas.isPointerJustRelease || System.Math.Abs(GameCanvas.px - GameCanvas.pxFirst) > 12 || System.Math.Abs(GameCanvas.py - GameCanvas.pyFirst) > 12) return;
            int pw = 440, ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;

            if (GameCanvas.isPointerHoldIn(px + 378, py + 8, 50, 50))
            {
                GameCanvas.isPointerJustRelease = false;
                GameScr.gI().switchToMe();
                return;
            }
            int lx = px + 46, ly = py + 64, lw = 114;
            int perPage = 6;
            int totalPages = System.Math.Max(1, (items.Count + perPage - 1) / perPage);
            int startIdx = leftPage * perPage;
            for (int i = 0; i < perPage && startIdx + i < items.Count; i++)
            {
                if (GameCanvas.isPointerHoldIn(lx, ly + i * 22, lw, 19))
                {
                    sel = startIdx + i; scrollY = 0;
                    GameCanvas.isPointerJustRelease = false;
                    return;
                }
            }
            if (totalPages > 1)
            {
                int pyNav = ly + 136;
                if (GameCanvas.isPointerHoldIn(lx, pyNav, 28, 17)) { leftPage = System.Math.Max(0, leftPage - 1); GameCanvas.isPointerJustRelease = false; return; }
                if (GameCanvas.isPointerHoldIn(lx + lw - 28, pyNav, 28, 17)) { leftPage = System.Math.Min(totalPages - 1, leftPage + 1); GameCanvas.isPointerJustRelease = false; return; }
            }
        }
    }

    // ==================== 2. TÀI XỈU (111) - 440x248 ====================
    public class ZeusTaiXiuScr : mScreen, IChatable
    {
        private static ZeusTaiXiuScr _instance;
        public static long remainSec, goldTai, goldXiu, lastSyncMs;
        public static int soPhien, plTai, plXiu, xx1, xx2, xx3;
        public static bool showKQ, nanKG;
        public static List<int> history = new List<int>();
        public static List<string> chatLines = new List<string>();
        public static string notice = "";
        public static long noticeTimeMs = 0;

        private bool showChatOverlay = false;

        private static long GetZeniCount()
        {
            long total = 0;
            try
            {
                Item[] bag = Char.myCharz().arrItemBag;
                if (bag != null)
                {
                    for (int i = 0; i < bag.Length; i++)
                    {
                        if (bag[i] != null && bag[i].template != null && bag[i].template.id == 1816)
                            total = (int)System.Math.Min(int.MaxValue, (long)total + bag[i].quantity);
                    }
                }
            }
            catch { }
            return total;
        }
        private int inputMode = 0; // 1 = Đặt Tài, 2 = Đặt Xỉu, 3 = Chat
        private long lastAutoSyncMs = 0;
        private int animTick = 0;

        public static ZeusTaiXiuScr gI() { if (_instance == null) _instance = new ZeusTaiXiuScr(); return _instance; }
        public static void sendAction(sbyte act)
        {
            Message m = null;
            try { m = new Message((sbyte)111); m.writer().writeByte(act); Session_ME.gI().sendMessage(m); }
            catch (Exception) { }
            finally { if (m != null) m.cleanup(); }
        }
        public static void sendBetDirect(sbyte act, long amount)
        {
            Message m = null;
            try { m = new Message((sbyte)111); m.writer().writeByte(act); m.writer().writeLong(amount); Session_ME.gI().sendMessage(m); }
            catch (Exception) { }
            finally { if (m != null) m.cleanup(); }
        }
        public static void sendChatDirect(string txt)
        {
            Message m = null;
            try { m = new Message((sbyte)111); m.writer().writeByte(6); m.writer().writeUTF(txt ?? ""); Session_ME.gI().sendMessage(m); }
            catch (Exception) { }
            finally { if (m != null) m.cleanup(); }
        }
        public static void open()
        {
            ZeusUI.Load();
            gI().showChatOverlay = false;
            gI().lastAutoSyncMs = mSystem.currentTimeMillis();
            sendAction(0);
            gI().switchToMe();
        }

        public static void onMessage(Message msg)
        {
            try
            {
                sbyte sub = msg.reader().readByte();
                if (sub == 0)
                {
                    msg.reader().readByte();
                    remainSec = msg.reader().readLong();
                    lastSyncMs = mSystem.currentTimeMillis();
                    soPhien = msg.reader().readInt();
                    plTai = msg.reader().readInt();
                    plXiu = msg.reader().readInt();
                    goldTai = msg.reader().readLong();
                    goldXiu = msg.reader().readLong();
                    xx1 = msg.reader().readInt();
                    xx2 = msg.reader().readInt();
                    xx3 = msg.reader().readInt();
                    nanKG = msg.reader().readBoolean();
                    showKQ = msg.reader().readBoolean();
                    int kqSize = msg.reader().readInt();
                    List<int> h = new List<int>();
                    for (int i = 0; i < kqSize; i++) h.Add(msg.reader().readInt());
                    history = h;
                    int chatSize = msg.reader().readInt();
                    List<string> cl = new List<string>();
                    for (int i = 0; i < chatSize; i++) cl.Add(msg.reader().readUTF());
                    chatLines = cl;
                }
                else if (sub == 4)
                {
                    notice = msg.reader().readUTF();
                    noticeTimeMs = mSystem.currentTimeMillis();
                    if (!string.IsNullOrEmpty(notice) && GameCanvas.currentScreen == gI() && GameScr.info1 != null)
                        GameScr.info1.addInfo(notice, 0);
                }
                else if (sub == 99)
                {
                    bool enabled = msg.reader().readByte() == 1;
                    BagVip.IconChucNang.hideTaiXiu = !enabled;
                    if (!enabled && GameCanvas.currentScreen == gI()) GameScr.gI().switchToMe();
                }
            }
            catch (Exception) { }
        }

        public void onChatFromMe(string text, string to)
        {
            ChatTextField.gI().close();
            GameCanvas.clearAllPointerEvent();
            if (string.IsNullOrEmpty(text)) { inputMode = 0; return; }
            string t = text.Trim();
            if (inputMode == 1 || inputMode == 2)
            {
                long amt = 0;
                if (long.TryParse(t, out amt) && amt > 0)
                {
                    sendBetDirect(inputMode == 1 ? (sbyte)4 : (sbyte)5, amt);
                }
                else
                {
                    GameScr.info1.addInfo("Vui lòng chỉ nhập số tiền cược hợp lệ!", 0);
                }
            }
            else if (inputMode == 3)
            {
                sendChatDirect(t);
            }
            inputMode = 0;
        }

        public void onCancelChat()
        {
            ChatTextField.gI().close();
            inputMode = 0;
            GameCanvas.clearAllPointerEvent();
        }

        public override void keyPress(int keyCode)
        {
            if (ChatTextField.gI().isShow)
            {
                ChatTextField.gI().keyPressed(keyCode);
                return;
            }
            base.keyPress(keyCode);
        }

        public override void update()
        {
            GameScr.gI().update();
            if (ChatTextField.gI().isShow) { ChatTextField.gI().update(); return; }
            animTick++;
            long now = mSystem.currentTimeMillis();
            long curSec = System.Math.Max(0, remainSec - (now - lastSyncMs) / 1000);
            // Auto-sync live every 2s when shaking/ending or every 4s normally so clock, dice & chat stay fresh!
            long syncInterval = (nanKG || curSec <= 3 || showKQ) ? 1000 : 3000;
            if (now - lastAutoSyncMs >= syncInterval)
            {
                lastAutoSyncMs = now;
                sendAction(0);
            }
        }

        public override void paint(mGraphics g)
        {
            GameScr.gI().paint(g);
            int pw = 440, ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;

            if (ZeusUI.bgDragonTaiXiu != null)
                g.drawImage(ZeusUI.bgDragonTaiXiu, px, py);
            else
                ZeusUI.DrawDragonFrame(g, false, px, py, "TÀI XỈU", "NRONATS");

            long curSec = System.Math.Max(0, remainSec - (mSystem.currentTimeMillis() - lastSyncMs) / 1000);
            bool isShaking = nanKG || (curSec <= 2 && !showKQ);

            // Header bar: Title left, Phiên & Live Countdown Clock right
            mFont.tahoma_7b_dark.drawString(g, "TÀI XỈU  •  NRONATS", px + 62, py + 17, mFont.LEFT);
            ZeusUI.DrawDragonBtn(g, px + 244, py + 14, 62, 16, 0, "Phiên #" + soPhien);
            string clockStr = isShaking ? "ĐANG LẮC" : ("Còn " + curSec + "s");
            ZeusUI.DrawDragonBtn(g, px + 310, py + 14, 70, 16, isShaking ? 4 : 1, clockStr);

            // Live Đồng Zeni (1816) balance box on the left of the result zone
            long myZeni = GetZeniCount();
            ZeusUI.DrawParchmentBox(g, px + 54, py + 60, 108, 24);
            short zeniIco = ZeusUI.ItemIcon(1816);
            if (zeniIco > 0)
                SmallImage.drawSmallImage(g, zeniIco, px + 67, py + 72, 0, mGraphics.VCENTER | mGraphics.HCENTER);
            mFont.tahoma_7b_dark.drawString(g, NinjaUtil.getMoneys(myZeni), px + 80, py + 63, mFont.LEFT);
            mFont.tahoma_7_grey.drawString(g, "Đồng Zeni", px + 80, py + 73, mFont.LEFT);

            // 3 Black Dragon Ball Dice (1-6 sao = item IDs 807..812) with live shake & persistent last result!
            int cx = px + pw / 2;
            int dy = py + 58;
            int[] diceVals = new int[3];
            if (isShaking)
            {
                diceVals[0] = ((animTick / 2 + 1) % 6) + 1;
                diceVals[1] = ((animTick / 2 + 3) % 6) + 1;
                diceVals[2] = ((animTick / 2 + 5) % 6) + 1;
            }
            else if (xx1 >= 1 && xx1 <= 6 && xx2 >= 1 && xx2 <= 6 && xx3 >= 1 && xx3 <= 6)
            {
                diceVals[0] = xx1; diceVals[1] = xx2; diceVals[2] = xx3;
            }
            else
            {
                diceVals[0] = 0; diceVals[1] = 0; diceVals[2] = 0;
            }

            for (int i = 0; i < 3; i++)
            {
                int shakeX = isShaking ? (((animTick + i * 3) % 3) - 1) * 2 : 0;
                int shakeY = isShaking ? (((animTick + i * 2) % 3) - 1) : 0;
                int dx = cx - 50 + i * 36 + shakeX;
                int ddy = dy + shakeY;
                ZeusUI.DrawParchmentBox(g, dx, ddy, 28, 28);
                if (diceVals[i] >= 1 && diceVals[i] <= 6)
                {
                    short ballIco = ZeusUI.ItemIcon(806 + diceVals[i]); // 807..812 = Ngọc đen 1..6 sao!
                    if (ballIco > 0)
                        SmallImage.drawSmallImage(g, ballIco, dx + 14, ddy + 14, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                    else
                        mFont.tahoma_7b_red.drawString(g, "" + diceVals[i], dx + 14, ddy + 9, mFont.CENTER);
                }
                else
                {
                    mFont.tahoma_7b_dark.drawString(g, "?", dx + 14, ddy + 9, mFont.CENTER);
                }
            }

            if (isShaking)
            {
                ZeusUI.DrawDragonBtn(g, cx + 62, dy + 6, 68, 16, 4, "LẮC NGỌC...");
            }
            else if (xx1 >= 1 && xx2 >= 1 && xx3 >= 1)
            {
                int sum = xx1 + xx2 + xx3;
                ZeusUI.DrawDragonBtn(g, cx + 62, dy + 6, 68, 16, sum >= 11 ? 1 : 2, sum >= 11 ? ("TÀI (" + sum + ")") : ("XỈU (" + sum + ")"));
            }

            // Left TÀI card
            ZeusUI.DrawDragonBtn(g, px + 102, py + 97, 86, 17, 1, "TÀI (11 - 18)");
            mFont.tahoma_7b_dark.drawString(g, "Người đặt: " + plTai, px + 118, py + 120, mFont.LEFT);
            mFont.tahoma_7.drawString(g, "Tổng đặt:", px + 118, py + 132, mFont.LEFT);
            mFont.tahoma_7b_red.drawString(g, NinjaUtil.getMoneys(goldTai), px + 118, py + 144, mFont.LEFT);
            ZeusUI.DrawDragonBtn(g, px + 54, py + 159, 134, 24, 1, "ĐẶT TÀI");

            // Right XỈU card
            ZeusUI.DrawDragonBtn(g, px + 296, py + 97, 86, 17, 4, "XỈU (3 - 10)");
            mFont.tahoma_7b_dark.drawString(g, "Người đặt: " + plXiu, px + 322, py + 120, mFont.CENTER);
            mFont.tahoma_7.drawString(g, "Tổng đặt:", px + 322, py + 132, mFont.CENTER);
            mFont.tahoma_7b_dark.drawString(g, NinjaUtil.getMoneys(goldXiu), px + 322, py + 144, mFont.CENTER);
            ZeusUI.DrawDragonBtn(g, px + 252, py + 159, 134, 24, 4, "ĐẶT XỈU");

            // History pills (FIXED: Server GameDuDoan stores 0 = TÀI, 1 = XỈU!)
            int hy = py + 196;
            int start = System.Math.Max(0, history.Count - 13);
            for (int i = start; i < history.Count; i++)
            {
                int idx = i - start;
                bool isTai = (history[i] == 0);
                g.setColor(0x1B140C); g.fillRect(px + 120 + idx * 21, hy, 17, 14);
                g.setColor(isTai ? 0xBD2816 : 0x1E825E); g.fillRect(px + 121 + idx * 21, hy + 1, 15, 12);
                mFont.tahoma_7b_white.drawString(g, isTai ? "T" : "X", px + 128 + idx * 21, hy + 2, mFont.CENTER);
            }

            // Bottom bar labels
            mFont.tahoma_7b_dark.drawString(g, "LÀM MỚI", px + 68, py + 221, mFont.CENTER);
            bool hasNotice = !string.IsNullOrEmpty(notice) && (mSystem.currentTimeMillis() - noticeTimeMs < 15000);
            if (hasNotice)
            {
                bool isWin = notice.Contains("THẮNG") || notice.Contains("+");
                g.setColor(isWin ? 0x1E825E : 0xB82A1E);
                g.fillRect(px + 122, py + 216, 196, 16);
                g.setColor(0xF5D06B);
                g.drawRect(px + 122, py + 216, 195, 15);
                g.setClip(px + 124, py + 216, 192, 16);
                int tw = mFont.tahoma_7b_yellow.getWidth(notice);
                if (tw > 186)
                {
                    int span = tw + 192;
                    int sx = (px + 316) - ((animTick * 2) % span);
                    mFont.tahoma_7b_yellow.drawString(g, notice, sx, py + 219, mFont.LEFT);
                }
                else
                {
                    mFont.tahoma_7b_yellow.drawString(g, notice, cx, py + 219, mFont.CENTER);
                }
                g.setClip(0, 0, GameCanvas.w, GameCanvas.h);
            }
            else
            {
                mFont.tahoma_7_white.drawString(g, "Minigame công bằng 100% • Vật phẩm ảo", cx, py + 221, mFont.CENTER);
            }
            mFont.tahoma_7b_dark.drawString(g, showChatOverlay ? "ĐÓNG CHAT" : ("CHAT (" + chatLines.Count + ")"), px + 372, py + 221, mFont.CENTER);

            // Live Chat Overlay Panel (when toggled ON — view & send chat without leaving Tài Xỉu!)
            if (showChatOverlay)
            {
                int chX = px + 66, chY = py + 62, chW = 308, chH = 148;
                ZeusUI.DrawParchmentBox(g, chX, chY, chW, chH);
                ZeusUI.DrawDragonBtn(g, chX + 6, chY + 5, 136, 16, 1, "PHÒNG CHAT TÀI XỈU");
                ZeusUI.DrawDragonBtn(g, chX + chW - 46, chY + 5, 40, 16, 0, "ĐÓNG");
                g.setColor(0x5A4326); g.fillRect(chX + 6, chY + 24, chW - 12, 1);

                if (chatLines.Count == 0)
                {
                    mFont.tahoma_7.drawString(g, "Chưa có ai chat. Bấm GỬI CHAT bên dưới!", chX + chW / 2, chY + 62, mFont.CENTER);
                }
                else
                {
                    int showCnt = System.Math.Min(7, chatLines.Count);
                    int stC = chatLines.Count - showCnt;
                    for (int i = 0; i < showCnt; i++)
                    {
                        string ln = chatLines[stC + i];
                        if (ln.Length > 44) ln = ln.Substring(0, 43) + "..";
                        mFont.tahoma_7.drawString(g, ln, chX + 10, chY + 29 + i * 13, mFont.LEFT);
                    }
                }
                ZeusUI.DrawDragonBtn(g, chX + chW / 2 - 58, chY + chH - 24, 116, 19, 2, "GỬI TIN NHẮN");
            }

            if (ChatTextField.gI().isShow) ChatTextField.gI().paint(g);
            if (GameScr.info1 != null) GameScr.info1.paint(g);
        }

        public override void updateKey()
        {
            int pw = 440, ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;
            if (GameCanvas.isPointerJustRelease && GameCanvas.isPointerHoldIn(px + 382, py + 6, 48, 48))
            {
                ChatTextField.gI().close();
                inputMode = 0;
                GameCanvas.clearAllPointerEvent();
                GameScr.gI().switchToMe();
                return;
            }
            if (ChatTextField.gI().isShow)
            {
                ChatTextField ctf = ChatTextField.gI();
                if (ctf.left != null && mScreen.getCmdPointerLast(ctf.left))
                {
                    GameCanvas.clearAllPointerEvent();
                    ctf.left.performAction();
                    return;
                }
                if (ctf.right != null && mScreen.getCmdPointerLast(ctf.right))
                {
                    GameCanvas.clearAllPointerEvent();
                    ctf.close();
                    inputMode = 0;
                    return;
                }
                if (GameCanvas.isPointerJustRelease && !GameCanvas.isPointerHoldIn(ctf.tfChat.x - 16, ctf.tfChat.y - 30, ctf.tfChat.width + 32, ctf.tfChat.height + 64))
                {
                    GameCanvas.clearAllPointerEvent();
                    ctf.close();
                    inputMode = 0;
                    return;
                }
                ctf.updateKey();
                return;
            }
            if (ChatPopup.serverChatPopUp != null) { ChatPopup.serverChatPopUp.updateKey(); if (GameCanvas.isPointerJustRelease) { if (ChatPopup.serverChatPopUp.cmdNextLine != null) ChatPopup.serverChatPopUp.cmdNextLine.performAction(); else ChatPopup.serverChatPopUp = null; GameCanvas.isPointerJustRelease = false; } return; }
            if (ChatPopup.currChatPopup != null) { ChatPopup.currChatPopup.updateKey(); if (GameCanvas.isPointerJustRelease) { if (ChatPopup.currChatPopup.cmdNextLine != null) ChatPopup.currChatPopup.cmdNextLine.performAction(); else ChatPopup.currChatPopup = null; GameCanvas.isPointerJustRelease = false; } return; }
            if (!GameCanvas.isPointerJustRelease || System.Math.Abs(GameCanvas.px - GameCanvas.pxFirst) > 12 || System.Math.Abs(GameCanvas.py - GameCanvas.pyFirst) > 12) return;

            if (showChatOverlay)
            {
                int chX = px + 66, chY = py + 62, chW = 308, chH = 148;
                if (GameCanvas.isPointerHoldIn(chX + chW - 48, chY + 3, 44, 20) || GameCanvas.isPointerHoldIn(px + 328, py + 214, 86, 24))
                {
                    showChatOverlay = false; GameCanvas.isPointerJustRelease = false; return;
                }
                if (GameCanvas.isPointerHoldIn(chX + chW / 2 - 58, chY + chH - 24, 116, 20))
                {
                    GameCanvas.isPointerJustRelease = false;
                    inputMode = 3;
                    ChatTextField.gI().strChat = "Chat Tài Xỉu";
                    ChatTextField.gI().tfChat.name = "Nhập nội dung...";
                    ChatTextField.gI().startChat2(this, string.Empty);
                    return;
                }
                return;
            }

            // Inline Bet TÀI (stays inside TaiXiu screen!)
            if (GameCanvas.isPointerHoldIn(px + 54, py + 159, 134, 26))
            {
                GameCanvas.isPointerJustRelease = false;
                inputMode = 1;
                ChatTextField.gI().strChat = "Đặt TÀI";
                ChatTextField.gI().tfChat.name = "Nhập số Đồng Zeni cược TÀI...";
                ChatTextField.gI().startChat2(this, string.Empty);
                return;
            }
            // Inline Bet XỈU (stays inside TaiXiu screen!)
            if (GameCanvas.isPointerHoldIn(px + 252, py + 159, 134, 26))
            {
                GameCanvas.isPointerJustRelease = false;
                inputMode = 2;
                ChatTextField.gI().strChat = "Đặt XỈU";
                ChatTextField.gI().tfChat.name = "Nhập số Đồng Zeni cược XỈU...";
                ChatTextField.gI().startChat2(this, string.Empty);
                return;
            }
            // Refresh
            if (GameCanvas.isPointerHoldIn(px + 26, py + 214, 86, 24))
            {
                GameCanvas.isPointerJustRelease = false;
                sendAction(0);
                return;
            }
            // Toggle live Chat overlay
            if (GameCanvas.isPointerHoldIn(px + 328, py + 214, 86, 24))
            {
                GameCanvas.isPointerJustRelease = false;
                showChatOverlay = !showChatOverlay;
                sendAction(0);
                return;
            }
        }
    }

    // ==================== 3. RƯƠNG SƯU TẦM (109) - LƯỚI ICON VẬT PHẨM THẬT ====================
    public class ZeusRuongSuuTamScr : mScreen
    {
        public class RuongCatalog { public int slot=-1; public int id; public byte type; public short tempId; public int optId; public int optParam; }
        public class RuongItem { public int slot; public short tempId; public int qty; public string info; public string content; }

        private static ZeusRuongSuuTamScr _instance;
        public static List<RuongCatalog>[] catalogs = new List<RuongCatalog>[5] { new List<RuongCatalog>(), new List<RuongCatalog>(), new List<RuongCatalog>(), new List<RuongCatalog>(), new List<RuongCatalog>() };
        public static List<RuongItem>[] tabs = new List<RuongItem>[5] { new List<RuongItem>(), new List<RuongItem>(), new List<RuongItem>(), new List<RuongItem>(), new List<RuongItem>() };
        public static byte activeAll;
        public static int[] maxSlots = new int[5];
        private static readonly string[] tabNames = { "Cải Trang", "Phụ Kiện", "Pet", "Linh Thú", "Thú Cưỡi" };
        private int curTab = 0, selIdx = 0;
        private int viewMode = 0; // 0 = Hành Trang (Bỏ vào), 1 = Tổng Chỉ Số (Full), 2 = Thư Viện (Full SQL mờ/sáng + Bỏ ra)
        private int curPage = 0;
        private int statPage = 0;

        public static ZeusRuongSuuTamScr gI() { if (_instance == null) _instance = new ZeusRuongSuuTamScr(); return _instance; }
        public static void sendSimple(sbyte act)
        {
            Message m = null;
            try { m = new Message((sbyte)109); m.writer().writeByte(act); Session_ME.gI().sendMessage(m); }
            catch (Exception) { }
            finally { if (m != null) m.cleanup(); }
        }
        public static void sendOp(sbyte action, sbyte type, int id)
        {
            Message m = null;
            try { m = new Message((sbyte)109); m.writer().writeByte(6); m.writer().writeByte(action); m.writer().writeByte(type); m.writer().writeInt(id); Session_ME.gI().sendMessage(m); }
            catch (Exception) { }
            finally { if (m != null) m.cleanup(); }
        }
        public static void open()
        {
            ZeusUI.Load();
            sendSimple(0);
            for (sbyte i = 1; i <= 5; i++) sendSimple(i);
            gI().switchToMe();
        }

        public static void onMessage(Message msg)
        {
            try
            {
                sbyte sub = msg.reader().readByte();
                if (sub == 0)
                {
                    msg.reader().readByte();
                    activeAll = (byte)msg.reader().readByte();
                    int total = msg.reader().readInt();
                    for (int i = 0; i < 5; i++) maxSlots[i] = msg.reader().readInt();
                    List<RuongCatalog>[] newCats = new List<RuongCatalog>[5] { new List<RuongCatalog>(), new List<RuongCatalog>(), new List<RuongCatalog>(), new List<RuongCatalog>(), new List<RuongCatalog>() };
                    for (int i = 0; i < total; i++)
                    {
                        RuongCatalog c = new RuongCatalog();
                        c.id = msg.reader().readInt();
                        c.type = (byte)msg.reader().readByte();
                        c.tempId = msg.reader().readShort();
                        c.optId = msg.reader().readUnsignedByte();
                        c.optParam = msg.reader().readInt();
                        if (c.type >= 0 && c.type < 5) newCats[c.type].Add(c);
                    }
                    catalogs = newCats;
                }
                else if (sub >= 1 && sub <= 5)
                {
                    int sz = msg.reader().readUnsignedByte();
                    List<RuongItem> list = new List<RuongItem>();
                    tabs[sub - 1] = list;
                    for (int i = 0; i < sz; i++)
                    {
                        RuongItem it = new RuongItem(); it.slot=i;
                        it.tempId = msg.reader().readShort();
                        if (it.tempId == -1) continue;
                        it.qty = msg.reader().readInt();
                        it.info = msg.reader().readUTF();
                        it.content = msg.reader().readUTF();
                        int ops = msg.reader().readUnsignedByte();
                        for (int k = 0; k < ops; k++) { msg.reader().readUnsignedByte(); msg.reader().readInt(); }
                        list.Add(it);
                    }
                }
            }
            catch (Exception) { }
        }

        private static bool HasInBag(short tempId)
        {
            try
            {
                Item[] bag = Char.myCharz().arrItemBag;
                if (bag != null)
                {
                    for (int i = 0; i < bag.Length; i++)
                        if (bag[i] != null && bag[i].template != null && bag[i].template.id == tempId) return true;
                }
            }
            catch (Exception) { }
            return false;
        }

        private static bool HasInRuong(int tabIdx, short tempId)
        {
            List<RuongItem> list = tabs[tabIdx];
            for (int i = 0; i < list.Count; i++)
                if (list[i].tempId == tempId) return true;
            return false;
        }

        private static RuongCatalog FindCatalog(int tabIdx, short tempId)
        {
            List<RuongCatalog> cat = catalogs[tabIdx];
            for (int i = 0; i < cat.Count; i++)
                if (cat[i].tempId == tempId) return cat[i];
            return null;
        }

        private static List<RuongCatalog> GetBagMatches(int tabIdx)
        {
            List<RuongCatalog> res = new List<RuongCatalog>();

            try
            {
                Item[] bag = Char.myCharz().arrItemBag;
                if (bag != null)
                {
                    for (int i = 0; i < bag.Length; i++)
                    {
                        if (bag[i] == null || bag[i].template == null) continue;
                        short tid = bag[i].template.id;

                        RuongCatalog match = FindCatalog(tabIdx, tid);
                        if (match != null)
                        {
                            res.Add(new RuongCatalog { slot=i,id=match.id,type=match.type,tempId=tid,optId=match.optId,optParam=match.optParam });
                        }
                    }
                }
            }
            catch (Exception) { }
            return res;
        }

        private static string FormatCatOpt(int optId, int param)
        {
            try
            {
                string s = new ItemOption(optId, param).getOptionString().Replace("$", "");
                if (!string.IsNullOrEmpty(s)) return s;
            }
            catch (Exception) { }
            return "Option #" + optId + " +" + param;
        }

        private static List<string> BuildTotalStatLines()
        {
            // Cộng dồn chỉ số cùng option_id trên tất cả 5 mục; khác option_id tách thành từng dòng riêng
            Dictionary<int, int> sumOpts = new Dictionary<int, int>();
            List<int> order = new List<int>();
            for (int t = 0; t < 5; t++)
            {
                HashSet<long> applied=new HashSet<long>();
                List<RuongItem> owned = tabs[t];
                List<RuongCatalog> cat = catalogs[t];
                for (int k = 0; k < owned.Count; k++)
                {
                    short tid = owned[k].tempId;
                    for (int i = 0; i < cat.Count; i++)
                    {
                        if (cat[i].tempId == tid)
                        {
                            int oid = cat[i].optId;
                            if (!sumOpts.ContainsKey(oid)) { sumOpts[oid] = 0; order.Add(oid); }
                            if (!applied.Add(((long)tid << 32) | (uint)oid)) continue;
                            int value=cat[i].optParam;
                            if (oid==156 || oid==183) sumOpts[oid]=System.Math.Max(sumOpts[oid],oid==183?System.Math.Min(100,value):value);
                            else sumOpts[oid]+=value;
                        }
                    }
                }
            }
            List<string> lines = new List<string>();
            for (int i = 0; i < order.Count; i++)
                lines.Add("• " + FormatCatOpt(order[i], sumOpts[order[i]]));
            return lines;
        }

        public override void update() { GameScr.gI().update(); }

        public override void paint(mGraphics g)
        {
            GameScr.gI().paint(g);
            int pw = 440, ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;
            ZeusUI.DrawDragonFrame(g, false, px, py, "SƯU TẦM NATS", tabNames[curTab].ToUpper() + " • Đã sưu tầm: " + tabs[curTab].Count + " / " + maxSlots[curTab] + " ô");

            List<RuongCatalog> bagList = GetBagMatches(curTab);
            List<RuongCatalog> libList = catalogs[curTab];

            // Left Category Column (5 categories + slot count)
            int lx = px + 46, ly = py + 64, lw = 76;
            for (int i = 0; i < 5; i++)
            {
                ZeusUI.DrawDragonBtn(g, lx, ly + i * 22, lw, 19, i == curTab ? 1 : 0, tabNames[i]);
            }
            ZeusUI.DrawDragonBtn(g, lx, ly + 114, lw, 18, 0, "Ô: " + tabs[curTab].Count + "/" + maxSlots[curTab]);

            // Top 3 Mode Tabs: HÀNH TRANG | TỔNG CHỈ SỐ | THƯ VIỆN
            int rx = px + 128, rw = 266;
            ZeusUI.DrawDragonBtn(g, rx, py + 47, 88, 17, viewMode == 0 ? 1 : 0, "HÀNH TRANG(" + bagList.Count + ")");
            ZeusUI.DrawDragonBtn(g, rx + 91, py + 47, 88, 17, viewMode == 1 ? 1 : 0, "TỔNG CHỈ SỐ");
            ZeusUI.DrawDragonBtn(g, rx + 182, py + 47, 84, 17, viewMode == 2 ? 1 : 0, "THƯ VIỆN(" + libList.Count + ")");

            int by0 = py + 202;

            // ===== TAB 1: TỔNG CHỈ SỐ (Full Parchment Sheet — cộng dồn 5 mục, tách dòng theo option_id) =====
            if (viewMode == 1)
            {
                ZeusUI.DrawParchmentBox(g, rx, py + 68, rw, 128);
                int totalOwned = 0;
                for (int t = 0; t < 5; t++) totalOwned += tabs[t].Count;
                mFont.tahoma_7b_red.drawString(g, "TỔNG CHỈ SỐ SƯU TẦM (" + totalOwned + " MÓN • " + (activeAll == 1 ? "BẬT" : "TẮT") + ")", rx + rw / 2, py + 74, mFont.CENTER);
                g.setColor(0x5A4326); g.fillRect(rx + 8, py + 86, rw - 16, 1);

                List<string> statLines = BuildTotalStatLines();
                int perStat = 7;
                int totalStatPages = System.Math.Max(1, (statLines.Count + perStat - 1) / perStat);
                if (statPage >= totalStatPages) statPage = totalStatPages - 1;
                if (statPage < 0) statPage = 0;

                if (statLines.Count == 0)
                {
                    mFont.tahoma_7.drawString(g, "Chưa có vật phẩm nào trong Thư Viện.", rx + rw / 2, py + 116, mFont.CENTER);
                    mFont.tahoma_7.drawString(g, "Vào HÀNH TRANG chọn đồ và bấm BỎ VÀO!", rx + rw / 2, py + 130, mFont.CENTER);
                }
                else
                {
                    int stStart = statPage * perStat;
                    for (int i = 0; i < perStat && stStart + i < statLines.Count; i++)
                    {
                        mFont.tahoma_7b_dark.drawString(g, statLines[stStart + i], rx + 10, py + 91 + i * 12, mFont.LEFT);
                    }
                }
                if (totalStatPages > 1)
                {
                    ZeusUI.DrawDragonBtn(g, rx + 8, py + 177, 46, 15, 0, "< TRƯỚC");
                    mFont.tahoma_7b_dark.drawString(g, "Trang " + (statPage + 1) + "/" + totalStatPages, rx + rw / 2, py + 180, mFont.CENTER);
                    ZeusUI.DrawDragonBtn(g, rx + rw - 54, py + 177, 46, 15, 0, "SAU >");
                }

                // Bottom 2 buttons on TỔNG CHỈ SỐ tab: MỞ THÊM Ô | KÍCH: BẬT/TẮT
                ZeusUI.DrawDragonBtn(g, rx, by0, 128, 20, 0, "MỞ THÊM Ô");
                ZeusUI.DrawDragonBtn(g, rx + 134, by0, 132, 20, activeAll == 1 ? 2 : 3, activeAll == 1 ? "KÍCH HOẠT: BẬT" : "KÍCH HOẠT: TẮT");
                if (GameScr.info1 != null) GameScr.info1.paint(g);
                return;
            }

            // ===== TAB 0 (HÀNH TRANG) & TAB 2 (THƯ VIỆN) =====
            List<RuongCatalog> activeList = (viewMode == 0) ? bagList : libList;
            int itemCount = activeList.Count;
            int perGridPage = 10;
            int totalGridPages = System.Math.Max(1, (itemCount + perGridPage - 1) / perGridPage);
            if (curPage >= totalGridPages) curPage = totalGridPages - 1;
            if (curPage < 0) curPage = 0;
            int pageStart = curPage * perGridPage;
            int pageCount = System.Math.Min(perGridPage, System.Math.Max(0, itemCount - pageStart));
            if (selIdx >= pageCount) selIdx = System.Math.Max(0, pageCount - 1);

            int gx0 = rx + 2, gy0 = py + 68;
            int cellW = 34, cellH = 33, stepX = 36, stepY = 36;
            for (int i = 0; i < perGridPage; i++)
            {
                int col = i % 5, row = i / 5;
                int bx = gx0 + col * stepX;
                int by = gy0 + row * stepY;
                ZeusUI.DrawParchmentBox(g, bx, by, cellW, cellH);

                if (i < pageCount)
                {
                    int realIdx = pageStart + i;
                    short tid = activeList[realIdx].tempId;
                    bool inRuong = HasInRuong(curTab, tid);
                    bool isDim = (viewMode == 2) && !inRuong;

                    if (i == selIdx)
                    {
                        g.setColor(0xD92B18); g.drawRect(bx, by, cellW - 1, cellH - 1);
                        g.setColor(0xF1C40F); g.drawRect(bx + 1, by + 1, cellW - 3, cellH - 3);
                    }
                    else if (inRuong)
                    {
                        g.setColor(0x1E825E); g.drawRect(bx + 1, by + 1, cellW - 3, cellH - 3);
                    }

                    short ico = ZeusUI.ItemIcon(tid);
                    if (ico > 0)
                        SmallImage.drawSmallImage(g, ico, bx + cellW / 2, by + 13, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                    else
                    {
                        g.setColor(0xD35400); g.fillRect(bx + cellW / 2 - 5, by + 8, 10, 10);
                    }

                    if (isDim)
                    {
                        g.setColor(0x000000, 0.70f);
                        g.fillRect(bx + 2, by + 2, cellW - 4, cellH - 4);
                    }

                    string tag = "";
                    int tagBg = 0x1E825E;
                    if (viewMode == 0) { tag = inRuong ? "ĐÃ CÓ" : "TÚI"; tagBg = inRuong ? 0x1E825E : 0xBD2816; }
                    else if (inRuong) { tag = "ĐÃ CÓ"; tagBg = 0x1E825E; }
                    if (!string.IsNullOrEmpty(tag))
                    {
                        g.setColor(tagBg); g.fillRect(bx + 2, by + cellH - 11, cellW - 4, 9);
                        mFont.tahoma_7_white.drawString(g, tag, bx + cellW / 2, by + cellH - 12, mFont.CENTER);
                    }
                }
            }
            if (itemCount == 0)
            {
                g.setColor(0x172528); g.fillRect(gx0 + 2, gy0 + 22, 174, 24);
                string emptyMsg = (viewMode == 0) ? ("Túi không có " + tabNames[curTab]) : ("Chưa có dữ liệu SQL");
                mFont.tahoma_7b_yellow.drawString(g, emptyMsg, gx0 + 90, gy0 + 29, mFont.CENTER);
            }

            ZeusUI.DrawDragonBtn(g, gx0, py + 141, 48, 16, 0, "< TRƯỚC");
            mFont.tahoma_7b_white.drawString(g, "Trang " + (curPage + 1) + "/" + totalGridPages, gx0 + 90, py + 144, mFont.CENTER);
            ZeusUI.DrawDragonBtn(g, gx0 + 130, py + 141, 48, 16, 0, "SAU >");

            // Right Parchment Preview Card
            int pvx = rx + 184, pvy = py + 68, pvw = 82, pvh = 89;
            ZeusUI.DrawParchmentBox(g, pvx, pvy, pvw, pvh);
            if (pageCount > 0 && selIdx < pageCount)
            {
                short selTid = activeList[pageStart + selIdx].tempId;
                short sIco = ZeusUI.ItemIcon(selTid);
                if (sIco > 0) SmallImage.drawSmallImage(g, sIco, pvx + pvw / 2, pvy + 26, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                string nm = ZeusUI.ItemName(selTid);
                if (nm.Length > 13) nm = nm.Substring(0, 12) + "..";
                mFont.tahoma_7b_dark.drawString(g, nm, pvx + pvw / 2, pvy + 48, mFont.CENTER);
                bool owned = HasInRuong(curTab, selTid);
                bool inBag = HasInBag(selTid);
                int stStyle = owned ? 2 : (inBag ? 1 : 3);
                string stText = owned ? "Đã sưu tầm" : (inBag ? "Có trong túi" : "Chưa có");
                if(viewMode==0) stText="Ô túi "+(activeList[pageStart+selIdx].slot+1);
                ZeusUI.DrawDragonBtn(g, pvx + 5, pvy + 65, pvw - 10, 17, stStyle, stText);
            }
            else
            {
                mFont.tahoma_7.drawString(g, "Chọn món", pvx + pvw / 2, pvy + 38, mFont.CENTER);
            }

            // Lower Parchment Item Effect Strip (no redundant TỔNG CHỈ SỐ button!)
            int sy = py + 162, sh = 36;
            ZeusUI.DrawParchmentBox(g, rx, sy, rw, sh);
            ZeusUI.DrawDragonBtn(g, rx + 5, sy + 9, 70, 18, 1, "HIỆU ỨNG");
            if (pageCount > 0 && selIdx < pageCount)
            {
                RuongCatalog cat = activeList[pageStart + selIdx];
                string optTxt = FormatCatOpt(cat.optId, cat.optParam);
                if (optTxt.Length > 30) optTxt = optTxt.Substring(0, 29) + "..";
                mFont.tahoma_7b_red.drawString(g, optTxt, rx + 80, sy + 7, mFont.LEFT);
                mFont.tahoma_7.drawString(g, "Cộng dồn tự động vào Tổng Chỉ Số.", rx + 80, sy + 20, mFont.LEFT);
            }
            else
            {
                mFont.tahoma_7.drawString(g, "Chọn vật phẩm để xem chỉ số.", rx + 80, sy + 13, mFont.LEFT);
            }

            // Bottom Action Buttons:
            // HÀNH TRANG (viewMode == 0): BỎ VÀO | MỞ THÊM Ô | KÍCH: BẬT/TẮT
            // THƯ VIỆN   (viewMode == 2): BỎ RA  | MỞ THÊM Ô | KÍCH: BẬT/TẮT
            if (viewMode == 0)
            {
                ZeusUI.DrawDragonBtn(g, rx, by0, 86, 20, 1, "BỎ VÀO");
                ZeusUI.DrawDragonBtn(g, rx + 90, by0, 86, 20, 0, "MỞ THÊM Ô");
                ZeusUI.DrawDragonBtn(g, rx + 180, by0, 86, 20, activeAll == 1 ? 2 : 3, activeAll == 1 ? "KÍCH: BẬT" : "KÍCH: TẮT");
            }
            else
            {
                ZeusUI.DrawDragonBtn(g, rx, by0, 86, 20, 1, "BỎ RA");
                ZeusUI.DrawDragonBtn(g, rx + 90, by0, 86, 20, 0, "MỞ THÊM Ô");
                ZeusUI.DrawDragonBtn(g, rx + 180, by0, 86, 20, activeAll == 1 ? 2 : 3, activeAll == 1 ? "KÍCH: BẬT" : "KÍCH: TẮT");
            }
            if (GameScr.info1 != null) GameScr.info1.paint(g);
        }

        public override void updateKey()
        {
            if (ChatPopup.serverChatPopUp != null) { ChatPopup.serverChatPopUp.updateKey(); if (GameCanvas.isPointerJustRelease) { if (ChatPopup.serverChatPopUp.cmdNextLine != null) ChatPopup.serverChatPopUp.cmdNextLine.performAction(); else ChatPopup.serverChatPopUp = null; GameCanvas.isPointerJustRelease = false; } return; }
            if (ChatPopup.currChatPopup != null) { ChatPopup.currChatPopup.updateKey(); if (GameCanvas.isPointerJustRelease) { if (ChatPopup.currChatPopup.cmdNextLine != null) ChatPopup.currChatPopup.cmdNextLine.performAction(); else ChatPopup.currChatPopup = null; GameCanvas.isPointerJustRelease = false; } return; }
            if (!GameCanvas.isPointerJustRelease || System.Math.Abs(GameCanvas.px - GameCanvas.pxFirst) > 12 || System.Math.Abs(GameCanvas.py - GameCanvas.pyFirst) > 12) return;
            int pw = 440, ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;
            if (GameCanvas.isPointerHoldIn(px + 378, py + 8, 50, 50)) { GameCanvas.isPointerJustRelease = false; GameScr.gI().switchToMe(); return; }

            int lx = px + 46, ly = py + 64, lw = 76;
            for (int i = 0; i < 5; i++)
            {
                if (GameCanvas.isPointerHoldIn(lx, ly + i * 22, lw, 19))
                {
                    curTab = i; curPage = 0; selIdx = 0;
                    sendSimple((sbyte)(i + 1));
                    GameCanvas.isPointerJustRelease = false;
                    return;
                }
            }

            int rx = px + 128, rw = 266;
            if (GameCanvas.isPointerHoldIn(rx, py + 47, 88, 17)) { viewMode = 0; curPage = 0; selIdx = 0; GameCanvas.isPointerJustRelease = false; return; }
            if (GameCanvas.isPointerHoldIn(rx + 91, py + 47, 88, 17)) { viewMode = 1; statPage = 0; GameCanvas.isPointerJustRelease = false; return; }
            if (GameCanvas.isPointerHoldIn(rx + 182, py + 47, 84, 17)) { viewMode = 2; curPage = 0; selIdx = 0; GameCanvas.isPointerJustRelease = false; return; }

            int by0 = py + 202;
            if (viewMode == 1)
            {
                List<string> statLines = BuildTotalStatLines();
                int totalStatPages = System.Math.Max(1, (statLines.Count + 6) / 7);
                if (totalStatPages > 1)
                {
                    if (GameCanvas.isPointerHoldIn(rx + 8, py + 177, 46, 15)) { statPage = System.Math.Max(0, statPage - 1); GameCanvas.isPointerJustRelease = false; return; }
                    if (GameCanvas.isPointerHoldIn(rx + rw - 54, py + 177, 46, 15)) { statPage = System.Math.Min(totalStatPages - 1, statPage + 1); GameCanvas.isPointerJustRelease = false; return; }
                }
                if (GameCanvas.isPointerHoldIn(rx, by0, 128, 20)) { sendOp(2, (sbyte)curTab, 0); GameCanvas.isPointerJustRelease = false; return; }
                if (GameCanvas.isPointerHoldIn(rx + 134, by0, 132, 20)) { sendSimple(7); sendSimple(0); GameCanvas.isPointerJustRelease = false; return; }
                return;
            }

            List<RuongCatalog> activeList = (viewMode == 0) ? GetBagMatches(curTab) : catalogs[curTab];
            int itemCount = activeList.Count;
            int perGridPage = 10;
            int totalGridPages = System.Math.Max(1, (itemCount + perGridPage - 1) / perGridPage);
            if (curPage >= totalGridPages) curPage = totalGridPages - 1;
            int pageStart = curPage * perGridPage;
            int pageCount = System.Math.Min(perGridPage, System.Math.Max(0, itemCount - pageStart));

            int gx0 = rx + 2, gy0 = py + 68;
            if (GameCanvas.isPointerHoldIn(gx0, py + 141, 48, 16)) { if (curPage > 0) { curPage--; selIdx = 0; } GameCanvas.isPointerJustRelease = false; return; }
            if (GameCanvas.isPointerHoldIn(gx0 + 130, py + 141, 48, 16)) { if (curPage < totalGridPages - 1) { curPage++; selIdx = 0; } GameCanvas.isPointerJustRelease = false; return; }

            for (int i = 0; i < pageCount; i++)
            {
                int bx = gx0 + (i % 5) * 36, by = gy0 + (i / 5) * 36;
                if (GameCanvas.isPointerHoldIn(bx, by, 34, 33)) { selIdx = i; GameCanvas.isPointerJustRelease = false; return; }
            }

            if (GameCanvas.isPointerHoldIn(rx, by0, 86, 20))
            {
                if (pageCount > 0 && selIdx < pageCount)
                {
                    short tid = activeList[pageStart + selIdx].tempId;
                    // viewMode 0 = BỎ VÀO (action 0), viewMode 2 = BỎ RA (action 1)
                    int index=activeList[pageStart+selIdx].slot;
                    if(viewMode!=0)foreach(RuongItem ownedItem in tabs[curTab])if(ownedItem.tempId==tid){index=ownedItem.slot;break;}
                    if(index>=0)sendOp(viewMode == 0 ? (sbyte)0 : (sbyte)1, (sbyte)curTab, ((index+1)<<16) | (ushort)tid);
                }
                GameCanvas.isPointerJustRelease = false; return;
            }
            if (GameCanvas.isPointerHoldIn(rx + 90, by0, 86, 20)) { sendOp(2, (sbyte)curTab, 0); GameCanvas.isPointerJustRelease = false; return; }
            if (GameCanvas.isPointerHoldIn(rx + 180, by0, 86, 20)) { sendSimple(7); sendSimple(0); GameCanvas.isPointerJustRelease = false; return; }
        }
    }

    public class ZeusKhamNgocScr : mScreen
    {
        public class LevelInfo { public int level, tempId, maxVal, optId, optParam; }
        public class SlotTpl { public int id; public List<LevelInfo> levels = new List<LevelInfo>(); }
        public class PlayerSlot { public int idNro, levelNro; }

        private static ZeusKhamNgocScr _instance;
        public static List<SlotTpl> templates = new List<SlotTpl>();
        public static List<PlayerSlot> playerSlots = new List<PlayerSlot>();
        public static byte activeFlag;
        private int curSet = 0;  // 0..4 (5 sets of 7 Dragon Balls)
        private int selSlot = 0; // 0..6 within current set
        private int statModalMode = 0; // 0 = đóng, 1 = chỉ số bộ này, 2 = tổng chỉ số cả 5 bộ

        private static readonly string[] setNames = { "Ngọc Rồng", "Ngọc Đen", "Ngọc Băng", "Ngọc Siêu Cấp", "Ngọc VIP" };
        private static readonly int[] setBaseItem = { 14, 807, 925, 1155, 1185 };

        // Exact socket centers in 440x248 logical space matching zeus_dragon_khamngoc.png:
        private static readonly int[] sockX = { 83, 83, 125, 128, 83, 38, 41 };
        private static readonly int[] sockY = { 128, 80, 101, 151, 178, 151, 101 };

        public static ZeusKhamNgocScr gI() { if (_instance == null) _instance = new ZeusKhamNgocScr(); return _instance; }
        public static void sendCmd(sbyte act, sbyte val)
        {
            Message m = null;
            try { m = new Message((sbyte)108); m.writer().writeByte(act); m.writer().writeByte(val); Session_ME.gI().sendMessage(m); }
            catch (Exception) { }
            finally { if (m != null) m.cleanup(); }
        }
        public static void open() { ZeusUI.Load(); sendCmd(0, 0); sendCmd(1, 0); gI().switchToMe(); }

        public static void onMessage(Message msg)
        {
            try
            {
                sbyte sub = msg.reader().readByte();
                if (sub == 0)
                {
                    msg.reader().readByte();
                    int sz = msg.reader().readUnsignedByte();
                    List<SlotTpl> list = new List<SlotTpl>();
                    for (int i = 0; i < sz; i++)
                    {
                        SlotTpl s = new SlotTpl();
                        s.id = msg.reader().readInt();
                        int lsz = msg.reader().readUnsignedByte();
                        for (int k = 0; k < lsz; k++)
                        {
                            LevelInfo lv = new LevelInfo();
                            lv.level = msg.reader().readInt();
                            lv.tempId = msg.reader().readInt();
                            lv.maxVal = msg.reader().readInt();
                            lv.optId = msg.reader().readInt();
                            lv.optParam = msg.reader().readInt();
                            s.levels.Add(lv);
                        }
                        list.Add(s);
                    }
                    templates = list;
                }
                else if (sub == 1)
                {
                    activeFlag = (byte)msg.reader().readByte();
                    int sz = msg.reader().readUnsignedByte();
                    List<PlayerSlot> psList = new List<PlayerSlot>();
                    for (int i = 0; i < sz; i++)
                    {
                        PlayerSlot ps = new PlayerSlot();
                        ps.idNro = msg.reader().readInt();
                        ps.levelNro = msg.reader().readInt();
                        psList.Add(ps);
                    }
                    playerSlots = psList;
                }
            }
            catch (Exception) { }
        }

        private static int GetNumSets()
        {
            int n = templates.Count / 7;
            if (n < 1) n = 1;
            if (n > setNames.Length) n = setNames.Length;
            return n;
        }

        private static int CountBagItem(int tempId)
        {
            int total = 0;
            try
            {
                Item[] bag = Char.myCharz().arrItemBag;
                if (bag != null)
                {
                    for (int i = 0; i < bag.Length; i++)
                    {
                        if (bag[i] != null && bag[i].template != null && bag[i].template.id == tempId)
                            total = (int)System.Math.Min(int.MaxValue, (long)total + bag[i].quantity);
                    }
                }
            }
            catch (Exception) { }
            return total;
        }

        private static string FormatOpt(int optId, int optParam)
        {
            try
            {
                ItemOption io = new ItemOption(optId, optParam);
                string s = io.getOptionString().Replace("$", "");
                if (!string.IsNullOrEmpty(s)) return s;
            }
            catch (Exception) { }
            return "Chỉ số #" + optId + " (+" + optParam + ")";
        }

        public override void update() { GameScr.gI().update(); }

        public override void paint(mGraphics g)
        {
            GameScr.gI().paint(g);
            int pw = 440, ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;

            if (ZeusUI.bgDragonKhamNgoc != null)
                g.drawImage(ZeusUI.bgDragonKhamNgoc, px, py);
            else
                ZeusUI.DrawDragonFrame(g, true, px, py, "KHẢM NGỌC RỒNG", "NRONATS");

            int numSets = GetNumSets();
            if (curSet >= numSets) curSet = 0;
            int baseSlot = curSet * 7;
            int globalSlot = baseSlot + selSlot;

            // Header title + Set Switcher (< Bộ 1/5: Ngọc Rồng >)
            mFont.tahoma_7b_dark.drawString(g, "KHẢM NGỌC RỒNG", px + 106, py + 16, mFont.CENTER);
            if (numSets > 1)
            {
                ZeusUI.DrawDragonBtn(g, px + 244, py + 14, 18, 16, 1, "<");
                ZeusUI.DrawDragonBtn(g, px + 264, py + 14, 96, 16, 0, (curSet + 1) + "/" + numSets + ": " + setNames[curSet]);
                ZeusUI.DrawDragonBtn(g, px + 362, py + 14, 18, 16, 1, ">");
            }

            // Draw 7 Dragon Balls of current set inside hexagonal tray sockets
            for (int i = 0; i < 7; i++)
            {
                int cx = px + sockX[i];
                int cy = py + sockY[i];
                int gIdx = baseSlot + i;
                int curLv = (gIdx < playerSlots.Count) ? playerSlots[gIdx].levelNro : -1;
                bool isSel = (i == selSlot);

                if (isSel)
                {
                    g.setColor(0xE03E23); g.drawRect(cx - 14, cy - 14, 28, 28);
                    g.setColor(0xFFD54F); g.drawRect(cx - 13, cy - 13, 26, 26);
                }

                short dbIcon = ZeusUI.ItemIcon(setBaseItem[curSet] + i);
                if (dbIcon > 0)
                    SmallImage.drawSmallImage(g, dbIcon, cx, cy - 1, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                else
                {
                    g.setColor(0xF39C12); g.fillRect(cx - 7, cy - 7, 14, 14);
                }

                if (curLv < 0)
                {
                    g.setColor(0x000000, 0.55f);
                    g.fillRect(cx - 11, cy - 11, 22, 22);
                }

                string badge = (i + 1) + "★·" + (curLv >= 0 ? ("Lv." + (curLv + 1)) : "Chưa");
                g.setColor(0x1B140C); g.fillRect(cx - 22, cy + 9, 44, 11);
                g.setColor(isSel ? 0xBD2816 : 0xF5E4C2); g.fillRect(cx - 21, cy + 10, 42, 9);
                mFont bf = isSel ? mFont.tahoma_7_white : mFont.tahoma_7;
                bf.drawString(g, badge, cx, cy + 9, mFont.CENTER);
            }

            // Bottom-left 2 Neon Stat Buttons: [CS BỘ NÀY] & [TỔNG 5 BỘ]
            ZeusUI.DrawDragonBtn(g, px + 18, py + 206, 63, 18, 2, "CS BỘ NÀY");
            ZeusUI.DrawDragonBtn(g, px + 85, py + 206, 65, 18, 4, "TỔNG 5 BỘ");

            // Right Bay (x = px + 168 .. 422, w = 254)
            int rx = px + 168, rw = 254;
            int myLv = (globalSlot < playerSlots.Count) ? playerSlots[globalSlot].levelNro : -1;
            SlotTpl tpl = (globalSlot < templates.Count) ? templates[globalSlot] : null;
            int maxLv = (tpl != null && tpl.levels.Count > 0) ? tpl.levels.Count : 10;
            int curDisp = (myLv >= 0) ? (myLv + 1) : 0;
            bool isMax = (tpl != null && myLv + 1 >= tpl.levels.Count);
            LevelInfo curInfo = (tpl != null && myLv >= 0 && myLv < tpl.levels.Count) ? tpl.levels[myLv] : null;
            LevelInfo nextInfo = (tpl != null && !isMax && myLv + 1 >= 0 && myLv + 1 < tpl.levels.Count) ? tpl.levels[myLv + 1] : null;

            // 1. Top Header + Progress Bar Parchment Card
            int c1y = py + 50, c1h = 44;
            ZeusUI.DrawParchmentBox(g, rx, c1y, rw, c1h);
            mFont.tahoma_7b_dark.drawString(g, setNames[curSet] + " " + (selSlot + 1) + " Sao", rx + 10, c1y + 8, mFont.LEFT);
            mFont.tahoma_7b_dark.drawString(g, "Cấp hiện tại: " + curDisp + " / " + maxLv, rx + rw - 10, c1y + 8, mFont.RIGHT);

            int barX = rx + 10, barY = c1y + 25, barW = rw - 20, barH = 11;
            g.setColor(0x1B140C); g.fillRect(barX, barY, barW, barH);
            g.setColor(0x223338); g.fillRect(barX + 1, barY + 1, barW - 2, barH - 2);
            int fillW = (maxLv > 0) ? (int)((long)(barW - 2) * curDisp / maxLv) : 0;
            if (fillW > 0)
            {
                g.setColor(0xF5B727); g.fillRect(barX + 1, barY + 1, fillW, barH - 2);
                g.setColor(0xFFE57F); g.fillRect(barX + 1, barY + 1, fillW, 3);
            }

            // 2. Two Side-by-Side Cards: HIỆN TẠI & CẤP KẾ TIẾP
            int c2y = py + 100, c2h = 42, halfW = 124;
            ZeusUI.DrawParchmentBox(g, rx, c2y, halfW, c2h);
            ZeusUI.DrawDragonBtn(g, rx + 26, c2y - 4, 72, 13, 1, "HIỆN TẠI");
            string curOptStr = (curInfo != null) ? FormatOpt(curInfo.optId, curInfo.optParam) : "Chưa kích hoạt";
            if (curOptStr.Length > 22) curOptStr = curOptStr.Substring(0, 21) + "..";
            mFont.tahoma_7b_dark.drawString(g, curOptStr, rx + halfW / 2, c2y + 18, mFont.CENTER);

            int rx2 = rx + halfW + 6;
            ZeusUI.DrawParchmentBox(g, rx2, c2y, halfW, c2h);
            ZeusUI.DrawDragonBtn(g, rx2 + 20, c2y - 4, 84, 13, 1, "CẤP KẾ TIẾP");
            string nextOptStr = isMax ? "ĐÃ ĐẠT TỐI ĐA" : ((nextInfo != null) ? FormatOpt(nextInfo.optId, nextInfo.optParam) : "---");
            if (nextOptStr.Length > 22) nextOptStr = nextOptStr.Substring(0, 21) + "..";
            mFont.tahoma_7b_red.drawString(g, nextOptStr, rx2 + halfW / 2, c2y + 18, mFont.CENTER);

            // 3. Material Requirement Card
            int c3y = py + 148, c3h = 38;
            ZeusUI.DrawParchmentBox(g, rx, c3y, rw, c3h);
            ZeusUI.DrawDragonBtn(g, rx + rw / 2 - 58, c3y - 4, 116, 13, 1, "NGUYÊN LIỆU NÂNG CẤP");
            if (nextInfo != null)
            {
                short matIco = ZeusUI.ItemIcon(nextInfo.tempId);
                if (matIco > 0) SmallImage.drawSmallImage(g, matIco, rx + 18, c3y + 22, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                string matName = ZeusUI.ItemName(nextInfo.tempId);
                if (matName.Length > 18) matName = matName.Substring(0, 17) + "..";
                int have = CountBagItem(nextInfo.tempId);
                bool enough = (have >= nextInfo.maxVal);
                mFont.tahoma_7b_dark.drawString(g, matName, rx + 32, c3y + 16, mFont.LEFT);
                mFont.tahoma_7.drawString(g, "Có: " + have + "/" + nextInfo.maxVal, rx + rw - 48, c3y + 16, mFont.RIGHT);
                ZeusUI.DrawDragonBtn(g, rx + rw - 44, c3y + 14, 38, 15, enough ? 2 : 1, enough ? "ĐỦ" : "THIẾU");
            }
            else
            {
                mFont.tahoma_7b_dark.drawString(g, isMax ? "Viên ngọc này đã đạt cấp tối đa!" : "Đang tải dữ liệu...", rx + rw / 2, c3y + 17, mFont.CENTER);
            }

            // 4. Bottom 2 Dragon Action Buttons:
            // Left: "KÍCH HOẠT NGỌC" ONLY when curDisp == 0 (myLv < 0), "NÂNG CẤP" when curDisp >= 1, "ĐÃ TỐI ĐA" when maxed!
            int b4y = py + 193;
            string upLbl = isMax ? "ĐÃ TỐI ĐA" : (myLv < 0 ? "KÍCH HOẠT NGỌC" : "NÂNG CẤP");
            ZeusUI.DrawDragonBtn(g, rx, b4y, 124, 27, isMax ? 3 : 1, upLbl);
            ZeusUI.DrawDragonBtn(g, rx + 130, b4y, 124, 27, activeFlag == 1 ? 2 : 0, activeFlag == 1 ? "KÍCH HOẠT: BẬT" : "KÍCH HOẠT: TẮT");

            // Modal xem chỉ số 1 bộ hoặc tổng cả 5 bộ Khảm Ngọc
            if (statModalMode == 1 || statModalMode == 2)
            {
                int mw = 424, mh = 208;
                int mx = (GameCanvas.w - mw) / 2;
                int my = (GameCanvas.h - mh) / 2;
                g.setColor(0x000000, 0.65f);
                g.fillRect(px, py, pw, ph);
                ZeusUI.DrawParchmentBox(g, mx, my, mw, mh);
                g.setColor(0x223B3F);
                g.fillRect(mx + 2, my + 2, mw - 4, 20);
                string mTitle = (statModalMode == 1) ? ("CHỈ SỐ BỘ: " + setNames[curSet].ToUpper()) : "TỔNG CHỈ SỐ CẢ 5 BỘ NGỌC RỒNG";
                mFont.tahoma_7b_yellow.drawString(g, mTitle, mx + mw / 2, my + 6, mFont.CENTER);
                ZeusUI.DrawDragonBtn(g, mx + mw - 22, my + 3, 19, 17, 1, "X");

                Dictionary<int, int> sumOpts = new Dictionary<int, int>();
                int[,] percents = new int[5, 104];
                int startS = (statModalMode == 1) ? (curSet * 7) : 0;
                int endS = (statModalMode == 1) ? System.Math.Min(templates.Count, curSet * 7 + 7) : templates.Count;
                int activeCount = 0;
                for (int si = startS; si < endS && si < playerSlots.Count; si++)
                {
                    int lv = playerSlots[si].levelNro;
                    if (lv >= 0 && si < templates.Count)
                    {
                        activeCount++;
                        int maxK = System.Math.Min(lv, templates[si].levels.Count - 1);
                        for (int k = 0; k <= maxK; k++)
                        {
                            LevelInfo li = templates[si].levels[k];
                            if ((li.optId == 50 || li.optId == 77 || li.optId == 103) && si < 35)
                                percents[si / 7, li.optId] += li.optParam;
                            if (sumOpts.ContainsKey(li.optId)) sumOpts[li.optId] += li.optParam;
                            else sumOpts[li.optId] = li.optParam;
                        }
                    }
                }
                int ly = my + 28;
                mFont.tahoma_7b_dark.drawString(g, "Số viên đã kích hoạt: " + activeCount + " / " + (endS - startS) + (activeFlag == 1 ? " (Đang BẬT)" : " (Đang TẮT)"), mx + 10, ly, mFont.LEFT);
                ly += 15;
                if (sumOpts.Count == 0)
                {
                    mFont.tahoma_7_grey.drawString(g, "Chưa có viên ngọc nào được kích hoạt.", mx + mw / 2, my + 90, mFont.CENTER);
                }
                else
                {
                    int drawn = 0;
                    foreach (KeyValuePair<int, int> kv in sumOpts)
                    {
                        string line17 = FormatOpt(kv.Key, kv.Value);
                        if (kv.Key == 50 || kv.Key == 77 || kv.Key == 103)
                        {
                            double factor = 1d;
                            for (int set = 0; set < 5; set++) factor *= 1d + percents[set, kv.Key] / 100d;
                            line17 = (kv.Key == 50 ? "Sức đánh" : kv.Key == 77 ? "HP" : "KI") + " x" + factor.ToString("0.######");
                        }
                        if (kv.Key == 18 || kv.Key == 108)
                            line17 = (kv.Key == 18 ? "Chính xác " : "Né đòn ") + System.Math.Min(100, kv.Value) + "% (trần 100%)";
                        if (kv.Key == 156) line17 = "Đấm cộng dồn tối đa " + kv.Value + "%";
                        if (kv.Key == 78) line17 = "Sức Hủy Diệt +" + kv.Value + "%";
                        if (kv.Key == 95 || kv.Key == 96) line17 = (kv.Key == 95 ? "Hút HP " : "Hút KI ") + kv.Value + "%";
                        mFont.tahoma_7b_green2.drawString(g, "• " + line17, mx + 9 + (drawn / 10) * 210, ly + 13 * (drawn % 10), mFont.LEFT);
                        drawn++;
                    }
                }
                ZeusUI.DrawDragonBtn(g, mx + mw / 2 - 40, my + mh - 24, 80, 18, 0, "ĐÓNG");
            }
            if (GameScr.info1 != null) GameScr.info1.paint(g);
        }

        public override void updateKey()
        {
            if (ChatPopup.serverChatPopUp != null) { ChatPopup.serverChatPopUp.updateKey(); if (GameCanvas.isPointerJustRelease) { if (ChatPopup.serverChatPopUp.cmdNextLine != null) ChatPopup.serverChatPopUp.cmdNextLine.performAction(); else ChatPopup.serverChatPopUp = null; GameCanvas.isPointerJustRelease = false; } return; }
            if (ChatPopup.currChatPopup != null) { ChatPopup.currChatPopup.updateKey(); if (GameCanvas.isPointerJustRelease) { if (ChatPopup.currChatPopup.cmdNextLine != null) ChatPopup.currChatPopup.cmdNextLine.performAction(); else ChatPopup.currChatPopup = null; GameCanvas.isPointerJustRelease = false; } return; }
            if (!GameCanvas.isPointerJustRelease || System.Math.Abs(GameCanvas.px - GameCanvas.pxFirst) > 12 || System.Math.Abs(GameCanvas.py - GameCanvas.pyFirst) > 12) return;
            int pw = 440, ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;

            if (statModalMode != 0)
            {
                statModalMode = 0;
                GameCanvas.isPointerJustRelease = false;
                return;
            }
            if (GameCanvas.isPointerHoldIn(px + 18, py + 204, 63, 22))
            {
                statModalMode = 1;
                GameCanvas.isPointerJustRelease = false;
                return;
            }
            if (GameCanvas.isPointerHoldIn(px + 85, py + 204, 65, 22))
            {
                statModalMode = 2;
                GameCanvas.isPointerJustRelease = false;
                return;
            }
            if (GameCanvas.isPointerHoldIn(px + 382, py + 6, 48, 48)) { GameCanvas.isPointerJustRelease = false; GameScr.gI().switchToMe(); return; }

            int numSets = GetNumSets();
            if (numSets > 1)
            {
                if (GameCanvas.isPointerHoldIn(px + 240, py + 10, 24, 24))
                {
                    curSet = (curSet + numSets - 1) % numSets;
                    selSlot = 0;
                    GameCanvas.isPointerJustRelease = false;
                    return;
                }
                if (GameCanvas.isPointerHoldIn(px + 358, py + 10, 24, 24))
                {
                    curSet = (curSet + 1) % numSets;
                    selSlot = 0;
                    GameCanvas.isPointerJustRelease = false;
                    return;
                }
            }

            for (int i = 0; i < 7; i++)
            {
                int cx = px + sockX[i];
                int cy = py + sockY[i];
                if (GameCanvas.isPointerHoldIn(cx - 18, cy - 16, 36, 36))
                {
                    selSlot = i;
                    GameCanvas.isPointerJustRelease = false;
                    return;
                }
            }

            int rx = px + 168, b4y = py + 193;
            int globalSlot = curSet * 7 + selSlot;
            // FIXED: cmd 3 = NangCapKhamNgoc(slot), cmd 2 = activeKhamNgoc(0 or 1)!
            if (GameCanvas.isPointerHoldIn(rx, b4y, 124, 27))
            {
                sendCmd(3, (sbyte)globalSlot);
                GameCanvas.isPointerJustRelease = false;
                return;
            }
            if (GameCanvas.isPointerHoldIn(rx + 130, b4y, 124, 27))
            {
                sendCmd(2, (sbyte)(activeFlag == 1 ? 0 : 1));
                GameCanvas.isPointerJustRelease = false;
                return;
            }
        }
    }

    public class ZeusPhongThiNghiemScr : mScreen
    {
        public class Mat { public int tempId, qty; }
        public class Recipe { public int id, rewardId; public string tabName, binhName, timeStr, info; public List<Mat> mats = new List<Mat>(); }
        public class CraftSlot { public int idBinh; public long remainMs; public string status; }

        private int chosen;
        private static long received;
        private static long Clock(){return (long)(System.Diagnostics.Stopwatch.GetTimestamp()*(1000.0/System.Diagnostics.Stopwatch.Frequency));}
        private static long Left(CraftSlot slot){return System.Math.Max(0L,slot.remainMs-System.Math.Max(0L,Clock()-received));}
        private static ZeusPhongThiNghiemScr _instance;
        public static List<Recipe> recipes = new List<Recipe>();
        public static List<CraftSlot> slots = new List<CraftSlot>();
        private int selIdx = 0;

        public static ZeusPhongThiNghiemScr gI() { if (_instance == null) _instance = new ZeusPhongThiNghiemScr(); return _instance; }
        public static void sendSimple(sbyte act)
        {
            Message m = null;
            try { m = new Message((sbyte)110); m.writer().writeByte(act); Session_ME.gI().sendMessage(m); }
            catch (Exception) { }
            finally { if (m != null) m.cleanup(); }
        }
        public static void sendTwoInt(sbyte act, int a, int b)
        {
            Message m = null;
            try { m = new Message((sbyte)110); m.writer().writeByte(act); m.writer().writeInt(a); m.writer().writeInt(b); Session_ME.gI().sendMessage(m); }
            catch (Exception) { }
            finally { if (m != null) m.cleanup(); }
        }
        public static void open() { ZeusUI.Load(); sendSimple(0); sendSimple(1); gI().switchToMe(); }

        public static void onMessage(Message msg)
        {
            try
            {
                sbyte sub = msg.reader().readByte();
                if (sub == 0)
                {
                    msg.reader().readByte();
                    msg.reader().readByte();
                    int sz = msg.reader().readUnsignedByte();
                    List<Recipe> list = new List<Recipe>();
                    for (int i = 0; i < sz; i++)
                    {
                        Recipe r = new Recipe();
                        r.id = msg.reader().readInt();
                        r.tabName = msg.reader().readUTF();
                        r.binhName = msg.reader().readUTF();
                        r.timeStr = msg.reader().readUTF();
                        r.rewardId = msg.reader().readInt();
                        r.info = msg.reader().readUTF();
                        msg.reader().readByte();
                        int msz = msg.reader().readUnsignedByte();
                        for (int k = 0; k < msz; k++)
                        {
                            Mat mt = new Mat();
                            mt.tempId = msg.reader().readInt();
                            mt.qty = msg.reader().readInt();
                            r.mats.Add(mt);
                        }
                        list.Add(r);
                    }
                    recipes = list;
                }
                else if (sub == 1)
                {
                    int sz = msg.reader().readUnsignedByte();
                    List<CraftSlot> sl = new List<CraftSlot>();
                    for (int i = 0; i < sz; i++)
                    {
                        CraftSlot cs2 = new CraftSlot();
                        cs2.idBinh = msg.reader().readInt();
                        cs2.remainMs = msg.reader().readLong();
                        cs2.status = msg.reader().readUTF();
                        sl.Add(cs2);
                    }
                    received=Clock();slots = sl; if(gI().chosen>=sl.Count)gI().chosen=0;
                }
            }
            catch (Exception) { }
        }

        private static int CountBag(int tempId)
        {
            int total = 0;
            try
            {
                Item[] bag = Char.myCharz().arrItemBag;
                if (bag != null)
                {
                    for (int i = 0; i < bag.Length; i++)
                        if (bag[i] != null && bag[i].template != null && bag[i].template.id == tempId) total = (int)System.Math.Min(int.MaxValue, (long)total + bag[i].quantity);
                }
            }
            catch (Exception) { }
            return total;
        }

        public override void update() { GameScr.gI().update(); }

        public override void paint(mGraphics g)
        {
            GameScr.gI().paint(g);
            int pw = 440, ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;

            if (ZeusUI.bgDragonPtn != null)
                g.drawImage(ZeusUI.bgDragonPtn, px, py);
            else
                ZeusUI.DrawDragonFrame(g, true, px, py, "PHÒNG THÍ NGHIỆM", "NRONATS");

            mFont.tahoma_7b_dark.drawString(g, "PHÒNG THÍ NGHIỆM  •  NRONATS", px + 54, py + 17, mFont.LEFT);

            // Left upper 4 recipe buttons above the Yin-Yang alchemy flask (x = px + 18, w = 114, y = py + 48)
            int lx = px + 18, ly = py + 48, lw = 114;
            int rx = px + 146, ry = py + 48, rw = 276;

            if (recipes.Count == 0)
            {
                ZeusUI.DrawParchmentBox(g, rx, ry, rw, 174);
                mFont.tahoma_7b_dark.drawString(g, "Chưa có công thức thí nghiệm.", rx + rw / 2, ry + 78, mFont.CENTER);
                return;
            }
            if (selIdx >= recipes.Count) selIdx = 0;

            for (int i = 0; i < recipes.Count && i < 4; i++)
            {
                int iy = ly + i * 26;
                string nm = recipes[i].binhName ?? ("Bình #" + recipes[i].id);
                if (nm.Length > 16) nm = nm.Substring(0, 15) + "..";
                ZeusUI.DrawDragonBtn(g, lx, iy, lw, 22, i == selIdx ? 1 : 0, nm);
            }

            // Right Top Parchment Recipe Header Card (y = py + 48, h = 54)
            Recipe cur = recipes[selIdx];
            ZeusUI.DrawParchmentBox(g, rx, ry, rw, 54);
            short rIco = ZeusUI.ItemIcon(cur.rewardId);
            if (rIco > 0) SmallImage.drawSmallImage(g, rIco, rx + 22, ry + 27, 0, mGraphics.VCENTER | mGraphics.HCENTER);
            mFont.tahoma_7b_dark.drawString(g, cur.binhName ?? "", rx + 44, ry + 10, mFont.LEFT);
            string tm = !string.IsNullOrEmpty(cur.timeStr) ? cur.timeStr : "10 phút";
            ZeusUI.DrawDragonBtn(g, rx + rw - 88, ry + 7, 82, 16, 0, tm);
            mFont.tahoma_7b_dark.drawString(g, "Thành phẩm:", rx + 44, ry + 32, mFont.LEFT);
            string rewName = ZeusUI.ItemName(cur.rewardId);
            if (rewName.Length > 22) rewName = rewName.Substring(0, 21) + "..";
            ZeusUI.DrawDragonBtn(g, rx + 114, ry + 29, rw - 120, 17, 1, rewName);

            // Middle Ribbon: NGUYÊN LIỆU YÊU CẦU
            mFont.tahoma_7b_dark.drawString(g, cur.info ?? "", rx + rw/2, ry + 60, mFont.CENTER);

            // 3 Side-by-Side Parchment Material Cards (y = ry + 80, h = 64)
            int mCnt = System.Math.Min(3, cur.mats.Count);
            int cardW = 88, cardH = 64, gap = 6;
            int totalW = mCnt * cardW + System.Math.Max(0, mCnt - 1) * gap;
            int mx0 = rx + (rw - totalW) / 2;
            for (int i = 0; i < mCnt; i++)
            {
                int mx = mx0 + i * (cardW + gap);
                int my = ry + 80;
                ZeusUI.DrawParchmentBox(g, mx, my, cardW, cardH);
                int tid = cur.mats[i].tempId;
                int need = cur.mats[i].qty;
                int have = CountBag(tid);
                short mIco = ZeusUI.ItemIcon(tid);
                if (mIco > 0) SmallImage.drawSmallImage(g, mIco, mx + cardW / 2, my + 18, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                string mName = ZeusUI.ItemName(tid);
                if (mName.Length > 14) mName = mName.Substring(0, 13) + "..";
                mFont.tahoma_7b_dark.drawString(g, mName, mx + cardW / 2, my + 32, mFont.CENTER);
                ZeusUI.DrawDragonBtn(g, mx + 8, my + 45, cardW - 16, 14, have >= need ? 2 : 0, "x" + need + " (" + have + ")");
            }

            ZeusUI.DrawDragonBtn(g,lx,ly+104,26,22,0,"<");
            ZeusUI.DrawDragonBtn(g,lx+88,ly+104,26,22,0,">");
            ZeusUI.DrawDragonBtn(g,lx+27,ly+104,60,22,1,slots.Count==0?"...":(chosen+1)+"/"+slots.Count);
            ZeusUI.DrawDragonBtn(g,lx,ly+153,lw,23,0,"Mở thêm lọ");
            if(chosen<slots.Count){
                CraftSlot flask=slots[chosen];
                long seconds=(Left(flask)+999)/1000;
                string label="Lọ trống";
                if(flask.idBinh>=0){
                    label=flask.idBinh<recipes.Count?recipes[flask.idBinh].tabName:"Lọ";
                    label+=seconds==0?" • Xong":" "+(seconds/60)+":"+(seconds%60).ToString("00");
                }
                ZeusUI.DrawDragonBtn(g,lx,ly+128,lw,22,0,label);
                if(flask.idBinh<0)ZeusUI.DrawDragonBtn(g,rx+4,ry+150,268,26,1,"Điều chế vào lọ "+(chosen+1));
                else if(seconds==0)ZeusUI.DrawDragonBtn(g,rx+4,ry+150,268,26,2,"Nhận thành phẩm lọ "+(chosen+1));
                else{
                    ZeusUI.DrawDragonBtn(g,rx+4,ry+150,130,26,1,"Tăng tốc");
                    ZeusUI.DrawDragonBtn(g,rx+142,ry+150,130,26,0,"Hủy và hoàn đồ");
                }
            }
            if (GameScr.info1 != null) GameScr.info1.paint(g);
        }

        public override void updateKey()
        {
            if (ChatPopup.serverChatPopUp != null) { ChatPopup.serverChatPopUp.updateKey(); if (GameCanvas.isPointerJustRelease) { if (ChatPopup.serverChatPopUp.cmdNextLine != null) ChatPopup.serverChatPopUp.cmdNextLine.performAction(); else ChatPopup.serverChatPopUp = null; GameCanvas.isPointerJustRelease = false; } return; }
            if (ChatPopup.currChatPopup != null) { ChatPopup.currChatPopup.updateKey(); if (GameCanvas.isPointerJustRelease) { if (ChatPopup.currChatPopup.cmdNextLine != null) ChatPopup.currChatPopup.cmdNextLine.performAction(); else ChatPopup.currChatPopup = null; GameCanvas.isPointerJustRelease = false; } return; }
            if (!GameCanvas.isPointerJustRelease || System.Math.Abs(GameCanvas.px - GameCanvas.pxFirst) > 12 || System.Math.Abs(GameCanvas.py - GameCanvas.pyFirst) > 12) return;
            int pw = 440, ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;
            if (GameCanvas.isPointerHoldIn(px + 382, py + 6, 48, 48)) { GameCanvas.isPointerJustRelease = false; GameScr.gI().switchToMe(); return; }

            int lx = px + 18, ly = py + 48, lw = 114;
            for (int i = 0; i < recipes.Count && i < 4; i++)
            {
                if (GameCanvas.isPointerHoldIn(lx, ly + i * 26, lw, 22))
                {
                    selIdx = i;
                    GameCanvas.isPointerJustRelease = false;
                    return;
                }
            }

            int rx = px + 146, ry = py + 48;
            if (recipes.Count > 0)
            {
                if(GameCanvas.isPointerHoldIn(lx,ly+153,lw,23)){ GameCanvas.isPointerJustRelease=false;sendSimple(4);return; }
                if(slots.Count==0 || chosen>=slots.Count || selIdx>=recipes.Count)return;
                if(GameCanvas.isPointerHoldIn(lx,ly+104,lw,22)){
                    GameCanvas.isPointerJustRelease=false;
                    chosen=(chosen+slots.Count+(GameCanvas.px<lx+lw/2?-1:1))%slots.Count;
                    if(slots[chosen].idBinh>=0 && slots[chosen].idBinh<recipes.Count)selIdx=slots[chosen].idBinh;
                    return;
                }
                if(GameCanvas.isPointerHoldIn(rx+4,ry+150,268,26)){
                    GameCanvas.isPointerJustRelease=false;
                    CraftSlot flask=slots[chosen];
                    if(flask.idBinh<0)sendTwoInt(2,chosen,recipes[selIdx].id);
                    else if(Left(flask)==0)sendTwoInt(3,flask.idBinh,chosen);
                    else if(GameCanvas.px<rx+134)sendTwoInt(5,flask.idBinh,chosen);
                    else if(GameCanvas.px>=rx+142)sendTwoInt(6,flask.idBinh,chosen);
                    return;
                }
            }
        }
    }

    // ==================== 6. THÔNG TIN BOSS (120) - 3 CỘT NGỌC RỒNG ====================
    public class ZeusBossInfoScr : mScreen
    {
        public class BossRow
        {
            public int serverIdx;
            public string name;
            public short head;
            public bool alive;
            public short mapId;
            public string mapInfo;
            public string hpInfo;
            public int points;
            public short[] drops;
        }

        private static ZeusBossInfoScr _instance;
        public static List<BossRow> allBosses = new List<BossRow>();
        public static int myBossPoints = 0;
        private int filterMode = 0; // 0 = Tất cả, 1 = Còn sống, 2 = Đã chết
        private int curPage = 0;
        private BossRow dropPopupBoss = null;
        private int dropScrollY = 0, dropMaxScroll = 0, dropLastDragY = 0;
        private bool dropDragging = false;

        public static ZeusBossInfoScr gI() { if (_instance == null) _instance = new ZeusBossInfoScr(); return _instance; }

        public static void sendLoad()
        {
            Message m = null;
            try { m = new Message((sbyte)120); m.writer().writeByte(0); Session_ME.gI().sendMessage(m); }
            catch (Exception) { }
            finally { if (m != null) m.cleanup(); }
        }

        public static void open()
        {
            ZeusUI.Load();
            gI().curPage = 0;
            gI().dropPopupBoss = null;
            gI().dropScrollY = 0;
            sendLoad();
            gI().switchToMe();
        }

        public static void onMessage(Message msg)
        {
            try
            {
                sbyte sub = msg.reader().readByte();
                if (sub == 0)
                {
                    myBossPoints = msg.reader().readInt();
                    int cnt = msg.reader().readUnsignedByte();
                    List<BossRow> list = new List<BossRow>();
                    for (int i = 0; i < cnt; i++)
                    {
                        BossRow br = new BossRow();
                        br.serverIdx = i;
                        br.name = msg.reader().readUTF();
                        br.head = msg.reader().readShort();
                        br.alive = msg.reader().readBoolean();
                        br.mapId = msg.reader().readShort();
                        br.mapInfo = msg.reader().readUTF();
                        br.hpInfo = msg.reader().readUTF();
                        br.points = msg.reader().readInt();
                        int dCnt = msg.reader().readUnsignedByte();
                        br.drops = new short[dCnt];
                        for (int k = 0; k < dCnt; k++) br.drops[k] = msg.reader().readShort();
                        list.Add(br);
                    }
                    allBosses = list;
                }
            }
            catch (Exception) { }
        }

        private List<BossRow> GetFiltered()
        {
            if (filterMode == 0) return allBosses;
            List<BossRow> res = new List<BossRow>();
            for (int i = 0; i < allBosses.Count; i++)
            {
                if (filterMode == 1 && allBosses[i].alive) res.Add(allBosses[i]);
                else if (filterMode == 2 && !allBosses[i].alive) res.Add(allBosses[i]);
            }
            return res;
        }

        private static void DrawBossHead(mGraphics g, short headId, int cx, int cy)
        {
            try
            {
                if (headId >= 0 && GameScr.parts != null && headId < GameScr.parts.Length)
                {
                    Part p = GameScr.parts[headId];
                    if (p != null && p.pi != null && p.pi.Length > 0 && p.pi[0].id > 0)
                    {
                        SmallImage.drawSmallImage(g, p.pi[0].id, cx, cy, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                        return;
                    }
                }
            }
            catch (Exception) { }
            g.setColor(0xBD2816); g.fillRect(cx - 7, cy - 7, 14, 14);
            mFont.tahoma_7b_yellow.drawString(g, "B", cx, cy - 5, mFont.CENTER);
        }

        public override void update()
        {
            GameScr.gI().update();
            if (dropPopupBoss == null) { dropDragging = false; return; }
            float wheel = UnityEngine.Input.mouseScrollDelta.y;
            if (System.Math.Abs(wheel) > 0.01f && dropMaxScroll > 0)
            {
                dropScrollY = System.Math.Max(0, System.Math.Min(dropMaxScroll, dropScrollY + (wheel > 0f ? -32 : 32)));
            }
            if (GameCanvas.isPointerDown && dropMaxScroll > 0)
            {
                if (!dropDragging) { dropDragging = true; dropLastDragY = GameCanvas.py; }
                else
                {
                    int dy = GameCanvas.py - dropLastDragY;
                    if (dy != 0)
                    {
                        dropScrollY = System.Math.Max(0, System.Math.Min(dropMaxScroll, dropScrollY - dy));
                        dropLastDragY = GameCanvas.py;
                    }
                }
            }
            else dropDragging = false;
        }

        public override void paint(mGraphics g)
        {
            GameScr.gI().paint(g);
            int pw = 440, ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;
            ZeusUI.DrawDragonFrame(g, false, px, py, "THÔNG TIN BOSS", "NRONATS • Điểm Boss của bạn: " + myBossPoints);

            // Top Filter Tabs + Refresh
            int rx = px + 46, rw = 348;
            ZeusUI.DrawDragonBtn(g, rx, py + 47, 78, 17, filterMode == 0 ? 1 : 0, "TẤT CẢ(" + allBosses.Count + ")");
            ZeusUI.DrawDragonBtn(g, rx + 82, py + 47, 76, 17, filterMode == 1 ? 2 : 0, "CÒN SỐNG");
            ZeusUI.DrawDragonBtn(g, rx + 162, py + 47, 72, 17, filterMode == 2 ? 3 : 0, "ĐÃ CHẾT");
            ZeusUI.DrawDragonBtn(g, rx + rw - 74, py + 47, 74, 17, 4, "LÀM MỚI");

            // 3-Column Table Header (Wider Drop Column + Map-Only Location Column)
            int hy = py + 68;
            g.setColor(0x223B3F); g.fillRect(rx, hy, rw, 14);
            g.setColor(0xC99945); g.drawRect(rx, hy, rw - 1, 13);
            mFont.tahoma_7b_yellow.drawString(g, "BOSS & HP", rx + 56, hy + 2, mFont.CENTER);
            mFont.tahoma_7b_yellow.drawString(g, "VỊ TRÍ", rx + 149, hy + 2, mFont.CENTER);
            mFont.tahoma_7b_yellow.drawString(g, "ĐỒ RƠI & ĐIỂM", rx + 268, hy + 2, mFont.CENTER);

            List<BossRow> list = GetFiltered();
            int perPage = 4;
            int totalPages = System.Math.Max(1, (list.Count + perPage - 1) / perPage);
            if (curPage >= totalPages) curPage = totalPages - 1;
            if (curPage < 0) curPage = 0;
            int start = curPage * perPage;

            if (list.Count == 0)
            {
                ZeusUI.DrawParchmentBox(g, rx, hy + 18, rw, 110);
                mFont.tahoma_7b_dark.drawString(g, "Không có Boss nào trong mục này.", rx + rw / 2, hy + 66, mFont.CENTER);
            }
            else
            {
                for (int i = 0; i < perPage && start + i < list.Count; i++)
                {
                    BossRow b = list[start + i];
                    int rowY = hy + 16 + i * 29;
                    ZeusUI.DrawParchmentBox(g, rx, rowY, rw, 27);

                    // Col 1: Boss Icon + Name + HP/Status (x: rx..rx+112)
                    DrawBossHead(g, b.head, rx + 13, rowY + 13);
                    string bn = b.name ?? "Boss";
                    if (bn.Length > 15) bn = bn.Substring(0, 14) + "..";
                    mFont.tahoma_7b_dark.drawString(g, bn, rx + 26, rowY + 2, mFont.LEFT);
                    string hpLine = !string.IsNullOrEmpty(b.hpInfo) ? b.hpInfo : (b.alive ? "Còn sống" : "Đã chết");
                    if (hpLine.Length > 18) hpLine = hpLine.Substring(0, 17) + "..";
                    (b.alive ? mFont.tahoma_7b_green2 : mFont.tahoma_7b_red).drawString(g, hpLine, rx + 26, rowY + 14, mFont.LEFT);

                    // Divider 1
                    g.setColor(0xC99945); g.fillRect(rx + 112, rowY + 3, 1, 21);

                    // Col 2: Map Name only (empty if dead; 2 lines if long, no truncation)
                    if (b.alive && !string.IsNullOrEmpty(b.mapInfo))
                    {
                        string mp = b.mapInfo.Trim();
                        if (mp.Length <= 13)
                        {
                            mFont.tahoma_7b_green2.drawString(g, mp, rx + 149, rowY + 8, mFont.CENTER);
                        }
                        else
                        {
                            int mid = mp.Length / 2;
                            int sp = mp.LastIndexOf(' ', System.Math.Min(mp.Length - 1, mid + 3));
                            if (sp <= 2) sp = mp.IndexOf(' ', mid);
                            string l1 = (sp > 2 && sp < mp.Length - 1) ? mp.Substring(0, sp).Trim() : mp.Substring(0, mid);
                            string l2 = (sp > 2 && sp < mp.Length - 1) ? mp.Substring(sp + 1).Trim() : mp.Substring(mid);
                            mFont.tahoma_7b_green2.drawString(g, l1, rx + 149, rowY + 2, mFont.CENTER);
                            mFont.tahoma_7b_green2.drawString(g, l2, rx + 149, rowY + 14, mFont.CENTER);
                        }
                    }

                    // Divider 2
                    g.setColor(0xC99945); g.fillRect(rx + 186, rowY + 3, 1, 21);

                    // Col 3: Drop Item Icons (up to 5 items) + Fast Travel "ĐẾN" button (or +pts)
                    if (b.drops != null)
                    {
                        int maxInline = (b.drops.Length > 5) ? 4 : b.drops.Length;
                        for (int k = 0; k < maxInline; k++)
                        {
                            short dIco = ZeusUI.ItemIcon(b.drops[k]);
                            int ix = rx + 198 + k * 19;
                            if (dIco > 0)
                                SmallImage.drawSmallImage(g, dIco, ix, rowY + 13, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                        }
                        if (b.drops.Length > 5)
                        {
                            int more = b.drops.Length - 4;
                            g.setColor(0x1E3A5F); g.fillRect(rx + 270, rowY + 6, 20, 14);
                            g.setColor(0xFACC15); g.drawRect(rx + 270, rowY + 6, 19, 13);
                            mFont.tahoma_7b_yellow.drawString(g, "+" + more, rx + 280, rowY + 8, mFont.CENTER);
                        }
                    }
                    if (b.alive && b.mapId >= 0)
                    {
                        ZeusUI.DrawDragonBtn(g, rx + rw - 56, rowY + 5, 26, 16, 2, "ĐẾN");
                    }
                    ZeusUI.DrawDragonBtn(g, rx + rw - 28, rowY + 5, 25, 16, 1, "+" + b.points + "đ");
                }
            }

            // Bottom Pagination Bar
            int pyBot = py + 202;
            ZeusUI.DrawDragonBtn(g, rx, pyBot, 64, 20, 0, "< TRƯỚC");
            mFont.tahoma_7b_white.drawString(g, "Trang " + (curPage + 1) + " / " + totalPages, rx + rw / 2, pyBot + 5, mFont.CENTER);
            ZeusUI.DrawDragonBtn(g, rx + rw - 64, pyBot, 64, 20, 0, "SAU >");

            if (dropPopupBoss != null)
            {
                int ox = px + 42, oy = py + 36, ow = 356, oh = 186;
                ZeusUI.DrawParchmentBox(g, ox, oy, ow, oh);
                g.setColor(0x223B3F); g.fillRect(ox + 2, oy + 2, ow - 4, 20);
                int totalItems = (dropPopupBoss.drops != null) ? dropPopupBoss.drops.Length : 0;
                string pTitle = "ĐỒ RƠI: " + (dropPopupBoss.name ?? "Boss") + " (" + totalItems + " món)";
                if (pTitle.Length > 34) pTitle = pTitle.Substring(0, 33) + "..";
                mFont.tahoma_7b_yellow.drawString(g, pTitle, ox + 8, oy + 6, mFont.LEFT);
                ZeusUI.DrawDragonBtn(g, ox + ow - 48, oy + 3, 44, 18, 3, "ĐÓNG");

                int gx = ox + 6, gy = oy + 26, gw = ow - 12, gh = oh - 32;
                int rows = (totalItems + 1) / 2;
                int cellH = 24;
                dropMaxScroll = System.Math.Max(0, rows * cellH - gh + 4);
                if (dropScrollY > dropMaxScroll) dropScrollY = dropMaxScroll;
                g.setClip(gx, gy, gw, gh);
                for (int k = 0; k < totalItems; k++)
                {
                    int col = k % 2;
                    int row = k / 2;
                    int cx = gx + col * (gw / 2);
                    int cy = gy + row * cellH - dropScrollY;
                    if (cy < gy - cellH || cy > gy + gh) continue;
                    short itemId = dropPopupBoss.drops[k];
                    g.setColor(0xE8D8B5); g.fillRect(cx + 2, cy + 1, gw / 2 - 4, cellH - 3);
                    g.setColor(0xC99945); g.drawRect(cx + 2, cy + 1, gw / 2 - 5, cellH - 4);
                    short ico = ZeusUI.ItemIcon(itemId);
                    if (ico > 0) SmallImage.drawSmallImage(g, ico, cx + 14, cy + 11, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                    string iname = "#" + itemId;
                    try { ItemTemplate it = ItemTemplates.get(itemId); if (it != null && !string.IsNullOrEmpty(it.name)) iname = it.name; } catch { }
                    if (iname.Length > 21) iname = iname.Substring(0, 20) + "..";
                    mFont.tahoma_7b_dark.drawString(g, iname, cx + 26, cy + 6, mFont.LEFT);
                }
                g.setClip(0, 0, GameCanvas.w, GameCanvas.h);
            }

            if (GameScr.info1 != null) GameScr.info1.paint(g);
        }

        public override void updateKey()
        {
            if (ChatPopup.serverChatPopUp != null) { ChatPopup.serverChatPopUp.updateKey(); if (GameCanvas.isPointerJustRelease) { if (ChatPopup.serverChatPopUp.cmdNextLine != null) ChatPopup.serverChatPopUp.cmdNextLine.performAction(); else ChatPopup.serverChatPopUp = null; GameCanvas.isPointerJustRelease = false; } return; }
            if (ChatPopup.currChatPopup != null) { ChatPopup.currChatPopup.updateKey(); if (GameCanvas.isPointerJustRelease) { if (ChatPopup.currChatPopup.cmdNextLine != null) ChatPopup.currChatPopup.cmdNextLine.performAction(); else ChatPopup.currChatPopup = null; GameCanvas.isPointerJustRelease = false; } return; }
            if (!GameCanvas.isPointerJustRelease || System.Math.Abs(GameCanvas.px - GameCanvas.pxFirst) > 12 || System.Math.Abs(GameCanvas.py - GameCanvas.pyFirst) > 12) return;
            int pw = 440, ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;

            if (dropPopupBoss != null)
            {
                int ox = px + 42, oy = py + 36, ow = 356, oh = 186;
                if (GameCanvas.isPointerHoldIn(ox + ow - 52, oy, 54, 26) || !GameCanvas.isPointerHoldIn(ox, oy, ow, oh))
                {
                    dropPopupBoss = null; dropScrollY = 0; GameCanvas.clearAllPointerEvent();
                }
                return;
            }
            if (GameCanvas.isPointerHoldIn(px + 378, py + 8, 50, 50)) { GameCanvas.isPointerJustRelease = false; GameScr.gI().switchToMe(); return; }

            int rx = px + 46, rw = 348;
            if (GameCanvas.isPointerHoldIn(rx, py + 47, 78, 17)) { filterMode = 0; curPage = 0; GameCanvas.isPointerJustRelease = false; return; }
            if (GameCanvas.isPointerHoldIn(rx + 82, py + 47, 76, 17)) { filterMode = 1; curPage = 0; GameCanvas.isPointerJustRelease = false; return; }
            if (GameCanvas.isPointerHoldIn(rx + 162, py + 47, 72, 17)) { filterMode = 2; curPage = 0; GameCanvas.isPointerJustRelease = false; return; }
            if (GameCanvas.isPointerHoldIn(rx + rw - 74, py + 47, 74, 17)) { sendLoad(); GameCanvas.isPointerJustRelease = false; return; }

            List<BossRow> list = GetFiltered();
            int totalPages = System.Math.Max(1, (list.Count + 3) / 4);
            int pyBot = py + 202;
            if (GameCanvas.isPointerHoldIn(rx, pyBot, 64, 20)) { if (curPage > 0) curPage--; GameCanvas.isPointerJustRelease = false; return; }
            if (GameCanvas.isPointerHoldIn(rx + rw - 64, pyBot, 64, 20)) { if (curPage < totalPages - 1) curPage++; GameCanvas.isPointerJustRelease = false; return; }

            // Click "ĐẾN" button on any alive Boss row -> Fast Travel via XmapController!
            int hy = py + 68;
            int startIdx = curPage * 4;
            for (int i = 0; i < 4 && startIdx + i < list.Count; i++)
            {
                BossRow b = list[startIdx + i];
                int rowY = hy + 16 + i * 29;
                if (b.alive && b.mapId >= 0 && GameCanvas.isPointerHoldIn(rx + rw - 58, rowY + 3, 30, 20))
                {
                    GameCanvas.isPointerJustRelease = false;
                    GameScr.gI().switchToMe();
                    Message mt = null;
                    try
                    {
                        mt = new Message((sbyte)120);
                        mt.writer().writeByte(1);
                        mt.writer().writeByte((sbyte)b.serverIdx);
                        Session_ME.gI().sendMessage(mt);
                    }
                    catch (Exception) { }
                    finally { if (mt != null) mt.cleanup(); }
                    return;
                }
                if (GameCanvas.isPointerHoldIn(rx, rowY, rw - 60, 27))
                {
                    dropPopupBoss = b;
                    dropScrollY = 0;
                    GameCanvas.clearAllPointerEvent();
                    return;
                }
            }
        }
    }

}

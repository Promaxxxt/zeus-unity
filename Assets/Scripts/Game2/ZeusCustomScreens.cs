using System;
using System.Collections.Generic;

namespace Game1
{
    public static class ZeusUI
    {
        public static Image bgBangTin, bgTaiXiu, bgRuong, bgKhamNgoc, bgPTN;
        public static Image btnGold, btnRed, btnBlue, btnGreen, btnPurple, btnClose, btnTab, btnTabSel, diceSlot;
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

        public static void DrawFlatBtn(mGraphics g, int x, int y, int w, int h, int bgHex, int borderHex, string label)
        {
            g.setColor(bgHex);
            g.fillRect(x, y, w, h);
            g.setColor(borderHex);
            g.drawRect(x, y, w, h);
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
        private int scrollY = 0;
        private int maxScrollY = 0;
        private bool dragging = false;
        private int lastDragY = 0;

        public static ZeusBangTinScr gI() { if (_instance == null) _instance = new ZeusBangTinScr(); return _instance; }
        public static void open() { ZeusUI.Load(); Service.gI().loadBangTin(); gI().scrollY = 0; gI().switchToMe(); }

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
            int rx = px + 154, ry = py + 46, rw = 250, rh = 178;

            if (GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(rx, ry, rw, rh))
            {
                if (!dragging) { dragging = true; lastDragY = GameCanvas.py; }
                else
                {
                    int dy = GameCanvas.py - lastDragY;
                    if (System.Math.Abs(dy) >= 1)
                    {
                        scrollY -= dy;
                        scrollY = System.Math.Max(0, System.Math.Min(maxScrollY, scrollY));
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
            ZeusUI.DrawPanelBg(g, ZeusUI.bgBangTin, px, py, pw, ph);

            mFont.tahoma_7b_yellow.drawString(g, "BẢNG TIN MÁY CHỦ", px + pw / 2, py + 20, mFont.CENTER);

            int lx = px + 36, ly = py + 46, lw = 112, lh = 178;
            int rx = px + 154, ry = py + 46, rw = 250, rh = 178;
            ZeusUI.DrawHudBox(g, lx, ly, lw, lh, 0xD4AF37);
            ZeusUI.DrawHudBox(g, rx, ry, rw, rh, 0xD4AF37);

            if (items.Count == 0)
            {
                mFont.tahoma_7b_white.drawString(g, "Chưa có bảng tin nào.", rx + rw / 2, ry + 75, mFont.CENTER);
                return;
            }
            if (sel >= items.Count) sel = 0;

            for (int i = 0; i < items.Count && i < 7; i++)
            {
                int iy = ly + 6 + i * 24;
                g.setColor(i == sel ? 0xD35400 : 0x16243B);
                g.fillRect(lx + 4, iy, lw - 8, 20);
                g.setColor(i == sel ? 0xF1C40F : 0x3B5275);
                g.drawRect(lx + 4, iy, lw - 8, 20);
                string t = items[i].title ?? ("Tin #" + (i + 1));
                if (t.Length > 15) t = t.Substring(0, 14) + "..";
                mFont.tahoma_7b_white.drawString(g, t, lx + lw / 2, iy + 5, mFont.CENTER);
            }

            Entry cur = items[sel];
            mFont.tahoma_7b_yellow.drawString(g, cur.title ?? "", rx + 8, ry + 6, mFont.LEFT);
            g.setColor(0x4A698A);
            g.fillRect(rx + 6, ry + 20, rw - 12, 1);

            // Scrollable clipped article body
            int viewY = ry + 25;
            int viewH = rh - 30;
            string[] lines = mFont.tahoma_7_white.splitFontArray(cur.info ?? "", rw - 24);
            int totalH = lines.Length * 14 + 8;
            maxScrollY = System.Math.Max(0, totalH - viewH);
            if (scrollY > maxScrollY) scrollY = maxScrollY;

            g.setClip(rx + 4, viewY, rw - 14, viewH);
            for (int i = 0; i < lines.Length; i++)
            {
                int dy = viewY + i * 14 - scrollY;
                if (dy > viewY - 16 && dy < viewY + viewH)
                    mFont.tahoma_7_white.drawString(g, lines[i], rx + 8, dy, mFont.LEFT);
            }
            g.setClip(0, 0, GameCanvas.w, GameCanvas.h);

            // Scrollbar indicator on right edge
            if (maxScrollY > 0)
            {
                g.setColor(0x16243B); g.fillRect(rx + rw - 8, viewY, 4, viewH);
                int thumbH = System.Math.Max(18, viewH * viewH / System.Math.Max(1, totalH));
                int thumbY = viewY + (int)((viewH - thumbH) * (float)scrollY / maxScrollY);
                g.setColor(0xF1C40F); g.fillRect(rx + rw - 8, thumbY, 4, thumbH);
            }
        }

        public override void updateKey()
        {
            if (ChatPopup.serverChatPopUp != null) { ChatPopup.serverChatPopUp.updateKey(); if (GameCanvas.isPointerJustRelease) { if (ChatPopup.serverChatPopUp.cmdNextLine != null) ChatPopup.serverChatPopUp.cmdNextLine.performAction(); else ChatPopup.serverChatPopUp = null; GameCanvas.isPointerJustRelease = false; } return; } if (ChatPopup.currChatPopup != null) { ChatPopup.currChatPopup.updateKey(); if (GameCanvas.isPointerJustRelease) { if (ChatPopup.currChatPopup.cmdNextLine != null) ChatPopup.currChatPopup.cmdNextLine.performAction(); else ChatPopup.currChatPopup = null; GameCanvas.isPointerJustRelease = false; } return; }
            if (!GameCanvas.isPointerJustRelease || System.Math.Abs(GameCanvas.px - GameCanvas.pxFirst) > 12 || System.Math.Abs(GameCanvas.py - GameCanvas.pyFirst) > 12) return;
            int pw = 440, ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;

            if (GameCanvas.isPointerHoldIn(px + pw - 34, py + 4, 32, 32))
            {
                GameCanvas.isPointerJustRelease = false;
                GameScr.gI().switchToMe();
                return;
            }
            int lx = px + 36, ly = py + 46, lw = 112;
            for (int i = 0; i < items.Count && i < 7; i++)
            {
                if (GameCanvas.isPointerHoldIn(lx + 4, ly + 6 + i * 24, lw - 8, 20))
                {
                    sel = i;
                    scrollY = 0;
                    GameCanvas.isPointerJustRelease = false;
                    return;
                }
            }
        }
    }

    // ==================== 2. TÀI XỈU (111) - 440x248 ====================
    public class ZeusTaiXiuScr : mScreen
    {
        private static ZeusTaiXiuScr _instance;
        public static long remainSec, goldTai, goldXiu, lastSyncMs;
        public static int soPhien, plTai, plXiu, xx1, xx2, xx3;
        public static bool showKQ, nanKG;
        public static List<int> history = new List<int>();
        public static string notice = "";

        public static ZeusTaiXiuScr gI() { if (_instance == null) _instance = new ZeusTaiXiuScr(); return _instance; }
        public static void sendAction(sbyte act)
        {
            Message m = null;
            try { m = new Message((sbyte)111); m.writer().writeByte(act); Session_ME.gI().sendMessage(m); }
            catch (Exception) { }
            finally { if (m != null) m.cleanup(); }
        }
        public static void open() { ZeusUI.Load(); sendAction(0); gI().switchToMe(); }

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
                    for (int i = 0; i < chatSize; i++) msg.reader().readUTF();
                }
                else if (sub == 4) notice = msg.reader().readUTF();
                else if (sub == 99)
                {
                    bool enabled = msg.reader().readByte() == 1;
                    BagVip.IconChucNang.hideTaiXiu = !enabled;
                    if (!enabled && GameCanvas.currentScreen == gI()) GameScr.gI().switchToMe();
                }
            }
            catch (Exception) { }
        }

        public override void update() { GameScr.gI().update(); }

        public override void paint(mGraphics g)
        {
            GameScr.gI().paint(g);
            int pw = 440, ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;
            ZeusUI.DrawPanelBg(g, ZeusUI.bgTaiXiu, px, py, pw, ph);

            long curSec = System.Math.Max(0, remainSec - (mSystem.currentTimeMillis() - lastSyncMs) / 1000);
            mFont.tahoma_7b_yellow.drawString(g, "TÀI XỈU • Phiên #" + soPhien + " • Còn " + curSec + "s", px + pw / 2, py + 44, mFont.CENTER);

            // Dice row centered
            int cx = px + pw / 2;
            int dy = py + 62;
            string[] ds = showKQ ? new string[] { "" + xx1, "" + xx2, "" + xx3 } : new string[] { "?", "?", "?" };
            for (int i = 0; i < 3; i++)
            {
                int dx = cx - 50 + i * 36;
                ZeusUI.DrawHudBox(g, dx, dy, 28, 28, 0xF1C40F);
                mFont.tahoma_7b_yellow.drawString(g, ds[i], dx + 14, dy + 9, mFont.CENTER);
            }
            if (showKQ)
            {
                int sum = xx1 + xx2 + xx3;
                mFont.tahoma_7b_yellow.drawString(g, sum >= 11 ? ("TÀI (" + sum + ")") : ("XỈU (" + sum + ")"), cx, dy + 32, mFont.CENTER);
            }

            // Left TÀI card & Right XỈU card
            int by = py + 106;
            ZeusUI.DrawHudBox(g, px + 44, by, 166, 76, 0xE74C3C);
            mFont.tahoma_7b_yellow.drawString(g, "TÀI (11 - 18)", px + 127, by + 6, mFont.CENTER);
            mFont.tahoma_7_white.drawString(g, "Người đặt: " + plTai, px + 127, by + 20, mFont.CENTER);
            mFont.tahoma_7b_white.drawString(g, NinjaUtil.getMoneys(goldTai), px + 127, by + 33, mFont.CENTER);
            ZeusUI.DrawBtn(g, ZeusUI.btnRed, px + 71, by + 48, 112, 24, "ĐẶT TÀI");

            ZeusUI.DrawHudBox(g, px + 230, by, 166, 76, 0x3498DB);
            mFont.tahoma_7b_yellow.drawString(g, "XỈU (3 - 10)", px + 313, by + 6, mFont.CENTER);
            mFont.tahoma_7_white.drawString(g, "Người đặt: " + plXiu, px + 313, by + 20, mFont.CENTER);
            mFont.tahoma_7b_white.drawString(g, NinjaUtil.getMoneys(goldXiu), px + 313, by + 33, mFont.CENTER);
            ZeusUI.DrawBtn(g, ZeusUI.btnGold, px + 257, by + 48, 112, 24, "ĐẶT XỈU");

            // History bar + bottom action buttons
            int hy = py + 188;
            int start = System.Math.Max(0, history.Count - 14);
            for (int i = start; i < history.Count; i++)
            {
                int idx = i - start;
                bool isTai = history[i] >= 11;
                g.setColor(isTai ? 0xC0392B : 0x2980B9);
                g.fillRect(px + 96 + idx * 18, hy, 15, 14);
                mFont.tahoma_7b_white.drawString(g, isTai ? "T" : "X", px + 103 + idx * 18, hy + 2, mFont.CENTER);
            }
            ZeusUI.DrawBtn(g, ZeusUI.btnBlue, px + 44, py + 206, 68, 18, "LÀM MỚI");
            ZeusUI.DrawBtn(g, ZeusUI.btnPurple, px + pw - 118, py + 206, 74, 18, "CHAT");
            if (!string.IsNullOrEmpty(notice))
                mFont.tahoma_7_white.drawString(g, notice, px + pw / 2, py + 210, mFont.CENTER);
        }

        public override void updateKey()
        {
            if (ChatPopup.serverChatPopUp != null) { ChatPopup.serverChatPopUp.updateKey(); if (GameCanvas.isPointerJustRelease) { if (ChatPopup.serverChatPopUp.cmdNextLine != null) ChatPopup.serverChatPopUp.cmdNextLine.performAction(); else ChatPopup.serverChatPopUp = null; GameCanvas.isPointerJustRelease = false; } return; } if (ChatPopup.currChatPopup != null) { ChatPopup.currChatPopup.updateKey(); if (GameCanvas.isPointerJustRelease) { if (ChatPopup.currChatPopup.cmdNextLine != null) ChatPopup.currChatPopup.cmdNextLine.performAction(); else ChatPopup.currChatPopup = null; GameCanvas.isPointerJustRelease = false; } return; }
            if (!GameCanvas.isPointerJustRelease || System.Math.Abs(GameCanvas.px - GameCanvas.pxFirst) > 12 || System.Math.Abs(GameCanvas.py - GameCanvas.pyFirst) > 12) return;
            int pw = 440, ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;
            if (GameCanvas.isPointerHoldIn(px + pw - 34, py + 4, 32, 32)) { GameCanvas.isPointerJustRelease = false; GameScr.gI().switchToMe(); return; }
            int by = py + 106;
            if (GameCanvas.isPointerHoldIn(px + 71, by + 48, 112, 26)) { GameCanvas.isPointerJustRelease = false; GameScr.gI().switchToMe(); sendAction(1); return; }
            if (GameCanvas.isPointerHoldIn(px + 257, by + 48, 112, 26)) { GameCanvas.isPointerJustRelease = false; GameScr.gI().switchToMe(); sendAction(2); return; }
            if (GameCanvas.isPointerHoldIn(px + 44, py + 206, 68, 20)) { GameCanvas.isPointerJustRelease = false; sendAction(0); return; }
            if (GameCanvas.isPointerHoldIn(px + pw - 118, py + 206, 74, 20)) { GameCanvas.isPointerJustRelease = false; GameScr.gI().switchToMe(); sendAction(3); return; }
        }
    }

    // ==================== 3. RƯƠNG SƯU TẦM (109) - LƯỚI ICON VẬT PHẨM THẬT ====================
    public class ZeusRuongSuuTamScr : mScreen
    {
        public class RuongCatalog { public int id; public byte type; public short tempId; public int optId; public int optParam; }
        public class RuongItem { public short tempId; public int qty; public string info; public string content; }

        private static ZeusRuongSuuTamScr _instance;
        public static List<RuongCatalog>[] catalogs = new List<RuongCatalog>[5] { new List<RuongCatalog>(), new List<RuongCatalog>(), new List<RuongCatalog>(), new List<RuongCatalog>(), new List<RuongCatalog>() };
        public static List<RuongItem>[] tabs = new List<RuongItem>[5] { new List<RuongItem>(), new List<RuongItem>(), new List<RuongItem>(), new List<RuongItem>(), new List<RuongItem>() };
        public static byte activeAll;
        public static int[] maxSlots = new int[5];
        private static readonly string[] tabNames = { "Cải Trang", "Phụ Kiện", "Pet", "Linh Thú", "Thú Cưỡi" };
        private int curTab = 0, selIdx = 0;
        private int viewMode = 0; // 0 = Trong Rương, 1 = Thư Viện (Danh Sách), 2 = Tổng Chỉ Số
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
                        RuongItem it = new RuongItem();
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

        private static string FormatCatOpt(int optId, int param)
        {
            try
            {
                string s = new ItemOption(optId, param).getOptionString();
                if (!string.IsNullOrEmpty(s)) return s;
            }
            catch (Exception) { }
            return "Option #" + optId + " +" + param;
        }

        private static List<RuongCatalog> GetSortedCatalog(int tabIdx)
        {
            List<RuongCatalog> src = catalogs[tabIdx];
            List<RuongCatalog> inBagList = new List<RuongCatalog>();
            List<RuongCatalog> inRuongList = new List<RuongCatalog>();
            List<RuongCatalog> unownedList = new List<RuongCatalog>();
            for (int i = 0; i < src.Count; i++)
            {
                RuongCatalog c = src[i];
                if (HasInBag(c.tempId)) inBagList.Add(c);
                else if (HasInRuong(tabIdx, c.tempId)) inRuongList.Add(c);
                else unownedList.Add(c);
            }
            List<RuongCatalog> res = new List<RuongCatalog>(src.Count);
            res.AddRange(inBagList);
            res.AddRange(inRuongList);
            res.AddRange(unownedList);
            return res;
        }

        private static List<string> BuildTotalStatLines()
        {
            Dictionary<int, int> sumOpts = new Dictionary<int, int>();
            List<int> order = new List<int>();
            for (int t = 0; t < 5; t++)
            {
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
                            if (!sumOpts.ContainsKey(oid))
                            {
                                sumOpts[oid] = 0;
                                order.Add(oid);
                            }
                            sumOpts[oid] += cat[i].optParam;
                            break;
                        }
                    }
                }
            }
            List<string> lines = new List<string>();
            for (int i = 0; i < order.Count; i++)
            {
                int oid = order[i];
                lines.Add("• " + FormatCatOpt(oid, sumOpts[oid]));
            }
            return lines;
        }

        public override void update() { GameScr.gI().update(); }

        public override void paint(mGraphics g)
        {
            GameScr.gI().paint(g);
            int pw = 440, ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;
            ZeusUI.DrawPanelBg(g, ZeusUI.bgRuong, px, py, pw, ph);

            mFont.tahoma_7b_yellow.drawString(g, tabNames[curTab] + " — Đang dùng: " + tabs[curTab].Count + " / " + maxSlots[curTab] + " ô", px + pw / 2 + 24, py + 10, mFont.CENTER);

            // Top 3 sub-mode tabs (exact widths, zero overlap)
            int rx = px + 134, rw = 270;
            ZeusUI.DrawFlatBtn(g, rx, py + 26, 90, 17, viewMode == 0 ? 0xD35400 : 0x1A2B45, viewMode == 0 ? 0xF1C40F : 0x4A698A, "TRONG RƯƠNG(" + tabs[curTab].Count + ")");
            ZeusUI.DrawFlatBtn(g, rx + 93, py + 26, 88, 17, viewMode == 1 ? 0xD35400 : 0x1A2B45, viewMode == 1 ? 0xF1C40F : 0x4A698A, "THƯ VIỆN(" + catalogs[curTab].Count + ")");
            ZeusUI.DrawFlatBtn(g, rx + 184, py + 26, 86, 17, viewMode == 2 ? 0x27AE60 : 0x1A2B45, viewMode == 2 ? 0x2ECC71 : 0x4A698A, "TỔNG CHỈ SỐ");

            // Left Category Column
            int lx = px + 36, ly = py + 46;
            ZeusUI.DrawHudBox(g, lx, ly, 92, 178, 0xD4AF37);
            for (int i = 0; i < 5; i++)
            {
                int ty = ly + 8 + i * 26;
                g.setColor(i == curTab ? 0xD35400 : 0x16243B);
                g.fillRect(lx + 5, ty, 82, 22);
                g.setColor(i == curTab ? 0xF1C40F : 0x3B5275);
                g.drawRect(lx + 5, ty, 82, 22);
                mFont.tahoma_7b_white.drawString(g, tabNames[i], lx + 46, ty + 6, mFont.CENTER);
            }
            mFont.tahoma_7b_yellow.drawString(g, "Ô: " + tabs[curTab].Count + "/" + maxSlots[curTab], lx + 46, ly + 148, mFont.CENTER);

            int ry = py + 46;
            if (viewMode == 2)
            {
                ZeusUI.DrawHudBox(g, rx, ry, rw, 148, 0xD4AF37);
                mFont.tahoma_7b_yellow.drawString(g, "TỔNG CHỈ SỐ RƯƠNG SƯU TẦM (" + (activeAll == 1 ? "ĐANG BẬT" : "ĐANG TẮT") + ")", rx + rw / 2, ry + 6, mFont.CENTER);
                List<string> lines = BuildTotalStatLines();
                int perPage = 8;
                int totalPages = System.Math.Max(1, (lines.Count + perPage - 1) / perPage);
                if (statPage >= totalPages) statPage = totalPages - 1;
                if (statPage < 0) statPage = 0;
                if (lines.Count == 0)
                {
                    mFont.tahoma_7_white.drawString(g, "Chưa có vật phẩm nào trong rương để cộng chỉ số.", rx + rw / 2, ry + 56, mFont.CENTER);
                }
                else
                {
                    int start = statPage * perPage;
                    for (int i = 0; i < perPage && start + i < lines.Count; i++)
                    {
                        mFont.tahoma_7_white.drawString(g, lines[start + i], rx + 12, ry + 24 + i * 13, mFont.LEFT);
                    }
                }
                if (totalPages > 1)
                {
                    ZeusUI.DrawFlatBtn(g, rx + 8, ry + 128, 36, 15, 0x1A2B45, 0xD4AF37, "<");
                    mFont.tahoma_7_white.drawString(g, "Trang " + (statPage + 1) + "/" + totalPages, rx + rw / 2, ry + 130, mFont.CENTER);
                    ZeusUI.DrawFlatBtn(g, rx + rw - 44, ry + 128, 36, 15, 0x1A2B45, 0xD4AF37, ">");
                }

                int dy2 = py + 198;
                ZeusUI.DrawFlatBtn(g, rx + 4, dy2 + 4, 128, 20, 0xD35400, 0xF1C40F, "MỞ THÊM Ô");
                ZeusUI.DrawFlatBtn(g, rx + 138, dy2 + 4, 128, 20, activeAll == 1 ? 0x27AE60 : 0x7F8C8D, 0xF1C40F, activeAll == 1 ? "KÍCH HOẠT: BẬT" : "KÍCH HOẠT: TẮT");
                return;
            }

            ZeusUI.DrawHudBox(g, rx, ry, rw, 102, 0xD4AF37);
            List<RuongItem> curList = tabs[curTab];
            List<RuongCatalog> curCat = (viewMode == 1) ? GetSortedCatalog(curTab) : catalogs[curTab];
            int itemCount = (viewMode == 0) ? curList.Count : curCat.Count;
            int perGridPage = 10;
            int totalGridPages = System.Math.Max(1, (itemCount + perGridPage - 1) / perGridPage);
            if (curPage >= totalGridPages) curPage = totalGridPages - 1;
            if (curPage < 0) curPage = 0;
            int pageStart = curPage * perGridPage;
            int pageCount = System.Math.Min(perGridPage, System.Math.Max(0, itemCount - pageStart));
            if (selIdx >= pageCount) selIdx = System.Math.Max(0, pageCount - 1);

            int gx0 = rx + 12, gy0 = ry + 6;
            int cellW = 46, cellH = 32, stepX = 50, stepY = 36;
            for (int i = 0; i < perGridPage; i++)
            {
                int col = i % 5, row = i / 5;
                int bx = gx0 + col * stepX;
                int by = gy0 + row * stepY;
                g.setColor(0x131F36); g.fillRect(bx, by, cellW, cellH);

                if (i < pageCount)
                {
                    int realIdx = pageStart + i;
                    short tid = (viewMode == 0) ? curList[realIdx].tempId : curCat[realIdx].tempId;
                    bool inBag = (viewMode == 1) && HasInBag(tid);
                    bool inRuong = (viewMode == 1) && HasInRuong(curTab, tid);
                    bool owned = (viewMode == 0) || inBag || inRuong;

                    g.setColor(i == selIdx ? 0x00F0FF : (inRuong ? 0x2ECC71 : (inBag ? 0xF1C40F : 0x3B5275)));
                    g.drawRect(bx, by, cellW, cellH);

                    short ico = ZeusUI.ItemIcon(tid);
                    if (ico > 0)
                        SmallImage.drawSmallImage(g, ico, bx + cellW / 2, by + 13, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                    else
                    {
                        g.setColor(0xF39C12); g.fillRect(bx + cellW / 2 - 5, by + 8, 10, 10);
                    }

                    if (!owned)
                    {
                        g.setColor(0x000000, 0.62f);
                        g.fillRect(bx + 1, by + 1, cellW - 2, cellH - 2);
                    }

                    string tag = (viewMode == 0) ? ("x" + curList[realIdx].qty) : (inRuong ? "ĐÃ CÓ" : (inBag ? "TÚI" : ""));
                    if (!string.IsNullOrEmpty(tag))
                        mFont.tahoma_7_white.drawString(g, tag, bx + cellW - 2, by + 20, mFont.RIGHT);
                }
                else
                {
                    g.setColor(0x4A698A);
                    g.drawRect(bx, by, cellW, cellH);
                }
            }
            if (itemCount == 0)
                mFont.tahoma_7_white.drawString(g, viewMode == 0 ? ("Chưa có vật phẩm trong " + tabNames[curTab] + " (Mở THƯ VIỆN để bỏ vào)") : ("Chưa có mẫu nào trong " + tabNames[curTab]), rx + rw / 2, ry + 36, mFont.CENTER);

            ZeusUI.DrawFlatBtn(g, rx + 12, ry + 81, 44, 16, 0x1A2B45, 0xD4AF37, "< Trước");
            mFont.tahoma_7_white.drawString(g, "Trang " + (curPage + 1) + "/" + totalGridPages, rx + rw / 2, ry + 83, mFont.CENTER);
            ZeusUI.DrawFlatBtn(g, rx + rw - 56, ry + 81, 44, 16, 0x1A2B45, 0xD4AF37, "Sau >");

            int dy = py + 152;
            ZeusUI.DrawHudBox(g, rx, dy, rw, 72, 0xD4AF37);
            if (pageCount > 0)
            {
                int realIdx = pageStart + selIdx;
                if (viewMode == 0)
                {
                    RuongItem sel = curList[realIdx];
                    short sIco = ZeusUI.ItemIcon(sel.tempId);
                    if (sIco > 0) SmallImage.drawSmallImage(g, sIco, rx + 22, dy + 20, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                    mFont.tahoma_7b_yellow.drawString(g, ZeusUI.ItemName(sel.tempId) + " (x" + sel.qty + ")", rx + 42, dy + 6, mFont.LEFT);
                    string inf = !string.IsNullOrEmpty(sel.info) ? sel.info : (sel.content ?? "");
                    if (inf.Length > 38) inf = inf.Substring(0, 38) + "..";
                    mFont.tahoma_7_white.drawString(g, inf, rx + 42, dy + 20, mFont.LEFT);
                }
                else
                {
                    RuongCatalog cat = curCat[realIdx];
                    short sIco = ZeusUI.ItemIcon(cat.tempId);
                    if (sIco > 0) SmallImage.drawSmallImage(g, sIco, rx + 22, dy + 20, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                    string statusTag = HasInRuong(curTab, cat.tempId) ? " [Đã có]" : (HasInBag(cat.tempId) ? " [Có trong túi]" : " [Chưa có]");
                    mFont.tahoma_7b_yellow.drawString(g, ZeusUI.ItemName(cat.tempId) + statusTag, rx + 42, dy + 6, mFont.LEFT);
                    mFont.tahoma_7_white.drawString(g, "Kích hoạt: " + FormatCatOpt(cat.optId, cat.optParam), rx + 42, dy + 20, mFont.LEFT);
                }
            }
            else
            {
                mFont.tahoma_7_white.drawString(g, "Chọn vật phẩm để xem thông tin hoặc thao tác.", rx + rw / 2, dy + 14, mFont.CENTER);
            }

            ZeusUI.DrawFlatBtn(g, rx + 4, dy + 46, 58, 18, 0xD35400, 0xF1C40F, viewMode == 1 ? "BỎ VÀO" : "MANG");
            ZeusUI.DrawFlatBtn(g, rx + 66, dy + 46, 56, 18, 0x1F3A60, 0x4A698A, "LẤY RA");
            ZeusUI.DrawFlatBtn(g, rx + 126, dy + 46, 72, 18, 0xD35400, 0xF1C40F, "MỞ THÊM Ô");
            ZeusUI.DrawFlatBtn(g, rx + 202, dy + 46, 64, 18, activeAll == 1 ? 0x27AE60 : 0x7F8C8D, 0xF1C40F, activeAll == 1 ? "KÍCH:BẬT" : "KÍCH:TẮT");
        }

        public override void updateKey()
        {
            if (ChatPopup.serverChatPopUp != null) { ChatPopup.serverChatPopUp.updateKey(); if (GameCanvas.isPointerJustRelease) { if (ChatPopup.serverChatPopUp.cmdNextLine != null) ChatPopup.serverChatPopUp.cmdNextLine.performAction(); else ChatPopup.serverChatPopUp = null; GameCanvas.isPointerJustRelease = false; } return; }
            if (ChatPopup.currChatPopup != null) { ChatPopup.currChatPopup.updateKey(); if (GameCanvas.isPointerJustRelease) { if (ChatPopup.currChatPopup.cmdNextLine != null) ChatPopup.currChatPopup.cmdNextLine.performAction(); else ChatPopup.currChatPopup = null; GameCanvas.isPointerJustRelease = false; } return; }
            if (!GameCanvas.isPointerJustRelease || System.Math.Abs(GameCanvas.px - GameCanvas.pxFirst) > 12 || System.Math.Abs(GameCanvas.py - GameCanvas.pyFirst) > 12) return;
            int pw = 440, ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;
            if (GameCanvas.isPointerHoldIn(px + pw - 34, py + 4, 32, 32)) { GameCanvas.isPointerJustRelease = false; GameScr.gI().switchToMe(); return; }

            int rx = px + 134, rw = 270;
            if (GameCanvas.isPointerHoldIn(rx, py + 26, 90, 17)) { viewMode = 0; curPage = 0; selIdx = 0; GameCanvas.isPointerJustRelease = false; return; }
            if (GameCanvas.isPointerHoldIn(rx + 93, py + 26, 88, 17)) { viewMode = 1; curPage = 0; selIdx = 0; GameCanvas.isPointerJustRelease = false; return; }
            if (GameCanvas.isPointerHoldIn(rx + 184, py + 26, 86, 17)) { viewMode = 2; statPage = 0; GameCanvas.isPointerJustRelease = false; return; }

            int lx = px + 36, ly = py + 46;
            for (int i = 0; i < 5; i++)
            {
                if (GameCanvas.isPointerHoldIn(lx + 5, ly + 8 + i * 26, 82, 22))
                {
                    curTab = i; curPage = 0; selIdx = 0;
                    sendSimple((sbyte)(i + 1));
                    GameCanvas.isPointerJustRelease = false;
                    return;
                }
            }

            int ry = py + 46;
            if (viewMode == 2)
            {
                List<string> lines = BuildTotalStatLines();
                int totalPages = System.Math.Max(1, (lines.Count + 7) / 8);
                if (totalPages > 1)
                {
                    if (GameCanvas.isPointerHoldIn(rx + 8, ry + 128, 36, 15)) { statPage = System.Math.Max(0, statPage - 1); GameCanvas.isPointerJustRelease = false; return; }
                    if (GameCanvas.isPointerHoldIn(rx + rw - 44, ry + 128, 36, 15)) { statPage = System.Math.Min(totalPages - 1, statPage + 1); GameCanvas.isPointerJustRelease = false; return; }
                }
                int dy2 = py + 198;
                if (GameCanvas.isPointerHoldIn(rx + 4, dy2 + 4, 128, 20)) { sendOp(2, (sbyte)curTab, 0); GameCanvas.isPointerJustRelease = false; return; }
                if (GameCanvas.isPointerHoldIn(rx + 138, dy2 + 4, 128, 20)) { sendSimple(7); sendSimple(0); GameCanvas.isPointerJustRelease = false; return; }
                return;
            }

            List<RuongItem> curList = tabs[curTab];
            List<RuongCatalog> curCat = (viewMode == 1) ? GetSortedCatalog(curTab) : catalogs[curTab];
            int itemCount = (viewMode == 0) ? curList.Count : curCat.Count;
            int perGridPage = 10;
            int totalGridPages = System.Math.Max(1, (itemCount + perGridPage - 1) / perGridPage);
            if (curPage >= totalGridPages) curPage = totalGridPages - 1;
            int pageStart = curPage * perGridPage;
            int pageCount = System.Math.Min(perGridPage, System.Math.Max(0, itemCount - pageStart));

            if (GameCanvas.isPointerHoldIn(rx + 12, ry + 81, 44, 16)) { if (curPage > 0) { curPage--; selIdx = 0; } GameCanvas.isPointerJustRelease = false; return; }
            if (GameCanvas.isPointerHoldIn(rx + rw - 56, ry + 81, 44, 16)) { if (curPage < totalGridPages - 1) { curPage++; selIdx = 0; } GameCanvas.isPointerJustRelease = false; return; }

            int gx0 = rx + 12, gy0 = ry + 6;
            for (int i = 0; i < pageCount; i++)
            {
                int bx = gx0 + (i % 5) * 50, by = gy0 + (i / 5) * 36;
                if (GameCanvas.isPointerHoldIn(bx, by, 46, 32)) { selIdx = i; GameCanvas.isPointerJustRelease = false; return; }
            }

            int dy = py + 152;
            if (GameCanvas.isPointerHoldIn(rx + 4, dy + 46, 58, 18))
            {
                if (pageCount > 0 && selIdx < pageCount)
                {
                    int realIdx = pageStart + selIdx;
                    short tid = (viewMode == 0) ? curList[realIdx].tempId : curCat[realIdx].tempId;
                    sendOp(0, (sbyte)curTab, tid);
                }
                GameCanvas.isPointerJustRelease = false; return;
            }
            if (GameCanvas.isPointerHoldIn(rx + 66, dy + 46, 56, 18))
            {
                if (pageCount > 0 && selIdx < pageCount)
                {
                    int realIdx = pageStart + selIdx;
                    short tid = (viewMode == 0) ? curList[realIdx].tempId : curCat[realIdx].tempId;
                    sendOp(1, (sbyte)curTab, tid);
                }
                GameCanvas.isPointerJustRelease = false; return;
            }
            if (GameCanvas.isPointerHoldIn(rx + 126, dy + 46, 72, 18)) { sendOp(2, (sbyte)curTab, 0); GameCanvas.isPointerJustRelease = false; return; }
            if (GameCanvas.isPointerHoldIn(rx + 202, dy + 46, 64, 18)) { sendSimple(7); sendSimple(0); GameCanvas.isPointerJustRelease = false; return; }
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
        private int selSlot = 0; // 0..6 = Ngọc Rồng 1 sao .. 7 sao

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
                            total += bag[i].quantity;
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
                string s = io.getOptionString();
                if (!string.IsNullOrEmpty(s)) return s;
            }
            catch (Exception) { }
            return "Chỉ số #" + optId + " (+" + optParam + ")";
        }

        private static void DrawCard(mGraphics g, int x, int y, int w, int h, int fillHex, int borderHex, int borderW)
        {
            g.setColor(borderHex);
            g.fillRect(x, y, w, h);
            g.setColor(fillHex);
            g.fillRect(x + borderW, y + borderW, w - borderW * 2, h - borderW * 2);
        }

        private static void GetBallSlotRect(int px, int py, int idx, out int bx, out int by, out int bw, out int bh)
        {
            int lx = px + 18, ly = py + 44;
            bw = 68; bh = 40;
            if (idx < 6)
            {
                int col = idx % 2;
                int row = idx / 2;
                bx = lx + 6 + col * 72;
                by = ly + 6 + row * 45;
            }
            else
            {
                bx = lx + 42;
                by = ly + 6 + 3 * 45;
            }
        }

        public override void update() { GameScr.gI().update(); }

        public override void paint(mGraphics g)
        {
            GameScr.gI().paint(g);
            int pw = 440, ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;
            ZeusUI.DrawPanelBg(g, ZeusUI.bgKhamNgoc, px, py, pw, ph);

            mFont.tahoma_7b_yellow.drawString(g, "KHẢM NGỌC RỒNG (1 SAO → 7 SAO)", px + pw / 2, py + 15, mFont.CENTER);

            // Left column: Vong Quay warm crimson-gold grid of 7 Dragon Balls
            int lx = px + 18, ly = py + 44, lw = 152, lh = 190;
            DrawCard(g, lx, ly, lw, lh, 0x5A1810, 0xE67E22, 1);

            for (int i = 0; i < 7; i++)
            {
                int bx, by, bw, bh;
                GetBallSlotRect(px, py, i, out bx, out by, out bw, out bh);
                bool sel = (i == selSlot);
                DrawCard(g, bx, by, bw, bh, sel ? 0xA83214 : 0x7A2216, sel ? 0xFFD54F : 0xD86C1F, sel ? 2 : 1);

                short dbIcon = ZeusUI.ItemIcon(14 + i);
                if (dbIcon > 0)
                    SmallImage.drawSmallImage(g, dbIcon, bx + 18, by + 20, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                else
                {
                    g.setColor(0xF39C12); g.fillRect(bx + 12, by + 14, 12, 12);
                }

                int rawLv = (i < playerSlots.Count) ? playerSlots[i].levelNro : -1;
                int maxLv = (i < templates.Count) ? templates[i].levels.Count : 0;
                int dispLv = (rawLv < 0) ? 0 : (rawLv + 1);
                string lvTxt = (maxLv > 0 && dispLv >= maxLv) ? "MAX" : ("Lv." + dispLv);

                mFont.tahoma_7b_yellow.drawString(g, (i + 1) + "★", bx + 36, by + 6, mFont.LEFT);
                (dispLv > 0 ? mFont.tahoma_7b_white : mFont.tahoma_7_white).drawString(g, lvTxt, bx + 36, by + 21, mFont.LEFT);
            }

            // Right column: Detailed stats, material icon + live bag count, and 2 pill buttons
            int rx = px + 178, ry = py + 44, rw = 244, rh = 190;
            DrawCard(g, rx, ry, rw, rh, 0x5A1810, 0xE67E22, 1);

            int curRawLv = (selSlot < playerSlots.Count) ? playerSlots[selSlot].levelNro : -1;
            SlotTpl tpl = (selSlot < templates.Count) ? templates[selSlot] : null;
            int totalLv = (tpl != null) ? tpl.levels.Count : 0;
            int curDispLv = (curRawLv < 0) ? 0 : (curRawLv + 1);
            bool isMax = (totalLv > 0 && curDispLv >= totalLv);

            // Top Header Card
            DrawCard(g, rx + 8, ry + 8, rw - 16, 46, 0x7A2216, 0xF4B942, 1);
            short bigDbIcon = ZeusUI.ItemIcon(14 + selSlot);
            if (bigDbIcon > 0)
                SmallImage.drawSmallImage(g, bigDbIcon, rx + 30, ry + 31, 0, mGraphics.VCENTER | mGraphics.HCENTER);
            mFont.tahoma_7b_yellow.drawString(g, "Ngọc Rồng " + (selSlot + 1) + " Sao", rx + 52, ry + 12, mFont.LEFT);
            string lvHeader = isMax ? ("ĐÃ ĐẠT CẤP TỐI ĐA (" + curDispLv + "/" + totalLv + ")")
                : (curDispLv == 0 ? ("Chưa khảm (0/" + totalLv + ")") : ("Cấp hiện tại: " + curDispLv + " / " + totalLv));
            mFont.tahoma_7_white.drawString(g, lvHeader, rx + 52, ry + 26, mFont.LEFT);

            // Golden progress bar
            int barX = rx + 52, barY = ry + 41, barW = rw - 72, barH = 6;
            g.setColor(0x3B100A); g.fillRect(barX, barY, barW, barH);
            if (totalLv > 0 && curDispLv > 0)
            {
                int fillW = System.Math.Min(barW, barW * curDispLv / totalLv);
                g.setColor(isMax ? 0x2ECC71 : 0xFFD54F);
                g.fillRect(barX, barY, fillW, barH);
            }

            // Middle Stats & Material Card
            int mx = rx + 8, my = ry + 60, mw = rw - 16, mh = 90;
            DrawCard(g, mx, my, mw, mh, 0x7A2216, 0xD86C1F, 1);

            if (tpl != null && totalLv > 0)
            {
                string curStat = (curRawLv >= 0 && curRawLv < totalLv)
                    ? FormatOpt(tpl.levels[curRawLv].optId, tpl.levels[curRawLv].optParam)
                    : "Chưa kích hoạt chỉ số";
                mFont.tahoma_7_white.drawString(g, "Hiện tại:", mx + 8, my + 6, mFont.LEFT);
                mFont.tahoma_7b_white.drawString(g, curStat, mx + 56, my + 6, mFont.LEFT);

                int nextIdx = curRawLv + 1;
                if (nextIdx >= 0 && nextIdx < totalLv)
                {
                    LevelInfo nextLv = tpl.levels[nextIdx];
                    string nextStat = FormatOpt(nextLv.optId, nextLv.optParam);
                    mFont.tahoma_7_white.drawString(g, "Cấp kế:", mx + 8, my + 22, mFont.LEFT);
                    mFont.tahoma_7b_yellow.drawString(g, nextStat, mx + 56, my + 22, mFont.LEFT);

                    g.setColor(0xB85020);
                    g.fillRect(mx + 8, my + 39, mw - 16, 1);

                    mFont.tahoma_7b_yellow.drawString(g, "Nguyên liệu nâng cấp:", mx + 8, my + 44, mFont.LEFT);
                    short matIcon = ZeusUI.ItemIcon(nextLv.tempId);
                    if (matIcon > 0)
                        SmallImage.drawSmallImage(g, matIcon, mx + 22, my + 70, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                    int haveQty = CountBagItem(nextLv.tempId);
                    string matName = ZeusUI.ItemName(nextLv.tempId);
                    mFont.tahoma_7b_white.drawString(g, matName, mx + 40, my + 58, mFont.LEFT);
                    string qtyStr = "Đang có: " + haveQty + " / " + nextLv.maxVal + (haveQty >= nextLv.maxVal ? " (Đủ)" : " (Thiếu)");
                    (haveQty >= nextLv.maxVal ? mFont.tahoma_7b_yellow : mFont.tahoma_7_white).drawString(g, qtyStr, mx + 40, my + 72, mFont.LEFT);
                }
                else
                {
                    g.setColor(0xB85020);
                    g.fillRect(mx + 8, my + 39, mw - 16, 1);
                    mFont.tahoma_7b_yellow.drawString(g, "Viên Ngọc Rồng này đã đạt tối đa!", mx + mw / 2, my + 58, mFont.CENTER);
                }
            }
            else
            {
                mFont.tahoma_7_white.drawString(g, "Đang tải dữ liệu khảm ngọc...", mx + mw / 2, my + 38, mFont.CENTER);
            }

            // Bottom 2 Vong Quay-style Pill Buttons
            ZeusUI.DrawBtn(g, ZeusUI.btnGold, rx + 8, ry + 156, 110, 26, isMax ? "ĐÃ TỐI ĐA" : "NÂNG CẤP");
            ZeusUI.DrawBtn(g, activeFlag == 1 ? ZeusUI.btnGreen : ZeusUI.btnRed, rx + 126, ry + 156, 110, 26, activeFlag == 1 ? "KÍCH HOẠT: BẬT" : "KÍCH HOẠT: TẮT");
        }

        public override void updateKey()
        {
            if (ChatPopup.serverChatPopUp != null) { ChatPopup.serverChatPopUp.updateKey(); if (GameCanvas.isPointerJustRelease) { if (ChatPopup.serverChatPopUp.cmdNextLine != null) ChatPopup.serverChatPopUp.cmdNextLine.performAction(); else ChatPopup.serverChatPopUp = null; GameCanvas.isPointerJustRelease = false; } return; }
            if (ChatPopup.currChatPopup != null) { ChatPopup.currChatPopup.updateKey(); if (GameCanvas.isPointerJustRelease) { if (ChatPopup.currChatPopup.cmdNextLine != null) ChatPopup.currChatPopup.cmdNextLine.performAction(); else ChatPopup.currChatPopup = null; GameCanvas.isPointerJustRelease = false; } return; }
            if (!GameCanvas.isPointerJustRelease || System.Math.Abs(GameCanvas.px - GameCanvas.pxFirst) > 12 || System.Math.Abs(GameCanvas.py - GameCanvas.pyFirst) > 12) return;
            int pw = 440, ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;
            if (GameCanvas.isPointerHoldIn(px + pw - 34, py + 4, 32, 32)) { GameCanvas.isPointerJustRelease = false; GameScr.gI().switchToMe(); return; }

            // 7 Dragon Ball cards (left column)
            for (int i = 0; i < 7; i++)
            {
                int bx, by, bw, bh;
                GetBallSlotRect(px, py, i, out bx, out by, out bw, out bh);
                if (GameCanvas.isPointerHoldIn(bx, by, bw, bh))
                {
                    selSlot = i;
                    GameCanvas.isPointerJustRelease = false;
                    return;
                }
            }

            int rx = px + 178, ry = py + 44;
            if (GameCanvas.isPointerHoldIn(rx + 8, ry + 156, 110, 26))
            {
                GameCanvas.isPointerJustRelease = false;
                sendCmd(3, (sbyte)selSlot);
                sendCmd(1, 0);
                return;
            }
            if (GameCanvas.isPointerHoldIn(rx + 126, ry + 156, 110, 26))
            {
                GameCanvas.isPointerJustRelease = false;
                sendCmd(2, (sbyte)(activeFlag == 1 ? 0 : 1));
                sendCmd(1, 0);
                return;
            }
        }
    }

    // ==================== 5. PHÒNG THÍ NGHIỆM (110) - 440x248 ====================
    public class ZeusPhongThiNghiemScr : mScreen
    {
        public class Mat { public int tempId, qty; }
        public class Recipe { public int id, rewardId; public string tabName, binhName, timeStr, info; public List<Mat> mats = new List<Mat>(); }
        public class CraftSlot { public int idBinh; public long remainMs; public string status; }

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
                        CraftSlot cs = new CraftSlot();
                        cs.idBinh = msg.reader().readInt();
                        cs.remainMs = msg.reader().readLong();
                        cs.status = msg.reader().readUTF();
                        sl.Add(cs);
                    }
                    slots = sl;
                }
            }
            catch (Exception) { }
        }

        public override void update() { GameScr.gI().update(); }

        public override void paint(mGraphics g)
        {
            GameScr.gI().paint(g);
            int pw = 440, ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;
            ZeusUI.DrawPanelBg(g, ZeusUI.bgPTN, px, py, pw, ph);

            mFont.tahoma_7b_yellow.drawString(g, "PHÒNG THÍ NGHIỆM", px + pw / 2, py + 20, mFont.CENTER);

            int lx = px + 36, ly = py + 46, lw = 128, lh = 178;
            int rx = px + 170, ry = py + 46, rw = 234, rh = 178;
            ZeusUI.DrawHudBox(g, lx, ly, lw, lh, 0x2ECC71);
            ZeusUI.DrawHudBox(g, rx, ry, rw, rh, 0x2ECC71);

            if (recipes.Count == 0)
            {
                mFont.tahoma_7_white.drawString(g, "Chưa có công thức thí nghiệm.", rx + rw / 2, ry + 76, mFont.CENTER);
                return;
            }
            if (selIdx >= recipes.Count) selIdx = 0;
            for (int i = 0; i < recipes.Count && i < 7; i++)
            {
                int iy = ly + 6 + i * 24;
                g.setColor(i == selIdx ? 0x27AE60 : 0x16243B);
                g.fillRect(lx + 4, iy, lw - 8, 20);
                g.setColor(i == selIdx ? 0xA9DFBF : 0x3B5275);
                g.drawRect(lx + 4, iy, lw - 8, 20);
                string nm = recipes[i].binhName ?? ("Bình #" + recipes[i].id);
                if (nm.Length > 17) nm = nm.Substring(0, 16) + "..";
                mFont.tahoma_7b_white.drawString(g, nm, lx + lw / 2, iy + 5, mFont.CENTER);
            }

            Recipe cur = recipes[selIdx];
            short rIco = ZeusUI.ItemIcon(cur.rewardId);
            if (rIco > 0) SmallImage.drawSmallImage(g, rIco, rx + 24, ry + 24, 0, mGraphics.VCENTER | mGraphics.HCENTER);
            mFont.tahoma_7b_yellow.drawString(g, cur.binhName ?? "", rx + 44, ry + 10, mFont.LEFT);
            mFont.tahoma_7_white.drawString(g, "Thời gian: " + (cur.timeStr ?? "") + " | Quà: " + ZeusUI.ItemName(cur.rewardId), rx + 44, ry + 24, mFont.LEFT);

            int my = ry + 48;
            mFont.tahoma_7b_white.drawString(g, "Nguyên liệu yêu cầu:", rx + 10, my, mFont.LEFT);
            for (int i = 0; i < cur.mats.Count && i < 4; i++)
            {
                mFont.tahoma_7_white.drawString(g, "- " + ZeusUI.ItemName(cur.mats[i].tempId) + " x" + cur.mats[i].qty, rx + 14, my + 15 + i * 14, mFont.LEFT);
            }

            ZeusUI.DrawBtn(g, ZeusUI.btnGold, rx + 10, ry + 148, 102, 22, "ĐIỀU CHẾ");
            ZeusUI.DrawBtn(g, ZeusUI.btnGreen, rx + 122, ry + 148, 102, 22, "NHẬN THÀNH PHẨM");
        }

        public override void updateKey()
        {
            if (ChatPopup.serverChatPopUp != null) { ChatPopup.serverChatPopUp.updateKey(); if (GameCanvas.isPointerJustRelease) { if (ChatPopup.serverChatPopUp.cmdNextLine != null) ChatPopup.serverChatPopUp.cmdNextLine.performAction(); else ChatPopup.serverChatPopUp = null; GameCanvas.isPointerJustRelease = false; } return; } if (ChatPopup.currChatPopup != null) { ChatPopup.currChatPopup.updateKey(); if (GameCanvas.isPointerJustRelease) { if (ChatPopup.currChatPopup.cmdNextLine != null) ChatPopup.currChatPopup.cmdNextLine.performAction(); else ChatPopup.currChatPopup = null; GameCanvas.isPointerJustRelease = false; } return; }
            if (!GameCanvas.isPointerJustRelease || System.Math.Abs(GameCanvas.px - GameCanvas.pxFirst) > 12 || System.Math.Abs(GameCanvas.py - GameCanvas.pyFirst) > 12) return;
            int pw = 440, ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;
            if (GameCanvas.isPointerHoldIn(px + pw - 34, py + 4, 32, 32)) { GameCanvas.isPointerJustRelease = false; GameScr.gI().switchToMe(); return; }

            int lx = px + 36, ly = py + 46, lw = 128;
            for (int i = 0; i < recipes.Count && i < 7; i++)
            {
                if (GameCanvas.isPointerHoldIn(lx + 4, ly + 6 + i * 24, lw - 8, 20))
                {
                    selIdx = i;
                    GameCanvas.isPointerJustRelease = false;
                    return;
                }
            }

            int rx = px + 170, ry = py + 46;
            if (recipes.Count > 0)
            {
                if (GameCanvas.isPointerHoldIn(rx + 10, ry + 148, 102, 24)) { GameCanvas.isPointerJustRelease = false; sendTwoInt(2, recipes[selIdx].id, 1); return; }
                if (GameCanvas.isPointerHoldIn(rx + 122, ry + 148, 102, 24)) { GameCanvas.isPointerJustRelease = false; sendTwoInt(3, recipes[selIdx].id, 0); return; }
            }
        }
    }
}
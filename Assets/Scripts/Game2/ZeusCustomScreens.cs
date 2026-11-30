using System;
using System.Collections.Generic;

namespace Game2
{
    public static class ZeusUI
    {
        public static Image bgBangTin, bgTaiXiu, bgRuong, bgKhamNgoc, bgPTN, bgDragon2Col, bgDragon1Col, imgRadarEmpty;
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
            bgDragon2Col = GameCanvas.loadImage("/ZeusUI/zeus_dragon_2col.png");
            bgDragon1Col = GameCanvas.loadImage("/ZeusUI/zeus_dragon_1col.png");
            imgRadarEmpty = GameCanvas.loadImage("/ZeusUI/zeus_radar_empty.png");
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

        public static void DrawDragonBtn(mGraphics g, int x, int y, int w, int h, int style, string label)
        {
            // style: 0=Cream, 1=Crimson, 2=Emerald, 3=Slate
            int border = (style == 1) ? 0xF0B43A : ((style == 2) ? 0xD9B24C : ((style == 3) ? 0x607880 : 0xC99945));
            int fill = (style == 1) ? 0xBD2816 : ((style == 2) ? 0x1E825E : ((style == 3) ? 0x3A4C52 : 0xF5E4C2));
            int top = (style == 1) ? 0xE04128 : ((style == 2) ? 0x2FA87C : ((style == 3) ? 0x526970 : 0xFFF7E4));
            int bot = (style == 1) ? 0x8F1A0D : ((style == 2) ? 0x145E43 : ((style == 3) ? 0x263438 : 0xD8BE8E));
            g.setColor(0x1B140C); g.fillRect(x, y, w, h);
            g.setColor(border); g.fillRect(x + 1, y + 1, w - 2, h - 2);
            g.setColor(fill); g.fillRect(x + 2, y + 2, w - 4, h - 4);
            g.setColor(top); g.fillRect(x + 2, y + 2, w - 4, 2);
            g.setColor(bot); g.fillRect(x + 2, y + h - 4, w - 4, 2);
            mFont f = (style == 0) ? mFont.tahoma_7b_dark : mFont.tahoma_7b_white;
            f.drawString(g, label, x + w / 2, y + (h - 10) / 2, mFont.CENTER);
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
            ZeusUI.DrawDragonFrame(g, true, px, py, "BẢNG TIN MÁY CHỦ", "NROZEUS");

            int lx = px + 46, ly = py + 64, lw = 114;
            int rx = px + 172, ry = py + 64, rw = 222, rh = 156;

            if (items.Count == 0)
            {
                ZeusUI.DrawParchmentBox(g, rx, ry, rw, rh);
                mFont.tahoma_7b_dark.drawString(g, "Chưa có bảng tin nào.", rx + rw / 2, ry + 68, mFont.CENTER);
                return;
            }
            if (sel >= items.Count) sel = 0;

            for (int i = 0; i < items.Count && i < 7; i++)
            {
                int iy = ly + i * 22;
                string t = items[i].title ?? ("Tin #" + (i + 1));
                if (t.Length > 15) t = t.Substring(0, 14) + "..";
                ZeusUI.DrawDragonBtn(g, lx, iy, lw, 19, i == sel ? 1 : 0, t);
            }

            // Right Parchment Sheet
            ZeusUI.DrawParchmentBox(g, rx, ry, rw, rh);
            Entry cur = items[sel];
            ZeusUI.DrawDragonBtn(g, rx + 7, ry + 7, 30, 15, 1, "MỚI");
            string hdr = cur.title ?? "";
            if (hdr.Length > 26) hdr = hdr.Substring(0, 25) + "..";
            mFont.tahoma_7b_dark.drawString(g, hdr, rx + 42, ry + 10, mFont.LEFT);
            g.setColor(0x5A4326);
            g.fillRect(rx + 8, ry + 26, rw - 16, 1);

            int viewY = ry + 31;
            int viewH = rh - 37;
            string[] lines = mFont.tahoma_7.splitFontArray(cur.info ?? "", rw - 24);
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
            for (int i = 0; i < items.Count && i < 7; i++)
            {
                if (GameCanvas.isPointerHoldIn(lx, ly + i * 22, lw, 19))
                {
                    sel = i; scrollY = 0;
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
        private int viewMode = 1; // 0=Hành Trang, 1=Trong Rương (+Tổng Chỉ Số), 2=Thư Viện (Full SQL, mờ nếu chưa có)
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
            HashSet<short> seen = new HashSet<short>();
            try
            {
                Item[] bag = Char.myCharz().arrItemBag;
                if (bag != null)
                {
                    for (int i = 0; i < bag.Length; i++)
                    {
                        if (bag[i] == null || bag[i].template == null) continue;
                        short tid = bag[i].template.id;
                        if (seen.Contains(tid)) continue;
                        RuongCatalog match = FindCatalog(tabIdx, tid);
                        if (match != null)
                        {
                            seen.Add(tid);
                            res.Add(match);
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
                string s = new ItemOption(optId, param).getOptionString();
                if (!string.IsNullOrEmpty(s)) return s;
            }
            catch (Exception) { }
            return "Option #" + optId + " +" + param;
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
                            if (!sumOpts.ContainsKey(oid)) { sumOpts[oid] = 0; order.Add(oid); }
                            sumOpts[oid] += cat[i].optParam;
                            break;
                        }
                    }
                }
            }
            List<string> lines = new List<string>();
            for (int i = 0; i < order.Count; i++)
                lines.Add("+ " + FormatCatOpt(order[i], sumOpts[order[i]]));
            return lines;
        }

        public override void update() { GameScr.gI().update(); }

        public override void paint(mGraphics g)
        {
            GameScr.gI().paint(g);
            int pw = 440, ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;
            ZeusUI.DrawDragonFrame(g, false, px, py, "KHO NGOẠI TRANG", tabNames[curTab].ToUpper() + " • Đang dùng: " + tabs[curTab].Count + " / " + maxSlots[curTab] + " ô");

            List<RuongCatalog> bagList = GetBagMatches(curTab);
            List<RuongItem> ruongList = tabs[curTab];
            List<RuongCatalog> libList = catalogs[curTab];

            // Left Category Column (5 buttons + slot badge)
            int lx = px + 46, ly = py + 64, lw = 76;
            for (int i = 0; i < 5; i++)
            {
                ZeusUI.DrawDragonBtn(g, lx, ly + i * 22, lw, 19, i == curTab ? 1 : 0, tabNames[i]);
            }
            ZeusUI.DrawDragonBtn(g, lx, ly + 114, lw, 18, 0, "Ô: " + ruongList.Count + "/" + maxSlots[curTab]);

            // Top 3 Mode Tabs (HÀNH TRANG | TRONG RƯƠNG | THƯ VIỆN)
            int rx = px + 128, rw = 266;
            ZeusUI.DrawDragonBtn(g, rx, py + 47, 86, 17, viewMode == 0 ? 1 : 0, "HÀNH TRANG(" + bagList.Count + ")");
            ZeusUI.DrawDragonBtn(g, rx + 89, py + 47, 90, 17, viewMode == 1 ? 1 : 0, "TRONG RƯƠNG(" + ruongList.Count + ")");
            ZeusUI.DrawDragonBtn(g, rx + 182, py + 47, 84, 17, viewMode == 2 ? 1 : 0, "THƯ VIỆN(" + libList.Count + ")");

            // Middle-Left 5x2 Item Grid (w=180) + Middle-Right Preview Card (w=82)
            int itemCount = (viewMode == 0) ? bagList.Count : ((viewMode == 1) ? ruongList.Count : libList.Count);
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

                // Parchment card tile
                ZeusUI.DrawParchmentBox(g, bx, by, cellW, cellH);

                if (i < pageCount)
                {
                    int realIdx = pageStart + i;
                    short tid = (viewMode == 0) ? bagList[realIdx].tempId : ((viewMode == 1) ? ruongList[realIdx].tempId : libList[realIdx].tempId);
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

                    // Dim uncollected library items
                    if (isDim)
                    {
                        g.setColor(0x000000, 0.68f);
                        g.fillRect(bx + 2, by + 2, cellW - 4, cellH - 4);
                    }

                    string tag = "";
                    int tagBg = 0x1E825E;
                    if (viewMode == 0) { tag = inRuong ? "ĐÃ CÓ" : "TÚI"; tagBg = inRuong ? 0x1E825E : 0xBD2816; }
                    else if (viewMode == 1) { tag = "x" + ruongList[realIdx].qty; tagBg = 0x1E825E; }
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
                string emptyMsg = viewMode == 0 ? "Túi không có đồ hợp lệ" : (viewMode == 1 ? "Rương đang trống" : "Chưa có dữ liệu SQL");
                mFont.tahoma_7b_yellow.drawString(g, emptyMsg, gx0 + 90, gy0 + 29, mFont.CENTER);
            }

            // Pagination Bar below grid
            ZeusUI.DrawDragonBtn(g, gx0, py + 141, 48, 16, 0, "< TRƯỚC");
            mFont.tahoma_7b_white.drawString(g, "Trang " + (curPage + 1) + "/" + totalGridPages, gx0 + 90, py + 144, mFont.CENTER);
            ZeusUI.DrawDragonBtn(g, gx0 + 130, py + 141, 48, 16, 0, "SAU >");

            // Right Parchment Preview Card (x = rx + 184, w = 82, h = 89)
            int pvx = rx + 184, pvy = py + 68, pvw = 82, pvh = 89;
            ZeusUI.DrawParchmentBox(g, pvx, pvy, pvw, pvh);
            if (pageCount > 0 && selIdx < pageCount)
            {
                int realIdx = pageStart + selIdx;
                short selTid = (viewMode == 0) ? bagList[realIdx].tempId : ((viewMode == 1) ? ruongList[realIdx].tempId : libList[realIdx].tempId);
                short sIco = ZeusUI.ItemIcon(selTid);
                if (sIco > 0) SmallImage.drawSmallImage(g, sIco, pvx + pvw / 2, pvy + 26, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                string nm = ZeusUI.ItemName(selTid);
                if (nm.Length > 13) nm = nm.Substring(0, 12) + "..";
                mFont.tahoma_7b_dark.drawString(g, nm, pvx + pvw / 2, pvy + 48, mFont.CENTER);
                bool owned = HasInRuong(curTab, selTid);
                bool inBag = HasInBag(selTid);
                int stStyle = owned ? 2 : (inBag ? 1 : 3);
                string stText = owned ? "Đã sưu tầm" : (inBag ? "Có trong túi" : "Chưa có");
                ZeusUI.DrawDragonBtn(g, pvx + 5, pvy + 65, pvw - 10, 17, stStyle, stText);
            }
            else
            {
                mFont.tahoma_7.drawString(g, "Chọn món", pvx + pvw / 2, pvy + 38, mFont.CENTER);
            }

            // Lower Parchment Activation / Total Stats Strip (y = py + 162, h = 36)
            int sy = py + 162, sh = 36;
            ZeusUI.DrawParchmentBox(g, rx, sy, rw, sh);
            if (viewMode == 1)
            {
                // TRONG RƯƠNG: Show Cumulative Total Stats across all 5 tabs!
                ZeusUI.DrawDragonBtn(g, rx + 5, sy + 9, 68, 18, 1, "TỔNG CHỈ SỐ");
                List<string> statLines = BuildTotalStatLines();
                int perStat = 2;
                int totalStatPages = System.Math.Max(1, (statLines.Count + perStat - 1) / perStat);
                if (statPage >= totalStatPages) statPage = totalStatPages - 1;
                if (statPage < 0) statPage = 0;
                if (statLines.Count == 0)
                {
                    mFont.tahoma_7.drawString(g, "Chưa có chỉ số (bỏ đồ vào rương)", rx + 78, sy + 13, mFont.LEFT);
                }
                else
                {
                    int stStart = statPage * perStat;
                    for (int i = 0; i < perStat && stStart + i < statLines.Count; i++)
                    {
                        string ln = statLines[stStart + i];
                        if (ln.Length > 28) ln = ln.Substring(0, 27) + "..";
                        mFont.tahoma_7b_red.drawString(g, ln, rx + 78, sy + 6 + i * 12, mFont.LEFT);
                    }
                    if (totalStatPages > 1)
                    {
                        ZeusUI.DrawDragonBtn(g, rx + rw - 38, sy + 10, 16, 15, 0, "<");
                        ZeusUI.DrawDragonBtn(g, rx + rw - 20, sy + 10, 16, 15, 0, ">");
                    }
                }
            }
            else
            {
                // HÀNH TRANG or THƯ VIỆN: Show Activation Effect of selected item
                ZeusUI.DrawDragonBtn(g, rx + 5, sy + 9, 78, 18, 1, "HIỆU ỨNG");
                if (pageCount > 0 && selIdx < pageCount)
                {
                    int realIdx = pageStart + selIdx;
                    RuongCatalog cat = (viewMode == 0) ? bagList[realIdx] : libList[realIdx];
                    string optTxt = FormatCatOpt(cat.optId, cat.optParam);
                    if (optTxt.Length > 30) optTxt = optTxt.Substring(0, 29) + "..";
                    mFont.tahoma_7b_red.drawString(g, optTxt, rx + 88, sy + 7, mFont.LEFT);
                    mFont.tahoma_7.drawString(g, "Cộng dồn khi kích hoạt rương.", rx + 88, sy + 20, mFont.LEFT);
                }
                else
                {
                    mFont.tahoma_7.drawString(g, "Chọn vật phẩm để xem chỉ số.", rx + 88, sy + 13, mFont.LEFT);
                }
            }

            // Bottom 4 Dragon Action Buttons (y = py + 202, h = 20)
            int by0 = py + 202;
            ZeusUI.DrawDragonBtn(g, rx, by0, 62, 20, 1, "BỎ VÀO");
            ZeusUI.DrawDragonBtn(g, rx + 66, by0, 58, 20, 0, "LẤY RA");
            ZeusUI.DrawDragonBtn(g, rx + 128, by0, 68, 20, 0, "MỞ THÊM Ô");
            ZeusUI.DrawDragonBtn(g, rx + 200, by0, 66, 20, activeAll == 1 ? 2 : 3, activeAll == 1 ? "KÍCH: BẬT" : "KÍCH: TẮT");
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
            if (GameCanvas.isPointerHoldIn(rx, py + 47, 86, 17)) { viewMode = 0; curPage = 0; selIdx = 0; GameCanvas.isPointerJustRelease = false; return; }
            if (GameCanvas.isPointerHoldIn(rx + 89, py + 47, 90, 17)) { viewMode = 1; curPage = 0; selIdx = 0; statPage = 0; GameCanvas.isPointerJustRelease = false; return; }
            if (GameCanvas.isPointerHoldIn(rx + 182, py + 47, 84, 17)) { viewMode = 2; curPage = 0; selIdx = 0; GameCanvas.isPointerJustRelease = false; return; }

            List<RuongCatalog> bagList = GetBagMatches(curTab);
            List<RuongItem> ruongList = tabs[curTab];
            List<RuongCatalog> libList = catalogs[curTab];
            int itemCount = (viewMode == 0) ? bagList.Count : ((viewMode == 1) ? ruongList.Count : libList.Count);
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

            if (viewMode == 1)
            {
                int sy = py + 162;
                List<string> statLines = BuildTotalStatLines();
                int totalStatPages = System.Math.Max(1, (statLines.Count + 1) / 2);
                if (totalStatPages > 1)
                {
                    if (GameCanvas.isPointerHoldIn(rx + rw - 38, sy + 10, 16, 15)) { statPage = System.Math.Max(0, statPage - 1); GameCanvas.isPointerJustRelease = false; return; }
                    if (GameCanvas.isPointerHoldIn(rx + rw - 20, sy + 10, 16, 15)) { statPage = System.Math.Min(totalStatPages - 1, statPage + 1); GameCanvas.isPointerJustRelease = false; return; }
                }
            }

            int by0 = py + 202;
            if (GameCanvas.isPointerHoldIn(rx, by0, 62, 20))
            {
                if (pageCount > 0 && selIdx < pageCount)
                {
                    int realIdx = pageStart + selIdx;
                    short tid = (viewMode == 0) ? bagList[realIdx].tempId : ((viewMode == 1) ? ruongList[realIdx].tempId : libList[realIdx].tempId);
                    sendOp(0, (sbyte)curTab, tid);
                }
                GameCanvas.isPointerJustRelease = false; return;
            }
            if (GameCanvas.isPointerHoldIn(rx + 66, by0, 58, 20))
            {
                if (pageCount > 0 && selIdx < pageCount)
                {
                    int realIdx = pageStart + selIdx;
                    short tid = (viewMode == 0) ? bagList[realIdx].tempId : ((viewMode == 1) ? ruongList[realIdx].tempId : libList[realIdx].tempId);
                    sendOp(1, (sbyte)curTab, tid);
                }
                GameCanvas.isPointerJustRelease = false; return;
            }
            if (GameCanvas.isPointerHoldIn(rx + 128, by0, 68, 20)) { sendOp(2, (sbyte)curTab, 0); GameCanvas.isPointerJustRelease = false; return; }
            if (GameCanvas.isPointerHoldIn(rx + 200, by0, 66, 20)) { sendSimple(7); sendSimple(0); GameCanvas.isPointerJustRelease = false; return; }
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
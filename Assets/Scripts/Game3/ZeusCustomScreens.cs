using System;
using System.Collections.Generic;

namespace Game3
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
            btnGold = GameCanvas.loadImage("/ZeusUI/btn_gold.png");
            btnRed = GameCanvas.loadImage("/ZeusUI/btn_red.png");
            btnBlue = GameCanvas.loadImage("/ZeusUI/btn_blue.png");
            btnGreen = GameCanvas.loadImage("/ZeusUI/btn_green.png");
            btnPurple = GameCanvas.loadImage("/ZeusUI/btn_purple.png");
            btnClose = GameCanvas.loadImage("/ZeusUI/btn_close.png");
            btnTab = GameCanvas.loadImage("/ZeusUI/btn_tab.png");
            btnTabSel = GameCanvas.loadImage("/ZeusUI/btn_tab_sel.png");
            diceSlot = GameCanvas.loadImage("/ZeusUI/dice_slot.png");
        }

        public static void DrawPanelBg(mGraphics g, Image bg, int px, int py, int pw, int ph)
        {
            if (bg != null)
            {
                g.drawImage(bg, px, py);
            }
            else
            {
                g.setColor(0x16213E);
                g.fillRect(px, py, pw, ph);
                g.setColor(0xF1C40F);
                g.drawRect(px, py, pw, ph);
            }
            if (btnClose != null)
            {
                g.drawImage(btnClose, px + pw - 22, py + 4);
            }
            else
            {
                g.setColor(0xC0392B);
                g.fillRect(px + pw - 22, py + 4, 20, 20);
                mFont.tahoma_7b_white.drawString(g, "X", px + pw - 12, py + 8, mFont.CENTER);
            }
        }

        public static void DrawBtn(mGraphics g, Image img, int x, int y, int w, int h, string label)
        {
            if (img != null)
            {
                g.drawImage(img, x, y);
                int bw = img.getWidth();
                int bh = img.getHeight();
                mFont.tahoma_7b_white.drawString(g, label, x + bw / 2, y + bh / 2 - 5, mFont.CENTER);
            }
            else
            {
                g.setColor(0x2E86DE);
                g.fillRect(x, y, w, h);
                mFont.tahoma_7b_white.drawString(g, label, x + w / 2, y + h / 2 - 5, mFont.CENTER);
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
    }

    // ==================== 1. BẢNG TIN (104) ====================
    public class ZeusBangTinScr : mScreen
    {
        public class Entry { public int id; public string title; public string info; }
        private static ZeusBangTinScr _instance;
        public static List<Entry> items = new List<Entry>();
        private int sel = 0;

        public static ZeusBangTinScr gI() { if (_instance == null) _instance = new ZeusBangTinScr(); return _instance; }
        public static void open() { ZeusUI.Load(); Service.gI().loadBangTin(); gI().switchToMe(); }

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
            }
            catch (Exception) { }
        }

        public override void paint(mGraphics g)
        {
            ZeusUI.Load();
            GameScr.gI().paint(g);
            int pw = 360, ph = 202;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;
            ZeusUI.DrawPanelBg(g, ZeusUI.bgBangTin, px, py, pw, ph);

            int lx = px + 20, ly = py + 44;
            int rx = px + 132, ry = py + 42, rw = 206;

            if (items.Count == 0)
            {
                mFont.tahoma_7b_white.drawString(g, "Chưa có bảng tin nào.", rx + rw / 2, ry + 60, mFont.CENTER);
                return;
            }
            if (sel >= items.Count) sel = 0;

            for (int i = 0; i < items.Count && i < 6; i++)
            {
                int iy = ly + i * 24;
                string t = items[i].title ?? ("Tin #" + items[i].id);
                if (t.Length > 13) t = t.Substring(0, 12) + "..";
                ZeusUI.DrawBtn(g, i == sel ? ZeusUI.btnTabSel : ZeusUI.btnTab, lx, iy, 96, 22, t);
            }

            Entry cur = items[sel];
            mFont.tahoma_7b_yellow.drawString(g, cur.title ?? "", rx, ry, mFont.LEFT);
            string[] lines = mFont.tahoma_7_white.splitFontArray(cur.info ?? "", rw);
            for (int i = 0; i < lines.Length && i < 9; i++)
                mFont.tahoma_7_white.drawString(g, lines[i], rx, ry + 16 + i * 13, mFont.LEFT);
        }

        public override void updateKey()
        {
            if (!GameCanvas.isPointerJustRelease) return;
            int pw = 360, ph = 202;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;

            if (GameCanvas.isPointerHoldIn(px + pw - 26, py, 28, 28))
            {
                GameCanvas.isPointerJustRelease = false;
                GameScr.gI().switchToMe();
                return;
            }
            int lx = px + 20, ly = py + 44;
            for (int i = 0; i < items.Count && i < 6; i++)
            {
                if (GameCanvas.isPointerHoldIn(lx, ly + i * 24, 96, 22))
                {
                    sel = i;
                    GameCanvas.isPointerJustRelease = false;
                    return;
                }
            }
        }
    }

    // ==================== 2. TÀI XỈU (111) ====================
    public class ZeusTaiXiuScr : mScreen
    {
        private static ZeusTaiXiuScr _instance;
        public static long remainSec, lastSyncMs, goldTai, goldXiu;
        public static int soPhien, plTai, plXiu, xx1, xx2, xx3;
        public static bool nanKG, showKQ;
        public static List<int> history = new List<int>();
        public static List<string> chats = new List<string>();
        public static string notice = "";

        public static ZeusTaiXiuScr gI() { if (_instance == null) _instance = new ZeusTaiXiuScr(); return _instance; }

        public static void sendAction(sbyte act)
        {
            Message m = null;
            try { m = new Message((sbyte)111); m.writer().writeByte(act); Session_ME.gI().sendMessage(m); }
            catch (Exception) { }
            finally { m?.cleanup(); }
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
                    List<string> c = new List<string>();
                    for (int i = 0; i < chatSize; i++) c.Add(msg.reader().readUTF());
                    chats = c;
                }
                else if (sub == 4) notice = msg.reader().readUTF();
            }
            catch (Exception) { }
        }

        public override void paint(mGraphics g)
        {
            ZeusUI.Load();
            GameScr.gI().paint(g);
            int pw = 360, ph = 202;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;
            ZeusUI.DrawPanelBg(g, ZeusUI.bgTaiXiu, px, py, pw, ph);

            long curSec = System.Math.Max(0, remainSec - (mSystem.currentTimeMillis() - lastSyncMs) / 1000);
            mFont.tahoma_7b_yellow.drawString(g, "Phiên #" + soPhien + " • Còn " + curSec + "s", px + pw - 34, py + 24, mFont.RIGHT);

            // 3 xuc xac trong 3 o vang tren cung
            int cx = px + pw / 2;
            int dy = py + 36;
            string[] ds = { showKQ ? xx1.ToString() : "?", showKQ ? xx2.ToString() : "?", showKQ ? xx3.ToString() : "?" };
            int[] dxs = { cx - 44, cx - 13, cx + 18 };
            for (int i = 0; i < 3; i++)
            {
                if (ZeusUI.diceSlot != null) g.drawImage(ZeusUI.diceSlot, dxs[i], dy);
                mFont.tahoma_7b_red.drawString(g, ds[i], dxs[i] + 13, dy + 7, mFont.CENTER);
            }
            if (showKQ)
            {
                int sum = xx1 + xx2 + xx3;
                mFont.tahoma_7b_yellow.drawString(g, sum >= 11 ? ("TÀI (" + sum + ")") : ("XỈU (" + sum + ")"), cx, dy + 28, mFont.CENTER);
            }

            // O trai: TAI | O phai: XIU
            int tx = px + 95, xx = px + 265, by = py + 84;
            mFont.tahoma_7b_yellow.drawString(g, "TÀI (11 - 18)", tx, by, mFont.CENTER);
            mFont.tahoma_7_white.drawString(g, "Người: " + plTai, tx, by + 13, mFont.CENTER);
            mFont.tahoma_7b_white.drawString(g, NinjaUtil.getMoneys(goldTai), tx, by + 26, mFont.CENTER);
            ZeusUI.DrawBtn(g, ZeusUI.btnRed, tx - 38, by + 40, 76, 20, "ĐẶT TÀI");

            mFont.tahoma_7b_yellow.drawString(g, "XỈU (3 - 10)", xx, by, mFont.CENTER);
            mFont.tahoma_7_white.drawString(g, "Người: " + plXiu, xx, by + 13, mFont.CENTER);
            mFont.tahoma_7b_white.drawString(g, NinjaUtil.getMoneys(goldXiu), xx, by + 26, mFont.CENTER);
            ZeusUI.DrawBtn(g, ZeusUI.btnBlue, xx - 38, by + 40, 76, 20, "ĐẶT XỈU");

            // Thanh cau lich su + 2 nut duoi
            int hy = py + 158;
            int startH = System.Math.Max(0, history.Count - 12);
            for (int i = startH; i < history.Count; i++)
            {
                int idx = i - startH;
                bool isTai = history[i] >= 11;
                g.setColor(isTai ? 0xE74C3C : 0x3498DB);
                g.fillRect(px + 98 + idx * 14, hy, 12, 12);
                mFont.tahoma_7b_white.drawString(g, isTai ? "T" : "X", px + 104 + idx * 14, hy + 1, mFont.CENTER);
            }
            ZeusUI.DrawBtn(g, ZeusUI.btnGreen, px + 14, py + 174, 76, 20, "LÀM MỚI");
            ZeusUI.DrawBtn(g, ZeusUI.btnGold, px + pw - 90, py + 174, 76, 20, "CHAT");
        }

        public override void updateKey()
        {
            if (!GameCanvas.isPointerJustRelease) return;
            int pw = 360, ph = 202;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;
            int tx = px + 95, xx = px + 265, by = py + 84;

            if (GameCanvas.isPointerHoldIn(px + pw - 26, py, 28, 28)) { GameCanvas.isPointerJustRelease = false; GameScr.gI().switchToMe(); return; }
            if (GameCanvas.isPointerHoldIn(tx - 38, by + 40, 76, 20)) { GameCanvas.isPointerJustRelease = false; GameScr.gI().switchToMe(); sendAction(1); return; }
            if (GameCanvas.isPointerHoldIn(xx - 38, by + 40, 76, 20)) { GameCanvas.isPointerJustRelease = false; GameScr.gI().switchToMe(); sendAction(2); return; }
            if (GameCanvas.isPointerHoldIn(px + 14, py + 174, 76, 20)) { GameCanvas.isPointerJustRelease = false; sendAction(0); return; }
            if (GameCanvas.isPointerHoldIn(px + pw - 90, py + 174, 76, 20)) { GameCanvas.isPointerJustRelease = false; GameScr.gI().switchToMe(); sendAction(3); return; }
        }
    }

    // ==================== 3. RƯƠNG SƯU TẦM (109) ====================
    public class ZeusRuongSuuTamScr : mScreen
    {
        public class RuongItem { public short tempId; public int qty; public string info; public string content; }
        private static ZeusRuongSuuTamScr _instance;
        public static byte activeAll;
        public static List<RuongItem>[] tabs = new List<RuongItem>[5] { new List<RuongItem>(), new List<RuongItem>(), new List<RuongItem>(), new List<RuongItem>(), new List<RuongItem>() };
        private static readonly string[] tabNames = { "Cải Trang", "Phụ Kiện", "Pet", "Linh Thú", "Thú Cưỡi" };
        private int curTab = 0, selIdx = 0;

        public static ZeusRuongSuuTamScr gI() { if (_instance == null) _instance = new ZeusRuongSuuTamScr(); return _instance; }

        public static void sendSimple(sbyte act)
        {
            Message m = null;
            try { m = new Message((sbyte)109); m.writer().writeByte(act); Session_ME.gI().sendMessage(m); }
            catch (Exception) { }
            finally { m?.cleanup(); }
        }

        public static void sendOp(sbyte action, sbyte type, int id)
        {
            Message m = null;
            try { m = new Message((sbyte)109); m.writer().writeByte(6); m.writer().writeByte(action); m.writer().writeByte(type); m.writer().writeInt(id); Session_ME.gI().sendMessage(m); }
            catch (Exception) { }
            finally { m?.cleanup(); }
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
                    msg.reader().readByte(); // START
                    activeAll = (byte)msg.reader().readByte();
                    int total = msg.reader().readInt();
                    for (int i = 0; i < 5; i++) msg.reader().readInt();
                    for (int i = 0; i < total; i++)
                    {
                        msg.reader().readInt(); msg.reader().readByte(); msg.reader().readShort(); msg.reader().readByte(); msg.reader().readInt();
                    }
                }
                else if (sub >= 1 && sub <= 5)
                {
                    int sz = msg.reader().readUnsignedByte();
                    List<RuongItem> list = new List<RuongItem>();
                    for (int i = 0; i < sz; i++)
                    {
                        RuongItem it = new RuongItem();
                        it.tempId = msg.reader().readShort();
                        it.qty = msg.reader().readInt();
                        it.info = msg.reader().readUTF();
                        it.content = msg.reader().readUTF();
                        int ops = msg.reader().readUnsignedByte();
                        for (int k = 0; k < ops; k++) { msg.reader().readUnsignedByte(); msg.reader().readInt(); }
                        list.Add(it);
                    }
                    tabs[sub - 1] = list;
                }
            }
            catch (Exception) { }
        }

        public override void paint(mGraphics g)
        {
            ZeusUI.Load();
            GameScr.gI().paint(g);
            int pw = 360, ph = 202;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;
            ZeusUI.DrawPanelBg(g, ZeusUI.bgRuong, px, py, pw, ph);

            int lx = px + 22, ly = py + 44;
            for (int i = 0; i < 5; i++)
                ZeusUI.DrawBtn(g, i == curTab ? ZeusUI.btnTabSel : ZeusUI.btnTab, lx, ly + i * 26, 96, 22, tabNames[i]);

            int rx = px + 132, ry = py + 42;
            List<RuongItem> list = tabs[curTab];
            mFont.tahoma_7b_yellow.drawString(g, tabNames[curTab] + " (" + list.Count + " ô)", rx, ry, mFont.LEFT);

            if (list.Count == 0)
            {
                mFont.tahoma_7_white.drawString(g, "Rương này đang trống.", rx + 95, ry + 55, mFont.CENTER);
            }
            else
            {
                if (selIdx >= list.Count) selIdx = 0;
                for (int i = 0; i < list.Count && i < 5; i++)
                {
                    int iy = ry + 16 + i * 20;
                    g.setColor(i == selIdx ? 0x1E8449 : 0x1B3A36);
                    g.fillRect(rx, iy, 204, 18);
                    RuongItem it = list[i];
                    string label = it.tempId >= 0 ? (ZeusUI.ItemName(it.tempId) + " x" + it.qty) : "[Ô trống]";
                    mFont.tahoma_7_white.drawString(g, label, rx + 6, iy + 3, mFont.LEFT);
                }
            }

            int fy = py + 170;
            ZeusUI.DrawBtn(g, ZeusUI.btnGreen, rx, fy, 76, 20, "MANG");
            ZeusUI.DrawBtn(g, ZeusUI.btnRed, rx + 70, fy, 76, 20, "THÁO");
            ZeusUI.DrawBtn(g, ZeusUI.btnGold, rx + 140, fy, 76, 20, "MỞ RỘNG");
        }

        public override void updateKey()
        {
            if (!GameCanvas.isPointerJustRelease) return;
            int pw = 360, ph = 202;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;
            int lx = px + 22, ly = py + 44, rx = px + 132, ry = py + 42, fy = py + 170;

            if (GameCanvas.isPointerHoldIn(px + pw - 26, py, 28, 28)) { GameCanvas.isPointerJustRelease = false; GameScr.gI().switchToMe(); return; }
            for (int i = 0; i < 5; i++)
            {
                if (GameCanvas.isPointerHoldIn(lx, ly + i * 26, 96, 22)) { curTab = i; selIdx = 0; sendSimple((sbyte)(i + 1)); GameCanvas.isPointerJustRelease = false; return; }
            }
            List<RuongItem> list = tabs[curTab];
            for (int i = 0; i < list.Count && i < 5; i++)
            {
                if (GameCanvas.isPointerHoldIn(rx, ry + 16 + i * 20, 204, 18)) { selIdx = i; GameCanvas.isPointerJustRelease = false; return; }
            }
            int curId = (selIdx < list.Count) ? list[selIdx].tempId : -1;
            if (GameCanvas.isPointerHoldIn(rx, fy, 68, 20)) { GameCanvas.isPointerJustRelease = false; sendOp(0, (sbyte)curTab, curId); return; }
            if (GameCanvas.isPointerHoldIn(rx + 70, fy, 68, 20)) { GameCanvas.isPointerJustRelease = false; sendOp(1, (sbyte)curTab, curId); return; }
            if (GameCanvas.isPointerHoldIn(rx + 140, fy, 76, 20)) { GameCanvas.isPointerJustRelease = false; sendOp(2, (sbyte)curTab, 0); return; }
        }
    }

    // ==================== 4. KHẢM NGỌC (108) ====================
    public class ZeusKhamNgocScr : mScreen
    {
        public class LevelInfo { public int level, tempId, maxVal, optId, optParam; }
        public class SlotTpl { public int id; public List<LevelInfo> levels = new List<LevelInfo>(); }
        public class PlayerSlot { public int idNro, levelNro; }

        private static ZeusKhamNgocScr _instance;
        public static byte activeFlag;
        public static List<SlotTpl> templates = new List<SlotTpl>();
        public static List<PlayerSlot> playerSlots = new List<PlayerSlot>();
        private int sel = 0;

        public static ZeusKhamNgocScr gI() { if (_instance == null) _instance = new ZeusKhamNgocScr(); return _instance; }

        public static void sendCmd(sbyte act, sbyte val)
        {
            Message m = null;
            try { m = new Message((sbyte)108); m.writer().writeByte(act); m.writer().writeByte(val); Session_ME.gI().sendMessage(m); }
            catch (Exception) { }
            finally { m?.cleanup(); }
        }

        public static void open() { ZeusUI.Load(); sendCmd(0, 0); sendCmd(1, 0); gI().switchToMe(); }

        public static void onMessage(Message msg)
        {
            try
            {
                sbyte sub = msg.reader().readByte();
                if (sub == 0)
                {
                    msg.reader().readByte(); // START
                    int sz = msg.reader().readUnsignedByte();
                    List<SlotTpl> list = new List<SlotTpl>();
                    for (int i = 0; i < sz; i++)
                    {
                        SlotTpl s = new SlotTpl();
                        s.id = msg.reader().readInt();
                        int lsz = msg.reader().readUnsignedByte();
                        for (int j = 0; j < lsz; j++)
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
                    List<PlayerSlot> list = new List<PlayerSlot>();
                    for (int i = 0; i < sz; i++)
                    {
                        PlayerSlot ps = new PlayerSlot();
                        ps.idNro = msg.reader().readInt();
                        ps.levelNro = msg.reader().readInt();
                        list.Add(ps);
                    }
                    playerSlots = list;
                }
            }
            catch (Exception) { }
        }

        public override void paint(mGraphics g)
        {
            ZeusUI.Load();
            GameScr.gI().paint(g);
            int pw = 360, ph = 202;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;
            ZeusUI.DrawPanelBg(g, ZeusUI.bgKhamNgoc, px, py, pw, ph);

            int lx = px + 22, ly = py + 44, rx = px + 148, ry = py + 46;
            int count = System.Math.Max(templates.Count, playerSlots.Count);
            if (count == 0)
            {
                mFont.tahoma_7b_white.drawString(g, "Chưa có dữ liệu Khảm Ngọc.", rx + 85, ry + 50, mFont.CENTER);
                return;
            }
            if (sel >= count) sel = 0;

            for (int i = 0; i < count && i < 6; i++)
            {
                int lv = (i < playerSlots.Count) ? playerSlots[i].levelNro : 0;
                ZeusUI.DrawBtn(g, i == sel ? ZeusUI.btnTabSel : ZeusUI.btnTab, lx, ly + i * 24, 96, 22, "Ngọc #" + (i + 1) + " Lv." + lv);
            }

            int curLv = (sel < playerSlots.Count) ? playerSlots[sel].levelNro : 0;
            mFont.tahoma_7b_yellow.drawString(g, "Ô KHẢM NGỌC #" + (sel + 1) + " (Cấp " + curLv + ")", rx, ry, mFont.LEFT);
            mFont.tahoma_7_white.drawString(g, "Trạng thái: " + (activeFlag == 1 ? "Đã kích hoạt" : "Chưa kích hoạt"), rx, ry + 18, mFont.LEFT);

            if (sel < templates.Count && templates[sel].levels.Count > 0)
            {
                int nextIdx = System.Math.Min(curLv, templates[sel].levels.Count - 1);
                LevelInfo info = templates[sel].levels[nextIdx];
                mFont.tahoma_7_white.drawString(g, "Nguyên liệu: " + ZeusUI.ItemName(info.tempId) + " x" + info.maxVal, rx, ry + 36, mFont.LEFT);
                mFont.tahoma_7_white.drawString(g, "Chỉ số cộng: Option #" + info.optId + " (+" + info.optParam + ")", rx, ry + 52, mFont.LEFT);
            }

            int fy = py + 166;
            ZeusUI.DrawBtn(g, ZeusUI.btnPurple, rx, fy, 76, 20, "NÂNG CẤP");
            ZeusUI.DrawBtn(g, ZeusUI.btnGold, rx + 96, fy, 76, 20, activeFlag == 1 ? "TẮT BUFF" : "KÍCH HOẠT");
        }

        public override void updateKey()
        {
            if (!GameCanvas.isPointerJustRelease) return;
            int pw = 360, ph = 202;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;
            int lx = px + 22, ly = py + 44, rx = px + 148, fy = py + 166;
            int count = System.Math.Max(templates.Count, playerSlots.Count);

            if (GameCanvas.isPointerHoldIn(px + pw - 26, py, 28, 28)) { GameCanvas.isPointerJustRelease = false; GameScr.gI().switchToMe(); return; }
            for (int i = 0; i < count && i < 6; i++)
                if (GameCanvas.isPointerHoldIn(lx, ly + i * 24, 96, 22)) { sel = i; GameCanvas.isPointerJustRelease = false; return; }

            if (GameCanvas.isPointerHoldIn(rx, fy, 76, 20))
            {
                GameCanvas.isPointerJustRelease = false;
                sbyte nroId = (sel < playerSlots.Count) ? (sbyte)playerSlots[sel].idNro : (sbyte)sel;
                sendCmd(3, nroId);
                return;
            }
            if (GameCanvas.isPointerHoldIn(rx + 96, fy, 76, 20))
            {
                GameCanvas.isPointerJustRelease = false;
                sendCmd(2, (sbyte)(activeFlag == 1 ? 0 : 1));
                return;
            }
        }
    }

    // ==================== 5. PHÒNG THÍ NGHIỆM (110) ====================
    public class ZeusPhongThiNghiemScr : mScreen
    {
        public class Mat { public int tempId, qty; }
        public class Recipe { public int id, rewardId; public string tabName, binhName, timeStr, info; public List<Mat> mats = new List<Mat>(); }
        public class CraftSlot { public int idBinh; public long remainMs; public string status; }

        private static ZeusPhongThiNghiemScr _instance;
        public static List<Recipe> recipes = new List<Recipe>();
        public static List<CraftSlot> slots = new List<CraftSlot>();
        private int sel = 0;

        public static ZeusPhongThiNghiemScr gI() { if (_instance == null) _instance = new ZeusPhongThiNghiemScr(); return _instance; }

        public static void sendSimple(sbyte act)
        {
            Message m = null;
            try { m = new Message((sbyte)110); m.writer().writeByte(act); Session_ME.gI().sendMessage(m); }
            catch (Exception) { }
            finally { m?.cleanup(); }
        }

        public static void sendTwoInt(sbyte act, int a, int b)
        {
            Message m = null;
            try { m = new Message((sbyte)110); m.writer().writeByte(act); m.writer().writeInt(a); m.writer().writeInt(b); Session_ME.gI().sendMessage(m); }
            catch (Exception) { }
            finally { m?.cleanup(); }
        }

        public static void open() { ZeusUI.Load(); sendSimple(0); sendSimple(1); gI().switchToMe(); }

        public static void onMessage(Message msg)
        {
            try
            {
                sbyte sub = msg.reader().readByte();
                if (sub == 0)
                {
                    msg.reader().readByte(); // START
                    msg.reader().readByte(); // MAX_SIZE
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
                        msg.reader().readByte(); // color
                        int msz = msg.reader().readUnsignedByte();
                        for (int j = 0; j < msz; j++)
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
                    List<CraftSlot> list = new List<CraftSlot>();
                    for (int i = 0; i < sz; i++)
                    {
                        CraftSlot cs = new CraftSlot();
                        cs.idBinh = msg.reader().readInt();
                        cs.remainMs = msg.reader().readLong();
                        cs.status = msg.reader().readUTF();
                        list.Add(cs);
                    }
                    slots = list;
                }
            }
            catch (Exception) { }
        }

        public override void paint(mGraphics g)
        {
            ZeusUI.Load();
            GameScr.gI().paint(g);
            int pw = 360, ph = 202;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;
            ZeusUI.DrawPanelBg(g, ZeusUI.bgPTN, px, py, pw, ph);

            int lx = px + 22, ly = py + 52, rx = px + 144, ry = py + 44;
            if (recipes.Count == 0)
            {
                mFont.tahoma_7b_white.drawString(g, "Chưa có công thức thí nghiệm.", rx + 90, ry + 50, mFont.CENTER);
                return;
            }
            if (sel >= recipes.Count) sel = 0;

            for (int i = 0; i < recipes.Count && i < 6; i++)
            {
                string t = recipes[i].binhName ?? recipes[i].tabName ?? ("Bình #" + recipes[i].id);
                if (t.Length > 13) t = t.Substring(0, 12) + "..";
                ZeusUI.DrawBtn(g, i == sel ? ZeusUI.btnTabSel : ZeusUI.btnTab, lx, ly + i * 24, 96, 22, t);
            }

            Recipe cur = recipes[sel];
            mFont.tahoma_7b_yellow.drawString(g, cur.binhName ?? ("Bình #" + cur.id), rx, ry, mFont.LEFT);
            mFont.tahoma_7_white.drawString(g, "Nhận: " + ZeusUI.ItemName(cur.rewardId) + " (" + cur.timeStr + ")", rx, ry + 16, mFont.LEFT);
            for (int i = 0; i < cur.mats.Count && i < 3; i++)
                mFont.tahoma_7_white.drawString(g, "- " + ZeusUI.ItemName(cur.mats[i].tempId) + " x" + cur.mats[i].qty, rx, ry + 32 + i * 13, mFont.LEFT);

            if (slots.Count > 0)
            {
                CraftSlot s0 = slots[0];
                string st = s0.idBinh >= 0 ? ("Ô 1: Bình #" + s0.idBinh + " (" + s0.status + ")") : "Ô 1: Đang trống";
                mFont.tahoma_7b_yellow.drawString(g, st, rx, ry + 78, mFont.LEFT);
            }

            int fy = py + 164;
            ZeusUI.DrawBtn(g, ZeusUI.btnGreen, rx, fy, 76, 20, "ĐIỀU CHẾ");
            ZeusUI.DrawBtn(g, ZeusUI.btnGold, rx + 70, fy, 76, 20, "NHẬN");
            ZeusUI.DrawBtn(g, ZeusUI.btnPurple, rx + 140, fy, 76, 20, "TĂNG TỐC");
        }

        public override void updateKey()
        {
            if (!GameCanvas.isPointerJustRelease) return;
            int pw = 360, ph = 202;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;
            int lx = px + 22, ly = py + 52, rx = px + 144, fy = py + 164;

            if (GameCanvas.isPointerHoldIn(px + pw - 26, py, 28, 28)) { GameCanvas.isPointerJustRelease = false; GameScr.gI().switchToMe(); return; }
            for (int i = 0; i < recipes.Count && i < 6; i++)
                if (GameCanvas.isPointerHoldIn(lx, ly + i * 24, 96, 22)) { sel = i; GameCanvas.isPointerJustRelease = false; return; }

            if (recipes.Count == 0) return;
            int rid = recipes[sel].id;
            int slotId = (slots.Count > 0 && slots[0].idBinh >= 0) ? slots[0].idBinh : rid;

            if (GameCanvas.isPointerHoldIn(rx, fy, 68, 20)) { GameCanvas.isPointerJustRelease = false; sendTwoInt(2, 0, rid); return; }
            if (GameCanvas.isPointerHoldIn(rx + 70, fy, 68, 20)) { GameCanvas.isPointerJustRelease = false; sendTwoInt(3, slotId, 0); return; }
            if (GameCanvas.isPointerHoldIn(rx + 140, fy, 76, 20)) { GameCanvas.isPointerJustRelease = false; sendTwoInt(5, slotId, 0); return; }
        }
    }
}

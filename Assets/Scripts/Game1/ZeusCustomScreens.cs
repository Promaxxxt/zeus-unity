using System;
using System.Collections.Generic;

namespace Game1
{
    public class ZeusBangTinScr : mScreen
    {
        public class Entry
        {
            public int id;
            public string title;
            public string info;
        }

        private static ZeusBangTinScr _instance;
        public static List<Entry> items = new List<Entry>();
        private int selectedIndex = 0;

        public static ZeusBangTinScr gI()
        {
            if (_instance == null) _instance = new ZeusBangTinScr();
            return _instance;
        }

        public static void open()
        {
            Service.gI().loadBangTin();
            gI().switchToMe();
        }

        public static void onMessage(Message msg)
        {
            try
            {
                msg.reader().readByte(); // START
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
            GameScr.gI().paint(g);
            int pw = Math.Min(GameCanvas.w - 20, 380);
            int ph = Math.Min(GameCanvas.h - 24, 210);
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;

            g.setColor(0x16213E);
            g.fillRect(px, py, pw, ph);
            g.setColor(0xE2B714);
            g.drawRect(px, py, pw, ph);

            // Header
            g.setColor(0x0F3460);
            g.fillRect(px + 1, py + 1, pw - 2, 22);
            mFont.tahoma_7b_yellow.drawString(g, "BẢNG TIN ZEUS", px + pw / 2, py + 5, mFont.CENTER);

            // Nut dong X
            g.setColor(0xC0392B);
            g.fillRect(px + pw - 22, py + 2, 20, 18);
            mFont.tahoma_7b_white.drawString(g, "X", px + pw - 12, py + 5, mFont.CENTER);

            int leftW = pw / 3;
            int bodyY = py + 26;
            int bodyH = ph - 32;

            g.setColor(0x1A1A2E);
            g.fillRect(px + 5, bodyY, leftW - 8, bodyH);
            g.fillRect(px + leftW + 2, bodyY, pw - leftW - 7, bodyH);

            if (items.Count == 0)
            {
                mFont.tahoma_7_white.drawString(g, "Chưa có bảng tin nào.", px + pw / 2, bodyY + bodyH / 2 - 6, mFont.CENTER);
                return;
            }

            if (selectedIndex >= items.Count) selectedIndex = 0;

            for (int i = 0; i < items.Count && i < 7; i++)
            {
                int iy = bodyY + 4 + i * 24;
                g.setColor(i == selectedIndex ? 0x2E86DE : 0x26324A);
                g.fillRect(px + 8, iy, leftW - 14, 20);
                string t = items[i].title ?? ("Tin #" + items[i].id);
                if (t.Length > 16) t = t.Substring(0, 15) + "..";
                mFont.tahoma_7b_white.drawString(g, t, px + 12, iy + 4, mFont.LEFT);
            }

            Entry cur = items[selectedIndex];
            int rx = px + leftW + 8;
            int rw = pw - leftW - 18;
            mFont.tahoma_7b_yellow.drawString(g, cur.title ?? "", rx, bodyY + 5, mFont.LEFT);
            string[] lines = mFont.tahoma_7_white.splitFontArray(cur.info ?? "", rw);
            for (int i = 0; i < lines.Length && i < 11; i++)
            {
                mFont.tahoma_7_white.drawString(g, lines[i], rx, bodyY + 22 + i * 13, mFont.LEFT);
            }
        }

        public override void updateKey()
        {
            if (GameCanvas.isPointerJustRelease)
            {
                int pw = Math.Min(GameCanvas.w - 20, 380);
                int ph = Math.Min(GameCanvas.h - 24, 210);
                int px = (GameCanvas.w - pw) / 2;
                int py = (GameCanvas.h - ph) / 2;

                if (GameCanvas.isPointerHoldIn(px + pw - 26, py, 26, 24))
                {
                    GameCanvas.isPointerJustRelease = false;
                    GameScr.gI().switchToMe();
                    return;
                }

                int leftW = pw / 3;
                int bodyY = py + 26;
                for (int i = 0; i < items.Count && i < 7; i++)
                {
                    int iy = bodyY + 4 + i * 24;
                    if (GameCanvas.isPointerHoldIn(px + 8, iy, leftW - 14, 20))
                    {
                        selectedIndex = i;
                        GameCanvas.isPointerJustRelease = false;
                        return;
                    }
                }
            }
        }
    }

    public class ZeusTaiXiuScr : mScreen
    {
        private static ZeusTaiXiuScr _instance;
        public static long remainSec = 0;
        public static long lastSyncMs = 0;
        public static int soPhien = 0;
        public static int plTai = 0;
        public static int plXiu = 0;
        public static long goldTai = 0;
        public static long goldXiu = 0;
        public static int xx1 = 0, xx2 = 0, xx3 = 0;
        public static bool nanKG = false;
        public static bool showKQ = false;
        public static List<int> history = new List<int>();
        public static List<string> chats = new List<string>();
        public static string notice = "";

        public static ZeusTaiXiuScr gI()
        {
            if (_instance == null) _instance = new ZeusTaiXiuScr();
            return _instance;
        }

        public static void sendAction(sbyte act)
        {
            Message m = null;
            try
            {
                m = new Message((sbyte)111);
                m.writer().writeByte(act);
                Session_ME.gI().sendMessage(m);
            }
            catch (Exception) { }
            finally { m?.cleanup(); }
        }

        public static void open()
        {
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
                    msg.reader().readByte(); // START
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
                else if (sub == 4)
                {
                    notice = msg.reader().readUTF();
                }
            }
            catch (Exception) { }
        }

        public override void paint(mGraphics g)
        {
            GameScr.gI().paint(g);
            int pw = Math.Min(GameCanvas.w - 20, 360);
            int ph = Math.Min(GameCanvas.h - 24, 215);
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;

            g.setColor(0x2B0F0E);
            g.fillRect(px, py, pw, ph);
            g.setColor(0xF1C40F);
            g.drawRect(px, py, pw, ph);

            // Header
            g.setColor(0x7B241C);
            g.fillRect(px + 1, py + 1, pw - 2, 22);
            long elapsed = (mSystem.currentTimeMillis() - lastSyncMs) / 1000;
            long curSec = Math.Max(0, remainSec - elapsed);
            mFont.tahoma_7b_yellow.drawString(g, "TÀI XỈU • Phiên #" + soPhien + " • Còn " + curSec + "s", px + pw / 2 - 8, py + 5, mFont.CENTER);

            // Nut dong X
            g.setColor(0xC0392B);
            g.fillRect(px + pw - 22, py + 2, 20, 18);
            mFont.tahoma_7b_white.drawString(g, "X", px + pw - 12, py + 5, mFont.CENTER);

            // 3 xuc xac giua
            int cx = px + pw / 2;
            int dy = py + 30;
            string d1 = showKQ ? xx1.ToString() : "?";
            string d2 = showKQ ? xx2.ToString() : "?";
            string d3 = showKQ ? xx3.ToString() : "?";
            int[] dxs = { cx - 42, cx - 12, cx + 18 };
            string[] ds = { d1, d2, d3 };
            for (int i = 0; i < 3; i++)
            {
                g.setColor(0xECF0F1);
                g.fillRect(dxs[i], dy, 24, 24);
                g.setColor(0xD35400);
                g.drawRect(dxs[i], dy, 24, 24);
                mFont.tahoma_7b_red.drawString(g, ds[i], dxs[i] + 12, dy + 6, mFont.CENTER);
            }
            if (showKQ)
            {
                int sum = xx1 + xx2 + xx3;
                string kq = sum >= 11 ? ("TÀI (" + sum + ")") : ("XỈU (" + sum + ")");
                mFont.tahoma_7b_yellow.drawString(g, kq, cx, dy + 28, mFont.CENTER);
            }

            // 2 cua Tai / Xiu
            int boxW = (pw - 24) / 2;
            int boxY = py + 72;
            int boxH = 74;

            // Cua TAI
            g.setColor(0x641E16);
            g.fillRect(px + 8, boxY, boxW, boxH);
            g.setColor(0xE74C3C);
            g.drawRect(px + 8, boxY, boxW, boxH);
            mFont.tahoma_7b_yellow.drawString(g, "TÀI (11 - 18)", px + 8 + boxW / 2, boxY + 5, mFont.CENTER);
            mFont.tahoma_7_white.drawString(g, "Người: " + plTai, px + 8 + boxW / 2, boxY + 20, mFont.CENTER);
            mFont.tahoma_7b_white.drawString(g, NinjaUtil.getMoneys(goldTai), px + 8 + boxW / 2, boxY + 34, mFont.CENTER);
            g.setColor(0xE74C3C);
            g.fillRect(px + 18, boxY + 50, boxW - 20, 19);
            mFont.tahoma_7b_white.drawString(g, "ĐẶT TÀI", px + 8 + boxW / 2, boxY + 54, mFont.CENTER);

            // Cua XIU
            int rx = px + 16 + boxW;
            g.setColor(0x154360);
            g.fillRect(rx, boxY, boxW, boxH);
            g.setColor(0x3498DB);
            g.drawRect(rx, boxY, boxW, boxH);
            mFont.tahoma_7b_yellow.drawString(g, "XỈU (3 - 10)", rx + boxW / 2, boxY + 5, mFont.CENTER);
            mFont.tahoma_7_white.drawString(g, "Người: " + plXiu, rx + boxW / 2, boxY + 20, mFont.CENTER);
            mFont.tahoma_7b_white.drawString(g, NinjaUtil.getMoneys(goldXiu), rx + boxW / 2, boxY + 34, mFont.CENTER);
            g.setColor(0x2980B9);
            g.fillRect(rx + 10, boxY + 50, boxW - 20, 19);
            mFont.tahoma_7b_white.drawString(g, "ĐẶT XỈU", rx + boxW / 2, boxY + 54, mFont.CENTER);

            // Lich su cau
            int hy = boxY + boxH + 8;
            mFont.tahoma_7_white.drawString(g, "Cầu:", px + 8, hy + 2, mFont.LEFT);
            int startH = Math.Max(0, history.Count - 14);
            for (int i = startH; i < history.Count; i++)
            {
                int idx = i - startH;
                bool isTai = history[i] >= 11;
                g.setColor(isTai ? 0xE74C3C : 0x3498DB);
                g.fillRect(px + 34 + idx * 14, hy, 12, 12);
                mFont.tahoma_7b_white.drawString(g, isTai ? "T" : "X", px + 40 + idx * 14, hy + 1, mFont.CENTER);
            }

            // Chat gan nhat + Nut Chat / Lam moi
            int fy = py + ph - 26;
            string lastMsg = chats.Count > 0 ? chats[chats.Count - 1] : notice;
            if (lastMsg != null && lastMsg.Length > 34) lastMsg = lastMsg.Substring(0, 33) + "..";
            mFont.tahoma_7_white.drawString(g, lastMsg ?? "", px + 8, fy - 14, mFont.LEFT);

            g.setColor(0x27AE60);
            g.fillRect(px + 8, fy, 74, 19);
            mFont.tahoma_7b_white.drawString(g, "LÀM MỚI", px + 45, fy + 4, mFont.CENTER);

            g.setColor(0xD35400);
            g.fillRect(px + pw - 82, fy, 74, 19);
            mFont.tahoma_7b_white.drawString(g, "CHAT", px + pw - 45, fy + 4, mFont.CENTER);
        }

        public override void updateKey()
        {
            if (GameCanvas.isPointerJustRelease)
            {
                int pw = Math.Min(GameCanvas.w - 20, 360);
                int ph = Math.Min(GameCanvas.h - 24, 215);
                int px = (GameCanvas.w - pw) / 2;
                int py = (GameCanvas.h - ph) / 2;
                int boxW = (pw - 24) / 2;
                int boxY = py + 72;
                int rx = px + 16 + boxW;
                int fy = py + ph - 26;

                if (GameCanvas.isPointerHoldIn(px + pw - 26, py, 26, 24))
                {
                    GameCanvas.isPointerJustRelease = false;
                    GameScr.gI().switchToMe();
                    return;
                }
                if (GameCanvas.isPointerHoldIn(px + 18, boxY + 50, boxW - 20, 19))
                {
                    GameCanvas.isPointerJustRelease = false;
                    GameScr.gI().switchToMe();
                    sendAction(1);
                    return;
                }
                if (GameCanvas.isPointerHoldIn(rx + 10, boxY + 50, boxW - 20, 19))
                {
                    GameCanvas.isPointerJustRelease = false;
                    GameScr.gI().switchToMe();
                    sendAction(2);
                    return;
                }
                if (GameCanvas.isPointerHoldIn(px + 8, fy, 74, 19))
                {
                    GameCanvas.isPointerJustRelease = false;
                    sendAction(0);
                    return;
                }
                if (GameCanvas.isPointerHoldIn(px + pw - 82, fy, 74, 19))
                {
                    GameCanvas.isPointerJustRelease = false;
                    GameScr.gI().switchToMe();
                    sendAction(3);
                    return;
                }
            }
        }
    }
}

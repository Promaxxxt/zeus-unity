using System;
using System.Collections.Generic;

namespace Game3
{
    // ==================== GIFTCODE CENTER (117) ====================
    public class ZeusGiftcodeScr : mScreen, IChatable
    {
        public class CodeRow
        {
            public string code;
            public string desc;
            public bool used;
        }

        private static ZeusGiftcodeScr _instance;
        public static ZeusGiftcodeScr gI()
        {
            if (_instance == null) _instance = new ZeusGiftcodeScr();
            return _instance;
        }

        private int curTab = 0; // 0=Chung, 1=MTV, 2=Rieng
        private bool isActivated = false;
        private List<CodeRow> rows = new List<CodeRow>();
        private int selIdx = 0;
        private int scrollY = 0;
        private int maxScrollY = 0;
        private bool dragging = false;
        private int lastDragY = 0;

        public static void open()
        {
            ZeusUI.Load();
            gI().curTab = 0;
            gI().selIdx = 0;
            gI().scrollY = 0;
            sendLoadTab(0);
            gI().switchToMe();
        }

        private static void sendLoadTab(sbyte tab)
        {
            Message m = null;
            try
            {
                m = new Message((sbyte)117);
                m.writer().writeByte(0);
                m.writer().writeByte(tab);
                Session_ME.gI().sendMessage(m);
            }
            catch (Exception) { }
            finally { if (m != null) m.cleanup(); }
        }

        private static void sendRedeem(sbyte tab, string code)
        {
            Message m = null;
            try
            {
                m = new Message((sbyte)117);
                m.writer().writeByte(1);
                m.writer().writeByte(tab);
                m.writer().writeUTF(code ?? "");
                Session_ME.gI().sendMessage(m);
            }
            catch (Exception) { }
            finally { if (m != null) m.cleanup(); }
        }

        public static void handleMessage(Message msg)
        {
            try
            {
                ZeusUI.Load();
                ZeusGiftcodeScr s = gI();
                sbyte sub = msg.reader().readByte();
                if (sub == 0)
                {
                    s.curTab = msg.reader().readByte();
                    s.isActivated = msg.reader().readBoolean();
                    int cnt = msg.reader().readUnsignedByte();
                    s.rows.Clear();
                    for (int i = 0; i < cnt; i++)
                    {
                        CodeRow cr = new CodeRow();
                        cr.code = msg.reader().readUTF();
                        cr.desc = msg.reader().readUTF();
                        cr.used = msg.reader().readBoolean();
                        s.rows.Add(cr);
                    }
                    if (s.selIdx >= s.rows.Count) s.selIdx = 0;
                    s.scrollY = 0;
                }
            }
            catch (Exception) { }
        }

        public void onChatFromMe(string text, string to)
        {
            ChatTextField.gI().isShow = false;
            if (!string.IsNullOrEmpty(text))
            {
                sendRedeem((sbyte)curTab, text.Trim());
            }
        }

        public void onCancelChat()
        {
            ChatTextField.gI().isShow = false;
        }

        public override void update()
        {
            GameScr.gI().update();
            if (ChatTextField.gI().isShow)
            {
                ChatTextField.gI().update();
                return;
            }
            int pw = 440, ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;
            int lx = px + 40, ly = py + 72, lw = 360, lh = 114;
            if (GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(lx, ly, lw, lh))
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
            ZeusUI.DrawDragonFrame(g, false, px, py, "TRUNG TÂM GIFTCODE", "NRONATS");

            string[] tNames = new string[] { "Code Chung", "Code MTV", "Code Riêng (Top)" };
            for (int i = 0; i < 3; i++)
            {
                ZeusUI.DrawDragonBtn(g, px + 52 + i * 114, py + 47, 110, 19, curTab == i ? 1 : 0, tNames[i]);
            }

            int lx = px + 52, ly = py + 70, lw = 338, lh = 122;
            g.setColor(0x142225); g.fillRect(lx, ly, lw, lh);
            g.setColor(0xC99945); g.drawRect(lx, ly, lw, lh);

            if (rows.Count == 0)
            {
                string emptyMsg = (curTab == 2)
                    ? "Chưa có Code Riêng (Quà Đua Top sẽ tự gửi về đây)!"
                    : "Hiện chưa có mã công khai nào. Bấm NHẬP MÃ ẨN bên dưới!";
                mFont.tahoma_7b_yellow.drawString(g, emptyMsg, lx + lw / 2, ly + 52, mFont.CENTER);
            }
            else
            {
                int itemH = 26;
                int totalH = rows.Count * itemH + 6;
                maxScrollY = System.Math.Max(0, totalH - (lh - 8));
                if (scrollY > maxScrollY) scrollY = maxScrollY;

                g.setClip(lx + 3, ly + 3, lw - 12, lh - 6);
                for (int i = 0; i < rows.Count; i++)
                {
                    int ry = ly + 5 + i * itemH - scrollY;
                    if (ry < ly - itemH || ry > ly + lh) continue;
                    CodeRow cr = rows[i];
                    // Parchment code row (salmon highlight when selected)
                    g.setColor(0x1C150E); g.fillRect(lx + 6, ry, lw - 20, 22);
                    g.setColor(i == selIdx ? 0xD92B18 : 0xC99945); g.fillRect(lx + 7, ry + 1, lw - 22, 20);
                    g.setColor(i == selIdx ? 0xFBD2C2 : 0xF7E8C8); g.fillRect(lx + 8, ry + 2, lw - 24, 18);
                    mFont.tahoma_7b_dark.drawString(g, cr.code, lx + 14, ry + 6, mFont.LEFT);
                    string dsc = cr.desc ?? "";
                    if (dsc.Length > 26) dsc = dsc.Substring(0, 25) + "..";
                    mFont.tahoma_7.drawString(g, dsc, lx + 112, ry + 6, mFont.LEFT);
                    ZeusUI.DrawDragonBtn(g, lx + lw - 76, ry + 3, 58, 16, cr.used ? 2 : 1, cr.used ? "Đã nhận" : "Nhận");
                }
                g.setClip(0, 0, GameCanvas.w, GameCanvas.h);

                if (maxScrollY > 0)
                {
                    g.setColor(0x2B3A3E); g.fillRect(lx + lw - 7, ly + 4, 4, lh - 8);
                    int th = System.Math.Max(16, (lh - 8) * (lh - 8) / System.Math.Max(1, totalH));
                    int ty = ly + 4 + (int)((lh - 8 - th) * (float)scrollY / maxScrollY);
                    g.setColor(0xE8B43C); g.fillRect(lx + lw - 7, ty, 4, th);
                }
            }

            ZeusUI.DrawDragonBtn(g, px + 88, py + 198, 124, 23, 1, "NHẬN CODE CHỌN");
            ZeusUI.DrawDragonBtn(g, px + 228, py + 198, 124, 23, 0, "NHẬP MÃ ẨN");

            if (ChatTextField.gI().isShow) ChatTextField.gI().paint(g);
            if (GameScr.info1 != null) GameScr.info1.paint(g);
        }

        public override void updateKey()
        {
            if (ChatTextField.gI().isShow)
            {
                ChatTextField.gI().updateKey();
                return;
            }
            if (!GameCanvas.isPointerJustRelease) return;
            int pw = 440, ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;

            if (GameCanvas.isPointerHoldIn(px + 378, py + 8, 50, 50))
            {
                GameCanvas.isPointerJustRelease = false;
                GameScr.gI().switchToMe();
                return;
            }

            for (int i = 0; i < 3; i++)
            {
                if (GameCanvas.isPointerHoldIn(px + 52 + i * 114, py + 47, 110, 19))
                {
                    GameCanvas.isPointerJustRelease = false;
                    curTab = i; selIdx = 0; scrollY = 0;
                    sendLoadTab((sbyte)i);
                    return;
                }
            }

            int lx = px + 52, ly = py + 70, lw = 338, lh = 122;
            if (GameCanvas.isPointerHoldIn(lx, ly, lw, lh))
            {
                int idx = (GameCanvas.py - (ly + 5) + scrollY) / 26;
                if (idx >= 0 && idx < rows.Count)
                {
                    selIdx = idx;
                    GameCanvas.isPointerJustRelease = false;
                    return;
                }
            }

            if (GameCanvas.isPointerHoldIn(px + 88, py + 198, 124, 23))
            {
                GameCanvas.isPointerJustRelease = false;
                if (rows.Count > 0 && selIdx >= 0 && selIdx < rows.Count)
                    sendRedeem((sbyte)curTab, rows[selIdx].code);
                return;
            }

            if (GameCanvas.isPointerHoldIn(px + 228, py + 198, 124, 23))
            {
                GameCanvas.isPointerJustRelease = false;
                ChatTextField.gI().strChat = "Nhập mã Giftcode";
                ChatTextField.gI().tfChat.name = "Nhập mã...";
                ChatTextField.gI().startChat2(this, string.Empty);
                return;
            }
        }
    }

    // ==================== BẢNG XẾP HẠNG & ĐUA TOP (118) ====================
    public class ZeusBxhScr : mScreen
    {
        public class BoardItem { public int id; public string title; public bool isRacing; }
        public class RankItem { public string name; public string valStr; }

        private static ZeusBxhScr _instance;
        public static ZeusBxhScr gI()
        {
            if (_instance == null) _instance = new ZeusBxhScr();
            return _instance;
        }

        private List<BoardItem> boards = new List<BoardItem>();
        private List<RankItem> ranks = new List<RankItem>();
        private int selBoardIdx = 0;
        private bool curIsRacing = false;
        private bool curIsRewarded = false;
        private bool isAdmin = false;
        private string timeText = "";
        private string rewardNote = "";
        private string toastMsg = "";
        private long toastUntilMs = 0;

        public static void open()
        {
            ZeusUI.Load();
            gI().selBoardIdx = 0;
            sendLoadBoard(0);
            gI().switchToMe();
        }

        private static void sendLoadBoard(sbyte idx)
        {
            Message m = null;
            try
            {
                m = new Message((sbyte)118);
                m.writer().writeByte(0);
                m.writer().writeByte(idx);
                Session_ME.gI().sendMessage(m);
            }
            catch (Exception) { }
            finally { if (m != null) m.cleanup(); }
        }

        private static void sendDistribute(int boardId)
        {
            Message m = null;
            try
            {
                m = new Message((sbyte)118);
                m.writer().writeByte(1);
                m.writer().writeInt(boardId);
                Session_ME.gI().sendMessage(m);
            }
            catch (Exception) { }
            finally { if (m != null) m.cleanup(); }
        }

        public static void handleMessage(Message msg)
        {
            try
            {
                ZeusUI.Load();
                ZeusBxhScr s = gI();
                sbyte sub = msg.reader().readByte();
                if (sub == 0)
                {
                    int bCnt = msg.reader().readUnsignedByte();
                    s.selBoardIdx = msg.reader().readByte();
                    s.boards.Clear();
                    for (int i = 0; i < bCnt; i++)
                    {
                        BoardItem bi = new BoardItem();
                        bi.id = msg.reader().readInt();
                        bi.title = msg.reader().readUTF();
                        bi.isRacing = msg.reader().readBoolean();
                        s.boards.Add(bi);
                    }
                    s.curIsRacing = msg.reader().readBoolean();
                    s.curIsRewarded = msg.reader().readBoolean();
                    s.isAdmin = msg.reader().readBoolean();
                    s.timeText = msg.reader().readUTF();
                    s.rewardNote = msg.reader().readUTF();
                    string t = msg.reader().readUTF();
                    if (!string.IsNullOrEmpty(t))
                    {
                        s.toastMsg = t;
                        s.toastUntilMs = mSystem.currentTimeMillis() + 3800;
                    }
                    int rCnt = msg.reader().readUnsignedByte();
                    s.ranks.Clear();
                    for (int i = 0; i < rCnt; i++)
                    {
                        RankItem ri = new RankItem();
                        ri.name = msg.reader().readUTF();
                        ri.valStr = msg.reader().readUTF();
                        s.ranks.Add(ri);
                    }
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
            ZeusUI.DrawDragonFrame(g, true, px, py, "BẢNG XẾP HẠNG & ĐUA TOP", "NRONATS");

            // Left Column: List of BXH Boards
            int lx = px + 46, ly = py + 64, lw = 114;
            for (int i = 0; i < boards.Count && i < 7; i++)
            {
                BoardItem bi = boards[i];
                int by = ly + i * 22;
                string lbl = (bi.isRacing ? "[ĐUA] " : "") + bi.title;
                if (lbl.Length > 16) lbl = lbl.Substring(0, 15) + "..";
                ZeusUI.DrawDragonBtn(g, lx, by, lw, 19, i == selBoardIdx ? 1 : 0, lbl);
            }

            // Right Column: Crimson Banner + Header + Parchment Leaderboard Rows
            int rx = px + 172, ry = py + 64, rw = 222, rh = 156;
            // Top Crimson Race Banner
            g.setColor(0x1B140C); g.fillRect(rx, ry, rw, 27);
            g.setColor(0xE8B43C); g.fillRect(rx + 1, ry + 1, rw - 2, 25);
            g.setColor(curIsRacing ? 0xB52716 : 0x224149); g.fillRect(rx + 2, ry + 2, rw - 4, 23);
            mFont.tahoma_7b_white.drawString(g, timeText, rx + rw / 2, ry + 4, mFont.CENTER);
            string rn = rewardNote ?? "";
            if (rn.Length > 36) rn = rn.Substring(0, 35) + "..";
            mFont.tahoma_7b_yellow.drawString(g, rn, rx + rw / 2, ry + 15, mFont.CENTER);

            // Dark Teal Table Header
            int hy = ry + 30;
            g.setColor(0x223B3F); g.fillRect(rx, hy, rw, 13);
            g.setColor(0x88A0A4); g.drawRect(rx, hy, rw - 1, 12);
            mFont.tahoma_7b_white.drawString(g, "HẠNG", rx + 18, hy + 2, mFont.CENTER);
            mFont.tahoma_7b_white.drawString(g, "NHÂN VẬT", rx + 82, hy + 2, mFont.CENTER);
            mFont.tahoma_7b_white.drawString(g, "CHỈ SỐ", rx + rw - 10, hy + 2, mFont.RIGHT);

            int listY = hy + 15;
            if (ranks.Count == 0)
            {
                mFont.tahoma_7b_yellow.drawString(g, "Chưa có dữ liệu xếp hạng.", rx + rw / 2, listY + 36, mFont.CENTER);
            }
            else
            {
                int maxShow = (isAdmin && curIsRacing && !curIsRewarded) ? 6 : 7;
                for (int i = 0; i < ranks.Count && i < maxShow; i++)
                {
                    int rowY = listY + i * 14;
                    g.setColor(0x1B140C); g.fillRect(rx, rowY, rw, 13);
                    g.setColor(i == 0 ? 0xF8BFA8 : 0xF5E5C5); g.fillRect(rx + 1, rowY + 1, rw - 2, 11);
                    // Rank medal pill
                    if (i < 3)
                    {
                        g.setColor(i == 0 ? 0xD49B1A : (i == 1 ? 0x8F9BA6 : 0xB86B2B));
                        g.fillRect(rx + 6, rowY + 2, 18, 9);
                        mFont.tahoma_7b_white.drawString(g, "" + (i + 1), rx + 15, rowY + 1, mFont.CENTER);
                    }
                    else
                    {
                        mFont.tahoma_7b_dark.drawString(g, "" + (i + 1), rx + 15, rowY + 1, mFont.CENTER);
                    }
                    mFont.tahoma_7b_dark.drawString(g, ranks[i].name, rx + 30, rowY + 1, mFont.LEFT);
                    mFont.tahoma_7b_dark.drawString(g, ranks[i].valStr, rx + rw - 6, rowY + 1, mFont.RIGHT);
                }
            }

            if (isAdmin && curIsRacing && !curIsRewarded && selBoardIdx < boards.Count)
            {
                ZeusUI.DrawDragonBtn(g, rx + rw / 2 - 62, ry + rh - 22, 124, 21, 1, "TRAO THƯỞNG TOP");
            }
            else if (curIsRacing && curIsRewarded)
            {
                mFont.tahoma_7b_yellow.drawString(g, "★ Đã phát Code Riêng Top 1-3 ★", rx + rw / 2, ry + rh - 14, mFont.CENTER);
            }

            if (mSystem.currentTimeMillis() < toastUntilMs && !string.IsNullOrEmpty(toastMsg))
            {
                ZeusUI.DrawDragonBtn(g, px + 56, py + 224, pw - 112, 17, 1, toastMsg);
            }
            if (GameScr.info1 != null) GameScr.info1.paint(g);
        }

        public override void updateKey()
        {
            if (!GameCanvas.isPointerJustRelease) return;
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
            for (int i = 0; i < boards.Count && i < 7; i++)
            {
                if (GameCanvas.isPointerHoldIn(lx, ly + i * 22, lw, 19))
                {
                    GameCanvas.isPointerJustRelease = false;
                    selBoardIdx = i;
                    sendLoadBoard((sbyte)i);
                    return;
                }
            }

            int rx = px + 172, ry = py + 64, rw = 222, rh = 156;
            if (isAdmin && curIsRacing && !curIsRewarded && selBoardIdx < boards.Count
                && GameCanvas.isPointerHoldIn(rx + rw / 2 - 62, ry + rh - 22, 124, 22))
            {
                GameCanvas.isPointerJustRelease = false;
                sendDistribute(boards[selBoardIdx].id);
                return;
            }
        }
    }
}

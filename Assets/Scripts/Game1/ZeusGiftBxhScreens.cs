using System;
using System.Collections.Generic;

namespace Game1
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
            ZeusUI.DrawPanelBg(g, ZeusUI.bgBangTin, px, py, pw, ph);

            mFont.tahoma_7b_yellow.drawString(g, "TRUNG TÂM GIFTCODE", px + pw / 2, py + 20, mFont.CENTER);

            // 3 Tabs: Code Chung | Code MTV | Code Riêng
            string[] tNames = new string[] { "Code Chung", "Code MTV", "Code Riêng (Top)" };
            for (int i = 0; i < 3; i++)
            {
                int tx = px + 42 + i * 120;
                g.setColor(curTab == i ? 0xD35400 : 0x16243B);
                g.fillRect(tx, py + 45, 114, 21);
                g.setColor(curTab == i ? 0xF1C40F : 0x3B5275);
                g.drawRect(tx, py + 45, 114, 21);
                mFont.tahoma_7b_white.drawString(g, tNames[i], tx + 57, py + 50, mFont.CENTER);
            }

            // Code List Box
            int lx = px + 40, ly = py + 72, lw = 360, lh = 114;
            ZeusUI.DrawHudBox(g, lx, ly, lw, lh, 0xD4AF37);

            if (rows.Count == 0)
            {
                string emptyMsg = (curTab == 2)
                    ? "Chưa có Code Riêng (Quà Đua Top sẽ tự gửi về đây)!"
                    : "Hiện chưa có mã công khai nào. Bấm NHẬP MÃ ẨN bên dưới!";
                mFont.tahoma_7_white.drawString(g, emptyMsg, lx + lw / 2, ly + 48, mFont.CENTER);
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
                    g.setColor(i == selIdx ? 0x1F3654 : 0x111C30);
                    g.fillRect(lx + 6, ry, lw - 20, 22);
                    g.setColor(i == selIdx ? 0x00F0FF : 0x3B5275);
                    g.drawRect(lx + 6, ry, lw - 20, 22);
                    mFont.tahoma_7b_yellow.drawString(g, cr.code, lx + 14, ry + 5, mFont.LEFT);
                    mFont.tahoma_7_white.drawString(g, cr.desc, lx + 140, ry + 5, mFont.LEFT);
                    string st = cr.used ? "[Đã nhận]" : "[Chưa nhận]";
                    mFont.tahoma_7b_white.drawString(g, st, lx + lw - 18, ry + 5, mFont.RIGHT);
                }
                g.setClip(0, 0, GameCanvas.w, GameCanvas.h);

                if (maxScrollY > 0)
                {
                    g.setColor(0x16243B); g.fillRect(lx + lw - 7, ly + 4, 4, lh - 8);
                    int th = System.Math.Max(16, (lh - 8) * (lh - 8) / System.Math.Max(1, totalH));
                    int ty = ly + 4 + (int)((lh - 8 - th) * (float)scrollY / maxScrollY);
                    g.setColor(0xF1C40F); g.fillRect(lx + lw - 7, ty, 4, th);
                }
            }

            // Bottom Action Buttons: NHẬN CODE ĐANG CHỌN | NHẬP MÃ ẨN (gõ tay)
            ZeusUI.DrawBtn(g, ZeusUI.btnGold, px + 88, py + 195, 112, 24, "NHẬN CODE CHỌN");
            ZeusUI.DrawBtn(g, ZeusUI.btnRed, px + 240, py + 195, 112, 24, "NHẬP MÃ ẨN");

            if (ChatTextField.gI().isShow) ChatTextField.gI().paint(g);
        }

        public override void updateKey()
        { if (ChatPopup.serverChatPopUp != null) { ChatPopup.serverChatPopUp.updateKey(); if (GameCanvas.isPointerJustRelease) { if (ChatPopup.serverChatPopUp.cmdNextLine != null) ChatPopup.serverChatPopUp.cmdNextLine.performAction(); else ChatPopup.serverChatPopUp = null; GameCanvas.isPointerJustRelease = false; } return; } if (ChatPopup.currChatPopup != null) { ChatPopup.currChatPopup.updateKey(); if (GameCanvas.isPointerJustRelease) { if (ChatPopup.currChatPopup.cmdNextLine != null) ChatPopup.currChatPopup.cmdNextLine.performAction(); else ChatPopup.currChatPopup = null; GameCanvas.isPointerJustRelease = false; } return; }
            if (ChatTextField.gI().isShow)
            {
                ChatTextField.gI().updateKey();
                return;
            }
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

            // 3 Tabs
            for (int i = 0; i < 3; i++)
            {
                if (GameCanvas.isPointerHoldIn(px + 42 + i * 120, py + 45, 114, 21))
                {
                    GameCanvas.isPointerJustRelease = false;
                    curTab = i;
                    selIdx = 0;
                    scrollY = 0;
                    sendLoadTab((sbyte)i);
                    return;
                }
            }

            // Select code row
            int lx = px + 40, ly = py + 72, lw = 360, lh = 114;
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

            // Claim selected code
            if (GameCanvas.isPointerHoldIn(px + 88, py + 195, 112, 26))
            {
                GameCanvas.isPointerJustRelease = false;
                if (rows.Count > 0 && selIdx >= 0 && selIdx < rows.Count)
                {
                    sendRedeem((sbyte)curTab, rows[selIdx].code);
                }
                return;
            }

            // Manual hidden code input
            if (GameCanvas.isPointerHoldIn(px + 240, py + 195, 112, 26))
            {
                GameCanvas.isPointerJustRelease = false;
                ChatTextField.gI().strChat = "Nhập mã Giftcode";
                ChatTextField.gI().tfChat.name = "Nhập mã code (kể cả code ẩn)";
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
            ZeusUI.DrawPanelBg(g, ZeusUI.bgBangTin, px, py, pw, ph);

            mFont.tahoma_7b_yellow.drawString(g, "BẢNG XẾP HẠNG & ĐUA TOP", px + pw / 2, py + 20, mFont.CENTER);

            // Left Column: List of BXH Boards (with [ĐUA] badge for is_racing=1)
            int lx = px + 36, ly = py + 45, lw = 128, lh = 178;
            ZeusUI.DrawHudBox(g, lx, ly, lw, lh, 0xD4AF37);
            for (int i = 0; i < boards.Count && i < 7; i++)
            {
                BoardItem bi = boards[i];
                int by = ly + 6 + i * 24;
                g.setColor(i == selBoardIdx ? (bi.isRacing ? 0xB02A2A : 0x245580) : 0x16243B);
                g.fillRect(lx + 4, by, lw - 8, 20);
                g.setColor(bi.isRacing ? 0xFF5252 : (i == selBoardIdx ? 0xF1C40F : 0x3B5275));
                g.drawRect(lx + 4, by, lw - 8, 20);
                string lbl = (bi.isRacing ? "[ĐUA] " : "") + bi.title;
                if (lbl.Length > 18) lbl = lbl.Substring(0, 17) + "..";
                mFont.tahoma_7b_white.drawString(g, lbl, lx + lw / 2, by + 5, mFont.CENTER);
            }

            // Right Panel: Time/Reward Banner + Top 10 List
            int rx = px + 170, ry = py + 45, rw = 234, rh = 178;
            ZeusUI.DrawHudBox(g, rx, ry, rw, rh, curIsRacing ? 0xFF5252 : 0xD4AF37);

            // Top Info Banner
            g.setColor(curIsRacing ? 0x3B1218 : 0x142238);
            g.fillRect(rx + 4, ry + 4, rw - 8, 30);
            mFont.tahoma_7b_yellow.drawString(g, timeText, rx + rw / 2, ry + 7, mFont.CENTER);
            string rn = rewardNote ?? "";
            if (rn.Length > 38) rn = rn.Substring(0, 38) + "..";
            mFont.tahoma_7_white.drawString(g, rn, rx + rw / 2, ry + 20, mFont.CENTER);

            // Top 10 Rows
            int listY = ry + 38;
            if (ranks.Count == 0)
            {
                mFont.tahoma_7_white.drawString(g, "Chưa có dữ liệu xếp hạng.", rx + rw / 2, listY + 45, mFont.CENTER);
            }
            else
            {
                int maxShow = (isAdmin && curIsRacing && !curIsRewarded) ? 7 : 9;
                for (int i = 0; i < ranks.Count && i < maxShow; i++)
                {
                    int rowY = listY + i * 14;
                    mFont fName = (i == 0) ? mFont.tahoma_7b_yellow : (i <= 2 ? mFont.tahoma_7b_white : mFont.tahoma_7_white);
                    fName.drawString(g, "#" + (i + 1) + " " + ranks[i].name, rx + 10, rowY, mFont.LEFT);
                    mFont.tahoma_7b_yellow.drawString(g, ranks[i].valStr, rx + rw - 10, rowY, mFont.RIGHT);
                }
            }

            // Admin 1-Click Top Reward Distribution Button -> Sends private giftcode to Top 1-3!
            if (isAdmin && curIsRacing && !curIsRewarded && selBoardIdx < boards.Count)
            {
                ZeusUI.DrawBtn(g, ZeusUI.btnRed, rx + rw / 2 - 56, ry + rh - 28, 112, 24, "TRAO THƯỞNG TOP");
            }
            else if (curIsRacing && curIsRewarded)
            {
                mFont.tahoma_7b_yellow.drawString(g, "★ Đã phát Code Riêng cho Top 1-3 ★", rx + rw / 2, ry + rh - 16, mFont.CENTER);
            }

            if (mSystem.currentTimeMillis() < toastUntilMs && !string.IsNullOrEmpty(toastMsg))
            {
                ZeusUI.DrawHudBox(g, px + 46, py + 226, pw - 92, 16, 0xF1C40F);
                mFont.tahoma_7b_yellow.drawString(g, toastMsg, px + pw / 2, py + 229, mFont.CENTER);
            }
        }

        public override void updateKey()
        { if (ChatPopup.serverChatPopUp != null) { ChatPopup.serverChatPopUp.updateKey(); if (GameCanvas.isPointerJustRelease) { if (ChatPopup.serverChatPopUp.cmdNextLine != null) ChatPopup.serverChatPopUp.cmdNextLine.performAction(); else ChatPopup.serverChatPopUp = null; GameCanvas.isPointerJustRelease = false; } return; } if (ChatPopup.currChatPopup != null) { ChatPopup.currChatPopup.updateKey(); if (GameCanvas.isPointerJustRelease) { if (ChatPopup.currChatPopup.cmdNextLine != null) ChatPopup.currChatPopup.cmdNextLine.performAction(); else ChatPopup.currChatPopup = null; GameCanvas.isPointerJustRelease = false; } return; }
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

            int lx = px + 36, ly = py + 45, lw = 128;
            for (int i = 0; i < boards.Count && i < 7; i++)
            {
                if (GameCanvas.isPointerHoldIn(lx + 4, ly + 6 + i * 24, lw - 8, 20))
                {
                    GameCanvas.isPointerJustRelease = false;
                    selBoardIdx = i;
                    sendLoadBoard((sbyte)i);
                    return;
                }
            }

            int rx = px + 170, ry = py + 45, rw = 234, rh = 178;
            if (isAdmin && curIsRacing && !curIsRewarded && selBoardIdx < boards.Count
                && GameCanvas.isPointerHoldIn(rx + rw / 2 - 56, ry + rh - 28, 112, 26))
            {
                GameCanvas.isPointerJustRelease = false;
                sendDistribute(boards[selBoardIdx].id);
                return;
            }
        }
    }
}

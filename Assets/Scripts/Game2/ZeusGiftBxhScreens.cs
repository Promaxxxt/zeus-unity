using System;
using System.Collections.Generic;

namespace Game2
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
                    ZeusUI.DrawDragonBtn(g, lx + lw - 76, ry + 3, 58, 16, cr.used ? 0 : 1, cr.used ? "Đã nhận" : "Nhận");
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

            // [ZEUS_GIFTCODE_ROW_CLAIM] Chỉ giữ nút NHẬP MÃ ẨN ở dưới, bấm trực tiếp nút Nhận ở từng dòng code
            ZeusUI.DrawDragonBtn(g, px + (pw - 144) / 2, py + 198, 144, 23, 0, "NHẬP MÃ ẨN");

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
            if (!ZeusUI.IsTap()) return;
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
                    int btnX = lx + lw - 76;
                    if (GameCanvas.px >= btnX - 4 && GameCanvas.px <= btnX + 62)
                    {
                        ZeusSfx.PlayClick();
                        if (!rows[idx].used)
                        {
                            sendRedeem((sbyte)curTab, rows[idx].code);
                        }
                        else
                        {
                            GameScr.info1.addInfo("Bạn đã nhận mã này rồi!", 0);
                        }
                    }
                    return;
                }
            }

            if (GameCanvas.isPointerHoldIn(px + (pw - 144) / 2, py + 198, 144, 23))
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
    public class ZeusBxhScr : mScreen, IChatable
    {
        public class BoardItem { public int id; public string title; public bool isRacing; }
        public class RankItem { public string name; public string valStr; }
        public class RewardOpt { public short id; public int param; public string text; }
        public class RewardItem { public short id; public string name; public int qty; public List<RewardOpt> opts = new List<RewardOpt>(); }
        public class RankReward { public int rank; public List<RewardItem> items = new List<RewardItem>(); }

        private static ZeusBxhScr _instance;
        public static ZeusBxhScr gI()
        {
            if (_instance == null) _instance = new ZeusBxhScr();
            return _instance;
        }

        private List<BoardItem> boards = new List<BoardItem>();
        private List<RankItem> ranks = new List<RankItem>();
        private int selBoardIdx = 0;
        private int rankPage = 0;
        private int boardPage = 0;
        private bool curIsRacing = false;
        private bool curIsRewarded = false;
        private bool isAdmin = false;
        private string timeText = "";
        private string rewardNote = "";
        private string toastMsg = "";
        private long toastUntilMs = 0;

        // Modal Xem Phần Thưởng (sub 2)
        private bool rewardModalOpen = false;
        private int rewardBoardId = 0;
        private string rewardBoardTitle = "";
        private int rewardMaxRank = 5;
        private int rewardSelRank = 1;
        private int rewardItemPage = 0;
        private RewardItem rewardDetailItem = null;
        private List<RankReward> rewardRanks = new List<RankReward>();

        // Modal Admin Cài Đặt Đua Top (sub 3)
        private bool adminModalOpen = false;
        private bool admRacing = true;
        private int admMaxRank = 5;
        private bool admResetRewarded = true;
        private string admStartStr = "2026-12-02 00:00";
        private string admEndStr = "2026-12-09 23:59";
        private int admEditRank = 1;
        private Dictionary<int, List<RewardItem>> admRewards = new Dictionary<int, List<RewardItem>>();
        private int chatInputMode = 0; // 1=start, 2=end, 3=add item

        public static void open()
        {
            ZeusUI.Load();
            ZeusBxhScr s = gI();
            s.selBoardIdx = 0;
            s.rankPage = 0;
            s.boardPage = 0;
            s.rewardModalOpen = false;
            s.rewardDetailItem = null;
            s.adminModalOpen = false;
            sendLoadBoard(0);
            s.switchToMe();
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

        private static void sendLoadRewards(int boardId)
        {
            Message m = null;
            try
            {
                m = new Message((sbyte)118);
                m.writer().writeByte(2);
                m.writer().writeInt(boardId);
                Session_ME.gI().sendMessage(m);
            }
            catch (Exception) { }
            finally { if (m != null) m.cleanup(); }
        }

        private void sendAdminSaveConfig()
        {
            if (selBoardIdx < 0 || selBoardIdx >= boards.Count) return;
            Message m = null;
            try
            {
                m = new Message((sbyte)118);
                m.writer().writeByte(3);
                m.writer().writeInt(boards[selBoardIdx].id);
                m.writer().writeByte((sbyte)(admRacing ? 1 : 0));
                m.writer().writeUTF(admStartStr ?? "");
                m.writer().writeUTF(admEndStr ?? "");
                m.writer().writeByte((sbyte)admMaxRank);
                m.writer().writeByte((sbyte)(admResetRewarded ? 1 : 0));
                m.writer().writeByte((sbyte)admMaxRank);
                for (int r = 1; r <= admMaxRank; r++)
                {
                    m.writer().writeByte((sbyte)r);
                    m.writer().writeUTF(BuildRewardJson(admRewards.ContainsKey(r) ? admRewards[r] : null));
                }
                Session_ME.gI().sendMessage(m);
                adminModalOpen = false;
                toastMsg = "Đang đồng bộ Đua Top lên SQL...";
                toastUntilMs = mSystem.currentTimeMillis() + 3000;
            }
            catch (Exception) { }
            finally { if (m != null) m.cleanup(); }
        }

        private static string BuildRewardJson(List<RewardItem> list)
        {
            if (list == null || list.Count == 0) return "[]";
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append("[");
            for (int i = 0; i < list.Count; i++)
            {
                RewardItem it = list[i];
                if (i > 0) sb.Append(",");
                sb.Append("{\"id\":").Append(it.id).Append(",\"quantity\":").Append(System.Math.Max(1, it.qty)).Append(",\"options\":[");
                for (int k = 0; k < it.opts.Count; k++)
                {
                    if (k > 0) sb.Append(",");
                    sb.Append("[").Append(it.opts[k].id).Append(",").Append(it.opts[k].param).Append("]");
                }
                sb.Append("]}");
            }
            sb.Append("]");
            return sb.ToString();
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
                    s.selBoardIdx = msg.reader().readUnsignedByte();
                    s.boardPage = s.selBoardIdx / 6;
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
                    s.rankPage = 0;
                    s.ranks.Clear();
                    for (int i = 0; i < rCnt; i++)
                    {
                        RankItem ri = new RankItem();
                        ri.name = msg.reader().readUTF();
                        ri.valStr = msg.reader().readUTF();
                        s.ranks.Add(ri);
                    }
                }
                else if (sub == 2)
                {
                    s.rewardBoardId = msg.reader().readInt();
                    s.rewardBoardTitle = msg.reader().readUTF();
                    s.rewardMaxRank = msg.reader().readUnsignedByte();
                    s.rewardRanks.Clear();
                    for (int r = 0; r < s.rewardMaxRank; r++)
                    {
                        RankReward rr = new RankReward();
                        rr.rank = msg.reader().readUnsignedByte();
                        int ic = msg.reader().readUnsignedByte();
                        for (int i = 0; i < ic; i++)
                        {
                            RewardItem ri = new RewardItem();
                            ri.id = msg.reader().readShort();
                            ri.name = msg.reader().readUTF();
                            ri.qty = msg.reader().readInt();
                            int oc = msg.reader().readUnsignedByte();
                            for (int k = 0; k < oc; k++)
                            {
                                RewardOpt ro = new RewardOpt();
                                ro.id = msg.reader().readShort();
                                ro.param = msg.reader().readInt();
                                ro.text = msg.reader().readUTF();
                                ri.opts.Add(ro);
                            }
                            rr.items.Add(ri);
                        }
                        s.rewardRanks.Add(rr);
                    }
                    s.rewardSelRank = 1;
                    s.rewardItemPage = 0;
                    if (!s.adminModalOpen)
                    {
                        s.rewardModalOpen = true;
                    }
                    else
                    {
                        s.admMaxRank = System.Math.Max(1, System.Math.Min(10, s.rewardMaxRank));
                        s.admRewards.Clear();
                        for (int i = 0; i < s.rewardRanks.Count; i++)
                        {
                            s.admRewards[s.rewardRanks[i].rank] = new List<RewardItem>(s.rewardRanks[i].items);
                        }
                    }
                }
            }
            catch (Exception) { }
        }

        private void openChatInput(int mode, string title)
        {
            chatInputMode = mode;
            ChatTextField.gI().strChat = title;
            ChatTextField.gI().tfChat.name = title;
            ChatTextField.gI().isShow = true;
            ChatTextField.gI().startChat2(this, string.Empty);
        }

        public void onChatFromMe(string text, string to)
        {
            ChatTextField.gI().isShow = false;
            if (string.IsNullOrEmpty(text)) return;
            string t = text.Trim();
            if (chatInputMode == 1) { admStartStr = t; }
            else if (chatInputMode == 2) { admEndStr = t; }
            else if (chatInputMode == 3)
            {
                // Format: id,sl hoặc id,sl,opt1:val1,opt2:val2
                try
                {
                    string[] parts = t.Split(',');
                    if (parts.Length >= 2)
                    {
                        RewardItem ri = new RewardItem();
                        ri.id = short.Parse(parts[0].Trim());
                        ri.qty = System.Math.Max(1, int.Parse(parts[1].Trim()));
                        ri.name = ZeusUI.ItemName(ri.id);
                        for (int k = 2; k < parts.Length; k++)
                        {
                            string[] kv = parts[k].Trim().Split(':');
                            if (kv.Length == 2)
                            {
                                RewardOpt ro = new RewardOpt();
                                ro.id = short.Parse(kv[0].Trim());
                                ro.param = int.Parse(kv[1].Trim());
                                ro.text = new ItemOption(ro.id, ro.param).getOptionString().Replace("$", "");
                                ri.opts.Add(ro);
                            }
                        }
                        if (!admRewards.ContainsKey(admEditRank)) admRewards[admEditRank] = new List<RewardItem>();
                        admRewards[admEditRank].Add(ri);
                    }
                }
                catch (Exception)
                {
                    toastMsg = "Sai cú pháp! Nhập: id,sl hoặc id,sl,opt:val";
                    toastUntilMs = mSystem.currentTimeMillis() + 3500;
                }
            }
            chatInputMode = 0;
        }

        public void onCancelChat()
        {
            ChatTextField.gI().isShow = false;
            chatInputMode = 0;
        }

        public override void update()
        {
            GameScr.gI().update();
            if (ChatTextField.gI().isShow) ChatTextField.gI().update();
        }

        public override void paint(mGraphics g)
        {
            GameScr.gI().paint(g);
            int pw = 440, ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;
            string _selTitle = (selBoardIdx >= 0 && selBoardIdx < boards.Count)
                ? ((boards[selBoardIdx].isRacing ? "[ĐUA] " : "") + boards[selBoardIdx].title)
                : "NRONATS";
            ZeusUI.DrawDragonFrame(g, true, px, py, "BẢNG XẾP HẠNG & ĐUA TOP", _selTitle);

            // Left Column: Paginated List of BXH Boards
            int lx = px + 46, ly = py + 64, lw = 114;
            int bPerPage = 6;
            int totalBoardPages = System.Math.Max(1, (boards.Count + bPerPage - 1) / bPerPage);
            if (boardPage >= totalBoardPages) boardPage = totalBoardPages - 1;
            if (boardPage < 0) boardPage = 0;
            int bStart = boardPage * bPerPage;
            for (int slot = 0; slot < bPerPage && bStart + slot < boards.Count; slot++)
            {
                int i = bStart + slot;
                BoardItem bi = boards[i];
                int by = ly + slot * 22;
                string _st = bi.title ?? "";
                if (_st.StartsWith("Top ", System.StringComparison.OrdinalIgnoreCase)) _st = _st.Substring(4);
                string lbl = (bi.isRacing ? "★ " : "") + _st;
                if (lbl.Length > 19) lbl = lbl.Substring(0, 18) + "..";
                ZeusUI.DrawDragonBtn(g, lx, by, lw, 19, i == selBoardIdx ? 1 : 0, lbl);
            }
            int lBotY = py + 64 + 156 - 21;
            if (totalBoardPages > 1)
            {
                ZeusUI.DrawDragonBtn(g, lx, lBotY, 28, 18, 0, "<");
                mFont.tahoma_7b_yellow.drawString(g, (boardPage + 1) + "/" + totalBoardPages, lx + lw / 2, lBotY + 4, mFont.CENTER);
                ZeusUI.DrawDragonBtn(g, lx + lw - 28, lBotY, 28, 18, 0, ">");
            }

            // Right Column
            int rx = px + 172, ry = py + 64, rw = 222, rh = 156;
            // Top Banner + Nút THƯỞNG & Nút CÀI ĐẶT (Admin)
            g.setColor(0x1B140C); g.fillRect(rx, ry, rw, 27);
            g.setColor(0xE8B43C); g.fillRect(rx + 1, ry + 1, rw - 2, 25);
            g.setColor(curIsRacing ? 0xB52716 : 0x224149); g.fillRect(rx + 2, ry + 2, rw - 4, 23);
            int btnAreaW = isAdmin ? 96 : 52;
            string tt = timeText ?? "";
            if (tt.Length > (isAdmin ? 20 : 28)) tt = tt.Substring(0, (isAdmin ? 19 : 27)) + "..";
            mFont.tahoma_7b_white.drawString(g, tt, rx + 5, ry + 4, mFont.LEFT);
            string rn = rewardNote ?? "";
            if (rn.Length > (isAdmin ? 20 : 28)) rn = rn.Substring(0, (isAdmin ? 19 : 27)) + "..";
            mFont.tahoma_7b_yellow.drawString(g, rn, rx + 5, ry + 15, mFont.LEFT);
            if (isAdmin)
            {
                ZeusUI.DrawDragonBtn(g, rx + rw - 94, ry + 5, 44, 17, 4, "CÀI ĐẶT");
            }
            ZeusUI.DrawDragonBtn(g, rx + rw - 48, ry + 5, 45, 17, 2, "THƯỞNG");

            // Table Header
            int hy = ry + 30;
            g.setColor(0x223B3F); g.fillRect(rx, hy, rw, 13);
            g.setColor(0x88A0A4); g.drawRect(rx, hy, rw - 1, 12);
            mFont.tahoma_7b_white.drawString(g, "HẠNG", rx + 18, hy + 2, mFont.CENTER);
            mFont.tahoma_7b_white.drawString(g, "NHÂN VẬT", rx + 82, hy + 2, mFont.CENTER);
            mFont.tahoma_7b_white.drawString(g, "CHỈ SỐ", rx + rw - 10, hy + 2, mFont.RIGHT);

            int listY = hy + 15;
            int perPage = 6;
            int totalPages = System.Math.Max(1, (ranks.Count + perPage - 1) / perPage);
            if (rankPage >= totalPages) rankPage = totalPages - 1;
            if (rankPage < 0) rankPage = 0;

            if (ranks.Count == 0)
            {
                mFont.tahoma_7b_yellow.drawString(g, "Chưa có dữ liệu xếp hạng.", rx + rw / 2, listY + 36, mFont.CENTER);
            }
            else
            {
                int startIdx = rankPage * perPage;
                for (int row = 0; row < perPage && startIdx + row < ranks.Count; row++)
                {
                    int rankIdx = startIdx + row;
                    int rowY = listY + row * 14;
                    g.setColor(0x1B140C); g.fillRect(rx, rowY, rw, 13);
                    g.setColor(rankIdx == 0 ? 0xF8BFA8 : 0xF5E5C5); g.fillRect(rx + 1, rowY + 1, rw - 2, 11);
                    if (rankIdx < 3)
                    {
                        g.setColor(rankIdx == 0 ? 0xD49B1A : (rankIdx == 1 ? 0x8F9BA6 : 0xB86B2B));
                        g.fillRect(rx + 6, rowY + 2, 18, 9);
                        mFont.tahoma_7b_white.drawString(g, "" + (rankIdx + 1), rx + 15, rowY + 1, mFont.CENTER);
                    }
                    else
                    {
                        mFont.tahoma_7b_dark.drawString(g, "" + (rankIdx + 1), rx + 15, rowY + 1, mFont.CENTER);
                    }
                    mFont.tahoma_7b_dark.drawString(g, ranks[rankIdx].name, rx + 30, rowY + 1, mFont.LEFT);
                    mFont.tahoma_7b_dark.drawString(g, ranks[rankIdx].valStr, rx + rw - 6, rowY + 1, mFont.RIGHT);
                }
            }

            // Bottom Pagination + Admin Distribute
            int botY = ry + rh - 21;
            if (isAdmin && curIsRacing && !curIsRewarded && selBoardIdx < boards.Count)
            {
                ZeusUI.DrawDragonBtn(g, rx, botY, 24, 18, 0, "<");
                mFont.tahoma_7b_white.drawString(g, (rankPage + 1) + "/" + totalPages, rx + 39, botY + 4, mFont.CENTER);
                ZeusUI.DrawDragonBtn(g, rx + 54, botY, 24, 18, 0, ">");
                ZeusUI.DrawDragonBtn(g, rx + 84, botY, rw - 84, 18, 1, "TRAO THƯỞNG TOP");
            }
            else
            {
                ZeusUI.DrawDragonBtn(g, rx, botY, 48, 18, 0, "< TRƯỚC");
                mFont.tahoma_7b_yellow.drawString(g, "Top " + (ranks.Count > 0 ? (rankPage * perPage + 1) : 0) + "-" + System.Math.Min(ranks.Count, (rankPage + 1) * perPage) + " (" + (rankPage + 1) + "/" + totalPages + ")", rx + rw / 2, botY + 4, mFont.CENTER);
                ZeusUI.DrawDragonBtn(g, rx + rw - 48, botY, 48, 18, 0, "SAU >");
            }

            // ===== MODAL XEM PHẦN THƯỞNG ĐUA TOP (TOP 1..10) =====
            if (rewardModalOpen && rewardDetailItem != null)
            {
                int dw = 324, dh = 194;
                int dx = (GameCanvas.w - dw) / 2, dy = (GameCanvas.h - dh) / 2;
                g.setColor(0x000000, 0.72f); g.fillRect(px, py, pw, ph);
                ZeusUI.DrawParchmentBox(g, dx, dy, dw, dh);
                g.setColor(0x223B3F); g.fillRect(dx + 2, dy + 2, dw - 4, 22);
                mFont.tahoma_7b_yellow.drawString(g, "CHI TIẾT PHẦN THƯỞNG", dx + dw / 2 - 8, dy + 7, mFont.CENTER);
                ZeusUI.DrawDragonBtn(g, dx + dw - 22, dy + 4, 18, 17, 1, "X");

                short dico = ZeusUI.ItemIcon(rewardDetailItem.id);
                if (dico > 0) SmallImage.drawSmallImage(g, dico, dx + 22, dy + 42, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                mFont.tahoma_7b_red.drawString(g, rewardDetailItem.name + "  x" + NinjaUtil.getMoneys(rewardDetailItem.qty), dx + 40, dy + 35, mFont.LEFT);
                g.setColor(0xC99945); g.fillRect(dx + 10, dy + 56, dw - 20, 1);

                List<string> wrapLines = new List<string>();
                if (rewardDetailItem.opts != null && rewardDetailItem.opts.Count > 0)
                {
                    for (int oi = 0; oi < rewardDetailItem.opts.Count; oi++)
                    {
                        var o = rewardDetailItem.opts[oi];
                        string seg = (o.text);
                        if (string.IsNullOrEmpty(seg)) continue;
                        string[] words = seg.Trim().Split(' ');
                        string curL = "";
                        for (int wi = 0; wi < words.Length; wi++)
                        {
                            string testL = curL.Length == 0 ? words[wi] : (curL + " " + words[wi]);
                            if (mFont.tahoma_7_green.getWidth(testL) <= dw - 28) curL = testL;
                            else { if (curL.Length > 0) wrapLines.Add(curL); curL = words[wi]; }
                        }
                        if (curL.Length > 0) wrapLines.Add(curL);
                    }
                }
                if (wrapLines.Count == 0) wrapLines.Add("Chỉ số mặc định");

                int maxShow = System.Math.Min(8, wrapLines.Count);
                for (int li = 0; li < maxShow; li++)
                {
                    mFont.tahoma_7_green.drawString(g, "• " + wrapLines[li], dx + 12, dy + 62 + li * 12, mFont.LEFT);
                }
                if (wrapLines.Count > 8)
                {
                    mFont.tahoma_7_grey.drawString(g, "(+" + (wrapLines.Count - 8) + " dòng khác)", dx + dw / 2, dy + 158, mFont.CENTER);
                }

                ZeusUI.DrawDragonBtn(g, dx + dw / 2 - 42, dy + dh - 24, 84, 18, 0, "ĐÓNG");
                if ((GameCanvas.isPointerHoldIn(dx + dw - 24, dy + 2, 24, 22)
                    || GameCanvas.isPointerHoldIn(dx + dw / 2 - 42, dy + dh - 24, 84, 18)
                    || !GameCanvas.isPointerHoldIn(dx, dy, dw, dh)) && ZeusUI.IsTap())
                {
                    rewardDetailItem = null;
                    GameCanvas.clearAllPointerEvent();
                }
                return;
            }
            if (rewardModalOpen)
            {
                int mw = 340, mh = 198;
                int mx = (GameCanvas.w - mw) / 2, my = (GameCanvas.h - mh) / 2;
                g.setColor(0x000000, 0.70f); g.fillRect(px, py, pw, ph);
                ZeusUI.DrawParchmentBox(g, mx, my, mw, mh);
                g.setColor(0x223B3F); g.fillRect(mx + 2, my + 2, mw - 4, 20);
                mFont.tahoma_7b_yellow.drawString(g, "PHẦN THƯỞNG: " + rewardBoardTitle.ToUpper(), mx + mw / 2, my + 6, mFont.CENTER);
                ZeusUI.DrawDragonBtn(g, mx + mw - 22, my + 3, 19, 17, 1, "X");

                // Rank selector (< TOP 1 / 10 >)
                ZeusUI.DrawDragonBtn(g, mx + 8, my + 26, 26, 17, 0, "<");
                ZeusUI.DrawDragonBtn(g, mx + 38, my + 26, mw - 76, 17, 1, "HẠNG TOP " + rewardSelRank + " / " + rewardMaxRank + " (Trao qua Code Riêng)");
                ZeusUI.DrawDragonBtn(g, mx + mw - 34, my + 26, 26, 17, 0, ">");

                RankReward curRR = null;
                for (int i = 0; i < rewardRanks.Count; i++) if (rewardRanks[i].rank == rewardSelRank) { curRR = rewardRanks[i]; break; }
                List<RewardItem> rItems = (curRR != null) ? curRR.items : new List<RewardItem>();
                int rPer = 3;
                int rPages = System.Math.Max(1, (rItems.Count + rPer - 1) / rPer);
                if (rewardItemPage >= rPages) rewardItemPage = rPages - 1;
                if (rewardItemPage < 0) rewardItemPage = 0;

                if (rItems.Count == 0)
                {
                    mFont.tahoma_7_grey.drawString(g, "Chưa thiết lập phần thưởng cho Top " + rewardSelRank + ".", mx + mw / 2, my + 98, mFont.CENTER);
                }
                else
                {
                    int st = rewardItemPage * rPer;
                    for (int k = 0; k < rPer && st + k < rItems.Count; k++)
                    {
                        RewardItem it = rItems[st + k];
                        int iy = my + 48 + k * 40;
                        ZeusUI.DrawParchmentBox(g, mx + 8, iy, mw - 16, 37);
                        short ico = ZeusUI.ItemIcon(it.id);
                        if (ico > 0) SmallImage.drawSmallImage(g, ico, mx + 24, iy + 18, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                        mFont.tahoma_7b_red.drawString(g, it.name + "  x" + it.qty, mx + 42, iy + 4, mFont.LEFT);
                        string opLine = "";
                        for (int oi = 0; oi < it.opts.Count; oi++)
                        {
                            if (oi > 0) opLine += " | ";
                            opLine += it.opts[oi].text;
                        }
                        if (string.IsNullOrEmpty(opLine)) opLine = "Chỉ số mặc định";
                        if (opLine.Length > 52) opLine = opLine.Substring(0, 51) + "..";
                        mFont.tahoma_7b_green2.drawString(g, opLine, mx + 42, iy + 19, mFont.LEFT);
                    }
                }
                if (rPages > 1)
                {
                    ZeusUI.DrawDragonBtn(g, mx + 10, my + mh - 24, 52, 18, 0, "< TRANG");
                    mFont.tahoma_7b_dark.drawString(g, (rewardItemPage + 1) + "/" + rPages, mx + mw / 2, my + mh - 20, mFont.CENTER);
                    ZeusUI.DrawDragonBtn(g, mx + mw - 62, my + mh - 24, 52, 18, 0, "TRANG >");
                }
                else
                {
                    ZeusUI.DrawDragonBtn(g, mx + mw / 2 - 42, my + mh - 24, 84, 18, 0, "ĐÓNG");
                }
            }

            // ===== MODAL ADMIN CÀI ĐẶT ĐUA TOP & ĐỒNG BỘ SQL =====
            if (rewardModalOpen && rewardDetailItem != null)
            {
                int dw = 290, dh = 186;
                int dx = (GameCanvas.w - dw) / 2, dy = (GameCanvas.h - dh) / 2;
                g.setColor(0x050912); g.fillRect(dx - 2, dy - 2, dw + 4, dh + 4);
                g.setColor(0x0F1C33); g.fillRect(dx, dy, dw, dh);
                g.setColor(0xFACC15); g.drawRect(dx, dy, dw - 1, dh - 1);
                g.setColor(0x1B2E4E); g.fillRect(dx + 1, dy + 1, dw - 2, 22);
                mFont.tahoma_7b_yellow.drawString(g, "CHI TIẾT VẬT PHẨM THƯỞNG", dx + dw / 2, dy + 6, mFont.CENTER);
                ItemTemplate dt = ItemTemplates.get(rewardDetailItem.id);
                if (dt != null && dt.iconID > 0)
                    SmallImage.drawSmallImage(g, dt.iconID, dx + 24, dy + 42, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                mFont.tahoma_7b_yellow.drawString(g, "#" + rewardDetailItem.id + " " + rewardDetailItem.name, dx + 44, dy + 30, mFont.LEFT);
                mFont.tahoma_7_white.drawString(g, "Số lượng: x" + NinjaUtil.getMoneys(rewardDetailItem.qty), dx + 44, dy + 44, mFont.LEFT);
                g.setColor(0x2B4066); g.drawLine(dx + 8, dy + 60, dx + dw - 8, dy + 60);
                if (rewardDetailItem.opts == null || rewardDetailItem.opts.Count == 0)
                {
                    mFont.tahoma_7_grey.drawString(g, "(Vật phẩm không có chỉ số phụ)", dx + dw / 2, dy + 96, mFont.CENTER);
                }
                else
                {
                    for (int oi = 0; oi < rewardDetailItem.opts.Count && oi < 7; oi++)
                    {
                        mFont.tahoma_7_white.drawString(g, "• " + rewardDetailItem.opts[oi].text, dx + 12, dy + 66 + oi * 14, mFont.LEFT);
                    }
                }
                ZeusUI.DrawDragonBtn(g, dx + dw / 2 - 42, dy + dh - 24, 84, 18, 3, "ĐÓNG");
            }
            if (adminModalOpen && isAdmin)
            {
                int mw = 348, mh = 206;
                int mx = (GameCanvas.w - mw) / 2, my = (GameCanvas.h - mh) / 2;
                g.setColor(0x000000, 0.72f); g.fillRect(px, py, pw, ph);
                ZeusUI.DrawParchmentBox(g, mx, my, mw, mh);
                g.setColor(0x223B3F); g.fillRect(mx + 2, my + 2, mw - 4, 20);
                string bTitle = (selBoardIdx < boards.Count) ? boards[selBoardIdx].title : "Đua Top";
                mFont.tahoma_7b_yellow.drawString(g, "ADMIN CÀI ĐẶT: " + bTitle.ToUpper(), mx + mw / 2, my + 6, mFont.CENTER);
                ZeusUI.DrawDragonBtn(g, mx + mw - 22, my + 3, 19, 17, 1, "X");

                // Row 1: Bật/Tắt + Số Top (5/10) + Reset đã trao
                ZeusUI.DrawDragonBtn(g, mx + 8, my + 26, 104, 18, admRacing ? 2 : 3, admRacing ? "ĐUA TOP: BẬT" : "ĐUA TOP: TẮT");
                ZeusUI.DrawDragonBtn(g, mx + 116, my + 26, 108, 18, 4, "PHÁT: TOP 1-" + admMaxRank);
                ZeusUI.DrawDragonBtn(g, mx + 228, my + 26, 112, 18, admResetRewarded ? 1 : 0, admResetRewarded ? "RESET MÙA: CÓ" : "RESET MÙA: KO");

                // Row 2: Thời gian Từ ngày -> Đến ngày
                ZeusUI.DrawDragonBtn(g, mx + 8, my + 48, 162, 18, 0, "TỪ: " + admStartStr);
                ZeusUI.DrawDragonBtn(g, mx + 178, my + 48, 162, 18, 0, "ĐẾN: " + admEndStr);

                // Row 3: Chọn Top đang chỉnh + Thêm món + Xóa cuối
                ZeusUI.DrawDragonBtn(g, mx + 8, my + 70, 24, 18, 0, "<");
                ZeusUI.DrawDragonBtn(g, mx + 35, my + 70, 90, 18, 1, "SỬA TOP " + admEditRank + "/" + admMaxRank);
                ZeusUI.DrawDragonBtn(g, mx + 128, my + 70, 24, 18, 0, ">");
                ZeusUI.DrawDragonBtn(g, mx + 158, my + 70, 94, 18, 2, "+ THÊM MÓN");
                ZeusUI.DrawDragonBtn(g, mx + 256, my + 70, 84, 18, 3, "XÓA CUỐI");

                // Box danh sách món của Top đang sửa
                ZeusUI.DrawParchmentBox(g, mx + 8, my + 92, mw - 16, 82);
                List<RewardItem> curList = admRewards.ContainsKey(admEditRank) ? admRewards[admEditRank] : null;
                if (curList == null || curList.Count == 0)
                {
                    mFont.tahoma_7_grey.drawString(g, "Top " + admEditRank + " chưa có món nào. Bấm + THÊM MÓN để chọn đồ, chỉ số và số lượng trực quan", mx + mw / 2, my + 126, mFont.CENTER);
                }
                else
                {
                    for (int k = 0; k < curList.Count && k < 5; k++)
                    {
                        RewardItem it = curList[k];
                        string line = "• #" + it.id + " " + it.name + " x" + it.qty + (it.opts.Count > 0 ? (" (" + it.opts.Count + " opt)") : "");
                        if (line.Length > 52) line = line.Substring(0, 51) + "..";
                        mFont.tahoma_7b_dark.drawString(g, line, mx + 14, my + 97 + k * 14, mFont.LEFT);
                    }
                }

                // Bottom Save & Sync SQL button
                ZeusUI.DrawDragonBtn(g, mx + 8, my + mh - 26, 224, 20, 2, "LƯU & ĐỒNG BỘ SQL");
                ZeusUI.DrawDragonBtn(g, mx + 238, my + mh - 26, 102, 20, 0, "ĐÓNG");
            }

            if (mSystem.currentTimeMillis() < toastUntilMs && !string.IsNullOrEmpty(toastMsg))
            {
                ZeusUI.DrawDragonBtn(g, px + 56, py + 224, pw - 112, 17, 1, toastMsg);
            }
            if (ZeusTopItemPicker.isOpen) ZeusTopItemPicker.gI().paint(g);
            if (ChatTextField.gI().isShow) ChatTextField.gI().paint(g);
            if (GameScr.info1 != null) GameScr.info1.paint(g);
        }

        public override void updateKey()
        {
            if (ChatTextField.gI().isShow) { ChatTextField.gI().updateKey(); return; }
            if (ZeusTopItemPicker.isOpen) { ZeusTopItemPicker.gI().updateKey(); return; }
            if (!ZeusUI.IsTap()) return;
            int pw = 440, ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;

            // Modal Xem Phần Thưởng
            if (rewardModalOpen)
            {
                int mw = 340, mh = 198;
                int mx = (GameCanvas.w - mw) / 2, my = (GameCanvas.h - mh) / 2;
                if (GameCanvas.isPointerHoldIn(mx + mw - 26, my, 28, 24) || GameCanvas.isPointerHoldIn(mx + mw / 2 - 42, my + mh - 26, 84, 22))
                {
                    rewardModalOpen = false;
                    GameCanvas.isPointerJustRelease = false;
                    return;
                }
                if (GameCanvas.isPointerHoldIn(mx + 6, my + 24, 30, 21))
                {
                    rewardSelRank = (rewardSelRank > 1) ? (rewardSelRank - 1) : rewardMaxRank;
                    rewardItemPage = 0;
                    GameCanvas.isPointerJustRelease = false;
                    return;
                }
                if (GameCanvas.isPointerHoldIn(mx + mw - 36, my + 24, 30, 21))
                {
                    rewardSelRank = (rewardSelRank < rewardMaxRank) ? (rewardSelRank + 1) : 1;
                    rewardItemPage = 0;
                    GameCanvas.isPointerJustRelease = false;
                    return;
                }
                if (GameCanvas.isPointerHoldIn(mx + 8, my + mh - 26, 56, 22))
                {
                    if (rewardItemPage > 0) rewardItemPage--;
                    GameCanvas.isPointerJustRelease = false;
                    return;
                }
                if (GameCanvas.isPointerHoldIn(mx + mw - 64, my + mh - 26, 56, 22))
                {
                    rewardItemPage++;
                    GameCanvas.isPointerJustRelease = false;
                    return;
                }
                GameCanvas.isPointerJustRelease = false;
                return;
            }

            // Modal Admin Cài Đặt Đua Top
            if (adminModalOpen && isAdmin)
            {
                int mw = 348, mh = 206;
                int mx = (GameCanvas.w - mw) / 2, my = (GameCanvas.h - mh) / 2;
                if (GameCanvas.isPointerHoldIn(mx + mw - 26, my, 28, 24) || GameCanvas.isPointerHoldIn(mx + 238, my + mh - 26, 102, 22))
                {
                    adminModalOpen = false;
                    GameCanvas.isPointerJustRelease = false;
                    return;
                }
                if (GameCanvas.isPointerHoldIn(mx + 8, my + 24, 104, 22)) { admRacing = !admRacing; GameCanvas.isPointerJustRelease = false; return; }
                if (GameCanvas.isPointerHoldIn(mx + 116, my + 24, 108, 22)) { admMaxRank = (admMaxRank == 5) ? 10 : 5; if (admEditRank > admMaxRank) admEditRank = admMaxRank; GameCanvas.isPointerJustRelease = false; return; }
                if (GameCanvas.isPointerHoldIn(mx + 228, my + 24, 112, 22)) { admResetRewarded = !admResetRewarded; GameCanvas.isPointerJustRelease = false; return; }
                if (GameCanvas.isPointerHoldIn(mx + 8, my + 46, 162, 22)) { GameCanvas.isPointerJustRelease = false; openChatInput(1, "Từ ngày (yyyy-MM-dd HH:mm)"); return; }
                if (GameCanvas.isPointerHoldIn(mx + 178, my + 46, 162, 22)) { GameCanvas.isPointerJustRelease = false; openChatInput(2, "Đến ngày (yyyy-MM-dd HH:mm)"); return; }
                if (GameCanvas.isPointerHoldIn(mx + 6, my + 68, 28, 22)) { admEditRank = (admEditRank > 1) ? (admEditRank - 1) : admMaxRank; GameCanvas.isPointerJustRelease = false; return; }
                if (GameCanvas.isPointerHoldIn(mx + 126, my + 68, 28, 22)) { admEditRank = (admEditRank < admMaxRank) ? (admEditRank + 1) : 1; GameCanvas.isPointerJustRelease = false; return; }
                if (GameCanvas.isPointerHoldIn(mx + 158, my + 68, 94, 22)) { GameCanvas.isPointerJustRelease = false; ZeusTopItemPicker.gI().open(admEditRank, (ri) => { if (!admRewards.ContainsKey(admEditRank)) admRewards[admEditRank] = new List<RewardItem>(); admRewards[admEditRank].Add(ri); }); return; }
                if (GameCanvas.isPointerHoldIn(mx + 256, my + 68, 84, 22))
                {
                    if (admRewards.ContainsKey(admEditRank) && admRewards[admEditRank].Count > 0)
                        admRewards[admEditRank].RemoveAt(admRewards[admEditRank].Count - 1);
                    GameCanvas.isPointerJustRelease = false;
                    return;
                }
                if (GameCanvas.isPointerHoldIn(mx + 8, my + mh - 28, 224, 24))
                {
                    GameCanvas.isPointerJustRelease = false;
                    sendAdminSaveConfig();
                    return;
                }
                GameCanvas.isPointerJustRelease = false;
                return;
            }

            if (GameCanvas.isPointerHoldIn(px + 378, py + 8, 50, 50))
            {
                GameCanvas.isPointerJustRelease = false;
                GameScr.gI().switchToMe();
                return;
            }

            int lx = px + 46, ly = py + 64, lw = 114;
            int bPerPage = 6;
            int totalBoardPages = System.Math.Max(1, (boards.Count + bPerPage - 1) / bPerPage);
            int bStart = boardPage * bPerPage;
            for (int slot = 0; slot < bPerPage && bStart + slot < boards.Count; slot++)
            {
                int i = bStart + slot;
                if (GameCanvas.isPointerHoldIn(lx, ly + slot * 22, lw, 19))
                {
                    GameCanvas.isPointerJustRelease = false;
                    selBoardIdx = i;
                    rankPage = 0;
                    sendLoadBoard((sbyte)i);
                    return;
                }
            }
            int lBotY = py + 64 + 156 - 21;
            if (totalBoardPages > 1)
            {
                if (GameCanvas.isPointerHoldIn(lx, lBotY - 2, 32, 22)) { if (boardPage > 0) boardPage--; GameCanvas.isPointerJustRelease = false; return; }
                if (GameCanvas.isPointerHoldIn(lx + lw - 32, lBotY - 2, 32, 22)) { if (boardPage < totalBoardPages - 1) boardPage++; GameCanvas.isPointerJustRelease = false; return; }
            }

            int rx = px + 172, ry = py + 64, rw = 222, rh = 156;
            // Nút CÀI ĐẶT (Admin) & Nút THƯỞNG (Mọi người chơi)
            if (isAdmin && selBoardIdx < boards.Count && GameCanvas.isPointerHoldIn(rx + rw - 94, ry + 3, 44, 21))
            {
                admRacing = curIsRacing;
                admEditRank = 1;
                adminModalOpen = true;
                rewardModalOpen = false;
                sendLoadRewards(boards[selBoardIdx].id);
                GameCanvas.isPointerJustRelease = false;
                return;
            }
            if (selBoardIdx < boards.Count && GameCanvas.isPointerHoldIn(rx + rw - 48, ry + 3, 46, 21))
            {
                adminModalOpen = false;
                sendLoadRewards(boards[selBoardIdx].id);
                GameCanvas.isPointerJustRelease = false;
                return;
            }

            int botY = ry + rh - 21;
            int totalPages = System.Math.Max(1, (ranks.Count + 5) / 6);
            if (isAdmin && curIsRacing && !curIsRewarded && selBoardIdx < boards.Count)
            {
                if (GameCanvas.isPointerHoldIn(rx, botY - 2, 26, 22)) { if (rankPage > 0) rankPage--; GameCanvas.isPointerJustRelease = false; return; }
                if (GameCanvas.isPointerHoldIn(rx + 54, botY - 2, 26, 22)) { if (rankPage < totalPages - 1) rankPage++; GameCanvas.isPointerJustRelease = false; return; }
                if (GameCanvas.isPointerHoldIn(rx + 84, botY - 2, rw - 84, 22)) { GameCanvas.isPointerJustRelease = false; sendDistribute(boards[selBoardIdx].id); return; }
            }
            else
            {
                if (GameCanvas.isPointerHoldIn(rx, botY - 2, 52, 22)) { if (rankPage > 0) rankPage--; GameCanvas.isPointerJustRelease = false; return; }
                if (GameCanvas.isPointerHoldIn(rx + rw - 52, botY - 2, 52, 22)) { if (rankPage < totalPages - 1) rankPage++; GameCanvas.isPointerJustRelease = false; return; }
            }
        }
    }
}

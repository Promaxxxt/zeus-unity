using System;
using System.Collections.Generic;

namespace Game2
{
    public class ZeusTopItemPicker : IChatable
    {
        private static ZeusTopItemPicker _instance;
        public static ZeusTopItemPicker gI()
        {
            if (_instance == null) _instance = new ZeusTopItemPicker();
            return _instance;
        }

        public static bool isOpen = false;
        private int targetRank = 1;
        private Action<ZeusBxhScr.RewardItem> onConfirm;

        // step: 0 = Chon Item, 1 = Chon Option Template & Param, 2 = Chon So Luong
        private int step = 0;

        // Step 0 state
        private int catFilter = 0; // 0=Tat ca, 1=Xu/Ngoc/Ve, 2=Trang bi, 3=Cai trang/Pet
        private string itemSearch = "";
        private int itemPage = 0;
        private List<ItemTemplate> filteredItems = new List<ItemTemplate>();

        // Selected item & options
        private ItemTemplate selItem = null;
        private List<ZeusBxhScr.RewardOpt> selOpts = new List<ZeusBxhScr.RewardOpt>();
        private int selQty = 1;

        // Step 1 state (Option templates)
        private string optSearch = "";
        private int optPage = 0;
        private List<ItemOptionTemplate> filteredOpts = new List<ItemOptionTemplate>();
        private ItemOptionTemplate pendingOpt = null;

        // ChatTextField mode: 1=search item, 2=search opt, 3=input opt param, 4=input custom qty
        private int inputMode = 0;

        public void open(int rank, Action<ZeusBxhScr.RewardItem> cb)
        {
            targetRank = rank;
            onConfirm = cb;
            step = 0;
            catFilter = 0;
            itemSearch = "";
            itemPage = 0;
            selItem = null;
            selOpts.Clear();
            selQty = 1;
            optSearch = "";
            optPage = 0;
            pendingOpt = null;
            inputMode = 0;
            rebuildItemList();
            isOpen = true;
        }

        public void close()
        {
            isOpen = false;
            ChatTextField.gI().isShow = false;
        }

        private void openInput(int mode, string title)
        {
            inputMode = mode;
            ChatTextField.gI().strChat = title;
            ChatTextField.gI().tfChat.name = title;
            ChatTextField.gI().isShow = true;
            ChatTextField.gI().startChat2(this, string.Empty);
        }

        public void onChatFromMe(string text, string to)
        {
            ChatTextField.gI().isShow = false;
            string t = (text != null) ? text.Trim() : "";
            if (inputMode == 1)
            {
                itemSearch = t;
                itemPage = 0;
                rebuildItemList();
            }
            else if (inputMode == 2)
            {
                optSearch = t;
                optPage = 0;
                rebuildOptList();
            }
            else if (inputMode == 3 && pendingOpt != null)
            {
                int val = 0;
                int.TryParse(t, out val);
                ZeusBxhScr.RewardOpt ro = new ZeusBxhScr.RewardOpt();
                ro.id = (short)pendingOpt.id;
                ro.param = val;
                ro.text = NinjaUtil.replace(pendingOpt.name ?? ("Opt #" + pendingOpt.id), "#", NinjaUtil.getMoneys(val));
                selOpts.Add(ro);
                pendingOpt = null;
            }
            else if (inputMode == 4)
            {
                int q = 1;
                if (int.TryParse(t, out q) && q > 0) selQty = q;
            }
            inputMode = 0;
        }

        public void onCancelChat()
        {
            ChatTextField.gI().isShow = false;
            inputMode = 0;
        }

        private void rebuildItemList()
        {
            filteredItems.Clear();
            string kw = (itemSearch ?? "").ToLower();
            for (short id = 0; id < 2600; id++)
            {
                ItemTemplate it = ItemTemplates.get(id);
                if (it == null || string.IsNullOrEmpty(it.name)) continue;
                if (catFilter == 1)
                {
                    if (!(it.type == 9 || it.type == 10 || it.type == 12 || it.type == 14 || it.type == 27 || it.type == 29 || it.type == 30 || it.type == 31 || it.id == 457 || it.id == 1400 || it.id == 1535 || it.id == 1787 || it.id == 1934))
                        continue;
                }
                else if (catFilter == 2)
                {
                    if (!(it.type >= 0 && it.type <= 4)) continue;
                }
                else if (catFilter == 3)
                {
                    if (!(it.type == 5 || it.type == 11 || it.type == 23 || it.type == 24 || it.type == 32 || it.type == 72 || it.type == 74)) continue;
                }
                if (!string.IsNullOrEmpty(kw))
                {
                    if (!it.name.ToLower().Contains(kw) && !it.id.ToString().Contains(kw))
                        continue;
                }
                filteredItems.Add(it);
            }
        }

        private void rebuildOptList()
        {
            filteredOpts.Clear();
            ItemOptionTemplate[] arr = GameScr.gI().iOptionTemplates;
            if (arr == null) return;
            string kw = (optSearch ?? "").ToLower();
            for (int i = 0; i < arr.Length; i++)
            {
                ItemOptionTemplate ot = arr[i];
                if (ot == null || string.IsNullOrEmpty(ot.name)) continue;
                if (!string.IsNullOrEmpty(kw))
                {
                    if (!ot.name.ToLower().Contains(kw) && !ot.id.ToString().Contains(kw))
                        continue;
                }
                filteredOpts.Add(ot);
            }
        }

        private static string TrimText(string s, int maxChars)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return (s.Length > maxChars) ? (s.Substring(0, maxChars - 2) + "..") : s;
        }

        public void paint(mGraphics g)
        {
            if (!isOpen) return;
            int mw = 376, mh = 216;
            int mx = (GameCanvas.w - mw) / 2;
            int my = (GameCanvas.h - mh) / 2;

            // Khung nen Navy & Gold
            g.setColor(0x060A12);
            g.fillRect(mx - 2, my - 2, mw + 4, mh + 4);
            g.setColor(0x0D1628);
            g.fillRect(mx, my, mw, mh);
            g.setColor(0x162440);
            g.fillRect(mx + 1, my + 1, mw - 2, 22);
            g.setColor(0xD4AF37);
            g.drawRect(mx, my, mw - 1, mh - 1);

            string title = (step == 0)
                ? ("BƯỚC 1/3: CHỌN VẬT PHẨM (TOP " + targetRank + ")")
                : ((step == 1)
                    ? ("BƯỚC 2/3: CHỌN CHỈ SỐ OPTION (TOP " + targetRank + ")")
                    : ("BƯỚC 3/3: CHỌN SỐ LƯỢNG (TOP " + targetRank + ")"));
            mFont.tahoma_7b_yellow.drawString(g, title, mx + mw / 2 - 12, my + 7, mFont.CENTER);
            ZeusUI.DrawDragonBtn(g, mx + mw - 44, my + 3, 40, 16, 3, "ĐÓNG");

            if (step == 0) paintStepItems(g, mx, my, mw, mh);
            else if (step == 1) paintStepOptions(g, mx, my, mw, mh);
            else paintStepQty(g, mx, my, mw, mh);
        }

        private void paintStepItems(mGraphics g, int mx, int my, int mw, int mh)
        {
            string[] cats = { "TẤT CẢ", "XU/ĐÁ", "TRANG BỊ", "CT/PET" };
            for (int c = 0; c < 4; c++)
            {
                ZeusUI.DrawDragonBtn(g, mx + 6 + c * 66, my + 26, 62, 16, (catFilter == c) ? 1 : 0, cats[c]);
            }
            string sLbl = string.IsNullOrEmpty(itemSearch) ? "TÌM TÊN/ID" : ("LỌC: " + TrimText(itemSearch, 10));
            ZeusUI.DrawDragonBtn(g, mx + 272, my + 26, 98, 16, 2, sLbl);

            int perPage = 8;
            int totalPages = System.Math.Max(1, (filteredItems.Count + perPage - 1) / perPage);
            if (itemPage >= totalPages) itemPage = totalPages - 1;
            int start = itemPage * perPage;

            int cw = 178, ch = 32;
            for (int i = 0; i < perPage; i++)
            {
                int idx = start + i;
                if (idx >= filteredItems.Count) break;
                ItemTemplate it = filteredItems[idx];
                int col = i % 2;
                int row = i / 2;
                int bx = mx + 8 + col * (cw + 4);
                int by = my + 48 + row * (ch + 4);

                g.setColor(0x13223B);
                g.fillRect(bx, by, cw, ch);
                g.setColor(0x2F466B);
                g.drawRect(bx, by, cw - 1, ch - 1);

                g.setClip(bx + 3, by + 3, 26, 26);
                if (it.iconID > 0)
                    SmallImage.drawSmallImage(g, it.iconID, bx + 16, by + 16, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                g.setClip(0, 0, GameCanvas.w, GameCanvas.h);

                mFont.tahoma_7b_yellow.drawString(g, "#" + it.id, bx + 32, by + 4, mFont.LEFT);
                mFont.tahoma_7_white.drawString(g, TrimText(it.name, 22), bx + 32, by + 16, mFont.LEFT);
            }

            ZeusUI.DrawDragonBtn(g, mx + 8, my + mh - 24, 68, 18, 0, "< TRƯỚC");
            mFont.tahoma_7_white.drawString(g, "Trang " + (itemPage + 1) + " / " + totalPages + " (" + filteredItems.Count + " đồ)", mx + mw / 2, my + mh - 20, mFont.CENTER);
            ZeusUI.DrawDragonBtn(g, mx + mw - 76, my + mh - 24, 68, 18, 0, "SAU >");
        }

        private void paintStepOptions(mGraphics g, int mx, int my, int mw, int mh)
        {
            // Dong tom tat item dang chon
            g.setColor(0x13223B);
            g.fillRect(mx + 6, my + 25, mw - 12, 24);
            g.setColor(0xD4AF37);
            g.drawRect(mx + 6, my + 25, mw - 13, 23);
            if (selItem != null && selItem.iconID > 0)
            {
                g.setClip(mx + 9, my + 27, 20, 20);
                SmallImage.drawSmallImage(g, selItem.iconID, mx + 19, my + 37, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                g.setClip(0, 0, GameCanvas.w, GameCanvas.h);
            }
            string itTitle = (selItem != null) ? ("#" + selItem.id + " " + TrimText(selItem.name, 22)) : "";
            mFont.tahoma_7b_yellow.drawString(g, itTitle, mx + 33, my + 31, mFont.LEFT);
            ZeusUI.DrawDragonBtn(g, mx + mw - 166, my + 28, 66, 18, 0, "< ĐỔI ĐỒ");
            ZeusUI.DrawDragonBtn(g, mx + mw - 96, my + 28, 88, 18, 2, "TIẾP: SỐ LƯỢNG >");

            // Ben trai: Cac chi so da gan cho item
            int lx = mx + 6, ly = my + 53, lw = 148, lh = mh - 82;
            g.setColor(0x0A1322);
            g.fillRect(lx, ly, lw, lh);
            g.setColor(0x2B3F60);
            g.drawRect(lx, ly, lw - 1, lh - 1);
            mFont.tahoma_7b_yellow.drawString(g, "ĐÃ THÊM (" + selOpts.Count + ")", lx + lw / 2, ly + 4, mFont.CENTER);

            if (selOpts.Count == 0)
            {
                mFont.tahoma_7_grey.drawString(g, "Chưa có chỉ số", lx + lw / 2, ly + 48, mFont.CENTER);
                mFont.tahoma_7_grey.drawString(g, "(Có thể bấm Tiếp luôn)", lx + lw / 2, ly + 62, mFont.CENTER);
            }
            else
            {
                for (int i = 0; i < selOpts.Count && i < 6; i++)
                {
                    int ry = ly + 18 + i * 18;
                    mFont.tahoma_7_white.drawString(g, TrimText(selOpts[i].text, 19), lx + 4, ry + 2, mFont.LEFT);
                    ZeusUI.DrawDragonBtn(g, lx + lw - 20, ry, 17, 15, 3, "X");
                }
            }

            // Ben phai: Danh sach Option Template de chon
            int rx = mx + 158, ry0 = my + 53, rw = mw - 164, rh = mh - 82;
            g.setColor(0x0A1322);
            g.fillRect(rx, ry0, rw, rh);
            g.setColor(0x2B3F60);
            g.drawRect(rx, ry0, rw - 1, rh - 1);
            string oLbl = string.IsNullOrEmpty(optSearch) ? "TÌM OPTION TEMPLATE" : ("LỌC: " + TrimText(optSearch, 14));
            ZeusUI.DrawDragonBtn(g, rx + 4, ry0 + 3, rw - 8, 16, 4, oLbl);

            int perPage = 5;
            int totalPages = System.Math.Max(1, (filteredOpts.Count + perPage - 1) / perPage);
            if (optPage >= totalPages) optPage = totalPages - 1;
            int start = optPage * perPage;
            for (int i = 0; i < perPage; i++)
            {
                int idx = start + i;
                if (idx >= filteredOpts.Count) break;
                ItemOptionTemplate ot = filteredOpts[idx];
                int oy = ry0 + 23 + i * 21;
                g.setColor(0x162845);
                g.fillRect(rx + 4, oy, rw - 8, 18);
                g.setColor(0x3B5480);
                g.drawRect(rx + 4, oy, rw - 9, 17);
                mFont.tahoma_7_white.drawString(g, "#" + ot.id + " " + TrimText(ot.name, 26), rx + 8, oy + 4, mFont.LEFT);
            }

            ZeusUI.DrawDragonBtn(g, rx + 4, my + mh - 24, 52, 18, 0, "< TRƯỚC");
            mFont.tahoma_7_white.drawString(g, (optPage + 1) + "/" + totalPages, rx + rw / 2, my + mh - 20, mFont.CENTER);
            ZeusUI.DrawDragonBtn(g, rx + rw - 56, my + mh - 24, 52, 18, 0, "SAU >");
        }

        private void paintStepQty(mGraphics g, int mx, int my, int mw, int mh)
        {
            // Card tom tat mon qua sap them
            g.setColor(0x13223B);
            g.fillRect(mx + 14, my + 30, mw - 28, 72);
            g.setColor(0xD4AF37);
            g.drawRect(mx + 14, my + 30, mw - 29, 71);
            if (selItem != null && selItem.iconID > 0)
            {
                g.setClip(mx + 22, my + 38, 32, 32);
                SmallImage.drawSmallImage(g, selItem.iconID, mx + 38, my + 54, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                g.setClip(0, 0, GameCanvas.w, GameCanvas.h);
            }
            string nm = (selItem != null) ? ("#" + selItem.id + " " + selItem.name) : "";
            mFont.tahoma_7b_yellow.drawString(g, TrimText(nm, 36), mx + 62, my + 38, mFont.LEFT);
            mFont.tahoma_7_white.drawString(g, "Số dòng chỉ số: " + selOpts.Count + " option", mx + 62, my + 54, mFont.LEFT);
            mFont.tahoma_7b_yellow.drawString(g, "SỐ LƯỢNG HIỆN TẠI: x" + NinjaUtil.getMoneys(selQty), mx + 62, my + 72, mFont.LEFT);

            // Cac nut chon nhanh so luong
            int[] presets = { 1, 10, 100, 1000, 10000 };
            string[] pLbls = { "x1", "x10", "x100", "x1.000", "x10.000" };
            for (int i = 0; i < 5; i++)
            {
                ZeusUI.DrawDragonBtn(g, mx + 14 + i * 70, my + 112, 66, 20, (selQty == presets[i]) ? 1 : 0, pLbls[i]);
            }
            ZeusUI.DrawDragonBtn(g, mx + 98, my + 140, 180, 20, 4, "NHẬP SỐ LƯỢNG TÙY CHỌN");

            // Nut quay lai & xac nhan
            ZeusUI.DrawDragonBtn(g, mx + 14, my + mh - 28, 120, 20, 0, "< SỬA CHỈ SỐ");
            ZeusUI.DrawDragonBtn(g, mx + 144, my + mh - 28, mw - 158, 20, 2, "XÁC NHẬN THÊM VÀO TOP " + targetRank);
        }

        public void updateKey()
        {
            if (!isOpen || !GameCanvas.isPointerJustRelease) return;
            int mw = 376, mh = 216;
            int mx = (GameCanvas.w - mw) / 2;
            int my = (GameCanvas.h - mh) / 2;

            // Nut DONG
            if (GameCanvas.isPointerHoldIn(mx + mw - 46, my + 1, 44, 20))
            {
                GameCanvas.isPointerJustRelease = false;
                close();
                return;
            }

            if (step == 0) updateKeyStepItems(mx, my, mw, mh);
            else if (step == 1) updateKeyStepOptions(mx, my, mw, mh);
            else updateKeyStepQty(mx, my, mw, mh);
        }

        private void updateKeyStepItems(int mx, int my, int mw, int mh)
        {
            for (int c = 0; c < 4; c++)
            {
                if (GameCanvas.isPointerHoldIn(mx + 6 + c * 66, my + 24, 62, 20))
                {
                    GameCanvas.isPointerJustRelease = false;
                    catFilter = c;
                    itemPage = 0;
                    rebuildItemList();
                    return;
                }
            }
            if (GameCanvas.isPointerHoldIn(mx + 272, my + 24, 98, 20))
            {
                GameCanvas.isPointerJustRelease = false;
                openInput(1, "Nhập tên hoặc ID vật phẩm (để trống = tất cả)");
                return;
            }
            int perPage = 8;
            int totalPages = System.Math.Max(1, (filteredItems.Count + perPage - 1) / perPage);
            int start = itemPage * perPage;
            int cw = 178, ch = 32;
            for (int i = 0; i < perPage; i++)
            {
                int idx = start + i;
                if (idx >= filteredItems.Count) break;
                int col = i % 2;
                int row = i / 2;
                int bx = mx + 8 + col * (cw + 4);
                int by = my + 48 + row * (ch + 4);
                if (GameCanvas.isPointerHoldIn(bx, by, cw, ch))
                {
                    GameCanvas.isPointerJustRelease = false;
                    selItem = filteredItems[idx];
                    selOpts.Clear();
                    selQty = 1;
                    optSearch = "";
                    optPage = 0;
                    rebuildOptList();
                    step = 1;
                    return;
                }
            }
            if (GameCanvas.isPointerHoldIn(mx + 8, my + mh - 26, 70, 22))
            {
                GameCanvas.isPointerJustRelease = false;
                if (itemPage > 0) itemPage--;
                return;
            }
            if (GameCanvas.isPointerHoldIn(mx + mw - 78, my + mh - 26, 70, 22))
            {
                GameCanvas.isPointerJustRelease = false;
                if (itemPage + 1 < totalPages) itemPage++;
                return;
            }
        }

        private void updateKeyStepOptions(int mx, int my, int mw, int mh)
        {
            if (GameCanvas.isPointerHoldIn(mx + mw - 166, my + 26, 66, 22))
            {
                GameCanvas.isPointerJustRelease = false;
                step = 0;
                return;
            }
            if (GameCanvas.isPointerHoldIn(mx + mw - 96, my + 26, 88, 22))
            {
                GameCanvas.isPointerJustRelease = false;
                step = 2;
                return;
            }
            // Xoa option da them ben trai
            int lx = mx + 6, ly = my + 53, lw = 148;
            for (int i = 0; i < selOpts.Count && i < 6; i++)
            {
                int ry = ly + 18 + i * 18;
                if (GameCanvas.isPointerHoldIn(lx + lw - 22, ry - 1, 20, 18))
                {
                    GameCanvas.isPointerJustRelease = false;
                    selOpts.RemoveAt(i);
                    return;
                }
            }
            // Tim option ben phai
            int rx = mx + 158, ry0 = my + 53, rw = mw - 164;
            if (GameCanvas.isPointerHoldIn(rx + 4, ry0 + 2, rw - 8, 18))
            {
                GameCanvas.isPointerJustRelease = false;
                openInput(2, "Nhập tên hoặc ID Option (vd: 50, sức đánh)");
                return;
            }
            int perPage = 5;
            int totalPages = System.Math.Max(1, (filteredOpts.Count + perPage - 1) / perPage);
            int start = optPage * perPage;
            for (int i = 0; i < perPage; i++)
            {
                int idx = start + i;
                if (idx >= filteredOpts.Count) break;
                int oy = ry0 + 23 + i * 21;
                if (GameCanvas.isPointerHoldIn(rx + 4, oy, rw - 8, 18))
                {
                    GameCanvas.isPointerJustRelease = false;
                    pendingOpt = filteredOpts[idx];
                    openInput(3, "Nhập chỉ số cho #" + pendingOpt.id + " (" + pendingOpt.name + ")");
                    return;
                }
            }
            if (GameCanvas.isPointerHoldIn(rx + 4, my + mh - 26, 54, 22))
            {
                GameCanvas.isPointerJustRelease = false;
                if (optPage > 0) optPage--;
                return;
            }
            if (GameCanvas.isPointerHoldIn(rx + rw - 58, my + mh - 26, 54, 22))
            {
                GameCanvas.isPointerJustRelease = false;
                if (optPage + 1 < totalPages) optPage++;
                return;
            }
        }

        private void updateKeyStepQty(int mx, int my, int mw, int mh)
        {
            int[] presets = { 1, 10, 100, 1000, 10000 };
            for (int i = 0; i < 5; i++)
            {
                if (GameCanvas.isPointerHoldIn(mx + 14 + i * 70, my + 110, 66, 24))
                {
                    GameCanvas.isPointerJustRelease = false;
                    selQty = presets[i];
                    return;
                }
            }
            if (GameCanvas.isPointerHoldIn(mx + 98, my + 138, 180, 24))
            {
                GameCanvas.isPointerJustRelease = false;
                openInput(4, "Nhập số lượng vật phẩm (vd: 500)");
                return;
            }
            if (GameCanvas.isPointerHoldIn(mx + 14, my + mh - 30, 120, 24))
            {
                GameCanvas.isPointerJustRelease = false;
                step = 1;
                return;
            }
            if (GameCanvas.isPointerHoldIn(mx + 144, my + mh - 30, mw - 158, 24))
            {
                GameCanvas.isPointerJustRelease = false;
                if (selItem != null && onConfirm != null)
                {
                    ZeusBxhScr.RewardItem ri = new ZeusBxhScr.RewardItem();
                    ri.id = selItem.id;
                    ri.name = selItem.name;
                    ri.qty = System.Math.Max(1, selQty);
                    for (int i = 0; i < selOpts.Count; i++) ri.opts.Add(selOpts[i]);
                    onConfirm(ri);
                }
                close();
                return;
            }
        }
    }
}

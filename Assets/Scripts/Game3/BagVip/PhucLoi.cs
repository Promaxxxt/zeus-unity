using Game3.Assets.src.e;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Game3.BagVip
{
    public class PhucLoi : IActionListener
    {
        private Image btnItem;
        private static PhucLoi instance;
        public bool isShow = false;
        private Scroll scrollInfo, scrollList, scrollTab;
        private int X, Y, W, H;
        private Item itemDetails;
        private bool isShowInfo, isItemInfo;

        public int currIndex = 0;
        public static int START;

        private const int TAB_H = 22;
        private const int CARD_H = 58;

        public static PhucLoi gI()
        {
            if (instance == null) instance = new PhucLoi();
            return instance;
        }

        public PhucLoi()
        {
            W = 440;
            H = 248;
            X = (GameCanvas.w - W) / 2;
            Y = (GameCanvas.h - H) / 2;
            btnItem = GameCanvas.loadImage("/phucloi/btnItem.png");
            Service.gI().loadPhucLoi();
            InitScrollTab();
            InitScrollList();
            InitScrollInfo();
        }

        private int GetItemSlotSize()
        {
            if (btnItem != null && btnItem.getWidth() > 14 && btnItem.getWidth() < 34)
                return btnItem.getWidth();
            return 24;
        }

        private int GetColsPerRow()
        {
            int slotSz = GetItemSlotSize();
            int cw = 250 - 10;
            int btnW = 54;
            return System.Math.Max(1, (cw - btnW - 14) / (slotSz + 3));
        }

        private int GetCardHeight(PhucLoiTemplate tpl)
        {
            if (tpl == null || tpl.arrItemPhucLoi == null || tpl.arrItemPhucLoi.Length == 0)
                return CARD_H;
            int cols = GetColsPerRow();
            int rows = (tpl.arrItemPhucLoi.Length + cols - 1) / cols;
            if (rows <= 1) return CARD_H;
            return CARD_H + (rows - 1) * (GetItemSlotSize() + 3);
        }

        private int GetTotalListHeight(PhucLoiTemplate[] templates)
        {
            if (templates == null || templates.Length == 0) return 0;
            int total = 0;
            for (int i = 0; i < templates.Length; i++)
                total += GetCardHeight(templates[i]) + 4;
            return total;
        }

        private string FormatQty(int q)
        {
            if (q >= 1000000000) return (q / 1000000000) + "B";
            if (q >= 1000000) return (q / 1000000) + "M";
            if (q >= 10000) return (q / 1000) + "K";
            return q.ToString();
        }


        private int plDragMode = 0; // 0=none, 1=tab, 2=list, 3=info
        private int plLastDragY = 0;

        private void ApplyScrollDelta(Scroll sc, int delta)
        {
            if (sc == null || sc.cmyLim <= 0) return;
            int ny = sc.cmy + delta;
            if (ny < 0) ny = 0;
            if (ny > sc.cmyLim) ny = sc.cmyLim;
            sc.cmy = ny;
            sc.cmtoY = ny;
        }

        public void update()
        {
            if (!isShow) { plDragMode = 0; return; }
            X = (GameCanvas.w - W) / 2;
            Y = (GameCanvas.h - H) / 2;

            int lx = X + 44, ly = Y + 47, lw = 98, lh = 174;
            int rx = X + 146, ry = Y + 67, rw = 250, rh = 154;

            if (PhucLoiList.arrPhucLoi != null && PhucLoiList.arrPhucLoi.Length > 0)
            {
                if (scrollTab == null) InitScrollTab();
                if (scrollTab != null)
                {
                    int activeCnt = 0;
                    for (int i = 0; i < PhucLoiList.arrPhucLoi.Length; i++)
                        if (PhucLoiList.arrPhucLoi[i].action >= 1) activeCnt++;
                    int limT = System.Math.Max(0, activeCnt * (TAB_H + 3) - lh);
                    scrollTab.cmyLim = limT;
                    if (scrollTab.cmy > limT) scrollTab.cmy = limT;
                }
                if (currIndex >= 0 && currIndex < PhucLoiList.arrPhucLoi.Length && PhucLoiList.arrPhucLoi[currIndex].arrPhucLoiTemplates != null)
                {
                    if (scrollList == null) InitScrollList();
                    if (scrollList != null)
                    {
                        int totalH = GetTotalListHeight(PhucLoiList.arrPhucLoi[currIndex].arrPhucLoiTemplates);
                        int limL = System.Math.Max(0, totalH - rh);
                        scrollList.cmyLim = limL;
                        if (scrollList.cmy > limL) scrollList.cmy = limL;
                    }
                }
            }

            float wheel = UnityEngine.Input.mouseScrollDelta.y;
            if (System.Math.Abs(wheel) > 0.01f)
            {
                int step = (wheel > 0f) ? -40 : 40;
                if (isItemInfo) ApplyScrollDelta(scrollInfo, step);
                else if (!isShowInfo)
                {
                    if (GameCanvas.pxMouse >= lx && GameCanvas.pxMouse <= lx + lw && GameCanvas.pyMouse >= ly && GameCanvas.pyMouse <= ly + lh)
                        ApplyScrollDelta(scrollTab, step);
                    else
                        ApplyScrollDelta(scrollList, step);
                }
            }

            if (isShowInfo && !isItemInfo) { plDragMode = 0; return; }

            if (GameCanvas.isPointerDown)
            {
                if (plDragMode == 0)
                {
                    if (isItemInfo) plDragMode = 3;
                    else if (GameCanvas.isPointerHoldIn(lx, ly, lw, lh)) plDragMode = 1;
                    else if (GameCanvas.isPointerHoldIn(rx, ry, rw, rh)) plDragMode = 2;
                    plLastDragY = GameCanvas.py;
                }
                else
                {
                    int dy = GameCanvas.py - plLastDragY;
                    if (dy != 0)
                    {
                        if (plDragMode == 1) ApplyScrollDelta(scrollTab, -dy);
                        else if (plDragMode == 2) ApplyScrollDelta(scrollList, -dy);
                        else if (plDragMode == 3) ApplyScrollDelta(scrollInfo, -dy);
                        plLastDragY = GameCanvas.py;
                    }
                }
            }
            else
            {
                plDragMode = 0;
            }
        }

        public void updateScroll(Scroll sc)
        {
        }

        public static int GetItemQuantity(int templateId)
        {
            int totalQuantity = 0;
            if (Char.myCharz().arrItemBag == null) return 0;
            for (int i = 0; i < Char.myCharz().arrItemBag.Length; i++)
            {
                Item item = Char.myCharz().arrItemBag[i];
                if (item != null && item.template != null && (int)item.template.id == templateId)
                    totalQuantity += item.quantity;
            }
            return totalQuantity;
        }

        private void InitScrollInfo()
        {
            try
            {
                int px = X + 110, py = Y + 48, pw = 220, ph = 172;
                GameCanvas.clearAllPointerEvent();
                scrollInfo = new Scroll();
                scrollInfo.clear();
                if (itemDetails != null && itemDetails.itemOption != null)
                {
                    List<string> lines = BreakStringIntoLines(itemDetails.template != null ? itemDetails.template.description : "", pw - 16, mFont.tahoma_7_grey);
                    scrollInfo.setStyle(itemDetails.itemOption.Length + lines.Count + 4, 13, px + 6, py + 32, pw - 12, ph - 42, true, 1);
                }
            }
            catch (Exception e) { Debug.LogError(e.ToString()); }
        }

        private void InitScrollList()
        {
            try
            {
                X = (GameCanvas.w - W) / 2;
                Y = (GameCanvas.h - H) / 2;
                int rx = X + 146, ry = Y + 67, rw = 250, rh = 154;
                scrollList = new Scroll();
                if (PhucLoiList.arrPhucLoi != null && currIndex >= 0 && currIndex < PhucLoiList.arrPhucLoi.Length
                    && PhucLoiList.arrPhucLoi[currIndex].arrPhucLoiTemplates != null)
                {
                    var tpls = PhucLoiList.arrPhucLoi[currIndex].arrPhucLoiTemplates;
                    if (tpls.Length > 0)
                    {
                        scrollList.setStyle(tpls.Length, CARD_H + 4, rx, ry, rw, rh, true, 1);
                        scrollList.cmyLim = System.Math.Max(0, GetTotalListHeight(tpls) - rh);
                    }
                }
            }
            catch (Exception e) { Debug.LogError(e.ToString()); }
        }

        private void InitScrollTab()
        {
            try
            {
                X = (GameCanvas.w - W) / 2;
                Y = (GameCanvas.h - H) / 2;
                int lx = X + 44, ly = Y + 47, lw = 98, lh = 174;
                scrollTab = new Scroll();
                if (PhucLoiList.arrPhucLoi != null && PhucLoiList.arrPhucLoi.Length > 0)
                {
                    int activeCnt = 0;
                    for (int i = 0; i < PhucLoiList.arrPhucLoi.Length; i++)
                        if (PhucLoiList.arrPhucLoi[i].action >= 1) activeCnt++;
                    scrollTab.setStyle(System.Math.Max(1, activeCnt), TAB_H + 3, lx, ly, lw, lh, true, 1);
                }
            }
            catch (Exception e) { Debug.LogError(e.ToString()); }
        }

        public void Paint(mGraphics g)
        {
            try
            {
                if (!isShow) return;
                if (ZeusUI.bgDragon1Col == null) ZeusUI.Load();

                X = (GameCanvas.w - W) / 2;
                Y = (GameCanvas.h - H) / 2;

                ZeusUI.DrawDragonFrame(g, false, X, Y, "PHÚC LỢI", "");

                ZeusUI.DrawDragonBtn(g, X + 154, Y + 12, 16, 15, 1, "?");
                if (!isItemInfo && !isShowInfo && GameCanvas.isPointerHoldIn(X + 152, Y + 10, 20, 19) && ZeusUI.IsTap())
                {
                    isItemInfo = false;
                    isShowInfo = true;
                    GameCanvas.clearAllPointerEvent();
                    return;
                }

                if (GameCanvas.isPointerHoldIn(X + 378, Y + 8, 50, 50) && ZeusUI.IsTap())
                {
                    itemDetails = null;
                    isItemInfo = false;
                    isShowInfo = false;
                    isShow = false;
                    GameCanvas.clearAllPointerEvent();
                    return;
                }

                int lx = X + 44, ly = Y + 47, lw = 98, lh = 174;
                g.setColor(0x0E1A22);
                g.fillRect(lx, ly, lw, lh, 3);
                g.setColor(0xD4AF37);
                g.drawRect(lx, ly, lw - 1, lh - 1);

                if (PhucLoiList.arrPhucLoi != null && PhucLoiList.arrPhucLoi.Length > 0)
                {
                    if (scrollTab == null) InitScrollTab();
                    g.setClip(lx + 2, ly + 2, lw - 4, lh - 4);
                    g.translate(0, -scrollTab.cmy);
                    int numk = 0;
                    for (int num = 0; num < PhucLoiList.arrPhucLoi.Length; num++)
                    {
                        if (PhucLoiList.arrPhucLoi[num].action >= 1)
                        {
                            int ty = ly + 3 + numk * (TAB_H + 3);
                            bool sel = (currIndex == num);
                            if (sel)
                            {
                                ZeusUI.DrawDragonBtn(g, lx + 3, ty, lw - 6, TAB_H, 1, PhucLoiList.arrPhucLoi[num].TabName);
                            }
                            else
                            {
                                g.setColor(0x5A3D18);
                                g.fillRect(lx + 3, ty, lw - 6, TAB_H, 2);
                                g.setColor(0xF7E8C8);
                                g.fillRect(lx + 4, ty + 1, lw - 8, TAB_H - 2, 2);
                                mFont.tahoma_7b_dark.drawString(g, PhucLoiList.arrPhucLoi[num].TabName, lx + lw / 2, ty + 6, mFont.CENTER);
                            }

                            if (!isItemInfo && !isShowInfo
                                && GameCanvas.isPointerHoldIn(lx + 3, ty - scrollTab.cmy, lw - 6, TAB_H)
                                && GameCanvas.isPointerHoldIn(lx, ly, lw, lh) && ZeusUI.IsTap())
                            {
                                currIndex = num;
                                InitScrollList();
                                if (scrollList != null) scrollList.cmy = 0;
                                InitScrollInfo();
                                GameCanvas.clearAllPointerEvent();
                            }
                            numk++;
                        }
                    }
                    g.reset();
                }
                else
                {
                    mFont.tahoma_7_white.drawString(g, "Chưa có thông tin", lx + lw / 2, ly + 20, mFont.CENTER);
                }

                int rx = X + 146, rw = 250;
                ZeusUI.DrawParchmentBox(g, rx, Y + 47, rw, 17);
                long curCount = (Char.myCharz().count_phucloi != null && currIndex >= 0 && currIndex < Char.myCharz().count_phucloi.Length)
                    ? Char.myCharz().count_phucloi[currIndex] : 0L;
                if (PhucLoiList.arrPhucLoi != null && currIndex >= 0 && currIndex < PhucLoiList.arrPhucLoi.Length)
                {
                    if (PhucLoiList.arrPhucLoi[currIndex].action == 2)
                        mFont.tahoma_7b_red.drawString(g, "Chăm chỉ Online hằng ngày để nhận quà!", rx + rw / 2, Y + 50, mFont.CENTER);
                    else
                        mFont.tahoma_7b_red.drawString(g, "Tích lũy: " + NinjaUtil.getMoneys(curCount) + " " + PhucLoiList.arrPhucLoi[currIndex].tichLuy, rx + rw / 2, Y + 50, mFont.CENTER);
                }

                int ry = Y + 67, rh = 154;
                g.setColor(0x0E1A22);
                g.fillRect(rx, ry, rw, rh, 3);
                g.setColor(0xD4AF37);
                g.drawRect(rx, ry, rw - 1, rh - 1);

                if (PhucLoiList.arrPhucLoi != null && currIndex >= 0 && currIndex < PhucLoiList.arrPhucLoi.Length
                    && PhucLoiList.arrPhucLoi[currIndex].arrPhucLoiTemplates != null
                    && PhucLoiList.arrPhucLoi[currIndex].arrPhucLoiTemplates.Length > 0
                    && PhucLoiList.arrPhucLoi[currIndex].action >= 1)
                {
                    if (scrollList == null) InitScrollList();
                    var templates = PhucLoiList.arrPhucLoi[currIndex].arrPhucLoiTemplates;
                    int slotSz = GetItemSlotSize();
                    int btnW = 54;
                    int cw = rw - 10;

                    g.setClip(rx + 2, ry + 2, rw - 4, rh - 4);
                    g.translate(0, -scrollList.cmy);

                    int curCardY = ry + 3;
                    int colsPerRow = GetColsPerRow();
                    for (int t = 0; t < templates.Length; t++)
                    {
                        var tpl = templates[t];
                        int cardH = GetCardHeight(tpl);
                        int cy = curCardY;
                        curCardY += cardH + 4;
                        int cx = rx + 5;

                        bool isClaimedRow = (tpl.active == 0 && Char.myCharz().active_phucloi != null && tpl.Id >= 0 && tpl.Id < Char.myCharz().active_phucloi.Length && Char.myCharz().active_phucloi[tpl.Id] != 0);
                        bool canClaimRow = (PhucLoiList.arrPhucLoi[currIndex].action == 2)
                            ? (curCount == tpl.max_count)
                            : (curCount >= tpl.max_count);
                        g.setColor((!isClaimedRow && canClaimRow) ? 0x122D24 : 0x13222B);
                        g.fillRect(cx, cy, cw, cardH, 3);
                        g.setColor((!isClaimedRow && canClaimRow) ? 0x4ADE80 : 0xC99945);
                        g.drawRect(cx, cy, cw - 1, cardH - 1);

                        g.setColor(0xF7E8C8);
                        g.fillRect(cx + 3, cy + 3, 130, 13, 2);
                        g.setColor(0x8F7232);
                        g.drawRect(cx + 3, cy + 3, 129, 12);
                        mFont.tahoma_7b_dark.drawString(g, tpl.info, cx + 7, cy + 4, mFont.LEFT);

                        Item[] items = tpl.arrItemPhucLoi;
                        if (items != null)
                        {
                            for (int idx = 0; idx < items.Length; idx++)
                            {
                                int row = idx / colsPerRow;
                                int col = idx % colsPerRow;
                                int ix = cx + 5 + col * (slotSz + 3);
                                int iy = cy + 19 + row * (slotSz + 3);
                                if (btnItem != null)
                                {
                                    g.drawImage(btnItem, ix, iy);
                                }
                                else
                                {
                                    g.setColor(0xF5E7C6);
                                    g.fillRect(ix, iy, slotSz, slotSz, 2);
                                    g.setColor(0xC99945);
                                    g.drawRect(ix, iy, slotSz - 1, slotSz - 1);
                                }
                                if (items[idx] != null && items[idx].template != null)
                                {
                                    SmallImage.drawSmallImage(g, items[idx].template.iconID, ix + slotSz / 2, iy + slotSz / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                                    if (items[idx].quantity > 1)
                                        mFont.tahoma_7_yellow.drawString(g, FormatQty(items[idx].quantity), ix + slotSz - 1, iy + slotSz - 9, mFont.RIGHT, mFont.tahoma_7b_dark);
                                    if (!isItemInfo && !isShowInfo
                                        && GameCanvas.isPointerHoldIn(ix, iy - scrollList.cmy, slotSz, slotSz)
                                        && GameCanvas.isPointerHoldIn(rx, ry, rw, rh) && ZeusUI.IsTap())
                                    {
                                        itemDetails = items[idx];
                                        isItemInfo = true;
                                        InitScrollInfo();
                                        GameCanvas.clearAllPointerEvent();
                                    }
                                }
                            }
                        }

                        int barX = cx + 5, barY = cy + cardH - 9, barW = cw - btnW - 18;
                        g.setColor(0x091218);
                        g.fillRect(barX, barY, barW, 5, 2);
                        long maxV = System.Math.Max(1L, (long)tpl.max_count);
                        int fillW = (int)System.Math.Min(barW, System.Math.Max(0L, curCount * barW / maxV));
                        if (fillW > 0)
                        {
                            g.setColor(0x22C55E);
                            g.fillRect(barX, barY, fillW, 5, 2);
                        }

                        int bx = cx + cw - btnW - 5;
                        int by = cy + (cardH - 24) / 2;
                        // [ZEUS_PHUCLOI_BTN_STYLE] Phân biệt rõ 3 trạng thái: Đủ điều kiện (sáng nổi bật) / Chưa đủ (xám tối) / Đã nhận (mờ dịu)
                        bool isClaimed = isClaimedRow;
                        bool canClaim = canClaimRow;
                        if (isClaimed)
                        {
                            g.setColor(0x14241F); g.fillRect(bx, by, btnW, 24, 3);
                            g.setColor(0x3B6656); g.drawRect(bx, by, btnW - 1, 23);
                            mFont.tahoma_7_grey.drawString(g, "Đã nhận", bx + btnW / 2, by + 7, mFont.CENTER);
                        }
                        else if (canClaim)
                        {
                            bool pulse = (GameCanvas.gameTick % 16) < 8;
                            // Viền phát sáng nổi bật
                            g.setColor(pulse ? 0xFDE047 : 0x4ADE80);
                            g.fillRect(bx - 1, by - 1, btnW + 2, 26, 3);
                            // Nền xanh ngọc tươi + bóng sáng phía trên
                            g.setColor(0x15803D); g.fillRect(bx + 1, by + 1, btnW - 2, 22, 2);
                            g.setColor(0x22C55E); g.fillRect(bx + 1, by + 1, btnW - 2, 11, 2);
                            g.setColor(0xBBF7D0); g.fillRect(bx + 3, by + 2, btnW - 6, 2);
                            // Chấm đỏ thông báo góc trên phải
                            g.setColor(0xFEF08A); g.fillRect(bx + btnW - 6, by - 2, 7, 7, 3);
                            g.setColor(0xEF4444); g.fillRect(bx + btnW - 5, by - 1, 5, 5, 2);
                            string readyLbl = (tpl.active == 0) ? "NHẬN" : "MUA";
                            mFont.tahoma_7b_dark.drawString(g, readyLbl, bx + btnW / 2 + 1, by + 8, mFont.CENTER);
                            mFont.tahoma_7b_white.drawString(g, readyLbl, bx + btnW / 2, by + 7, mFont.CENTER);
                        }
                        else
                        {
                            g.setColor(0x23282E); g.fillRect(bx, by, btnW, 24, 3);
                            g.setColor(0x1B1F24); g.fillRect(bx + 1, by + 12, btnW - 2, 11);
                            g.setColor(0x4B5563); g.drawRect(bx, by, btnW - 1, 23);
                            string lockLbl = (tpl.active == 0) ? "Chưa đủ" : "Mua";
                            mFont.tahoma_7_grey.drawString(g, lockLbl, bx + btnW / 2, by + 7, mFont.CENTER);
                        }

                        if (!isClaimed && !isItemInfo && !isShowInfo
                            && GameCanvas.isPointerHoldIn(bx, by - scrollList.cmy, btnW, 24)
                            && GameCanvas.isPointerHoldIn(rx, ry, rw, rh) && ZeusUI.IsTap())
                        {
                            Service.gI().ActivePhucLoi(tpl.Id);
                            GameCanvas.clearAllPointerEvent();
                        }
                    }
                    g.reset();
                }
                else
                {
                    mFont.tahoma_7_white.drawString(g, "Chưa có thông tin", rx + rw / 2, ry + 30, mFont.CENTER);
                }

                paintShowInfo(g, X + 110, Y + 48, 220, 172);
                paintItemDetails(g, X + 110, Y + 48, 220, 172);
            }
            catch (Exception e) { Debug.LogError(e.ToString()); }
        }

        private void paintItemDetails(mGraphics g, int x, int y, int w, int h)
        {
            try
            {
                if (!isItemInfo || itemDetails == null) return;
                ZeusUI.DrawParchmentBox(g, x, y, w, h);
                SmallImage.drawSmallImage(g, itemDetails.template.iconID, x + 16, y + 16, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                ZeusUI.DrawDragonBtn(g, x + w - 21, y + 4, 17, 15, 1, "X");
                if (GameCanvas.isPointerHoldIn(x + w - 23, y + 2, 21, 19) && ZeusUI.IsTap())
                {
                    isItemInfo = false;
                    itemDetails = null;
                    GameCanvas.clearAllPointerEvent();
                    return;
                }
                mFont.tahoma_7b_blue.drawString(g, itemDetails.template.name, x + 32, y + 6, 0);
                g.setColor(0xC99945);
                g.fillRect(x + 5, y + 29, w - 10, 1);

                g.setClip(x + 6, y + 32, w - 12, h - 38);
                if (scrollInfo != null) g.translate(scrollInfo.cmx, -scrollInfo.cmy);
                int yPaint = y + 34;
                if (itemDetails.itemOption != null)
                {
                    for (int i = 0; i < itemDetails.itemOption.Length; i++)
                    {
                        if (itemDetails.itemOption[i] != null && itemDetails.itemOption[i].optionTemplate != null
                            && itemDetails.itemOption[i].optionTemplate.id != 107 && itemDetails.itemOption[i].optionTemplate.id != 102)
                        {
                            var _io = itemDetails.itemOption[i];
                            bool _isSet = _io.optionTemplate.name != null && _io.optionTemplate.name.StartsWith("$");
                            string _optTxt = _isSet ? _io.getOptiongColor() : _io.getOptionString();
                            if (!string.IsNullOrEmpty(_optTxt))
                            {
                                mFont _fnt = _isSet ? mFont.tahoma_7b_red : mFont.tahoma_7b_green2;
                                List<string> linesOP = BreakStringIntoLines(_optTxt, w - 16, _fnt);
                                for (int f = 0; f < linesOP.Count; f++)
                                {
                                    _fnt.drawString(g, linesOP[f], x + 8, yPaint, 0);
                                    yPaint += 12;
                                }
                            }
                        }
                    }
                }
                List<string> lines = BreakStringIntoLines(itemDetails.template.description, w - 16, mFont.tahoma_7_grey);
                for (int k = 0; k < lines.Count; k++)
                {
                    mFont.tahoma_7_grey.drawString(g, lines[k], x + 8, yPaint + k * 11, 0);
                }
                g.reset();
            }
            catch (Exception e) { Debug.LogError(e.ToString()); }
        }

        private void paintShowInfo(mGraphics g, int x, int y, int w, int h)
        {
            if (!isShowInfo) return;
            ZeusUI.DrawParchmentBox(g, x, y, w, h);
            mFont.tahoma_7b_red.drawString(g, "HƯỚNG DẪN PHÚC LỢI", x + w / 2, y + 8, mFont.CENTER);
            ZeusUI.DrawDragonBtn(g, x + w - 21, y + 4, 17, 15, 1, "X");
            if (GameCanvas.isPointerHoldIn(x + w - 23, y + 2, 21, 19) && ZeusUI.IsTap())
            {
                isShowInfo = false;
                GameCanvas.clearAllPointerEvent();
                return;
            }
            g.setColor(0xC99945);
            g.fillRect(x + 6, y + 24, w - 12, 1);
            if (PhucLoiList.arrPhucLoi != null && currIndex >= 0 && currIndex < PhucLoiList.arrPhucLoi.Length)
            {
                List<string> lines = BreakStringIntoLines(PhucLoiList.arrPhucLoi[currIndex].infoTab, w - 16, mFont.tahoma_7b_dark);
                for (int k = 0; k < lines.Count; k++)
                    mFont.tahoma_7b_dark.drawString(g, lines[k], x + 8, y + 30 + k * 12, 0);
            }
        }

        private List<string> BreakStringIntoLines(string input, int maxWidth, mFont font)
        {
            if (string.IsNullOrEmpty(input)) return new List<string>();
            List<string> lines = new List<string>();
            StringBuilder currentLine = new StringBuilder();
            string[] words = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string word in words)
            {
                string[] wordParts = word.Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.None);
                for (int i = 0; i < wordParts.Length; i++)
                {
                    string part = wordParts[i];
                    string testLine = currentLine.Length == 0 ? part : currentLine.ToString() + " " + part;
                    if (font.getWidth(testLine) <= maxWidth)
                    {
                        if (currentLine.Length > 0 && i == 0) currentLine.Append(' ');
                        currentLine.Append(part);
                    }
                    else
                    {
                        if (currentLine.Length > 0) { lines.Add(currentLine.ToString().TrimEnd()); currentLine.Clear(); }
                        currentLine.Append(part);
                    }
                    if (i < wordParts.Length - 1 && currentLine.Length > 0)
                    {
                        lines.Add(currentLine.ToString().TrimEnd());
                        currentLine.Clear();
                    }
                }
            }
            if (currentLine.Length > 0) lines.Add(currentLine.ToString().TrimEnd());
            return lines;
        }

        public void perform(int idAction, object p)
        {
            if (idAction == 999)
            {
                isShow = true;
                isShowInfo = false;
                isItemInfo = false;
                InitScrollTab();
                InitScrollList();
            }
        }
    }
}

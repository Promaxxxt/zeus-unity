using Game3.Assets.src.e;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Game3.BagVip
{
    public class Bag : IActionListener
    {
        private enum TypePaint
        {
            typeBody,
            typeBag,
            typeBox
        }

        private static Bag instance;
        public bool isShow = false;
        private TypePaint typePaint;
        private int currIndex = 0; // 0 = Tui Do, 1 = Ruong Do
        private Scroll scrollBag, scrollInfo;
        private int X, Y, W, H;
        private Item itemDetails;
        private bool isBody = true, isItemInfo;
        private int selected;
        private int numCol2 = 5, numRow2 = 5;

        private static readonly string[] BODY_LABELS = {
            "Áo", "Quần", "Găng", "Giày", "Rađa",
            "CT", "Giáp", "Pet", "Lưng", "Bay",
            "DH", "CM", "Sách", "Ô14", "BC", "TK"
        };

        public static Bag gI()
        {
            if (instance == null) instance = new Bag();
            return instance;
        }

        public Bag()
        {
            W = 440;
            H = 252;
            X = (GameCanvas.w - W) / 2;
            Y = (GameCanvas.h - H) / 2;
            InitScroll();
        }

        public void update()
        {
            if (!isShow) return;
            updateScroll(scrollBag);
            if (isItemInfo) updateScroll(scrollInfo);
        }

        public void updateScroll(Scroll sc)
        {
            if (sc != null && sc.cmyLim > 0 && !GameCanvas.isPointerClick)
            {
                ScrollResult s = sc.updateKey();
                if (sc.cmy < 0 && !s.isDowning) sc.cmy -= sc.cmy / 2;
                else if (sc.cmy > sc.cmyLim && !s.isDowning) sc.cmy -= (sc.cmy - sc.cmyLim + 6) / 2;
                if (s.isDowning) GameCanvas.isPointerMove = false;
                GameCanvas.clearKeyHold();
            }
        }

        public static int GetItemQuantity(int templateId)
        {
            int totalQuantity = 0;
            try
            {
                if (Char.myCharz().arrItemBag != null)
                {
                    for (int i = 0; i < Char.myCharz().arrItemBag.Length; i++)
                    {
                        Item item = Char.myCharz().arrItemBag[i];
                        if (item != null && item.template != null && (int)item.template.id == templateId)
                            totalQuantity += item.quantity;
                    }
                }
            }
            catch { }
            return totalQuantity;
        }

        private void InitScroll()
        {
            X = (GameCanvas.w - W) / 2;
            Y = (GameCanvas.h - H) / 2;
            int gx = X + 232;
            int gy = Y + 57;
            int gw = 200;
            int gh = 187;
            Item[] items = currIndex == 0 ? Char.myCharz().arrItemBag : Char.myCharz().arrItemBox;
            int len = (items != null) ? items.Length : 25;
            numCol2 = 5;
            numRow2 = (int)System.Math.Max(5, System.Math.Ceiling(len / 5.0));
            scrollBag = new Scroll();
            scrollBag.setStyle(numCol2 * numRow2, 38, gx, gy, gw, gh, true, 5);
        }

        private void InitScrollInfo()
        {
            int lx = X + 8;
            int ly = Y + 34;
            int lw = 218;
            int lh = 210;
            GameCanvas.clearAllPointerEvent();
            scrollInfo = new Scroll();
            scrollInfo.clear();
            if (itemDetails != null)
            {
                int optCount = (itemDetails.itemOption != null) ? itemDetails.itemOption.Length : 0;
                List<string> lines = BreakStringIntoLines(itemDetails.template != null ? itemDetails.template.description : "", lw - 16, mFont.tahoma_7_grey);
                scrollInfo.setStyle(optCount + lines.Count + 4, 13, lx + 6, ly + 36, lw - 12, lh - 84, true, 1);
            }
        }

        private void DrawSlotBox(mGraphics g, int sx, int sy, int sw, int sh, bool isSpecial, bool isGold)
        {
            g.setColor(isGold ? 0x2C1E0B : (isSpecial ? 0x1A2E44 : 0x101C32));
            g.fillRect(sx, sy, sw, sh);
            g.setColor(isGold ? 0xFFE066 : (isSpecial ? 0x38BDF8 : 0x8F7232));
            g.drawRect(sx, sy, sw - 1, sh - 1);
            if (isGold)
            {
                g.setColor(0xD4AF37);
                g.drawRect(sx + 1, sy + 1, sw - 3, sh - 3);
            }
        }

        private void DrawBodySlot(mGraphics g, int sx, int sy, int sw, int sh, int bodyIdx, bool isGold)
        {
            bool isBanCo = (bodyIdx == 14);
            DrawSlotBox(g, sx, sy, sw, sh, isBanCo, isGold);

            Item item = null;
            if (Char.myCharz().arrItemBody != null && bodyIdx < Char.myCharz().arrItemBody.Length)
            {
                item = Char.myCharz().arrItemBody[bodyIdx];
            }

            if (item != null && item.template != null)
            {
                SmallImage.drawSmallImage(g, item.template.iconID, sx + sw / 2, sy + sh / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                if (!isItemInfo && GameCanvas.isPointerHoldIn(sx, sy, sw, sh) && ZeusUI.IsTap())
                {
                    isBody = false;
                    itemDetails = item;
                    isItemInfo = true;
                    typePaint = TypePaint.typeBody;
                    selected = (sbyte)bodyIdx;
                    InitScrollInfo();
                    GameCanvas.clearAllPointerEvent();
                }
            }
            else if (bodyIdx >= 0 && bodyIdx < BODY_LABELS.Length)
            {
                mFont lblFont = isGold ? mFont.tahoma_7b_yellow : mFont.tahoma_7_grey;
                lblFont.drawString(g, BODY_LABELS[bodyIdx], sx + sw / 2, sy + sh / 2 - 5, mFont.CENTER);
            }
        }

        public void Paint(mGraphics g)
        {
            if (!isShow) return;
            X = (GameCanvas.w - W) / 2;
            Y = (GameCanvas.h - H) / 2;

            // 1. Khung Zeus Royal Navy & Gold dong bo tat ca menu khac
            g.setColor(0x060B14);
            g.fillRect(X - 2, Y - 2, W + 4, H + 4, 8);
            g.setColor(0x0F1A2E);
            g.fillRect(X, Y, W, H, 6);
            g.setColor(0xD4AF37);
            g.drawRect(X, Y, W - 1, H - 1);
            g.setColor(0x284068);
            g.drawRect(X + 2, Y + 2, W - 5, H - 5);

            // Header bar + Tien te + Nut X
            g.setColor(0x162642);
            g.fillRect(X + 3, Y + 3, W - 6, 25);
            g.setColor(0xC99945);
            g.fillRect(X + 4, Y + 28, W - 8, 1);

            mFont.tahoma_7b_yellow.drawString(g, "HÀNH TRANG", X + 12, Y + 10, mFont.LEFT);

            int curY = Y + 15;
            g.drawImage(Panel.imgXu, X + 96, curY, 3);
            mFont.tahoma_7_yellow.drawString(g, Char.myCharz().xuStr + string.Empty, X + 105, Y + 10, mFont.LEFT);

            g.drawImage(Panel.imgLuong, X + 178, curY, 3);
            mFont.tahoma_7_green.drawString(g, Char.myCharz().luongStr + string.Empty, X + 187, Y + 10, mFont.LEFT);

            g.drawImage(Panel.imgLuongKhoa, X + 244, curY, 3);
            mFont.tahoma_7_red.drawString(g, Char.myCharz().luongKhoaStr + string.Empty, X + 253, Y + 10, mFont.LEFT);

            g.drawImage(Panel.imgSlThoiVang, X + 324, curY, 3);
            mFont.tahoma_7_yellow.drawString(g, NinjaUtil.getMoneys(GetItemQuantity(457)), X + 334, Y + 10, mFont.LEFT);

            ZeusUI.DrawDragonBtn(g, X + W - 24, Y + 6, 18, 18, 1, "X");
            if (GameCanvas.isPointerHoldIn(X + W - 26, Y + 4, 22, 22) && ZeusUI.IsTap())
            {
                isItemInfo = false;
                isBody = true;
                isShow = false;
                GameCanvas.clearAllPointerEvent();
                return;
            }

            // 2. Cot Trai: Nhan vat + 15 O Trang Bi (0..14) + 1 O Than Khi (15) ben phai nhan vat
            int lx = X + 8, ly = Y + 34, lw = 218, lh = 210;
            if (isBody)
            {
                g.setColor(0x16243D);
                g.fillRect(lx, ly, lw, lh, 4);
                g.setColor(0xC99945);
                g.drawRect(lx, ly, lw - 1, lh - 1);

                var c = Char.myCharz();
                mFont.tahoma_7b_yellow.drawString(g, "SM: " + Res.formatNumber(c.cPower), lx + lw / 2, ly + 3, mFont.CENTER);

                // Nhan vat o giua (lech trai nhe de nhuong cho cho O Than Khi ben phai)
                int cx = lx + 92;
                int cy = ly + 92;
                if (TileMap.bong != null)
                    g.drawImage(TileMap.bong, cx, cy + 12, mGraphics.VCENTER | mGraphics.HCENTER);
                c.paintCharBody(g, cx, cy + 4, 1, c.cf, true);
                for (int i = 0; i < c.vEffChar.size(); i++)
                {
                    Effect effect = (Effect)c.vEffChar.elementAt(i);
                    if (effect.layer == 1)
                    {
                        bool flag = true;
                        if (effect.isStand == 0) flag = (c.statusMe == 1 || c.statusMe == 6);
                        if (flag)
                        {
                            effect.x = cx;
                            effect.y = cy + 20;
                            effect.paint(g);
                        }
                    }
                }

                // Cot trai 5 o (index 0..4)
                for (int r = 0; r < 5; r++)
                {
                    DrawBodySlot(g, lx + 5, ly + 15 + r * 24, 23, 23, r, false);
                }

                // Cot phai 5 o (index 5..9)
                for (int r = 0; r < 5; r++)
                {
                    DrawBodySlot(g, lx + lw - 28, ly + 15 + r * 24, 23, 23, r + 5, false);
                }

                // O THAN KHI (index 15) dat ngay ben phai nhan vat!
                int tkX = lx + 132;
                int tkY = ly + 58;
                DrawBodySlot(g, tkX, tkY, 27, 27, 15, true);
                mFont.tahoma_7_yellow.drawString(g, "Thần Khí", tkX + 14, tkY + 29, mFont.CENTER);

                // Hang duoi 5 o (index 10..14, o 14 = Ban Co Nats)
                for (int k = 0; k < 5; k++)
                {
                    int bx = lx + 17 + k * 39;
                    DrawBodySlot(g, bx, ly + 139, 23, 23, 10 + k, false);
                }

                // Bang chi so nhan vat duoi cung
                int sx = lx + 4, sy = ly + 165, sw = lw - 8, sh = 41;
                g.setColor(0x0E192D);
                g.fillRect(sx, sy, sw, sh, 3);
                g.setColor(0x3B537A);
                g.drawRect(sx, sy, sw - 1, sh - 1);

                string clanName = (c.clan != null) ? c.clan.name : "Chưa có";
                if (clanName.Length > 11) clanName = clanName.Substring(0, 10) + "..";
                mFont.tahoma_7_yellow.drawString(g, "Bang:", sx + 5, sy + 3, mFont.LEFT);
                mFont.tahoma_7_white.drawString(g, clanName, sx + 34, sy + 3, mFont.LEFT);

                mFont.tahoma_7_yellow.drawString(g, "DEF:", sx + 5, sy + 15, mFont.LEFT);
                mFont.tahoma_7_white.drawString(g, NinjaUtil.getMoneys(c.cDefull), sx + 34, sy + 15, mFont.LEFT);

                mFont.tahoma_7_yellow.drawString(g, "CRIT:", sx + 5, sy + 27, mFont.LEFT);
                mFont.tahoma_7_white.drawString(g, NinjaUtil.getMoneys(c.cCriticalFull) + "%", sx + 34, sy + 27, mFont.LEFT);

                int rxStat = sx + 104;
                int barW = 76;
                mFont.tahoma_7_yellow.drawString(g, "HP", rxStat, sy + 3, mFont.LEFT);
                g.setColor(0x2B1117);
                g.fillRect(rxStat + 20, sy + 4, barW, 9);
                long hpMax = System.Math.Max(1L, (long)c.cHPFull);
                int hpW = (int)System.Math.Min(barW, System.Math.Max(0L, c.cHP * barW / hpMax));
                g.setColor(0xDC2626);
                g.fillRect(rxStat + 20, sy + 4, hpW, 9);
                mFont.tahoma_7_white.drawString(g, NinjaUtil.getMoneys(c.cHP), rxStat + 20 + barW / 2, sy + 2, mFont.CENTER);

                mFont.tahoma_7_yellow.drawString(g, "MP", rxStat, sy + 15, mFont.LEFT);
                g.setColor(0x0D2238);
                g.fillRect(rxStat + 20, sy + 16, barW, 9);
                long mpMax = System.Math.Max(1L, (long)c.cMPFull);
                int mpW = (int)System.Math.Min(barW, System.Math.Max(0L, c.cMP * barW / mpMax));
                g.setColor(0x0284C7);
                g.fillRect(rxStat + 20, sy + 16, mpW, 9);
                mFont.tahoma_7_white.drawString(g, NinjaUtil.getMoneys(c.cMP), rxStat + 20 + barW / 2, sy + 14, mFont.CENTER);

                mFont.tahoma_7_yellow.drawString(g, "DMG", rxStat, sy + 27, mFont.LEFT);
                mFont.tahoma_7_white.drawString(g, NinjaUtil.getMoneys(c.cDamFull), rxStat + 26, sy + 27, mFont.LEFT);
            }

            // 3. Cot Phai: Tab TUI DO / RUONG DO + Luoi 5 cot cuon muot
            int rx = X + 232, ry = Y + 34, rw = 200, rh = 210;
            ZeusUI.DrawDragonBtn(g, rx, ry, 97, 19, currIndex == 0 ? 1 : 0, "TÚI ĐỒ");
            ZeusUI.DrawDragonBtn(g, rx + 103, ry, 97, 19, currIndex == 1 ? 1 : 0, "RƯƠNG ĐỒ");

            if (GameCanvas.isPointerHoldIn(rx, ry, 97, 19) && ZeusUI.IsTap())
            {
                currIndex = 0;
                InitScroll();
                GameCanvas.clearAllPointerEvent();
            }
            else if (GameCanvas.isPointerHoldIn(rx + 103, ry, 97, 19) && ZeusUI.IsTap())
            {
                currIndex = 1;
                InitScroll();
                GameCanvas.clearAllPointerEvent();
            }

            int gx = rx, gy = ry + 23, gw = rw, gh = rh - 23;
            g.setColor(0x16243D);
            g.fillRect(gx, gy, gw, gh, 4);
            g.setColor(0xC99945);
            g.drawRect(gx, gy, gw - 1, gh - 1);

            Item[] items = (currIndex == 0) ? Char.myCharz().arrItemBag : Char.myCharz().arrItemBox;
            int itemLen = (items != null) ? items.Length : 25;
            int expectedRows = (int)System.Math.Max(5, System.Math.Ceiling(itemLen / 5.0));
            if (scrollBag == null || numRow2 != expectedRows) InitScroll();

            g.setClip(gx + 2, gy + 2, gw - 4, gh - 4);
            g.translate(0, -scrollBag.cmy);
            for (int row = 0; row < numRow2; row++)
            {
                for (int col = 0; col < numCol2; col++)
                {
                    int sx = gx + 7 + col * 38;
                    int sy = gy + 5 + row * 38;
                    int index = row * numCol2 + col;
                    bool isSel = (isItemInfo && selected == index && ((currIndex == 0 && typePaint == TypePaint.typeBag) || (currIndex == 1 && typePaint == TypePaint.typeBox)));
                    DrawSlotBox(g, sx, sy, 34, 34, isSel, false);

                    if (items != null && index < items.Length && items[index] != null && items[index].template != null)
                    {
                        SmallImage.drawSmallImage(g, items[index].template.iconID, sx + 17, sy + 15, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                        if (items[index].quantity > 1)
                        {
                            mFont.tahoma_7_yellow.drawString(g, NinjaUtil.getMoneys(items[index].quantity), sx + 32, sy + 23, mFont.RIGHT);
                        }
                        if (GameCanvas.isPointerHoldIn(sx, sy - scrollBag.cmy, 34, 34)
                            && GameCanvas.isPointerHoldIn(gx, gy, gw, gh) && ZeusUI.IsTap())
                        {
                            isBody = false;
                            itemDetails = items[index];
                            isItemInfo = true;
                            typePaint = (currIndex == 0) ? TypePaint.typeBag : TypePaint.typeBox;
                            selected = (sbyte)index;
                            InitScrollInfo();
                            GameCanvas.clearAllPointerEvent();
                        }
                    }
                }
            }
            g.reset();

            // 4. Popup chi tiet vat pham (de len cot trai)
            paintItemDetails(g, lx, ly, lw, lh);

            if (GameScr.info1 != null) GameScr.info1.paint(g);
        }

        private void paintItemDetails(mGraphics g, int x, int y, int w, int h)
        {
            try
            {
                if (!isItemInfo || itemDetails == null) return;
                ZeusUI.DrawParchmentBox(g, x, y, w, h);
                SmallImage.drawSmallImage(g, itemDetails.template.iconID, x + 16, y + 16, 0, mGraphics.VCENTER | mGraphics.HCENTER);

                ZeusUI.DrawDragonBtn(g, x + w - 21, y + 4, 17, 16, 1, "X");
                if (GameCanvas.isPointerHoldIn(x + w - 23, y + 2, 22, 20) && ZeusUI.IsTap())
                {
                    isItemInfo = false;
                    itemDetails = null;
                    isBody = true;
                    GameCanvas.clearAllPointerEvent();
                    return;
                }

                mFont.tahoma_7b_blue.drawString(g, itemDetails.template.name, x + 32, y + 6, 0);
                GameCanvas.panel.addItemDetail(itemDetails);
                var cp = GameCanvas.panel.cp;
                if (cp != null)
                {
                    if (cp.maxStarSlot > 0)
                    {
                        for (int j = 0; j < System.Math.Min(18, (int)cp.maxStarSlot); j++)
                            g.drawImage(Panel.imgMaxStar, x + 32 + j * 9, y + 19);
                    }
                    if (cp.starSlot > 0)
                    {
                        for (int k = 0; k < System.Math.Min(18, (int)cp.starSlot); k++)
                            g.drawImage(Panel.imgStar, x + 32 + k * 9, y + 19);
                    }
                }

                g.setColor(0xC99945);
                g.fillRect(x + 6, y + 32, w - 12, 1);

                g.setClip(x + 6, y + 35, w - 12, h - 84);
                if (scrollInfo != null) g.translate(scrollInfo.cmx, -scrollInfo.cmy);
                int yPaint = y + 37;
                if (itemDetails.quantity > 0)
                {
                    mFont.tahoma_7b_red.drawString(g, "Số lượng: " + NinjaUtil.getMoneys(itemDetails.quantity), x + 8, yPaint, 0);
                    yPaint += 12;
                }
                if (itemDetails.itemOption != null)
                {
                    for (int i = 0; i < itemDetails.itemOption.Length; i++)
                    {
                        if (itemDetails.itemOption[i] != null && itemDetails.itemOption[i].optionTemplate != null
                            && itemDetails.itemOption[i].optionTemplate.id != 107 && itemDetails.itemOption[i].optionTemplate.id != 102)
                        {
                            List<string> opLines = BreakStringIntoLines(itemDetails.itemOption[i].getOptionString(), w - 18, mFont.tahoma_7_green);
                            for (int f = 0; f < opLines.Count; f++)
                            {
                                mFont.tahoma_7_green.drawString(g, opLines[f], x + 8, yPaint, 0);
                                yPaint += 12;
                            }
                        }
                    }
                }
                List<string> lines = BreakStringIntoLines(itemDetails.template.description, w - 18, mFont.tahoma_7_grey);
                for (int k = 0; k < lines.Count; k++)
                {
                    mFont.tahoma_7_grey.drawString(g, lines[k], x + 8, yPaint + k * 11, 0);
                }
                g.reset();

                // Cac nut thao tac chuan ZeusUI
                int btnY1 = y + h - 44;
                int btnY2 = y + h - 23;
                if (typePaint == TypePaint.typeBody || typePaint == TypePaint.typeBox)
                {
                    ZeusUI.DrawDragonBtn(g, x + 8, btnY2, w - 16, 18, 2, "LẤY RA");
                    if (GameCanvas.isPointerHoldIn(x + 8, btnY2, w - 16, 18) && ZeusUI.IsTap())
                    {
                        perform(1, null);
                        GameCanvas.clearAllPointerEvent();
                    }
                }
                else
                {
                    int bw = (w - 22) / 2;
                    ZeusUI.DrawDragonBtn(g, x + 8, btnY1, bw, 18, 2, "DÙNG");
                    ZeusUI.DrawDragonBtn(g, x + 14 + bw, btnY1, bw, 18, 0, "CẤT VÀO");
                    ZeusUI.DrawDragonBtn(g, x + 8, btnY2, bw, 18, 0, "CHO ĐỆ");
                    ZeusUI.DrawDragonBtn(g, x + 14 + bw, btnY2, bw, 18, 1, "VỨT RA");

                    if (GameCanvas.isPointerHoldIn(x + 8, btnY1, bw, 18) && ZeusUI.IsTap()) { perform(2, null); GameCanvas.clearAllPointerEvent(); }
                    else if (GameCanvas.isPointerHoldIn(x + 14 + bw, btnY1, bw, 18) && ZeusUI.IsTap()) { perform(4, null); GameCanvas.clearAllPointerEvent(); }
                    else if (GameCanvas.isPointerHoldIn(x + 8, btnY2, bw, 18) && ZeusUI.IsTap()) { perform(5, null); GameCanvas.clearAllPointerEvent(); }
                    else if (GameCanvas.isPointerHoldIn(x + 14 + bw, btnY2, bw, 18) && ZeusUI.IsTap()) { perform(3, null); GameCanvas.clearAllPointerEvent(); }
                }
            }
            catch (Exception e) { Debug.LogError(e.ToString()); }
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
            switch (idAction)
            {
                case 1:
                    if (GameScr.gI().isBagFull()) GameScr.info1.addInfo("|2|Hành Trang Đã Đầy!", 0);
                    else if (typePaint == TypePaint.typeBody) Service.gI().getItem(Panel.BODY_BAG, (sbyte)selected);
                    else Service.gI().getItem(Panel.BOX_BAG, (sbyte)selected);
                    isItemInfo = false;
                    isBody = true;
                    break;
                case 2:
                    if (itemDetails != null && !itemDetails.isTypeBody())
                        Service.gI().useItem(0, 1, (sbyte)itemDetails.indexUI, -1);
                    else
                        Service.gI().getItem(Panel.BAG_BODY, (sbyte)selected);
                    isItemInfo = false;
                    isBody = true;
                    break;
                case 3:
                    if (itemDetails != null) Service.gI().useItem(2, 1, (sbyte)itemDetails.indexUI, -1);
                    isItemInfo = false;
                    isBody = true;
                    break;
                case 4:
                    if (GameScr.gI().isBoxFull()) GameScr.info1.addInfo("|2|Rương Đồ Đã Đầy!", 0);
                    else Service.gI().getItem(Panel.BAG_BOX, (sbyte)selected);
                    isItemInfo = false;
                    isBody = true;
                    break;
                case 5:
                    Service.gI().getItem(Panel.BAG_PET, (sbyte)selected);
                    isItemInfo = false;
                    isBody = true;
                    break;
                case 1000:
                    GameCanvas.panel.setTypeMain();
                    GameCanvas.panel.show();
                    break;
                case 999:
                    isShow = true;
                    isBody = true;
                    isItemInfo = false;
                    InitScroll();
                    break;
            }
        }
    }
}

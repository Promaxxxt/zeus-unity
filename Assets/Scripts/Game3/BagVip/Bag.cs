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
            H = 248;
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
            int gx = X + 224;
            int gy = Y + 67;
            int gw = 172;
            int gh = 154;
            Item[] items = currIndex == 0 ? Char.myCharz().arrItemBag : Char.myCharz().arrItemBox;
            int len = (items != null) ? items.Length : 25;
            numCol2 = 5;
            numRow2 = (int)System.Math.Max(5, System.Math.Ceiling(len / 5.0));
            scrollBag = new Scroll();
            scrollBag.setStyle(numCol2 * numRow2, 33, gx, gy, gw, gh, true, 5);
        }

        private void InitScrollInfo()
        {
            int lx = X + 44;
            int ly = Y + 47;
            int lw = 176;
            int lh = 174;
            GameCanvas.clearAllPointerEvent();
            scrollInfo = new Scroll();
            scrollInfo.clear();
            if (itemDetails != null)
            {
                int optCount = (itemDetails.itemOption != null) ? itemDetails.itemOption.Length : 0;
                List<string> lines = BreakStringIntoLines(itemDetails.template != null ? itemDetails.template.description : "", lw - 14, mFont.tahoma_7_grey);
                scrollInfo.setStyle(optCount + lines.Count + 4, 13, lx + 5, ly + 32, lw - 10, lh - 76, true, 1);
            }
        }

        private void DrawDragonSlot(mGraphics g, int sx, int sy, int sw, int sh, bool isHighlight, bool isGold, bool isBanCo)
        {
            // Dong bo o vat pham nen kem giay co + vien vang dong cua Suu Tam Nats
            g.setColor(0x1C150E);
            g.fillRect(sx, sy, sw, sh);
            int border = isGold ? 0xFFE066 : (isHighlight ? 0xFF7B29 : (isBanCo ? 0x38BDF8 : 0xC99945));
            g.setColor(border);
            g.fillRect(sx + 1, sy + 1, sw - 2, sh - 2);
            int fill = isGold ? 0xFFF3C4 : (isHighlight ? 0xFFF6DF : 0xF5E7C6);
            g.setColor(fill);
            g.fillRect(sx + 2, sy + 2, sw - 4, sh - 4);
        }

        private void DrawBodySlot(mGraphics g, int sx, int sy, int sw, int sh, int bodyIdx, bool isGold)
        {
            bool isBanCo = (bodyIdx == 14);
            DrawDragonSlot(g, sx, sy, sw, sh, false, isGold, isBanCo);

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
                mFont lblFont = isGold ? mFont.tahoma_7b_red : mFont.tahoma_7_grey;
                lblFont.drawString(g, BODY_LABELS[bodyIdx], sx + sw / 2, sy + sh / 2 - 5, mFont.CENTER);
            }
        }

        public void Paint(mGraphics g)
        {
            if (!isShow) return;
            if (ZeusUI.bgDragon1Col == null) ZeusUI.Load();

            X = (GameCanvas.w - W) / 2;
            Y = (GameCanvas.h - H) / 2;

            // 1. Khung Dragon UI dong bo 100% voi Suu Tam Nats & Vong Quay NroNats
            ZeusUI.DrawDragonFrame(g, false, X, Y, "HÀNH TRANG", "");

            // Thanh tien te tren dai giay co (X + 84, Y + 29)
            int curY = Y + 32;
            g.drawImage(Panel.imgXu, X + 89, curY, 3);
            mFont.tahoma_7b_dark.drawString(g, Char.myCharz().xuStr + string.Empty, X + 97, Y + 27, mFont.LEFT);

            g.drawImage(Panel.imgLuong, X + 168, curY, 3);
            mFont.tahoma_7b_green2.drawString(g, Char.myCharz().luongStr + string.Empty, X + 176, Y + 27, mFont.LEFT);

            g.drawImage(Panel.imgLuongKhoa, X + 230, curY, 3);
            mFont.tahoma_7b_red.drawString(g, Char.myCharz().luongKhoaStr + string.Empty, X + 238, Y + 27, mFont.LEFT);

            g.drawImage(Panel.imgSlThoiVang, X + 298, curY, 3);
            mFont.tahoma_7b_dark.drawString(g, NinjaUtil.getMoneys(GetItemQuantity(457)), X + 308, Y + 27, mFont.LEFT);

            // Nut X do tich hop san tren khung Dragon (X + 378, Y + 8, 50x50)
            if (GameCanvas.isPointerHoldIn(X + 378, Y + 8, 50, 50) && ZeusUI.IsTap())
            {
                isItemInfo = false;
                isBody = true;
                isShow = false;
                GameCanvas.clearAllPointerEvent();
                return;
            }

            // 2. Cot Trai: Nhan vat + 15 O Trang Bi (0..14) + 1 O Than Khi (15) ben phai nhan vat
            int lx = X + 44, ly = Y + 47, lw = 176, lh = 174;
            if (isBody)
            {
                g.setColor(0x111E2B);
                g.fillRect(lx, ly, lw, lh, 3);
                g.setColor(0xC99945);
                g.drawRect(lx, ly, lw - 1, lh - 1);

                var c = Char.myCharz();
                mFont.tahoma_7b_yellow.drawString(g, "SM: " + Res.formatNumber(c.cPower), lx + lw / 2, ly + 2, mFont.CENTER);

                // Nhan vat o giua (lech trai nhe nhuong cho cho O Than Khi ben phai)
                int cx = lx + 72;
                int cy = ly + 77;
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
                    DrawBodySlot(g, lx + 4, ly + 14 + r * 22, 20, 20, r, false);
                }

                // Cot phai 5 o (index 5..9)
                for (int r = 0; r < 5; r++)
                {
                    DrawBodySlot(g, lx + lw - 24, ly + 14 + r * 22, 20, 20, r + 5, false);
                }

                // O THAN KHI (index 15) dat ngay ben phai nhan vat
                int tkX = lx + 106;
                int tkY = ly + 48;
                DrawBodySlot(g, tkX, tkY, 24, 24, 15, true);
                mFont.tahoma_7_yellow.drawString(g, "Thần Khí", tkX + 12, tkY + 25, mFont.CENTER);

                // Hang duoi 5 o (index 10..14, o 14 = Ban Co Nats)
                for (int k = 0; k < 5; k++)
                {
                    int bx = lx + 11 + k * 33;
                    DrawBodySlot(g, bx, ly + 124, 20, 20, 10 + k, false);
                }

                // Bang chi so nhan vat gon duoi day
                int sx = lx + 3, sy = ly + 146, sw = lw - 6, sh = 26;
                g.setColor(0x0B1520);
                g.fillRect(sx, sy, sw, sh, 2);
                g.setColor(0x8F7232);
                g.drawRect(sx, sy, sw - 1, sh - 1);

                mFont.tahoma_7_yellow.drawString(g, "DEF:", sx + 4, sy + 2, mFont.LEFT);
                mFont.tahoma_7_white.drawString(g, NinjaUtil.getMoneys(c.cDefull), sx + 28, sy + 2, mFont.LEFT);

                mFont.tahoma_7_yellow.drawString(g, "CRIT:", sx + 4, sy + 13, mFont.LEFT);
                mFont.tahoma_7_white.drawString(g, NinjaUtil.getMoneys(c.cCriticalFull) + "%", sx + 30, sy + 13, mFont.LEFT);

                int rxStat = sx + 74;
                int barW = 46;
                mFont.tahoma_7_yellow.drawString(g, "HP", rxStat, sy + 2, mFont.LEFT);
                g.setColor(0x2B1117);
                g.fillRect(rxStat + 15, sy + 3, barW, 8);
                long hpMax = System.Math.Max(1L, (long)c.cHPFull);
                int hpW = (int)System.Math.Min(barW, System.Math.Max(0L, c.cHP * barW / hpMax));
                g.setColor(0xDC2626);
                g.fillRect(rxStat + 15, sy + 3, hpW, 8);
                mFont.tahoma_7_white.drawString(g, Res.formatNumber2(c.cHP), rxStat + 15 + barW / 2, sy + 1, mFont.CENTER);

                mFont.tahoma_7_yellow.drawString(g, "DMG", rxStat, sy + 13, mFont.LEFT);
                mFont.tahoma_7_white.drawString(g, NinjaUtil.getMoneys(c.cDamFull), rxStat + 23, sy + 13, mFont.LEFT);

                // MP mini o ben phai cung
                mFont.tahoma_7_blue.drawString(g, "KI:" + Res.formatNumber2(c.cMP), sx + sw - 3, sy + 2, mFont.RIGHT);
            }

            // 3. Cot Phai: Tab TUI DO / RUONG DO + Luoi 5 cot o kem giay co
            int rx = X + 224, ry = Y + 47, rw = 172, rh = 174;
            ZeusUI.DrawDragonBtn(g, rx, ry, 84, 17, currIndex == 0 ? 1 : 0, "TÚI ĐỒ");
            ZeusUI.DrawDragonBtn(g, rx + 88, ry, 84, 17, currIndex == 1 ? 1 : 0, "RƯƠNG ĐỒ");

            if (GameCanvas.isPointerHoldIn(rx, ry, 84, 17) && ZeusUI.IsTap())
            {
                currIndex = 0;
                InitScroll();
                GameCanvas.clearAllPointerEvent();
            }
            else if (GameCanvas.isPointerHoldIn(rx + 88, ry, 84, 17) && ZeusUI.IsTap())
            {
                currIndex = 1;
                InitScroll();
                GameCanvas.clearAllPointerEvent();
            }

            int gx = rx, gy = ry + 20, gw = rw, gh = rh - 20;
            g.setColor(0x111E2B);
            g.fillRect(gx, gy, gw, gh, 3);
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
                    int sx = gx + 5 + col * 33;
                    int sy = gy + 4 + row * 33;
                    int index = row * numCol2 + col;
                    bool isSel = (isItemInfo && selected == index && ((currIndex == 0 && typePaint == TypePaint.typeBag) || (currIndex == 1 && typePaint == TypePaint.typeBox)));
                    DrawDragonSlot(g, sx, sy, 30, 30, isSel, false, false);

                    if (items != null && index < items.Length && items[index] != null && items[index].template != null)
                    {
                        SmallImage.drawSmallImage(g, items[index].template.iconID, sx + 15, sy + 13, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                        if (items[index].quantity > 1)
                        {
                            mFont.tahoma_7b_red.drawString(g, NinjaUtil.getMoneys(items[index].quantity), sx + 28, sy + 19, mFont.RIGHT);
                        }
                        if (GameCanvas.isPointerHoldIn(sx, sy - scrollBag.cmy, 30, 30)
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
                SmallImage.drawSmallImage(g, itemDetails.template.iconID, x + 15, y + 15, 0, mGraphics.VCENTER | mGraphics.HCENTER);

                ZeusUI.DrawDragonBtn(g, x + w - 20, y + 3, 17, 15, 1, "X");
                if (GameCanvas.isPointerHoldIn(x + w - 22, y + 1, 21, 19) && ZeusUI.IsTap())
                {
                    isItemInfo = false;
                    itemDetails = null;
                    isBody = true;
                    GameCanvas.clearAllPointerEvent();
                    return;
                }

                mFont.tahoma_7b_blue.drawString(g, itemDetails.template.name, x + 29, y + 5, 0);
                GameCanvas.panel.addItemDetail(itemDetails);
                var cp = GameCanvas.panel.cp;
                if (cp != null)
                {
                    if (cp.maxStarSlot > 0)
                    {
                        for (int j = 0; j < System.Math.Min(18, (int)cp.maxStarSlot); j++)
                            g.drawImage(Panel.imgMaxStar, x + 29 + j * 7, y + 18);
                    }
                    if (cp.starSlot > 0)
                    {
                        for (int k = 0; k < System.Math.Min(18, (int)cp.starSlot); k++)
                            g.drawImage(Panel.imgStar, x + 29 + k * 7, y + 18);
                    }
                }

                g.setColor(0xC99945);
                g.fillRect(x + 5, y + 29, w - 10, 1);

                g.setClip(x + 5, y + 31, w - 10, h - 75);
                if (scrollInfo != null) g.translate(scrollInfo.cmx, -scrollInfo.cmy);
                int yPaint = y + 33;
                if (itemDetails.quantity > 0)
                {
                    mFont.tahoma_7b_red.drawString(g, "Số lượng: " + NinjaUtil.getMoneys(itemDetails.quantity), x + 7, yPaint, 0);
                    yPaint += 11;
                }
                if (itemDetails.itemOption != null)
                {
                    for (int i = 0; i < itemDetails.itemOption.Length; i++)
                    {
                        if (itemDetails.itemOption[i] != null && itemDetails.itemOption[i].optionTemplate != null
                            && itemDetails.itemOption[i].optionTemplate.id != 107 && itemDetails.itemOption[i].optionTemplate.id != 102)
                        {
                            ItemOption _io = itemDetails.itemOption[i];
                            bool _isSet = _io.optionTemplate.name != null && _io.optionTemplate.name.StartsWith("$");
                            string _optTxt = _isSet ? _io.getOptiongColor() : _io.getOptionString();
                            if (!string.IsNullOrEmpty(_optTxt))
                            {
                                mFont _optFont = mFont.tahoma_7b_green2;
                                if (_isSet)
                                {
                                    bool _active = (_io.param == 1);
                                    if (!_active && typePaint == TypePaint.typeBody && Char.myCharz().arrItemBody != null)
                                    {
                                        int _cnt = 0;
                                        int _oid = _io.optionTemplate.id;
                                        for (int _b = 0; _b < 5 && _b < Char.myCharz().arrItemBody.Length; _b++)
                                        {
                                            Item _bi = Char.myCharz().arrItemBody[_b];
                                            if (_bi != null && _bi.itemOption != null)
                                            {
                                                for (int _k = 0; _k < _bi.itemOption.Length; _k++)
                                                {
                                                    if (_bi.itemOption[_k] != null && _bi.itemOption[_k].optionTemplate != null && _bi.itemOption[_k].optionTemplate.id == _oid)
                                                    {
                                                        _cnt++;
                                                        break;
                                                    }
                                                }
                                            }
                                        }
                                        if (_cnt >= 5) _active = true;
                                    }
                                    _optFont = _active ? mFont.tahoma_7b_red : mFont.tahoma_7_grey;
                                }
                                List<string> opLines = BreakStringIntoLines(_optTxt, w - 14, _optFont);
                                for (int f = 0; f < opLines.Count; f++)
                                {
                                    _optFont.drawString(g, opLines[f], x + 7, yPaint, 0);
                                    yPaint += 11;
                                }
                            }
                        }
                    }
                }
                List<string> lines = BreakStringIntoLines(itemDetails.template.description, w - 14, mFont.tahoma_7_grey);
                for (int k = 0; k < lines.Count; k++)
                {
                    mFont.tahoma_7_grey.drawString(g, lines[k], x + 7, yPaint + k * 10, 0);
                }
                g.reset();

                // Cac nut thao tac Dragon UI
                int btnY1 = y + h - 40;
                int btnY2 = y + h - 20;
                if (typePaint == TypePaint.typeBody || typePaint == TypePaint.typeBox)
                {
                    ZeusUI.DrawDragonBtn(g, x + 6, btnY2, w - 12, 16, 2, "LẤY RA");
                    if (GameCanvas.isPointerHoldIn(x + 6, btnY2, w - 12, 16) && ZeusUI.IsTap())
                    {
                        perform(1, null);
                        GameCanvas.clearAllPointerEvent();
                    }
                }
                else
                {
                    int bw = (w - 16) / 2;
                    ZeusUI.DrawDragonBtn(g, x + 6, btnY1, bw, 16, 2, "DÙNG");
                    ZeusUI.DrawDragonBtn(g, x + 10 + bw, btnY1, bw, 16, 0, "CẤT VÀO");
                    ZeusUI.DrawDragonBtn(g, x + 6, btnY2, bw, 16, 0, "CHO ĐỆ");
                    ZeusUI.DrawDragonBtn(g, x + 10 + bw, btnY2, bw, 16, 1, "VỨT RA");

                    if (GameCanvas.isPointerHoldIn(x + 6, btnY1, bw, 16) && ZeusUI.IsTap()) { perform(2, null); GameCanvas.clearAllPointerEvent(); }
                    else if (GameCanvas.isPointerHoldIn(x + 10 + bw, btnY1, bw, 16) && ZeusUI.IsTap()) { perform(4, null); GameCanvas.clearAllPointerEvent(); }
                    else if (GameCanvas.isPointerHoldIn(x + 6, btnY2, bw, 16) && ZeusUI.IsTap()) { perform(5, null); GameCanvas.clearAllPointerEvent(); }
                    else if (GameCanvas.isPointerHoldIn(x + 10 + bw, btnY2, bw, 16) && ZeusUI.IsTap()) { perform(3, null); GameCanvas.clearAllPointerEvent(); }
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

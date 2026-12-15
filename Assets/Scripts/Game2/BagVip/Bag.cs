using Game2.Assets.src.e;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Game2.BagVip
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
            if (isItemInfo)
                updateScroll(scrollInfo);
            else
                updateScroll(scrollBag);
        }

        public void updateScroll(Scroll sc)
        {
            if (sc != null && sc.cmyLim > 0 && !GameCanvas.isPointerClick)
            {
                ScrollResult s = sc.updateKey();
                if (sc.cmy < 0 && !s.isDowning) sc.cmy -= sc.cmy / 2;
                else if (sc.cmy > sc.cmyLim && !s.isDowning) sc.cmy -= (sc.cmy - sc.cmyLim + 6) / 2;
                if (s.isDowning) GameCanvas.isPointerMove = false;
                if (sc == scrollBag && s.isFinish && s.selected >= 0)
                {
                    Item[] items = (currIndex == 0) ? Char.myCharz().arrItemBag : Char.myCharz().arrItemBox;
                    if (items != null && s.selected < items.Length && items[s.selected] != null && items[s.selected].template != null)
                    {
                        isBody = false;
                        itemDetails = items[s.selected];
                        isItemInfo = true;
                        typePaint = (currIndex == 0) ? TypePaint.typeBag : TypePaint.typeBox;
                        selected = s.selected;
                        InitScrollInfo();
                        ZeusSfx.PlayClick();
                        GameCanvas.clearAllPointerEvent();
                        return;
                    }
                }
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
            ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent();
            scrollInfo = new Scroll();
            scrollInfo.clear();
            if (itemDetails != null)
            {
                int optCount = (itemDetails.itemOption != null) ? itemDetails.itemOption.Length : 0;
                List<string> lines = BreakStringIntoLines(itemDetails.template != null ? itemDetails.template.description : "", lw - 14, mFont.tahoma_7_grey);
                scrollInfo.setStyle(optCount + lines.Count + 4, 13, lx + 5, ly + 32, lw - 10, lh - 76, true, 1);
            }
        }

        private void DrawCurrencyPill(mGraphics g, int px, int py, int pw, int ph, Image icon, string val, mFont fnt)
        {
            g.setColor(0x5A3D18);
            g.fillRect(px, py, pw, ph, 2);
            g.setColor(0xF7E8C8);
            g.fillRect(px + 1, py + 1, pw - 2, ph - 2, 2);
            if (icon != null) g.drawImage(icon, px + 8, py + ph / 2, 3);
            fnt.drawString(g, val, px + 16, py + 2, mFont.LEFT);
        }

        private void DrawDragonSlot(mGraphics g, int sx, int sy, int sw, int sh, bool isHighlight, bool isGold, bool isBanCo)
        {
            g.setColor(0x1C150E);
            g.fillRect(sx, sy, sw, sh, 2);
            int border = isGold ? 0xFFE066 : (isHighlight ? 0xFF7B29 : (isBanCo ? 0x38BDF8 : 0xD4AF37));
            g.setColor(border);
            g.fillRect(sx + 1, sy + 1, sw - 2, sh - 2, 2);
            int fill = isGold ? 0x2B1E0E : (isHighlight ? 0xFFF6DF : 0xF5E7C6);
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
                ZeusSlotBg.DrawSlotBg(g, item, sx, sy, sw, sh);
                SmallImage.drawSmallImage(g, item.template.iconID, sx + sw / 2, sy + sh / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                if (!isItemInfo && GameCanvas.isPointerHoldIn(sx, sy, sw, sh) && ZeusUI.IsTap())
                {
                    isBody = false;
                    itemDetails = item;
                    isItemInfo = true;
                    typePaint = TypePaint.typeBody;
                    selected = bodyIdx;
                    InitScrollInfo();
                    ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent();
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
            if (ZeusUI.bgDragon1Col == null) ZeusUI.Load();

            X = (GameCanvas.w - W) / 2;
            Y = (GameCanvas.h - H) / 2;

            ZeusUI.DrawDragonFrame(g, false, X, Y, "HÀNH TRANG", "");

            DrawCurrencyPill(g, X + 84, Y + 27, 66, 14, Panel.imgXu, Char.myCharz().xuStr + string.Empty, mFont.tahoma_7b_dark);
            DrawCurrencyPill(g, X + 153, Y + 27, 56, 14, Panel.imgLuong, Char.myCharz().luongStr + string.Empty, mFont.tahoma_7b_green2);
            DrawCurrencyPill(g, X + 212, Y + 27, 56, 14, Panel.imgLuongKhoa, Char.myCharz().luongKhoaStr + string.Empty, mFont.tahoma_7b_red);
            DrawCurrencyPill(g, X + 271, Y + 27, 62, 14, Panel.imgSlThoiVang, NinjaUtil.getMoneys(GetItemQuantity(457)), mFont.tahoma_7b_dark);

            if (GameCanvas.isPointerHoldIn(X + 378, Y + 8, 50, 50) && ZeusUI.IsTap())
            {
                isItemInfo = false;
                isBody = true;
                isShow = false;
                ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent();
                return;
            }

            int lx = X + 44, ly = Y + 47, lw = 176, lh = 174;
            if (isBody)
            {
                g.setColor(0x0E1A22);
                g.fillRect(lx, ly, lw, lh, 3);
                g.setColor(0xD4AF37);
                g.drawRect(lx, ly, lw - 1, lh - 1);

                var c = Char.myCharz();
                ZeusUI.DrawDragonBtn(g, lx + 28, ly + 2, lw - 56, 14, 1, "SM: " + Res.formatNumber(c.cPower));

                int cx = lx + 72;
                int cy = ly + 79;
                g.setColor(0x6E5020);
                g.fillRect(cx - 24, cy + 9, 48, 8, 4);
                g.setColor(0xE8C77B);
                g.fillRect(cx - 22, cy + 10, 44, 5, 3);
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

                for (int r = 0; r < 5; r++)
                {
                    DrawBodySlot(g, lx + 4, ly + 17 + r * 21, 20, 20, r, false);
                    DrawBodySlot(g, lx + lw - 24, ly + 17 + r * 21, 20, 20, r + 5, false);
                }

                int tkX = lx + 106;
                int tkY = ly + 36;
                DrawBodySlot(g, tkX, tkY, 24, 24, 15, true);
                if (Char.myCharz().arrItemBody != null && Char.myCharz().arrItemBody.Length > 15 && Char.myCharz().arrItemBody[15] != null && Char.myCharz().arrItemBody[15].template != null && Char.myCharz().arrItemBody[15].template.id >= 2103 && Char.myCharz().arrItemBody[15].template.id <= 2107)
                {
                    ZeusSlotBg.DrawSlotBg(g, Char.myCharz().arrItemBody[15], tkX, tkY, 24, 24);
                    ZeusThanKhiVfx.DrawUiWeaponSpin(g, Char.myCharz().arrItemBody[15].template.id, tkX + 12, tkY + 12);
                }
                mFont.tahoma_7_yellow.drawString(g, "Thần Khí", tkX + 12, tkY + 25, mFont.CENTER);
                int hcY = ly + 79;
                DrawBodySlot(g, tkX, hcY, 24, 24, 16, true);
                mFont.tahoma_7_yellow.drawString(g, "Hồn Cốt", tkX + 12, hcY + 25, mFont.CENTER);

                for (int k = 0; k < 5; k++)
                {
                    int bx = lx + 11 + k * 33;
                    DrawBodySlot(g, bx, ly + 123, 20, 20, 10 + k, false);
                }

                int sx = lx + 3, sy = ly + 145, sw = lw - 6, sh = 27;
                g.setColor(0x091218);
                g.fillRect(sx, sy, sw, sh, 2);
                g.setColor(0xC99945);
                g.drawRect(sx, sy, sw - 1, sh - 1);
                g.fillRect(sx + 70, sy + 3, 1, sh - 6);

                string clanName = (c.clan != null) ? c.clan.name : "Chưa có";
                if (clanName.Length > 7) clanName = clanName.Substring(0, 6) + "..";
                mFont.tahoma_7_yellow.drawString(g, "Bang:", sx + 3, sy + 2, mFont.LEFT);
                mFont.tahoma_7_white.drawString(g, clanName, sx + 28, sy + 2, mFont.LEFT);

                mFont.tahoma_7_yellow.drawString(g, "DEF:", sx + 3, sy + 10, mFont.LEFT);
                mFont.tahoma_7_white.drawString(g, NinjaUtil.getMoneys(c.cDefull), sx + 28, sy + 10, mFont.LEFT);

                mFont.tahoma_7_yellow.drawString(g, "CRIT:", sx + 3, sy + 18, mFont.LEFT);
                mFont.tahoma_7_white.drawString(g, NinjaUtil.getMoneys(c.cCriticalFull) + "%", sx + 28, sy + 18, mFont.LEFT);

                int rxStat = sx + 74;
                int barW = sw - 94;
                mFont.tahoma_7_yellow.drawString(g, "HP", rxStat, sy + 2, mFont.LEFT);
                g.setColor(0x2B1117);
                g.fillRect(rxStat + 16, sy + 3, barW, 7);
                BigDouble hpMax = c.cHPFull > 1 ? c.cHPFull : BigDouble.One;
                int hpW = (int)System.Math.Min(barW, System.Math.Max(0L, (long)(c.cHP * barW / hpMax)));
                g.setColor(0xDC2626);
                g.fillRect(rxStat + 16, sy + 3, hpW, 7);
                mFont.tahoma_7_white.drawString(g, Res.formatNumber2(c.cHP), rxStat + 16 + barW / 2, sy + 1, mFont.CENTER);

                mFont.tahoma_7_yellow.drawString(g, "MP", rxStat, sy + 10, mFont.LEFT);
                g.setColor(0x0D2238);
                g.fillRect(rxStat + 16, sy + 11, barW, 7);
                BigDouble mpMax = c.cMPFull > 1 ? c.cMPFull : BigDouble.One;
                int mpW = (int)System.Math.Min(barW, System.Math.Max(0L, (long)(c.cMP * barW / mpMax)));
                g.setColor(0x0284C7);
                g.fillRect(rxStat + 16, sy + 11, mpW, 7);
                mFont.tahoma_7_white.drawString(g, Res.formatNumber2(c.cMP), rxStat + 16 + barW / 2, sy + 9, mFont.CENTER);

                mFont.tahoma_7_yellow.drawString(g, "DMG", rxStat, sy + 18, mFont.LEFT);
                mFont.tahoma_7_white.drawString(g, NinjaUtil.NumberText(c.cDamFull), rxStat + 24, sy + 18, mFont.LEFT);
            }

            int rx = X + 224, ry = Y + 47, rw = 172, rh = 174;
            ZeusUI.DrawDragonBtn(g, rx, ry, 84, 17, currIndex == 0 ? 1 : 0, "TÚI ĐỒ");
            ZeusUI.DrawDragonBtn(g, rx + 88, ry, 84, 17, currIndex == 1 ? 1 : 0, "RƯƠNG ĐỒ");

            if (GameCanvas.isPointerHoldIn(rx, ry, 84, 17) && ZeusUI.IsTap())
            {
                currIndex = 0;
                InitScroll();
                ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent();
            }
            else if (GameCanvas.isPointerHoldIn(rx + 88, ry, 84, 17) && ZeusUI.IsTap())
            {
                currIndex = 1;
                InitScroll();
                ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent();
            }

            int gx = rx, gy = ry + 20, gw = rw, gh = rh - 20;
            g.setColor(0x0E1A22);
            g.fillRect(gx, gy, gw, gh, 3);
            g.setColor(0xD4AF37);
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
                        ZeusSlotBg.DrawSlotBg(g, items[index], sx, sy, 30, 30);
                        if (items[index].template.id >= 2103 && items[index].template.id <= 2107) ZeusThanKhiVfx.DrawUiWeaponSpin(g, items[index].template.id, sx + 15, sy + 14); else SmallImage.drawSmallImage(g, items[index].template.iconID, sx + 15, sy + 14, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                        if (items[index].quantity > 1)
                        {
                            string qStr = NinjaUtil.getMoneys(items[index].quantity);
                            int qw = System.Math.Min(26, qStr.Length * 5 + 4);
                            g.setColor(0x161B2B);
                            g.fillRect(sx + 29 - qw, sy + 20, qw, 9, 2);
                            g.setColor(0xC8A048);
                            g.drawRect(sx + 29 - qw, sy + 20, qw - 1, 8);
                            mFont.tahoma_7b_white.drawString(g, qStr, sx + 28, sy + 19, mFont.RIGHT);
                        }
                        if (GameCanvas.isPointerHoldIn(sx, sy - scrollBag.cmy, 30, 30)
                            && GameCanvas.isPointerHoldIn(gx, gy, gw, gh) && ZeusUI.IsTap())
                        {
                            isBody = false;
                            itemDetails = items[index];
                            isItemInfo = true;
                            typePaint = (currIndex == 0) ? TypePaint.typeBag : TypePaint.typeBox;
                            selected = index;
                            InitScrollInfo();
                            ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent();
                        }
                    }
                }
            }
            g.reset();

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
                    ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent();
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
                                mFont _optFont = (_io.optionTemplate.id == 78) ? mFont.tahoma_7b_red : mFont.tahoma_7b_green2;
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

                int btnY1 = y + h - 40;
                int btnY2 = y + h - 20;
                if (typePaint == TypePaint.typeBody || typePaint == TypePaint.typeBox)
                {
                    ZeusUI.DrawDragonBtn(g, x + 6, btnY2, w - 12, 16, 2, "LẤY RA");
                    if (GameCanvas.isPointerHoldIn(x + 6, btnY2, w - 12, 16) && ZeusUI.IsTap())
                    {
                        perform(1, null);
                        ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent();
                    }
                }
                else
                {
                    int bw = (w - 16) / 2;
                    ZeusUI.DrawDragonBtn(g, x + 6, btnY1, bw, 16, 2, "DÙNG");
                    ZeusUI.DrawDragonBtn(g, x + 10 + bw, btnY1, bw, 16, 0, "CẤT VÀO");
                    ZeusUI.DrawDragonBtn(g, x + 6, btnY2, bw, 16, 0, "CHO ĐỆ");
                    ZeusUI.DrawDragonBtn(g, x + 10 + bw, btnY2, bw, 16, 1, "VỨT RA");

                    if (GameCanvas.isPointerHoldIn(x + 6, btnY1, bw, 16) && ZeusUI.IsTap()) { perform(2, null); ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent(); }
                    else if (GameCanvas.isPointerHoldIn(x + 10 + bw, btnY1, bw, 16) && ZeusUI.IsTap()) { perform(4, null); ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent(); }
                    else if (GameCanvas.isPointerHoldIn(x + 6, btnY2, bw, 16) && ZeusUI.IsTap()) { perform(5, null); ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent(); }
                    else if (GameCanvas.isPointerHoldIn(x + 10 + bw, btnY2, bw, 16) && ZeusUI.IsTap()) { perform(3, null); ZeusSfx.PlayClick(); GameCanvas.clearAllPointerEvent(); }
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

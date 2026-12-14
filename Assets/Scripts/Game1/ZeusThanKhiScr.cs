using System;
using System.Collections.Generic;
using System.Text;

namespace Game1
{
    public class ZeusThanKhiScr : mScreen
    {
        private static ZeusThanKhiScr _instance;
        public static ZeusThanKhiScr gI() { if (_instance == null) _instance = new ZeusThanKhiScr(); return _instance; }

        public static int soulLv;
        public static int bacHv = 0;
        public static int activeTkId = 0;
        public static int ownedMask = 0;
        public static int feeXu = 50000;
        public static int cdHours = 0;
        public static bool csbdClaimed = false;
        public static int bossPts = 0;
        public static string[] details = new string[5] { "Đang tải...", "Đang tải...", "Đang tải...", "Đang tải...", "Đang tải..." };


        private static readonly int[] IDS = { 2103, 2104, 2105, 2106, 2107 };
        private static readonly short[] ICONS = { 32760, 32761, 32762, 32763, 32764 };

        private int sel = 0;
        private int scrollY = 0;

        public static void open()
        {
            NatsText.Request();
            ZeusUI.Load();
            sendAction(0, 0);
            gI().scrollY = 0;
            gI().switchToMe();
        }

        public static void sendAction(sbyte sub, sbyte val)
        {
            try
            {
                Message m = new Message((sbyte)121);
                m.writer().writeByte(sub);
                if (sub == 1) m.writer().writeByte(val);
                if (sub == 4 || sub == 6)
                {
                    // Gui muc tieu dang chon (Quai/Boss/PvP) cho Skill 13 Vo Hon
                    Char meF = Char.myCharz();
                    sbyte tType = 0;
                    int tId = -1;
                    if (meF != null)
                    {
                        if (meF.mobFocus != null && meF.mobFocus.status != 0 && meF.mobFocus.hp > 0)
                        {
                            tType = 1;
                            tId = meF.mobFocus.mobId;
                        }
                        else if (meF.charFocus != null)
                        {
                            tType = 2;
                            tId = meF.charFocus.charID;
                        }
                    }
                    m.writer().writeByte(tType);
                    m.writer().writeInt(tId);
                }
                Session_ME.gI().sendMessage(m);
                m.cleanup();
            }
            catch (Exception) { }
        }

        public static void onMessage(Message msg)
        {
            try
            {
                sbyte sub = msg.reader().readByte();
                if (sub == 2)
                {
                    int oid = msg.reader().readInt();
                    int tid = msg.reader().readShort();
                    int tx = msg.reader().readShort();
                    int ty = msg.reader().readShort();
                    int rSlot = 10;
                    int rTier = 6;
                    try { if (msg.reader().available() >= 2) { rSlot = msg.reader().readByte(); rTier = msg.reader().readByte(); } } catch (Exception) { }
                    ZeusThanKhiVfx.SpawnSkillVfx(oid, tid, tx, ty, rSlot, rTier);
                    return;
                }
                if (sub == 5) { ZeusHudTheme.SetThanKhiCooldownSec(msg.reader().readInt()); return; }
                if (sub == 7) { ZeusHudTheme.SetPlanetCooldownSec(msg.reader().readInt()); return; }
                if (sub == 15)
                {
                    int _dhOid = msg.reader().readInt();
                    int _dhMask = msg.reader().readInt();
                    int _dhVip5 = 0;
                    int _dhHv6 = 0;
                    int _dhHh7 = 0;
                    try
                    {
                        if (msg.reader().available() >= 3)
                        {
                            _dhVip5 = msg.reader().readByte();
                            _dhHv6 = msg.reader().readByte();
                            _dhHh7 = msg.reader().readByte();
                        }
                    }
                    catch (Exception) { }
                    ZeusTitleVfx.SetPlayerTitles(_dhOid, _dhMask, _dhVip5, _dhHv6, _dhHh7);
                    return;
                }
                if (sub == 14)
                {
                    int _hcOid = msg.reader().readInt();
                    int _hcIdx = msg.reader().readByte();
                    ZeusHonCotVfx.SetPlayerHonCot(_hcOid, _hcIdx);
                    return;
                }
                if (sub == 8)
                {
                    int oid = msg.reader().readInt();
                    int gen = msg.reader().readByte();
                    int tx = msg.reader().readShort();
                    int ty = msg.reader().readShort();
                    int tkId = 0;
                    try { if (msg.reader().available() >= 2) tkId = msg.reader().readShort(); } catch (Exception) { }
                    ZeusThanKhiVfx.SpawnPlanetVfx(oid, gen, tx, ty, tkId);
                    return;
                }
                if (sub == 9 || sub == 10 || sub == 11)
                {
                    int cnt = msg.reader().readByte();
                    int[] xs = new int[cnt];
                    int[] ys = new int[cnt];
                    for (int k = 0; k < cnt; k++) { xs[k] = msg.reader().readShort(); ys[k] = msg.reader().readShort(); }
                    int tkId = 0;
                    try { if (msg.reader().available() >= 2) tkId = msg.reader().readShort(); } catch (Exception) { }
                    int sGen = (sub == 9) ? 0 : ((sub == 11) ? 1 : 2);
                    ZeusThanKhiVfx.SpawnPlanetStrikes(sGen, xs, ys, tkId);
                    return;
                }
                if (sub == 3)
                {
                    int cid = msg.reader().readInt();
                    int tid = msg.reader().readShort();
                    ZeusThanKhiVfx.SetPlayerThanKhi(cid, tid);
                    return;
                }
                bacHv = msg.reader().readByte();
                activeTkId = msg.reader().readShort();
                ownedMask = msg.reader().readByte();
                feeXu = msg.reader().readInt();
                cdHours = msg.reader().readInt();
                csbdClaimed = msg.reader().readBoolean();
                bossPts = msg.reader().readInt();
                for (int i = 0; i < 5; i++)
                {
                    details[i] = msg.reader().readUTF();
                }
                soulLv = msg.reader().available()>0 ? (msg.reader().readByte() & 255) : ZeusVoHonScr.mySoulLevel;
            }
            catch (Exception) { }
        }

        public override void update() { GameScr.gI().update(); }

        private List<string> WrapLines(string text, int maxW, mFont fnt)
        {
            List<string> res = new List<string>();
            if (string.IsNullOrEmpty(text)) return res;
            string[] paras = text.Split(new[] { '\n' }, StringSplitOptions.None);
            foreach (string para in paras)
            {
                string[] words = para.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                StringBuilder cur = new StringBuilder();
                foreach (string w in words)
                {
                    string test = cur.Length == 0 ? w : cur.ToString() + " " + w;
                    if (fnt.getWidth(test) <= maxW)
                    {
                        if (cur.Length > 0) cur.Append(' ');
                        cur.Append(w);
                    }
                    else
                    {
                        if (cur.Length > 0) { res.Add(cur.ToString()); cur.Clear(); }
                        cur.Append(w);
                    }
                }
                if (cur.Length > 0) res.Add(cur.ToString());
            }
            return res;
        }

        public override void paint(mGraphics g)
        {
            GameScr.gI().paint(g);
            int pw = 440, ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;

            string sub = NatsText.Get("hk.ui.1") + bacHv + NatsText.Get("hk.fee") + NinjaUtil.getMoneys(feeXu) + NatsText.Get("hk.ui.2");
            ZeusUI.DrawDragonFrame(g, false, px, py, NatsText.Get("hk.ui.3"), sub);

            // Cot trai: 5 mon Than Khi
            int lx = px + 44, ly = py + 47, lw = 114;
            for (int i = 0; i < 5; i++)
            {
                int iy = ly + i * 35;
                bool isSel = (i == sel);
                bool owned = (ownedMask & (1 << i)) != 0;
                bool isAct = (activeTkId == IDS[i]);
                ZeusUI.DrawDragonBtn(g, lx, iy, lw, 31, isSel ? 1 : (owned ? 2 : 0), "");
                ZeusThanKhiVfx.DrawUiWeaponSpin(g, IDS[i], lx + 15, iy + 15);
                mFont.tahoma_7b_white.drawString(g, NatsText.Get("hk."+(2103+i)+".name"), lx + 29, iy + 4, mFont.LEFT);
                string tag = isAct ? NatsText.Get("hk.ui.4") : (owned ? NatsText.Get("hk.ui.5") : NatsText.Get("hk.ui.6"));
                mFont tagF = isAct ? mFont.tahoma_7_yellow : (owned ? mFont.tahoma_7_green : mFont.tahoma_7_grey);
                tagF.drawString(g, tag, lx + 29, iy + 16, mFont.LEFT);
            }

            // Cot phai: Thong tin chi tiet + tien do nhiem vu + nut hanh dong
            int rx = px + 162, ry = py + 47, rw = 234, rh = 148;
            ZeusUI.DrawParchmentBox(g, rx, ry, rw, rh);
            ZeusThanKhiVfx.DrawUiWeaponSpin(g, IDS[sel], rx + 18, ry + 16);
            mFont.tahoma_7b_red.drawString(g, NatsText.Get("hk."+(2103+sel)+".name").ToUpper(), rx + 34, ry + 5, mFont.LEFT);
            string cdTxt = (cdHours > 0) ? (NatsText.Get("hk.ui.7") + (cdHours / 24) + NatsText.Get("hk.ui.8") + (cdHours % 24) + NatsText.Get("hk.ui.9")) : (NatsText.Get("hk.ui.10") + NinjaUtil.getMoneys(feeXu) + NatsText.Get("hk.ui.11"));
            mFont.tahoma_7b_dark.drawString(g, cdTxt, rx + 34, ry + 17, mFont.LEFT);
            g.setColor(0xC99945);
            g.fillRect(rx + 6, ry + 30, rw - 12, 1);

            List<string> lines = WrapLines(details[sel], rw - 16, mFont.tahoma_7b_dark);
            int maxScroll = System.Math.Max(0, lines.Count * 11 - (rh - 38));
            if (scrollY > maxScroll) scrollY = maxScroll;
            if (scrollY < 0) scrollY = 0;

            g.setClip(rx + 6, ry + 33, rw - 12, rh - 37);
            for (int k = 0; k < lines.Count; k++)
            {
                int yy = ry + 34 + k * 11 - scrollY;
                mFont lf = (lines[k].StartsWith("CHỈ SỐ") || lines[k].StartsWith("KỸ NĂNG")) ? mFont.tahoma_7b_red : mFont.tahoma_7b_dark;
                lf.drawString(g, lines[k], rx + 8, yy, mFont.LEFT);
            }
            g.reset();

            // Nut cuon len/xuong nho neu dai
            if (maxScroll > 0)
            {
                ZeusUI.DrawDragonBtn(g, rx + rw - 20, ry + 34, 15, 14, 0, "^");
                ZeusUI.DrawDragonBtn(g, rx + rw - 20, ry + rh - 18, 15, 14, 0, "v");
            }

            // Nut hanh dong duoi day
            int by = py + 199;
            bool selOwned = (ownedMask & (1 << sel)) != 0;
            string mainLbl;
            int mainStyle = 2;
            if (bacHv < 10 || soulLv < 100)
            {
                mainLbl = bacHv >= 10 ? NatsText.Get("hk.ui.12") : NatsText.Get("hk.ui.13") + bacHv + "/10)";
                mainStyle = 0;
            }
            else if (!selOwned)
            {
                mainLbl = (ownedMask == 0 ? NatsText.Get("hk.ui.14") : NatsText.Get("hk.ui.15")) + NinjaUtil.getMoneys(feeXu) + NatsText.Get("hk.ui.16");
                mainStyle = 1;
            }
            else
            {
                mainLbl = (sel == 2) ? NatsText.Get("hk.ui.17") : NatsText.Get("hk.ui.18");
                mainStyle = 2;
            }

            if (sel == 3 && csbdClaimed)
            {
                ZeusUI.DrawDragonBtn(g, rx, by, 114, 22, mainStyle, mainLbl);
                ZeusUI.DrawDragonBtn(g, rx + 118, by, 116, 22, 1, NatsText.Get("hk.ui.19"));
            }
            else
            {
                ZeusUI.DrawDragonBtn(g, rx, by, rw, 22, mainStyle, mainLbl);
            }
        }

        public override void updateKey()
        {
            if (ChatPopup.serverChatPopUp != null) { ChatPopup.serverChatPopUp.updateKey(); if (GameCanvas.isPointerJustRelease) { if (ChatPopup.serverChatPopUp.cmdNextLine != null) ChatPopup.serverChatPopUp.cmdNextLine.performAction(); else ChatPopup.serverChatPopUp = null; GameCanvas.isPointerJustRelease = false; } return; }
            if (ChatPopup.currChatPopup != null) { ChatPopup.currChatPopup.updateKey(); if (GameCanvas.isPointerJustRelease) { if (ChatPopup.currChatPopup.cmdNextLine != null) ChatPopup.currChatPopup.cmdNextLine.performAction(); else ChatPopup.currChatPopup = null; GameCanvas.isPointerJustRelease = false; } return; }
            if (!ZeusUI.IsTap()) return;

            int pw = 440, ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;

            // Nut X dong
            if (GameCanvas.isPointerHoldIn(px + 378, py + 8, 50, 50))
            {
                GameCanvas.clearAllPointerEvent();
                GameScr.gI().switchToMe();
                return;
            }

            // Chon 1 trong 5 Than Khi
            int lx = px + 44, ly = py + 47, lw = 114;
            for (int i = 0; i < 5; i++)
            {
                if (GameCanvas.isPointerHoldIn(lx, ly + i * 35, lw, 31))
                {
                    sel = i;
                    scrollY = 0;
                    GameCanvas.clearAllPointerEvent();
                    return;
                }
            }

            int rx = px + 162, ry = py + 47, rw = 234, rh = 148;
            if (GameCanvas.isPointerHoldIn(rx + rw - 24, ry + 30, 22, 22)) { scrollY = System.Math.Max(0, scrollY - 33); GameCanvas.clearAllPointerEvent(); return; }
            if (GameCanvas.isPointerHoldIn(rx + rw - 24, ry + rh - 22, 22, 22)) { scrollY += 33; GameCanvas.clearAllPointerEvent(); return; }

            // Nut hanh dong
            int by = py + 199;
            if (sel == 3 && csbdClaimed)
            {
                if (GameCanvas.isPointerHoldIn(rx, by, 114, 22)) { sendAction(1, (sbyte)sel); GameCanvas.clearAllPointerEvent(); return; }
                if (GameCanvas.isPointerHoldIn(rx + 118, by, 116, 22)) { sendAction(1, 5); GameCanvas.clearAllPointerEvent(); return; }
            }
            else if (GameCanvas.isPointerHoldIn(rx, by, rw, 22))
            {
                sendAction(1, (sbyte)sel);
                GameCanvas.clearAllPointerEvent();
                return;
            }
        }
    }
}

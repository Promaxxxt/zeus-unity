using System;
using System.Collections.Generic;
using System.Text;

namespace Game1
{
    public class ZeusHonHoanScr : mScreen
    {
        private static ZeusHonHoanScr _instance;
        public static ZeusHonHoanScr gI()
        {
            if (_instance == null) _instance = new ZeusHonHoanScr();
            return _instance;
        }

        public static bool myEnabled = false;
        public static int[] myRings = new int[10];
        public static int myManh = 0;
        public static int myPhoi = 0;
        public static int myManhTrang = 0;
        public static int myManhVang = 0;
        public static int myManhTim = 0;
        public static int[] myBagRings = new int[6]; // 0=Trang .. 5=VangKim
        public static long myGold = 0L;
        public static int myRuby = 0;

        public static long cd3EndMs = 0L;
        public static long cd6EndMs = 0L;
        public static long cd9EndMs = 0L;
        public static long cd10EndMs = 0L;
        public static long buff6EndMs = 0L;

        public static string[] ringNames = new string[10] {"...","...","...","...","...","...","...","...","...","..."};
        public static string[] ringDetails = (string[])ringNames.Clone();
        private static readonly string[] ROMAN = { "I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX", "X" };


        private int sel = 0;
        private int scrollY = 0;

        private static Image imgCellLock, imgCellNorm, imgCellSel, imgSlot10Norm, imgSlot10Sel, imgStageBg;
        private static bool hhUiLoaded = false;

        private static void EnsureHonHoanUiTex()
        {
            if (hhUiLoaded) return;
            hhUiLoaded = true;
            imgCellLock = GameCanvas.loadImage("/HonHoanUI/hh_cell_locked.png");
            imgCellNorm = GameCanvas.loadImage("/HonHoanUI/hh_cell_normal.png");
            imgCellSel  = GameCanvas.loadImage("/HonHoanUI/hh_cell_selected.png");
            imgSlot10Norm = GameCanvas.loadImage("/HonHoanUI/hh_slot10_normal.png");
            imgSlot10Sel  = GameCanvas.loadImage("/HonHoanUI/hh_slot10_selected.png");
            imgStageBg  = GameCanvas.loadImage("/HonHoanUI/hh_stage_bg.png");
        }

        public static void open()
        {
            NatsText.Request();
            ZeusUI.Load();
            sendAction(0, 0);
            gI().choice=-1;
            gI().scrollY = 0;
            gI().switchToMe();
        }

        public static void sendAction(sbyte sub, sbyte val)
        {
            try
            {
                Message m = new Message((sbyte)126);
                m.writer().writeByte(sub);
                if (sub == 2 || sub == 3 || sub == 4)
                {
                    m.writer().writeByte(val);
                }
                if (sub == 3)
                {
                    Char meF = Char.myCharz();
                    sbyte tType = 0;
                    int tId = -1;
                    if (meF != null && meF.mobFocus != null && meF.mobFocus.hp > 0 && meF.mobFocus.status != 0 && meF.mobFocus.status != 1)
                    {
                        tType = 1;
                        tId = meF.mobFocus.mobId;
                    }
                    else if (meF != null && meF.charFocus != null && meF.charFocus.cHP > 0)
                    {
                        tType = 2;
                        tId = meF.charFocus.charID;
                    }
                    m.writer().writeByte(tType);
                    m.writer().writeInt(tId);
                }
                Session_ME.gI().sendMessage(m);
                m.cleanup();
            }
            catch (Exception) { }
        }

        public static void sendAbsorb(sbyte slot, sbyte tier)
        {
            try
            {
                Message m = new Message((sbyte)126);
                m.writer().writeByte(5);
                m.writer().writeByte(slot);
                m.writer().writeByte(tier);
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
                if(sub==19){NatsText.Load(msg);return;}
                if(sub==18){ZeusVoHonVfx.Retarget20(msg);return;}
                if(sub==16){ZeusVoHonVfx.Bite20(msg.reader().readInt(),msg.reader().readByte(),msg.reader().readShort(),msg.reader().readShort());return;}
                if (sub == 10) { ZeusVoHonScr.onSyncData(msg); return; }
                if (sub == 11) { ZeusVoHonVfx.onSyncMapChar(msg); return; }
                if (sub == 13) { ZeusVoHonVfx.onAbsorbCeremony(msg); return; }
                if (sub == 14) { ZeusVoHonVfx.onVoHonSkill(msg); return; }
                if (sub == 0)
                {
                    myEnabled = msg.reader().readByte() != 0;
                    for (int i = 0; i < 10; i++) myRings[i] = msg.reader().readByte();
                    myManh = msg.reader().readInt();
                    myPhoi = msg.reader().readInt();
                    myManhTrang = msg.reader().readInt();
                    myManhVang = msg.reader().readInt();
                    myManhTim = msg.reader().readInt();
                    for (int t = 0; t < 6; t++) myBagRings[t] = msg.reader().readInt();
                    myGold = msg.reader().readLong();
                    myRuby = msg.reader().readInt();
                    for (int i = 0; i < 10; i++)
                    {
                        ringNames[i] = msg.reader().readUTF();
                        ringDetails[i] = msg.reader().readUTF();
                    }
                    bool ratesReady=msg.reader().available()>=60;
                    for(int i=0;i<10;i++)for(int t=1;t<=6;t++)rates[i,t]=ratesReady?(int)msg.reader().readByte():0;
                    gI().choice=-1;
                    Char me0 = Char.myCharz();
                    if (me0 != null) ZeusHonHoanVfx.SetPlayerRings(me0.charID, myEnabled, myRings, false);
                    return;
                }
                if (sub == 1)
                {
                    int charId = msg.reader().readInt();
                    bool en = msg.reader().readByte() != 0;
                    int[] tiers = new int[10];
                    for (int i = 0; i < 10; i++) tiers[i] = msg.reader().readByte();
                    bool popAnim = msg.reader().readByte() != 0;
                    ZeusHonHoanVfx.SetPlayerRings(charId, en, tiers, popAnim);
                    return;
                }
                if (sub == 2)
                {
                    long now = mSystem.currentTimeMillis();
                    int c3 = msg.reader().readInt();
                    int c6 = msg.reader().readInt();
                    int c9 = msg.reader().readInt();
                    int c10 = msg.reader().readInt();
                    int b6 = msg.reader().readInt();
                    cd3EndMs = (c3 > 0) ? (now + (long)c3 * 1000L) : 0L;
                    cd6EndMs = (c6 > 0) ? (now + (long)c6 * 1000L) : 0L;
                    cd9EndMs = (c9 > 0) ? (now + (long)c9 * 1000L) : 0L;
                    cd10EndMs = (c10 > 0) ? (now + (long)c10 * 1000L) : 0L;
                    buff6EndMs = (b6 > 0) ? (now + (long)b6 * 1000L) : 0L;
                    return;
                }
                if (sub == 3)
                {
                    int oid = msg.reader().readInt();
                    int slot = msg.reader().readByte();
                    int tier = msg.reader().readByte();
                    int tx = msg.reader().readShort();
                    int ty = msg.reader().readShort();
                    ZeusHonHoanVfx.SpawnSkillVfx(oid, slot, tier, tx, ty);
                    return;
                }
            }
            catch (Exception) { }
        }

        private static bool IsActiveSlot(int idx)
        {
            return idx == 9;
        }

        private static int CountUnlocked()
        {
            int c = 0;
            for (int i = 0; i < 10; i++) if (myRings[i] > 0) c++;
            return c;
        }

        private static int FindHighestBagRingTier()
        {
            for (int t = 5; t >= 0; t--)
            {
                if (myBagRings[t] > 0) return t + 1;
            }
            return 0;
        }

        private static List<string> WrapLines(string text, int maxW, mFont fnt)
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
            long now = mSystem.currentTimeMillis();

            string stTxt = myEnabled ? NatsText.Get("hh.ui.1") : NatsText.Get("hh.ui.2");
            string sub = CountUnlocked() + "/10 (" + stTxt + NatsText.Get("hh.ui.3") + myManh + NatsText.Get("hh.ui.4") + myManhTrang + NatsText.Get("hh.ui.5") + myManhVang + NatsText.Get("hh.ui.6") + myManhTim;
            EnsureHonHoanUiTex();
            ZeusUI.DrawDragonFrame(g, false, px, py, NatsText.Get("hh.ui.7"), sub);

            // Cot trai: Luoi 3x3 LON HON (48x42) + O Vong 10 Than Cap (150x26) — tat ca vong deu XOAY 3D truc tiep!
            int gx = px + 36, gy = py + 45;
            int cw = 48, ch = 42, gapX = 3, gapY = 3;
            for (int i = 0; i < 9; i++)
            {
                int col = i % 3;
                int row = i / 3;
                int cx = gx + col * (cw + gapX);
                int cy = gy + row * (ch + gapY);
                int tier = myRings[i];
                bool isSel = (i == sel);
                bool isAct = IsActiveSlot(i);

                Image cBg = isSel ? imgCellSel : (tier > 0 ? imgCellNorm : imgCellLock);
                if (cBg != null) g.drawImageScale(cBg, cx, cy, cw, ch, 0);
                else ZeusUI.DrawDragonBtn(g, cx, cy, cw, ch, isSel ? 1 : (tier > 0 ? 2 : 0), "");

                if (tier > 0)
                {
                    ZeusHonHoanVfx.DrawUiSpinRing(g, i, tier, cx + cw / 2, cy + 20, 44, 17, now);
                }
                else
                {
                    g.setColor(0x4B5563, 0.7f);
                    g.drawRect(cx + 8, cy + 15, 32, 9);
                }

                mFont.tahoma_7b_white.drawString(g, ROMAN[i], cx + cw / 2, cy + 1, mFont.CENTER);
                string tag = isAct ? NatsText.Get("hh.ui.8") : NatsText.Get("hh.ui.9");
                mFont tagF = isAct ? mFont.tahoma_7b_yellow : mFont.tahoma_7_green;
                tagF.drawString(g, tag + (tier > 0 ? (" " + NatsText.Get("hh.abbr."+tier)) : ""), cx + cw / 2, cy + 29, mFont.CENTER);
            }

            // O Vong 10 (Than Cap) rong bang ca 3 cot
            int tbw = 3 * cw + 2 * gapX;
            int y10 = gy + 3 * (ch + gapY);
            int t10 = myRings[9];
            Image s10Bg = (sel == 9) ? imgSlot10Sel : imgSlot10Norm;
            if (s10Bg != null) g.drawImageScale(s10Bg, gx, y10, tbw, 25, 0);
            else ZeusUI.DrawDragonBtn(g, gx, y10, tbw, 25, (sel == 9) ? 1 : (t10 > 0 ? 2 : 0), "");
            if (t10 > 0)
            {
                ZeusHonHoanVfx.DrawUiSpinRing(g, 9, t10, gx + 28, y10 + 13, 48, 19, now);
            }
            mFont.tahoma_7b_yellow.drawString(g, NatsText.Get("hh.slot10") + (t10 > 0 ? (" " + NatsText.Get("hh.abbr."+t10)) : ""), gx + tbw / 2 + 16, y10 + 6, mFont.CENTER);

            // Nut Bat/Tat Hon Hoan + Nut chuyen nhanh sang Vo Hon
            int tby = y10 + 27;
            int wToggle = 86;
            int wVh = tbw - wToggle - 4;
            ZeusUI.DrawDragonBtn(g, gx, tby, wToggle, 22, myEnabled ? 1 : 2, myEnabled ? NatsText.Get("hh.ui.10") : NatsText.Get("hh.ui.11"));
            ZeusUI.DrawDragonBtn(g, gx + wToggle + 4, tby, wVh, 22, 1, NatsText.Get("hh.ui.12"));

            // Cot phai: Khung trung bay vong XOAY 3D LON + Thong tin chi tiet
            int rx = px + 190, ry = py + 45, rw = 212, rh = 152;
            ZeusUI.DrawParchmentBox(g, rx, ry, rw, rh);

            // San khau trung bay nen toi cao cap o nua tren panel phai (rw-10 x 56)
            int stX = rx + 5, stY = ry + 5, stW = rw - 10, stH = 56;
            if (imgStageBg != null) g.drawImageScale(imgStageBg, stX, stY, stW, stH, 0);
            else { g.setColor(0x0F172A, 0.92f); g.fillRect(stX, stY, stW, stH); g.setColor(0xD97706, 0.90f); g.drawRect(stX, stY, stW, stH); }

            int selTier = myRings[sel];
            mFont.tahoma_7b_yellow.drawString(g, ringNames[sel].ToUpper(), stX + stW / 2, stY + 2, mFont.CENTER);

            if (selTier > 0)
            {
                int floatY = (int)(System.Math.Sin(now * 0.0042) * 2.2);
                ZeusHonHoanVfx.DrawUiSpinRing(g, sel, selTier, stX + stW / 2, stY + 33 + floatY, 108, 40, now);
            }
            else
            {
                mFont.tahoma_7_grey.drawString(g, NatsText.Get("hh.ui.13"), stX + stW / 2, stY + 32, mFont.CENTER);
            }

            // Phan chu chi tiet cuon ben duoi san khau
            int textTop = stY + stH + 4;
            int textH = (ry + rh - 4) - textTop;
            List<string> lines = WrapLines(ringDetails[sel], rw - 20, mFont.tahoma_7b_dark);
            int maxScroll = System.Math.Max(0, lines.Count * 11 - textH);
            if (scrollY > maxScroll) scrollY = maxScroll;
            if (scrollY < 0) scrollY = 0;

            g.setClip(rx + 6, textTop, rw - 12, textH);
            for (int k = 0; k < lines.Count; k++)
            {
                int yy = textTop + 1 + k * 11 - scrollY;
                mFont lf = (lines[k].StartsWith("[") || lines[k].StartsWith("ĐỘT PHÁ") || lines[k].StartsWith("ĐÃ ĐẠT"))
                    ? mFont.tahoma_7b_red : mFont.tahoma_7b_dark;
                lf.drawString(g, lines[k], rx + 8, yy, mFont.LEFT);
            }
            g.reset();

            if (maxScroll > 0)
            {
                ZeusUI.DrawDragonBtn(g, rx + rw - 20, textTop + 1, 15, 14, 0, "^");
                ZeusUI.DrawDragonBtn(g, rx + rw - 20, ry + rh - 18, 15, 14, 0, "v");
            }

            int by=py+201;
            ZeusUI.DrawDragonBtn(g,rx,by,104,22,CanUpgrade()?1:0,sel==9?NatsText.Get("hh.ui.14"):ZeusVoHonScr.mySoulLevel<50?NatsText.Get("hh.ui.15"):selTier>=Limit()?NatsText.Get("hh.ui.16"):selTier==0?NatsText.Get("hh.ui.17"):NatsText.Get("hh.ui.18"));
            ZeusUI.DrawDragonBtn(g,rx+108,by,104,22,2,NatsText.Get("hh.ui.19"));
            if(choice>=0)Picker(g);
        }
        private static int[,] rates=new int[10,7];
        private int choice=-1;
        private int Limit(){return sel<=4?4:sel<=7?5:6;}
        private bool Previous(){return sel==0 || myRings[sel-1]>0;}
        private bool CanUpgrade(){return sel<9 && Previous() && myRings[sel]<Limit() && ZeusVoHonScr.mySoulLevel>=50;}
        private void Picker(mGraphics g)
        {
            int x=GameCanvas.w/2-120,y=GameCanvas.h/2-100;
            int req=sel==9?100:System.Math.Min(50,(sel+1)*10);
            bool ok=Previous() && ZeusVoHonScr.mySoulLevel>=req;
            if(g!=null){
                g.setColor(0,0.74f);g.fillRect(0,0,GameCanvas.w,GameCanvas.h);
                g.setColor(0x132035);g.fillRect(x,y,240,200);
                g.setColor(0xE2B969);g.drawRect(x,y,240,200);
                mFont.tahoma_7b_yellow.drawString(g,!Previous()?NatsText.Get("hh.ui.20"):!ok?NatsText.Get("hh.ui.21")+req:NatsText.Get("hh.ui.22")+(sel+1),x+120,y+5,mFont.CENTER);
            }
            if(choice==0){
                for(int t=1;t<=6;t++){
                    int yy=y+22+(t-1)*25;
                    bool valid=ok && rates[sel,t]>0 && myBagRings[t-1]>0 && t>myRings[sel];
                    if(g!=null)ZeusUI.DrawDragonBtn(g,x+8,yy,224,22,valid?2:0,NatsText.Get("hh.color."+t)+"  x"+myBagRings[t-1]+"   "+(rates[sel,t]==0?"--":rates[sel,t]+"%"));
                    else if(valid && GameCanvas.isPointerHoldIn(x+8,yy,224,22)){choice=t;return;}
                }
            }else if(g!=null){
                mFont.tahoma_7b_yellow.drawString(g,NatsText.Get("hh.color."+choice)+" • "+rates[sel,choice]+"%",x+120,y+43,mFont.CENTER);
                mFont.tahoma_7_white.drawString(g,NatsText.Get("hh.ui.23"),x+120,y+69,mFont.CENTER);
                if(rates[sel,choice]<100)mFont.tahoma_7_white.drawString(g,NatsText.Get("hh.ui.24"),x+120,y+91,mFont.CENTER);
                ZeusUI.DrawDragonBtn(g,x+8,y+129,224,27,2,NatsText.Get("hh.ui.25"));
            }else if(GameCanvas.isPointerHoldIn(x+8,y+129,224,27)){
                if(ok && choice>myRings[sel] && myBagRings[choice-1]>0 && rates[sel,choice]>0)sendAbsorb((sbyte)sel,(sbyte)choice);
                choice=-1;return;
            }
            if(g!=null)ZeusUI.DrawDragonBtn(g,x+8,y+173,224,22,1,NatsText.Get("hh.ui.26"));
            else if(GameCanvas.isPointerHoldIn(x+8,y+173,224,22))choice=-1;
        }

        public override void updateKey()
        {
            if (ChatPopup.serverChatPopUp != null)
            {
                ChatPopup.serverChatPopUp.updateKey();
                if (GameCanvas.isPointerJustRelease)
                {
                    if (ChatPopup.serverChatPopUp.cmdNextLine != null) ChatPopup.serverChatPopUp.cmdNextLine.performAction();
                    else ChatPopup.serverChatPopUp = null;
                    GameCanvas.isPointerJustRelease = false;
                }
                return;
            }
            if (ChatPopup.currChatPopup != null)
            {
                ChatPopup.currChatPopup.updateKey();
                if (GameCanvas.isPointerJustRelease)
                {
                    if (ChatPopup.currChatPopup.cmdNextLine != null) ChatPopup.currChatPopup.cmdNextLine.performAction();
                    else ChatPopup.currChatPopup = null;
                    GameCanvas.isPointerJustRelease = false;
                }
                return;
            }
            if (!ZeusUI.IsTap()) return;
            if(choice>=0){Picker(null);GameCanvas.clearAllPointerEvent();return;}

            int pw = 440, ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;

            if (GameCanvas.isPointerHoldIn(px + 378, py + 8, 50, 50))
            {
                GameCanvas.clearAllPointerEvent();
                GameScr.gI().switchToMe();
                return;
            }

            int gx = px + 36, gy = py + 45;
            int cw = 48, ch = 42, gapX = 3, gapY = 3;
            for (int i = 0; i < 9; i++)
            {
                int col = i % 3;
                int row = i / 3;
                int cx = gx + col * (cw + gapX);
                int cy = gy + row * (ch + gapY);
                if (GameCanvas.isPointerHoldIn(cx, cy, cw, ch))
                {
                    sel = i;
                    scrollY = 0;
                    GameCanvas.clearAllPointerEvent();
                    return;
                }
            }

            int tbw = 3 * cw + 2 * gapX;
            int y10 = gy + 3 * (ch + gapY);
            if (GameCanvas.isPointerHoldIn(gx, y10, tbw, 25))
            {
                sel = 9;
                scrollY = 0;
                GameCanvas.clearAllPointerEvent();
                return;
            }

            int tby = y10 + 27;
            int wToggle = 86;
            int wVh = tbw - wToggle - 4;
            if (GameCanvas.isPointerHoldIn(gx, tby, wToggle, 22))
            {
                sendAction(1, 0);
                GameCanvas.clearAllPointerEvent();
                return;
            }
            if (GameCanvas.isPointerHoldIn(gx + wToggle + 4, tby, wVh, 22))
            {
                GameCanvas.clearAllPointerEvent();
                ZeusVoHonScr.open();
                return;
            }

            int rx = px + 190, ry = py + 45, rw = 212, rh = 152;
            if (GameCanvas.isPointerHoldIn(rx + rw - 24, ry + 62, 22, 22))
            {
                scrollY = System.Math.Max(0, scrollY - 33);
                GameCanvas.clearAllPointerEvent();
                return;
            }
            if (GameCanvas.isPointerHoldIn(rx + rw - 24, ry + rh - 22, 22, 22))
            {
                scrollY += 33;
                GameCanvas.clearAllPointerEvent();
                return;
            }

            int by = py + 201;
            if(GameCanvas.isPointerHoldIn(rx,by,104,22) && CanUpgrade())sendAction(2,(sbyte)sel);
            if(GameCanvas.isPointerHoldIn(rx+108,by,104,22))choice=0;
            GameCanvas.clearAllPointerEvent();
        }
    }
    internal static class NatsText
    {
        private static System.Collections.Generic.Dictionary<string,string> data=new System.Collections.Generic.Dictionary<string,string>();
        internal static string Get(string key,string fallback="..."){
            string value;
            return data.TryGetValue(key,out value)?value:fallback;
        }
        internal static void Request(){ZeusHonHoanScr.sendAction(19,0);}
        internal static void Load(Message msg){
            if(msg.reader().readByte()!=1)return;
            int n=msg.reader().readShort();
            if(n<1 || n>600)return;
            var next=new System.Collections.Generic.Dictionary<string,string>(n);
            for(int i=0;i<n;i++){
                string k=msg.reader().readUTF();
                next.Add(k,msg.reader().readUTF());
            }
            if(!next.ContainsKey("cd.3"))return;
            data=next;
            ZeusVoHonVfx.SetUiSizes(next);
            ZeusThanKhiVfx.SetUiSizes(next);
        }
    }
}

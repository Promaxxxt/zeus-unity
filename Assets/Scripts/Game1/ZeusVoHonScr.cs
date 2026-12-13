using System;

namespace Game1
{
    public class ZeusVoHonScr : mScreen
    {
        private static ZeusVoHonScr _instance;
        public static ZeusVoHonScr gI()
        {
            if (_instance == null) _instance = new ZeusVoHonScr();
            return _instance;
        }

        public static int myVoHonId = 0;
        public static int mySoulLevel = 0;
        public static long mySoulExp = 0L;
        public static long myExpNext = 100L;
        public static int myHpPct = 0;
        public static int myMpPct = 0;
        public static int myDamePct = 0;
        public static int myCritAdd = 0;

        public static readonly string[] VH_NAMES = {
            "Chưa Thức Tỉnh",
            "Thất Bảo Lưu Ly Tháp",
            "Vô Tình Kiếm",
            "Hạo Thiên Chùy",
            "Nhu Cốt Thỏ Ngọc",
            "Đại Lực Kim Cương Hổ"
        };

        public static readonly string[] VH_ROLES = {
            "Tới NPC Đấu Nats Đại Lục (Map 104)",
            "Hệ Hỗ Trợ • Sinh Mệnh & Hồn Lực",
            "Hệ Khí • Kiếm Đạo Chí Mạng",
            "Hệ Cường Công • Sát Thương Đỉnh Cao",
            "Hệ Mẫn Công • Linh Hoạt & Bạo Kích",
            "Hệ Thú Võ Hồn • Công Thủ Toàn Diện"
        };

        public static string GetRealmName(int lv)
        {
            if (lv <= 0) return "Phàm Nhân";
            if (lv <= 10) return "Hồn Sĩ";
            if (lv <= 20) return "Hồn Sư";
            if (lv <= 30) return "Đại Hồn Sư";
            if (lv <= 40) return "Hồn Tôn";
            if (lv <= 50) return "Hồn Tông";
            if (lv <= 60) return "Hồn Vương";
            if (lv <= 70) return "Hồn Đế";
            if (lv <= 80) return "Hồn Thánh";
            if (lv <= 90) return "Hồn Đấu La";
            if (lv < 99) return "Phong Hào Đấu La";
            if (lv == 99) return "Cực Hạn Đấu La";
            return "Thần Cấp Đấu La";
        }

        public static string GetMapHint(int lv)
        {
            if (myVoHonId <= 0) return "Thức tỉnh tại NPC Đấu Nats (Map 104)";
            if (lv < 10) return "Map 227: Cày Hồn Lực tới Lv 10";
            if (lv < 15) return "Map 228: Cày Hồn Lực tới Lv 15";
            if (lv < 20) return "Map 229: Cày Hồn Lực tới Lv 20";
            if (lv < 25) return "Map 230: Cày Hồn Lực tới Lv 25";
            if (lv < 30) return "Map 231: Cày Hồn Lực tới Lv 30";
            if (lv < 35) return "Map 232: Cày Hồn Lực tới Lv 35";
            if (lv < 40) return "Map 233: Cày Hồn Lực tới Lv 40";
            if (lv < 45) return "Map 234: Cày Hồn Lực tới Lv 45";
            if (lv < 50) return "Map 235: Cày Hồn Lực tới Lv 50";
            if (lv < 100) return "Săn Boss Map 237–246 để nhận Hồn Lực lên Lv 100";
            return "THẦN CẤP ĐẤU LA (Lv 100) — Mở khóa Vòng 10!";
        }

        public static void open()
        {
            ZeusUI.Load();
            ZeusHonHoanScr.sendAction(12, 0);
            gI().switchToMe();
        }

        public static void onSyncData(Message msg)
        {
            try
            {
                myVoHonId = msg.reader().readByte();
                mySoulLevel = msg.reader().readByte();
                mySoulExp = msg.reader().readLong();
                myExpNext = msg.reader().readLong();
                myHpPct = msg.reader().readInt();
                myMpPct = msg.reader().readInt();
                myDamePct = msg.reader().readInt();
                myCritAdd = msg.reader().readInt();
                bool openUi = msg.reader().readByte() != 0;

                Char me = Char.myCharz();
                if (me != null)
                {
                    ZeusVoHonVfx.SetCharVoHon(me.charID, myVoHonId, mySoulLevel);
                }
                if (openUi)
                {
                    ZeusUI.Load();
                    gI().switchToMe();
                }
            }
            catch (Exception) { }
        }

        public override void paint(mGraphics g)
        {
            GameScr.gI().paint(g);
            int pw = 420, ph = 236;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;
            long now = mSystem.currentTimeMillis();

            string title = "VÕ HỒN • HỒN SƯ";
            string sub = (myVoHonId > 0)
                ? (GetRealmName(mySoulLevel) + " • Cấp " + mySoulLevel + "/100")
                : "Chưa Thức Tỉnh Võ Hồn";
            ZeusUI.DrawDragonFrame(g, false, px, py, title, sub);

            int lx = px + 34, ly = py + 48, lw = 112, lh = 132;
            g.setColor(0x0F172A, 0.85f);
            g.fillRect(lx, ly, lw, lh);
            g.setColor(0xF59E0B, 0.9f);
            g.drawRect(lx, ly, lw, lh);

            if (myVoHonId >= 1 && myVoHonId <= 5)
            {
                Image vhImg = ZeusVoHonVfx.GetVoHonImg(myVoHonId);
                int bob = (int)(System.Math.Sin(now * 0.004) * 3.5);
                if (vhImg != null)
                {
                    g.drawImageScale(vhImg, lx + 12, ly + 10 + bob, 88, 88, 0);
                }
                mFont.tahoma_7b_yellow.drawString(g, VH_NAMES[myVoHonId], lx + lw / 2, ly + 104, mFont.CENTER);
                mFont.tahoma_7_white.drawString(g, "Lv " + mySoulLevel + " / 100", lx + lw / 2, ly + 117, mFont.CENTER);
            }
            else
            {
                mFont.tahoma_7b_yellow.drawString(g, "CHƯA THỨC TỈNH", lx + lw / 2, ly + 50, mFont.CENTER);
                mFont.tahoma_7_white.drawString(g, "NPC Đấu Nats", lx + lw / 2, ly + 66, mFont.CENTER);
                mFont.tahoma_7_white.drawString(g, "(Map 104)", lx + lw / 2, ly + 79, mFont.CENTER);
            }

            int rx = lx + lw + 12;
            int ry = ly;
            int rw = pw - (rx - px) - 34;

            mFont.tahoma_7b_yellow.drawString(g, (myVoHonId >= 1 && myVoHonId <= 5) ? VH_NAMES[myVoHonId] : "Chưa sở hữu Võ Hồn", rx, ry + 2, mFont.LEFT);
            mFont.tahoma_7_green.drawString(g, (myVoHonId >= 1 && myVoHonId <= 5) ? VH_ROLES[myVoHonId] : VH_ROLES[0], rx, ry + 16, mFont.LEFT);

            mFont.tahoma_7b_white.drawString(g, "Cấp bậc: " + GetRealmName(mySoulLevel) + " (" + mySoulLevel + "/100)", rx, ry + 33, mFont.LEFT);
            int barX = rx, barY = ry + 47, barW = rw, barH = 13;
            g.setColor(0x1E293B, 0.95f);
            g.fillRect(barX, barY, barW, barH);
            double pct = 0.0;
            if (mySoulLevel >= 100) pct = 1.0;
            else if (myExpNext > 0L) pct = System.Math.Min(1.0, System.Math.Max(0.0, (double)mySoulExp / (double)myExpNext));
            int fillW = (int)(barW * pct);
            if (fillW > 0)
            {
                g.setColor(0x38BDF8, 0.95f);
                g.fillRect(barX + 1, barY + 1, System.Math.Max(1, fillW - 2), barH - 2);
            }
            g.setColor(0xF59E0B, 0.85f);
            g.drawRect(barX, barY, barW, barH);
            string expTxt = (mySoulLevel >= 100) ? "MAX CẤP 100 (THẦN CẤP)" : ("Hồn Lực: " + mySoulExp + " / " + myExpNext);
            mFont.tahoma_7_white.drawString(g, expTxt, barX + barW / 2, barY + 1, mFont.CENTER);

            int sy = ry + 68;
            mFont.tahoma_7b_yellow.drawString(g, "Chỉ số Võ Hồn cộng thêm:", rx, sy, mFont.LEFT);
            mFont.tahoma_7_white.drawString(g, "+HP: " + myHpPct + "%   •   +KI: " + myMpPct + "%", rx, sy + 14, mFont.LEFT);
            string dLine = "+Sức Đánh: " + myDamePct + "%" + (myCritAdd > 0 ? ("   •   +Chí Mạng: " + myCritAdd + "%") : "");
            mFont.tahoma_7_white.drawString(g, dLine, rx, sy + 27, mFont.LEFT);

            string hhStatus = (mySoulLevel >= 100)
                ? "Hồn Hoàn: MỞ VÒNG 10 THẦN CẤP (×100)"
                : (mySoulLevel >= 50 ? "Hồn Hoàn: Đã mở Nâng Cấp (Lv 50+)"
                    : (mySoulLevel >= 10 ? "Hồn Hoàn: Đã mở Ghép (Lv 10+)" : "Hồn Hoàn: Cần Hồn Sư cấp 10 để ghép"));
            (mySoulLevel >= 10 ? mFont.tahoma_7_green : mFont.tahoma_7_red).drawString(g, hhStatus, rx, sy + 44, mFont.LEFT);
            mFont.tahoma_7_yellow.drawString(g, GetMapHint(mySoulLevel), rx, sy + 58, mFont.LEFT);

            int btnY = py + ph - 42;
            ZeusUI.DrawDragonBtn(g, px + 76, btnY, 124, 24, 1, "HỒN HOÀN");
            ZeusUI.DrawDragonBtn(g, px + pw - 200, btnY, 124, 24, 0, "ĐÓNG");
        }

        public override void update()
        {
            GameScr.gI().update();
        }

        public override void updateKey()
        {
            int pw = 420, ph = 236;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;
            int btnY = py + ph - 42;

            if (GameCanvas.isPointerJustRelease && GameCanvas.isPointerClick)
            {
                if (GameCanvas.isPointerHoldIn(px + 76, btnY, 124, 24))
                {
                    GameCanvas.clearAllPointerEvent();
                    ZeusHonHoanScr.open();
                    return;
                }
                if (GameCanvas.isPointerHoldIn(px + pw - 200, btnY, 124, 24)
                    || !GameCanvas.isPointerHoldIn(px, py, pw, ph))
                {
                    GameCanvas.clearAllPointerEvent();
                    GameScr.gI().switchToMe();
                    return;
                }
            }
            if (GameCanvas.keyPressed[13] || GameCanvas.keyPressed[15])
            {
                GameCanvas.clearKeyPressed();
                GameScr.gI().switchToMe();
            }
        }
    }
}

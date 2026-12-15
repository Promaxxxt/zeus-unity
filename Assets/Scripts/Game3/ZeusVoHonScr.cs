using System;

namespace Game3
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
        public static bool myCanUseSkill4 = false;

        private static Image imgBg;
        private static bool bgTried = false;
        private int activeTab = 0; // 0 = Tong Quan, 1 = Ky Nang (3 Bac)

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
            "Hệ Hỗ Trợ • Hồi Phục & Hộ Thể Toàn Diện",
            "Hệ Khí • Vạn Kiếm Quy Tông Chí Mạng",
            "Hệ Cường Công • Bạo Phát Sát Thương Đỉnh Cao",
            "Hệ Mẫn Công • Kim Thân, Khống Chế & Trảm Sát",
            "Hệ Thú Võ Hồn • Triệu Hồi Hồn Thú Chiến Đấu"
        };

        private static readonly string[,] SKILL_NAMES = {
            { "Chưa có", "Chưa có", "Chưa có" },
            { "Thất Bảo Quang Hoa I", "Thất Bảo Quang Hoa II", "Cửu Bảo Quang Hoa" },
            { "Vô Tình Nhất Trảm", "Vạn Kiếm Quy Tông (50)", "Hồn Kiếm Trảm" },
            { "Đại Tu Di Chùy", "Hạo Thiên Cửu Tuyệt", "Loạn Phi Phong Chùy" },
            { "Vô Địch Kim Thân", "Nhu Cốt Tỏa", "Phong Ma Nhu Hoàn" },
            { "Hổ Trảo Phá Giáp", "Sư Hống Chấn Thiên", "Thôn Thiên Hổ Vương" }
        };

        private static readonly string[,] SKILL_DESCS = {
            { "Thức tỉnh Võ Hồn tại Map 104", "Đạt Hồn Sư Lv 50 mở Bậc 2", "Đạt Cực Hạn Lv 99 mở Bậc 3" },
            { "Hồi HP/KI + Khiên 12s & nổ AoE", "Tăng hồi phục & giảm ST theo mỗi 10 cấp", "Cửu Bảo hộ thể, hồi máu & nổ diện rộng" },
            { "Chém ngang vệt kiếm xuyên 5 địch (+120% dame)", "50 kiếm tứ phương đa sắc đuổi địch (50%/kiếm)", "Hội tụ hồn kiếm ghép Cự Kiếm bổ trời (+200% ST)" },
            { "Chùy khổng lồ giáng trời, gây choáng", "Lướt xoay 5 vòng càn quét xung quanh", "81 đường chùy +5%/cú, cú 81 bạo phát" },
            { "Miễn nhiễm 100% sát thương trong 5s", "Trói cứng mục tiêu không di chuyển 5s", "Hóa thỏ cuồng nộ lao cào lấy 30% HP địch" },
            { "Triệu hồi Kim Cương Hổ chiến đấu 15s", "Bạch Hổ Liệt Diễm gầm choáng AoE 15s", "Thôn Thiên Hổ Vương hút máu & AoE 18s" }
        };

        private static Image GetBg()
        {
            if (!bgTried)
            {
                bgTried = true;
                imgBg = GameCanvas.loadImage("/VoHon/vohon_ui_bg.png");
            }
            return imgBg;
        }

        private static int GetRealmColor(int lv)
        {
            if (lv >= 100) return 0xF59E0B; // Than Cap Vang Kim
            if (lv >= 90) return 0xEF4444;  // Phong Hao Do Ruc
            if (lv >= 70) return 0xA855F7;  // Hon Thanh Tim
            if (lv >= 50) return 0x38BDF8;  // Hon Tong Xanh Ngoc
            if (lv >= 30) return 0xFACC15;  // Dai Hon Su Vang
            return 0xE2E8F0;                // Hon Si Trang Bac
        }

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
            if (myVoHonId <= 0) return "Gợi ý: Tới NPC Đấu Nats (Map 104) thức tỉnh";
            if (lv < 10) return "Cày cấp: Map 227 (tới Lv 10)";
            if (lv < 15) return "Cày cấp: Map 228 (tới Lv 15)";
            if (lv < 20) return "Cày cấp: Map 229 (tới Lv 20)";
            if (lv < 25) return "Cày cấp: Map 230 (tới Lv 25)";
            if (lv < 30) return "Cày cấp: Map 231 (tới Lv 30)";
            if (lv < 35) return "Cày cấp: Map 232 (tới Lv 35)";
            if (lv < 40) return "Cày cấp: Map 233 (tới Lv 40)";
            if (lv < 45) return "Cày cấp: Map 234 (tới Lv 45)";
            if (lv < 50) return "Cày cấp: Map 235 (tới Lv 50)";
            if (lv < 100) return "Cày cấp: Boss 237-246 / Máy Hút Map 236";
            return "MAX THẦN CẤP (Lv 100) • Mở Vòng 10!";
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
                try
                {
                    if (msg.reader().available() >= 1) msg.reader().readByte(); // hasUltimateHonKy
                    if (msg.reader().available() >= 1) myCanUseSkill4 = msg.reader().readByte() != 0;
                    else myCanUseSkill4 = false;
                }
                catch (Exception) { myCanUseSkill4 = false; }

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

        private void DrawStatCard(mGraphics g, int x, int y, int w, int h, string label, string val, int accentCol)
        {
            g.setColor(0x0B1526, 0.92f);
            g.fillRect(x, y, w, h);
            g.setColor(accentCol, 0.85f);
            g.fillRect(x, y, 3, h);
            g.setColor(0x334155, 0.90f);
            g.drawRect(x, y, w, h);
            mFont.tahoma_7_white.drawString(g, label, x + 7, y + 3, mFont.LEFT);
            mFont.tahoma_7b_yellow.drawString(g, val, x + w - 6, y + 3, mFont.RIGHT);
        }

        private void DrawTabBtn(mGraphics g, int x, int y, int w, int h, string text, bool active)
        {
            g.setColor(active ? 0xB45309 : 0x111C30, active ? 0.96f : 0.90f);
            g.fillRect(x, y, w, h);
            g.setColor(active ? 0xFCD34D : 0x475569, 0.95f);
            g.drawRect(x, y, w, h);
            if (active)
            {
                g.setColor(0xFEF08A, 0.90f);
                g.fillRect(x + 2, y + 1, w - 4, 1);
            }
            (active ? mFont.tahoma_7b_yellow : mFont.tahoma_7_white).drawString(g, text, x + w / 2, y + 3, mFont.CENTER);
        }

        // V18: Ve cac vong Hon Hoan dang so huu thanh hinh pheu 3D xoay quanh & nang/ha cung Vo Hon thuc tinh
        private void DrawOwnedHonHoanFunnel(mGraphics g, int cx, int py, long now, int bob, bool drawBack)
        {
            int[] ownedSlots = new int[10];
            int[] ownedTiers = new int[10];
            int count = 0;
            for (int i = 0; i < 10; i++)
            {
                int t = ZeusHonHoanScr.myRings[i];
                if (t >= 1 && t <= 6)
                {
                    ownedSlots[count] = i;
                    ownedTiers[count] = t;
                    count++;
                }
            }
            if (count <= 0) return;

            // Nhip nang len / ha xuong muot ma cua ca khoi pheu Hon Hoan
            double funnelBreath = (System.Math.Sin(now * 0.0022) + 1.0) * 0.5;
            int baseBottom = py + 156 - (int)(funnelBreath * 12.0);
            int spanH = (count == 1) ? 0 : (46 + (int)(funnelBreath * 10.0));

            for (int k = 0; k < count; k++)
            {
                int slotIdx = ownedSlots[k];
                int tier = ownedTiers[k];
                double frac = (count > 1) ? ((double)k / (double)(count - 1)) : 0.45;

                // Hinh pheu: nho o duoi te dan (54px), loe rong dan len tren bao quanh Vo Hon (120px)
                int ringW = 54 + (int)(frac * 66.0);
                int ringH = 18 + (int)(frac * 22.0);
                int waveOff = (int)(System.Math.Sin(now * 0.0038 + k * 0.55) * 3.0);
                int ringY = baseBottom - (int)(frac * spanH) + bob + waveOff;

                long periodMs = 68L + (long)slotIdx * 9L;
                int step = (int)((now / periodMs) % 8L);
                int frame = (((slotIdx + 1) % 2) == 1) ? ((8 - step) % 8) : step;
                string prefix = ZeusHonHoanVfx.GetRingPrefix(slotIdx, tier);
                string texName = prefix + (drawBack ? "_b_" : "_f_") + frame;
                Image ringImg = ZeusHonHoanVfx.GetTex(texName);
                if (ringImg != null)
                {
                    g.drawImageScale(ringImg, cx - ringW / 2, ringY - ringH / 2, ringW, ringH, 0);
                }
            }
        }

        public override void paint(mGraphics g)
        {
            GameScr.gI().paint(g);

            // Lop nen mo sang trong phia sau cua so
            g.setColor(0x000000, 0.52f);
            g.fillRect(0, 0, GameCanvas.w, GameCanvas.h);

            int pw = 440, ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;
            long now = mSystem.currentTimeMillis();

            Image bg = GetBg();
            if (bg != null)
            {
                g.drawImage(bg, px, py, 0);
            }
            else
            {
                ZeusUI.DrawDragonFrame(g, false, px, py, "VÕ HỒN • HỒN SƯ", "");
            }

            // ==================== COT TRAI: TE DAN VO HON (x = px+18..158, center = px+88) ====================
            int leftCx = px + 88;
            int realmCol = GetRealmColor(mySoulLevel);

            // Tieu de cot trai
            mFont.tahoma_7b_yellow.drawString(g, "VÕ HỒN THỨC TỈNH", leftCx, py + 24, mFont.CENTER);

            if (myVoHonId >= 1 && myVoHonId <= 5)
            {
                Image vhImg = ZeusVoHonVfx.GetVoHonImg(myVoHonId);
                int bob = (int)(System.Math.Sin(now * 0.0032) * 5.0);

                // Lop 1 (Phia sau Vo Hon): nua sau cac vong Hon Hoan hinh pheu xoay & nang/ha
                DrawOwnedHonHoanFunnel(g, leftCx, py, now, bob, true);

                // Lop 2: Vo Hon thuc tinh lo lung giua long pheu Hon Hoan
                if (vhImg != null)
                {
                    g.drawImageScale(vhImg, leftCx - 42, py + 48 + bob, 84, 84, 0);
                }

                // Lop 3 (Phia truoc Vo Hon): nua truoc cac vong Hon Hoan om tron 3D quanh Vo Hon
                DrawOwnedHonHoanFunnel(g, leftCx, py, now, bob, false);

                // Khung ten Vo Hon + Canh Gioi ben duoi te dan
                g.setColor(0x091120, 0.86f);
                g.fillRect(px + 22, py + 188, 132, 38);
                g.setColor(realmCol, 0.85f);
                g.drawRect(px + 22, py + 188, 132, 38);

                mFont.tahoma_7b_yellow.drawString(g, VH_NAMES[myVoHonId], leftCx, py + 193, mFont.CENTER);
                mFont.tahoma_7_white.drawString(g, GetRealmName(mySoulLevel) + " • Lv " + mySoulLevel, leftCx, py + 208, mFont.CENTER);
            }
            else
            {
                g.setColor(0x091120, 0.86f);
                g.fillRect(px + 24, py + 72, 128, 54);
                g.setColor(0xF59E0B, 0.85f);
                g.drawRect(px + 24, py + 72, 128, 54);
                mFont.tahoma_7b_yellow.drawString(g, "CHƯA THỨC TỈNH", leftCx, py + 82, mFont.CENTER);
                mFont.tahoma_7_white.drawString(g, "Gặp NPC Đấu Nats", leftCx, py + 97, mFont.CENTER);
                mFont.tahoma_7_green.drawString(g, "(Map 104)", leftCx, py + 111, mFont.CENTER);
            }

            // ==================== COT PHAI: THONG TIN & KY NANG (x = px+182..412, w = 230) ====================
            int rx = px + 182;
            int rw = 230;

            // Thanh Tab: TONG QUAN | KY NANG (3 BAC)
            int tabY = py + 25;
            DrawTabBtn(g, rx, tabY, 112, 19, "TỔNG QUAN", activeTab == 0);
            DrawTabBtn(g, rx + 118, tabY, 112, 19, "KỸ NĂNG (3 BẬC)", activeTab == 1);

            if (activeTab == 0)
            {
                // Ten & He Vo Hon
                int cy = py + 50;
                string headName = (myVoHonId >= 1 && myVoHonId <= 5) ? VH_NAMES[myVoHonId] : "Chưa sở hữu Võ Hồn";
                mFont.tahoma_7b_yellow.drawString(g, headName, rx, cy, mFont.LEFT);
                mFont.tahoma_7_green.drawString(g, (myVoHonId >= 1 && myVoHonId <= 5) ? VH_ROLES[myVoHonId] : VH_ROLES[0], rx, cy + 13, mFont.LEFT);

                // Thanh tien do Hon Luc
                int barY = cy + 29;
                int barH = 15;
                g.setColor(0x0A1322, 0.96f);
                g.fillRect(rx, barY, rw, barH);
                double pct = 0.0;
                if (mySoulLevel >= 100) pct = 1.0;
                else if (myExpNext > 0L) pct = System.Math.Min(1.0, System.Math.Max(0.0, (double)mySoulExp / (double)myExpNext));
                int fillW = (int)((rw - 2) * pct);
                if (fillW > 0)
                {
                    g.setColor(mySoulLevel >= 100 ? 0xD97706 : 0x0284C7, 0.95f);
                    g.fillRect(rx + 1, barY + 1, fillW, barH - 2);
                    g.setColor(mySoulLevel >= 100 ? 0xFDE047 : 0x38BDF8, 0.85f);
                    g.fillRect(rx + 1, barY + 1, fillW, 3);
                }
                g.setColor(0xD97706, 0.90f);
                g.drawRect(rx, barY, rw, barH);
                int pctInt = (int)System.Math.Round(pct * 100.0);
                string expTxt = (mySoulLevel >= 100)
                    ? "MAX CẤP 100 • THẦN CẤP ĐẤU LA"
                    : ("Hồn Lực: " + mySoulExp + " / " + myExpNext + " (" + pctInt + "%)");
                mFont.tahoma_7_white.drawString(g, expTxt, rx + rw / 2, barY + 2, mFont.CENTER);

                // Luoi 2x2 The Chi So
                int sy = barY + 21;
                int cardW = 112, cardH = 18;
                DrawStatCard(g, rx, sy, cardW, cardH, "HP", "+" + myHpPct + "%", 0xEF4444);
                DrawStatCard(g, rx + 118, sy, cardW, cardH, "KI", "+" + myMpPct + "%", 0x38BDF8);
                DrawStatCard(g, rx, sy + 22, cardW, cardH, "Sức Đánh", "+" + myDamePct + "%", 0xF59E0B);
                DrawStatCard(g, rx + 118, sy + 22, cardW, cardH, "Chí Mạng", "+" + myCritAdd + "%", 0xA855F7);

                // Hop trang thai Hon Hoan & Goi y map cay
                int hy = sy + 46;
                g.setColor(0x0B1526, 0.90f);
                g.fillRect(rx, hy, rw, 34);
                g.setColor(0x475569, 0.85f);
                g.drawRect(rx, hy, rw, 34);

                string hhStatus = (mySoulLevel >= 100)
                    ? "Hồn Hoàn: MỞ VÒNG 10 THẦN CẤP (×1.000)"
                    : (mySoulLevel >= 50 ? "Hồn Hoàn: Đã mở Nâng Cấp (Lv 50+)"
                        : (mySoulLevel >= 10 ? "Hồn Hoàn: Đã mở Ghép Vòng (Lv 10+)" : "Hồn Hoàn: Cần Hồn Sư Lv 10 để ghép"));
                (mySoulLevel >= 10 ? mFont.tahoma_7_green : mFont.tahoma_7_red).drawString(g, hhStatus, rx + 6, hy + 4, mFont.LEFT);
                mFont.tahoma_7_yellow.drawString(g, GetMapHint(mySoulLevel), rx + 6, hy + 18, mFont.LEFT);
            }
            else
            {
                // TAB 1: Hien thi 3 bac tien hoa ky nang Vo Hon
                int vhIdx = (myVoHonId >= 1 && myVoHonId <= 5) ? myVoHonId : 0;
                int curTier = (mySoulLevel >= 99) ? 2 : ((mySoulLevel >= 50) ? 1 : 0);
                string[] tierReq = { "Lv 1–49", "Lv 50–98", "Lv 99+" };
                int cardY = py + 50;

                for (int t = 0; t < 3; t++)
                {
                    bool unlocked = (vhIdx > 0) && (t <= curTier);
                    bool isActive = (vhIdx > 0) && (t == curTier);
                    int cy = cardY + t * 47;

                    g.setColor(isActive ? 0x1A2942 : 0x0B1526, 0.94f);
                    g.fillRect(rx, cy, rw, 42);
                    g.setColor(isActive ? 0xF59E0B : (unlocked ? 0x38BDF8 : 0x334155), 0.95f);
                    g.drawRect(rx, cy, rw, 42);
                    if (isActive)
                    {
                        g.setColor(0xFACC15, 0.95f);
                        g.fillRect(rx, cy, 3, 42);
                    }

                    string badge = isActive ? "[ĐANG DÙNG]" : (unlocked ? "[ĐÃ MỞ]" : "[" + tierReq[t] + "]");
                    mFont.tahoma_7b_yellow.drawString(g, "Bậc " + (t + 1) + ": " + SKILL_NAMES[vhIdx, t], rx + 7, cy + 5, mFont.LEFT);
                    (isActive ? mFont.tahoma_7_green : (unlocked ? mFont.tahoma_7_white : mFont.tahoma_7_red)).drawString(g, badge, rx + rw - 6, cy + 5, mFont.RIGHT);
                    mFont.tahoma_7_white.drawString(g, SKILL_DESCS[vhIdx, t], rx + 7, cy + 22, mFont.LEFT);
                }
            }

            // Hang nut hanh dong duoi cot phai
            int btnY = py + 198;
            ZeusUI.DrawDragonBtn(g, rx, btnY, 112, 22, 1, "HỒN HOÀN");
            ZeusUI.DrawDragonBtn(g, rx + 118, btnY, 112, 22, 0, "ĐÓNG");
        }

        public override void update()
        {
            GameScr.gI().update();
        }

        public override void updateKey()
        {
            int pw = 440, ph = 248;
            int px = (GameCanvas.w - pw) / 2;
            int py = (GameCanvas.h - ph) / 2;
            int rx = px + 182;
            int tabY = py + 25;
            int btnY = py + 198;

            if (GameCanvas.isPointerJustRelease && GameCanvas.isPointerClick)
            {
                if (GameCanvas.isPointerHoldIn(rx, tabY, 112, 19))
                {
                    GameCanvas.clearAllPointerEvent();
                    activeTab = 0;
                    return;
                }
                if (GameCanvas.isPointerHoldIn(rx + 118, tabY, 112, 19))
                {
                    GameCanvas.clearAllPointerEvent();
                    activeTab = 1;
                    return;
                }
                if (GameCanvas.isPointerHoldIn(rx, btnY, 112, 22))
                {
                    GameCanvas.clearAllPointerEvent();
                    ZeusHonHoanScr.open();
                    return;
                }
                if (GameCanvas.isPointerHoldIn(rx + 118, btnY, 112, 22)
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

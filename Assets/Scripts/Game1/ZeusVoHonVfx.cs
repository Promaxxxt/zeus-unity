using System;
using System.Collections.Generic;

namespace Game1
{
    public static class ZeusVoHonVfx
    {
        public class VoHonState
        {
            public int voHonId;
            public int soulLevel;
        }

        private class AbsorbAnim
        {
            public int charId;
            public int slotIdx;
            public int tier;
            public bool success;
            public long startMs;
        }

        private static readonly Dictionary<int, VoHonState> charVoHones = new Dictionary<int, VoHonState>();
        private static readonly Dictionary<int, AbsorbAnim> activeAbsorbs = new Dictionary<int, AbsorbAnim>();
        private static readonly Image[] vhImgs = new Image[6];
        private static bool loaded = false;

        private static readonly int[] TIER_COLORS = {
            0xFFFFFF, 0xF8FAFC, 0xFACC15, 0xA855F7, 0x312E81, 0xEF4444, 0xF59E0B
        };

        public static Image GetVoHonImg(int id)
        {
            if (id < 1 || id > 5) return null;
            if (!loaded)
            {
                loaded = true;
                for (int i = 1; i <= 5; i++)
                {
                    vhImgs[i] = GameCanvas.loadImage("/VoHon/vh_" + i + ".png");
                }
            }
            return vhImgs[id];
        }

        public static void SetCharVoHon(int charId, int voHonId, int soulLevel)
        {
            VoHonState st;
            if (!charVoHones.TryGetValue(charId, out st))
            {
                st = new VoHonState();
                charVoHones[charId] = st;
            }
            st.voHonId = voHonId;
            st.soulLevel = soulLevel;
        }

        public static void onSyncMapChar(Message msg)
        {
            try
            {
                int charId = msg.reader().readInt();
                int voHonId = msg.reader().readByte();
                int soulLevel = msg.reader().readByte();
                SetCharVoHon(charId, voHonId, soulLevel);
            }
            catch (Exception) { }
        }

        public static void onAbsorbCeremony(Message msg)
        {
            try
            {
                int charId = msg.reader().readInt();
                int slotIdx = msg.reader().readByte();
                int tier = msg.reader().readByte();
                bool success = msg.reader().readByte() != 0;

                AbsorbAnim anim = new AbsorbAnim();
                anim.charId = charId;
                anim.slotIdx = slotIdx;
                anim.tier = tier;
                anim.success = success;
                anim.startMs = mSystem.currentTimeMillis();
                activeAbsorbs[charId] = anim;

                // An hanh trang, menu & giao dien chuc nang de xem toan canh hoat anh sam set / thien loi
                Char me = Char.myCharz();
                if (me != null && me.charID == charId)
                {
                    try
                    {
                        if (GameCanvas.menu != null)
                        {
                            GameCanvas.menu.showMenu = false;
                        }
                        if (GameCanvas.panel != null)
                        {
                            GameCanvas.panel.isShow = false;
                            GameCanvas.panel.hide();
                        }
                        if (GameCanvas.panel2 != null)
                        {
                            GameCanvas.panel2.isShow = false;
                            GameCanvas.panel2.hide();
                        }
                        if (GameCanvas.currentScreen != GameScr.gI())
                        {
                            GameScr.gI().switchToMe();
                        }
                    }
                    catch (Exception) { }
                }
            }
            catch (Exception) { }
        }

        private static void DrawJaggedBolt(mGraphics g, int x0, int y0, int x1, int y1, int seed, int outerCol, int innerCol, int width)
        {
            int segs = 9;
            int px = x0, py = y0;
            for (int i = 1; i <= segs; i++)
            {
                double t = (double)i / segs;
                int nx = x0 + (int)((x1 - x0) * t);
                int ny = y0 + (int)((y1 - y0) * t);
                if (i < segs)
                {
                    int jitter = (int)(System.Math.Sin(seed * 1.7 + i * 3.1) * 14.0);
                    nx += jitter;
                }
                // Tranh bug zoomLevel^2 cua mGraphics.drawLine khi x1==x2 hoac y1==y2
                if (nx == px) nx += 1;
                if (ny == py) ny += 1;

                g.setColor(outerCol, 0.85f);
                for (int w = -width; w <= width; w++)
                {
                    g.drawLine(px + w, py, nx + w, ny);
                }
                g.setColor(innerCol, 0.98f);
                g.drawLine(px, py, nx, ny);
                px = nx;
                py = ny;
            }
        }

        private static void PaintAbsorbCeremony(mGraphics g, Char c, long now)
        {
            AbsorbAnim anim;
            if (!activeAbsorbs.TryGetValue(c.charID, out anim)) return;
            long elapsed = now - anim.startMs;
            long totalMs = anim.success ? 4000L : 5900L;
            if (elapsed > totalMs)
            {
                activeAbsorbs.Remove(c.charID);
                return;
            }

            int col = (anim.tier >= 1 && anim.tier <= 6) ? TIER_COLORS[anim.tier] : 0xF59E0B;
            int cx = c.cx;
            int cy = c.cy;
            int tick = (int)(elapsed / 45L);

            if (elapsed < 2400L)
            {
                // Pha 1: Tu khi & Sam set vay quanh nguoi khi hap thu Hon Hoan
                int pulse = 18 + (int)(System.Math.Sin(elapsed * 0.015) * 10.0);
                g.setColor(col, 0.35f);
                g.fillRect(cx - pulse, cy - 52, pulse * 2, 54);
                g.setColor(col, 0.95f);
                g.drawRect(cx - pulse - 4, cy - 54, (pulse + 4) * 2, 58);

                for (int k = 0; k < 4; k++)
                {
                    double ang = elapsed * 0.008 + k * 1.5708;
                    int sx = cx + (int)(System.Math.Cos(ang) * 42.0);
                    int sy = cy - 30 + (int)(System.Math.Sin(ang) * 28.0);
                    DrawJaggedBolt(g, sx, sy, cx, cy - 26, tick + k * 13, col, 0xFFFFFF, 1);
                }
                mFont.tahoma_7b_yellow.drawString(g, "ĐANG HẤP THỤ VÒNG " + (anim.slotIdx + 1) + "...", cx, cy - 76, mFont.CENTER);
            }
            else if (anim.success)
            {
                // Pha 2A: Thanh cong - Bung no hao quang
                long e2 = elapsed - 2400L;
                int r = 16 + (int)(e2 * 0.06);
                g.setColor(col, 0.45f);
                g.fillRect(cx - 12, cy - 160, 24, 160);
                g.setColor(0xFACC15, 0.9f);
                g.drawRect(cx - r, cy - 28 - r / 2, r * 2, r);
                mFont.tahoma_7b_yellow.drawString(g, "HẤP THỤ THÀNH CÔNG!", cx, cy - 82 - (int)(e2 * 0.01), mFont.CENTER);
            }
            else
            {
                // Pha 2B: Phan phe - THIEN LOI DANH 10 PHAT LIEN TIEP (-10 cap Hon Su)
                long e2 = elapsed - 2400L;
                if (e2 < 3000L)
                {
                    int strikeIdx = (int)(e2 / 300L); // 0..9 (10 phat)
                    long inStrike = e2 % 300L;
                    if (inStrike < 200L)
                    {
                        int skyY = cy - 260;
                        int offX = (int)(System.Math.Sin(strikeIdx * 2.3) * 14.0);
                        // Cot set thien loi giang tu troi xuong dau nhan vat
                        DrawJaggedBolt(g, cx + offX, skyY, cx, cy - 6, strikeIdx * 31 + tick, 0xDC2626, 0xFFFFFF, 3);
                        DrawJaggedBolt(g, cx - offX, skyY + 15, cx, cy - 12, strikeIdx * 17 + tick, 0x9333EA, 0xE0F2FE, 2);
                        // No mat dat
                        int blast = 20 + (int)(inStrike * 0.18);
                        g.setColor(0xEF4444, 0.55f);
                        g.fillRect(cx - blast, cy - 14, blast * 2, 18);
                        g.setColor(0xFFFFFF, 0.9f);
                        g.drawRect(cx - blast, cy - 16, blast * 2, 20);
                    }
                    mFont.tahoma_7_red.drawString(g, "THIÊN LÔI " + (strikeIdx + 1) + "/10 (-1 CẤP)", cx, cy - 82 - (int)(inStrike * 0.05), mFont.CENTER);
                }
                else
                {
                    // Phat thu 10 ket thuc: Bao the tu vong
                    g.setColor(0x991B1B, 0.6f);
                    g.fillRect(cx - 48, cy - 58, 96, 62);
                    mFont.tahoma_7_red.drawString(g, "PHẢN PHỆ BẠO THỂ! (-10 CẤP)", cx, cy - 86, mFont.CENTER);
                }
            }
        }

        public static void PaintCharVoHon(mGraphics g, Char c)
        {
            if (c == null) return;
            long now = mSystem.currentTimeMillis();

            VoHonState st;
            int vhId = 0;
            if (charVoHones.TryGetValue(c.charID, out st))
            {
                vhId = st.voHonId;
            }
            else if (Char.myCharz() != null && c.charID == Char.myCharz().charID && ZeusVoHonScr.myVoHonId > 0)
            {
                vhId = ZeusVoHonScr.myVoHonId;
            }
            if (vhId >= 1 && vhId <= 5)
            {
                Image img = GetVoHonImg(vhId);
                if (img != null)
                {
                    int bob = (int)(System.Math.Sin(now * 0.0042 + (c.charID & 7)) * 4.5);
                    int dir = (c.cdir == 0) ? 1 : c.cdir;
                    int size = 38;
                    int drawX = c.cx - dir * 32 - size / 2;
                    int drawY = c.cy - 44 - size / 2 + bob;
                    g.drawImageScale(img, drawX, drawY, size, size, 0);
                }
            }

            PaintAbsorbCeremony(g, c, now);
        }
    }
}

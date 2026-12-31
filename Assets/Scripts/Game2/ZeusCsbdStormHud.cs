using System;

namespace Game2
{

    public static class ZeusCsbdStormHud
    {
        private static bool _inStorm = false;
        private static int _dir = 0; // -1 = Left, 1 = Right
        private static string _hint = "";
        private static long _lastPacketMs = 0;

        public static void OnStormMsg(Message msg)
        {
            try
            {
                bool inStorm = msg.reader().readBoolean();
                sbyte dir = msg.reader().readByte();
                string hint = msg.reader().readUTF();
                _inStorm = inStorm;
                _dir = dir;
                _hint = hint ?? "";
                _lastPacketMs = mSystem.currentTimeMillis();
            }
            catch { }
        }

        public static void Clear()
        {
            _inStorm = false;
            _dir = 0;
            _hint = "";
        }

        public static void Paint(mGraphics g)
        {
            if (!_inStorm) return;

            // Auto-clear if left CSBD maps or no storm heartbeat for 4s
            if (TileMap.mapID < 219 || TileMap.mapID > 225)
            {
                Clear();
                return;
            }
            long now = mSystem.currentTimeMillis();
            if (now - _lastPacketMs > 4000)
            {
                Clear();
                return;
            }

            int w = GameCanvas.w;
            int h = GameCanvas.h;

            // 1) Pulsing crimson screen-edge flash vignette
            float pulse = (float)(0.5 + 0.5 * System.Math.Sin(now / 150.0));
            float alphaOuter = 0.20f + 0.30f * pulse;
            float alphaInner = 0.08f + 0.14f * pulse;
            int tOuter = 14;
            int tInner = 12;

            g.setColor(0xD90429, alphaOuter);
            g.fillRect(0, 0, w, tOuter);
            g.fillRect(0, h - tOuter, w, tOuter);
            g.fillRect(0, tOuter, tOuter, h - tOuter * 2);
            g.fillRect(w - tOuter, tOuter, tOuter, h - tOuter * 2);

            g.setColor(0xFF1E3C, alphaInner);
            g.fillRect(tOuter, tOuter, w - tOuter * 2, tInner);
            g.fillRect(tOuter, h - tOuter - tInner, w - tOuter * 2, tInner);
            g.fillRect(tOuter, tOuter + tInner, tInner, h - (tOuter + tInner) * 2);
            g.fillRect(w - tOuter - tInner, tOuter + tInner, tInner, h - (tOuter + tInner) * 2);

            // 2) Top-center warning banner with target safe map name
            int bw = System.Math.Min(w - 24, 290);
            int bh = 30;
            int bx = (w - bw) / 2;
            int by = 24;

            g.setColor(0x2B050A, 0.86f);
            g.fillRect(bx, by, bw, bh);
            g.setColor(pulse > 0.5f ? 0xFF3B30 : 0xFFD166);
            g.drawRect(bx, by, bw, bh);

            mFont.tahoma_7b_red.drawString(g, "CẢNH BÁO: NGOÀI VÙNG BO!", bx + bw / 2, by + 3, mFont.CENTER);
            string sub = string.IsNullOrEmpty(_hint) ? "Chạy ngay sang map an toàn!" : _hint;
            mFont.tahoma_7b_yellow.drawString(g, sub, bx + bw / 2, by + 16, mFont.CENTER);

            // 3) Animated bouncing directional arrow toward the safe map portal
            if (_dir != 0)
            {
                int bounce = (int)(System.Math.Sin(now / 120.0) * 6.0);
                int ay = h / 2 - 14;
                int aw = 82;
                int ah = 24;
                int ax = (_dir < 0) ? (18 + bounce) : (w - aw - 18 - bounce);

                g.setColor(0x8A0A1A, 0.88f);
                g.fillRect(ax, ay, aw, ah);
                g.setColor(0xFFD166);
                g.drawRect(ax, ay, aw, ah);

                string arrowText = (_dir < 0) ? "<<< SANG TRÁI" : "SANG PHẢI >>>";
                mFont.tahoma_7b_yellow.drawString(g, arrowText, ax + aw / 2, ay + 6, mFont.CENTER);
            }
        }
    }
}

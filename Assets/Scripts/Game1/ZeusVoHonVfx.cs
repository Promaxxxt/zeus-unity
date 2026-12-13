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

        private static readonly Dictionary<int, VoHonState> charVoHones = new Dictionary<int, VoHonState>();
        private static readonly Image[] vhImgs = new Image[6];
        private static bool loaded = false;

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

        public static void PaintCharVoHon(mGraphics g, Char c)
        {
            if (c == null) return;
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
            if (vhId < 1 || vhId > 5) return;

            Image img = GetVoHonImg(vhId);
            if (img == null) return;

            long now = mSystem.currentTimeMillis();
            int bob = (int)(System.Math.Sin(now * 0.0042 + (c.charID & 7)) * 4.5);
            int dir = (c.cdir == 0) ? 1 : c.cdir;
            int size = 38;
            // Bay noi phia sau lung / ben canh nhan vat
            int drawX = c.cx - dir * 32 - size / 2;
            int drawY = c.cy - 44 - size / 2 + bob;

            g.drawImageScale(img, drawX, drawY, size, size, 0);
        }
    }
}

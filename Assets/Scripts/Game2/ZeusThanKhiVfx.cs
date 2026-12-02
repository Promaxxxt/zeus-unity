using System;
using System.Collections.Generic;

namespace Game2
{
    public static class ZeusThanKhiVfx
    {
        private class ActiveVfx
        {
            public int ownerId;
            public int tkId;
            public int tx, ty;
            public long startMs;
            public long durationMs;
        }

        private static readonly List<ActiveVfx> effects = new List<ActiveVfx>();
        private static readonly Dictionary<int, int> playerThanKhi = new Dictionary<int, int>();
        private static readonly Dictionary<int, long> shieldUntil = new Dictionary<int, long>();
        private static readonly Dictionary<string, Image> frameCache = new Dictionary<string, Image>();

        private static Image GetFrame(string key)
        {
            Image img;
            if (frameCache.TryGetValue(key, out img)) return img;
            img = GameCanvas.loadImage("/ThanKhiVfx/" + key + ".png");
            frameCache[key] = img;
            return img;
        }

        public static void SetPlayerThanKhi(int charId, int tkId)
        {
            if (tkId >= 2103 && tkId <= 2107) playerThanKhi[charId] = tkId;
            else playerThanKhi.Remove(charId);
        }

        public static void SpawnSkillVfx(int ownerId, int tkId, int tx, int ty)
        {
            long now = mSystem.currentTimeMillis();
            long dur = (tkId == 2106) ? 1400L : (tkId == 2103 ? 1200L : 950L);
            effects.Add(new ActiveVfx { ownerId = ownerId, tkId = tkId, tx = tx, ty = ty, startMs = now, durationMs = dur });
            if (tkId == 2107) shieldUntil[ownerId] = now + 4000L;
            if (effects.Count > 24) effects.RemoveAt(0);
        }

        private static int GetCharThanKhiId(Char c)
        {
            if (c == null) return 0;
            if (c == Char.myCharz() && c.arrItemBody != null && c.arrItemBody.Length > 15)
            {
                Item it = c.arrItemBody[15];
                if (it != null && it.template != null && it.template.id >= 2103 && it.template.id <= 2107)
                    return it.template.id;
            }
            int id;
            return playerThanKhi.TryGetValue(c.charID, out id) ? id : 0;
        }

        public static void PaintCharAura(mGraphics g, Char c)
        {
            if (c == null || c.isHide) return;
            int tkId = GetCharThanKhiId(c);
            long now = mSystem.currentTimeMillis();
            int frameIdx = (int)((now / 95L) % 6L);

            if (tkId >= 2103 && tkId <= 2107)
            {
                // 1. Frame animation Hao Quang quanh nhan vat
                Image auraImg = GetFrame("aura_" + tkId + "_" + frameIdx);
                if (auraImg != null)
                {
                    g.drawImage(auraImg, c.cx, c.cy - 22, mGraphics.VCENTER | mGraphics.HCENTER);
                }

                // 2. Vu khi Than Khi bay lo lung phia sau vai
                double t = now * 0.0045;
                int floatX = c.cx - c.cdir * 21;
                int floatY = c.cy - 34 + (int)(System.Math.Sin(t) * 5.0);
                short iconId = (short)(32901 + (tkId - 2103));
                SmallImage.drawSmallImage(g, iconId, floatX, floatY, 0, mGraphics.VCENTER | mGraphics.HCENTER);
            }

            // 3. Khien Than Khi 4s sau khi no Thien Loi (#2107)
            long shEnd;
            if (shieldUntil.TryGetValue(c.charID, out shEnd) && now < shEnd)
            {
                Image shImg = GetFrame("aura_2107_" + ((frameIdx + 3) % 6));
                if (shImg != null)
                {
                    g.drawImage(shImg, c.cx, c.cy - 22, mGraphics.VCENTER | mGraphics.HCENTER);
                }
            }

            // 4. Ve cac hieu ung ky nang no trong map 1 lan/frame
            if (c == Char.myCharz()) PaintWorldEffects(g, now);
        }

        private static void PaintWorldEffects(mGraphics g, long now)
        {
            for (int i = effects.Count - 1; i >= 0; i--)
            {
                ActiveVfx e = effects[i];
                long dt = now - e.startMs;
                if (dt >= e.durationMs) { effects.RemoveAt(i); continue; }
                int f = (int)(dt * 6L / e.durationMs);
                if (f < 0) f = 0;
                if (f > 5) f = 5;

                // Man huyet khi do mo toan man hinh cho Huyet Sat (#2106)
                if (e.tkId == 2106)
                {
                    float alpha = System.Math.Max(0.05f, 0.25f * (1.0f - (float)dt / (float)e.durationMs));
                    g.setColor(0xDC2626, alpha);
                    g.fillRect(GameScr.cmx, GameScr.cmy, GameCanvas.w, GameCanvas.h);
                }

                Image skImg = GetFrame("skill_" + e.tkId + "_" + f);
                if (skImg != null)
                {
                    int drawY = (e.tkId == 2104 || e.tkId == 2107) ? (e.ty - 32) : (e.ty - 20);
                    g.drawImage(skImg, e.tx, drawY, mGraphics.VCENTER | mGraphics.HCENTER);
                }
            }
        }
    }
}

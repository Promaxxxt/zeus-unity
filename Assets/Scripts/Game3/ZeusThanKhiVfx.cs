using System;
using System.Collections.Generic;

namespace Game3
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
        private static readonly Dictionary<int, long> castStartMs = new Dictionary<int, long>();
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
            long dur = (tkId == 2106) ? 1450L : (tkId == 2103 ? 1250L : 1150L);
            effects.Add(new ActiveVfx { ownerId = ownerId, tkId = tkId, tx = tx, ty = ty, startMs = now, durationMs = dur });
            castStartMs[ownerId] = now;
            if (tkId == 2107) shieldUntil[ownerId] = now + 4000L;
            if (effects.Count > 24) effects.RemoveAt(0);
        }

        // Trong menu Than Khi: giu nguyen dung dua len xuong muot
        public static void DrawUiWeaponSpin(mGraphics g, int tkId, int cx, int cy)
        {
            if (tkId < 2103 || tkId > 2107) return;
            int f = (int)((mSystem.currentTimeMillis() / 95L) % 8L);
            Image img = GetFrame("ui_" + tkId + "_" + f);
            if (img != null) g.drawImage(img, cx, cy, mGraphics.VCENTER | mGraphics.HCENTER);
            else SmallImage.drawSmallImage(g, (short)(32760 + (tkId - 2103)), cx, cy, 0, mGraphics.VCENTER | mGraphics.HCENTER);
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
            int frameIdx = (int)((now / 85L) % 8L);

            if (tkId >= 2103 && tkId <= 2107)
            {
                Image auraImg = GetFrame("aura_" + tkId + "_" + frameIdx);
                if (auraImg != null) g.drawImage(auraImg, c.cx, c.cy - 24, mGraphics.VCENTER | mGraphics.HCENTER);

                double t = now * 0.0045;
                int floatX = c.cx - c.cdir * 26;
                int floatY = c.cy - 44 + (int)(System.Math.Sin(t) * 5.0);

                // Kiem tra animation phong to khi tung chieu Than Khi (keo dai 1.2 giay)
                float scale = 1.0f;
                long cStart;
                if (castStartMs.TryGetValue(c.charID, out cStart))
                {
                    long dt = now - cStart;
                    if (dt >= 0L && dt < 1200L)
                    {
                        // 0..300ms: phong to 1.0x -> 2.25x, 300..750ms: giu to & rung nhe, 750..1200ms: thu nho ve 1.0x
                        if (dt < 300L)
                        {
                            float p = dt / 300.0f;
                            scale = 1.0f + 1.25f * p;
                        }
                        else if (dt < 750L)
                        {
                            scale = 2.25f + 0.12f * (float)System.Math.Sin(dt * 0.035);
                        }
                        else
                        {
                            float p = (dt - 750L) / 450.0f;
                            scale = 2.25f - 1.25f * p;
                        }
                        // Day vu khi len cao hon chut tren dinh dau nhan vat khi bung chieu
                        floatY -= (int)((scale - 1.0f) * 18.0f);

                        // Ve vong song nang luong bung no quang vu khi
                        int burstR = (int)(16 + (dt * 48L) / 1200L);
                        int burstCol = (tkId == 2103) ? 0x38BDF8 : (tkId == 2105 ? 0xC084FC : (tkId == 2106 ? 0xF87171 : 0xFACC15));
                        g.setColor(burstCol);
                        g.drawRect(floatX - burstR, floatY - burstR, burstR * 2, burstR * 2);
                    }
                    else if (dt >= 1200L)
                    {
                        castStartMs.Remove(c.charID);
                    }
                }

                // Dung anh world_* xoay ngang quanh truc doc (khong xoay chong chong)
                Image wImg = GetFrame("world_" + tkId + "_" + frameIdx);
                if (wImg != null)
                {
                    if (scale > 1.02f)
                    {
                        int dw = (int)(wImg.getWidth() * scale);
                        int dh = (int)(wImg.getHeight() * scale);
                        g.drawImageScale(wImg, floatX - dw / 2, floatY - dh / 2, dw, dh, 0);
                    }
                    else
                    {
                        g.drawImage(wImg, floatX, floatY, mGraphics.VCENTER | mGraphics.HCENTER);
                    }
                }
                else
                {
                    DrawUiWeaponSpin(g, tkId, floatX, floatY);
                }
            }

            long shEnd;
            if (shieldUntil.TryGetValue(c.charID, out shEnd) && now < shEnd)
            {
                Image shImg = GetFrame("aura_2107_" + ((frameIdx + 4) % 8));
                if (shImg != null) g.drawImage(shImg, c.cx, c.cy - 24, mGraphics.VCENTER | mGraphics.HCENTER);
            }

            if (c == Char.myCharz()) PaintWorldEffects(g, now);
        }

        private static void PaintWorldEffects(mGraphics g, long now)
        {
            for (int i = effects.Count - 1; i >= 0; i--)
            {
                ActiveVfx e = effects[i];
                long dt = now - e.startMs;
                if (dt >= e.durationMs) { effects.RemoveAt(i); continue; }
                int f = (int)(dt * 8L / e.durationMs);
                if (f < 0) f = 0;
                if (f > 7) f = 7;

                if (e.tkId == 2106)
                {
                    float alpha = System.Math.Max(0.05f, 0.25f * (1.0f - (float)dt / (float)e.durationMs));
                    g.setColor(0xDC2626, alpha);
                    g.fillRect(GameScr.cmx, GameScr.cmy, GameCanvas.w, GameCanvas.h);
                }

                Image skImg = GetFrame("skill_" + e.tkId + "_" + f);
                if (skImg != null)
                {
                    int drawY = (e.tkId == 2104 || e.tkId == 2107) ? (e.ty - 36) : (e.ty - 22);
                    g.drawImage(skImg, e.tx, drawY, mGraphics.VCENTER | mGraphics.HCENTER);
                }
            }
        }
    }
}

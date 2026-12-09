#!/usr/bin/env python3
"""
V23 Client Patch (Game1 / Game2 / Game3):
- Them ZeusTitleVfx.cs ve He thong 7 Tang Danh Hieu (Tang 1, 2, 3, 4) xep tang tren dau khong de nhau, animation 12 frame.
- Hook ZeusThanKhiScr.cs sub == 15 (nhan bitmask danh hieu tu Server).
- Hook Char.cs goi ZeusTitleVfx.PaintCharTitles(g, this).
"""
import os

def build_title_vfx_cs(ns):
    return f"""using System;
using System.Collections.Generic;

namespace {ns}
{{
    public static class ZeusTitleVfx
    {{
        private static readonly Dictionary<int, int> playerTitleMask = new Dictionary<int, int>();
        private static readonly Dictionary<string, Image> texCache = new Dictionary<string, Image>();

        public static void SetPlayerTitleMask(int charId, int mask)
        {{
            if (mask == 0) playerTitleMask.Remove(charId);
            else playerTitleMask[charId] = mask;
        }}

        private static Image GetFrame(int idx, int frame)
        {{
            if (idx < 1 || idx > 8) return null;
            int f = frame % 12;
            if (f < 0) f += 12;
            string key = idx + "_" + f;
            Image img;
            if (texCache.TryGetValue(key, out img)) return img;
            img = GameCanvas.loadImage("/DanhHieu/dh_" + idx + "_f" + f + ".png");
            texCache[key] = img;
            return img;
        }}

        // Ve xep tang gon gang phia tren dau nhan vat (Tang 1 duoi cung -> Tang 4 tren cung), khong bao gio de nhau
        public static void PaintCharTitles(mGraphics g, Char c)
        {{
            if (c == null || c.statusMe == 14) return;
            int mask;
            if (!playerTitleMask.TryGetValue(c.charID, out mask) || mask == 0) return;

            long now = mSystem.currentTimeMillis();
            int f = (int)((now / 85L) % 12L);
            int baseW = 108;
            int baseH = 33;
            int row = 0;

            for (int bit = 0; bit < 8; bit++)
            {{
                if ((mask & (1 << bit)) == 0) continue;
                Image fr = GetFrame(bit + 1, f);
                if (fr == null) continue;
                double bob = System.Math.Sin(now * 0.005 + row * 0.8) * 1.5;
                int tx = c.cx - baseW / 2;
                int ty = c.cy - c.ch - 34 - row * 25 + (int)bob;
                g.drawImageScale(fr, tx, ty, baseW, baseH, 0);
                row++;
            }}
        }}
    }}
}}
"""

def patch_client():
    for ns in ("Game1", "Game2", "Game3"):
        vfx_p = f"Assets/Scripts/{ns}/ZeusTitleVfx.cs"
        open(vfx_p, "w", encoding="utf-8").write(build_title_vfx_cs(ns))
        print("[OK] Wrote", vfx_p)

        # Hook Char.cs
        ch_p = f"Assets/Scripts/{ns}/Char.cs"
        if os.path.exists(ch_p):
            t = open(ch_p, encoding="utf-8").read()
            if "ZeusTitleVfx.PaintCharTitles" not in t:
                anchor = "ZeusThanKhiVfx.PaintCharAura(g, this);"
                if anchor in t:
                    t = t.replace(anchor, anchor + "\n            ZeusTitleVfx.PaintCharTitles(g, this);", 1)
                    open(ch_p, "w", encoding="utf-8").write(t)
                    print("[OK] Hooked", ch_p)

        # Hook ZeusThanKhiScr.cs sub == 15
        tk_p = f"Assets/Scripts/{ns}/ZeusThanKhiScr.cs"
        if os.path.exists(tk_p):
            t = open(tk_p, encoding="utf-8").read()
            if "sub == 15" not in t:
                anchor = "if (sub == 7) { ZeusHudTheme.SetPlanetCooldownSec(msg.reader().readInt()); return; }"
                assert anchor in t, f"Khong thay anchor sub == 7 trong {tk_p}"
                sub15 = anchor + """
                if (sub == 15)
                {
                    int _dhOid = msg.reader().readInt();
                    int _dhMask = msg.reader().readInt();
                    ZeusTitleVfx.SetPlayerTitleMask(_dhOid, _dhMask);
                    return;
                }"""
                t = t.replace(anchor, sub15, 1)
                open(tk_p, "w", encoding="utf-8").write(t)
                print("[OK] Hooked", tk_p)

if __name__ == "__main__":
    patch_client()
    print("[DONE] V23 Client Patch hoan tat!")

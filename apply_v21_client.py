#!/usr/bin/env python3
"""
V21 Client Patch (Game1 / Game2 / Game3):
- Doc danh sach ID da tu dong cap phat tu ~/zeus/ZeusServer/honcot_ids.json (hoac ./honcot_ids.json).
- Copy 40 icon (x1..x4) vao Assets/Resources/res/x*/SmallImage/Small{ICON_ID}.png.
- Copy 240 frame animation Hon Cot (x1..x4) vao Assets/Resources/res/x*/HonCot/hc_{1..10}_f{0..5}.png.
- Tao ZeusHonCotVfx.cs: ve Aura Hon Cot 6-frame animation phia sau lung nhan vat va cao len (+54px) cho de thay.
- Va Char.cs, Controller.cs (sub=14), Panel.cs (nhan O 17: Hon Cot).
"""
import json, os, shutil

def load_ids():
    candidates = [
        "honcot_ids.json",
        os.path.expanduser("~/zeus/ZeusServer/honcot_ids.json"),
    ]
    for c in candidates:
        if os.path.exists(c):
            return json.load(open(c, "r", encoding="utf-8"))
    raise FileNotFoundError("Khong tim thay honcot_ids.json! Hay chay apply_v21_server.py truoc.")

def copy_assets(meta):
    icon_ids = meta["icon_ids"]
    copied = 0
    for sc in (1, 2, 3, 4):
        dst_small = f"Assets/Resources/res/x{sc}/SmallImage"
        os.makedirs(dst_small, exist_ok=True)
        for idx, ico in enumerate(icon_ids, 1):
            for base in ("icons", os.path.expanduser("~/zeus/ZeusServer/icons")):
                src = os.path.join(base, f"x{sc}", f"honcot_icon_{idx}.png")
                if os.path.exists(src):
                    shutil.copy2(src, os.path.join(dst_small, f"Small{ico}.png"))
                    copied += 1
                    break
    if copied != 40:
        raise RuntimeError(f"Chi copy duoc {copied}/40 SmallImage icon! Hay dam bao thu muc icons/ ton tai.")
    print(f"[OK] Da copy du {copied}/40 SmallImage icon vao Assets/Resources/res/x*/SmallImage/ (Small{icon_ids[0]}..Small{icon_ids[-1]})")

def build_vfx_cs(ns, item_ids):
    cases = "\n".join(f"                case {iid}: return {idx};" for idx, iid in enumerate(item_ids, 1))
    return f"""using System;
using System.Collections.Generic;

namespace {ns}
{{
    public static class ZeusHonCotVfx
    {{
        private static readonly Dictionary<int, int> playerHonCot = new Dictionary<int, int>();
        private static readonly Dictionary<string, Image> texCache = new Dictionary<string, Image>();

        public static void SetPlayerHonCot(int charId, int hcIdx)
        {{
            if (hcIdx <= 0) playerHonCot.Remove(charId);
            else playerHonCot[charId] = hcIdx;
        }}

        public static int ItemIdToIdx(int itemId)
        {{
            switch (itemId)
            {{
{cases}
                default: return 0;
            }}
        }}

        private static Image GetFrame(int idx, int frame)
        {{
            if (idx < 1 || idx > 10) return null;
            int f = frame % 12;
            if (f < 0) f += 12;
            string key = idx + "_" + f;
            Image img;
            if (texCache.TryGetValue(key, out img)) return img;
            img = GameCanvas.loadImage("/HonCot/hc_" + idx + "_f" + f + ".png");
            texCache[key] = img;
            return img;
        }}

        public static int GetCharHonCotIdx(Char c)
        {{
            if (c == null) return 0;
            if (c == Char.myCharz() && c.arrItemBody != null && c.arrItemBody.Length > 16)
            {{
                Item it = c.arrItemBody[16];
                if (it != null && it.template != null)
                {{
                    int localIdx = ItemIdToIdx(it.template.id);
                    if (localIdx > 0) return localIdx;
                }}
                return 0;
            }}
            int val;
            return playerHonCot.TryGetValue(c.charID, out val) ? val : 0;
        }}

        // Ve phia sau lung nhan vat & cao len tren dau/vai de thay ro tung chi tiet + animation 6 frame
        public static void PaintCharHonCot(mGraphics g, Char c)
        {{
            if (c == null || c.statusMe == 14) return;
            int idx = GetCharHonCotIdx(c);
            if (idx <= 0) return;

            long now = mSystem.currentTimeMillis();
            int f = (int)((now / 90L) % 12L);
            Image fr = GetFrame(idx, f);
            if (fr == null) return;

            float gScale = ZeusThanKhiVfx.GetGiantScale(c.charID);
            if (gScale < 1.0f) gScale = 1.0f;

            // Nhip tho nhe + lo lung phia sau lung, cao hon tam nguoi (~54px)
            double bob = System.Math.Sin(now * 0.0045) * 3.5;
            int drawSz = (int)(138.0f * gScale);
            int dirOffset = (c.cdir >= 0) ? -4 : 4;
            int cx = c.cx + dirOffset;
            int cy = c.cy - (int)(66.0f * gScale) + (int)bob;
            int flip = (c.cdir < 0) ? 2 : 0;

            g.drawImageScale(fr, cx - drawSz / 2, cy - drawSz / 2, drawSz, drawSz, flip);
        }}
    }}
}}
"""

def patch_client():
    meta = load_ids()
    copy_assets(meta)
    item_ids = meta["item_ids"]

    for ns in ("Game1", "Game2", "Game3"):
        # 1. Write ZeusHonCotVfx.cs
        vfx_p = f"Assets/Scripts/{ns}/ZeusHonCotVfx.cs"
        open(vfx_p, "w", encoding="utf-8").write(build_vfx_cs(ns, item_ids))
        print("[OK] Wrote", vfx_p)

        # 2. Hook Char.cs right next to ZeusThanKhiVfx.PaintCharAura(g, this);
        ch_p = f"Assets/Scripts/{ns}/Char.cs"
        if os.path.exists(ch_p):
            t = open(ch_p, "r", encoding="utf-8").read()
            if "ZeusHonCotVfx.PaintCharHonCot" not in t:
                anchor = "ZeusThanKhiVfx.PaintCharAura(g, this);"
                if anchor in t:
                    t = t.replace(anchor, "ZeusHonCotVfx.PaintCharHonCot(g, this);\n            " + anchor, 1)
                    open(ch_p, "w", encoding="utf-8").write(t)
                    print("[OK] Hooked", ch_p)

        # 3. Hook ZeusThanKhiScr.cs sub=14 (Sync Hon Cot Back Aura)
        tk_p = f"Assets/Scripts/{ns}/ZeusThanKhiScr.cs"
        if os.path.exists(tk_p):
            t = open(tk_p, "r", encoding="utf-8").read()
            if "sub == 14" not in t:
                anchor = "                if (sub == 7) { ZeusHudTheme.SetPlanetCooldownSec(msg.reader().readInt()); return; }"
                sub14 = anchor + """
                if (sub == 14)
                {
                    int _hcOid = msg.reader().readInt();
                    int _hcIdx = msg.reader().readByte();
                    ZeusHonCotVfx.SetPlayerHonCot(_hcOid, _hcIdx);
                    return;
                }"""
                assert anchor in t, f"sub == 7 anchor missing in {tk_p}"
                t = t.replace(anchor, sub14, 1)
                open(tk_p, "w", encoding="utf-8").write(t)
                print("[OK] Hooked", tk_p)

        # 4. Panel.cs: show subtle "Ô 17: Hồn Cốt" label when empty
        pn_p = f"Assets/Scripts/{ns}/Panel.cs"
        if os.path.exists(pn_p):
            t = open(pn_p, "r", encoding="utf-8").read()
            if "Ô 17: Hồn Cốt" not in t:
                anchor = "Item item = arrItemBody[num];"
                rep = """Item item = arrItemBody[num];
                        if (item == null && num == 16)
                        {
                            mFont.tahoma_7_grey.drawString(g, "Ô 17: Hồn Cốt", num2 + 5, num3 + 6, 0);
                        }"""
                if anchor in t:
                    t = t.replace(anchor, rep, 1)
                    open(pn_p, "w", encoding="utf-8").write(t)
                    print("[OK] Labelled slot 17 in", pn_p)

if __name__ == "__main__":
    patch_client()

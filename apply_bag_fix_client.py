#!/usr/bin/env python3
import os
import sys

def find_assets_root():
    for cand in [
        os.path.expanduser("~/zeus-unity/Assets"),
        os.path.expanduser("~/zeus-unity/ZeusUnity/Assets"),
        os.path.join(os.getcwd(), "Assets"),
    ]:
        if os.path.isdir(cand):
            return cand
    return None

ASSETS = find_assets_root()
if not ASSETS:
    print("[ERR] Khong tim thay thu muc Assets!")
    sys.exit(1)

for g in ["Game1", "Game2", "Game3"]:
    bag_path = os.path.join(ASSETS, "Scripts", g, "BagVip", "Bag.cs")
    if not os.path.isfile(bag_path):
        print(f"[WARN] Khong thay {bag_path}")
        continue
    with open(bag_path, "r", encoding="utf-8") as f:
        src = f.read()
    changed = False
    if "selected = (sbyte)index;" in src:
        src = src.replace("selected = (sbyte)index;", "selected = index;")
        changed = True
    if "selected = (sbyte)bodyIdx;" in src:
        src = src.replace("selected = (sbyte)bodyIdx;", "selected = bodyIdx;")
        changed = True
    if changed:
        with open(bag_path, "w", encoding="utf-8") as f:
            f.write(src)
        print(f"[OK] {g}/BagVip/Bag.cs (fixed sbyte overflow for slots 128-255)")
    else:
        print(f"[SKIP] {g}/BagVip/Bag.cs da sua truoc do")

print("[DONE] Hoan tat patch Client BagVip/Bag.cs!")

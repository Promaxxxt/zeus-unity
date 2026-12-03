using System;

namespace Game2
{
    public static class ZeusParallaxBg
    {
        private static string loadedBiome = "";
        private static Image[] layers = new Image[4];

        // Anh xa chuan 100% (TileMap.bgID tren Client tinh tu 0 = DB bg_id - 1)
        public static string GetBiomeForBgId(int bgId, int mapId)
        {
            if (mapId == 45 || mapId == 46 || mapId == 48) return "kami_clouds";
            if (mapId == 47 || mapId == 6 || mapId == 111 || mapId == 146) return "earth_forest";
            if (mapId == 49 || mapId == 141 || mapId == 142 || mapId == 143) return "otherworld";
            if (mapId == 154) return "beerus";
            if (mapId == 5 || mapId == 29 || mapId == 30 || mapId == 174) return "earth_kame";

            int dbBgId = bgId + 1;
            switch (dbBgId)
            {
                case 1: case 37: return "earth_aru";
                case 2: case 4:  return "earth_forest";
                case 3:          return "earth_kame";
                case 5: case 6: case 7: case 8: return "namek";
                case 9: case 10: case 31: return "saiyan";
                case 11: case 22: case 23: case 26: return "city_west";
                case 13: return "kami_clouds";
                case 14: return "otherworld";
                case 24: case 25: case 38: return "ice_cold";
                case 29: return "beerus";
                case 33: case 34: case 36: return "hell_volcano";
                case 12: case 15: case 16: case 17: case 18: case 19:
                case 20: case 21: case 27: case 28: case 30: case 32: case 35:
                    return "night_moon";
                default: return "earth_aru";
            }
        }

        private static void EnsureBiomeLoaded(string biome)
        {
            if (loadedBiome == biome && layers[0] != null) return;
            loadedBiome = biome;
            for (int i = 0; i < 4; i++)
            {
                layers[i] = GameCanvas.loadImage("/ParallaxBg/" + biome + "/L" + i + ".png");
            }
        }

        private static void DrawTiledLayer(mGraphics g, Image img, int scrollX, int offsetY, int drawH)
        {
            if (img == null) return;
            int pw = img.getWidth();
            int ph = img.getHeight();
            if (pw <= 0 || ph <= 0) return;
            int drawW = (pw * drawH + ph - 1) / ph;
            if (drawW < 64) drawW = 64;
            int offX = -(scrollX % drawW);
            if (offX > 0) offX -= drawW;
            for (int x = offX; x < GameCanvas.w + drawW; x += drawW)
            {
                g.drawImageScale(img, x, offsetY, drawW + 1, drawH, 0);
            }
        }

        // Ve 4 LOP TRANH DOC LAP (0 bong ma, chieu sau 3D that khi di chuyen & bay len cao!)
        public static bool Paint(mGraphics g)
        {
            string biome = GetBiomeForBgId(TileMap.bgID, TileMap.mapID);
            EnsureBiomeLoaded(biome);
            if (layers[0] == null) return false;

            int cmx = GameScr.cmx;
            int cmy = GameScr.cmy;
            int maxCmy = TileMap.pxh - GameCanvas.h;
            if (maxCmy < 1) maxCmy = 1;
            int liftPx = ((maxCmy - cmy) * 34) / maxCmy;
            if (liftPx < 0) liftPx = 0;
            if (liftPx > 38) liftPx = 38;

            int fullH = GameCanvas.h + 4;
            long now = mSystem.currentTimeMillis();

            // Lop 0: Bau troi + mat troi / 3 mat troi / 2 mat trang / cuc quang (truot cuc cham)
            DrawTiledLayer(g, layers[0], cmx / 24, -2, fullH);

            // Lop 1: Day nui xa / Thanh pho Capsule / Dao Namek / Thap Karin (truot cham, ha nhe khi bay)
            DrawTiledLayer(g, layers[1], cmx / 10, (liftPx / 3) - 2, fullH);

            // Lop 2: Bien may bong benh tu troi theo gio thoi gian thuc + truot trung binh
            int wind = (int)((now / 70L) % 4096L);
            DrawTiledLayer(g, layers[2], (cmx / 6) + wind, (liftPx / 2) - 2, fullH);

            // Lop 3: Doi co / Rung tre / Cay Ajissa / Vach da gan (truot nhanh & tut xuong khi bay cao!)
            DrawTiledLayer(g, layers[3], (cmx * 2) / 5, liftPx - 2, fullH);

            return true;
        }
    }
}

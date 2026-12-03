using System;

namespace Game1
{
    public static class ZeusParallaxBg
    {
        private static string loadedBiome = "";
        private static Image[] layers = new Image[4];

        // Anh xa toan bo 38 bgID (177 map) ve 12 quan the Dragon Ball chuan nguyen tac
        public static string GetBiomeForBgId(int bgId, int mapId)
        {
            // Uu tien mot so map dac biet
            if (mapId == 49 || mapId == 141 || mapId == 142 || mapId == 143) return "otherworld";
            if (mapId == 154) return "beerus";

            switch (bgId)
            {
                case 1:  // Lang Aru, Doi hoa cuc, Thung lung tre, Nha Gohan
                case 37: // Hon Que
                    return "earth_aru";
                case 2:  // Rung nam, Rung xuong, Rung Bamboo, Rung duong xi
                case 4:  // Dong Karin, Rung Karin, Tay Karin
                    return "earth_forest";
                case 3:  // Dao Kame, Nam Kame, Dao Bulong, Dao Cau Ca
                    return "earth_kame";
                case 5:  // Lang Mori, Doi nam tim, Thi tran Moori
                case 6:  // Thung lung Namek
                case 7:  // Thung lung Maima, Nui hoa vang/tim
                case 8:  // Dao Guru, Nam Guru
                    return "namek";
                case 9:  // Lang Kakarot, Doi hoang, Lang Plant, Nha Broly
                case 10: // Rung nguyen sinh, Rung thong Xayda, Rung da
                case 31: // Rung nguyen thuy, Lang Plant nguyen thuy
                    return "saiyan";
                case 11: // Thanh pho Vegeta, Sieu thi, Thanh pho Santa
                case 22: // Thanh pho phia dong/nam, Nha Bulma
                case 23: // Thanh pho phia bac, Vo dai Xen, Dai hoi vo thuat
                case 26: // Vo dai Hat Mit
                    return "city_west";
                case 13: // Than dien, Thap Karin, Hanh tinh Kaio
                    return "kami_clouds";
                case 14: // Phong tap thoi gian, Con duong ran doc
                    return "otherworld";
                case 24: // Canh dong tuyet, Rung tuyet, Nui tuyet
                case 25: // Dong song bang, Rung bang, Hang bang
                case 38: // Hanh tinh Bang Gia
                    return "ice_cold";
                case 29: // Hanh tinh Bill
                    return "beerus";
                case 33: // Dia Nguc, Nui Tu Than
                case 34: // Sa Mac Chet Choc, Vung Dat Moi
                case 36: // Hoa Dien Son, Nui Nham Thach
                    return "hell_volcano";
                case 12: // Vach nui den, Cong phi thuyen
                case 15: // Dau truong
                case 16: // Tuong thanh 1..3
                case 17: // Tang 1..4
                case 18: // Trai doc nhan
                case 19: // Trai linh Fide, Nui khi do/vang
                case 20: // Thung lung Nappa, Vuc cam, Nui khi den
                case 21: // Thung lung chet, Khe nui tu than
                case 27: // Hanh tinh Yardrat
                case 28: // Dong hai tac, Hang bach tuoc
                case 30: // Hanh tinh nguc tu
                case 32: // Cung Trang 1..3
                case 35: // Map Halloween
                    return "night_moon";
                default:
                    return "earth_aru";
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

        // Ve he thong nen 4 lop chieu sau Parallax phu kin 100% man hinh, khong lo duong ghep
        public static bool Paint(mGraphics g)
        {
            string biome = GetBiomeForBgId(TileMap.bgID, TileMap.mapID);
            EnsureBiomeLoaded(biome);
            if (layers[0] == null) return false;

            int cmx = GameScr.cmx;
            int cmy = GameScr.cmy;
            int maxCmy = TileMap.pxh - GameCanvas.h;
            if (maxCmy < 1) maxCmy = 1;
            // ty le bay len cao (0 = o day dat, 1 = bay cao tren troi)
            int liftPx = ((maxCmy - cmy) * 28) / maxCmy;
            if (liftPx < 0) liftPx = 0;
            if (liftPx > 32) liftPx = 32;

            int fullH = GameCanvas.h + 4;
            long now = mSystem.currentTimeMillis();

            // Tang 1 (L0): Bau troi + mat troi/trang/tinh van - troi cuc cham, phu kin 100%
            DrawTiledLayer(g, layers[0], cmx / 20, -2, fullH);

            // Tang 2 (L1): Day nui xa / thanh pho / lau dai - truot cham & ha nhe khi bay len cao
            DrawTiledLayer(g, layers[1], cmx / 10, (liftPx / 3) - 2, fullH);

            // Tang 3 (L2): Bien may / suong mu tu troi theo gio + truot trung binh
            int cloudWind = (int)((now / 65L) % 4096L);
            DrawTiledLayer(g, layers[2], (cmx / 6) + cloudWind, (liftPx / 2) - 2, fullH);

            // Tang 4 (L3): Doi co / rung cay / song bien gan - truot nhanh & tut xuong khi bay cao
            DrawTiledLayer(g, layers[3], cmx / 3, liftPx - 2, fullH);

            return true;
        }
    }
}

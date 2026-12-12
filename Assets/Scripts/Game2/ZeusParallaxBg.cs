using System;

namespace Game2
{
    public static class ZeusParallaxBg
    {
        private static string loadedBiome = "";
        private static Image[] layers = new Image[4];

        public static string GetBiomeForBgId(int bgId, int mapId)
        {
            // === TINH DAU DAI SAM LAM 20 MAPS (#227-#246) ===
            if (mapId == 227) return "sd_gate";
            if (mapId >= 228 && mapId <= 230) return "sd_century";
            if (mapId >= 231 && mapId <= 233) return "sd_poison";
            if (mapId >= 234 && mapId <= 236) return "sd_sunset";
            if (mapId == 237) return "sd_boss_01_flame";
            if (mapId == 238) return "sd_boss_02_bloodmoon";
            if (mapId == 239) return "sd_boss_03_emerald";
            if (mapId == 240) return "sd_boss_04_goldclaw";
            if (mapId == 241) return "sd_boss_05_jade";
            if (mapId == 242) return "sd_boss_06_titan";
            if (mapId == 243) return "sd_boss_07_azure";
            if (mapId == 244) return "sd_boss_08_eclipse";
            if (mapId == 245) return "sd_boss_09_golden";
            if (mapId == 246) return "sd_boss_10_lifelake";
            // === END TINH DAU DAI SAM LAM ===


            if (mapId == 45 || mapId == 46 || mapId == 48) return "kami_clouds";
            if (mapId == 47 || mapId == 6 || mapId == 111 || mapId == 146) return "earth_forest";
            if (mapId == 49 || mapId == 141 || mapId == 142 || mapId == 143) return "otherworld";
            if (mapId == 154) return "beerus";
            if (mapId >= 105 && mapId <= 110) return "ice_cold";
            if ((mapId >= 7 && mapId <= 13) || mapId == 25 || (mapId >= 31 && mapId <= 34) || mapId == 43) return "namek";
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

        // Ve 1 tam duy nhat phu kin man hinh + truot nhe theo vi tri map (0 lap ngang!)
        private static void DrawSingleCoverLayer(mGraphics g, Image img, int cmx, int maxCmx, int offsetY, int drawH, float extraSpan, bool anchorBottom)
        {
            if (img == null) return;
            int pw = img.getWidth();
            int ph = img.getHeight();
            if (pw <= 0 || ph <= 0) return;

            int aspectW = (pw * drawH + ph - 1) / ph;
            int minCoverW = (int)(GameCanvas.w * extraSpan);
            int drawW = System.Math.Max(aspectW, minCoverW);

            int propH = (drawW * ph) / pw;
            int actualH = System.Math.Min(propH, (int)(drawH * 1.18f));
            if (actualH < drawH) actualH = drawH;

            int clampedCmx = cmx;
            if (clampedCmx < 0) clampedCmx = 0;
            if (clampedCmx > maxCmx) clampedCmx = maxCmx;

            int scrollRange = drawW - GameCanvas.w;
            if (scrollRange < 0) scrollRange = 0;
            int offX = -(int)((long)clampedCmx * scrollRange / maxCmx);

            int drawY = anchorBottom ? (offsetY - (actualH - drawH)) : (offsetY - (actualH - drawH) / 2);
            g.drawImageScale(img, offX, drawY, drawW + 2, actualH, 0);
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

        // === TINH DAU LIVE FX V3 ===
        private static bool sdFxLoaded = false;
        private static Image sdFxClouds;
        private static Image sdFxAurora;
        private static Image sdFxWater;
        private static Image sdFxEmbers;
        private static Image sdFxPetals;
        private static Image sdFgNature;
        private static Image sdFgCrystal;
        private static Image sdFgCrimson;
        private static Image sdFgVolcanic;
        private static int sdCachedFloorMap = -1;
        private static int sdCachedFloorY = 336;

        private static void EnsureSdFxLoaded()
        {
            if (sdFxLoaded) return;
            sdFxLoaded = true;
            sdFxClouds   = GameCanvas.loadImage("/ParallaxBg/sd_fx/clouds.png");
            sdFxAurora   = GameCanvas.loadImage("/ParallaxBg/sd_fx/aurora.png");
            sdFxWater    = GameCanvas.loadImage("/ParallaxBg/sd_fx/water_shimmer.png");
            sdFxEmbers   = GameCanvas.loadImage("/ParallaxBg/sd_fx/embers.png");
            sdFxPetals   = GameCanvas.loadImage("/ParallaxBg/sd_fx/petals.png");
            sdFgNature   = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_nature.png");
            sdFgCrystal  = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_crystal.png");
            sdFgCrimson  = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_crimson.png");
            sdFgVolcanic = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_volcanic.png");
        }

        private static void DrawTiledLayer2D(mGraphics g, Image img, int scrollX, int scrollY, int drawH)
        {
            if (img == null) return;
            int pw = img.getWidth();
            int ph = img.getHeight();
            if (pw <= 0 || ph <= 0) return;
            int drawW = (pw * drawH + ph - 1) / ph;
            if (drawW < 64) drawW = 64;
            int ox = -(scrollX % drawW);
            if (ox > 0) ox -= drawW;
            int oy = -(scrollY % drawH);
            if (oy > 0) oy -= drawH;
            for (int y = oy; y < GameCanvas.h + drawH; y += drawH)
            {
                for (int x = ox; x < GameCanvas.w + drawW; x += drawW)
                {
                    g.drawImageScale(img, x, y, drawW + 1, drawH + 1, 0);
                }
            }
        }

        private static void PaintTinhDauLiveFx(mGraphics g, string biome, int cmx, long now, int fullH)
        {
            if (biome == null || !biome.StartsWith("sd_")) return;
            EnsureSdFxLoaded();
            if (biome != "sd_poison")
            {
                int cloudScroll = (cmx / 8) + (int)((now / 42L) % 8192L);
                DrawTiledLayer(g, sdFxClouds, cloudScroll, -4, fullH);
            }
            if (biome == "sd_boss_10_lifelake" || biome == "sd_boss_08_eclipse" || biome == "sd_boss_07_azure" || biome == "sd_boss_03_emerald" || biome == "sd_boss_09_golden")
            {
                int aurX1 = (cmx / 10) + (int)((now / 55L) % 8192L);
                int aurY1 = (int)(System.Math.Sin(now / 1100.0) * 12.0) - 6;
                DrawTiledLayer(g, sdFxAurora, aurX1, aurY1, fullH);
                int aurX2 = (cmx / 7) + (int)(8192L - ((now / 85L) % 8192L));
                int aurY2 = (int)(System.Math.Cos(now / 1450.0) * 10.0) + 4;
                DrawTiledLayer(g, sdFxAurora, aurX2, aurY2, fullH);
            }
            if (biome == "sd_century" || biome == "sd_poison" || biome == "sd_boss_05_jade" || biome == "sd_boss_07_azure" || biome == "sd_boss_10_lifelake")
            {
                int watX1 = (cmx / 4) + (int)((now / 28L) % 8192L);
                int watY1 = (int)(System.Math.Sin(now / 700.0) * 3.0);
                DrawTiledLayer(g, sdFxWater, watX1, watY1, fullH);
                int watX2 = (cmx / 3) + (int)(8192L - ((now / 46L) % 8192L));
                DrawTiledLayer(g, sdFxWater, watX2, watY1 + 5, fullH);
            }
            if (biome == "sd_boss_01_flame" || biome == "sd_boss_04_goldclaw" || biome == "sd_boss_08_eclipse")
            {
                int embX = (cmx / 5) + (int)((now / 45L) % 8192L);
                int embY = (int)((now / 32L) % 8192L);
                DrawTiledLayer2D(g, sdFxEmbers, embX, embY, fullH);
            }
            if (biome == "sd_boss_02_bloodmoon" || biome == "sd_sunset" || biome == "sd_boss_09_golden")
            {
                int petX = (cmx / 5) + (int)((now / 38L) % 8192L);
                int petY = (int)(8192L - ((now / 36L) % 8192L));
                DrawTiledLayer2D(g, sdFxPetals, petX, petY, fullH);
            }
        }

        private static int GetSdFloorY(int mid)
        {
            switch (mid)
            {
                case 227: return 360;
                case 228: return 360;
                case 229: return 432;
                case 230: return 360;
                case 231: return 360;
                case 232: return 432;
                case 233: return 408;
                case 234: return 408;
                case 235: return 408;
                case 236: return 288;
                case 237: return 336;
                case 238: return 360;
                case 239: return 336;
                case 240: return 456;
                case 241: return 456;
                case 242: return 384;
                case 243: return 408;
                case 244: return 336;
                case 245: return 432;
                case 246: return 480;
                default: return TileMap.pxh - 120;
            }
        }

        // Lop tien canh ve de truoc o dat (giong bg_item layer 3 cua map goc, che sach duong ke ngang tile!)
        public static void PaintForegroundOverlay(mGraphics g)
        {
            int mid = TileMap.mapID;
            if (mid < 227 || mid > 246) return;
            EnsureSdFxLoaded();
            Image fg = sdFgNature;
            if ((mid >= 228 && mid <= 230) || mid == 241 || mid == 243 || mid == 246) fg = sdFgCrystal;
            else if ((mid >= 231 && mid <= 233) || mid == 238) fg = sdFgCrimson;
            else if ((mid >= 234 && mid <= 237) || mid == 240 || mid == 242 || mid == 244) fg = sdFgVolcanic;
            if (fg == null) return;

            sdCachedFloorY = GetSdFloorY(mid);
            int tileW = 256;
            int tileH = 72;
            int startX = (GameScr.cmx / tileW) * tileW - tileW;
            int endX = GameScr.cmx + GameCanvas.w + tileW;
            int drawY = sdCachedFloorY - 30;
            for (int x = startX; x < endX; x += tileW)
            {
                g.drawImageScale(fg, x, drawY, tileW + 1, tileH, 0);
            }
        }
        // === END TINH DAU LIVE FX V3 ===

        public static bool Paint(mGraphics g)
        {
            string biome = GetBiomeForBgId(TileMap.bgID, TileMap.mapID);
            EnsureBiomeLoaded(biome);
            if (layers[0] == null) return false;

            int cmx = GameScr.cmx;
            int cmy = GameScr.cmy;
            int maxCmx = TileMap.pxw - GameCanvas.w;
            if (maxCmx < 1) maxCmx = 1;
            int maxCmy = TileMap.pxh - GameCanvas.h;
            if (maxCmy < 1) maxCmy = 1;

            // Giu liftPx nhe (toi da 14px) de b1/b2/b3 khong bi tut xuong duoi khi bay cao!
            int liftPx = ((maxCmy - cmy) * 14) / maxCmy;
            if (liftPx < 0) liftPx = 0;
            if (liftPx > 14) liftPx = 14;

            int fullH = GameCanvas.h + 4;
            // Nang nhe cac lop b1/b2/b3 len cho can doi tam mat (khong tut day man hinh)
            int raiseL1 = -(GameCanvas.h / 10);
            int raiseL2 = -(GameCanvas.h / 14);
            int raiseL3 = -(GameCanvas.h / 18);
            long now = mSystem.currentTimeMillis();

            // Lop 0: Bau troi + 1 mat troi / 1 mat trang tron deu duy nhat
            DrawSingleCoverLayer(g, layers[0], cmx, maxCmx, -2, fullH, 1.06f, false);

            // Lop 1: 1 dai nui xa / 1 Thap Karin / 1 thanh pho duy nhat
            DrawSingleCoverLayer(g, layers[1], cmx, maxCmx, raiseL1 + (liftPx / 3), fullH + (-raiseL1), 1.24f, true);

            // Lop 2: May troi theo gio
            int wind = (int)((now / 70L) % 4096L);
            DrawTiledLayer(g, layers[2], (cmx / 6) + wind, raiseL2 + (liftPx / 2), fullH + (-raiseL2));

            // Lop 3: Rung cay / doi co gan
            DrawTiledLayer(g, layers[3], (cmx * 2) / 5, raiseL3 + liftPx, fullH + (-raiseL3));

            PaintTinhDauLiveFx(g, biome, cmx, now, fullH);
            return true;
        }
    }
}

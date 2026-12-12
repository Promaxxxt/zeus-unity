using System;

namespace Game3
{
    public static class ZeusParallaxBg
    {
        private static string loadedBiome = "";
        private static Image[] layers = new Image[4];

        public static string GetBiomeForBgId(int bgId, int mapId)
        {
            // === TINH DAU DAI SAM LAM 20 MAPS (#227-#246) ===
            if (mapId == 227) return "sd_gate";
            if (mapId == 228) return "sd_century";
            if (mapId == 229) return "sd_lamngan";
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
        private static Image sdFgGate;
        private static Image sdFgCentury;
        private static Image sdFgLamNgan;

        private static void EnsureSdFxLoaded()
        {
            if (sdFxLoaded) return;
            sdFxLoaded = true;
            sdFxClouds  = GameCanvas.loadImage("/ParallaxBg/sd_fx/clouds.png");
            sdFxAurora  = GameCanvas.loadImage("/ParallaxBg/sd_fx/aurora.png");
            sdFxWater   = GameCanvas.loadImage("/ParallaxBg/sd_fx/water_shimmer.png");
            sdFgGate    = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_gate.png");
            sdFgCentury = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_century.png");
            sdFgLamNgan = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_lamngan.png");
        }

        private static void PaintTinhDauLiveFx(mGraphics g, string biome, int cmx, long now, int fullH)
        {
            if (biome == null || !biome.StartsWith("sd_")) return;
            EnsureSdFxLoaded();
            int cloudScroll = (cmx / 8) + (int)((now / 42L) % 8192L);
            DrawTiledLayer(g, sdFxClouds, cloudScroll, -4, fullH);

            if (biome == "sd_century" || biome == "sd_lamngan")
            {
                int watX1 = (cmx / 4) + (int)((now / 28L) % 8192L);
                int watY1 = (int)(System.Math.Sin(now / 700.0) * 3.0);
                DrawTiledLayer(g, sdFxWater, watX1, watY1, fullH);
            }
            if (biome == "sd_lamngan")
            {
                int aurX1 = (cmx / 10) + (int)((now / 58L) % 8192L);
                int aurY1 = (int)(System.Math.Sin(now / 1150.0) * 10.0) - 6;
                DrawTiledLayer(g, sdFxAurora, aurX1, aurY1, fullH);
            }
        }

        public static void PaintForegroundOverlay(mGraphics g)
        {
            int mid = TileMap.mapID;
            if (mid < 227 || mid > 229) return;
            EnsureSdFxLoaded();
            Image fg = (mid == 227) ? sdFgGate : ((mid == 228) ? sdFgCentury : sdFgLamNgan);
            if (fg == null) return;
            int tileW = 256;
            int tileH = 96;
            int startX = (GameScr.cmx / tileW) * tileW - tileW;
            int endX = GameScr.cmx + GameCanvas.w + tileW;
            int drawY = 456 - 32;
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

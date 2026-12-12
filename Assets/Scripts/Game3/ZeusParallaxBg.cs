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
            if (mapId == 230) return "sd_spring";
            if (mapId == 231) return "sd_mandala";
            if (mapId == 232) return "sd_spider";
            if (mapId == 233) return "sd_abyss";
            if (mapId == 234) return "sd_sunset";
            if (mapId == 235) return "sd_crystal";
            if (mapId == 236) return "sd_sakura";
            if (mapId == 237) return "sd_volcano";
            if (mapId == 238) return "sd_bloodmoon";
            if (mapId == 239) return "sd_astral";
            if (mapId == 240) return "sd_glacier";
            if (mapId == 241) return "sd_reaper";
            if (mapId == 242) return "sd_mecha";
            if (mapId == 243) return "sd_thunder";
            if (mapId == 244) return "sd_colosseum";
            if (mapId == 245) return "sd_voidrift";
            if (mapId == 246) return "sd_divinecore";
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

        private static void DrawSingleCoverLayer(mGraphics g, Image img, int cmx, int maxCmx, int offsetY, int drawH, float extraSpan, bool anchorBottom)
        {
            if (img == null) return;
            int pw = img.getWidth();
            int ph = img.getHeight();
            if (pw <= 0 || ph <= 0)
            {
                g.drawImageScale(img, 0, offsetY, GameCanvas.w + 2, drawH + 2, 0);
                return;
            }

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
        private static Image sdFgGate, sdFgCentury, sdFgLamNgan, sdFgSpring, sdFgMandala, sdFgSpider;
        private static Image sdFgAbyss, sdFgSunset, sdFgCrystal, sdFgSakura, sdFgVolcano, sdFgBloodmoon, sdFgAstral;
        private static Image sdFgGlacier, sdFgReaper, sdFgMecha, sdFgThunder;
        private static Image sdFgColosseum, sdFgVoidrift, sdFgDivinecore;

        private static void EnsureSdFxLoaded()
        {
            if (sdFxLoaded) return;
            sdFxLoaded = true;
            sdFxClouds    = GameCanvas.loadImage("/ParallaxBg/sd_fx/clouds.png");
            sdFxAurora    = GameCanvas.loadImage("/ParallaxBg/sd_fx/aurora.png");
            sdFxWater     = GameCanvas.loadImage("/ParallaxBg/sd_fx/water_shimmer.png");
            sdFgGate      = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_gate.png");
            sdFgCentury   = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_century.png");
            sdFgLamNgan   = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_lamngan.png");
            sdFgSpring    = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_spring.png");
            sdFgMandala   = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_mandala.png");
            sdFgSpider    = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_spider.png");
            sdFgAbyss     = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_abyss.png");
            sdFgSunset    = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_sunset.png");
            sdFgCrystal   = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_crystal.png");
            sdFgSakura    = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_sakura.png");
            sdFgVolcano   = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_volcano.png");
            sdFgBloodmoon = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_bloodmoon.png");
            sdFgAstral    = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_astral.png");
            sdFgGlacier   = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_glacier.png");
            sdFgReaper    = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_reaper.png");
            sdFgMecha     = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_mecha.png");
            sdFgThunder   = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_thunder.png");
            sdFgColosseum = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_colosseum.png");
            sdFgVoidrift  = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_voidrift.png");
            sdFgDivinecore = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_divinecore.png");
        }

        private static void PaintTinhDauLiveFx(mGraphics g, string biome, int cmx, long now, int fullH)
        {
            if (biome == null || !biome.StartsWith("sd_")) return;
            EnsureSdFxLoaded();
            if (biome == "sd_century" || biome == "sd_lamngan" || biome == "sd_spring" || biome == "sd_mandala")
            {
                int watX1 = (cmx / 4) + (int)((now / 28L) % 8192L);
                int watY1 = (int)(System.Math.Sin(now / 700.0) * 3.0);
                DrawTiledLayer(g, sdFxWater, watX1, watY1, fullH);
            }
            if (biome == "sd_lamngan" || biome == "sd_spider" || biome == "sd_abyss" || biome == "sd_crystal")
            {
                int aurX1 = (cmx / 10) + (int)((now / 58L) % 8192L);
                int aurY1 = (int)(System.Math.Sin(now / 1150.0) * 10.0) - 6;
                DrawTiledLayer(g, sdFxAurora, aurX1, aurY1, fullH);
            }
        }

        public static void PaintForegroundOverlay(mGraphics g)
        {
            int mid = TileMap.mapID;
            if (mid < 227 || mid > 246) return;
            EnsureSdFxLoaded();
            Image fg = sdFgGate;
            if (mid == 228) fg = sdFgCentury;
            else if (mid == 229) fg = sdFgLamNgan;
            else if (mid == 230) fg = sdFgSpring;
            else if (mid == 231) fg = sdFgMandala;
            else if (mid == 232) fg = sdFgSpider;
            else if (mid == 233) fg = sdFgAbyss;
            else if (mid == 234) fg = sdFgSunset;
            else if (mid == 235) fg = sdFgCrystal;
            else if (mid == 236) fg = sdFgSakura;
            else if (mid == 237) fg = sdFgVolcano;
            else if (mid == 238) fg = sdFgBloodmoon;
            else if (mid == 239) fg = sdFgAstral;
            else if (mid == 240) fg = sdFgGlacier;
            else if (mid == 241) fg = sdFgReaper;
            else if (mid == 242) fg = sdFgMecha;
            else if (mid == 243) fg = sdFgThunder;
            else if (mid == 244) fg = sdFgColosseum;
            else if (mid == 245) fg = sdFgVoidrift;
            else if (mid == 246) fg = sdFgDivinecore;
            if (fg == null) return;
            int tileW = 256;
            int tileH = 96;
            int startX = (GameScr.cmx / tileW) * tileW - tileW;
            int endX = GameScr.cmx + GameCanvas.w + tileW;
            int drawY = (TileMap.pxh > tileH) ? (TileMap.pxh - tileH) : (456 - 32);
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

            // Luon clear nen truoc khi ve L0 de KHONG BAO GIO bi loi nhang nhang (Hall of Mirrors)!
            g.setColor(0x0A1020);
            g.fillRect(0, 0, GameCanvas.w, GameCanvas.h);

            int cmx = GameScr.cmx;
            int cmy = GameScr.cmy;
            int maxCmx = TileMap.pxw - GameCanvas.w;
            if (maxCmx < 1) maxCmx = 1;
            int maxCmy = TileMap.pxh - GameCanvas.h;
            if (maxCmy < 1) maxCmy = 1;

            int liftPx = ((maxCmy - cmy) * 14) / maxCmy;
            if (liftPx < 0) liftPx = 0;
            if (liftPx > 14) liftPx = 14;

            int fullH = GameCanvas.h + 4;
            int raiseL1 = -(GameCanvas.h / 10);
            int raiseL2 = -(GameCanvas.h / 14);
            int raiseL3 = -(GameCanvas.h / 18);
            long now = mSystem.currentTimeMillis();

            DrawSingleCoverLayer(g, layers[0], cmx, maxCmx, -2, fullH, 1.06f, false);
            DrawSingleCoverLayer(g, layers[1], cmx, maxCmx, raiseL1 + (liftPx / 3), fullH + (-raiseL1), 1.24f, true);
            int wind = (int)((now / 70L) % 4096L);
            DrawTiledLayer(g, layers[2], (cmx / 6) + wind, raiseL2 + (liftPx / 2), fullH + (-raiseL2));
            DrawTiledLayer(g, layers[3], (cmx * 2) / 5, raiseL3 + liftPx, fullH + (-raiseL3));

            PaintTinhDauLiveFx(g, biome, cmx, now, fullH);
            return true;
        }
    }
}

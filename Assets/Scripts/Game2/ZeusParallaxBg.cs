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
        private static Image sdFgGate, sdFgCentury, sdFgLamNgan, sdFgSpring, sdFgMandala, sdFgSpider;
        private static Image sdFgAbyss, sdFgSunset, sdFgCrystal, sdFgSakura, sdFgVolcano, sdFgBloodmoon, sdFgAstral;
        private static Image sdFgGlacier, sdFgReaper, sdFgMecha, sdFgThunder;
        private static Image sdFgColosseum, sdFgVoidrift, sdFgDivinecore;

        // 20-Map Live Animated Eff Sprites (V4)
        private static Image efLeafGreen, efFireflyGold, efBlueWisp, efSporePurple, efMapleRed;
        private static Image efCrystalShard, efSakuraPetal, efLanternGlow, efEmberFire, efBloodPetal;
        private static Image efStarSpark, efSnowFlake, efSoulFlame, efMechaSpark, efLightningOrb;
        private static Image efPhoenixFeather, efPrismShard, efDivineLotus;
        private static Image efSunbeam, efLightning, efLightningFire, efLightningVoid, efMeteor;

        private static void EnsureSdFxLoaded()
        {
            if (sdFxLoaded) return;
            sdFxLoaded = true;
            sdFxClouds     = GameCanvas.loadImage("/ParallaxBg/sd_fx/clouds.png");
            sdFxAurora     = GameCanvas.loadImage("/ParallaxBg/sd_fx/aurora.png");
            sdFxWater      = GameCanvas.loadImage("/ParallaxBg/sd_fx/water_shimmer.png");
            sdFgGate       = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_gate.png");
            sdFgCentury    = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_century.png");
            sdFgLamNgan    = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_lamngan.png");
            sdFgSpring     = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_spring.png");
            sdFgMandala    = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_mandala.png");
            sdFgSpider     = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_spider.png");
            sdFgAbyss      = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_abyss.png");
            sdFgSunset     = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_sunset.png");
            sdFgCrystal    = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_crystal.png");
            sdFgSakura     = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_sakura.png");
            sdFgVolcano    = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_volcano.png");
            sdFgBloodmoon  = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_bloodmoon.png");
            sdFgAstral     = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_astral.png");
            sdFgGlacier    = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_glacier.png");
            sdFgReaper     = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_reaper.png");
            sdFgMecha      = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_mecha.png");
            sdFgThunder    = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_thunder.png");
            sdFgColosseum  = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_colosseum.png");
            sdFgVoidrift   = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_voidrift.png");
            sdFgDivinecore = GameCanvas.loadImage("/ParallaxBg/sd_fx/fg_divinecore.png");

            efLeafGreen      = GameCanvas.loadImage("/ParallaxBg/sd_eff/pt_leaf_green.png");
            efFireflyGold    = GameCanvas.loadImage("/ParallaxBg/sd_eff/pt_firefly_gold.png");
            efBlueWisp       = GameCanvas.loadImage("/ParallaxBg/sd_eff/pt_blue_wisp.png");
            efSporePurple    = GameCanvas.loadImage("/ParallaxBg/sd_eff/pt_spore_purple.png");
            efMapleRed       = GameCanvas.loadImage("/ParallaxBg/sd_eff/pt_maple_red.png");
            efCrystalShard   = GameCanvas.loadImage("/ParallaxBg/sd_eff/pt_crystal_shard.png");
            efSakuraPetal    = GameCanvas.loadImage("/ParallaxBg/sd_eff/pt_sakura_petal.png");
            efLanternGlow    = GameCanvas.loadImage("/ParallaxBg/sd_eff/pt_lantern_glow.png");
            efEmberFire      = GameCanvas.loadImage("/ParallaxBg/sd_eff/pt_ember_fire.png");
            efBloodPetal     = GameCanvas.loadImage("/ParallaxBg/sd_eff/pt_blood_petal.png");
            efStarSpark      = GameCanvas.loadImage("/ParallaxBg/sd_eff/pt_star_spark.png");
            efSnowFlake      = GameCanvas.loadImage("/ParallaxBg/sd_eff/pt_snow_flake.png");
            efSoulFlame      = GameCanvas.loadImage("/ParallaxBg/sd_eff/pt_soul_flame.png");
            efMechaSpark     = GameCanvas.loadImage("/ParallaxBg/sd_eff/pt_mecha_spark.png");
            efLightningOrb   = GameCanvas.loadImage("/ParallaxBg/sd_eff/pt_lightning_orb.png");
            efPhoenixFeather = GameCanvas.loadImage("/ParallaxBg/sd_eff/pt_phoenix_feather.png");
            efPrismShard     = GameCanvas.loadImage("/ParallaxBg/sd_eff/pt_prism_shard.png");
            efDivineLotus    = GameCanvas.loadImage("/ParallaxBg/sd_eff/pt_divine_lotus.png");
            efSunbeam        = GameCanvas.loadImage("/ParallaxBg/sd_eff/eff_sunbeam.png");
            efLightning      = GameCanvas.loadImage("/ParallaxBg/sd_eff/eff_lightning.png");
            efLightningFire  = GameCanvas.loadImage("/ParallaxBg/sd_eff/eff_lightning_fire.png");
            efLightningVoid  = GameCanvas.loadImage("/ParallaxBg/sd_eff/eff_lightning_void.png");
            efMeteor         = GameCanvas.loadImage("/ParallaxBg/sd_eff/eff_meteor.png");
        }

        // Deterministic zero-GC particle renderer (modes: 0=fall, 1=rise, 2=orbit/firefly, 3=wind_fall, 4=meteor)
        private static void DrawSdParticles(mGraphics g, Image img, int count, int mode, int baseSz, long now, int originX, int originY, int spanW, int spanH, int seed)
        {
            if (img == null || count <= 0) return;
            double t = now * 0.001;
            int wPad = spanW + 80;
            int hPad = spanH + 80;
            for (int i = 0; i < count; i++)
            {
                int h1 = ((i * 73 + seed * 31) & 1023);
                int h2 = ((i * 197 + seed * 53) & 1023);
                int h3 = ((i * 311 + seed * 17) & 255);
                double spd = 0.65 + (h3 / 255.0) * 0.85;
                int sz = (int)(baseSz * (0.72 + (h3 / 255.0) * 0.56));
                double px = 0, py = 0;
                if (mode == 0) // Gentle falling sway
                {
                    double rawY = (h2 * 1.1 + t * 28.0 * spd) % hPad;
                    double rawX = (h1 * 1.7 + System.Math.Sin(t * 1.4 * spd + i) * 26.0 - t * 10.0 * spd) % wPad;
                    if (rawX < 0) rawX += wPad;
                    px = originX - 40 + rawX;
                    py = originY - 40 + rawY;
                }
                else if (mode == 1) // Rising float (embers, wisps, lanterns, souls)
                {
                    double rawY = hPad - ((h2 * 1.1 + t * 26.0 * spd) % hPad);
                    double rawX = (h1 * 1.7 + System.Math.Sin(t * 1.7 * spd + i * 1.3) * 20.0) % wPad;
                    if (rawX < 0) rawX += wPad;
                    px = originX - 40 + rawX;
                    py = originY - 40 + rawY;
                }
                else if (mode == 2) // Bobbing fireflies / twinkling sparkles
                {
                    double baseX = (h1 * 1.7) % spanW;
                    double baseY = (h2 * 0.9) % spanH;
                    px = originX + baseX + System.Math.Cos(t * 1.1 * spd + i * 2.1) * 22.0;
                    py = originY + baseY + System.Math.Sin(t * 1.6 * spd + i * 1.7) * 16.0;
                    double pulse = 0.65 + 0.35 * System.Math.Sin(t * 3.2 * spd + i * 2.7);
                    sz = (int)(sz * pulse);
                }
                else if (mode == 3) // Wind-blown diagonal storm (sakura, maple, snow, plasma)
                {
                    double rawX = (h1 * 1.9 + t * 54.0 * spd) % wPad;
                    double rawY = (h2 * 1.1 + t * 38.0 * spd + System.Math.Sin(t * 2.2 + i) * 14.0) % hPad;
                    px = originX - 40 + rawX;
                    py = originY - 40 + rawY;
                }
                else // mode == 4: Shooting starlight meteors
                {
                    double period = 3.2 + (i % 4) * 1.1;
                    double phase = (t + (h1 % 100) * 0.05) % period;
                    if (phase > 1.35) continue;
                    double p = phase / 1.35;
                    px = originX + ((h1 * 1.5) % spanW) + p * 190.0 - 60.0;
                    py = originY + ((h2 * 0.35) % (spanH * 0.45)) + p * 110.0;
                }
                if (sz < 4) sz = 4;
                g.drawImageScale(img, (int)px, (int)py, sz, sz, 0);
            }
        }

        private static void DrawSdSunbeams(mGraphics g, long now, int cmx, int fullH)
        {
            if (efSunbeam == null) return;
            int w = GameCanvas.w;
            for (int i = 0; i < 3; i++)
            {
                int bx = ((i * 210 - (cmx / 6)) % (w + 180));
                if (bx < -140) bx += (w + 180);
                int sway = (int)(System.Math.Sin(now * 0.0007 + i * 2.1) * 18.0);
                g.drawImageScale(efSunbeam, bx + sway, -10, 160, fullH + 20, 0);
            }
        }

        private static void DrawSdLightning(mGraphics g, Image bolt, long now, int cmx, int fullH, int seed)
        {
            if (bolt == null) return;
            long slot = (now + seed * 370L) % 2600L;
            if (slot > 210L) return; // Quick dramatic flash
            int w = GameCanvas.w;
            int idx = (int)(((now + seed * 370L) / 2600L) & 7L);
            int lx = ((idx * 137 + seed * 53 - (cmx / 5)) % (w - 40));
            if (lx < 20) lx += (w - 60);
            g.drawImageScale(bolt, lx, 0, 130, (int)(fullH * 0.68), 0);
        }

        private static void PaintTinhDauLiveFx(mGraphics g, string biome, int cmx, long now, int fullH)
        {
            if (biome == null || !biome.StartsWith("sd_")) return;
            EnsureSdFxLoaded();
            int w = GameCanvas.w;

            // Classic shimmer / aurora only on early biomes that use them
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

            // Per-Biome Mid-Air Live Map Eff (#227-#246)
            if (biome == "sd_gate") {
                DrawSdSunbeams(g, now, cmx, fullH);
                DrawSdParticles(g, efLeafGreen, 12, 0, 14, now, 0, 0, w, fullH, 227);
                DrawSdParticles(g, efFireflyGold, 10, 2, 13, now, 0, 40, w, fullH - 60, 1227);
            } else if (biome == "sd_century") {
                DrawSdParticles(g, efFireflyGold, 14, 2, 14, now, 0, 30, w, fullH - 50, 228);
                DrawSdParticles(g, efLeafGreen, 10, 0, 13, now, 0, 0, w, fullH, 1228);
            } else if (biome == "sd_lamngan") {
                DrawSdParticles(g, efBlueWisp, 16, 1, 15, now, 0, 20, w, fullH - 30, 229);
            } else if (biome == "sd_spring") {
                DrawSdSunbeams(g, now, cmx, fullH);
                DrawSdParticles(g, efBlueWisp, 12, 1, 13, now, 0, 40, w, fullH - 40, 230);
                DrawSdParticles(g, efLeafGreen, 9, 0, 13, now, 0, 0, w, fullH, 1230);
            } else if (biome == "sd_mandala") {
                DrawSdParticles(g, efSporePurple, 15, 1, 14, now, 0, 20, w, fullH - 30, 231);
                DrawSdParticles(g, efFireflyGold, 8, 2, 11, now, 0, 50, w, fullH - 60, 1231);
            } else if (biome == "sd_spider") {
                DrawSdParticles(g, efSporePurple, 14, 2, 13, now, 0, 20, w, fullH - 30, 232);
                DrawSdParticles(g, efBlueWisp, 10, 1, 12, now, 0, 30, w, fullH - 40, 1232);
            } else if (biome == "sd_abyss") {
                DrawSdParticles(g, efBlueWisp, 15, 1, 14, now, 0, 10, w, fullH - 20, 233);
                DrawSdParticles(g, efCrystalShard, 9, 2, 12, now, 0, 30, w, fullH - 40, 1233);
            } else if (biome == "sd_sunset") {
                DrawSdSunbeams(g, now, cmx, fullH);
                DrawSdParticles(g, efMapleRed, 16, 3, 15, now, 0, 0, w, fullH, 234);
                DrawSdParticles(g, efFireflyGold, 8, 2, 12, now, 0, 40, w, fullH - 60, 1234);
            } else if (biome == "sd_crystal") {
                DrawSdParticles(g, efCrystalShard, 14, 2, 15, now, 0, 10, w, fullH - 20, 235);
                DrawSdParticles(g, efBlueWisp, 10, 1, 12, now, 0, 30, w, fullH - 40, 1235);
            } else if (biome == "sd_sakura") {
                DrawSdParticles(g, efSakuraPetal, 18, 3, 14, now, 0, 0, w, fullH, 236);
                DrawSdParticles(g, efLanternGlow, 7, 1, 22, now, 0, 10, w, fullH - 40, 1236);
            } else if (biome == "sd_volcano") {
                DrawSdLightning(g, efLightningFire, now, cmx, fullH, 237);
                DrawSdParticles(g, efEmberFire, 20, 1, 14, now, 0, 20, w, fullH - 10, 237);
            } else if (biome == "sd_bloodmoon") {
                DrawSdParticles(g, efBloodPetal, 16, 3, 15, now, 0, 0, w, fullH, 238);
                DrawSdParticles(g, efEmberFire, 10, 1, 12, now, 0, 30, w, fullH - 20, 1238);
            } else if (biome == "sd_astral") {
                DrawSdParticles(g, efMeteor, 4, 4, 48, now, 0, 0, w, fullH, 239);
                DrawSdParticles(g, efStarSpark, 14, 2, 14, now, 0, 10, w, fullH - 30, 1239);
            } else if (biome == "sd_glacier") {
                DrawSdParticles(g, efSnowFlake, 20, 3, 15, now, 0, 0, w, fullH, 240);
                DrawSdParticles(g, efBlueWisp, 8, 2, 12, now, 0, 20, w, fullH - 40, 1240);
            } else if (biome == "sd_reaper") {
                DrawSdParticles(g, efSoulFlame, 14, 1, 18, now, 0, 20, w, fullH - 20, 241);
                DrawSdParticles(g, efBloodPetal, 10, 0, 13, now, 0, 0, w, fullH, 1241);
            } else if (biome == "sd_mecha") {
                DrawSdParticles(g, efMechaSpark, 16, 1, 14, now, 0, 10, w, fullH - 20, 242);
                DrawSdParticles(g, efLightningOrb, 10, 2, 13, now, 0, 20, w, fullH - 40, 1242);
            } else if (biome == "sd_thunder") {
                DrawSdLightning(g, efLightning, now, cmx, fullH, 243);
                DrawSdParticles(g, efLightningOrb, 18, 3, 15, now, 0, 0, w, fullH, 243);
            } else if (biome == "sd_colosseum") {
                DrawSdSunbeams(g, now, cmx, fullH);
                DrawSdParticles(g, efPhoenixFeather, 14, 3, 18, now, 0, 0, w, fullH, 244);
                DrawSdParticles(g, efEmberFire, 12, 1, 13, now, 0, 30, w, fullH - 20, 1244);
            } else if (biome == "sd_voidrift") {
                DrawSdLightning(g, efLightningVoid, now, cmx, fullH, 245);
                DrawSdParticles(g, efPrismShard, 16, 2, 16, now, 0, 10, w, fullH - 20, 245);
                DrawSdParticles(g, efSporePurple, 10, 1, 13, now, 0, 30, w, fullH - 30, 1245);
            } else if (biome == "sd_divinecore") {
                DrawSdSunbeams(g, now, cmx, fullH);
                DrawSdParticles(g, efMeteor, 5, 4, 52, now, 0, 0, w, fullH, 246);
                DrawSdParticles(g, efDivineLotus, 16, 0, 16, now, 0, 0, w, fullH, 1246);
                DrawSdParticles(g, efStarSpark, 14, 2, 15, now, 0, 10, w, fullH - 30, 2246);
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
            if (fg != null)
            {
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

            // Close-up Foreground Depth Particles (in front of character & tiles for 3D immersion!)
            long now = mSystem.currentTimeMillis();
            int ox = GameScr.cmx;
            int oy = GameScr.cmy;
            int sw = GameCanvas.w;
            int sh = GameCanvas.h;
            Image fgPt = efFireflyGold;
            int fgMode = 2;
            if (mid == 227 || mid == 228 || mid == 230) { fgPt = efLeafGreen; fgMode = 0; }
            else if (mid == 229 || mid == 233) { fgPt = efBlueWisp; fgMode = 1; }
            else if (mid == 231 || mid == 232) { fgPt = efSporePurple; fgMode = 1; }
            else if (mid == 234) { fgPt = efMapleRed; fgMode = 3; }
            else if (mid == 235) { fgPt = efCrystalShard; fgMode = 2; }
            else if (mid == 236) { fgPt = efSakuraPetal; fgMode = 3; }
            else if (mid == 237) { fgPt = efEmberFire; fgMode = 1; }
            else if (mid == 238) { fgPt = efBloodPetal; fgMode = 3; }
            else if (mid == 239) { fgPt = efStarSpark; fgMode = 2; }
            else if (mid == 240) { fgPt = efSnowFlake; fgMode = 3; }
            else if (mid == 241) { fgPt = efSoulFlame; fgMode = 1; }
            else if (mid == 242) { fgPt = efMechaSpark; fgMode = 1; }
            else if (mid == 243) { fgPt = efLightningOrb; fgMode = 3; }
            else if (mid == 244) { fgPt = efPhoenixFeather; fgMode = 3; }
            else if (mid == 245) { fgPt = efPrismShard; fgMode = 2; }
            else if (mid == 246) { fgPt = efDivineLotus; fgMode = 0; }
            DrawSdParticles(g, fgPt, 7, fgMode, 18, now, ox, oy, sw, sh, 9000 + mid);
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

#!/usr/bin/env python3
"""V19 Client Patch: Send Focused Target (mobFocus/charFocus) + 4 Distinct Directional/Targeted Skill Styles (HK3/6/9/10) across Game1/Game2/Game3."""
import os

V19_VFX_BLOCK = r"""                // ===== V19 4-STYLE DIRECTIONAL & TARGETED CINEMA VFX (HK3 / HK6 / HK9 / HK10) =====
                int rSlot = (e.ringSlot == 3 || e.ringSlot == 6 || e.ringSlot == 9 || e.ringSlot == 10) ? e.ringSlot : 10;
                int rTier = (e.ringTier < 1 || e.ringTier > 6) ? 6 : e.ringTier;
                bool isGodGold10 = (rSlot == 10 && rTier == 6);
                int tierCol = GetTierColor(rTier);
                double prog = (double)dt / (double)e.durationMs;
                if (prog < 0.0) prog = 0.0;
                if (prog > 1.0) prog = 1.0;

                Image hkImg = GetHonKyTex("hk_" + e.tkId + "_t" + rTier);
                Image fxImg = GetHonKyTex("fx_" + e.tkId + "_t" + rTier);
                Image pilImg = GetHonKyTex("pillar_t" + rTier);
                Image ringTex = ZeusHonHoanVfx.GetTex(isGodGold10 ? "ring_sp10" : ("ring_" + rTier));
                Image spImg = ZeusHonHoanVfx.GetTex("spark_" + rTier);
                int topY = GameScr.cmy - 24;
                int csx = (e.sx != 0 || e.sy != 0) ? e.sx : e.tx;
                int csy = (e.sx != 0 || e.sy != 0) ? e.sy : e.ty;

                if (rSlot == 3)
                {
                    // ===== KIEU 1 (HK3): PHI TIEU / NANG LUONG TRUY DUOI DINH HUONG TU CASTER -> MUC TIEU -> NO BUNG =====
                    double flyEnd = 0.46;
                    if (prog <= flyEnd)
                    {
                        double fp = prog / flyEnd;
                        double ease = fp * (1.8 - 0.8 * fp);
                        // Duong cong parabol nhe + 6 hat duoi sao choi
                        for (int tr = 5; tr >= 0; tr--)
                        {
                            double tp = System.Math.Max(0.0, ease - tr * 0.055);
                            int arc = (int)(System.Math.Sin(tp * 3.14159) * 42.0);
                            int px = csx + (int)((e.tx - csx) * tp);
                            int py = (csy - 26) + (int)(((e.ty - 26) - (csy - 26)) * tp) - arc;
                            if (tr == 0)
                            {
                                Image proj = (fxImg != null) ? fxImg : hkImg;
                                if (proj != null)
                                {
                                    int psz = 112;
                                    g.drawImageScale(proj, px - psz / 2, py - psz / 2, psz, psz, (e.tx < csx) ? 2 : 0);
                                }
                            }
                            else if (spImg != null)
                            {
                                int ssz = 26 - tr * 3;
                                g.drawImageScale(spImg, px - ssz / 2, py - ssz / 2, ssz, ssz, 0);
                            }
                        }
                    }
                    if (prog >= 0.40)
                    {
                        double ip = (prog - 0.40) / 0.60;
                        if (ip > 1.0) ip = 1.0;
                        if (ringTex != null)
                        {
                            int rw = (int)(55 + ip * 225);
                            int rh = (int)(rw * 0.36);
                            g.drawImageScale(ringTex, e.tx - rw / 2, e.ty - 10 - rh / 2, rw, rh, 0);
                        }
                        if (hkImg != null)
                        {
                            double sc = (ip < 0.25) ? (0.45 + (ip / 0.25) * 0.72) : System.Math.Max(0.20, 1.17 - (ip - 0.25) * 1.30);
                            int sz = (int)(178 * sc);
                            g.drawImageScale(hkImg, e.tx - sz / 2, e.ty - 40 - sz / 2, sz, sz, 0);
                        }
                        if (spImg != null)
                        {
                            for (int k = 0; k < 8; k++)
                            {
                                double a = k * (6.283 / 8.0) + ip * 2.2;
                                double rad = 18.0 + ip * 96.0;
                                int ox = e.tx + (int)(System.Math.Cos(a) * rad);
                                int oy = e.ty - 26 + (int)(System.Math.Sin(a) * rad * 0.62);
                                int ssz = (int)(22 * (1.0 - ip * 0.65));
                                if (ssz > 4) g.drawImageScale(spImg, ox - ssz / 2, oy - ssz / 2, ssz, ssz, 0);
                            }
                        }
                    }
                }
                else if (rSlot == 6)
                {
                    // ===== KIEU 2 (HK6): TU LUC HO THE TAI CASTER -> PHONG 3 LUONG SONG XUNG KICH QUET TOI MUC TIEU =====
                    if (prog < 0.45)
                    {
                        double ap = prog / 0.45;
                        if (ringTex != null)
                        {
                            int rw = (int)(70 + ap * 180);
                            g.drawImageScale(ringTex, csx - rw / 2, csy - 10 - (int)(rw * 0.18), rw, (int)(rw * 0.36), 0);
                        }
                        if (hkImg != null)
                        {
                            int sz = (int)(120 * (0.6 + ap * 0.55));
                            g.drawImageScale(hkImg, csx - sz / 2, csy - 34 - sz / 2, sz, sz, 0);
                        }
                    }
                    // 3 luong song nang luong (tren / giua / duoi) lao lien tiep tu Caster toi Muc Tieu!
                    for (int w = 0; w < 3; w++)
                    {
                        double wp = (prog - 0.12 - w * 0.08) / 0.48;
                        if (wp < 0.0 || wp > 1.0) continue;
                        double ease = 1.0 - (1.0 - wp) * (1.0 - wp);
                        int arcSign = (w == 0) ? -1 : ((w == 1) ? 0 : 1);
                        int arc = (int)(System.Math.Sin(ease * 3.14159) * 52.0 * arcSign);
                        int wx = csx + (int)((e.tx - csx) * ease);
                        int wy = (csy - 28) + (int)(((e.ty - 28) - (csy - 28)) * ease) + arc;
                        Image waveImg = (fxImg != null) ? fxImg : hkImg;
                        if (waveImg != null)
                        {
                            int wsz = (w == 1) ? 124 : 96;
                            g.drawImageScale(waveImg, wx - wsz / 2, wy - wsz / 2, wsz, wsz, (e.tx < csx) ? 2 : 0);
                        }
                        if (spImg != null)
                        {
                            int tx2 = csx + (int)((e.tx - csx) * System.Math.Max(0.0, ease - 0.10));
                            int ty2 = (csy - 28) + (int)(((e.ty - 28) - (csy - 28)) * System.Math.Max(0.0, ease - 0.10)) + arc;
                            g.drawImageScale(spImg, tx2 - 11, ty2 - 11, 22, 22, 0);
                        }
                    }
                    // No chan dong ngay tai Muc Tieu
                    if (prog >= 0.46)
                    {
                        double ip = (prog - 0.46) / 0.54;
                        if (ringTex != null)
                        {
                            int rw = (int)(75 + ip * 285);
                            g.drawImageScale(ringTex, e.tx - rw / 2, e.ty - 10 - (int)(rw * 0.18), rw, (int)(rw * 0.36), 0);
                        }
                        if (hkImg != null)
                        {
                            double sc = (ip < 0.25) ? (0.5 + ip * 2.4) : System.Math.Max(0.2, 1.10 - (ip - 0.25) * 1.2);
                            int sz = (int)(220 * sc);
                            g.drawImageScale(hkImg, e.tx - sz / 2, e.ty - 45 - sz / 2, sz, sz, 0);
                        }
                    }
                }
                else
                {
                    // ===== KIEU 3 (HK9: KHOA MUC TIEU - THIEN GIANG LIEN HOAN) & KIEU 4 (HK10: TUYET KY THAN CAP 3 GIAI DOAN) =====
                    // Giai doan mo man HK9/HK10: Tia khoa muc tieu + Cot sang truyen nang luong tu Caster -> Target!
                    if (prog < 0.30 && spImg != null)
                    {
                        double lp = prog / 0.30;
                        int streamCnt = (rSlot == 10) ? 2 : 1;
                        for (int st = 0; st < streamCnt; st++)
                        {
                            int sign = (st == 0) ? -1 : 1;
                            for (int tr = 4; tr >= 0; tr--)
                            {
                                double tp = System.Math.Max(0.0, lp - tr * 0.06);
                                int arc = (int)(System.Math.Sin(tp * 3.14159) * 58.0 * sign);
                                int px = csx + (int)((e.tx - csx) * tp);
                                int py = (csy - 26) + (int)(((e.ty - 26) - (csy - 26)) * tp) + arc;
                                int ssz = 26 - tr * 3;
                                g.drawImageScale(spImg, px - ssz / 2, py - ssz / 2, ssz, ssz, 0);
                            }
                        }
                    }

                    if (e.tkId == 2103)
                    {
                        // #2103 THOI KHONG NGUNG DONG: KHONG GIAN DONG BANG + DONG HO KHONG LO + PHA LE TREO TAI MUC TIEU
                        float veilMax = (rSlot == 9) ? 0.24f : 0.30f;
                        float veilEnv = (prog < 0.10) ? (float)(prog / 0.10) : ((prog > 0.88) ? (float)((1.0 - prog) / 0.12) : 1.0f);
                        g.setColor((rTier == 1 || rTier == 4) ? 0x0EA5E9 : tierCol, System.Math.Max(0.02f, veilMax * veilEnv));
                        g.fillRect(GameScr.cmx, GameScr.cmy, GameCanvas.w, GameCanvas.h);

                        if (ringTex != null)
                        {
                            int rCnt = (rSlot == 10 && isGodGold10) ? 3 : 2;
                            int maxW = (rSlot == 9) ? 440 : (isGodGold10 ? 640 : 500);
                            for (int ri = 0; ri < rCnt; ri++)
                            {
                                double rp = System.Math.Min(1.0, System.Math.Max(0.0, prog * 2.2 - ri * 0.20));
                                double ease = 1.0 - (1.0 - rp) * (1.0 - rp);
                                int rw = (int)(70 + ease * maxW);
                                int rh = (int)(rw * 0.36);
                                g.drawImageScale(ringTex, e.tx - rw / 2, e.ty - 10 - rh / 2, rw, rh, 0);
                            }
                        }
                        if (hkImg != null)
                        {
                            int baseSz = (rSlot == 9) ? 295 : (isGodGold10 ? 410 : 340);
                            double sc = (prog < 0.12) ? (0.35 + (prog / 0.12) * 0.72) : ((prog > 0.86) ? (1.07 + ((prog - 0.86) / 0.14) * 0.45) : (1.05 + 0.02 * System.Math.Sin(prog * 14.0)));
                            int sz = (int)(baseSz * sc);
                            g.drawImageScale(hkImg, e.tx - sz / 2, e.ty - 52 - sz / 2, sz, sz, 0);
                        }
                        if (fxImg != null)
                        {
                            int shCnt = (rSlot == 9) ? 11 : (isGodGold10 ? 15 : 12);
                            double shatter = (prog > 0.86) ? ((prog - 0.86) / 0.14) : 0.0;
                            for (int k = 0; k < shCnt; k++)
                            {
                                double ang = k * (6.283 / shCnt) + 0.35;
                                double radX = (75 + (k % 3) * 58) * (1.0 + shatter * 1.15);
                                double radY = (32 + (k % 4) * 28) * (1.0 + shatter * 0.9);
                                int vib = (prog > 0.82) ? (int)(System.Math.Sin(dt * 0.09 + k) * 4.0) : 0;
                                int sx = e.tx + (int)(System.Math.Cos(ang) * radX) + vib;
                                int sy = e.ty - 62 + (int)(System.Math.Sin(ang) * radY) - (int)(shatter * 26.0);
                                int ssz = (int)(((k % 2 == 0) ? 54 : 38) * (1.0 - shatter * 0.65));
                                if (ssz > 8) g.drawImageScale(fxImg, sx - ssz / 2, sy - ssz / 2, ssz, ssz, 0);
                            }
                        }
                    }
                    else if (e.tkId == 2104)
                    {
                        // #2104 LOI LONG PHA THIEN: MUA THIEN LOI XE TROI + RONG SAM SET LAO THANG VAO MUC TIEU
                        if (f == 1 || f == 3 || f == 5)
                        {
                            g.setColor(tierCol, 0.22f);
                            g.fillRect(GameScr.cmx, GameScr.cmy, GameCanvas.w, GameCanvas.h);
                        }
                        if (fxImg != null)
                        {
                            int bCnt = (rSlot == 9) ? 7 : (isGodGold10 ? 11 : 8);
                            int beamH = System.Math.Max(140, e.ty - topY + 26);
                            for (int k = 0; k < bCnt; k++)
                            {
                                double bp = prog * 1.65 - (k * 0.07);
                                if (bp < 0.0 || bp > 0.65) continue;
                                int ox = (k == 0) ? 0 : (((k % 2 == 1 ? 1 : -1) * (38 + ((k + 1) / 2) * 38)));
                                int bw = (k == 0) ? (isGodGold10 ? 135 : 96) : (isGodGold10 ? 86 : 64);
                                int drawH = (int)(beamH * System.Math.Min(1.0, bp / 0.16));
                                g.drawImageScale(fxImg, e.tx + ox - bw / 2, topY, bw, drawH, 0);
                            }
                        }
                        if (ringTex != null)
                        {
                            int maxW = (rSlot == 9) ? 390 : (isGodGold10 ? 580 : 450);
                            int rw = (int)(65 + prog * maxW);
                            g.drawImageScale(ringTex, e.tx - rw / 2, e.ty - 10 - (int)(rw * 0.18), rw, (int)(rw * 0.36), 0);
                        }
                        if (hkImg != null)
                        {
                            int baseSz = (rSlot == 9) ? 285 : (isGodGold10 ? 405 : 330);
                            double dive = System.Math.Min(1.0, prog / 0.28);
                            int yOff = (int)((1.0 - dive) * 140.0);
                            double sc = (prog > 0.78) ? System.Math.Max(0.2, 1.0 - (prog - 0.78) / 0.22) : (0.75 + 0.35 * dive);
                            int sz = (int)(baseSz * sc);
                            g.drawImageScale(hkImg, e.tx - sz / 2, e.ty - 58 - yOff - sz / 2, sz, sz, 0);
                        }
                    }
                    else if (e.tkId == 2105)
                    {
                        // #2105 VAN THUONG TRAM DIET: MUA 16 -> 24 NGON THUONG CAM THANG VAO MUC TIEU
                        if (ringTex != null)
                        {
                            int maxW = (rSlot == 9) ? 420 : (isGodGold10 ? 600 : 470);
                            for (int ri = 0; ri < 2; ri++)
                            {
                                double rp = System.Math.Min(1.0, System.Math.Max(0.0, prog - ri * 0.14));
                                int rw = (int)(70 + rp * maxW);
                                g.drawImageScale(ringTex, e.tx - rw / 2, e.ty - 10 - (int)(rw * 0.18), rw, (int)(rw * 0.36), 0);
                            }
                        }
                        if (hkImg != null && prog >= 0.18)
                        {
                            double hp = (prog - 0.18) / 0.82;
                            int baseSz = (rSlot == 9) ? 280 : (isGodGold10 ? 395 : 325);
                            double sc = (hp < 0.22) ? (0.45 + (hp / 0.22) * 0.65) : ((hp > 0.75) ? System.Math.Max(0.2, 1.10 - (hp - 0.75) * 3.6) : 1.10);
                            int sz = (int)(baseSz * sc);
                            g.drawImageScale(hkImg, e.tx - sz / 2, e.ty - 46 - sz / 2, sz, sz, 0);
                        }
                        if (fxImg != null)
                        {
                            int spCnt = (rSlot == 9) ? 16 : (isGodGold10 ? 24 : 18);
                            int spread = (rSlot == 9) ? 210 : 260;
                            for (int k = 0; k < spCnt; k++)
                            {
                                double sp = prog * 1.95 - (k * 0.042);
                                if (sp < 0.0 || sp > 0.75) continue;
                                double fly = System.Math.Min(1.0, sp / 0.36);
                                int txK = e.tx + (((k * 73) % (spread * 2)) - spread);
                                int tyK = e.ty - 6 + ((k % 3) * 8 - 8);
                                int sx = txK + (int)((1.0 - fly) * 210.0);
                                int sy = tyK - (int)((1.0 - fly) * 210.0);
                                int ssz = (k % 3 == 0) ? 118 : 88;
                                g.drawImageScale(fxImg, sx - ssz / 2, sy - ssz / 2, ssz, ssz, 0);
                            }
                        }
                    }
                    else if (e.tkId == 2106)
                    {
                        // #2106 HUYET HAI TU LA: BIEN HUYET VUC + 8 -> 12 NHAT CHEM TU LA + HUT HON VE CASTER
                        float veilMax = (rSlot == 9) ? 0.22f : 0.28f;
                        float veilEnv = (prog < 0.15) ? (float)(prog / 0.15) : (float)(1.0 - prog);
                        g.setColor(tierCol, System.Math.Max(0.02f, veilMax * veilEnv));
                        g.fillRect(GameScr.cmx, GameScr.cmy, GameCanvas.w, GameCanvas.h);

                        if (ringTex != null)
                        {
                            int maxW = (rSlot == 9) ? 410 : (isGodGold10 ? 590 : 460);
                            int rw = (int)(65 + prog * maxW);
                            g.drawImageScale(ringTex, e.tx - rw / 2, e.ty - 10 - (int)(rw * 0.18), rw, (int)(rw * 0.36), 0);
                        }
                        if (hkImg != null)
                        {
                            int baseSz = (rSlot == 9) ? 290 : (isGodGold10 ? 410 : 335);
                            double sc = (prog < 0.20) ? (0.40 + (prog / 0.20) * 0.75) : ((prog > 0.78) ? System.Math.Max(0.2, 1.15 - (prog - 0.78) * 4.2) : (1.12 + 0.06 * System.Math.Sin(prog * 24.0)));
                            int sz = (int)(baseSz * sc);
                            g.drawImageScale(hkImg, e.tx - sz / 2, e.ty - 42 - sz / 2, sz, sz, 0);
                        }
                        if (fxImg != null)
                        {
                            int slCnt = (rSlot == 9) ? 8 : (isGodGold10 ? 12 : 9);
                            for (int k = 0; k < slCnt; k++)
                            {
                                double sp = prog * 1.8 - k * 0.08;
                                if (sp < 0.0 || sp > 0.55) continue;
                                double ang = k * (6.283 / slCnt) + prog * 3.0;
                                double dist = (45 + (k % 3) * 44) * (0.6 + sp * 1.1);
                                int sx = e.tx + (int)(System.Math.Cos(ang) * dist);
                                int sy = e.ty - 38 + (int)(System.Math.Sin(ang) * (dist * 0.48));
                                int ssz = (int)((isGodGold10 ? 148 : 112) * (0.7 + sp * 0.7));
                                g.drawImageScale(fxImg, sx - ssz / 2, sy - ssz / 2, ssz, ssz, 0);
                            }
                        }
                        if (spImg != null && prog < 0.90)
                        {
                            for (int k = 0; k < 14; k++)
                            {
                                double hp = System.Math.Min(1.0, prog * 1.2);
                                int ox = e.tx + (int)((csx - e.tx) * hp) + (int)(System.Math.Cos(k * 1.1 + prog * 7.0) * 28.0 * (1.0 - hp));
                                int oy = (e.ty - 26) + (int)(((csy - 26) - (e.ty - 26)) * hp) + (int)(System.Math.Sin(k * 1.1 + prog * 7.0) * 22.0 * (1.0 - hp));
                                g.drawImageScale(spImg, ox - 9, oy - 9, 18, 18, 0);
                            }
                        }
                    }
                    else
                    {
                        // #2107 DE VUONG PHAN QUYET: COT SANG + THAN KIEM KHONG LO GIANG THANG VAO MUC TIEU
                        if (f >= 1 && f <= 4)
                        {
                            float bA = (rSlot == 9) ? 0.18f : (isGodGold10 ? 0.30f : 0.22f);
                            g.setColor(tierCol, System.Math.Max(0.02f, bA * (1.0f - (float)prog)));
                            g.fillRect(GameScr.cmx, GameScr.cmy, GameCanvas.w, GameCanvas.h);
                        }
                        if (pilImg != null && prog <= 0.80)
                        {
                            int beamH = System.Math.Max(130, e.ty - topY + 20);
                            int pw = (rSlot == 9) ? 86 : (isGodGold10 ? 156 : 114);
                            g.drawImageScale(pilImg, e.tx - pw / 2, topY, pw, beamH, 0);
                        }
                        if (ringTex != null)
                        {
                            int ringCount = isGodGold10 ? 3 : 2;
                            int maxW = (rSlot == 9) ? 400 : (isGodGold10 ? 620 : 470);
                            for (int ri = 0; ri < ringCount; ri++)
                            {
                                double rp = prog - ri * 0.11;
                                if (rp <= 0.0) continue;
                                if (rp > 1.0) rp = 1.0;
                                double ease = 1.0 - (1.0 - rp) * (1.0 - rp);
                                int rw = (int)(65 + ease * maxW);
                                g.drawImageScale(ringTex, e.tx - rw / 2, e.ty - 10 - ri * 12 - (int)(rw * 0.18), rw, (int)(rw * 0.36), 0);
                            }
                        }
                        if (hkImg != null && prog >= 0.14)
                        {
                            double hp = (prog - 0.14) / 0.86;
                            int baseSz = (rSlot == 9) ? 290 : (isGodGold10 ? 415 : 335);
                            double sc = (hp < 0.20) ? (0.45 + (hp / 0.20) * 0.68) : ((hp > 0.78) ? System.Math.Max(0.2, 1.13 - (hp - 0.78) * 4.0) : 1.13);
                            int sz = (int)(baseSz * sc);
                            g.drawImageScale(hkImg, e.tx - sz / 2, e.ty - 70 - sz / 2, sz, sz, 0);
                        }
                        if (fxImg != null)
                        {
                            int swCnt = (rSlot == 9) ? 5 : (isGodGold10 ? 7 : 5);
                            for (int k = 0; k < swCnt; k++)
                            {
                                double delay = (k == 0) ? 0.0 : (0.10 + ((k + 1) / 2) * 0.06);
                                double sp = prog - delay;
                                if (sp < 0.0 || prog > 0.88) continue;
                                double drop = System.Math.Min(1.0, sp / 0.18);
                                double ease = drop * drop;
                                int ox = (k == 0) ? 0 : ((k % 2 == 1 ? 1 : -1) * (((k + 1) / 2) * 54));
                                int swH = (k == 0) ? (isGodGold10 ? 275 : 225) : (isGodGold10 ? 175 : 135);
                                int swW = (int)(swH * 200.0 / 360.0);
                                int targetBotY = e.ty + 4;
                                int curBotY = topY + (int)((targetBotY - topY) * ease);
                                g.drawImageScale(fxImg, e.tx + ox - swW / 2, curBotY - swH, swW, swH, 0);
                            }
                        }
                    }

                    // Giai doan 3 HK10: Vu no 16 tia sang vang kim ket lieu!
                    if (rSlot == 10 && prog >= 0.70 && spImg != null)
                    {
                        double fp = (prog - 0.70) / 0.30;
                        for (int k = 0; k < 16; k++)
                        {
                            double a = k * (6.283 / 16.0) + fp * 1.4;
                            double rad = 25.0 + fp * 190.0;
                            int ox = e.tx + (int)(System.Math.Cos(a) * rad);
                            int oy = e.ty - 32 + (int)(System.Math.Sin(a) * rad * 0.52);
                            int ssz = (int)(26 * (1.0 - fp * 0.65));
                            if (ssz > 5) g.drawImageScale(spImg, ox - ssz / 2, oy - ssz / 2, ssz, ssz, 0);
                        }
                    }
                }
                // ===== END V19 4-STYLE DIRECTIONAL & TARGETED CINEMA VFX =====
"""

def patch_client():
    for ns in ("Game1", "Game2", "Game3"):
        # 1. Patch ZeusHonHoanScr.cs: send focused target (mobFocus / charFocus) on sub == 3
        hh_p = f"Assets/Scripts/{ns}/ZeusHonHoanScr.cs"
        if os.path.exists(hh_p):
            t = open(hh_p, "r", encoding="utf-8").read()
            old_send = """                if (sub == 2 || sub == 3 || sub == 4)
                {
                    m.writer().writeByte(val);
                }"""
            new_send = """                if (sub == 2 || sub == 3 || sub == 4)
                {
                    m.writer().writeByte(val);
                }
                if (sub == 3)
                {
                    Char meF = Char.myCharz();
                    sbyte tType = 0;
                    int tId = -1;
                    if (meF != null && meF.mobFocus != null && meF.mobFocus.hp > 0 && meF.mobFocus.status != 0 && meF.mobFocus.status != 1)
                    {
                        tType = 1;
                        tId = meF.mobFocus.mobId;
                    }
                    else if (meF != null && meF.charFocus != null && meF.charFocus.cHP > 0)
                    {
                        tType = 2;
                        tId = meF.charFocus.charID;
                    }
                    m.writer().writeByte(tType);
                    m.writer().writeInt(tId);
                }"""
            if "meF.mobFocus" not in t:
                assert old_send in t, f"sendAction anchor not found in {hh_p}"
                t = t.replace(old_send, new_send, 1)
                open(hh_p, "w", encoding="utf-8").write(t)
                print("[OK]", hh_p)

        # 2. Patch ZeusThanKhiVfx.cs: add sx/sy caster pos + 4-style choreography
        vfx_p = f"Assets/Scripts/{ns}/ZeusThanKhiVfx.cs"
        if os.path.exists(vfx_p):
            t = open(vfx_p, "r", encoding="utf-8").read()
            if "public int sx, sy;" not in t:
                t = t.replace("            public int tx, ty;", "            public int tx, ty;\n            public int sx, sy;", 1)

            old_spawn = """            SpawnSkillTitle(ownerId, tkId, rSlot, tx, ty);
            ZeusHonHoanVfx.TriggerRingExpandIfIdle(ownerId, rSlot, rTier, tx, ty);
            effects.Add(new ActiveVfx { ownerId = ownerId, tkId = tkId, tx = tx, ty = ty, ringSlot = rSlot, ringTier = rTier, startMs = now + 380L, durationMs = dur });"""
            new_spawn = """            int csx = tx, csy = ty;
            Char meCk = Char.myCharz();
            Char caster = (meCk != null && meCk.charID == ownerId) ? meCk : GameScr.findCharInMap(ownerId);
            if (caster != null) { csx = caster.cx; csy = caster.cy; }
            SpawnSkillTitle(ownerId, tkId, rSlot, csx, csy);
            ZeusHonHoanVfx.TriggerRingExpandIfIdle(ownerId, rSlot, rTier, csx, csy);
            effects.Add(new ActiveVfx { ownerId = ownerId, tkId = tkId, tx = tx, ty = ty, sx = csx, sy = csy, ringSlot = rSlot, ringTier = rTier, startMs = now + 380L, durationMs = dur });"""
            if "int csx = tx, csy = ty;" not in t:
                assert old_spawn in t, f"SpawnSkillVfx anchor not found in {vfx_p}"
                t = t.replace(old_spawn, new_spawn, 1)

            # Replace V17 VFX block with V19 4-style block
            s_mark = "                // ===== V17 SIGNATURE CINEMA VFX"
            e_mark = "                // ===== END V17 SIGNATURE CINEMA VFX ====="
            if s_mark in t and e_mark in t:
                i1 = t.index(s_mark)
                i2 = t.index(e_mark) + len(e_mark)
                t = t[:i1] + V19_VFX_BLOCK.rstrip("\n") + t[i2:]
            elif "V19 4-STYLE DIRECTIONAL" not in t:
                raise RuntimeError(f"V17 VFX markers not found in {vfx_p}")

            # Ensure camera translate fix is present
            old_top = "PaintWorldEffects(g, mSystem.currentTimeMillis());"
            if "g.translate(-GameScr.cmx, -GameScr.cmy)" not in t and old_top in t:
                t = t.replace(old_top, "g.translate(-GameScr.cmx, -GameScr.cmy);\n            try { PaintWorldEffects(g, mSystem.currentTimeMillis()); }\n            finally { g.translate(GameScr.cmx, GameScr.cmy); }", 1)

            open(vfx_p, "w", encoding="utf-8").write(t)
            print("[OK]", vfx_p)

if __name__ == "__main__":
    patch_client()

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game3
{

// AAA 2D Hand-Painted Oriental Fantasy RPG UI Theme for NroNats Battle Pet & Arena
public static class ZeusPetUiTheme
{
    private static Texture2D _panelBgTex;
    private static Texture2D _stageBgTex;
    private static bool _loadedArt;
    private static readonly Dictionary<long, Texture2D> _gradCache = new Dictionary<long, Texture2D>();

    public const int BTN_WOOD = 0;
    public const int BTN_GOLD = 1;
    public const int BTN_CRIMSON = 2;
    public const int BTN_EMERALD = 3;
    public const int BTN_AMETHYST = 4;
    public const int BTN_DISABLED = 5;

    private static void EnsureArt()
    {
        if (_loadedArt) return;
        _loadedArt = true;
        try { _panelBgTex = Resources.Load<Texture2D>("ZeusBattlePets/ui/pet_panel_bg"); } catch { }
        try { _stageBgTex = Resources.Load<Texture2D>("ZeusBattlePets/ui/pet_stage_bg"); } catch { }
    }

    private static Color HexColor(int hex, float alpha = 1f)
    {
        float r = ((hex >> 16) & 0xFF) / 255f;
        float gr = ((hex >> 8) & 0xFF) / 255f;
        float b = (hex & 0xFF) / 255f;
        return new Color(r, gr, b, alpha);
    }

    private static Texture2D GetVertGrad(int topHex, int botHex, float alpha = 1f)
    {
        int aKey = (int)(alpha * 255f) & 0xFF;
        long key = (((long)(topHex & 0xFFFFFF)) << 32) | (((long)(botHex & 0xFFFFFF)) << 8) | (long)aKey;
        Texture2D tex;
        if (_gradCache.TryGetValue(key, out tex) && tex != null) return tex;

        const int h = 24;
        tex = new Texture2D(1, h, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;
        Color cTop = HexColor(topHex, alpha);
        Color cBot = HexColor(botHex, alpha);
        for (int y = 0; y < h; y++)
        {
            // Unity Texture2D y=0 is bottom, y=h-1 is top
            float t = (float)y / (float)(h - 1);
            tex.SetPixel(0, y, Color.Lerp(cBot, cTop, t));
        }
        tex.Apply();
        _gradCache[key] = tex;
        return tex;
    }

    private static bool CanGuiDraw()
    {
        return UnityEngine.Event.current != null && UnityEngine.Event.current.type == UnityEngine.EventType.Repaint;
    }

    private static void DrawTexRect(int x, int y, int w, int h, Texture2D tex, Color tint)
    {
        if (tex == null || w <= 0 || h <= 0 || !CanGuiDraw()) return;
        int z = mGraphics.zoomLevel;
        if (z < 1) z = 1;
        Color prev = GUI.color;
        GUI.color = tint;
        GUI.DrawTexture(new Rect(x * z, y * z, w * z, h * z), tex, ScaleMode.StretchToFill);
        GUI.color = prev;
    }

    public static void DrawWindowFrame(mGraphics g, int px, int py, int pw, int ph)
    {
        EnsureArt();
        // Soft deep drop shadow behind window
        g.setColor(0, 0.55f);
        g.fillRect(px + 4, py + 5, pw, ph);

        if (_panelBgTex != null && CanGuiDraw())
        {
            // Extend 10px outward so ornate wood/dragon border frames the inner content cleanly
            DrawTexRect(px - 10, py - 8, pw + 20, ph + 16, _panelBgTex, Color.white);
            // Subtle warm header strip inside top of panel
            DrawTexRect(px + 2, py + 1, pw - 4, 26, GetVertGrad(0x3D2315, 0x22130B, 0.90f), Color.white);
            g.setColor(0xD4A84B);
            g.fillRect(px + 6, py + 27, pw - 12, 1);
        }
        else
        {
            // High-craft fallback if texture missing
            DrawTexRect(px, py, pw, ph, GetVertGrad(0x2B1A12, 0x160D09, 0.98f), Color.white);
            g.setColor(0x5A3921);
            g.drawRect(px - 2, py - 2, pw + 4, ph + 4);
            g.setColor(0xD4A84B);
            g.drawRect(px, py, pw, ph);
            DrawTexRect(px + 1, py + 1, pw - 2, 27, GetVertGrad(0x462818, 0x24140C, 0.96f), Color.white);
            g.setColor(0xD4A84B);
            g.fillRect(px + 1, py + 28, pw - 2, 1);
        }
    }

    public static void DrawStageBg(mGraphics g, int x, int y, int w, int h)
    {
        EnsureArt();
        // Outer shadow
        g.setColor(0, 0.45f);
        g.fillRect(x + 2, y + 2, w, h);

        if (_stageBgTex != null && CanGuiDraw())
        {
            DrawTexRect(x, y, w, h, _stageBgTex, Color.white);
        }
        else
        {
            DrawTexRect(x, y, w, h, GetVertGrad(0x322238, 0x18101A, 1f), Color.white);
        }

        // Top subtle dark vignette ribbon for Lv / Tier / Stars readability
        DrawTexRect(x + 1, y + 1, w - 2, 30, GetVertGrad(0x160D09, 0x160D09, 0.68f), Color.white);

        // Beveled antique-gold double border
        g.setColor(0x1A0F0A);
        g.drawRect(x - 1, y - 1, w + 2, h + 2);
        g.setColor(0xC99A42);
        g.drawRect(x, y, w, h);
        // Corner gold accents
        g.setColor(0xFFE082);
        g.fillRect(x, y, 4, 1);
        g.fillRect(x, y, 1, 4);
        g.fillRect(x + w - 4, y, 4, 1);
        g.fillRect(x + w - 1, y, 1, 4);
        g.fillRect(x, y + h - 1, 4, 1);
        g.fillRect(x + w - 4, y + h - 1, 4, 1);
    }

    public static void DrawCard(mGraphics g, int x, int y, int w, int h, bool highlight = false)
    {
        g.setColor(0, 0.36f);
        g.fillRect(x + 1, y + 2, w, h);

        int topC = highlight ? 0x3A2718 : 0x261711;
        int botC = highlight ? 0x23160D : 0x170E0A;
        DrawTexRect(x, y, w, h, GetVertGrad(topC, botC, 0.94f), Color.white);

        // Subtle inner top bevel sheen
        g.setColor(highlight ? 0xD9A441 : 0x5E3E26);
        g.fillRect(x + 2, y + 1, w - 4, 1);

        // Carved bronze/gold border
        g.setColor(0x140B07);
        g.drawRect(x - 1, y - 1, w + 2, h + 2);
        g.setColor(highlight ? 0xE8BC5A : 0x7A5533);
        g.drawRect(x, y, w, h);
    }

    public static void DrawCardHeader(mGraphics g, int x, int y, int w, int h)
    {
        DrawTexRect(x + 1, y + 1, w - 2, h, GetVertGrad(0x4A2B1A, 0x2A170E, 0.96f), Color.white);
        g.setColor(0xB88A3B);
        g.fillRect(x + 1, y + h, w - 2, 1);
    }

    public static void DrawRpgBtn(mGraphics g, int x, int y, int w, int h, int style, string label, bool boldYellow)
    {
        int topC, botC, rimC, sheenC;
        switch (style)
        {
            case BTN_GOLD:
                topC = 0xC98A2B; botC = 0x7A4712; rimC = 0xFFE082; sheenC = 0xFFF3C4;
                break;
            case BTN_CRIMSON:
                topC = 0xB82E26; botC = 0x691311; rimC = 0xF5A64B; sheenC = 0xFF9E8A;
                break;
            case BTN_EMERALD:
                topC = 0x279A54; botC = 0x13592E; rimC = 0x7CE6A2; sheenC = 0xB9F6CA;
                break;
            case BTN_AMETHYST:
                topC = 0x7D3CB5; botC = 0x421B6B; rimC = 0xD7A1FF; sheenC = 0xEBD2FF;
                break;
            case BTN_DISABLED:
                topC = 0x3A332E; botC = 0x241F1C; rimC = 0x5E534A; sheenC = 0x75685E;
                break;
            default: // BTN_WOOD
                topC = 0x472D1F; botC = 0x291810; rimC = 0x9C7244; sheenC = 0xB88D5E;
                break;
        }

        // Drop shadow
        g.setColor(0, 0.45f);
        g.fillRect(x + 1, y + 2, w, h);

        // Rich vertical 3D gradient body
        DrawTexRect(x, y, w, h, GetVertGrad(topC, botC, 1f), Color.white);

        // Top specular gloss highlight (gives AAA tactile 3D feel)
        g.setColor(sheenC);
        g.fillRect(x + 2, y + 1, w - 4, 1);

        // Bottom 3D bevel darken
        g.setColor(0, 0.35f);
        g.fillRect(x + 1, y + h - 2, w - 2, 2);

        // Crisp double border
        g.setColor(0x140B07);
        g.drawRect(x - 1, y - 1, w + 2, h + 2);
        g.setColor(rimC);
        g.drawRect(x, y, w, h);

        // Crisp centered text (no ghost bleed!)
        int ty = y + (h - 11) / 2;
        mFont fnt = (style == BTN_DISABLED) ? mFont.tahoma_7_grey
                  : (boldYellow ? mFont.tahoma_7b_yellow : mFont.tahoma_7_white);
        fnt.drawString(g, label, x + w / 2, ty, mFont.CENTER);
    }

    public static int MapHexToStyle(int bgHex)
    {
        if (bgHex == 0x5C1B1B || bgHex == 0x6B1D1D || bgHex == 0x3A1818 || bgHex == 0x7A1C1C) return BTN_CRIMSON;
        if (bgHex == 0x1A4D36 || bgHex == 0x1E6B45 || bgHex == 0x1D5C3B || bgHex == 0x28C76F) return BTN_EMERALD;
        if (bgHex == 0x4A2373 || bgHex == 0x3D1C66 || bgHex == 0x5E2B91 || bgHex == 0x1C1429) return BTN_AMETHYST;
        if (bgHex == 0x263B63 || bgHex == 0x1D4E6B || bgHex == 0x2D4B7A || bgHex == 0x523B14) return BTN_GOLD;
        if (bgHex == 0x1E2638 || bgHex == 0x1B2233 || bgHex == 0x20283A) return BTN_DISABLED;
        return BTN_WOOD;
    }

    public static void DrawExpBar(mGraphics g, int x, int y, int w, int h, double ratio, string label)
    {
        if (ratio < 0.0) ratio = 0.0;
        if (ratio > 1.0) ratio = 1.0;

        // Recessed trough
        DrawTexRect(x, y, w, h, GetVertGrad(0x110A07, 0x1E120C, 1f), Color.white);
        int fillW = (int)((w - 2) * ratio);
        if (fillW > 0)
        {
            DrawTexRect(x + 1, y + 1, fillW, h - 2, GetVertGrad(0x45E88D, 0x178246, 1f), Color.white);
            g.setColor(0xA6F7C8);
            g.fillRect(x + 1, y + 1, fillW, 1);
        }
        g.setColor(0xB88A3B);
        g.drawRect(x, y, w, h);
        mFont.tahoma_7_white.drawString(g, label, x + w / 2, y + (h - 10) / 2, mFont.CENTER);
    }

    public static void DrawRankRow(mGraphics g, int x, int y, int w, int h, int rankIdx)
    {
        int topC, botC, rimC;
        if (rankIdx == 0) { topC = 0x573B16; botC = 0x33200B; rimC = 0xF5C542; }
        else if (rankIdx == 1) { topC = 0x3F3D42; botC = 0x252429; rimC = 0xC8CDD6; }
        else if (rankIdx == 2) { topC = 0x4A2B1A; botC = 0x2B170D; rimC = 0xD98A4E; }
        else if (rankIdx % 2 == 0) { topC = 0x2B1B14; botC = 0x21140E; rimC = 0x543824; }
        else { topC = 0x21140E; botC = 0x190F0B; rimC = 0x452D1D; }

        DrawTexRect(x, y, w, h, GetVertGrad(topC, botC, 0.94f), Color.white);
        g.setColor(rimC);
        g.drawRect(x, y, w, h);
    }
}
}

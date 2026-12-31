using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game1
{

// Studio-grade 2D Hand-Painted Oriental Fantasy RPG UI Theme for NroNats Battle Pet & Arena
public static class ZeusPetUiTheme
{
    private static Texture2D _panelBgTex;
    private static Texture2D _stageBgTex;
    private static Texture2D _cardWoodTex;
    private static Texture2D _btnGoldTex;
    private static Texture2D _btnCrimsonTex;
    private static Texture2D _btnEmeraldTex;
    private static Texture2D _btnWoodTex;
    private static Texture2D _btnAmethystTex;
    private static Texture2D _btnDisabledTex;
    private static int _loadAttempts = 0;
    private static float _nextLoadTime = 0f;
    private static readonly Dictionary<long, Texture2D> _gradCache = new Dictionary<long, Texture2D>();

    public const int BTN_WOOD = 0;
    public const int BTN_GOLD = 1;
    public const int BTN_CRIMSON = 2;
    public const int BTN_EMERALD = 3;
    public const int BTN_AMETHYST = 4;
    public const int BTN_DISABLED = 5;

    private static Texture2D LoadTex(string name)
    {
        try
        {
            Texture2D t = Resources.Load<Texture2D>("ZeusPetUi/" + name);
            if (t != null) return t;
            t = Resources.Load<Texture2D>("ZeusBattlePets/ui/" + name);
            if (t != null) return t;
        }
        catch { }
        return null;
    }

    private static void EnsureArt()
    {
        bool allOk = (_panelBgTex != null && _stageBgTex != null && _cardWoodTex != null &&
                      _btnGoldTex != null && _btnCrimsonTex != null && _btnEmeraldTex != null &&
                      _btnWoodTex != null && _btnAmethystTex != null && _btnDisabledTex != null);
        if (allOk) return;
        float now = Time.realtimeSinceStartup;
        if (_loadAttempts >= 8 && now < _nextLoadTime) return;
        _loadAttempts++;
        _nextLoadTime = now + 2.5f;

        if (_panelBgTex == null) _panelBgTex = LoadTex("pet_panel_bg");
        if (_stageBgTex == null) _stageBgTex = LoadTex("pet_stage_bg");
        if (_cardWoodTex == null) _cardWoodTex = LoadTex("ui_card_wood");
        if (_btnGoldTex == null) _btnGoldTex = LoadTex("ui_btn_gold");
        if (_btnCrimsonTex == null) _btnCrimsonTex = LoadTex("ui_btn_crimson");
        if (_btnEmeraldTex == null) _btnEmeraldTex = LoadTex("ui_btn_emerald");
        if (_btnWoodTex == null) _btnWoodTex = LoadTex("ui_btn_wood");
        if (_btnAmethystTex == null) _btnAmethystTex = LoadTex("ui_btn_amethyst");
        if (_btnDisabledTex == null) _btnDisabledTex = LoadTex("ui_btn_disabled");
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
        g.setColor(0, 0.58f);
        g.fillRect(px + 4, py + 5, pw, ph);

        if (_panelBgTex != null && CanGuiDraw())
        {
            DrawTexRect(px - 10, py - 8, pw + 20, ph + 16, _panelBgTex, Color.white);
            DrawTexRect(px + 2, py + 1, pw - 4, 26, GetVertGrad(0x3D2315, 0x1E110A, 0.88f), Color.white);
            g.setColor(0xD4A84B);
            g.fillRect(px + 6, py + 27, pw - 12, 1);
        }
        else
        {
            DrawTexRect(px, py, pw, ph, GetVertGrad(0x332015, 0x180E09, 0.98f), Color.white);
            g.setColor(0x6E4929);
            g.drawRect(px - 2, py - 2, pw + 4, ph + 4);
            g.setColor(0xD4A84B);
            g.drawRect(px, py, pw, ph);
            DrawTexRect(px + 1, py + 1, pw - 2, 27, GetVertGrad(0x4D2D1B, 0x26150C, 0.96f), Color.white);
            g.setColor(0xD4A84B);
            g.fillRect(px + 1, py + 28, pw - 2, 1);
        }
    }

    public static void DrawStageBg(mGraphics g, int x, int y, int w, int h)
    {
        EnsureArt();
        g.setColor(0, 0.45f);
        g.fillRect(x + 2, y + 2, w, h);

        if (_stageBgTex != null && CanGuiDraw())
        {
            DrawTexRect(x, y, w, h, _stageBgTex, Color.white);
        }
        else
        {
            DrawTexRect(x, y, w, h, GetVertGrad(0x3B2742, 0x1B1220, 1f), Color.white);
        }

        DrawTexRect(x + 1, y + 1, w - 2, 30, GetVertGrad(0x140C08, 0x140C08, 0.65f), Color.white);

        g.setColor(0x140B07);
        g.drawRect(x - 1, y - 1, w + 2, h + 2);
        g.setColor(0xC99A42);
        g.drawRect(x, y, w, h);
    }

    public static void DrawCard(mGraphics g, int x, int y, int w, int h, bool highlight = false)
    {
        EnsureArt();
        g.setColor(0, 0.38f);
        g.fillRect(x + 1, y + 2, w, h);

        if (_cardWoodTex != null && CanGuiDraw())
        {
            Color tint = highlight ? new Color(1.18f, 1.08f, 0.92f, 0.98f) : new Color(0.95f, 0.92f, 0.90f, 0.96f);
            DrawTexRect(x, y, w, h, _cardWoodTex, tint);
        }
        else
        {
            int topC = highlight ? 0x3D2819 : 0x291812;
            int botC = highlight ? 0x24160D : 0x170E0A;
            DrawTexRect(x, y, w, h, GetVertGrad(topC, botC, 0.95f), Color.white);
            g.setColor(highlight ? 0xE8BC5A : 0x8A6039);
            g.drawRect(x, y, w, h);
        }
    }

    public static void DrawCardHeader(mGraphics g, int x, int y, int w, int h)
    {
        DrawTexRect(x + 2, y + 2, w - 4, h, GetVertGrad(0x4F2E1C, 0x2A170E, 0.92f), Color.white);
        g.setColor(0xC99A42);
        g.fillRect(x + 2, y + h + 1, w - 4, 1);
    }

    public static void DrawRpgBtn(mGraphics g, int x, int y, int w, int h, int style, string label, bool boldYellow)
    {
        EnsureArt();
        g.setColor(0, 0.45f);
        g.fillRect(x + 1, y + 2, w, h);

        Texture2D tex = null;
        int topC, botC, rimC;
        switch (style)
        {
            case BTN_GOLD:
                tex = _btnGoldTex;
                topC = 0xC98A2B; botC = 0x7A4712; rimC = 0xFFE082;
                break;
            case BTN_CRIMSON:
                tex = _btnCrimsonTex;
                topC = 0xB82E26; botC = 0x691311; rimC = 0xF5A64B;
                break;
            case BTN_EMERALD:
                tex = _btnEmeraldTex;
                topC = 0x279A54; botC = 0x13592E; rimC = 0x7CE6A2;
                break;
            case BTN_AMETHYST:
                tex = _btnAmethystTex;
                topC = 0x7D3CB5; botC = 0x421B6B; rimC = 0xD7A1FF;
                break;
            case BTN_DISABLED:
                tex = _btnDisabledTex;
                topC = 0x3A332E; botC = 0x241F1C; rimC = 0x665B52;
                break;
            default:
                tex = _btnWoodTex;
                topC = 0x472D1F; botC = 0x291810; rimC = 0x9C7244;
                break;
        }

        if (tex != null && CanGuiDraw())
        {
            DrawTexRect(x, y, w, h, tex, Color.white);
        }
        else
        {
            DrawTexRect(x, y, w, h, GetVertGrad(topC, botC, 1f), Color.white);
            g.setColor(0x140B07);
            g.drawRect(x - 1, y - 1, w + 2, h + 2);
            g.setColor(rimC);
            g.drawRect(x, y, w, h);
        }

        int cx = x + w / 2;
        int ty = y + (h - 11) / 2;
        mFont fnt = (style == BTN_DISABLED) ? mFont.tahoma_7_grey
                  : (boldYellow ? mFont.tahoma_7b_yellow : mFont.tahoma_7b_white);
        // Dark crisp drop shadow so text always reads sharply on painted gold/crimson/jade sprites
        if (style != BTN_DISABLED)
        {
            mFont.tahoma_7_grey.drawString(g, label, cx + 1, ty + 1, mFont.CENTER);
        }
        fnt.drawString(g, label, cx, ty, mFont.CENTER);
    }

    public static int MapHexToStyle(int bgHex)
    {
        // Crimson / Attack / Fight / Close
        if (bgHex == 0x5C1B1B || bgHex == 0x6B1D1D || bgHex == 0x3A1818 || bgHex == 0x7A1C1C || bgHex == 0x4E1B1B)
            return BTN_CRIMSON;
        // Emerald / Feed / Claim
        if (bgHex == 0x1A4D3E || bgHex == 0x1A4D36 || bgHex == 0x1E6B45 || bgHex == 0x1D5C3B || bgHex == 0x28C76F)
            return BTN_EMERALD;
        // Amethyst / Max Star / Special
        if (bgHex == 0x5A216E || bgHex == 0x4A2373 || bgHex == 0x3D1C66 || bgHex == 0x5E2B91 || bgHex == 0x1C1429)
            return BTN_AMETHYST;
        // Gold / Active tab / Breakthrough / Equip / Protect active
        if (bgHex == 0x263B63 || bgHex == 0x1D4E6B || bgHex == 0x2D4B7A || bgHex == 0x523B14 || bgHex == 0x6B4B14)
            return BTN_GOLD;
        // Disabled / Locked
        if (bgHex == 0x1A2233 || bgHex == 0x1E2638 || bgHex == 0x1B2233 || bgHex == 0x20283A)
            return BTN_DISABLED;
        // Default warm carved wood (inactive tabs, Rest, Prev/Next)
        return BTN_WOOD;
    }

    public static void DrawExpBar(mGraphics g, int x, int y, int w, int h, double ratio, string label)
    {
        if (ratio < 0.0) ratio = 0.0;
        if (ratio > 1.0) ratio = 1.0;

        DrawTexRect(x, y, w, h, GetVertGrad(0x110A07, 0x24160F, 1f), Color.white);
        int fillW = (int)((w - 2) * ratio);
        if (fillW > 0)
        {
            DrawTexRect(x + 1, y + 1, fillW, h - 2, GetVertGrad(0x45E88D, 0x178246, 1f), Color.white);
            g.setColor(0xA6F7C8);
            g.fillRect(x + 1, y + 1, fillW, 1);
        }
        g.setColor(0x140B07);
        g.drawRect(x - 1, y - 1, w + 2, h + 2);
        g.setColor(0xD4A84B);
        g.drawRect(x, y, w, h);
        int ty = y + (h - 10) / 2;
        mFont.tahoma_7_grey.drawString(g, label, x + w / 2 + 1, ty + 1, mFont.CENTER);
        mFont.tahoma_7_white.drawString(g, label, x + w / 2, ty, mFont.CENTER);
    }

    public static void DrawRankRow(mGraphics g, int x, int y, int w, int h, int rankIdx)
    {
        int topC, botC, rimC;
        if (rankIdx == 0) { topC = 0x5C3E16; botC = 0x33200B; rimC = 0xF5C542; }
        else if (rankIdx == 1) { topC = 0x45434A; botC = 0x252429; rimC = 0xC8CDD6; }
        else if (rankIdx == 2) { topC = 0x4F2E1A; botC = 0x2B170D; rimC = 0xD98A4E; }
        else if (rankIdx % 2 == 0) { topC = 0x2E1D15; botC = 0x21140E; rimC = 0x63412A; }
        else { topC = 0x241610; botC = 0x190F0B; rimC = 0x4D3220; }

        DrawTexRect(x, y, w, h, GetVertGrad(topC, botC, 0.95f), Color.white);
        g.setColor(rimC);
        g.drawRect(x, y, w, h);
    }
}
}

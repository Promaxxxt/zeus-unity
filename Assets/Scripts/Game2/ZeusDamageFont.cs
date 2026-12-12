namespace Game2
{
using System;
using System.Collections.Generic;

public static class ZeusDamageFont
{
    private static readonly Dictionary<string, Image> _cache = new Dictionary<string, Image>();
    private static int _cachedZoom = -1;

    private static Image GetImg(string name)
    {
        if (_cachedZoom != mGraphics.zoomLevel)
        {
            _cache.Clear();
            _cachedZoom = mGraphics.zoomLevel;
        }
        Image img;
        if (_cache.TryGetValue(name, out img))
            return img;
        img = mSystem.loadImage("/zeus_dmg/" + name + ".png");
        _cache[name] = img;
        return img;
    }

    private static string KeyForChar(char c)
    {
        if (c >= '0' && c <= '9') return c.ToString();
        switch (c)
        {
            case '-': return "minus";
            case '+': return "plus";
            case '.': return "dot";
            case ',': return "comma";
            case 'k': case 'K': return "K";
            case 'm': case 'M': return "M";
            case 'b': case 'B': return "B";
            case 't': case 'T': return "T";
            case 'e': case 'E': return "E";
            case 'y': case 'Y': return "y";
            case '\u1EF7': case '\u1EF6': return "y_hoi";
            case 'x': case 'X': case '\u00D7': return "x";
            case '^': return "caret";
            case '%': return "pct";
            default: return null;
        }
    }

    public static bool CanRender(string s)
    {
        if (string.IsNullOrEmpty(s)) return false;
        for (int i = 0; i < s.Length; i++)
        {
            char c = s[i];
            if (c == ' ') continue;
            if (KeyForChar(c) == null) return false;
        }
        return true;
    }

    public static bool Draw(mGraphics g, string text, int cx, int y, bool isCrit, int state)
    {
        if (string.IsNullOrEmpty(text)) return false;
        string clean = text.Trim().Replace("Tr", "M").Replace("tr", "M");
        if (!CanRender(clean)) return false;

        string prefix = isCrit ? "crit_" : "norm_";
        int kern = isCrit ? -4 : -3;

        int totalW = 0;
        int maxH = 0;
        Image[] imgs = new Image[clean.Length];
        for (int i = 0; i < clean.Length; i++)
        {
            char c = clean[i];
            if (c == ' ') { totalW += 6; continue; }
            Image im = GetImg(prefix + KeyForChar(c));
            if (im == null) return false;
            imgs[i] = im;
            totalW += mGraphics.getImageWidth(im) + (i > 0 ? kern : 0);
            int h = mGraphics.getImageHeight(im);
            if (h > maxH) maxH = h;
        }

        if (isCrit)
        {
            Image badge = GetImg("crit_badge");
            if (badge != null)
                g.drawImage(badge, cx - mGraphics.getImageWidth(badge) / 2, y - mGraphics.getImageHeight(badge) + 2, 0);
        }

        int drawX = cx - totalW / 2;
        int drawY = y - maxH / 4;
        for (int i = 0; i < clean.Length; i++)
        {
            Image im = imgs[i];
            if (im == null) { drawX += 6; continue; }
            g.drawImage(im, drawX, drawY, 0);
            drawX += mGraphics.getImageWidth(im) + kern;
        }
        return true;
    }
}
}

using System;
using UnityEngine;

namespace Game1
{
    public static class ZeusLoginBg
    {
        private static Texture2D[] slides;
        private static Texture2D fallbackTex;
        private static bool loaded;

        private const float SLIDE_DURATION = 5.5f;
        private const float FADE_DURATION = 1.2f;

        public static void Cleanup() { }

        private static void EnsureLoaded()
        {
            if (loaded) return;
            loaded = true;
            try
            {
                Texture2D[] arr = Resources.LoadAll<Texture2D>("ZeusLoginSlides");
                if (arr != null && arr.Length > 0)
                {
                    Array.Sort(arr, (a, b) => string.CompareOrdinal(a.name, b.name));
                    slides = arr;
                }
            }
            catch (Exception) { slides = null; }
            if (slides == null || slides.Length == 0)
            {
                fallbackTex = Resources.Load<Texture2D>("zeus_login_bg");
            }
        }

        private static void DrawZoomed(Texture2D tex, float alpha, float zoom)
        {
            if (tex == null || alpha <= 0.01f) return;
            float sw = Screen.width;
            float sh = Screen.height;
            float imgAspect = (float)tex.width / System.Math.Max(1f, (float)tex.height);
            float scrAspect = sw / System.Math.Max(1f, sh);
            float drawW, drawH;
            if (scrAspect > imgAspect)
            {
                drawW = sw * zoom;
                drawH = drawW / imgAspect;
            }
            else
            {
                drawH = sh * zoom;
                drawW = drawH * imgAspect;
            }
            float x = (sw - drawW) * 0.5f;
            float y = (sh - drawH) * 0.5f;
            Color prev = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, alpha);
            GUI.DrawTexture(new Rect(x, y, drawW, drawH), tex, ScaleMode.StretchToFill);
            GUI.color = prev;
        }

        public static bool Paint(mGraphics g)
        {
            EnsureLoaded();
            if (slides != null && slides.Length > 0)
            {
                if (slides.Length == 1)
                {
                    DrawZoomed(slides[0], 1f, 1.03f);
                    return true;
                }
                float t = Time.realtimeSinceStartup;
                int curIdx = ((int)(t / SLIDE_DURATION)) % slides.Length;
                int nextIdx = (curIdx + 1) % slides.Length;
                float localT = t % SLIDE_DURATION;

                // Zoom cham Ken Burns 1.00 -> 1.07 tao cam giac song dong
                float curZoom = 1.00f + 0.07f * (localT / SLIDE_DURATION);
                DrawZoomed(slides[curIdx], 1f, curZoom);

                if (localT >= SLIDE_DURATION - FADE_DURATION)
                {
                    float fadeProgress = (localT - (SLIDE_DURATION - FADE_DURATION)) / FADE_DURATION;
                    float nextZoom = 1.00f + 0.015f * fadeProgress;
                    DrawZoomed(slides[nextIdx], fadeProgress, nextZoom);
                }
                return true;
            }
            if (fallbackTex == null) return false;
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), fallbackTex, ScaleMode.ScaleAndCrop);
            return true;
        }
    }
}

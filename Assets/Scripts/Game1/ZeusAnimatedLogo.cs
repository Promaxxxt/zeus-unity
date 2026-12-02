using System;
using UnityEngine;

namespace Game1
{
    public static class ZeusAnimatedLogo
    {
        private static Texture2D[] frames;
        private static bool loaded;

        private static void EnsureLoaded()
        {
            if (loaded) return;
            loaded = true;
            try
            {
                Texture2D[] arr = Resources.LoadAll<Texture2D>("ZeusLogoAnim");
                if (arr != null && arr.Length > 0)
                {
                    Array.Sort(arr, (a, b) => string.CompareOrdinal(a.name, b.name));
                    frames = arr;
                }
            }
            catch (Exception) { frames = null; }
        }

        public static bool Paint(mGraphics g, int logicalCx, int logicalCy)
        {
            EnsureLoaded();
            if (frames == null || frames.Length == 0) return false;
            int idx = (int)((mSystem.currentTimeMillis() / 45L) % frames.Length);
            Texture2D tex = frames[idx];
            if (tex == null) return false;
            float z = (float)mGraphics.zoomLevel;
            float lw = 178f;
            float lh = lw * ((float)tex.height / System.Math.Max(1f, (float)tex.width));
            float sw = lw * z;
            float sh = lh * z;
            float sx = logicalCx * z - sw * 0.5f;
            float sy = logicalCy * z - sh * 0.5f;
            GUI.DrawTexture(new Rect(sx, sy, sw, sh), tex, ScaleMode.ScaleToFit, true);
            return true;
        }
    }
}

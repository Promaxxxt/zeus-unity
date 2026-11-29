using UnityEngine;

namespace Game2
{
    public static class ZeusLoginBg
    {
        private static Texture2D _tex;
        private static bool _tried;

        public static bool Paint(mGraphics g)
        {
            if (!_tried)
            {
                _tried = true;
                _tex = Resources.Load<Texture2D>("zeus_login_bg");
            }
            if (_tex == null) return false;
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), _tex, ScaleMode.ScaleAndCrop);
            return true;
        }
    }
}

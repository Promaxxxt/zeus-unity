using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game2
{
	public static class ZeusCombatFont
	{
		private struct GlyphRect
		{
			public int x, y, w, h;
			public float yOffset;
			public GlyphRect(int x, int y, int w, int h, float yOffset)
			{
				this.x = x; this.y = y; this.w = w; this.h = h; this.yOffset = yOffset;
			}
		}

		private static Texture2D _texPlayerBlood;
		private static Texture2D _texPlayerCrit;
		private static Texture2D _texBossBlood;
		private static Texture2D _texBossCrit;
		private static Texture2D _texBoom;
		private static bool _loaded;
		private static Dictionary<char, GlyphRect> _glyphsPlayer;
		private static Dictionary<char, GlyphRect> _glyphsBoss;

		private static void EnsureLoaded()
		{
			if (_loaded) return;
			_loaded = true;
			_texPlayerBlood = Resources.Load<Texture2D>("myfont/combat_font_blood");
			_texPlayerCrit = Resources.Load<Texture2D>("myfont/combat_font_crit");
			_texBossBlood = Resources.Load<Texture2D>("myfont/combat_boss_blood");
			_texBossCrit = Resources.Load<Texture2D>("myfont/combat_boss_crit");
			_texBoom = Resources.Load<Texture2D>("myfont/combat_crit_boom");

			_glyphsPlayer = new Dictionary<char, GlyphRect>
			{
				{ '0', new GlyphRect(6, 6, 54, 72, 0.0f) },
				{ '1', new GlyphRect(75, 6, 37, 70, 2.0f) },
				{ '2', new GlyphRect(144, 6, 50, 71, 1.0f) },
				{ '3', new GlyphRect(213, 6, 51, 72, 0.0f) },
				{ '4', new GlyphRect(282, 6, 53, 70, 2.0f) },
				{ '5', new GlyphRect(351, 6, 50, 71, 1.0f) },
				{ '6', new GlyphRect(6, 108, 51, 72, 0.0f) },
				{ '7', new GlyphRect(75, 108, 50, 70, 2.0f) },
				{ '8', new GlyphRect(144, 108, 51, 72, 0.0f) },
				{ '9', new GlyphRect(213, 108, 51, 72, 0.0f) },
				{ '+', new GlyphRect(282, 108, 57, 60, 6.0f) },
				{ '-', new GlyphRect(351, 108, 49, 25, 23.5f) },
				{ '.', new GlyphRect(6, 210, 27, 28, 46.0f) },
				{ ',', new GlyphRect(75, 210, 26, 39, 35.0f) },
				{ 'x', new GlyphRect(144, 210, 52, 55, 17.0f) },
				{ '^', new GlyphRect(213, 210, 51, 41, -4.0f) },
				{ 'K', new GlyphRect(282, 210, 55, 71, 1.0f) },
				{ 'T', new GlyphRect(351, 210, 56, 70, 2.0f) },
				{ 'r', new GlyphRect(6, 312, 45, 60, 12.0f) },
				{ 'y', new GlyphRect(75, 312, 54, 70, 2.0f) },
				{ 'ỷ', new GlyphRect(144, 312, 54, 90, -18.0f) },
				{ 'H', new GlyphRect(213, 312, 55, 70, 2.0f) },
				{ 'P', new GlyphRect(282, 312, 52, 71, 1.0f) }
			};

			_glyphsBoss = new Dictionary<char, GlyphRect>
			{
				{ '0', new GlyphRect(6, 6, 52, 72, 0.0f) },
				{ '1', new GlyphRect(89, 6, 45, 75, -3.0f) },
				{ '2', new GlyphRect(172, 6, 55, 73, -1.0f) },
				{ '3', new GlyphRect(255, 6, 51, 73, -1.0f) },
				{ '4', new GlyphRect(338, 6, 59, 79, -7.0f) },
				{ '5', new GlyphRect(421, 6, 53, 72, 0.0f) },
				{ '6', new GlyphRect(6, 106, 49, 73, -1.0f) },
				{ '7', new GlyphRect(89, 106, 55, 77, -5.0f) },
				{ '8', new GlyphRect(172, 106, 50, 74, -2.0f) },
				{ '9', new GlyphRect(255, 106, 50, 75, -3.0f) },
				{ '+', new GlyphRect(338, 106, 64, 67, 2.5f) },
				{ '-', new GlyphRect(421, 106, 59, 21, 25.5f) },
				{ '.', new GlyphRect(6, 206, 24, 24, 50.0f) },
				{ ',', new GlyphRect(89, 206, 23, 35, 39.0f) },
				{ 'x', new GlyphRect(172, 206, 55, 61, 11.0f) },
				{ '^', new GlyphRect(255, 206, 64, 58, -4.0f) },
				{ 'K', new GlyphRect(338, 206, 61, 81, -9.0f) },
				{ 'T', new GlyphRect(421, 206, 71, 78, -6.0f) },
				{ 'r', new GlyphRect(6, 306, 52, 68, 4.0f) },
				{ 'y', new GlyphRect(89, 306, 58, 80, -8.0f) },
				{ 'ỷ', new GlyphRect(172, 306, 58, 88, -16.0f) },
				{ 'H', new GlyphRect(255, 306, 68, 81, -9.0f) },
				{ 'P', new GlyphRect(338, 306, 61, 79, -7.0f) }
			};
		}

		public static void Draw(mGraphics g, string text, int x, int y, bool isCrit, int flyState = 0, int flyTime = 0, bool isBossStyle = false)
		{
			if (string.IsNullOrEmpty(text)) return;
			EnsureLoaded();
			Texture2D tex = isBossStyle
				? (isCrit ? _texBossCrit : _texBossBlood)
				: (isCrit ? _texPlayerCrit : _texPlayerBlood);
			Dictionary<char, GlyphRect> glyphs = isBossStyle ? _glyphsBoss : _glyphsPlayer;
			if (tex == null)
			{
				(isCrit ? mFont.bigNumber_yellow : mFont.bigNumber_red).drawStringBorder(g, text, x, y, mFont.CENTER);
				return;
			}

			int nl = text.IndexOf('\n');
			if (nl >= 0) text = text.Substring(nl + 1);

			// Hieu ung nay dan hoi (pop-in bounce) + mo dan khi ket thuc
			float age = (flyState / 5f) + flyTime;
			float popScale = 1f;
			float bounceY = 0f;
			float boomPop = 1f;
			if (age < 2f)
			{
				float t = age / 2f;
				float peak = isCrit ? 1.44f : 1.28f;
				popScale = 0.65f + (peak - 0.65f) * t;
				boomPop = 0.70f + 0.75f * t;
				bounceY = -(isCrit ? 8f : 5f) * t;
			}
			else if (age < 5f)
			{
				float t = (age - 2f) / 3f;
				float peak = isCrit ? 1.44f : 1.28f;
				popScale = peak - (peak - 0.94f) * t;
				boomPop = 1.45f - 0.50f * t;
				bounceY = -(isCrit ? 8f : 5f) * (1f - t) + 2f * t;
			}
			else if (age < 7.5f)
			{
				float t = (age - 5f) / 2.5f;
				popScale = 0.94f + 0.06f * t;
				boomPop = 0.95f + 0.05f * t;
				bounceY = 2f * (1f - t);
			}

			float alpha = 1f;
			if (flyTime >= 16)
			{
				alpha = Mathf.Clamp01(1f - (flyTime - 16) / 9f);
			}

			int zoom = mGraphics.zoomLevel > 0 ? mGraphics.zoomLevel : 1;
			float baseLogicalH = (isCrit ? 21.5f : 15.5f) * popScale;
			float scale = (baseLogicalH * zoom) / 72f;
			float charGap = 0.8f * zoom * popScale;
			float spaceAdv = 14f * scale;

			float totalW = 0f;
			float boomSize = isCrit && _texBoom != null ? (23f * zoom * boomPop) : 0f;
			float boomGap = boomSize > 0f ? (2.5f * zoom * popScale) : 0f;
			if (boomSize > 0f) totalW += boomSize + boomGap;

			for (int i = 0; i < text.Length; i++)
			{
				char c = text[i];
				if (c == ' ') { totalW += spaceAdv; continue; }
				if (glyphs.TryGetValue(c, out GlyphRect gr))
				{
					totalW += gr.w * scale + (i < text.Length - 1 ? charGap : 0f);
				}
			}

			float sx = x * zoom + g.getTranslateX() * zoom;
			float sy = (y + bounceY) * zoom + (g.getTranslateY() - mGraphics.addYWhenOpenKeyBoard) * zoom;
			float curX = sx - totalW * 0.5f;
			float curY = sy - (isCrit ? 5f * zoom : 1f * zoom);

			Color prevColor = GUI.color;
			GUI.color = new Color(1f, 1f, 1f, alpha);

			if (boomSize > 0f)
			{
				float by = curY + (baseLogicalH * zoom - boomSize) * 0.5f;
				GUI.DrawTextureWithTexCoords(new Rect(curX, by, boomSize, boomSize), _texBoom, new Rect(0f, 0f, 1f, 1f), true);
				curX += boomSize + boomGap;
			}

			float tw = tex.width;
			float th = tex.height;
			for (int i = 0; i < text.Length; i++)
			{
				char c = text[i];
				if (c == ' ') { curX += spaceAdv; continue; }
				if (!glyphs.TryGetValue(c, out GlyphRect gr)) continue;

				float dw = gr.w * scale;
				float dh = gr.h * scale;
				float dy = curY + gr.yOffset * scale;
				Rect dst = new Rect(curX, dy, dw, dh);
				Rect uv = new Rect((float)gr.x / tw, (th - (float)gr.y - (float)gr.h) / th, (float)gr.w / tw, (float)gr.h / th);
				GUI.DrawTextureWithTexCoords(dst, tex, uv, true);
				curX += dw + charGap;
			}

			GUI.color = prevColor;
		}
	}
}

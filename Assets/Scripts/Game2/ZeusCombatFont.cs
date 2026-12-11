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

		private static Texture2D _texBlood;
		private static Texture2D _texCrit;
		private static Texture2D _texBoom;
		private static bool _loaded;
		private static Dictionary<char, GlyphRect> _glyphs;

		private static void EnsureLoaded()
		{
			if (_loaded) return;
			_loaded = true;
			_texBlood = Resources.Load<Texture2D>("myfont/combat_font_blood");
			_texCrit = Resources.Load<Texture2D>("myfont/combat_font_crit");
			_texBoom = Resources.Load<Texture2D>("myfont/combat_crit_boom");
			_glyphs = new Dictionary<char, GlyphRect>
			{
				{ '0', new GlyphRect(4, 4, 44, 64, 0f) },
				{ '1', new GlyphRect(63, 4, 38, 64, 0f) },
				{ '2', new GlyphRect(122, 4, 44, 64, 0f) },
				{ '3', new GlyphRect(181, 4, 43, 64, 0f) },
				{ '4', new GlyphRect(240, 4, 41, 64, 0f) },
				{ '5', new GlyphRect(299, 4, 42, 64, 0f) },
				{ '6', new GlyphRect(358, 4, 42, 64, 0f) },
				{ '7', new GlyphRect(4, 76, 39, 64, 0f) },
				{ '8', new GlyphRect(63, 76, 37, 64, 0f) },
				{ '9', new GlyphRect(122, 76, 41, 64, 0f) },
				{ '+', new GlyphRect(181, 96, 43, 44, 10f) },
				{ '-', new GlyphRect(240, 100, 38, 15, 25f) },
				{ '.', new GlyphRect(299, 117, 22, 23, 41f) },
				{ ',', new GlyphRect(358, 117, 13, 23, 41f) },
				{ 'x', new GlyphRect(4, 173, 34, 39, 25f) },
				{ '^', new GlyphRect(63, 148, 37, 33, -2f) },
				{ 'K', new GlyphRect(122, 148, 43, 64, 0f) },
				{ 'T', new GlyphRect(181, 148, 51, 64, 0f) },
				{ 'r', new GlyphRect(240, 164, 29, 48, 16f) },
				{ 'y', new GlyphRect(299, 164, 31, 48, 16f) },
				{ 'ỷ', new GlyphRect(358, 150, 31, 62, 2f) }
			};
		}

		public static void Draw(mGraphics g, string text, int x, int y, bool isCrit, int flyState = 0, int flyTime = 0)
		{
			if (string.IsNullOrEmpty(text)) return;
			EnsureLoaded();
			Texture2D tex = isCrit ? _texCrit : _texBlood;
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
			float baseLogicalH = (isCrit ? 19.5f : 13.5f) * popScale;
			float scale = (baseLogicalH * zoom) / 64f;
			float charGap = 1.2f * zoom * popScale;
			float spaceAdv = 14f * scale;

			float totalW = 0f;
			float boomSize = isCrit && _texBoom != null ? (21f * zoom * boomPop) : 0f;
			float boomGap = boomSize > 0f ? (2.5f * zoom * popScale) : 0f;
			if (boomSize > 0f) totalW += boomSize + boomGap;

			for (int i = 0; i < text.Length; i++)
			{
				char c = text[i];
				if (c == ' ') { totalW += spaceAdv; continue; }
				if (_glyphs.TryGetValue(c, out GlyphRect gr))
				{
					totalW += gr.w * scale + (i < text.Length - 1 ? charGap : 0f);
				}
			}

			float sx = x * zoom;
			float sy = (y + bounceY) * zoom;
			sx += g.getTranslateX() * zoom;
			sy += (g.getTranslateY() - mGraphics.addYWhenOpenKeyBoard) * zoom;
			float curX = sx - totalW * 0.5f;
			float curY = sy - (isCrit ? 4f * zoom : 0f);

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
				if (!_glyphs.TryGetValue(c, out GlyphRect gr)) continue;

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

using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace KtcTimeControl
{
    public class SpeedBar
    {
        private const float PanelWidth = 470f;
        private const float PanelHeight = 84f;
        private const float BottomMargin = 34f;
        private const float SecondsPerDay = 240f;

        private readonly Dictionary<Theme, Texture2D> _emblems = new Dictionary<Theme, Texture2D>();
        private readonly Dictionary<Theme, Texture2D> _patterns = new Dictionary<Theme, Texture2D>();
        private readonly Dictionary<Theme, Texture2D> _gradients = new Dictionary<Theme, Texture2D>();
        private readonly AnimatedEmblem _animatedEmblem = new AnimatedEmblem();
        private float _phase;
        private float _distance;
        private float _time;
        private int _lastFrame;
        private GUIStyle _valueStyle;
        private GUIStyle _detailStyle;

        private readonly Dictionary<string, Font> _fonts = new Dictionary<string, Font>();

        public static Rect Panel()
        {
            float scale = Scale();
            float width = Mathf.Round(PanelWidth * scale);
            float height = Mathf.Round(PanelHeight * scale);
            return new Rect(Mathf.Round((Screen.width - width) / 2f), Mathf.Round(Screen.height - height - BottomMargin * scale), width, height);
        }

        public static Rect Track()
        {
            float scale = Scale();
            Rect panel = Panel();
            float left = 84f * scale;
            return new Rect(panel.x + left, panel.y + 49f * scale, panel.width - left - 24f * scale, 10f * scale);
        }

        private static float Scale()
        {
            return Screen.height / 1080f;
        }

        public void Draw(ThemeName name, BarLanguage language, bool animated, float target, float applied, float minimum, float maximum, float step, float alpha)
        {
            Theme theme = Theme.Get(name);
            float scale = Scale();
            Rect panel = Panel();
            Rect track = Track();
            float range = Mathf.Max(0.01f, maximum - minimum);
            bool turbo = target > maximum;
            float radius = theme.Radius * scale;
            float intensity = animated ? Mathf.Clamp01((applied - minimum) / range) : 0f;
            bool overdrive = animated && applied > maximum + 0.5f;
            int stage = Stage(applied, minimum, maximum);
            if (animated) Advance(intensity, overdrive);

            DrawShape(new Rect(panel.x, panel.y + 4f * scale, panel.width, panel.height), new Color(0f, 0f, 0f, 0.3f), radius, alpha);
            if (overdrive)
            {
                float glow = (5f + 2f * Mathf.Sin(_time * 4f)) * scale;
                DrawShape(new Rect(panel.x - glow, panel.y - glow, panel.width + 2f * glow, panel.height + 2f * glow), WithAlpha(theme.Accent, 0.3f), radius + glow, alpha);
            }
            DrawShape(panel, theme.Background, radius, alpha);
            if (animated) DrawStreaks(theme, panel, track, scale, intensity, overdrive, alpha);
            DrawShape(panel, WithAlpha(theme.Accent, overdrive ? 1f : 0.45f + 0.4f * intensity), radius, alpha, Mathf.Max(1f, Mathf.Round((1.5f + intensity) * scale)));

            float pixel = Mathf.Max(1f, Mathf.Round(3f * scale));
            Texture2D emblem = animated ? _animatedEmblem.Render(name, theme, stage, intensity, _phase, _time) : Emblem(theme);
            float side = emblem.width * pixel;
            Rect emblemArea = new Rect(Mathf.Round(panel.x + 42f * scale - side / 2f), Mathf.Round(panel.y + (panel.height - side) / 2f), side, side);
            DrawImage(emblemArea, emblem, Color.white, alpha);

            float appliedProgress = Mathf.Clamp01((applied - minimum) / range);
            float targetProgress = Mathf.Clamp01((target - minimum) / range);
            float trackRadius = theme.Radius > 0f ? track.height / 2f : 0f;
            DrawShape(track, theme.Track, trackRadius, alpha);
            if (appliedProgress > 0f)
            {
                Rect filled = new Rect(track.x, track.y, Mathf.Max(track.height, track.width * appliedProgress), track.height);
                DrawImage(filled, turbo ? Texture2D.whiteTexture : FillGradient(theme), turbo ? theme.Accent : Color.white, alpha, trackRadius);
                if (animated) DrawGlints(theme, filled, scale, intensity, alpha);
            }

            int steps = Mathf.RoundToInt(range / Mathf.Max(0.1f, step));
            if (steps > 1 && steps <= 30)
            {
                float dot = Mathf.Max(1f, Mathf.Round(2f * scale));
                for (int i = 1; i < steps; i++)
                {
                    float x = track.x + track.width * i / steps;
                    Color color = (float)i / steps <= appliedProgress ? WithAlpha(theme.Background, 0.55f) : WithAlpha(theme.Text, 0.35f);
                    DrawShape(new Rect(Mathf.Round(x - dot / 2f), Mathf.Round(track.center.y - dot / 2f), dot, dot), color, 0f, alpha);
                }
            }

            float knob = 20f * scale;
            Rect cursor = new Rect(track.x + track.width * targetProgress - knob / 2f, track.center.y - knob / 2f, knob, knob);
            float knobRadius = Mathf.Min(knob / 2f, theme.Radius * 0.8f * scale);
            DrawShape(cursor, theme.Text, knobRadius, alpha);
            float inset = 5f * scale;
            DrawShape(new Rect(cursor.x + inset, cursor.y + inset, knob - 2f * inset, knob - 2f * inset), turbo ? theme.Accent : theme.FillStart, Mathf.Max(0f, knobRadius - inset), alpha);

            PrepareStyles(scale, language);
            Rect line = new Rect(track.x, panel.y + 7f * scale, track.width, 36f * scale);
            string value = target.ToString("0.#", CultureInfo.InvariantCulture) + "x";
            Text(line, value, _valueStyle, turbo ? theme.Accent : theme.Text, alpha);
            Text(line, language.DayLength(SecondsPerDay / target), _detailStyle, WithAlpha(theme.Text, 0.75f), alpha);

            Texture2D pattern = Pattern(theme);
            float patternPixel = Mathf.Max(1f, Mathf.Round(2f * scale));
            float patternHeight = pattern.height * patternPixel;
            float tile = pattern.width * patternPixel;
            float stripWidth = Mathf.Round(track.width);
            float repeats = stripWidth / tile;
            Rect strip = new Rect(Mathf.Round(track.x), Mathf.Round(panel.yMax - 5f * scale - patternHeight), stripWidth, patternHeight);
            Color previous = GUI.color;
            GUI.color = WithAlpha(theme.Accent, 0.6f * alpha);
            GUI.DrawTextureWithTexCoords(strip, pattern, new Rect(-_distance * 0.25f * scale / tile, 0f, repeats, 1f));
            GUI.color = previous;
        }

        public static int Stage(float applied, float minimum, float maximum)
        {
            if (applied > maximum + 0.5f) return 3;
            float offset = (applied - minimum) / Mathf.Max(0.01f, maximum - minimum);
            return offset < 0.25f ? 0 : offset < 0.6f ? 1 : 2;
        }

        private void Advance(float intensity, bool overdrive)
        {
            if (_lastFrame == Time.frameCount) return;
            _lastFrame = Time.frameCount;
            float delta = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            _time += delta;
            _phase += delta * (overdrive ? 5f : Mathf.Lerp(0.6f, 3f, intensity));
            _distance += delta * (overdrive ? 700f : Mathf.Lerp(20f, 320f, intensity));
        }

        private void DrawStreaks(Theme theme, Rect panel, Rect track, float scale, float intensity, bool overdrive, float alpha)
        {
            int count = overdrive ? 30 : Mathf.RoundToInt(18f * intensity);
            float length = (overdrive ? 48f : Mathf.Lerp(3f, 22f, intensity)) * scale;
            float thickness = Mathf.Max(1f, Mathf.Round(2f * scale));
            float width = panel.xMax - track.x - 6f * scale;
            float height = panel.height - 12f * scale;
            for (int i = 0; i < count; i++)
            {
                float progress = AnimatedEmblem.Fraction(AnimatedEmblem.Noise(i) + _distance * scale * (0.6f + AnimatedEmblem.Noise(i + 60) * 0.8f) / width);
                float elevation = AnimatedEmblem.Fraction(AnimatedEmblem.Noise(i + 120) + progress * theme.Drift);
                Rect area = new Rect(track.x + progress * (width - length), Mathf.Round(panel.y + 6f * scale + elevation * height), length, thickness);
                Color color = i % 3 == 0 ? theme.Accent : theme.FillEnd;
                float opacity = area.y < panel.y + 42f * scale ? 0.1f : overdrive ? 0.45f : 0.3f;
                DrawShape(area, WithAlpha(color, opacity * Mathf.Sin(progress * Mathf.PI)), 0f, alpha);
            }
        }

        private void DrawGlints(Theme theme, Rect filled, float scale, float intensity, float alpha)
        {
            float spacing = 70f * scale;
            float length = Mathf.Lerp(6f, 26f, intensity) * scale;
            for (float x = AnimatedEmblem.Fraction(_distance * scale / spacing) * spacing; x + length < filled.width; x += spacing)
            {
                DrawShape(new Rect(filled.x + x, filled.y + filled.height * 0.25f, length, filled.height * 0.5f), WithAlpha(Color.white, 0.2f + 0.25f * intensity), filled.height * 0.25f, alpha);
            }
        }

        private void PrepareStyles(float scale, BarLanguage language)
        {
            _valueStyle ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleLeft, fontStyle = FontStyle.Bold, wordWrap = false, clipping = TextClipping.Overflow, padding = new RectOffset() };
            _detailStyle ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleRight, wordWrap = false, clipping = TextClipping.Overflow, padding = new RectOffset() };
            _valueStyle.font = FindFont("Kingdom");
            _detailStyle.font = FindFont(language.FontName);
            _valueStyle.fontSize = Mathf.Max(12, Mathf.RoundToInt(42f * scale));
            _detailStyle.fontSize = Mathf.Max(10, Mathf.RoundToInt(28f * language.FontScale * scale));
        }

        private Font FindFont(string name)
        {
            if (!_fonts.TryGetValue(name, out Font font))
            {
                font = System.Array.Find(Resources.FindObjectsOfTypeAll<Font>(), candidate => candidate.name == name && candidate.dynamic);
                _fonts[name] = font;
            }
            return font;
        }

        private static void Text(Rect area, string text, GUIStyle style, Color color, float alpha)
        {
            style.normal.textColor = WithAlpha(color, color.a * alpha);
            GUI.Label(area, text, style);
        }

        private static Color WithAlpha(Color color, float alpha)
        {
            color.a = alpha;
            return color;
        }

        private static void DrawShape(Rect area, Color color, float radius, float alpha, float edge = 0f)
        {
            GUI.DrawTexture(area, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, WithAlpha(color, color.a * alpha), edge, radius);
        }

        private static void DrawImage(Rect area, Texture2D texture, Color color, float alpha, float radius = 0f)
        {
            GUI.DrawTexture(area, texture, ScaleMode.StretchToFill, true, 0f, WithAlpha(color, color.a * alpha), 0f, radius);
        }

        private Texture2D Emblem(Theme theme)
        {
            if (!_emblems.TryGetValue(theme, out Texture2D texture) || texture == null)
            {
                texture = CreateTexture(theme.Emblem, theme.FillEnd, theme.FillStart, theme.Accent);
                _emblems[theme] = texture;
            }
            return texture;
        }

        private Texture2D Pattern(Theme theme)
        {
            if (!_patterns.TryGetValue(theme, out Texture2D texture) || texture == null)
            {
                texture = CreateTexture(theme.Pattern, Color.white, Color.white, Color.white);
                _patterns[theme] = texture;
            }
            return texture;
        }

        private Texture2D FillGradient(Theme theme)
        {
            if (!_gradients.TryGetValue(theme, out Texture2D texture) || texture == null)
            {
                texture = NewTexture(64, 1, FilterMode.Bilinear, TextureWrapMode.Clamp);
                for (int x = 0; x < 64; x++)
                {
                    texture.SetPixel(x, 0, Color.Lerp(theme.FillStart, theme.FillEnd, x / 63f));
                }
                texture.Apply();
                _gradients[theme] = texture;
            }
            return texture;
        }

        private static Texture2D CreateTexture(string[] rows, Color primary, Color secondary, Color accent)
        {
            int width = rows[0].Length;
            Texture2D texture = NewTexture(width, rows.Length, FilterMode.Point, TextureWrapMode.Repeat);
            for (int y = 0; y < rows.Length; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    char cell = rows[y][x];
                    Color color = cell == '#' ? primary : cell == 'o' ? secondary : cell == 'x' ? accent : Color.clear;
                    texture.SetPixel(x, rows.Length - 1 - y, color);
                }
            }
            texture.Apply();
            return texture;
        }

        private static Texture2D NewTexture(int width, int height, FilterMode filter, TextureWrapMode wrap)
        {
            return new Texture2D(width, height, TextureFormat.RGBA32, false) { filterMode = filter, wrapMode = wrap, hideFlags = HideFlags.HideAndDontSave };
        }

        public void Release()
        {
            _animatedEmblem.Release();
            foreach (Dictionary<Theme, Texture2D> group in new[] { _emblems, _patterns, _gradients })
            {
                foreach (Texture2D texture in group.Values)
                {
                    Object.Destroy(texture);
                }
                group.Clear();
            }
        }
    }
}

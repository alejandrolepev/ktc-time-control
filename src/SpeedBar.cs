using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace KtcTimeControl
{
    public class SpeedBar
    {
        private const float PanelWidth = 520f;
        private const float PanelHeight = 104f;
        private const float BottomMargin = 24f;
        private const float SecondsPerDay = 240f;

        private readonly Dictionary<Theme, Texture2D> _emblems = new Dictionary<Theme, Texture2D>();
        private readonly Dictionary<Theme, Texture2D> _patterns = new Dictionary<Theme, Texture2D>();
        private readonly Dictionary<Theme, Texture2D> _gradients = new Dictionary<Theme, Texture2D>();
        private static readonly string[] Proverbs =
        {
            "光陰矢の如し", "時は金なり", "歳月人を待たず", "一日千秋",
            "石の上にも三年", "十年一昔", "明日は明日の風が吹く", "待てば海路の日和あり"
        };

        private readonly Parchment _parchment = new Parchment();
        private readonly AnimatedEmblem _animatedEmblem = new AnimatedEmblem();
        private float _phase;
        private float _distance;
        private float _time;
        private int _lastFrame;
        private GUIStyle _valueStyle;
        private GUIStyle _detailStyle;
        private GUIStyle _brushStyle;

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
            float left = 114f * scale;
            return new Rect(panel.x + left, panel.y + 57f * scale, panel.width - left - 38f * scale, 10f * scale);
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
            float intensity = animated ? Mathf.Clamp01((applied - minimum) / range) : 0f;
            bool overdrive = animated && applied > maximum + 0.5f;
            int stage = Stage(applied, minimum, maximum);
            if (animated) Advance(intensity, overdrive);

            float level = intensity + (overdrive ? 0.35f * Mathf.Clamp01((applied - maximum) / maximum) : 0f);
            Texture2D sheet = _parchment.Sheet(name, theme);
            DrawImage(new Rect(panel.x, panel.y + 5f * scale, panel.width, panel.height), sheet, Color.black, 0.35f * alpha);
            DrawImage(panel, sheet, Color.white, alpha);
            if (animated)
            {
                DrawImage(panel, _parchment.Effects(name, theme, level, stage, _phase, _time), Color.white, alpha);
                if (name == ThemeName.Shogun)
                {
                    PrepareStyles(scale, language);
                    float valueWidth = _valueStyle.CalcSize(new GUIContent(FormatSpeed(target))).x;
                    float detailWidth = _detailStyle.CalcSize(new GUIContent(language.DayLength(SecondsPerDay / target))).x;
                    DrawProverbs(theme, panel, track, scale, level, stage, valueWidth, detailWidth, alpha);
                }
            }

            float pixel = Mathf.Max(1f, Mathf.Round(3f * scale));
            Texture2D emblem = animated ? _animatedEmblem.Render(name, theme, stage, intensity, _phase, _time) : Emblem(theme);
            float side = emblem.width * pixel;
            float frame = Mathf.Round(70f * scale);
            Rect medallion = new Rect(Mathf.Round(panel.x + 28f * scale), Mathf.Round(panel.center.y - frame / 2f), frame, frame);
            float corner = Mathf.Min(theme.Radius, 8f) * scale;
            DrawShape(medallion, WithAlpha(theme.Background, 0.96f), corner, alpha);
            DrawShape(medallion, theme.RollerTip, corner, alpha, Mathf.Max(1f, Mathf.Round(2f * scale)));
            DrawImage(new Rect(Mathf.Round(medallion.center.x - side / 2f), Mathf.Round(medallion.center.y - side / 2f), side, side), emblem, Color.white, alpha);

            float appliedProgress = Mathf.Clamp01((applied - minimum) / range);
            float targetProgress = Mathf.Clamp01((target - minimum) / range);
            float trackRadius = theme.Radius > 0f ? track.height / 2f : 0f;
            float rim = Mathf.Max(1f, Mathf.Round(2f * scale));
            DrawShape(new Rect(track.x - rim, track.y - rim, track.width + 2f * rim, track.height + 2f * rim), WithAlpha(theme.Background, 0.9f), theme.Radius > 0f ? track.height / 2f + rim : 0f, alpha);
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
            DrawShape(new Rect(cursor.x - rim, cursor.y - rim, knob + 2f * rim, knob + 2f * rim), WithAlpha(theme.Background, 0.9f), knobRadius + rim, alpha);
            DrawShape(cursor, theme.Text, knobRadius, alpha);
            float inset = 5f * scale;
            DrawShape(new Rect(cursor.x + inset, cursor.y + inset, knob - 2f * inset, knob - 2f * inset), turbo ? theme.Accent : theme.FillStart, Mathf.Max(0f, knobRadius - inset), alpha);

            PrepareStyles(scale, language);
            Rect line = new Rect(track.x, panel.y + 13f * scale, track.width, 36f * scale);
            InkText(line, FormatSpeed(target), _valueStyle, turbo ? theme.Hot : theme.Ink, theme.Paper, scale, alpha);
            InkText(line, language.DayLength(SecondsPerDay / target), _detailStyle, theme.Ink, theme.Paper, scale, alpha);

            if (animated && name == ThemeName.Shogun) return;

            Texture2D pattern = Pattern(theme);
            float patternPixel = Mathf.Max(1f, Mathf.Round(2f * scale));
            float patternHeight = pattern.height * patternPixel;
            float tile = pattern.width * patternPixel;
            float stripWidth = Mathf.Round(track.width);
            float repeats = stripWidth / tile;
            Rect strip = new Rect(Mathf.Round(track.x), Mathf.Round(panel.y + 77f * scale), stripWidth, patternHeight);
            Color previous = GUI.color;
            GUI.color = WithAlpha(theme.Ink, 0.5f * alpha);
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

        private void DrawProverbs(Theme theme, Rect panel, Rect track, float scale, float level, int stage, float valueWidth, float detailWidth, float alpha)
        {
            const float ColumnSpacing = 27f;
            const float Character = 14.5f;
            const int RowsAbove = 3;
            const int Rows = 5;
            _brushStyle ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold, wordWrap = false, clipping = TextClipping.Overflow, padding = new RectOffset() };
            _brushStyle.font = FindFont("NotoSansJP-Medium");
            _brushStyle.fontSize = Mathf.Max(8, Mathf.RoundToInt(14f * scale));

            int total = 0;
            foreach (string proverb in Proverbs) total += proverb.Length;
            float written = Mathf.Clamp01(level) * total;
            int column = 0;
            int position = 0;
            for (int p = 0; p < Proverbs.Length; p++)
            {
                string proverb = Proverbs[p];
                for (int i = 0; i < proverb.Length; i++, position++)
                {
                    float stroke = Mathf.Clamp01(written - position);
                    if (stroke <= 0f) return;
                    int row = i % Rows;
                    float x = track.xMax - (7f + (column + i / Rows) * ColumnSpacing) * scale;
                    float y = panel.y + (row < RowsAbove ? 10f + row * Character : 67.5f + (row - RowsAbove) * 13f) * scale;
                    bool behindText = row < RowsAbove && (x > track.xMax - detailWidth - 8f * scale || x < track.x + valueWidth + 8f * scale);
                    float wave = stage >= 3 ? 0.14f * Mathf.Sin(_time * 3f - position * 0.35f) : 0f;
                    float strength = (stage >= 3 ? 0.66f : 0.5f) + wave;
                    Color ink = stage >= 3 && p % 2 == 1 ? theme.Hot : theme.Ink;
                    Text(new Rect(x - Character * scale / 2f, y, Character * scale, Character * scale), proverb[i].ToString(), _brushStyle, WithAlpha(ink, stroke * strength * (behindText ? 0.45f : 1f)), alpha);
                }
                column += (proverb.Length + Rows - 1) / Rows;
            }
        }

        private static string FormatSpeed(float speed)
        {
            return speed.ToString("0.#", CultureInfo.InvariantCulture) + "x";
        }

        private static void InkText(Rect area, string text, GUIStyle style, Color ink, Color paper, float scale, float alpha)
        {
            float offset = Mathf.Max(1f, Mathf.Round(2f * scale));
            for (int y = -1; y <= 1; y++)
            {
                for (int x = -1; x <= 1; x++)
                {
                    if (x != 0 || y != 0) Text(new Rect(area.x + x * offset, area.y + y * offset, area.width, area.height), text, style, WithAlpha(paper, 0.8f), alpha);
                }
            }
            Text(area, text, style, ink, alpha);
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
            _parchment.Release();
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

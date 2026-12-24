using UnityEngine;

namespace KtcTimeControl
{
    public class AnimatedEmblem
    {
        public const int Size = 21;
        private const int Margin = 3;
        private const int Center = 10;

        private readonly Color[] _pixels = new Color[Size * Size];
        private Texture2D _texture;

        public Texture2D Render(ThemeName name, Theme theme, int stage, float intensity, float phase, float time)
        {
            System.Array.Clear(_pixels, 0, _pixels.Length);
            switch (name)
            {
                case ThemeName.Shogun: Shogun(theme, stage, phase); break;
                case ThemeName.DeadLands: DeadLands(theme, stage, phase); break;
                case ThemeName.NorseLands: NorseLands(theme, stage, phase, time); break;
                case ThemeName.CallOfOlympus: CallOfOlympus(theme, stage, phase); break;
                case ThemeName.PharaohLands: PharaohLands(theme, stage, intensity, phase); break;
                default: Base(theme, stage, phase); break;
            }

            if (_texture == null)
            {
                _texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
            }
            _texture.SetPixels(_pixels);
            _texture.Apply();
            return _texture;
        }

        public void Release()
        {
            if (_texture != null)
            {
                Object.Destroy(_texture);
            }
        }

        private void Base(Theme theme, int stage, float phase)
        {
            if (stage >= 3)
            {
                Rays(Center, Center + 1, 9f, 12f, 12, phase * 0.25f, theme.Accent);
            }
            DrawArt(theme, 0, stage >= 2 ? Mathf.RoundToInt(Mathf.Sin(phase * 2f)) : 0);
            if (stage >= 1)
            {
                int shine = (int)(phase * 9f) % 32;
                for (int y = 0; y < Size; y++)
                {
                    Brighten(shine - y / 3, y, 0.7f);
                    Brighten(shine - 1 - y / 3, y, 0.35f);
                }
            }
            for (int i = 0; stage >= 2 && i < 4; i++)
            {
                float angle = phase * 0.8f + i * Mathf.PI / 2f;
                int x = Mathf.RoundToInt(Center + Mathf.Cos(angle) * 9f);
                int y = Mathf.RoundToInt(Center + Mathf.Sin(angle) * 8f);
                Plot(x, y, Color.white);
                if (i % 2 == 0)
                {
                    Plot(x - 1, y, WithAlpha(theme.Accent, 0.7f));
                    Plot(x + 1, y, WithAlpha(theme.Accent, 0.7f));
                    Plot(x, y - 1, WithAlpha(theme.Accent, 0.7f));
                    Plot(x, y + 1, WithAlpha(theme.Accent, 0.7f));
                }
            }
        }

        private void Shogun(Theme theme, int stage, float phase)
        {
            if (stage >= 2)
            {
                Disc(Center, 9f, stage >= 3 ? 8.5f : 6.5f, WithAlpha(theme.FillStart, stage >= 3 ? 1f : 0.7f));
            }
            DrawArt(theme, 0, 0);
            int petals = new[] { 2, 5, 9, 15 }[stage];
            for (int i = 0; i < petals; i++)
            {
                float y = Fraction(Noise(i + 9) + phase * (0.16f + Noise(i + 30) * 0.08f)) * Size;
                float x = Fraction(Noise(i) + phase * 0.12f) * Size + Mathf.Sin(phase * 1.5f + i) * 1.5f;
                Plot((int)x, (int)y, theme.Accent);
                if (i % 3 == 0) Plot((int)x + 1, (int)y, WithAlpha(theme.Accent, 0.7f));
            }
        }

        private void DeadLands(Theme theme, int stage, float phase)
        {
            if (stage >= 2)
            {
                Disc(Center, 9f, stage >= 3 ? 8.5f : 7f, WithAlpha(theme.Accent, stage >= 3 ? 0.75f : 0.3f));
            }
            int embers = new[] { 0, 4, 8, 14 }[stage];
            for (int i = 0; i < embers; i++)
            {
                float y = Size - 1 - Fraction(Noise(i + 9) + phase * (0.15f + Noise(i + 30) * 0.12f)) * Size;
                float x = Noise(i) * Size + Mathf.Sin(phase + i);
                Plot((int)x, (int)y, WithAlpha(theme.Accent, Mathf.Clamp01(y / 12f)));
            }
            float flap = Mathf.Sin(phase * 4f) * (stage == 0 ? 1.5f : 3f);
            string[] rows = theme.Emblem;
            for (int y = 0; y < rows.Length; y++)
            {
                for (int x = 0; x < rows[y].Length; x++)
                {
                    float wing = Mathf.Max(0f, Mathf.Abs(x - 7) - 2f) / 5f;
                    PlotCell(theme, rows[y][x], x + Margin, y + Margin + Mathf.RoundToInt(flap * wing));
                }
            }
        }

        private void NorseLands(Theme theme, int stage, float phase, float time)
        {
            float sway = Mathf.Sin(phase * 2f);
            string[] rows = theme.Emblem;
            for (int y = 0; y < rows.Length; y++)
            {
                for (int x = 0; x < rows[y].Length; x++)
                {
                    float tilt = stage >= 1 ? (x - 7) / 7f * Mathf.Sin(phase * 2f + 1f) : 0f;
                    PlotCell(theme, rows[y][x], x + Margin, y + Margin + Mathf.RoundToInt(sway * 0.6f + tilt));
                }
            }
            if (stage >= 2) Electrify(stage, time);
            int gusts = stage * 2;
            for (int i = 0; i < gusts; i++)
            {
                int start = (int)(Fraction(Noise(i) + phase * (0.25f + Noise(i + 20) * 0.15f)) * 30f) - 5;
                int y = 1 + (int)(Noise(i + 5) * 13f);
                for (int x = 0; x < 3 + stage; x++)
                {
                    Plot(start + x, y, WithAlpha(theme.Text, 0.5f));
                }
            }
            int offset = (int)(phase * 6f);
            for (int x = 0; x < Size; x++)
            {
                bool crest = (x + offset) % 6 < 3;
                Plot(x, crest ? 17 : 18, theme.FillEnd);
                Plot(x, crest ? 18 : 19, theme.FillStart);
            }
        }

        private void CallOfOlympus(Theme theme, int stage, float phase)
        {
            if (stage >= 3)
            {
                Rays(Center, 8, 8f, 13f, 10, phase * 0.15f, WithAlpha(theme.Accent, 0.7f));
            }
            DrawArt(theme, 0, stage >= 2 ? 2 : 0);
            if (stage >= 1)
            {
                int height = 2 + stage;
                for (int side = 0; side < 2; side++)
                {
                    int x = side == 0 ? 1 : 19;
                    int flame = height + Mathf.RoundToInt(Mathf.Sin(phase * 5f + side * 2f));
                    for (int y = 0; y < flame; y++)
                    {
                        Plot(x, 16 - y, y < flame / 2 ? theme.FillEnd : theme.Accent);
                    }
                    Plot(x - 1, 16, theme.Accent);
                    Plot(x + 1, 16, theme.Accent);
                    for (int y = 17; y < 20; y++) Plot(x, y, theme.FillStart);
                }
            }
            for (int i = 0; stage >= 2 && i < stage * 2; i++)
            {
                float glow = 0.5f + 0.5f * Mathf.Sin(phase * 2f + i * 1.7f);
                int x = 2 + (int)(Noise(i + 3) * 17f);
                int y = (int)(Noise(i + 13) * 5f);
                Plot(x, y, WithAlpha(Color.white, 0.4f + 0.6f * glow));
                Plot(x + 1, y, WithAlpha(theme.Accent, glow));
                Plot(x - 1, y, WithAlpha(theme.Accent, glow));
            }
        }

        private void Electrify(int stage, float time)
        {
            bool[] ship = new bool[_pixels.Length];
            for (int i = 0; i < ship.Length; i++) ship[i] = _pixels[i].a > 0.6f;
            float pulse = 0.5f + 0.5f * Mathf.Sin(time * 6f);
            Color glow = new Color(0.45f, 0.85f, 1f, stage >= 3 ? 0.45f + 0.35f * pulse : 0.2f + 0.2f * pulse);
            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    if (!IsShip(ship, x, y) && (IsShip(ship, x - 1, y) || IsShip(ship, x + 1, y) || IsShip(ship, x, y - 1) || IsShip(ship, x, y + 1)))
                    {
                        Plot(x, y, glow);
                    }
                }
            }

            int arcs = stage >= 3 ? 4 : 2;
            int length = stage >= 3 ? 8 : 6;
            for (int i = 0; i < arcs; i++)
            {
                int seed = (int)(time * 8f + i * 0.4f) * 31 + i * 97;
                int x = 4 + (int)(Noise(seed) * 13f);
                int y = 3 + (int)(Noise(seed + 1) * 13f);
                int side = Noise(seed + 2) > 0.5f ? 1 : -1;
                for (int step = 0; step < length; step++)
                {
                    Plot(x, y, step % 3 == 2 ? new Color(0.45f, 0.85f, 1f) : Color.white);
                    if (Noise(seed + step * 7 + 3) > 0.4f) x += side;
                    y += Noise(seed + step * 5 + 4) > 0.45f ? 1 : -1;
                }
            }
        }

        private static bool IsShip(bool[] ship, int x, int y)
        {
            return x >= 0 && y >= 0 && x < Size && y < Size && ship[(Size - 1 - y) * Size + x];
        }

        private void PharaohLands(Theme theme, int stage, float intensity, float phase)
        {
            float elevation = Mathf.Lerp(9f, 4f, intensity);
            float radius = Mathf.Lerp(2.3f, 3.4f, intensity);
            if (stage >= 2)
            {
                Rays(Center, Mathf.RoundToInt(elevation), radius + 1.5f, radius + (stage >= 3 ? 7f : 3.5f), stage >= 3 ? 12 : 8, phase * 0.2f, WithAlpha(theme.FillEnd, 0.8f));
            }
            Disc(Center, elevation, radius, Color.Lerp(theme.FillStart, theme.FillEnd, intensity * 0.8f));
            string[] rows = theme.Emblem;
            for (int y = 5; y < rows.Length - 1; y++)
            {
                for (int x = 0; x < rows[y].Length; x++)
                {
                    PlotCell(theme, rows[y][x], x + Margin, y + Margin);
                }
            }
            int offset = (int)(phase * 4f);
            for (int x = 0; x < Size; x++)
            {
                if ((x + offset) % 4 != 0) Plot(x, 18, theme.Accent);
            }
            int grains = new[] { 0, 5, 10, 18 }[stage];
            for (int i = 0; i < grains; i++)
            {
                float x = Fraction(Noise(i) + phase * (0.25f + Noise(i + 20) * 0.25f)) * (Size + 2) - 1f;
                float y = 19f - Noise(i + 40) * (3f + stage * 3f) + Mathf.Sin(phase + i);
                Plot((int)x, (int)y, theme.Text);
                Plot((int)x - 1, (int)y, WithAlpha(theme.FillEnd, 0.6f));
            }
        }

        private void DrawArt(Theme theme, int dx, int dy)
        {
            string[] rows = theme.Emblem;
            for (int y = 0; y < rows.Length; y++)
            {
                for (int x = 0; x < rows[y].Length; x++)
                {
                    PlotCell(theme, rows[y][x], x + Margin + dx, y + Margin + dy);
                }
            }
        }

        private void PlotCell(Theme theme, char cell, int x, int y)
        {
            if (cell == '#') Plot(x, y, theme.FillEnd);
            else if (cell == 'o') Plot(x, y, theme.FillStart);
            else if (cell == 'x') Plot(x, y, theme.Accent);
        }

        private void Disc(float cx, float cy, float radius, Color color)
        {
            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    if ((x - cx) * (x - cx) + (y - cy) * (y - cy) <= radius * radius) Plot(x, y, color);
                }
            }
        }

        private void Rays(int cx, int cy, float inner, float outer, int count, float rotation, Color color)
        {
            for (int i = 0; i < count; i++)
            {
                float angle = rotation + i * Mathf.PI * 2f / count;
                float length = i % 2 == 0 ? outer : (inner + outer) / 2f;
                for (float r = inner; r <= length; r += 1f)
                {
                    Plot(Mathf.RoundToInt(cx + Mathf.Cos(angle) * r), Mathf.RoundToInt(cy + Mathf.Sin(angle) * r), color);
                }
            }
        }

        private void Plot(int x, int y, Color color)
        {
            if (x < 0 || y < 0 || x >= Size || y >= Size) return;
            int index = (Size - 1 - y) * Size + x;
            Color backdrop = _pixels[index];
            float alpha = color.a + backdrop.a * (1f - color.a);
            if (alpha <= 0f) return;
            Color blend = (color * color.a + backdrop * (backdrop.a * (1f - color.a))) / alpha;
            blend.a = alpha;
            _pixels[index] = blend;
        }

        private void Brighten(int x, int y, float count)
        {
            if (x < 0 || y < 0 || x >= Size || y >= Size) return;
            int index = (Size - 1 - y) * Size + x;
            if (_pixels[index].a > 0.5f) _pixels[index] = Color.Lerp(_pixels[index], Color.white, count);
        }

        private static Color WithAlpha(Color color, float alpha)
        {
            color.a = alpha;
            return color;
        }

        public static float Noise(int seed)
        {
            return Fraction(Mathf.Sin(seed * 12.9898f + 4.1f) * 4375.85f);
        }

        public static float Fraction(float value)
        {
            return value - Mathf.Floor(value);
        }
    }
}

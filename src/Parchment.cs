using System.Collections.Generic;
using UnityEngine;

namespace KtcTimeControl
{
    public class Parchment
    {
        public const int Width = 260;
        public const int Height = 52;
        private const int RollerWidth = 10;
        private const float FramesPerSecond = 15f;

        private static readonly string[] Hammer =
        {
            "..#########..",
            ".#hhhhhhhhh#.",
            "#hhhhhhhhhhh#",
            "#mdmdmdmdmdm#",
            "#mmmmmmmmmmm#",
            ".#sssssssss#.",
            "..#########..",
            "....#ww#.....",
            "....#wb#.....",
            "....#ww#.....",
            "....#wb#.....",
            "....#ww#.....",
            "....####....."
        };

        private static readonly Vector2[][] Constellations =
        {
            new[] { new Vector2(60, 9), new Vector2(72, 14), new Vector2(83, 10), new Vector2(95, 15), new Vector2(108, 8), new Vector2(121, 13) },
            new[] { new Vector2(140, 40), new Vector2(152, 34), new Vector2(166, 37), new Vector2(171, 45), new Vector2(155, 46), new Vector2(140, 40) },
            new[] { new Vector2(196, 8), new Vector2(208, 15), new Vector2(221, 11), new Vector2(234, 17), new Vector2(241, 8) },
            new[] { new Vector2(62, 43), new Vector2(74, 38), new Vector2(86, 45), new Vector2(99, 39), new Vector2(112, 44) },
            new[] { new Vector2(132, 7), new Vector2(141, 18), new Vector2(154, 22), new Vector2(168, 18), new Vector2(178, 7) },
            new[] { new Vector2(192, 44), new Vector2(204, 36), new Vector2(217, 40), new Vector2(229, 34), new Vector2(240, 43) }
        };

        private readonly Dictionary<ThemeName, Texture2D> _sheets = new Dictionary<ThemeName, Texture2D>();
        private readonly Dictionary<ThemeName, bool[]> _masks = new Dictionary<ThemeName, bool[]>();
        private readonly Color[] _pixels = new Color[Width * Height];
        private Texture2D _effects;
        private bool[] _mask;
        private int _lastFrame = -1;
        private ThemeName _lastName;

        public Texture2D Sheet(ThemeName name, Theme theme)
        {
            if (!_sheets.TryGetValue(name, out Texture2D sheet) || sheet == null)
            {
                sheet = CreateSheet(name, theme);
                _sheets[name] = sheet;
            }
            return sheet;
        }

        public Texture2D Effects(ThemeName name, Theme theme, float level, int stage, float phase, float time)
        {
            int frame = (int)(time * (name == ThemeName.NorseLands && stage >= 2 ? 30f : FramesPerSecond));
            if (_effects != null && frame == _lastFrame && name == _lastName)
            {
                return _effects;
            }
            _lastFrame = frame;
            _lastName = name;
            Sheet(name, theme);
            _mask = _masks[name];
            System.Array.Clear(_pixels, 0, _pixels.Length);

            switch (name)
            {
                case ThemeName.Shogun: Seal(theme, stage); break;
                case ThemeName.DeadLands: Blood(level, time); break;
                case ThemeName.NorseLands: Storm(level, stage, time); break;
                case ThemeName.CallOfOlympus: Stars(theme, level, stage, time); break;
                case ThemeName.PharaohLands: Sand(theme, level, stage, phase); break;
                default: Vines(level, stage, phase); break;
            }

            _effects ??= NewTexture();
            _effects.SetPixels(_pixels);
            _effects.Apply();
            return _effects;
        }

        public void Release()
        {
            foreach (Texture2D sheet in _sheets.Values)
            {
                Object.Destroy(sheet);
            }
            _sheets.Clear();
            if (_effects != null)
            {
                Object.Destroy(_effects);
            }
        }

        private Texture2D CreateSheet(ThemeName name, Theme theme)
        {
            Color[] sheet = new Color[Width * Height];
            bool[] mask = new bool[Width * Height];
            for (int x = 7; x < Width - 7; x++)
            {
                int top = 3 + (int)(Smooth(x * 0.35f, 3f) * theme.Tear + Noise(x) * theme.Tear * 0.4f);
                int bottom = Height - 4 - (int)(Smooth(x * 0.35f, 40f) * theme.Tear + Noise(x + 500) * theme.Tear * 0.4f);
                for (int y = top; y <= bottom; y++)
                {
                    float border = Mathf.Min(Mathf.Min(y - top, bottom - y), Mathf.Min(x - 9, Width - 10 - x) * 0.6f);
                    float stain = Mathf.Clamp01(1f - border / 7f) * 0.6f + Smooth(x * 0.09f, y * 0.13f) * 0.45f + Noise(x * 71 + y * 13) * 0.08f;
                    if (name == ThemeName.PharaohLands)
                    {
                        stain += (y % 3 == 0 ? 0.14f : 0f) + (x % 6 == 0 ? 0.1f : 0f);
                    }
                    stain = Mathf.Round(Mathf.Clamp01(stain) * 6f) / 6f;
                    Color color = Color.Lerp(theme.Paper, theme.PaperEdge, stain);
                    if (border < 1f) color = Color.Lerp(color, theme.PaperEdge * 0.7f, 0.7f);
                    color.a = 1f;
                    sheet[Index(x, y)] = color;
                    mask[Index(x, y)] = true;
                }
            }

            if (name == ThemeName.DeadLands)
            {
                int[] holes = { 131, 9, 3, 178, 44, 3, 58, 46, 2, 118, 45, 2 };
                for (int i = 0; i < holes.Length; i += 3)
                {
                    PunchHole(sheet, mask, theme, holes[i], holes[i + 1], holes[i + 2]);
                }
            }
            if (name == ThemeName.NorseLands)
            {
                for (int x = 14; x < Width - 14; x += 7)
                {
                    Stitch(sheet, mask, theme, x, 6);
                    Stitch(sheet, mask, theme, x, Height - 9);
                }
            }
            if (name == ThemeName.Shogun)
            {
                Brocade(sheet, mask, theme, RollerWidth, RollerWidth + 7);
                Brocade(sheet, mask, theme, Width - RollerWidth - 7, Width - RollerWidth);
            }

            Roller(sheet, mask, theme, 0);
            Roller(sheet, mask, theme, Width - RollerWidth);

            Texture2D texture = NewTexture();
            texture.SetPixels(sheet);
            texture.Apply();
            _masks[name] = mask;
            return texture;
        }

        private static void PunchHole(Color[] sheet, bool[] mask, Theme theme, int cx, int cy, int radius)
        {
            for (int y = cy - radius - 1; y <= cy + radius + 1; y++)
            {
                for (int x = cx - radius - 2; x <= cx + radius + 2; x++)
                {
                    if (x < 0 || y < 0 || x >= Width || y >= Height || !mask[Index(x, y)]) continue;
                    float distance = Mathf.Sqrt((x - cx) * (x - cx) * 0.6f + (y - cy) * (y - cy)) + Noise(x * 7 + y) * 0.8f;
                    if (distance < radius)
                    {
                        sheet[Index(x, y)] = Color.clear;
                        mask[Index(x, y)] = false;
                    }
                    else if (distance < radius + 1.2f)
                    {
                        sheet[Index(x, y)] = WithAlpha(theme.PaperEdge * 0.6f, 1f);
                    }
                }
            }
        }

        private static void Stitch(Color[] sheet, bool[] mask, Theme theme, int x, int y)
        {
            for (int i = 0; i < 3; i++)
            {
                if (mask[Index(x + i, y + i)]) sheet[Index(x + i, y + i)] = theme.RollerTip;
                if (mask[Index(x + 2 - i, y + i)]) sheet[Index(x + 2 - i, y + i)] = theme.RollerTip;
            }
        }

        private static void Brocade(Color[] sheet, bool[] mask, Theme theme, int from, int to)
        {
            for (int x = from; x < to; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    if (!mask[Index(x, y)]) continue;
                    bool motif = (x - from + y) % 6 == 0 || (x - from - y + 60) % 6 == 0;
                    sheet[Index(x, y)] = x == from || x == to - 1 ? theme.RollerTip : motif ? Color.Lerp(theme.FillStart, theme.RollerTip, 0.55f) : theme.FillStart;
                }
            }
        }

        private static void Roller(Color[] sheet, bool[] mask, Theme theme, int left)
        {
            for (int x = 0; x < RollerWidth; x++)
            {
                float shine = 0.45f + 0.75f * Mathf.Sin((x + 0.5f) / RollerWidth * Mathf.PI * 0.85f);
                for (int y = 0; y < Height; y++)
                {
                    bool tip = y < 4 || y >= Height - 4;
                    bool ring = y == 4 || y == Height - 5;
                    int index = Index(left + x, y);
                    mask[index] = false;
                    if (tip && (x < 2 || x > RollerWidth - 3))
                    {
                        sheet[index] = Color.clear;
                        continue;
                    }
                    Color color = (tip || ring ? theme.RollerTip : theme.Roller) * (ring ? shine * 0.7f : shine);
                    if (x == 0 || x == RollerWidth - 1) color *= 0.6f;
                    sheet[index] = WithAlpha(color, 1f);
                }
            }
        }

        private void Vines(float level, int stage, float phase)
        {
            Color stem = new Color(0.20f, 0.38f, 0.20f);
            Color leaf = new Color(0.31f, 0.55f, 0.27f);
            Color gold = new Color(0.93f, 0.71f, 0.20f);
            Color red = new Color(0.72f, 0.16f, 0.17f);
            Color blue = new Color(0.17f, 0.33f, 0.62f);
            int reach = (int)(Mathf.Clamp01(level) * (Width - 28));
            for (int strand = 0; strand < 2; strand++)
            {
                for (int step = 0; step < reach; step++)
                {
                    int x = strand == 0 ? 14 + step : Width - 15 - step;
                    int center = strand == 0 ? Height - 8 : 7;
                    int y = center + Mathf.RoundToInt(Mathf.Sin(step * 0.24f) * 1.6f);
                    bool shine = stage >= 2 && Mathf.Repeat(step - phase * 22f, 70f) < 6f;
                    Plot(x, y, shine ? gold : stem);
                    if (step % 8 == 3)
                    {
                        int up = step % 16 == 3 ? -1 : 1;
                        Color tone = shine || (stage >= 3 && step % 24 == 3) ? gold : leaf;
                        Plot(x, y + up, tone);
                        Plot(x + 1, y + up, tone);
                        Plot(x + 1, y + up * 2, tone);
                        Plot(x + 2, y + up * 2, tone);
                    }
                    if (stage >= 1 && step % 34 == 20 && step + 5 < reach)
                    {
                        Color petal = step % 68 == 20 ? red : blue;
                        Plot(x - 1, y, petal);
                        Plot(x + 1, y, petal);
                        Plot(x, y - 1, petal);
                        Plot(x, y + 1, petal);
                        Plot(x, y, gold);
                    }
                }
            }
            for (int i = 0; stage >= 2 && i < (stage >= 3 ? 34 : 12); i++)
            {
                float life = AnimatedEmblem.Fraction(Noise(i) + phase * (0.10f + Noise(i + 80) * 0.12f));
                int x = 14 + (int)(Noise(i + 40) * (Width - 28));
                Plot(x, Height - 6 - (int)(life * (Height - 12)), WithAlpha(new Color(0.78f, 0.48f, 0.06f), Mathf.Sin(life * Mathf.PI) * 0.9f));
            }
        }

        private void Seal(Theme theme, int stage)
        {
            if (stage < 3) return;
            string[] seal =
            {
                ".#########.",
                "###########",
                "##..###..##",
                "##.#.#.#.##",
                "##..###..##",
                "##.#####.##",
                "##...#...##",
                "##.#.#.#.##",
                "##.#...#.##",
                "###########",
                ".#########."
            };
            for (int y = 0; y < seal.Length; y++)
            {
                for (int x = 0; x < seal[y].Length; x++)
                {
                    if (seal[y][x] == '#') Plot(57 + x, Height - 17 + y, WithAlpha(theme.Hot, 0.92f));
                }
            }
        }

        private void Blood(float level, float time)
        {
            Color fresh = new Color(0.66f, 0.05f, 0.07f);
            Color dark = new Color(0.36f, 0.02f, 0.05f);
            float soaked = Mathf.Clamp01((level - 0.7f) * 1.6f);
            for (int y = 2; soaked > 0f && y < Height - 2; y += 2)
            {
                for (int x = 8; x < Width - 8; x += 2)
                {
                    float patch = Mathf.Round(Mathf.Clamp01(Smooth(x * 0.06f, y * 0.12f + 20f) * 1.5f - 0.35f) * 4f) / 4f;
                    if (patch > 0f) PlotBlock(x, y, WithAlpha(fresh, patch * soaked * 0.5f));
                }
            }
            for (int x = 8; x < Width - 8; x++)
            {
                float above = level * (2f + 7f * Smooth(x * 0.13f, 9f));
                float below = level * (1f + 10f * Smooth(x * 0.1f, 77f));
                for (int y = 0; y < above + 3; y++) Plot(x, y, WithAlpha(y > above + 1 ? fresh : dark, 0.92f));
                for (int y = 0; y < below + 3; y++) Plot(x, Height - 1 - y, WithAlpha(y > below + 1 ? fresh : dark, 0.88f));
            }

            for (int i = 0; i < 30; i++)
            {
                float threshold = Noise(i + 11) * 0.85f;
                float growth = Mathf.Clamp01((level - threshold) * 2.2f);
                if (growth <= 0f) continue;
                int x = 12 + (int)((i + Noise(i)) / 30f * (Width - 26));
                bool behindText = x > 48 && x < 104 || x > 150;
                float reach = (behindText ? 6f + 5f * Noise(i + 60) : 14f + 26f * Noise(i + 60)) * growth;
                reach += Mathf.Sin(time * 1.1f + i) * 1.2f;
                int half = i % 3 == 0 ? 1 : 0;
                int end = 4 + (int)reach;
                for (int y = 3; y <= end; y++)
                {
                    for (int dx = 0; dx <= 1 + half; dx++) Plot(x + dx, y, dx == 0 ? dark : fresh);
                }
                Plot(x - 1, end - 1, dark);
                Plot(x - 1, end, dark);
                Plot(x + 2 + half, end - 1, fresh);
                Plot(x + 2 + half, end, fresh);
                Plot(x, end + 1, dark);
                Plot(x + 1, end + 1, fresh);
                Plot(x + 1, end - 1, new Color(0.93f, 0.35f, 0.33f));
                if (level > 0.5f && !behindText)
                {
                    float fall = AnimatedEmblem.Fraction(time * (0.45f + Noise(i + 5) * 0.3f) + Noise(i + 6));
                    int drop = end + 2 + (int)(fall * fall * (Height - end));
                    Plot(x, drop, fresh);
                    Plot(x, drop + 1, dark);
                }
            }

            for (int i = 0; i < 26; i++)
            {
                if (level < 0.15f + Noise(i + 200) * 1.05f) continue;
                int cx = 14 + (int)(Noise(i + 210) * (Width - 28));
                int cy = 27 + (int)(Noise(i + 220) * 21f);
                float radius = 0.8f + Noise(i + 230) * 2.4f;
                for (int y = -3; y <= 3; y++)
                {
                    for (int x = -3; x <= 3; x++)
                    {
                        if (x * x + y * y <= radius * radius) Plot(cx + x, cy + y, WithAlpha(x + y > 0 ? dark : fresh, 0.85f));
                    }
                }
                Plot(cx + 4, cy - 2, WithAlpha(fresh, 0.8f));
                Plot(cx - 4, cy + 1, WithAlpha(dark, 0.8f));
            }
        }

        private void Storm(float level, int stage, float time)
        {
            Color cloud = new Color(0.07f, 0.11f, 0.18f);
            for (int y = 0; y < Height; y += 2)
            {
                for (int x = 8; x < Width - 8; x += 2)
                {
                    float density = Smooth(x * 0.05f - time * (0.3f + level), y * 0.09f);
                    float alpha = Mathf.Round(Mathf.Clamp01(level * (0.35f + density * 0.6f)) * 6f) / 6f;
                    if (alpha > 0f) PlotBlock(x, y, WithAlpha(cloud, alpha * 0.85f));
                }
            }

            int rain = (int)(level * 46f);
            for (int i = 0; stage >= 1 && i < rain; i++)
            {
                float fall = AnimatedEmblem.Fraction(Noise(i) + time * (1.1f + Noise(i + 30) * 0.5f));
                int x = (int)(Noise(i + 60) * (Width + 20) - fall * 12f);
                int y = (int)(fall * Height);
                Plot(x, y, new Color(0.62f, 0.78f, 0.88f, 0.4f));
                Plot(x, y + 1, new Color(0.62f, 0.78f, 0.88f, 0.4f));
                Plot(x - 1, y + 2, new Color(0.62f, 0.78f, 0.88f, 0.3f));
            }

            int bolts = new[] { 0, 1, 2, 4 }[stage];
            for (int i = 0; i < bolts; i++)
            {
                float clock = time * 0.7f + i * 0.27f;
                int strike = Mathf.FloorToInt(clock);
                float age = clock - strike;
                if (age > 0.4f) continue;
                Bolt(50 + (int)(Noise(strike * 17 + i * 53) * (Width - 72)), strike * 31 + i * 7, 1f - age * 1.6f);
            }
            if (stage >= 2) ThrownHammer(stage, time);
        }

        private void ThrownHammer(int stage, float time)
        {
            float period = stage >= 3 ? 2.6f : 4.5f;
            float flight = stage >= 3 ? 1.5f : 1.9f;
            int turn = Mathf.FloorToInt(time / period);
            float life = (time - turn * period) / flight;
            if (life > 1f) return;
            int direction = turn % 2 == 0 ? 1 : -1;
            float x = direction > 0 ? Mathf.Lerp(-14f, Width + 14f, life) : Mathf.Lerp(Width + 14f, -14f, life);
            float y = 24f - 9f * Mathf.Sin(life * Mathf.PI);

            Color core = new Color(1f, 1f, 1f, 0.95f);
            Color glow = new Color(0.45f, 0.85f, 1f, 0.8f);
            int trails = stage >= 3 ? 3 : 1;
            int length = stage >= 3 ? 70 : 42;
            int flicker = (int)(time * 14f);
            for (int trail = 0; trail < trails; trail++)
            {
                float jag = (trail - (trails - 1) / 2f) * 6f;
                for (int step = 4; step < length; step++)
                {
                    float fade = 1f - step / (float)length;
                    int tx = Mathf.RoundToInt(x - direction * step);
                    int knot = step / 5;
                    float bend = Mathf.Lerp(Noise(flicker * 7 + knot + trail * 40), Noise(flicker * 7 + knot + 1 + trail * 40), step % 5 / 5f) - 0.5f;
                    int ty = Mathf.RoundToInt(y + jag * step / length * 2f + bend * 11f);
                    Plot(tx, ty, WithAlpha(core, core.a * fade));
                    Plot(tx, ty + 1, WithAlpha(glow, glow.a * fade));
                    Plot(tx, ty - 1, WithAlpha(glow, glow.a * fade * 0.5f));
                }
            }

            for (int gy = -11; gy <= 11; gy++)
            {
                for (int gx = -11; gx <= 11; gx++)
                {
                    float distance = Mathf.Sqrt(gx * gx + gy * gy);
                    if (distance < 11f) Plot(Mathf.RoundToInt(x) + gx, Mathf.RoundToInt(y) + gy, WithAlpha(glow, 0.35f * (1f - distance / 11f)));
                }
            }

            float angle = direction * time * 11f;
            float cos = Mathf.Cos(angle);
            float sin = Mathf.Sin(angle);
            for (int gy = -10; gy <= 10; gy++)
            {
                for (int gx = -10; gx <= 10; gx++)
                {
                    int column = Mathf.RoundToInt(gx * cos + gy * sin) + 6;
                    int row = Mathf.RoundToInt(-gx * sin + gy * cos) + 6;
                    if (row < 0 || column < 0 || row >= Hammer.Length || column >= Hammer[row].Length || Hammer[row][column] == '.') continue;
                    Plot(Mathf.RoundToInt(x) + gx, Mathf.RoundToInt(y) + gy, HammerColor(Hammer[row][column]));
                }
            }
        }

        private static Color HammerColor(char cell)
        {
            switch (cell)
            {
                case 'h': return new Color(0.84f, 0.90f, 0.95f);
                case 'm': return new Color(0.62f, 0.70f, 0.78f);
                case 's': return new Color(0.42f, 0.49f, 0.58f);
                case 'd': return new Color(0.95f, 0.74f, 0.30f);
                case 'w': return new Color(0.62f, 0.38f, 0.20f);
                case 'b': return new Color(0.40f, 0.23f, 0.12f);
                default: return new Color(0.09f, 0.11f, 0.16f);
            }
        }

        private void Bolt(int x, int seed, float alpha)
        {
            Color core = new Color(1f, 1f, 1f, alpha);
            Color glow = new Color(0.45f, 0.85f, 1f, alpha * 0.75f);
            int direction = Noise(seed) > 0.5f ? 1 : -1;
            for (int y = 3; y < Height - 4; y++)
            {
                if (Noise(seed + y / 5) > 0.72f && y % 5 == 0) direction = -direction;
                if (Noise(seed * 3 + y) > 0.35f) x += direction;
                Plot(x - 1, y, glow);
                Plot(x + 2, y, glow);
                Plot(x, y, core);
                Plot(x + 1, y, core);
                if (y % 14 == 9)
                {
                    for (int branch = 1; branch < 9; branch++) Plot(x - direction * branch, y + (int)(branch * 0.7f), glow);
                }
            }
        }

        private void Stars(Theme theme, float level, int stage, float time)
        {
            for (int i = 0; i < 20 + (int)(level * 60f); i++)
            {
                float twinkle = 0.35f + 0.35f * Mathf.Sin(time * (1f + Noise(i) * 2f) + i);
                Plot(12 + (int)(Noise(i + 5) * (Width - 24)), 4 + (int)(Noise(i + 300) * (Height - 8)), new Color(0.80f, 0.88f, 1f, twinkle));
            }

            if (stage >= 3)
            {
                for (int y = 2; y < Height - 2; y += 2)
                {
                    for (int x = 10; x < Width - 10; x += 2)
                    {
                        float angle = Mathf.Atan2(x - Width / 2f, y + 14f) * 9f + time * 0.5f;
                        if (Mathf.Sin(angle) > 0.45f) PlotBlock(x, y, WithAlpha(theme.Hot, 0.16f * (1f - y / (float)Height)));
                    }
                }
            }

            float remaining = Mathf.Clamp01(level) * 26f;
            for (int c = 0; c < Constellations.Length && remaining > 0f; c++)
            {
                Vector2[] stars = Constellations[c];
                for (int i = 0; i < stars.Length - 1 && remaining > 0f; i++, remaining -= 1f)
                {
                    float drawn = Mathf.Clamp01(remaining);
                    int length = Mathf.CeilToInt(Vector2.Distance(stars[i], stars[i + 1]));
                    for (int step = 2; step < length * drawn - 1; step++)
                    {
                        Vector2 at = Vector2.Lerp(stars[i], stars[i + 1], step / (float)length);
                        Plot(Mathf.RoundToInt(at.x), Mathf.RoundToInt(at.y), WithAlpha(theme.Hot, 0.55f));
                    }
                    BigStar(theme, stars[i], time + i + c);
                    if (drawn >= 1f) BigStar(theme, stars[i + 1], time + i + 1 + c);
                }
            }

            for (int i = 0; i < stage; i++)
            {
                float life = AnimatedEmblem.Fraction(time * 0.4f + i * 0.37f);
                int run = Mathf.FloorToInt(time * 0.4f + i * 0.37f);
                int x = 20 + (int)(Noise(run * 7 + i) * 150f + life * 90f);
                int y = 4 + (int)(Noise(run * 11 + i) * 14f + life * 26f);
                for (int tail = 0; tail < 9; tail++) Plot(x - tail, y - (int)(tail * 0.3f), WithAlpha(Color.white, (1f - tail / 9f) * Mathf.Sin(life * Mathf.PI)));
            }
        }

        private void BigStar(Theme theme, Vector2 at, float time)
        {
            int x = Mathf.RoundToInt(at.x);
            int y = Mathf.RoundToInt(at.y);
            float glow = 0.55f + 0.4f * Mathf.Sin(time * 2f);
            Plot(x, y, Color.white);
            Plot(x - 1, y, WithAlpha(theme.Hot, glow));
            Plot(x + 1, y, WithAlpha(theme.Hot, glow));
            Plot(x, y - 1, WithAlpha(theme.Hot, glow));
            Plot(x, y + 1, WithAlpha(theme.Hot, glow));
        }

        private void Sand(Theme theme, float level, int stage, float phase)
        {
            Color light = new Color(0.93f, 0.74f, 0.40f);
            Color middle = new Color(0.80f, 0.56f, 0.26f);
            Color dark = new Color(0.60f, 0.38f, 0.17f);
            if (stage >= 2)
            {
                float strength = stage >= 3 ? 0.9f : 0.5f;
                Color haze = new Color(0.66f, 0.42f, 0.18f);
                for (int y = 2; y < Height - 2; y += 2)
                {
                    for (int x = 8; x < Width - 8; x += 2)
                    {
                        float gust = Smooth(x * 0.035f - phase * 0.9f, y * 0.16f + Mathf.Sin(x * 0.03f + phase) * 0.6f);
                        float alpha = Mathf.Round(Mathf.Clamp01((gust - (stage >= 3 ? 0.28f : 0.42f)) * 2.2f) * 4f) / 4f * strength;
                        if (alpha > 0f) PlotBlock(x, y, WithAlpha(haze, alpha));
                    }
                }
            }
            for (int layer = 0; layer < 2; layer++)
            {
                for (int x = 8; x < Width - 8; x++)
                {
                    float crest = Smooth((x - phase * (layer + 1) * 3f) * (0.045f + layer * 0.02f), layer * 30f + 5f);
                    int height = (int)(level * (layer == 0 ? 5f + crest * 13f : 2f + crest * 9f));
                    for (int y = 0; y < height; y++)
                    {
                        Plot(x, Height - 4 - y, y == height - 1 ? light : layer == 0 ? middle : dark);
                    }
                }
            }
            int grains = (int)(level * (stage >= 3 ? 190f : 130f));
            for (int i = 0; i < grains; i++)
            {
                float life = AnimatedEmblem.Fraction(Noise(i) + phase * (0.10f + Noise(i + 200) * 0.16f));
                int x = (int)(life * (Width + 10)) - 5;
                int y = 4 + (int)(Mathf.Pow(Noise(i + 400), stage >= 3 ? 1f : 0.45f) * (Height - 9) + Mathf.Sin(phase * 2f + i) * 1.5f);
                Color grain = i % 3 == 0 ? light : dark;
                Plot(x, y, WithAlpha(grain, 0.9f));
                for (int tail = 1; tail <= stage * 2; tail++) Plot(x - tail, y, WithAlpha(grain, 0.6f / tail));
            }
        }

        private void Plot(int x, int y, Color color)
        {
            if (x < 0 || y < 0 || x >= Width || y >= Height) return;
            int index = Index(x, y);
            if (!_mask[index]) return;
            Color below = _pixels[index];
            float alpha = color.a + below.a * (1f - color.a);
            if (alpha <= 0f) return;
            Color blend = (color * color.a + below * (below.a * (1f - color.a))) / alpha;
            blend.a = alpha;
            _pixels[index] = blend;
        }

        private static int Index(int x, int y)
        {
            return (Height - 1 - y) * Width + x;
        }

        private static readonly float[] NoiseTable = CreateNoiseTable();

        private static float[] CreateNoiseTable()
        {
            float[] table = new float[4096];
            for (int i = 0; i < table.Length; i++) table[i] = AnimatedEmblem.Noise(i);
            return table;
        }

        private static float Noise(int seed)
        {
            return NoiseTable[seed & 4095];
        }

        private void PlotBlock(int x, int y, Color color)
        {
            Plot(x, y, color);
            Plot(x + 1, y, color);
            Plot(x, y + 1, color);
            Plot(x + 1, y + 1, color);
        }

        private static float Smooth(float x, float y)
        {
            int left = Mathf.FloorToInt(x);
            int top = Mathf.FloorToInt(y);
            float dx = Mathf.SmoothStep(0f, 1f, x - left);
            float dy = Mathf.SmoothStep(0f, 1f, y - top);
            float above = Mathf.Lerp(Noise(left * 57 + top * 131), Noise((left + 1) * 57 + top * 131), dx);
            float below = Mathf.Lerp(Noise(left * 57 + (top + 1) * 131), Noise((left + 1) * 57 + (top + 1) * 131), dx);
            return Mathf.Lerp(above, below, dy);
        }

        private static Color WithAlpha(Color color, float alpha)
        {
            color.a = alpha;
            return color;
        }

        private static Texture2D NewTexture()
        {
            return new Texture2D(Width, Height, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
        }
    }
}

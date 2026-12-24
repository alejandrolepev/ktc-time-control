using System.Collections.Generic;
using UnityEngine;

namespace KtcTimeControl
{
    public enum ThemeName
    {
        Automatic = -1,
        Base = 0,
        Shogun = 1,
        DeadLands = 2,
        NorseLands = 3,
        CallOfOlympus = 5,
        PharaohLands = 6
    }

    public class Theme
    {
        public Color Background;
        public Color Track;
        public Color FillStart;
        public Color FillEnd;
        public Color Accent;
        public Color Text;
        public float Radius;
        public float Tear;
        public Color Paper;
        public Color PaperEdge;
        public Color Ink;
        public Color Hot;
        public Color Roller;
        public Color RollerTip;
        public string[] Emblem;
        public string[] Pattern;

        private static Color Hex(int rgb, float alpha = 1f)
        {
            return new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f, alpha);
        }

        public static Theme Get(ThemeName name)
        {
            return All.TryGetValue(name, out Theme theme) ? theme : All[ThemeName.Base];
        }

        private static readonly Dictionary<ThemeName, Theme> All = new Dictionary<ThemeName, Theme>
        {
            [ThemeName.Base] = new Theme
            {
                Background = Hex(0x131C18, 0.86f), Track = Hex(0x2B3A32), FillStart = Hex(0x3F7D4E), FillEnd = Hex(0xE8C25A),
                Accent = Hex(0xE8C25A), Text = Hex(0xF6EFD9), Radius = 14f,
                Tear = 1.2f, Paper = Hex(0xF1E3BF), PaperEdge = Hex(0xB98F56), Ink = Hex(0x3B2413), Hot = Hex(0x9A2B1E), Roller = Hex(0x7A4A26), RollerTip = Hex(0xD9A93C),
                Emblem = new[]
                {
                    "...............",
                    ".......x.......",
                    "......xxx......",
                    ".......x.......",
                    ".x.....#.....x.",
                    "xxx...###...xxx",
                    ".x....###....x.",
                    ".##..#####..##.",
                    ".###.#####.###.",
                    ".#############.",
                    ".#############.",
                    ".##o###o###o##.",
                    ".#############.",
                    "...............",
                    ".#############."
                },
                Pattern = new[]
                {
                    "###...",
                    "###...",
                    "######"
                }
            },
            [ThemeName.Shogun] = new Theme
            {
                Background = Hex(0x1C1216, 0.86f), Track = Hex(0x40262C), FillStart = Hex(0x8E1F2F), FillEnd = Hex(0xFF7A5C),
                Accent = Hex(0xF7B7C3), Text = Hex(0xFFF1EC), Radius = 4f,
                Tear = 0f, Paper = Hex(0xF4EEDF), PaperEdge = Hex(0xCDBE9F), Ink = Hex(0x1F1714), Hot = Hex(0xB3122A), Roller = Hex(0x2A1A18), RollerTip = Hex(0xD8A94A),
                Emblem = new[]
                {
                    "...............",
                    "#.............#",
                    "###############",
                    ".#############.",
                    "...x.......x...",
                    "...#...o...#...",
                    ".#############.",
                    ".#############.",
                    "...#.......#...",
                    "...#.......#...",
                    "...#.......#...",
                    "...#.......#...",
                    "...#.......#...",
                    "...#.......#...",
                    "..xxx.....xxx.."
                },
                Pattern = new[]
                {
                    "..####..",
                    ".#....#.",
                    "#..##..#"
                }
            },
            [ThemeName.DeadLands] = new Theme
            {
                Background = Hex(0x110E18, 0.9f), Track = Hex(0x2E2540), FillStart = Hex(0x4B2A73), FillEnd = Hex(0xC58BFF),
                Accent = Hex(0x9BE36B), Text = Hex(0xECE4F7), Radius = 2f,
                Tear = 5f, Paper = Hex(0xCFC9AE), PaperEdge = Hex(0x77705A), Ink = Hex(0x1D1420), Hot = Hex(0x8E0F18), Roller = Hex(0x4A443C), RollerTip = Hex(0xB9B196),
                Emblem = new[]
                {
                    "...............",
                    "...............",
                    "......#.#......",
                    ".#....###....#.",
                    "###...x#x...###",
                    "####.#####.####",
                    "###############",
                    "###############",
                    "###############",
                    "##.####.####.##",
                    "#...##.#.##...#",
                    ".....#.#.#.....",
                    ".......#.......",
                    "...............",
                    "..............."
                },
                Pattern = new[]
                {
                    "...#....",
                    "..###..#",
                    "########"
                }
            },
            [ThemeName.NorseLands] = new Theme
            {
                Background = Hex(0x0F1A24, 0.86f), Track = Hex(0x24384A), FillStart = Hex(0x2C6E8F), FillEnd = Hex(0xA5EEF0),
                Accent = Hex(0xE0974A), Text = Hex(0xEAF6FA), Radius = 8f,
                Tear = 2.5f, Paper = Hex(0x7C5B3C), PaperEdge = Hex(0x3E2A1B), Ink = Hex(0xF7ECD3), Hot = Hex(0x9DEBFF), Roller = Hex(0x4B3524), RollerTip = Hex(0xC9B68E),
                Emblem = new[]
                {
                    "...............",
                    ".......#.......",
                    "...#########...",
                    "...#x#x#x#x#...",
                    "...#x#x#x#x#...",
                    "...#x#x#x#x#...",
                    "...#########...",
                    "x......#......x",
                    "xx.....#.....xx",
                    ".x.....#.....x.",
                    ".xxxxxxxxxxxxx.",
                    ".xoxoxoxoxoxox.",
                    "..xxxxxxxxxxx..",
                    "...xxxxxxxxx...",
                    "..............."
                },
                Pattern = new[]
                {
                    "#...#...",
                    ".#.#.#.#",
                    "..#...#."
                }
            },
            [ThemeName.CallOfOlympus] = new Theme
            {
                Background = Hex(0x10203C, 0.86f), Track = Hex(0x2A4166), FillStart = Hex(0x3C78D8), FillEnd = Hex(0xF7E7B4),
                Accent = Hex(0xE9BE58), Text = Hex(0xFBFAF4), Radius = 3f,
                Tear = 1f, Paper = Hex(0x22355F), PaperEdge = Hex(0x101B38), Ink = Hex(0xF6EFD6), Hot = Hex(0xFFD66B), Roller = Hex(0xE4DFCF), RollerTip = Hex(0xE0B04A),
                Emblem = new[]
                {
                    "...............",
                    ".......x.......",
                    ".....#####.....",
                    "...####x####...",
                    ".#############.",
                    ".#############.",
                    "...............",
                    "..##..###..##..",
                    "..##..###..##..",
                    "..##..###..##..",
                    "..##..###..##..",
                    "..##..###..##..",
                    "...............",
                    ".#############.",
                    "###############"
                },
                Pattern = new[]
                {
                    "#######.",
                    "#.....#.",
                    "#.###.#.",
                    "#.#...#.",
                    "#.#####."
                }
            },
            [ThemeName.PharaohLands] = new Theme
            {
                Background = Hex(0x24170D, 0.86f), Track = Hex(0x4A331F), FillStart = Hex(0xC4632A), FillEnd = Hex(0xFFD766),
                Accent = Hex(0x39C6B6), Text = Hex(0xFFF3D6), Radius = 6f,
                Tear = 2.5f, Paper = Hex(0xE9CE8E), PaperEdge = Hex(0xA97B3C), Ink = Hex(0x3A220F), Hot = Hex(0xA8330F), Roller = Hex(0x2F8F86), RollerTip = Hex(0xF0C24B),
                Emblem = new[]
                {
                    "......ooo......",
                    ".....ooooo.....",
                    ".....ooooo.....",
                    "......ooo......",
                    "...............",
                    ".......#.......",
                    "......##o......",
                    ".....###oo.....",
                    "....####ooo....",
                    "...#####oooo...",
                    "..######ooooo..",
                    ".#######oooooo.",
                    "########ooooooo",
                    "...............",
                    "xx.xx.xxx.xx.xx"
                },
                Pattern = new[]
                {
                    "...#...",
                    "..###..",
                    ".#####."
                }
            }
        };
    }
}

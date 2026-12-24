using UnityEngine;

namespace TiempoRapido
{
    public enum NombreTema
    {
        Automatico = -1,
        Base,
        Shogun,
        DeadLands,
        NorseLands,
        Eighties,
        CallOfOlympus,
        PharaohLands
    }

    public class Tema
    {
        public Color Fondo;
        public Color Riel;
        public Color Inicio;
        public Color Fin;
        public Color Acento;
        public Color Texto;
        public float Radio;
        public string[] Emblema;
        public string[] Patron;

        private static Color Hex(int rgb, float alfa = 1f)
        {
            return new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f, alfa);
        }

        public static Tema Obtener(NombreTema nombre)
        {
            int indice = (int)nombre;
            return Todos[indice >= 0 && indice < Todos.Length ? indice : 0];
        }

        private static readonly Tema[] Todos =
        {
            new Tema
            {
                Fondo = Hex(0x131C18, 0.86f), Riel = Hex(0x2B3A32), Inicio = Hex(0x3F7D4E), Fin = Hex(0xE8C25A),
                Acento = Hex(0xE8C25A), Texto = Hex(0xF6EFD9), Radio = 14f,
                Emblema = new[]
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
                Patron = new[]
                {
                    "###...",
                    "###...",
                    "######"
                }
            },
            new Tema
            {
                Fondo = Hex(0x1C1216, 0.86f), Riel = Hex(0x40262C), Inicio = Hex(0x8E1F2F), Fin = Hex(0xFF7A5C),
                Acento = Hex(0xF7B7C3), Texto = Hex(0xFFF1EC), Radio = 4f,
                Emblema = new[]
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
                Patron = new[]
                {
                    "..####..",
                    ".#....#.",
                    "#..##..#"
                }
            },
            new Tema
            {
                Fondo = Hex(0x110E18, 0.9f), Riel = Hex(0x2E2540), Inicio = Hex(0x4B2A73), Fin = Hex(0xC58BFF),
                Acento = Hex(0x9BE36B), Texto = Hex(0xECE4F7), Radio = 2f,
                Emblema = new[]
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
                Patron = new[]
                {
                    "...#....",
                    "..###..#",
                    "########"
                }
            },
            new Tema
            {
                Fondo = Hex(0x0F1A24, 0.86f), Riel = Hex(0x24384A), Inicio = Hex(0x2C6E8F), Fin = Hex(0xA5EEF0),
                Acento = Hex(0xE0974A), Texto = Hex(0xEAF6FA), Radio = 8f,
                Emblema = new[]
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
                Patron = new[]
                {
                    "#...#...",
                    ".#.#.#.#",
                    "..#...#."
                }
            },
            new Tema
            {
                Fondo = Hex(0x170C2B, 0.88f), Riel = Hex(0x38205C), Inicio = Hex(0xFF2E93), Fin = Hex(0x2DE2E6),
                Acento = Hex(0xFFD166), Texto = Hex(0xFDEBFF), Radio = 0f,
                Emblema = new[]
                {
                    "...............",
                    ".....xxxxx.....",
                    "...xxxxxxxxx...",
                    "..xxxxxxxxxxx..",
                    ".xxxxxxxxxxxxx.",
                    ".xxxxxxxxxxxxx.",
                    ".xxxxxxxxxxxxx.",
                    "...............",
                    ".ooooooooooooo.",
                    ".ooooooooooooo.",
                    "...............",
                    "..ooooooooooo..",
                    "...............",
                    ".....ooooo.....",
                    "..............."
                },
                Patron = new[]
                {
                    "######",
                    "#.....",
                    "#....."
                }
            },
            new Tema
            {
                Fondo = Hex(0x10203C, 0.86f), Riel = Hex(0x2A4166), Inicio = Hex(0x3C78D8), Fin = Hex(0xF7E7B4),
                Acento = Hex(0xE9BE58), Texto = Hex(0xFBFAF4), Radio = 3f,
                Emblema = new[]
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
                Patron = new[]
                {
                    "#######.",
                    "#.....#.",
                    "#.###.#.",
                    "#.#...#.",
                    "#.#####."
                }
            },
            new Tema
            {
                Fondo = Hex(0x24170D, 0.86f), Riel = Hex(0x4A331F), Inicio = Hex(0xC4632A), Fin = Hex(0xFFD766),
                Acento = Hex(0x39C6B6), Texto = Hex(0xFFF3D6), Radio = 6f,
                Emblema = new[]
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
                Patron = new[]
                {
                    "...#...",
                    "..###..",
                    ".#####."
                }
            }
        };
    }
}

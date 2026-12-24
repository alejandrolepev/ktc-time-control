using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace TiempoRapido
{
    public class Barra
    {
        private const float Ancho = 470f;
        private const float Alto = 84f;
        private const float MargenInferior = 34f;
        private const float SegundosPorDia = 240f;

        private readonly Dictionary<Tema, Texture2D> _emblemas = new Dictionary<Tema, Texture2D>();
        private readonly Dictionary<Tema, Texture2D> _patrones = new Dictionary<Tema, Texture2D>();
        private readonly Dictionary<Tema, Texture2D> _degradados = new Dictionary<Tema, Texture2D>();
        private GUIStyle _valor;
        private GUIStyle _detalle;

        private readonly Dictionary<string, Font> _fuentes = new Dictionary<string, Font>();

        public static Rect Panel()
        {
            float escala = Escala();
            float ancho = Mathf.Round(Ancho * escala);
            float alto = Mathf.Round(Alto * escala);
            return new Rect(Mathf.Round((Screen.width - ancho) / 2f), Mathf.Round(Screen.height - alto - MargenInferior * escala), ancho, alto);
        }

        public static Rect Riel()
        {
            float escala = Escala();
            Rect panel = Panel();
            float izquierda = 84f * escala;
            return new Rect(panel.x + izquierda, panel.y + 49f * escala, panel.width - izquierda - 24f * escala, 10f * escala);
        }

        private static float Escala()
        {
            return Screen.height / 1080f;
        }

        public void Dibujar(Tema tema, Idioma idioma, float objetivo, float aplicada, float minimo, float maximo, float paso, float alfa)
        {
            float escala = Escala();
            Rect panel = Panel();
            Rect riel = Riel();
            float rango = Mathf.Max(0.01f, maximo - minimo);
            bool turbo = objetivo > maximo;
            float radio = tema.Radio * escala;

            Forma(new Rect(panel.x, panel.y + 4f * escala, panel.width, panel.height), new Color(0f, 0f, 0f, 0.3f), radio, alfa);
            Forma(panel, tema.Fondo, radio, alfa);
            Forma(panel, Con(tema.Acento, 0.45f), radio, alfa, Mathf.Max(1f, Mathf.Round(1.5f * escala)));

            float pixel = Mathf.Max(1f, Mathf.Round(3f * escala));
            Texture2D emblema = Emblema(tema);
            float lado = emblema.width * pixel;
            Rect zonaEmblema = new Rect(Mathf.Round(panel.x + 42f * escala - lado / 2f), Mathf.Round(panel.y + (panel.height - lado) / 2f), lado, lado);
            Textura(zonaEmblema, emblema, Color.white, alfa);

            float progresoReal = Mathf.Clamp01((aplicada - minimo) / rango);
            float progresoElegido = Mathf.Clamp01((objetivo - minimo) / rango);
            float radioRiel = tema.Radio > 0f ? riel.height / 2f : 0f;
            Forma(riel, tema.Riel, radioRiel, alfa);
            if (progresoReal > 0f)
            {
                Rect lleno = new Rect(riel.x, riel.y, Mathf.Max(riel.height, riel.width * progresoReal), riel.height);
                Textura(lleno, turbo ? Texture2D.whiteTexture : Degradado(tema), turbo ? tema.Acento : Color.white, alfa, radioRiel);
            }

            int pasos = Mathf.RoundToInt(rango / Mathf.Max(0.1f, paso));
            if (pasos > 1 && pasos <= 30)
            {
                float punto = Mathf.Max(1f, Mathf.Round(2f * escala));
                for (int i = 1; i < pasos; i++)
                {
                    float x = riel.x + riel.width * i / pasos;
                    Color color = (float)i / pasos <= progresoReal ? Con(tema.Fondo, 0.55f) : Con(tema.Texto, 0.35f);
                    Forma(new Rect(Mathf.Round(x - punto / 2f), Mathf.Round(riel.center.y - punto / 2f), punto, punto), color, 0f, alfa);
                }
            }

            float perilla = 20f * escala;
            Rect cursor = new Rect(riel.x + riel.width * progresoElegido - perilla / 2f, riel.center.y - perilla / 2f, perilla, perilla);
            float radioPerilla = Mathf.Min(perilla / 2f, tema.Radio * 0.8f * escala);
            Forma(cursor, tema.Texto, radioPerilla, alfa);
            float interior = 5f * escala;
            Forma(new Rect(cursor.x + interior, cursor.y + interior, perilla - 2f * interior, perilla - 2f * interior), turbo ? tema.Acento : tema.Inicio, Mathf.Max(0f, radioPerilla - interior), alfa);

            PrepararEstilos(escala, idioma);
            Rect linea = new Rect(riel.x, panel.y + 7f * escala, riel.width, 36f * escala);
            string valor = objetivo.ToString("0.#", CultureInfo.InvariantCulture) + "x";
            Texto(linea, valor, _valor, turbo ? tema.Acento : tema.Texto, alfa);
            Texto(linea, idioma.DuracionDelDia(SegundosPorDia / objetivo), _detalle, Con(tema.Texto, 0.75f), alfa);

            Texture2D patron = Patron(tema);
            float pixelPatron = Mathf.Max(1f, Mathf.Round(2f * escala));
            float altoPatron = patron.height * pixelPatron;
            float modulo = patron.width * pixelPatron;
            float anchoFranja = Mathf.Round(riel.width);
            float repeticiones = anchoFranja / modulo;
            Rect franja = new Rect(Mathf.Round(riel.x), Mathf.Round(panel.yMax - 5f * escala - altoPatron), anchoFranja, altoPatron);
            Color previo = GUI.color;
            GUI.color = Con(tema.Acento, 0.6f * alfa);
            GUI.DrawTextureWithTexCoords(franja, patron, new Rect(0f, 0f, repeticiones, 1f));
            GUI.color = previo;
        }

        private void PrepararEstilos(float escala, Idioma idioma)
        {
            _valor ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleLeft, fontStyle = FontStyle.Bold, wordWrap = false, clipping = TextClipping.Overflow, padding = new RectOffset() };
            _detalle ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleRight, wordWrap = false, clipping = TextClipping.Overflow, padding = new RectOffset() };
            _valor.font = BuscarFuente("Kingdom");
            _detalle.font = BuscarFuente(idioma.Fuente);
            _valor.fontSize = Mathf.Max(12, Mathf.RoundToInt(42f * escala));
            _detalle.fontSize = Mathf.Max(10, Mathf.RoundToInt(28f * idioma.EscalaFuente * escala));
        }

        private Font BuscarFuente(string nombre)
        {
            if (!_fuentes.TryGetValue(nombre, out Font fuente))
            {
                fuente = System.Array.Find(Resources.FindObjectsOfTypeAll<Font>(), candidata => candidata.name == nombre && candidata.dynamic);
                _fuentes[nombre] = fuente;
            }
            return fuente;
        }

        private static void Texto(Rect zona, string texto, GUIStyle estilo, Color color, float alfa)
        {
            estilo.normal.textColor = Con(color, color.a * alfa);
            GUI.Label(zona, texto, estilo);
        }

        private static Color Con(Color color, float alfa)
        {
            color.a = alfa;
            return color;
        }

        private static void Forma(Rect zona, Color color, float radio, float alfa, float borde = 0f)
        {
            GUI.DrawTexture(zona, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, Con(color, color.a * alfa), borde, radio);
        }

        private static void Textura(Rect zona, Texture2D textura, Color color, float alfa, float radio = 0f)
        {
            GUI.DrawTexture(zona, textura, ScaleMode.StretchToFill, true, 0f, Con(color, color.a * alfa), 0f, radio);
        }

        private Texture2D Emblema(Tema tema)
        {
            if (!_emblemas.TryGetValue(tema, out Texture2D textura) || textura == null)
            {
                textura = Crear(tema.Emblema, tema.Fin, tema.Inicio, tema.Acento);
                _emblemas[tema] = textura;
            }
            return textura;
        }

        private Texture2D Patron(Tema tema)
        {
            if (!_patrones.TryGetValue(tema, out Texture2D textura) || textura == null)
            {
                textura = Crear(tema.Patron, Color.white, Color.white, Color.white);
                _patrones[tema] = textura;
            }
            return textura;
        }

        private Texture2D Degradado(Tema tema)
        {
            if (!_degradados.TryGetValue(tema, out Texture2D textura) || textura == null)
            {
                textura = Nueva(64, 1, FilterMode.Bilinear, TextureWrapMode.Clamp);
                for (int x = 0; x < 64; x++)
                {
                    textura.SetPixel(x, 0, Color.Lerp(tema.Inicio, tema.Fin, x / 63f));
                }
                textura.Apply();
                _degradados[tema] = textura;
            }
            return textura;
        }

        private static Texture2D Crear(string[] filas, Color principal, Color secundario, Color acento)
        {
            int ancho = filas[0].Length;
            Texture2D textura = Nueva(ancho, filas.Length, FilterMode.Point, TextureWrapMode.Repeat);
            for (int y = 0; y < filas.Length; y++)
            {
                for (int x = 0; x < ancho; x++)
                {
                    char celda = filas[y][x];
                    Color color = celda == '#' ? principal : celda == 'o' ? secundario : celda == 'x' ? acento : Color.clear;
                    textura.SetPixel(x, filas.Length - 1 - y, color);
                }
            }
            textura.Apply();
            return textura;
        }

        private static Texture2D Nueva(int ancho, int alto, FilterMode filtro, TextureWrapMode repeticion)
        {
            return new Texture2D(ancho, alto, TextureFormat.RGBA32, false) { filterMode = filtro, wrapMode = repeticion, hideFlags = HideFlags.HideAndDontSave };
        }

        public void Liberar()
        {
            foreach (Dictionary<Tema, Texture2D> grupo in new[] { _emblemas, _patrones, _degradados })
            {
                foreach (Texture2D textura in grupo.Values)
                {
                    Object.Destroy(textura);
                }
                grupo.Clear();
            }
        }
    }
}

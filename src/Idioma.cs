using System.Collections.Generic;

namespace TiempoRapido
{
    public class Idioma
    {
        private const string FuenteJuego = "Kingdom";
        private const string FuenteChinoJapones = "NotoSansJP-Medium";
        private const string FuenteCoreano = "NotoSansKR-Medium";

        private readonly string _frase;
        private readonly string _minutos;
        private readonly string _segundos;
        private readonly string _separador;

        public string Fuente { get; }
        public float EscalaFuente { get; }

        private Idioma(string frase, string minutos = " min", string segundos = " s", string separador = " ", string fuente = FuenteJuego, float escalaFuente = 1f)
        {
            _frase = frase;
            _minutos = minutos;
            _segundos = segundos;
            _separador = separador;
            Fuente = fuente;
            EscalaFuente = escalaFuente;
        }

        private static readonly Idioma Ingles = new Idioma("1 day in {0}");

        private static readonly Dictionary<string, Idioma> Todos = new Dictionary<string, Idioma>
        {
            ["en"] = Ingles,
            ["es"] = new Idioma("1 día en {0}"),
            ["fr"] = new Idioma("1 jour en {0}"),
            ["de"] = new Idioma("1 Tag in {0}"),
            ["it"] = new Idioma("1 giorno in {0}"),
            ["pt"] = new Idioma("1 dia em {0}"),
            ["ru"] = new Idioma("1 день за {0}", " мин", " с"),
            ["zh"] = new Idioma("1天: {0}", "分", "秒", "", FuenteChinoJapones, 0.7f),
            ["jp"] = new Idioma("1日: {0}", "分", "秒", "", FuenteChinoJapones, 0.7f),
            ["ko"] = new Idioma("하루: {0}", "분", "초", " ", FuenteCoreano, 0.7f)
        };

        public static Idioma Obtener(string codigo)
        {
            return codigo != null && Todos.TryGetValue(codigo, out Idioma idioma) ? idioma : Ingles;
        }

        public string DuracionDelDia(float segundos)
        {
            int total = UnityEngine.Mathf.RoundToInt(segundos);
            int minutos = total / 60;
            int resto = total % 60;
            string duracion = minutos > 0 ? minutos + _minutos : "";
            if (resto > 0 || minutos == 0)
            {
                duracion += (minutos > 0 ? _separador : "") + resto + _segundos;
            }
            return string.Format(_frase, duracion);
        }
    }
}

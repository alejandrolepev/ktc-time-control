using System.Collections.Generic;

namespace KtcTimeControl
{
    public class BarLanguage
    {
        private const string GameFont = "Kingdom";
        private const string CjkFont = "NotoSansJP-Medium";
        private const string KoreanFont = "NotoSansKR-Medium";

        private readonly string _phrase;
        private readonly string _minutes;
        private readonly string _seconds;
        private readonly string _separator;

        public string FontName { get; }
        public float FontScale { get; }

        private BarLanguage(string phrase, string minutes = " min", string seconds = " s", string separator = " ", string font = GameFont, float fontScale = 1f)
        {
            _phrase = phrase;
            _minutes = minutes;
            _seconds = seconds;
            _separator = separator;
            FontName = font;
            FontScale = fontScale;
        }

        private static readonly BarLanguage English = new BarLanguage("1 day in {0}");

        private static readonly Dictionary<string, BarLanguage> All = new Dictionary<string, BarLanguage>
        {
            ["en"] = English,
            ["es"] = new BarLanguage("1 día en {0}"),
            ["fr"] = new BarLanguage("1 jour en {0}"),
            ["de"] = new BarLanguage("1 Tag in {0}"),
            ["it"] = new BarLanguage("1 giorno in {0}"),
            ["pt"] = new BarLanguage("1 dia em {0}"),
            ["ru"] = new BarLanguage("1 день за {0}", " мин", " с"),
            ["zh"] = new BarLanguage("1天: {0}", "分", "秒", "", CjkFont, 0.7f),
            ["jp"] = new BarLanguage("1日: {0}", "分", "秒", "", CjkFont, 0.7f),
            ["ko"] = new BarLanguage("하루: {0}", "분", "초", " ", KoreanFont, 0.7f)
        };

        public static BarLanguage Get(string code)
        {
            return code != null && All.TryGetValue(code, out BarLanguage language) ? language : English;
        }

        public string DayLength(float seconds)
        {
            int total = UnityEngine.Mathf.RoundToInt(seconds);
            int minutes = total / 60;
            int remainder = total % 60;
            string duration = minutes > 0 ? minutes + _minutes : "";
            if (remainder > 0 || minutes == 0)
            {
                duration += (minutes > 0 ? _separator : "") + remainder + _seconds;
            }
            return string.Format(_phrase, duration);
        }
    }
}

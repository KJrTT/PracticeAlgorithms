using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace WpfApp1.Services
{
    public class SimpleAlignmentService
    {
        private readonly StopWordsService _stopWords = new();
        private readonly MorphologyService _morph = new();

        public Dictionary<string, string> AlignWords(string engText, string rusText)
        {
            var pairs = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            var engSents = SplitIntoSentences(engText); // сплитуаем на слова
            var rusSents = SplitIntoSentences(rusText);

            if (engSents.Count != rusSents.Count) return pairs;

            foreach (var (engSent, rusSent) in engSents.Zip(rusSents))
            {
                var engTokens = Prepare(engSent, true); // прекомпиляция перед токинизацией
                var rusTokens = Prepare(rusSent, false);

                // Разрешаем до 50% разницы в длине
                if (Math.Abs(engTokens.Count - rusTokens.Count) > Math.Max(engTokens.Count, rusTokens.Count) * 0.5)
                    continue;

                int j = 0;
                for (int i = 0; i < engTokens.Count; i++)
                {
                    string eng = engTokens[i];
                    if (_stopWords.IsStopWord(eng)) continue;

                    // Пропускаем стоп-слова в русском иначе будут is, the и тд, а нам такое не нада
                    while (j < rusTokens.Count && _stopWords.IsRussianStopWord(rusTokens[j]))
                        j++;

                    if (j >= rusTokens.Count) break;

                    string rus = rusTokens[j++];

                    if (rus.Length < 3 || !Regex.IsMatch(rus, @"^[а-яё]+$")) continue; // 

                    string lemma = _morph.NormalizeRussianWord(rus);

                    if (!pairs.ContainsKey(eng))
                        pairs[eng] = lemma;
                }
            }

            // Частотная проверка (разница не более 1)
            var engAll = Prepare(engText, true);
            var rusAllNorm = Prepare(rusText, false).Select(_morph.NormalizeRussianWord).ToList();

            var engFreq = engAll.GroupBy(x => x).ToDictionary(g => g.Key, g => g.Count());
            var rusFreq = rusAllNorm.GroupBy(x => x).ToDictionary(g => g.Key, g => g.Count());

            var valid = new Dictionary<string, string>();
            foreach (var kvp in pairs)
            {
                int e = engFreq.GetValueOrDefault(kvp.Key, 0);
                int r = rusFreq.GetValueOrDefault(kvp.Value, 0);
                if (Math.Abs(e - r) <= 1)
                    valid[kvp.Key] = kvp.Value;
            }

            return valid.Count >= 5 ? valid : new Dictionary<string, string>();
        }

        private List<string> SplitIntoSentences(string text) =>
            Regex.Split(text, @"[.!?]+")
                 .Select(s => s.Trim())
                 .Where(s => !string.IsNullOrWhiteSpace(s))
                 .ToList();

        private List<string> Prepare(string text, bool isEnglish)
        {
            return Regex.Matches(text, @"\b\w+\b")
                .Cast<Match>()
                .Select(m => m.Value.ToLowerInvariant())
                .Where(w => w.Length >= 3)
                .Where(w => isEnglish ? !_stopWords.IsStopWord(w) : !_stopWords.IsRussianStopWord(w))
                .ToList();
        }
    }
}

using System.Text;
using System.Text.RegularExpressions;
using WpfApp1.Models;
using System.Linq;
using System.Threading.Tasks;

namespace WpfApp1.Services
{
    public class TranslationService
    {
        private readonly DatabaseService _databaseService;
        private readonly MorphologyService _morphologyService = new();
        private readonly StopWordsService _stopWordsService = new();
        private readonly SimpleAlignmentService _alignmentService = new();

        public TranslationService(DatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        public List<string> ExtractWords(string text)
        {
            return Regex.Matches(text, @"\b[a-zA-Z]+\b")
                .Cast<Match>()
                .Select(m => m.Value.ToLower())
                .Where(w => w.Length > 2)
                .Distinct()
                .ToList();
        }

        // Метод перевода с игнором стоп слов
        public async Task<string> TranslateWordByWordAsync(string englishText)
        {
            if (string.IsNullOrWhiteSpace(englishText))
                return englishText;

            var result = new StringBuilder();
            var tokens = Regex.Matches(englishText, @"(\b\w+\b|[^\w\s]|\s+)");
            string previousRussianWord = ""; // для согласования прилагательных

            foreach (Match match in tokens)
            {
                string token = match.Value;

                // Если это не слово (пробел, пунктуация) — оставляем как есть
                if (!Regex.IsMatch(token, @"^\w+$"))
                {
                    result.Append(token);
                    continue;
                }

                string lowerToken = token.ToLowerInvariant();

                // Если это английское стоп-слово — просто пропускаем (не пишем ничего!)
                if (_stopWordsService.IsStopWord(lowerToken))
                {
                    // Специально для "a/an/the" — не ставим пробел перед ними ничего
                    continue;
                }

                
                var pair = await _databaseService.GetWordPairAsync(lowerToken);

                if (pair != null && !string.IsNullOrWhiteSpace(pair.RussianWord))
                {
                    string translation = pair.RussianWord;

                    
                    if (_morphologyService.IsAdjective(translation) && !string.IsNullOrWhiteSpace(previousRussianWord))
                    {
                        translation = _morphologyService.AgreeWithContext(translation, previousRussianWord);
                    }

                    // Особый случай: предлоги "with", "in", "on" → творительный/предложный падеж // Нужно было для проверки перевода
                    if (previousRussianWord == "чай" && lowerToken == "with")
                    {
                        
                    }

                    // Восстанавливаем заглавную букву, если было
                    if (char.IsUpper(token[0]))
                        translation = char.ToUpper(translation[0]) + translation.Substring(1);

                    result.Append(translation);
                    previousRussianWord = pair.RussianWord;
                }
                else
                {
                    // Слово не найдено в словаре — оставляем как есть (но редко будет)
                    result.Append(token);
                    previousRussianWord = "";
                }
            }

            return result.ToString().Trim();
        }

        // Обучение — оставляем как было, но с нормализацией 
        public async Task<(int learnedCount, double qualityPercentage, bool isQualityAcceptable, int iterations)> LearnFromPairAsync(
            string originalText, string translatedText, double qualityThreshold = 0.7, int maxIterations = 5)
        {
            int totalLearnedCount = 0;
            double bestQuality = 0.0;
            int iterations = 0;
            var allLearnedPairs = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            for (iterations = 1; iterations <= maxIterations; iterations++)
            {
                var wordPairs = _alignmentService.AlignWords(originalText, translatedText);

                if (iterations > 1 && allLearnedPairs.Count > 0)
                {
                    foreach (var p in allLearnedPairs)
                        if (!wordPairs.ContainsKey(p.Key))
                            wordPairs[p.Key] = p.Value;
                }

                if (wordPairs.Count == 0) continue;

                var originalWords = ExtractWords(originalText);
                var filtered = _stopWordsService.FilterStopWords(originalWords, isEnglish: true);
                int totalWords = filtered.Count;

                var validPairs = new List<(string english, string russian)>();
                var seen = new HashSet<string>();

                foreach (var kvp in wordPairs)
                {
                    string eng = kvp.Key;
                    string rus = kvp.Value;

                    if (seen.Contains(eng)) continue;
                    seen.Add(eng);

                    if (eng.Length >= 3 && rus.Length >= 3 &&
                        Regex.IsMatch(eng, @"^[a-z]+$") &&
                        Regex.IsMatch(rus, @"^[а-яё]+$"))
                    {
                        validPairs.Add((eng, rus));
                    }
                }

                double quality = totalWords > 0 ? (double)validPairs.Count / totalWords : 0;

                if (quality > bestQuality)
                {
                    bestQuality = quality;
                    totalLearnedCount = validPairs.Count;
                }

                // производится нормализация перед сохранением, без этой части будет сохранять криво, и чаще всего путая буквы (хотя с этим всё равно такое остаётся)
                foreach (var p in validPairs)
                {
                    string normalized = _morphologyService.NormalizeRussianWord(p.russian);
                    await _databaseService.AddOrUpdateWordPairAsync(p.english, normalized, quality);
                    allLearnedPairs[p.english] = normalized;
                }

                if (quality >= qualityThreshold)
                    return (totalLearnedCount, quality * 100, true, iterations);
            }

            return (totalLearnedCount, bestQuality * 100, false, iterations);
        }
    }
}

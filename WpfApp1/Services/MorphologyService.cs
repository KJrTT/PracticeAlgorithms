using System;
using System.Collections.Generic;
using System.Linq;

namespace WpfApp1.Services
{
    public class MorphologyService
    {
        // Исключения, которые нельзя обработать правилами
        private static readonly Dictionary<string, string> Exceptions = new(StringComparer.OrdinalIgnoreCase)
        {
            // прилагательные → муж.р. им.п.
            {"красивая", "красивый"}, {"красивое", "красивый"}, {"красивые", "красивый"},
            {"большая", "большой"}, {"большое", "большой"}, {"большие", "большой"},
            {"чистая", "чистый"}, {"чистое", "чистый"}, {"чистые", "чистый"},
            {"белая", "белый"}, {"белое", "белый"}, {"белые", "белый"},
            {"вкусная", "вкусный"}, {"вкусное", "вкусный"}, {"вкусные", "вкусный"},
            {"моя", "мой"}, {"твоя", "твой"}, {"наша", "наш"},

            // существительные
            {"столы", "стол"}, {"стулья", "стул"}, {"тарелок", "тарелка"}, {"чашек", "чашка"},
            {"печеньем", "печенье"}, {"мамы", "мама"}, {"книги", "книга"}, {"двери", "дверь"},

            // глаголы
            {"готовит", "готовить"}, {"готовлю", "готовить"}, {"готовил", "готовить"},
            {"помогает", "помогать"}, {"нравится", "нравиться"}, {"едим", "есть"}, {"пьем", "пить"}, {"пьём", "пить"}
        };

        public string NormalizeRussianWord(string word)
        {
            if (string.IsNullOrWhiteSpace(word)) return word;

            string w = word.ToLowerInvariant();

            if (Exceptions.TryGetValue(w, out var lemma))
                return lemma;

            // Прилагательные → муж.р. им.п.
            if (w.EndsWith("ая") || w.EndsWith("яя")) return w[..^2] + "ый";
            if (w.EndsWith("ое") || w.EndsWith("ее")) return w[..^2] + "ый";
            if (w.EndsWith("ые") || w.EndsWith("ие")) return w[..^2] + "ый";

            // Существительные мн.ч. → ед.ч.
            if (w.EndsWith("ы") || w.EndsWith("и")) return w[..^1];
            if (w.EndsWith("ов") || w.EndsWith("ев") || w.EndsWith("ей")) return w[..^2];

            // Творительный -ем → -ье / -е
            if (w.EndsWith("ем") && w.Length > 4) return w[..^2] + "е";

            // Глаголы
            var endings = new[] { "ю", "ешь", "ет", "ем", "ете", "ут", "ют", "л", "ла", "ло", "ли" };
            foreach (var e in endings)
                if (w.EndsWith(e))
                    return w[..^e.Length] + "ть";

            return w;
        }
        // Прилагательные, но работает криво
        public bool IsAdjective(string word)
        {
            if (string.IsNullOrWhiteSpace(word)) return false;
            string w = word.ToLowerInvariant();
            return w.EndsWith("ый") || w.EndsWith("ий") || w.EndsWith("ой") ||
                   w.EndsWith("ая") || w.EndsWith("ое") || w.EndsWith("ые");
        }

        // Согласование прилагательного с существительным 
        public string AgreeWithContext(string adjectiveLemma, string nounLemma)
        {
            if (string.IsNullOrWhiteSpace(adjectiveLemma) || string.IsNullOrWhiteSpace(nounLemma))
                return adjectiveLemma;

            bool female = nounLemma.EndsWith("а") || nounLemma.EndsWith("я") ||
                          new[] { "мама", "кухня", "тарелка", "чашка", "еда", "ночь", "дверь", "книга" }.Contains(nounLemma);

            bool plural = nounLemma.EndsWith("ы") || nounLemma.EndsWith("и") || nounLemma.EndsWith("а") && nounLemma.Length > 4;

            string adj = adjectiveLemma.ToLowerInvariant();

            if (plural)
                adj = adj.EndsWith("ый") ? adj[..^2] + "ые" : adj[..^2] + "ие";
            else if (female)
                adj = adj.EndsWith("ый") || adj.EndsWith("ий") ? adj[..^2] + "ая" : adj;
            else
                adj = adj.EndsWith("ый") ? adj : adj[..^2] + "ый";

            // Восстанавливаем регистр
            if (!string.IsNullOrEmpty(adjectiveLemma) && char.IsUpper(adjectiveLemma[0]))
                adj = char.ToUpper(adj[0]) + adj.Substring(1);

            return adj;
        }
    }
}

namespace WpfApp1.Services
{
    public class StopWordsService
    {
        
        private readonly HashSet<string> _englishStopWords = new()
        {
            "a", "an", "the", "in", "on", "at", "to", "for", "of", "with", "by", "from", "into", "onto", "upon", "over", "under", "above", "below", "between", "among", "through", "during", "before", "after", "since", "until", "while",
            "and", "or", "but", "nor", "so", "yet", "as", "if", "than", "that", "which", "who", "whom", "whose", "where", "when", "why", "how",
            "i", "you", "he", "she", "it", "we", "they", "this", "that", "these", "those",
            "is", "are", "was", "were", "be", "been", "being", "have", "has", "had", "do", "does", "did", "will", "would", "could", "should", "may", "might", "must", "can",
            "not", "no", "yes", "all", "each", "every", "some", "any", "many", "much", "more", "most", "few", "little", "other", "another", "one", "two", "three", "very", "there"  
        };

        
        private readonly HashSet<string> _russianStopWords = new()
        {
            
            "в", "на", "из", "с", "у", "к", "о", "от", "по", "для", "до", "при", "про", "без", "через", "за", "под", "над", "между", "перед", "после", "во", "со", "об",
            
            "и", "а", "но", "да", "или", "что", "как", "когда", "где", "почему", "если", "чтобы", "потому", "однако", "затем",
            
            "не", "ни", "же", "ли", "бы", "был", "была", "было", "были", "есть", "нет", "да", "это", "тот", "эта", "эти", "мой", "твой", "наш", "ваш", "их",
            
            "очень", "там", "здесь", "тогда", "теперь", "всегда", "никогда", "часто", "редко"
        };

        
        public bool IsStopWord(string word)
        {
            if (string.IsNullOrWhiteSpace(word)) return false;
            return _englishStopWords.Contains(word.ToLower());
        }

        
        public bool IsRussianStopWord(string word)
        {
            if (string.IsNullOrWhiteSpace(word)) return false;
            return _russianStopWords.Contains(word.ToLower());
        }

        
        public List<string> FilterStopWords(List<string> words, bool isEnglish)
        {
            return words.Where(w => isEnglish ? !IsStopWord(w) : !IsRussianStopWord(w)).ToList();
        }

        
        public bool ShouldTranslate(string word, bool isEnglish)
        {
            return isEnglish ? !IsStopWord(word) : !IsRussianStopWord(word);
        }
    }
}

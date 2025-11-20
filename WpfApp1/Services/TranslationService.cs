using System.Text;
using System.Text.RegularExpressions;
using WpfApp1.Models;

namespace WpfApp1.Services
{
    public class TranslationService
    {
        private readonly DatabaseService _databaseService;
        private readonly WordAlignmentService _alignmentService;

        public TranslationService(DatabaseService databaseService)
        {
            _databaseService = databaseService;
            _alignmentService = new WordAlignmentService();
        }

        
        public List<string> ExtractWords(string text)
        {
            
            var words = Regex.Matches(text, @"\b[a-zA-Z]+\b")
                .Cast<Match>()
                .Select(m => m.Value.ToLower())
                .Where(w => w.Length > 2) 
                .Distinct()
                .ToList();

            return words;
        }

        
        public async Task<string> TranslateTextAsync(string englishText)
        {
            var words = Regex.Matches(englishText, @"\b\w+\b")
                .Cast<Match>()
                .Select(m => m.Value)
                .ToList();

            var translatedWords = new List<string>();

            foreach (var word in words)
            {
                var lowerWord = word.ToLower();
                var wordPair = await _databaseService.GetWordPairAsync(lowerWord);

                if (wordPair != null)
                {
                    
                    translatedWords.Add(wordPair.RussianWord);
                    
                    await _databaseService.AddOrUpdateWordPairAsync(
                        wordPair.EnglishWord, 
                        wordPair.RussianWord, 
                        wordPair.Confidence);
                }
                else
                {
                    
                    translatedWords.Add(word);
                }
            }

            
            return string.Join(" ", translatedWords);
        }

        
        public async Task<int> LearnFromPairAsync(string originalText, string translatedText)
        {
            
            var wordPairs = _alignmentService.AlignWordsAdvanced(originalText, translatedText);
            
            int learnedCount = 0;
            foreach (var pair in wordPairs)
            {
                var englishWord = pair.Key;
                var russianWord = pair.Value;
                
                
                if (englishWord.Length >= 3 && russianWord.Length >= 3)
                {
                    
                    if (Regex.IsMatch(englishWord, @"^[a-z]+$") && Regex.IsMatch(russianWord, @"^[а-яё]+$"))
                    {
                        await _databaseService.AddOrUpdateWordPairAsync(englishWord, russianWord, 0.8);
                        learnedCount++;
                    }
                }
            }
            
            return learnedCount; 
        }

     
        public async Task LearnFromTextAsync(string englishText, string? fileName = null)
        {
            var words = ExtractWords(englishText);

            foreach (var word in words)
            {
                
                await _databaseService.AddLearnedTermAsync(word, englishText);

                
                var existing = await _databaseService.GetWordPairAsync(word);
                if (existing != null)
                {
                    await _databaseService.AddOrUpdateWordPairAsync(
                        existing.EnglishWord, 
                        existing.RussianWord, 
                        existing.Confidence);
                }
            }
        }

        
        public async Task<string> TranslateWordByWordAsync(string englishText)
        {
            if (string.IsNullOrWhiteSpace(englishText))
            {
                return englishText;
            }

            var result = new StringBuilder();
            var matches = Regex.Matches(englishText, @"(\b\w+\b|[^\w\s]+|\s+)");

            foreach (Match match in matches)
            {
                var token = match.Value;
                
                if (Regex.IsMatch(token, @"^\w+$")) 
                {
                    var lowerWord = token.ToLower();
                    var wordPair = await _databaseService.GetWordPairAsync(lowerWord);

                    if (wordPair != null && !string.IsNullOrEmpty(wordPair.RussianWord))
                    {
                        
                        string translation = wordPair.RussianWord;
                        
                        if (char.IsUpper(token[0]) && translation.Length > 0)
                        {
                            if (translation.Length > 1)
                            {
                                translation = char.ToUpper(translation[0]) + translation.Substring(1);
                            }
                            else
                            {
                                translation = char.ToUpper(translation[0]).ToString();
                            }
                        }
                        
                        result.Append(translation);

                        
                        await _databaseService.AddOrUpdateWordPairAsync(
                            wordPair.EnglishWord, 
                            wordPair.RussianWord, 
                            wordPair.Confidence);
                    }
                    else
                    {
                        
                        result.Append(token);
                    }
                }
                else 
                {
                    result.Append(token);
                }
            }

            return result.ToString();
        }
    }
}



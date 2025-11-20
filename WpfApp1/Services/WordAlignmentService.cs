using System.Text.RegularExpressions;

namespace WpfApp1.Services
{
    
    public class WordAlignmentService
    {
       
        private List<(string word, int position)> ExtractWordsWithPositions(string text)
        {
            var words = new List<(string word, int position)>();
            var matches = Regex.Matches(text, @"\b\w+\b");
            foreach (Match match in matches)
            {
                words.Add((match.Value.ToLower(), match.Index));
            }
            
            return words;
        }

        
        private List<string> SplitIntoSentences(string text)
        {
           
            var sentences = Regex.Split(text, @"[.!?]+\s*")
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Select(s => s.Trim())
                .ToList();
            
            return sentences;
        }

        
        public Dictionary<string, List<string>> AlignWords(string originalText, string translatedText)
        {
            var wordPairs = new Dictionary<string, List<string>>();
            
            
            var originalSentences = SplitIntoSentences(originalText);
            var translatedSentences = SplitIntoSentences(translatedText);
            
            
            if (originalSentences.Count != translatedSentences.Count)
            {
                return AlignWordsByFrequency(originalText, translatedText);
            }
            
            
            for (int i = 0; i < Math.Min(originalSentences.Count, translatedSentences.Count); i++)
            {
                var origSent = originalSentences[i];
                var transSent = translatedSentences[i];
                
                var pairs = AlignWordsInSentence(origSent, transSent);
                
                foreach (var pair in pairs)
                {
                    if (!wordPairs.ContainsKey(pair.Key))
                    {
                        wordPairs[pair.Key] = new List<string>();
                    }
                    
                    if (!wordPairs[pair.Key].Contains(pair.Value))
                    {
                        wordPairs[pair.Key].Add(pair.Value);
                    }
                }
            }
            
            return wordPairs;
        }

        
        private Dictionary<string, string> AlignWordsInSentence(string original, string translated)
        {
            var pairs = new Dictionary<string, string>();
            
            var origWords = ExtractWordsWithPositions(original);
            var transWords = ExtractWordsWithPositions(translated);
            
            
            for (int i = 0; i < origWords.Count; i++)
            {
                var origWord = origWords[i];
                
                
                double origRelativePos = origWords.Count > 0 ? (double)i / origWords.Count : 0;
                
                
                int bestMatchIndex = -1;
                double minDistance = double.MaxValue;
                
                for (int j = 0; j < transWords.Count; j++)
                {
                    double transRelativePos = transWords.Count > 0 ? (double)j / transWords.Count : 0;
                    double distance = Math.Abs(origRelativePos - transRelativePos);
                    
                    if (distance < minDistance)
                    {
                        minDistance = distance;
                        bestMatchIndex = j;
                    }
                }
                
                if (bestMatchIndex >= 0 && bestMatchIndex < transWords.Count)
                {
                    var transWord = transWords[bestMatchIndex];
                    
                    
                    if (!pairs.ContainsKey(origWord.word))
                    {
                        pairs[origWord.word] = transWord.word;
                    }
                }
            }
            
            return pairs;
        }

        
        private Dictionary<string, List<string>> AlignWordsByFrequency(string originalText, string translatedText)
        {
            var wordPairs = new Dictionary<string, List<string>>();
            
            var origWords = ExtractWordsWithPositions(originalText).Select(w => w.word).ToList();
            var transWords = ExtractWordsWithPositions(translatedText).Select(w => w.word).ToList();
            
            
            var origFreq = origWords.GroupBy(w => w).ToDictionary(g => g.Key, g => g.Count());
            var transFreq = transWords.GroupBy(w => w).ToDictionary(g => g.Key, g => g.Count());
            
            
            var sortedOrig = origFreq.OrderByDescending(kvp => kvp.Value).ToList();
            var sortedTrans = transFreq.OrderByDescending(kvp => kvp.Value).ToList();
            
            
            for (int i = 0; i < Math.Min(sortedOrig.Count, sortedTrans.Count); i++)
            {
                var origWord = sortedOrig[i].Key;
                var transWord = sortedTrans[i].Key;
                
                if (!wordPairs.ContainsKey(origWord))
                {
                    wordPairs[origWord] = new List<string>();
                }
                
                if (!wordPairs[origWord].Contains(transWord))
                {
                    wordPairs[origWord].Add(transWord);
                }
            }
            
            return wordPairs;
        }

        
        public Dictionary<string, string> AlignWordsAdvanced(string originalText, string translatedText)
        {
            var wordPairs = new Dictionary<string, string>();
            
            
            var originalSentences = SplitIntoSentences(originalText);
            var translatedSentences = SplitIntoSentences(translatedText);
            
            
            if (originalSentences.Count == translatedSentences.Count && originalSentences.Count > 0)
            {
                for (int s = 0; s < originalSentences.Count; s++)
                {
                    var origSent = originalSentences[s];
                    var transSent = translatedSentences[s];
                    
                    var sentencePairs = AlignWordsInSentenceImproved(origSent, transSent);
                    
                    
                    foreach (var pair in sentencePairs)
                    {
                        if (!wordPairs.ContainsKey(pair.Key))
                        {
                            wordPairs[pair.Key] = pair.Value;
                        }
                        else
                        {
                            
                        }
                    }
                }
            }
            else
            {
                
                wordPairs = AlignWordsByContext(originalText, translatedText);
            }
            
            return wordPairs;
        }

        
        private Dictionary<string, string> AlignWordsInSentenceImproved(string original, string translated)
        {
            var pairs = new Dictionary<string, string>();
            
            
            var origWords = ExtractWordsWithPositions(original);
            var transWords = ExtractWordsWithPositions(translated);
            
            
            var origWordsFiltered = origWords.Where(w => w.word.Length >= 3).ToList();
            var transWordsFiltered = transWords.Where(w => w.word.Length >= 3).ToList();
            
            if (origWordsFiltered.Count == 0 || transWordsFiltered.Count == 0)
            {
                return pairs;
            }
            
            
            var scores = new Dictionary<(string orig, string trans), double>();
            
            for (int i = 0; i < origWordsFiltered.Count; i++)
            {
                for (int j = 0; j < transWordsFiltered.Count; j++)
                {
                    var origWord = origWordsFiltered[i].word;
                    var transWord = transWordsFiltered[j].word;
                    
                    
                    double origPos = (double)i / origWordsFiltered.Count;
                    double transPos = (double)j / transWordsFiltered.Count;
                    double positionScore = 1.0 - Math.Abs(origPos - transPos);
                    
                    
                    double lengthBonus = Math.Min(origWord.Length, transWord.Length) / 10.0;
                    lengthBonus = Math.Min(lengthBonus, 0.5); 
                    
                    
                    double score = positionScore * 0.8 + lengthBonus * 0.2;
                    
                    scores[(origWord, transWord)] = score;
                }
            }
            
            
            var usedTrans = new HashSet<string>();
            var sortedScores = scores.OrderByDescending(kvp => kvp.Value).ToList();
            
            foreach (var scoreEntry in sortedScores)
            {
                var origWord = scoreEntry.Key.orig;
                var transWord = scoreEntry.Key.trans;
                
                if (!pairs.ContainsKey(origWord) && !usedTrans.Contains(transWord) && scoreEntry.Value > 0.4)
                {
                    pairs[origWord] = transWord;
                    usedTrans.Add(transWord);
                }
            }
            
            return pairs;
        }

        
        private Dictionary<string, string> AlignWordsByContext(string originalText, string translatedText)
        {
            var wordPairs = new Dictionary<string, string>();
            
             
            var origWords = Regex.Matches(originalText, @"\b\w+\b")
                .Cast<Match>()
                .Select(m => m.Value.ToLower())
                .Where(w => w.Length >= 3) 
                .ToList();
            
            var transWords = Regex.Matches(translatedText, @"\b\w+\b")
                .Cast<Match>()
                .Select(m => m.Value.ToLower())
                .Where(w => w.Length >= 3)
                .ToList();
            
            if (origWords.Count == 0 || transWords.Count == 0)
            {
                return wordPairs;
            }
            
            
            var origFreq = origWords.GroupBy(w => w).ToDictionary(g => g.Key, g => g.Count());
            var transFreq = transWords.GroupBy(w => w).ToDictionary(g => g.Key, g => g.Count());
            
            
            var sortedOrig = origFreq.OrderByDescending(kvp => kvp.Value).ToList();
            var sortedTrans = transFreq.OrderByDescending(kvp => kvp.Value).ToList();
            
            
            var usedTrans = new HashSet<string>();
            
            foreach (var origEntry in sortedOrig)
            {
                var origWord = origEntry.Key;
                var origCount = origEntry.Value;
                
               
                var bestMatch = sortedTrans
                    .Where(t => !usedTrans.Contains(t.Key) && Math.Abs(t.Value - origCount) <= 2)
                    .FirstOrDefault();
                
                if (bestMatch.Key != null)
                {
                    wordPairs[origWord] = bestMatch.Key;
                    usedTrans.Add(bestMatch.Key);
                }
            }
            
            return wordPairs;
        }
    }
}


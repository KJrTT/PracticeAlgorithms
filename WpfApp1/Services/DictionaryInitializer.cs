namespace WpfApp1.Services
{
    
    public class DictionaryInitializer
    {
        private readonly DatabaseService _databaseService;

        public DictionaryInitializer(DatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        // Основной словарик
        public async Task InitializeBasicDictionaryAsync()
        {
            var basicTranslations = new Dictionary<string, string>
            {
                { "the", " " }, 
                { "a", "a" },
                { "an", "an" },
                { "is", "есть" },
                { "are", "есть" },
                { "was", "был" },
                { "were", "были" },
                { "be", "быть" },
                { "been", "был" },
                { "have", "иметь" },
                { "has", "имеет" },
                { "had", "имел" },
                { "do", "делать" },
                { "does", "делает" },
                { "did", "сделал" },
                { "will", "будет" },
                { "would", "бы" },
                { "can", "может" },
                { "could", "мог" },
                { "should", "должен" },
                { "may", "может" },
                { "might", "может" },
                { "must", "должен" },
                { "this", "этот" },
                { "that", "тот" },
                { "these", "эти" },
                { "those", "те" },
                { "i", "я" },
                { "you", "ты" },
                { "he", "он" },
                { "she", "она" },
                { "it", "оно" },
                { "we", "мы" },
                { "they", "они" },
                { "what", "что" },
                { "who", "кто" },
                { "where", "где" },
                { "when", "когда" },
                { "why", "почему" },
                { "how", "как" },
                { "and", "и" },
                { "or", "или" },
                { "but", "но" },
                { "not", "не" },
                { "no", "нет" },
                { "yes", "да" },
                { "hello", "привет" },
                { "world", "мир" },
                { "good", "хороший" },
                { "bad", "плохой" },
                { "big", "большой" },
                { "small", "маленький" },
                { "new", "новый" },
                { "old", "старый" },
                { "time", "время" },
                { "day", "день" },
                { "night", "ночь" },
                { "year", "год" },
                { "month", "месяц" },
                { "week", "неделя" },
                { "hour", "час" },
                { "minute", "минута" },
                { "second", "секунда" },
                { "In", "В" },
                { "in", "в" },
                { "of", " " },
                { "to", " " },
                { "an", " " },
                { "for", "для" },
                { "For", "Для" },
                { "With", "Вместе" },
                { "with", "вместе" },
                { "Into", "В" },
                { "into", "в" },
                { "another", "другой" },
                { "more", "большого" }
            };

            foreach (var translation in basicTranslations)
            {
                await _databaseService.AddOrUpdateWordPairAsync(
                    translation.Key, 
                    translation.Value, 
                    1.0);
            }
        }
    }
}


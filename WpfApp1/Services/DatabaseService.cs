using Microsoft.Data.SqlClient;
using WpfApp1.Models;
using System.Data;

namespace WpfApp1.Services
{
    public class DatabaseService
    {
        private readonly string _connectionString;

        public DatabaseService()
        {
            
            _connectionString = "Server=(localdb)\\mssqllocaldb;Database=Translate;Trusted_Connection=True;TrustServerCertificate=True;";
        }

        
        public async Task<WordPair?> GetWordPairAsync(string englishWord)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            var query = "SELECT Id, EnglishWord, RussianWord, Frequency, Confidence, CreatedDate, LastUsedDate " +
                       "FROM WordPairs WHERE EnglishWord = @EnglishWord";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@EnglishWord", englishWord);

            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new WordPair
                {
                    Id = reader.GetInt32(0),
                    EnglishWord = reader.GetString(1),
                    RussianWord = reader.GetString(2),
                    Frequency = reader.GetInt32(3),
                    Confidence = reader.GetDouble(4),
                    CreatedDate = reader.GetDateTime(5),
                    LastUsedDate = reader.IsDBNull(6) ? null : reader.GetDateTime(6)
                };
            }

            return null;
        }

        // Удаление всех пар слов из базы данных (для очистки неправильных пар) // Пока ещё используется
        public async Task ClearAllWordPairsAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            var query = "DELETE FROM WordPairs";
            using var command = new SqlCommand(query, connection);
            await command.ExecuteNonQueryAsync();
        }

        // Удаление конкретной пары слов
        public async Task DeleteWordPairAsync(string englishWord)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            var query = "DELETE FROM WordPairs WHERE EnglishWord = @EnglishWord";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@EnglishWord", englishWord);
            await command.ExecuteNonQueryAsync();
        }

        public async Task AddOrUpdateWordPairAsync(string englishWord, string russianWord, double confidence = 0.5)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            var existing = await GetWordPairAsync(englishWord);
            if (existing != null)
            {
                
                var query = "UPDATE WordPairs SET Frequency = Frequency + 1, LastUsedDate = GETDATE(), " +
                           "Confidence = @Confidence WHERE Id = @Id";
                using var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id", existing.Id);
                command.Parameters.AddWithValue("@Confidence", confidence);
                await command.ExecuteNonQueryAsync();
            }
            else
            {
                
                var query = "INSERT INTO WordPairs (EnglishWord, RussianWord, Frequency, Confidence, CreatedDate) " +
                           "VALUES (@EnglishWord, @RussianWord, 1, @Confidence, GETDATE())";
                using var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@EnglishWord", englishWord);
                command.Parameters.AddWithValue("@RussianWord", russianWord);
                command.Parameters.AddWithValue("@Confidence", confidence);
                await command.ExecuteNonQueryAsync();
            }
        }

        public async Task<List<WordPair>> GetAllWordPairsAsync()
        {
            var wordPairs = new List<WordPair>();
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            var query = "SELECT Id, EnglishWord, RussianWord, Frequency, Confidence, CreatedDate, LastUsedDate " +
                       "FROM WordPairs ORDER BY Frequency DESC";

            using var command = new SqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                wordPairs.Add(new WordPair
                {
                    Id = reader.GetInt32(0),
                    EnglishWord = reader.GetString(1),
                    RussianWord = reader.GetString(2),
                    Frequency = reader.GetInt32(3),
                    Confidence = reader.GetDouble(4),
                    CreatedDate = reader.GetDateTime(5),
                    LastUsedDate = reader.IsDBNull(6) ? null : reader.GetDateTime(6)
                });
            }

            return wordPairs;
        }

        
        public async Task SaveTranslationHistoryAsync(string originalText, string translatedText, string? fileName = null)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            var query = "INSERT INTO TranslationHistory (OriginalText, TranslatedText, ProcessedDate, FileName) " +
                       "VALUES (@OriginalText, @TranslatedText, GETDATE(), @FileName)";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@OriginalText", originalText);
            command.Parameters.AddWithValue("@TranslatedText", translatedText);
            command.Parameters.AddWithValue("@FileName", (object?)fileName ?? DBNull.Value);
            await command.ExecuteNonQueryAsync();
        }

        
        public async Task<bool> IsFileProcessedAsync(string filePath)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            var query = "SELECT COUNT(*) FROM ProcessedFiles WHERE FilePath = @FilePath";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@FilePath", filePath);

            var result = await command.ExecuteScalarAsync();
            var count = result != null ? (int)result : 0;
            return count > 0;
        }

        public async Task SaveProcessedFileAsync(string fileName, string filePath, int wordCount)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            var query = "IF NOT EXISTS (SELECT 1 FROM ProcessedFiles WHERE FilePath = @FilePath) " +
                       "INSERT INTO ProcessedFiles (FileName, FilePath, ProcessedDate, WordCount) " +
                       "VALUES (@FileName, @FilePath, GETDATE(), @WordCount)";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@FileName", fileName);
            command.Parameters.AddWithValue("@FilePath", filePath);
            command.Parameters.AddWithValue("@WordCount", wordCount);
            await command.ExecuteNonQueryAsync();
        }

        
        public async Task AddLearnedTermAsync(string englishTerm, string? context = null)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            var query = "IF NOT EXISTS (SELECT 1 FROM LearnedTerms WHERE EnglishTerm = @EnglishTerm) " +
                       "INSERT INTO LearnedTerms (EnglishTerm, Context, DiscoveredDate, IsTranslated) " +
                       "VALUES (@EnglishTerm, @Context, GETDATE(), 0)";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@EnglishTerm", englishTerm);
            command.Parameters.AddWithValue("@Context", (object?)context ?? DBNull.Value);
            await command.ExecuteNonQueryAsync();
        }

        public async Task<List<LearnedTerm>> GetUntranslatedTermsAsync()
        {
            var terms = new List<LearnedTerm>();
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            var query = "SELECT Id, EnglishTerm, Context, DiscoveredDate, IsTranslated, TranslationId " +
                       "FROM LearnedTerms WHERE IsTranslated = 0 ORDER BY DiscoveredDate";

            using var command = new SqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                terms.Add(new LearnedTerm
                {
                    Id = reader.GetInt32(0),
                    EnglishTerm = reader.GetString(1),
                    Context = reader.IsDBNull(2) ? null : reader.GetString(2),
                    DiscoveredDate = reader.GetDateTime(3),
                    IsTranslated = reader.GetBoolean(4),
                    TranslationId = reader.IsDBNull(5) ? null : reader.GetInt32(5)
                });
            }

            return terms;
        }
    }
}


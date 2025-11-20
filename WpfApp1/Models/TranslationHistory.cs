namespace WpfApp1.Models
{
    public class TranslationHistory
    {
        public int Id { get; set; }
        public string OriginalText { get; set; } = string.Empty;
        public string TranslatedText { get; set; } = string.Empty;
        public DateTime ProcessedDate { get; set; }
        public string? FileName { get; set; }
    }
}


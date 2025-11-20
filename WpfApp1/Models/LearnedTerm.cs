namespace WpfApp1.Models
{
    public class LearnedTerm
    {
        public int Id { get; set; }
        public string EnglishTerm { get; set; } = string.Empty;
        public string? Context { get; set; }
        public DateTime DiscoveredDate { get; set; }
        public bool IsTranslated { get; set; }
        public int? TranslationId { get; set; }
    }
}


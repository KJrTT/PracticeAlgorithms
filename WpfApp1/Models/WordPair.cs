namespace WpfApp1.Models
{
    public class WordPair
    {
        public int Id { get; set; }
        public string EnglishWord { get; set; } = string.Empty;
        public string RussianWord { get; set; } = string.Empty;
        public int Frequency { get; set; } = 1;
        public double Confidence { get; set; } = 0.5;
        public DateTime CreatedDate { get; set; }
        public DateTime? LastUsedDate { get; set; }
    }
}


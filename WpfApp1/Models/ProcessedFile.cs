namespace WpfApp1.Models
{
    public class ProcessedFile
    {
        public int Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public DateTime ProcessedDate { get; set; }
        public int WordCount { get; set; }
    }
}


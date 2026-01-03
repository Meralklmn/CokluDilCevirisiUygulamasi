namespace CokluDilSozlugu.Domain.Entities
{
    public class ExampleSentence
    {
        public int Id { get; set; }

        public int TranslationEntryId { get; set; }
        public TranslationEntry Translation { get; set; } = null!;

        public string SentenceSource { get; set; } = string.Empty; // Kaynak dil cümlesi
        public string SentenceTarget { get; set; } = string.Empty; // Hedef dil cümlesi
    }
}

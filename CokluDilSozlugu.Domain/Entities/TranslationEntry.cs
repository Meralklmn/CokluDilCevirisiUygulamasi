using System.Collections.Generic;

namespace CokluDilSozlugu.Domain.Entities
{
    public class TranslationEntry
    {
        public int Id { get; set; }

        public int SourceWordId { get; set; }
        public WordEntry SourceWord { get; set; } = null!;

        public int TargetWordId { get; set; }
        public WordEntry TargetWord { get; set; } = null!;

        public string Description { get; set; } = string.Empty;
        public int Priority { get; set; } = 1;

        public ICollection<ExampleSentence> ExampleSentences { get; set; }
            = new List<ExampleSentence>();
    }
}

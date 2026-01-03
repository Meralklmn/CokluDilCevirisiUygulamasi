using System;
using System.Collections.Generic;

namespace CokluDilSozlugu.Domain.Entities
{
    public class WordEntry
    {
        public int Id { get; set; }

        public string Text { get; set; } = string.Empty;

        public int LanguageId { get; set; }
        public Language Language { get; set; } = null!;

        public string PartOfSpeech { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<TranslationEntry> SourceTranslations { get; set; }
            = new List<TranslationEntry>();

        public ICollection<TranslationEntry> TargetTranslations { get; set; }
            = new List<TranslationEntry>();
    }
}


using System;
using System.Collections.Generic;

namespace CokluDilSozlugu.Domain.Entities
{
    public class Language
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty; // "tr", "en"
        public string DisplayName { get; set; } = string.Empty; // "Türkçe", "English"

        public ICollection<WordEntry> Words { get; set; } = new List<WordEntry>();
    }

    public class WordEntry
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public int LanguageId { get; set; }
        public Language Language { get; set; } = null!;

        public string PartOfSpeech { get; set; } = string.Empty; // isim, fiil vs.
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<TranslationEntry> SourceTranslations { get; set; } = new List<TranslationEntry>();
        public ICollection<TranslationEntry> TargetTranslations { get; set; } = new List<TranslationEntry>();
    }

    public class TranslationEntry
    {
        public int Id { get; set; }

        public int SourceWordId { get; set; }
        public WordEntry SourceWord { get; set; } = null!;

        public int TargetWordId { get; set; }
        public WordEntry TargetWord { get; set; } = null!;

        public string Description { get; set; } = string.Empty;
        public int Priority { get; set; }

        public ICollection<ExampleSentence> ExampleSentences { get; set; } = new List<ExampleSentence>();
    }

    public class ExampleSentence
    {
        public int Id { get; set; }

        public int TranslationEntryId { get; set; }
        public TranslationEntry Translation { get; set; } = null!;

        public string SentenceSource { get; set; } = string.Empty; // Kaynak dil cümlesi
        public string SentenceTarget { get; set; } = string.Empty; // Hedef dil cümlesi
    }
}
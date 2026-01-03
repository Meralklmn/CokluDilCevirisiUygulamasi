using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using CokluDilSozlugu.Domain.Entities;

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
        public DateTime CreatedAt { get; set; }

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

        // Metin alanlarý için boþ string atýyoruz
        public string SentenceSource { get; set; } = string.Empty;
        public string SentenceTarget { get; set; } = string.Empty;
    }
}

namespace CokluDilSozlugu.Infrastructure.Persistence
{
    public class DictionaryDbContext : DbContext
    {
        public DbSet<Language> Languages { get; set; } = null!;
        public DbSet<WordEntry> Words { get; set; } = null!;
        public DbSet<TranslationEntry> Translations { get; set; } = null!;
        public DbSet<ExampleSentence> ExampleSentences { get; set; } = null!;

        public DictionaryDbContext(DbContextOptions<DictionaryDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Language>()
                .HasMany(l => l.Words)
                .WithOne(w => w.Language)
                .HasForeignKey(w => w.LanguageId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<WordEntry>()
                .HasMany(w => w.SourceTranslations)
                .WithOne(t => t.SourceWord)
                .HasForeignKey(t => t.SourceWordId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<WordEntry>()
                .HasMany(w => w.TargetTranslations)
                .WithOne(t => t.TargetWord)
                .HasForeignKey(t => t.TargetWordId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TranslationEntry>()
                .HasMany(t => t.ExampleSentences)
                .WithOne(es => es.Translation)
                .HasForeignKey(es => es.TranslationEntryId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
using CokluDilSozlugu.Domain.Entities;
using Microsoft.EntityFrameworkCore;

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

            modelBuilder.Entity<WordEntry>()
                .HasIndex(w => new { w.Text, w.LanguageId });

            modelBuilder.Entity<WordEntry>()
                .HasOne(w => w.Language)
                .WithMany(l => l.Words)
                .HasForeignKey(w => w.LanguageId);

            modelBuilder.Entity<TranslationEntry>()
                .HasOne(t => t.SourceWord)
                .WithMany(w => w.SourceTranslations)
                .HasForeignKey(t => t.SourceWordId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TranslationEntry>()
                .HasOne(t => t.TargetWord)
                .WithMany(w => w.TargetTranslations)
                .HasForeignKey(t => t.TargetWordId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ExampleSentence>()
                .HasOne(e => e.Translation)
                .WithMany(t => t.ExampleSentences)
                .HasForeignKey(e => e.TranslationEntryId);
        }
    }
}

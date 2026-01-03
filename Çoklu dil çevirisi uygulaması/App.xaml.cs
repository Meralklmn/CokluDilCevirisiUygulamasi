using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using CokluDilSozlugu.Infrastructure.Persistence;
using CokluDilSozlugu.Infrastructure.Repositories;
using CokluDilSozlugu.Application.Services;
using CokluDilSozlugu.Application.Interfaces;
using Çoklu_dil_çevirisi_uygulaması.ViewModels;
using CokluDilSozlugu.Domain.Entities;
using CokluDilSozlugu.Infrastructure.Services;

namespace Çoklu_dil_çevirisi_uygulaması
{
    public partial class App : Application
    {
        public static MainViewModel MainVM { get; private set; }

        public App()
        {
            InitializeComponent();

            var options = new DbContextOptionsBuilder<DictionaryDbContext>()
                .UseSqlite("Data Source=dictionary.db")
                .Options;

            var db = new DictionaryDbContext(options);
            db.Database.EnsureCreated();

            SeedData(db);

            ILanguageRepository langRepo = new LanguageRepository(db);
            IWordRepository wordRepo = new WordRepository(db);
            ITranslationRepository transRepo = new TranslationRepository(db);

            string googleApiKey = ReadGoogleApiKey();

            IOnlineTranslationService onlineService =
                new GoogleTranslationService(googleApiKey);

            ITranslationService translationService =
                new TranslationService(wordRepo, transRepo, langRepo, onlineService);

            MainVM = new MainViewModel(langRepo, translationService);
        }

        private static string ReadGoogleApiKey()
        {
            try
            {
                var path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
                if (!File.Exists(path))
                    return string.Empty;

                var json = File.ReadAllText(path);
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;

                if (root.TryGetProperty("GoogleApiKey", out var keyElement))
                {
                    return keyElement.GetString() ?? string.Empty;
                }

                return string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }

        private static void SeedData(DictionaryDbContext db)
        {
            if (db.Languages.Any())
                return;

            var turkish = new Language { Code = "tr", DisplayName = "Türkçe" };
            var english = new Language { Code = "en", DisplayName = "English" };

            db.Languages.AddRange(turkish, english);
            db.SaveChanges();
        }
    }
}

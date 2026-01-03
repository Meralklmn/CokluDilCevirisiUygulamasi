using CokluDilSozlugu.Domain.Entities;

namespace Çoklu_dil_çevirisi_uygulaması.ViewModels
{
    public class TranslationViewModel
    {
        public TranslationEntry Translation { get; }

        public string TargetLanguage => Translation.TargetWord?.Language?.DisplayName ?? "";
        public string TargetWord => Translation.TargetWord?.Text ?? "";
        public string Description => Translation.Description;

        public TranslationViewModel(TranslationEntry entry)
        {
            Translation = entry;
        }
    }
}

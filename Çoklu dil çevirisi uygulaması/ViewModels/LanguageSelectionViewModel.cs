using CokluDilSozlugu.Domain.Entities;

namespace Çoklu_dil_çevirisi_uygulaması.ViewModels
{
    public class LanguageSelectionViewModel : BaseViewModel
    {
        public Language Language { get; }

        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set { _isSelected = value; OnPropertyChanged(); }
        }

        public LanguageSelectionViewModel(Language language)
        {
            Language = language;
        }
    }
}

using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CokluDilSozlugu.Application.Interfaces;
using CokluDilSozlugu.Domain.Entities;

namespace Çoklu_dil_çevirisi_uygulaması.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly ILanguageRepository _languageRepo;
        private readonly ITranslationService _translationService;

        public ObservableCollection<Language> Languages { get; } = new();
        public ObservableCollection<LanguageSelectionViewModel> TargetLanguages { get; } = new();
        public ObservableCollection<TranslationViewModel> Results { get; } = new();

        private Language? _selectedSourceLanguage;
        public Language? SelectedSourceLanguage
        {
            get => _selectedSourceLanguage;
            set { _selectedSourceLanguage = value; OnPropertyChanged(); }
        }

        private string _searchText = string.Empty;
        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(); }
        }

        public RelayCommand TranslateCommand { get; }

        public MainViewModel(ILanguageRepository languageRepo,
                             ITranslationService translationService)
        {
            _languageRepo = languageRepo;
            _translationService = translationService;

            TranslateCommand = new RelayCommand(async _ => await TranslateAsync());

            LoadLanguages();
        }

        private async void LoadLanguages()
        {
            var langs = await _languageRepo.GetAllAsync();

            Languages.Clear();
            TargetLanguages.Clear();

            foreach (var lang in langs)
            {
                Languages.Add(lang);
                TargetLanguages.Add(new LanguageSelectionViewModel(lang));
            }

            SelectedSourceLanguage = Languages.FirstOrDefault();
        }

        private async Task TranslateAsync()
        {
            var selectedTargets = TargetLanguages
                .Where(x => x.IsSelected)
                .Select(x => x.Language.Id)
                .ToList();

            if (string.IsNullOrWhiteSpace(SearchText) ||
                SelectedSourceLanguage == null ||
                !selectedTargets.Any())
            {
                return;
            }

            Results.Clear();

            var translations = await _translationService.TranslateAsync(
                SearchText,
                SelectedSourceLanguage.Id,
                selectedTargets);

            foreach (var t in translations)
            {
                Results.Add(new TranslationViewModel(t));
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CokluDilSozlugu.Application.Interfaces;
using CokluDilSozlugu.Domain.Entities;

namespace CokluDilSozlugu.Application.Services
{
    /// <summary>
    /// Önce veritabanından çeviri yapar, bulamazsa Google Translate'e gider
    /// ve sonucu veritabanına kaydeder.
    /// </summary>
    public class TranslationService : ITranslationService
    {
        private readonly IWordRepository _wordRepository;
        private readonly ITranslationRepository _translationRepository;
        private readonly ILanguageRepository _languageRepository;
        private readonly IOnlineTranslationService _onlineTranslationService;

        public TranslationService(
            IWordRepository wordRepository,
            ITranslationRepository translationRepository,
            ILanguageRepository languageRepository,
            IOnlineTranslationService onlineTranslationService)
        {
            _wordRepository = wordRepository;
            _translationRepository = translationRepository;
            _languageRepository = languageRepository;
            _onlineTranslationService = onlineTranslationService;
        }

        public async Task<IReadOnlyList<TranslationEntry>> TranslateAsync(
            string sourceText,
            int sourceLanguageId,
            IEnumerable<int> targetLanguageIds)
        {
            if (string.IsNullOrWhiteSpace(sourceText))
                return Array.Empty<TranslationEntry>();

            var text = sourceText.Trim();
            var targetIds = targetLanguageIds?.ToList() ?? new List<int>();
            if (!targetIds.Any())
                return Array.Empty<TranslationEntry>();

            var sourceWord = await _wordRepository.GetByTextAsync(text, sourceLanguageId);

            if (sourceWord != null)
            {
                var localTranslations =
                    await _translationRepository.GetTranslationsAsync(sourceWord.Id, targetIds);

                if (localTranslations.Any())
                    return localTranslations;
            }

            var languages = await _languageRepository.GetAllAsync();
            var sourceLang = languages.FirstOrDefault(l => l.Id == sourceLanguageId);
            if (sourceLang == null)
                return Array.Empty<TranslationEntry>();

            if (sourceWord == null)
            {
                sourceWord = new WordEntry
                {
                    Text = text,
                    LanguageId = sourceLanguageId,
                    CreatedAt = DateTime.UtcNow
                };
                await _wordRepository.AddAsync(sourceWord);
            }

            var resultList = new List<TranslationEntry>();

            foreach (var targetId in targetIds)
            {
                var targetLang = languages.FirstOrDefault(l => l.Id == targetId);
                if (targetLang == null)
                    continue;

                var translatedText = await _onlineTranslationService.TranslateTextAsync(
                    text,
                    sourceLang.Code,
                    targetLang.Code);

                if (string.IsNullOrWhiteSpace(translatedText))
                    continue;

                var targetWord =
                    await _wordRepository.GetByTextAsync(translatedText, targetLang.Id);

                if (targetWord == null)
                {
                    targetWord = new WordEntry
                    {
                        Text = translatedText,
                        LanguageId = targetLang.Id,
                        CreatedAt = DateTime.UtcNow
                    };
                    await _wordRepository.AddAsync(targetWord);
                }

                var translation = new TranslationEntry
                {
                    SourceWordId = sourceWord.Id,
                    TargetWordId = targetWord.Id,
                    Description = $"Google Translate: {sourceLang.Code} -> {targetLang.Code}",
                    Priority = 1
                };

                await _translationRepository.AddAsync(translation);
                resultList.Add(translation);
            }

            return resultList;
        }
    }
}


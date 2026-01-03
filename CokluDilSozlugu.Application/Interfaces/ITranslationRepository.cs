using System.Collections.Generic;
using System.Threading.Tasks;
using CokluDilSozlugu.Domain.Entities;

namespace CokluDilSozlugu.Application.Interfaces
{
    public interface ITranslationRepository
    {
        Task<IReadOnlyList<TranslationEntry>> GetTranslationsAsync(
            int sourceWordId,
            IEnumerable<int> targetLanguageIds);

        Task AddAsync(TranslationEntry translation);
        Task UpdateAsync(TranslationEntry translation);
        Task DeleteAsync(int id);
    }
}


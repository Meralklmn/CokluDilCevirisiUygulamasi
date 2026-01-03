using System.Collections.Generic;
using System.Threading.Tasks;
using CokluDilSozlugu.Domain.Entities;

namespace CokluDilSozlugu.Application.Interfaces
{
    public interface ITranslationService
    {
        Task<IReadOnlyList<TranslationEntry>> TranslateAsync(
            string sourceText,
            int sourceLanguageId,
            IEnumerable<int> targetLanguageIds);
    }
}

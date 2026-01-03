using System.Collections.Generic;
using System.Threading.Tasks;
using CokluDilSozlugu.Domain.Entities;

namespace CokluDilSozlugu.Application.Interfaces
{
    public interface IWordRepository
    {
        Task<WordEntry?> GetByIdAsync(int id);
        Task<WordEntry?> GetByTextAsync(string text, int languageId);

        Task<IReadOnlyList<WordEntry>> SearchAsync(
            string textPrefix,
            int languageId,
            int maxResults = 20);

        Task AddAsync(WordEntry word);
        Task UpdateAsync(WordEntry word);
        Task DeleteAsync(int id);
    }
}

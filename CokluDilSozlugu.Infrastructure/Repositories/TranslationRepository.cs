using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CokluDilSozlugu.Application.Interfaces;
using CokluDilSozlugu.Domain.Entities;
using CokluDilSozlugu.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CokluDilSozlugu.Infrastructure.Repositories
{
    public class TranslationRepository : ITranslationRepository
    {
        private readonly DictionaryDbContext _context;

        public TranslationRepository(DictionaryDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<TranslationEntry>> GetTranslationsAsync(
            int sourceWordId,
            IEnumerable<int> targetLanguageIds)
        {
            var targetIds = targetLanguageIds.ToList();

            return await _context.Translations
                .Include(t => t.TargetWord)
                    .ThenInclude(w => w.Language)
                .Include(t => t.SourceWord)
                .Include(t => t.ExampleSentences)
                .Where(t => t.SourceWordId == sourceWordId &&
                            targetIds.Contains(t.TargetWord.LanguageId))
                .OrderBy(t => t.Priority)
                .ToListAsync();
        }

        public async Task AddAsync(TranslationEntry translation)
        {
            _context.Translations.Add(translation);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(TranslationEntry translation)
        {
            _context.Translations.Update(translation);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Translations.FindAsync(id);
            if (entity != null)
            {
                _context.Translations.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}

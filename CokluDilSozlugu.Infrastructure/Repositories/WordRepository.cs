using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CokluDilSozlugu.Application.Interfaces;
using CokluDilSozlugu.Domain.Entities;
using CokluDilSozlugu.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CokluDilSozlugu.Infrastructure.Repositories
{
    public class WordRepository : IWordRepository
    {
        private readonly DictionaryDbContext _context;

        public WordRepository(DictionaryDbContext context)
        {
            _context = context;
        }

        public Task<WordEntry?> GetByIdAsync(int id)
        {
            return _context.Words
                .Include(w => w.Language)
                .FirstOrDefaultAsync(w => w.Id == id);
        }

        public Task<WordEntry?> GetByTextAsync(string text, int languageId)
        {
            return _context.Words
                .FirstOrDefaultAsync(w => w.Text == text && w.LanguageId == languageId);
        }

        public async Task<IReadOnlyList<WordEntry>> SearchAsync(
            string textPrefix,
            int languageId,
            int maxResults = 20)
        {
            return await _context.Words
                .Where(w => w.LanguageId == languageId &&
                            w.Text.StartsWith(textPrefix))
                .OrderBy(w => w.Text)
                .Take(maxResults)
                .ToListAsync();
        }

        public async Task AddAsync(WordEntry word)
        {
            _context.Words.Add(word);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(WordEntry word)
        {
            _context.Words.Update(word);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Words.FindAsync(id);
            if (entity != null)
            {
                _context.Words.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CokluDilSozlugu.Application.Interfaces;
using CokluDilSozlugu.Domain.Entities;
using CokluDilSozlugu.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CokluDilSozlugu.Infrastructure.Repositories
{
    public class LanguageRepository : ILanguageRepository
    {
        private readonly DictionaryDbContext _context;

        public LanguageRepository(DictionaryDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<Language>> GetAllAsync()
        {
            return await _context.Languages
                .OrderBy(l => l.DisplayName)
                .ToListAsync();
        }
    }
}

using System.Collections.Generic;
using System.Threading.Tasks;
using CokluDilSozlugu.Domain.Entities;

namespace CokluDilSozlugu.Application.Interfaces
{
    public interface ILanguageRepository
    {
        Task<IReadOnlyList<Language>> GetAllAsync();
    }
}


using System.Threading.Tasks;

namespace CokluDilSozlugu.Application.Interfaces
{
    public interface IOnlineTranslationService
    {
        Task<string> TranslateTextAsync(string text, string sourceLangCode, string targetLangCode);
    }
}

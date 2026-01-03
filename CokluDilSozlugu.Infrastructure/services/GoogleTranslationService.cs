using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using CokluDilSozlugu.Application.Interfaces;

namespace CokluDilSozlugu.Infrastructure.Services
{
    public class GoogleTranslationService : IOnlineTranslationService
    {
        private readonly string _apiKey;
        private static readonly HttpClient _httpClient = new HttpClient();

        public GoogleTranslationService(string apiKey)
        {
            _apiKey = apiKey;
        }

        public async Task<string> TranslateTextAsync(string text, string sourceLangCode, string targetLangCode)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            var url = $"https://translation.googleapis.com/language/translate/v2?key={_apiKey}";

            var body = new
            {
                q = text,
                source = sourceLangCode,
                target = targetLangCode,
                format = "text"
            };

            var json = JsonSerializer.Serialize(body);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(url, content);
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(responseJson);
            var root = doc.RootElement;

            var translatedText = root
                .GetProperty("data")
                .GetProperty("translations")[0]
                .GetProperty("translatedText")
                .GetString();

            return translatedText ?? string.Empty;
        }
    }
}

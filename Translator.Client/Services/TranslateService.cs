
using System.Net.Http.Json;
using Translator.Shared.Models;

namespace Translator.Client.Services
{
    public class TranslateService
    {
        private readonly HttpClient _http;
        public TranslateService(HttpClient http) { _http = http; }

        public async Task<string> TranslateAsync(string text, string from, string to)
        {
            var req = new TranslationRequestDto { Q = text, Source = from, Target = to };
            var res = await _http.PostAsJsonAsync("api/translate", req);
            var dto = await res.Content.ReadFromJsonAsync<TranslationResponseDto>();
            return dto?.TranslatedText ?? "";
        }
    }
}

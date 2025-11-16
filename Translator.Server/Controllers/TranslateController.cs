
using Microsoft.AspNetCore.Mvc;
using Translator.Shared.Models;
using System.Net.Http.Json;

namespace Translator.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TranslateController : ControllerBase
    {
        private readonly IHttpClientFactory _factory;
        // MyMemory Translation API - free, no key required
        private const string API = "https://api.mymemory.translated.net/get";

        public TranslateController(IHttpClientFactory factory)
        {
            _factory = factory;
        }

        [HttpPost]
        public async Task<IActionResult> Translate([FromBody] TranslationRequestDto req)
        {
            try
            {
                Console.WriteLine($"Translation request: '{req.Q}' from '{req.Source}' to '{req.Target}'");
                
                var client = _factory.CreateClient();
                
                // MyMemory API uses different format: GET request with query parameters
                var sourceLang = req.Source == "auto" ? "en" : req.Source;
                var langPair = $"{sourceLang}|{req.Target}";
                var url = $"{API}?q={Uri.EscapeDataString(req.Q)}&langpair={langPair}";
                
                Console.WriteLine($"Sending to MyMemory API: {url}");
                
                var resp = await client.GetAsync(url);
                
                var responseContent = await resp.Content.ReadAsStringAsync();
                Console.WriteLine($"Response Status: {resp.StatusCode}");
                Console.WriteLine($"Response Content: {responseContent}");

                if (!resp.IsSuccessStatusCode)
                {
                    Console.WriteLine($"MyMemory API error: {resp.StatusCode}");
                    return Ok(new TranslationResponseDto { TranslatedText = $"API Error ({resp.StatusCode})" });
                }

                // MyMemory API response format: {"responseData":{"translatedText":"..."}}
                var parsed = await resp.Content.ReadFromJsonAsync<Dictionary<string, object>>();
                if (parsed != null && parsed.TryGetValue("responseData", out var responseDataObj))
                {
                    var responseDataJson = responseDataObj.ToString();
                    var responseData = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>>(responseDataJson);
                    if (responseData != null && responseData.TryGetValue("translatedText", out var translatedTextObj))
                    {
                        var result = translatedTextObj?.ToString() ?? "";
                        Console.WriteLine($"Translation successful: {result}");
                        return Ok(new TranslationResponseDto { TranslatedText = result });
                    }
                }

                Console.WriteLine("Failed to parse translation response");
                return Ok(new TranslationResponseDto { TranslatedText = "Error: Could not parse response" });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during translation: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return Ok(new TranslationResponseDto { TranslatedText = $"Error: {ex.Message}" });
            }
        }
    }
}

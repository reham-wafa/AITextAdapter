using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;

namespace AITextAdapter.VendorAPIs
{
    public class SentimentAnalysisApi
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public SentimentAnalysisApi(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiKey = configuration["ApiKeys:Gemini"] ?? string.Empty;
        }

        public async Task<string> AnalyzeAsync(string text)
        {
            if (string.IsNullOrWhiteSpace(_apiKey))
            {
                throw new InvalidOperationException("Gemini API key is missing in User Secrets.");
            }

            var endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-3.8-flash:generateContent?key={_apiKey}";

            var prompt = "Analyze the sentiment of the following text (it may be Arabic or English). " +
                         "Respond ONLY with a valid JSON object containing exactly two properties: " +
                         "\"sentiment\" (POSITIVE, NEGATIVE, or NEUTRAL) and \"score\" (number from 0.0 to 1.0). " +
                         "Do not include markdown formatting or any extra text.\n\n" +
                         $"Text: {text}";

            var payload = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = prompt }
                        }
                    }
                }
            };

            var jsonContent = JsonSerializer.Serialize(payload);
            using var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(endpoint, content);
            var rawJson = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException($"Gemini API error ({(int)response.StatusCode}): {rawJson}");
            }

            return rawJson;
        }
    }
}
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;

namespace AITextAdapter.VendorAPIs
{
    public class TextSummarizationApi
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public TextSummarizationApi(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiKey = configuration["ApiKeys:Cohere"] ?? string.Empty;
        }

        public async Task<string> SummarizeAsync(string text)
        {
            if (string.IsNullOrWhiteSpace(_apiKey))
            {
                throw new InvalidOperationException("Cohere API key is missing in User Secrets.");
            }

            const string endpoint = "https://api.cohere.com/v2/chat";

            var prompt = "Summarize the following text concisely in 2 short sentences using the same language as the input text (Arabic or English). " +
                         "Return only the summary without any introductory phrases.\n\n" +
                         text;

            var payload = new
            {
                model = "command-a-03-2025",
                messages = new[]
                {
                new { role = "user", content = prompt }
            }
            };

            using var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
            request.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

            var response = await _httpClient.SendAsync(request);
            var rawJson = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException($"Cohere API error ({(int)response.StatusCode}): {rawJson}");
            }

            return rawJson;
        }
    }
}

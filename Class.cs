using System.Text;
using System.Text.Json;

public static class GeminiQuickTest
{
    public static async Task<string> TranslateAsync(string textToTranslate, string apiKey)
    {
        var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash:generateContent?key={apiKey}";

        var payload = new
        {
            contents = new[]
            {
            new { parts = new[] { new { text = $"Translate to Arabic only:\n{textToTranslate}" } } }
        }
        };

        using var client = new HttpClient();
        var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
        var response = await client.PostAsync(url, content);
        var result = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException($"Gemini error ({(int)response.StatusCode}): {result}");

        using var doc = JsonDocument.Parse(result);
        return doc.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString() ?? string.Empty;
    }
}
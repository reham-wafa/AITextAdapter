namespace AITextAdapter.VendorAPIs
{
    public class LanguageTranslationApi
    {
        private readonly HttpClient _httpClient;

        public LanguageTranslationApi(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> TranslateAsync(string text, string sourceLang, string targetLang)
        {
            var encodedText = Uri.EscapeDataString(text);
            var langPair = $"{sourceLang}|{targetLang}";
            var endpoint = $"https://api.mymemory.translated.net/get?q={encodedText}&langpair={Uri.EscapeDataString(langPair)}";

            var response = await _httpClient.GetAsync(endpoint);
            var rawJson = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException($"MyMemory API error ({(int)response.StatusCode}): {rawJson}");
            }

            return rawJson;
        }
    }
}
using System.Text.Json;
using AITextAdapter.Core;
using AITextAdapter.VendorAPIs;

namespace AITextAdapter.Adapters
{
    public class LanguageTranslationAdapter : IAIService
    {
        private readonly LanguageTranslationApi _api;

        public string ServiceType => "translate";

        public LanguageTranslationAdapter(LanguageTranslationApi api)
        {
            _api = api;
        }

        public async Task<AIResult> ProcessAsync(AIRequest request)
        {
            var result = new AIResult
            {
                ProviderName = "MyMemory Translation API"
            };

            try
            {
                var targetLang = string.IsNullOrWhiteSpace(request.TargetLanguage)
                    ? "ar"
                    : request.TargetLanguage.ToLower();

                // بما أن التطبيق يدعم العربية والإنجليزية، نستنتج لغة المصدر كاللغة المقابلة
                var sourceLang = targetLang == "ar" ? "en" : "ar";

                var rawJson = await _api.TranslateAsync(request.Text, sourceLang, targetLang);
                result.RawJson = rawJson;

                using var doc = JsonDocument.Parse(rawJson);
                var translatedText = doc.RootElement
                    .GetProperty("responseData")
                    .GetProperty("translatedText")
                    .GetString() ?? string.Empty;

                result.IsSuccess = true;
                result.Output = translatedText.Trim();
            }
            catch (Exception ex)
            {
                result.IsSuccess = false;
                result.ErrorMessage = $"حدث خطأ أثناء الترجمة: {ex.Message}";
            }

            return result;
        }
    }
}

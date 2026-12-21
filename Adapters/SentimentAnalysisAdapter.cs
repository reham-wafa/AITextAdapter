using System.Text.Json;
using AITextAdapter.Core;
using AITextAdapter.VendorAPIs;

namespace AITextAdapter.Adapters
{
    public class SentimentAnalysisAdapter : IAIService
    {
        private readonly SentimentAnalysisApi _api;

        public string ServiceType => "sentiment";

        public SentimentAnalysisAdapter(SentimentAnalysisApi api)
        {
            _api = api;
        }

        public async Task<AIResult> ProcessAsync(AIRequest request)
        {
            var result = new AIResult
            {
                ProviderName = "Google Gemini API"
            };

            try
            {
                var rawJson = await _api.AnalyzeAsync(request.Text);
                result.RawJson = rawJson;

                using var doc = JsonDocument.Parse(rawJson);
                var modelText = doc.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text")
                    .GetString() ?? string.Empty;

                // تنظيف النص في حال أعاد النموذج علامات Markdown حول الـ JSON
                modelText = modelText.Replace("```json", "").Replace("```", "").Trim();

                using var sentimentDoc = JsonDocument.Parse(modelText);
                var sentiment = sentimentDoc.RootElement.GetProperty("sentiment").GetString() ?? "UNKNOWN";
                var score = sentimentDoc.RootElement.GetProperty("score").GetDouble();

                result.IsSuccess = true;
                result.Output = $"المشاعر: {sentiment} | نسبة الثقة: {score:P0}";
            }
            catch (Exception ex)
            {
                result.IsSuccess = false;
                result.ErrorMessage = $"حدث خطأ أثناء تحليل المشاعر: {ex.Message}";
            }

            return result;
        }
    }
}
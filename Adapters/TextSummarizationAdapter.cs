using AITextAdapter.Core;
using AITextAdapter.VendorAPIs;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Text.Json;

namespace AITextAdapter.Adapters
{
    public class TextSummarizationAdapter : IAIService
    {
        private readonly TextSummarizationApi _api;

        public string ServiceType => "summarize";

        public TextSummarizationAdapter(TextSummarizationApi api)
        {
            _api = api;
        }

        public async Task<AIResult> ProcessAsync(AIRequest request)
        {
            var result = new AIResult
            {
                ProviderName = "Cohere API"
            };

            try
            {
                var rawJson = await _api.SummarizeAsync(request.Text);
                result.RawJson = rawJson;

                using var doc = JsonDocument.Parse(rawJson);
                var summary = doc.RootElement
                    .GetProperty("message")
                    .GetProperty("content")[0]
                    .GetProperty("text")
                    .GetString() ?? string.Empty;

                result.IsSuccess = true;
                result.Output = summary.Trim();
            }
            catch (Exception ex)
            {
                result.IsSuccess = false;
                result.ErrorMessage = $"حدث خطأ أثناء تلخيص النص: {ex.Message}";
            }

            return result;
        }
    }
}
using AITextAdapter.Core;

namespace AITextAdapter.Models
{
    public class AIRequestViewModel
    {
        public string Text { get; set; } = string.Empty;

        public string ServiceType { get; set; } = "sentiment";

        public string TargetLanguage { get; set; } = "ar";

        public AIResult? Result { get; set; }
    }
}

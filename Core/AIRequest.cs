namespace AITextAdapter.Core
{
    public class AIRequest
    {
        public string Text { get; set; } = string.Empty;

        public string ServiceType { get; set; } = string.Empty;

        public string? TargetLanguage { get; set; }
    }
}
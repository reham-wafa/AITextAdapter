namespace AITextAdapter.Core
{
    public class AIResult
    {
        public bool IsSuccess { get; set; }

        public string Output { get; set; } = string.Empty;

        public string? RawJson { get; set; }

        public string? ErrorMessage { get; set; }

        public string ProviderName { get; set; } = string.Empty;
    }
}
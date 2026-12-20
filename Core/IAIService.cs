namespace AITextAdapter.Core
{
    public interface IAIService
    {
        string ServiceType { get; }

        Task<AIResult> ProcessAsync(AIRequest request);
    }
}
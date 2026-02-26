namespace PdfSummarizer.Services
{
    public interface IOllamaService
    {
        Task<float[]> GetEmbeddingAsync(string text);
        Task<string> GenerateAsync(string prompt);
        //Task<string> GenerateSummaryAsync(string text);
        //Task<string> AnswerQuestionAsync(string documentText, string question);
    }
}

using PdfSummarizer.Models;

namespace PdfSummarizer.Services
{
    public interface IPdfService
    {
        Task<List<PdfDocument>> GetAllPdfsAsync();
        Task<string> ExtractTextFromPdfsAsync(string text);
        Task<PdfDocument> GetPdfByFileName(string fileName);

    }
}

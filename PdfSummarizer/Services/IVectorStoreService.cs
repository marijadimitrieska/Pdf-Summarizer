using PdfSummarizer.Models;

namespace PdfSummarizer.Services
{
    public interface IVectorStoreService
    {
        void Add(VectorChunk chunk);
        List<VectorChunk> GetAllChunks();
        List<VectorChunk> Search(float[] queryEmbedding, int topK = 3);
    }
}

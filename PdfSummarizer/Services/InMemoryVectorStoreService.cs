using PdfSummarizer.Models;

namespace PdfSummarizer.Services
{
    public class InMemoryVectorStoreService : IVectorStoreService
    {
        private readonly List<VectorChunk> _chunks = new();
        public void Add(VectorChunk chunk)
        {
            _chunks.Add(chunk);
        }

        public List<VectorChunk> Search(float[] queryEmbedding, int topK = 3)
        {
            return _chunks
                .Select(c => new
                {
                    Chunk = c,
                    Score = CosineSilimarity(queryEmbedding, c.Embedding)
                })
                .OrderByDescending(x => x.Score)
                .Take(topK)
                .Select(x => x.Chunk)
                .ToList();
        }

        private static double CosineSilimarity(float[] a, float[] b)
        {
            double dotProduct = 0;
            double normA = 0;
            double normB = 0;

            for (int i=0;i<a.Length; i++)
            {
                dotProduct += a[i] * b[i];
                normA += a[i] * a[i];
                normB += b[i] * b[i];
            }
            return dotProduct / (Math.Sqrt(normA) * Math.Sqrt(normB));
        }

        public List<VectorChunk> GetAllChunks()
        {
            return _chunks.ToList();
        }
    }
}

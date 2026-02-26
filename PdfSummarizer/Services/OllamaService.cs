
using Microsoft.AspNetCore.Mvc;
using PdfSummarizer.Models;
using System.Text;
using System.Text.Json;

namespace PdfSummarizer.Services
{
    public class OllamaService : IOllamaService
    {
        private readonly HttpClient _client;
        private readonly string _languageModel;
        private readonly string _embeddingModel;
        private readonly string _baseUrl;

        public OllamaService(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("OllamaClient");
            _baseUrl = configuration["Ollama:BaseUrl"] ?? "http://localhost:11434";
            _languageModel = configuration["Ollama:LanguageModel"];
            _embeddingModel = configuration["Ollama:EmbeddingModel"];
        }

        public async Task<string> GenerateAsync(string prompt)
        {
            var request = new
            {
                model = _languageModel,
                prompt = prompt,
                stream = false
            };

            var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
            var response = await _client.PostAsync($"{_baseUrl}/api/generate", content);

            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<OllamaResponse>(json)?.response;
        }

        public async Task<float[]> GetEmbeddingAsync(string text)
        {
            var request = new
            {
                model = _embeddingModel,
                prompt = text
            };
            var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
            var response = await _client.PostAsync($"{_baseUrl}/api/embeddings", content);

            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<EmbeddingResponse>(json)?.embedding;


        }
        //public async Task<string> AnswerQuestionAsync(string documentText, string question)
        //{

        //    var prompt = $"Ти си асистент кој работи со документи на македонски јазик. Твојата задача е да одговориш на прашањата поврзани со следниот документ на македонски јазик. Дади јасни и кратки одговори.\n\nДокумент:\n{documentText}\nПрашање:\n{question}";

        //    return await CallOllamaAsync(prompt);
        //}

        //public async Task<string> GenerateSummaryAsync(string text)
        //{
        //    var prompt = $"Ти си асистент кој работи со документ на македонски јазик. Твојата задача е да направиш резиме на следниот документ на македонски јазик. Вклучи ги само главните точки и главните информации.\n\n{text}";

        //    return await CallOllamaAsync(prompt);
        //}

        //private async Task<string> CallOllamaAsync(string prompt)
        //{
        //    try
        //    {
        //        var request = new
        //        {
        //            model = _model,
        //            prompt = prompt,
        //            stream = false
        //        };

        //        var json = JsonSerializer.Serialize(request);
        //        var content = new StringContent(json, Encoding.UTF8, "application/json");

        //        var response = await _client.PostAsync($"{_baseUrl}/api/generate", content);
        //        response.EnsureSuccessStatusCode();

        //        var responseJson = await response.Content.ReadAsStringAsync();
        //        var result = JsonSerializer.Deserialize<OllamaResponse>(responseJson);

        //        return result?.response ?? "Грешка при генерирање на одговор";

        //    }
        //    catch (Exception ex)
        //    {
        //        return $"Грешка: {ex.Message}";
        //    }
        //}
    }
}

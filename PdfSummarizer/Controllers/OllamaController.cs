using Microsoft.AspNetCore.Mvc;
using PdfSummarizer.Models;
using PdfSummarizer.Services;

namespace PdfSummarizer.Controllers
{
    public class OllamaController : Controller
    {
        private readonly RagService _ragService;
        private readonly IOllamaService _ollamaService;
        private readonly IPdfService _pdfService;

        public OllamaController(RagService ragService, IOllamaService ollamaService, IPdfService pdfService)
        {
            _ragService = ragService;
            _ollamaService = ollamaService;
            _pdfService = pdfService;
        }

        public async Task<IActionResult> Index()
        {
            var pdfs = await _pdfService.GetAllPdfsAsync();

            foreach (var pdf in pdfs)
            {
                await _ragService.IndexPdfAsync(pdf);
            }
            return View(pdfs);
        }

        [HttpPost]
        public async Task<IActionResult> Summarize(string fileName)
        {
            var summary= await _ragService.SummirizeAsync(fileName);

            return Json(new { success = true, summary });
            //try
            //{
            //    var pdfFile = await _pdfService.GetPdfByFileName(fileName);

            //    if (pdfFile == null)
            //    {
            //        return Json(new { success = false, message = "Не постои документ со ова име" });

            //    }

            //    var text = await _pdfService.ExtractTextFromPdfsAsync(pdfFile.FilePath);
            //    var summary = await _ollamaService.GenerateSummaryAsync(text);

            //    return Json(new { success = true, summary = summary });
            //}
            //catch (Exception ex)
            //{
            //    return Json(new { success=false, message= ex.Message });
            //}
        }

        [HttpPost]
        public async Task<IActionResult> AnswerQuestion([FromBody] QuestionRequest request)
        {
            var answer = await _ragService.AnswerQuestionAsync(
                request.FileName,
                request.Question
                );

            return Json(new { success = true, answer });

            //try
            //{
            //    var pdfFile = await _pdfService.GetPdfByFileName(request.FileName);

            //    if (pdfFile == null)
            //    {
            //        return Json(new { success = false, message = "Документот не е пронајден" });
            //    }

            //    var text = await _pdfService.ExtractTextFromPdfsAsync(pdfFile.FilePath);
            //    var answer = await _ollamaService.AnswerQuestionAsync(text, request.Question);

            //    return Json(new { success = true, answer = answer });
            //}
            //catch (Exception ex)
            //{
            //    return Json(new {success = false, message = ex.Message});
            //}
        }
    }
}

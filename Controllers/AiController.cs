using Microsoft.AspNetCore.Mvc;
namespace Webgiasu.Controllers
{
    [ApiController]
    [Route("api/ai")]
    public class AiController : ControllerBase
    {
        private readonly GeminiService _gemini;
        private readonly ILogger<AiController> _logger;

        public AiController(GeminiService gemini, ILogger<AiController> logger)
        {
            _gemini = gemini;
            _logger = logger;
        }

        // ✅ HÀM CŨ: Hỏi bài (GỢI Ý, không giải chi tiết)
        [HttpPost("ask")]
        public async Task<IActionResult> Ask([FromBody] AiRequest req)
        {
            if (string.IsNullOrWhiteSpace(req?.Message))
                return BadRequest(new { error = "Câu hỏi không được để trống" });

            try
            {
                var contextInfo = "";
                if (req.ProblemContext != null)
                {
                    contextInfo = $@"
📚 THÔNG TIN BÀI TOÁN:
- Tiêu đề: {req.ProblemContext.Title}
- Môn học: {req.ProblemContext.Type}
- Độ khó: {req.ProblemContext.Difficulty}
- Nội dung: {req.ProblemContext.Description}
";
                }

                var prompt = $@"{contextInfo}Bạn là trợ lý học tập thông minh.
Nhiệm vụ: CHỈ GỢI Ý HƯỚNG GIẢI, KHÔNG giải chi tiết.

Quy tắc:
- Trả lời ngắn gọn bằng tiếng Việt
- Gợi ý phương pháp, công thức cần dùng
- Khuyến khích tự suy nghĩ
- KHÔNG giải từng bước chi tiết

Câu hỏi: {req.Message}";

                var answer = await _gemini.AskWithImageAsync(prompt, req.ProblemContext?.ImageUrl);
                return Ok(new { reply = answer });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "💥 Lỗi xử lý câu hỏi");
                return StatusCode(500, new { error = "Lỗi server" });
            }
        }

        // ✅ HÀM MỚI: Tìm tài liệu học tập
        [HttpPost("search-documents")]
        public async Task<IActionResult> SearchDocuments([FromBody] DocumentRequest req)
        {
            if (string.IsNullOrWhiteSpace(req?.Query) && string.IsNullOrWhiteSpace(req?.ImageUrl))
                return BadRequest(new { error = "Vui lòng nhập nội dung hoặc cung cấp ảnh bài toán" });

            try
            {
                _logger.LogInformation("📥 Document search - Query: '{Query}', Image: '{ImageUrl}'",
                    req.Query ?? "(empty)", req.ImageUrl ?? "(empty)");

                var result = await _gemini.SearchDocumentsWithAI(req.Query ?? "", req.ImageUrl);

                return Ok(new
                {
                    message = result.Message,
                    requiredKnowledge = result.RequiredKnowledge,
                    extractedKeywords = result.ExtractedKeywords, // ✅ THÊM MỚI
                    documents = result.Documents.Select(d => new
                    {
                        title = d.Title,
                        url = d.Url,
                        snippet = d.Snippet,
                        fileType = d.FileType,
                        sourceDomain = d.SourceDomain
                    })
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "💥 Lỗi tìm tài liệu");
                return StatusCode(500, new { error = "Lỗi server: " + ex.Message });
            }
        }

        // ✅ CẬP NHẬT DocumentRequest model
        public class DocumentRequest
        {
            public string Query { get; set; } = string.Empty;
            public string? ImageUrl { get; set; } // ✅ Thêm field mới
        }
    }


    // Request models cũ giữ nguyên...
    public class AiRequest
    {
        public string Message { get; set; } = string.Empty;
        public ProblemContextDto? ProblemContext { get; set; }
    }

    public class ProblemContextDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Difficulty { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
    }
}
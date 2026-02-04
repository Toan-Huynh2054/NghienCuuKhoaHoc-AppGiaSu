using Microsoft.OpenApi;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using Webgiasu.Services;
using System.Linq;

public class GeminiService
{
    private readonly HttpClient _http;
    private readonly string _apiKey;
    private readonly string _model;
    private readonly ILogger<GeminiService> _logger;
    private readonly IWebHostEnvironment _env;
    private readonly ISerpApiService _serpApi; // ✅ Thêm SERP

    public GeminiService(
        HttpClient httpClient,
        IConfiguration config,
        ILogger<GeminiService> logger,
        IWebHostEnvironment env,
        ISerpApiService serpApi) // ✅ Inject SERP
    {
        _http = httpClient;
        _apiKey = config["Gemini:ApiKey"] ?? throw new Exception("Missing Gemini:ApiKey");
        _model = config["Gemini:Model"] ?? "gemini-1.5-flash";
        _logger = logger;
        _env = env;
        _serpApi = serpApi;
    }


    public class KeywordResult
    {
        public string Keyword { get; set; } = "";
    }

    private bool ContainsCheatingIntent(string text)
    {
        var patterns = new[]
        {
        "giải", "đáp án", "lời giải", "làm giúp", "kết quả",
        "cho đáp số", "giải chi tiết", "full lời giải"
    };

        return patterns.Any(p =>
            text.Contains(p, StringComparison.OrdinalIgnoreCase));
    }

    private string BuildKeywordAnalysisPrompt(string userQuery)
    {
        return $@"
You are a Vietnamese academic search expert.

User's search request:
""{userQuery}""

TASK:
1. Identify the academic subject (Toán, Lý, Hóa, Sinh, Văn, Anh, etc.)
2. Extract key concepts and topics
3. Generate an optimized Vietnamese search query for finding academic PDFs

RULES:
- Focus on textbook/educational content keywords
- Include grade level if mentioned (lớp 9, lớp 12, etc.)
- Keep it concise (max 10 words)
- Use Vietnamese educational terms
- Add relevant keywords like 'bài tập', 'lý thuyết', 'công thức'

STRICT OUTPUT (JSON ONLY):
{{
  ""keyword"": ""[optimized Vietnamese search query]""
}}

EXAMPLES:
Input: ""tìm tài liệu phương trình bậc 2""
Output: {{""keyword"": ""phương trình bậc 2 lớp 9 bài tập lý thuyết""}}

Input: ""giúp tôi học về định luật Newton""
Output: {{""keyword"": ""định luật Newton vật lý lớp 10 lý thuyết""}}
";
    }

    // ✅ HÀM MỚI: Tìm tài liệu học tập
    public async Task<DocumentSearchResponse> SearchDocumentsWithAI(string userQuery)
    {
        try
        {
            _logger.LogInformation($"📚 Resource search request: {userQuery}");

            var hasCheatingIntent = ContainsCheatingIntent(userQuery);

            // ===== STEP 1: AI → JSON keyword =====
            var keywordPrompt = BuildKeywordAnalysisPrompt(userQuery);
            var keywordJson = await AskAsync(keywordPrompt);

            KeywordResult? keywordObj = null;
            try
            {
                keywordObj = JsonSerializer.Deserialize<KeywordResult>(keywordJson);
            }
            catch
            {
                _logger.LogWarning("⚠️ Keyword JSON parse failed, fallback to userQuery");
            }

            var searchKeyword = string.IsNullOrWhiteSpace(keywordObj?.Keyword)
                ? userQuery
                : keywordObj!.Keyword;

            _logger.LogInformation($"🔎 Final search keyword: {searchKeyword}");

            // ===== STEP 2: SERP Search =====
            var documents = await _serpApi.SearchDocumentsAsync(searchKeyword, "pdf");

            if (documents.Count == 0)
            {
                return new DocumentSearchResponse
                {
                    Message = "😔 Không tìm thấy tài liệu phù hợp. Bạn có thể thử đổi từ khóa hoặc môn học cụ thể hơn.",
                    Documents = new()
                };
            }

            // ===== STEP 3: AI viết lời giới thiệu =====
            var docTitles = string.Join("\n", documents.Select(d => $"- {d.Title} ({d.SourceDomain})"));

            var summaryPrompt = $@"
You are an Academic Resource Assistant.

Found documents:
{docTitles}

Academic Integrity Policy:
- DO NOT solve exercises
- DO NOT provide answers
- Only encourage learning

Task:
- Write a short Vietnamese message (2-3 sentences)
- Encourage the student to download and study
- Mention that these are reference materials
";

            var aiMessage = await AskAsync(summaryPrompt);

            if (hasCheatingIntent)
            {
                aiMessage = "⚠️ Hệ thống chỉ cung cấp tài liệu tham khảo, không cung cấp lời giải. "
                            + aiMessage;
            }

            return new DocumentSearchResponse
            {
                Message = aiMessage.Trim(),
                Documents = documents
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "💥 SearchDocumentsWithAI production error");
            return new DocumentSearchResponse
            {
                Message = "❌ Đã xảy ra lỗi khi tìm tài liệu. Vui lòng thử lại sau.",
                Documents = new()
            };
        }
    }


    public async Task<string> AskAsync(string prompt)
    {
        return await AskWithImageAsync(prompt, null);
    }

    public async Task<string> AskWithImageAsync(string prompt, string? imageUrl)
    {
        try
        {
            var apiVersion = "v1";
            var url = $"https://generativelanguage.googleapis.com/{apiVersion}/models/{_model}:generateContent?key={_apiKey}";

            _logger.LogInformation("🔗 API URL: {Url}", url.Replace(_apiKey, "***"));

            var parts = new List<object> { new { text = prompt } };

            if (!string.IsNullOrWhiteSpace(imageUrl))
            {
                try
                {
                    _logger.LogInformation("📸 Đang tải ảnh từ: {Url}", imageUrl);

                    var imageBytes = await DownloadImageAsync(imageUrl);
                    var base64Image = Convert.ToBase64String(imageBytes);

                    // ✅ Tự động phát hiện mime type
                    var mimeType = GetMimeType(imageUrl);

                    parts.Add(new
                    {
                        inline_data = new
                        {
                            mime_type = mimeType,
                            data = base64Image
                        }
                    });

                    _logger.LogInformation("✅ Đã thêm ảnh vào request (size: {Size} KB, type: {Type})",
                        imageBytes.Length / 1024, mimeType);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "⚠️ Không thể tải ảnh từ: {Url}", imageUrl);
                    // ✅ Thêm thông báo vào prompt
                    parts.Add(new { text = "\n[Lưu ý: Không thể tải được ảnh của bài toán]" });
                }
            }

            var body = new
            {
                contents = new[]
                {
                    new { parts = parts.ToArray() }
                }
            };

            var json = JsonSerializer.Serialize(body);
            _logger.LogInformation("📤 Request Body Length: {Length} bytes", json.Length);

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _http.PostAsync(url, content);
            var result = await response.Content.ReadAsStringAsync();

            _logger.LogInformation("📥 Response Status: {Status}", response.StatusCode);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("❌ API Error: {Result}", result);
                return $"Lỗi API: {response.StatusCode}. Vui lòng thử lại sau.";
            }

            using var doc = JsonDocument.Parse(result);

            if (!doc.RootElement.TryGetProperty("candidates", out var candidates))
            {
                _logger.LogWarning("⚠️ Không tìm thấy candidates trong response");
                return "AI không thể trả lời câu hỏi này. Vui lòng thử lại.";
            }

            if (candidates.GetArrayLength() == 0)
            {
                return "AI không có câu trả lời. Vui lòng thử câu hỏi khác.";
            }

            var text = candidates[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();

            return text ?? "AI không trả về kết quả.";
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "🔌 Lỗi kết nối HTTP");
            return "Không thể kết nối đến AI. Kiểm tra kết nối mạng.";
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogError(ex, "⏱️ Timeout");
            return "Yêu cầu hết thời gian chờ. Vui lòng thử lại.";
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "📄 Lỗi parse JSON");
            return "Lỗi xử lý dữ liệu từ AI.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "💥 Lỗi không xác định");
            return "Đã xảy ra lỗi. Vui lòng thử lại.";
        }
    }

    // ✅ Helper: Tải ảnh từ cả local và URL
    private async Task<byte[]> DownloadImageAsync(string imageUrl)
    {
        // ✅ Xử lý đường dẫn local (bắt đầu bằng / hoặc ~/)
        if (imageUrl.StartsWith("/") || imageUrl.StartsWith("~/"))
        {
            var relativePath = imageUrl.TrimStart('~', '/');
            var filePath = Path.Combine(_env.WebRootPath, relativePath);

            _logger.LogInformation("📂 Đọc file local: {Path}", filePath);

            if (!File.Exists(filePath))
            {
                _logger.LogWarning("⚠️ File không tồn tại: {Path}", filePath);
                throw new FileNotFoundException($"Không tìm thấy file ảnh: {filePath}");
            }

            return await File.ReadAllBytesAsync(filePath);
        }

        // ✅ Xử lý URL đầy đủ (http/https)
        _logger.LogInformation("🌐 Tải ảnh từ URL: {Url}", imageUrl);
        return await _http.GetByteArrayAsync(imageUrl);
    }

    // ✅ Helper: Phát hiện MIME type từ extension
    private string GetMimeType(string imageUrl)
    {
        var extension = Path.GetExtension(imageUrl).ToLowerInvariant();
        return extension switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".gif" => "image/gif",
            ".webp" => "image/webp",
            ".bmp" => "image/bmp",
            _ => "image/jpeg" // Default
        };
    }

    // ✅ THÊM HÀM MỚI: Trích xuất nội dung từ ảnh bài toán
    public async Task<string> ExtractTextFromImageAsync(string imageUrl)
    {
        try
        {
            _logger.LogInformation("📸 Extracting text from image: {Url}", imageUrl);

            var prompt = @"
Bạn là hệ thống OCR chuyên nghiệp cho giáo dục.

NHIỆM VỤ:
1. Đọc và trích xuất TOÀN BỘ text từ ảnh
2. Nhận diện MÔN HỌC (Toán/Lý/Hóa/Sinh/Văn/Anh/Sử/Địa)
3. Nhận diện CẤP HỌC (Tiểu học/THCS/THPT/Đại học)
4. Trích xuất CHỦ ĐỀ chính (VD: phương trình, định luật, công thức...)

YÊU CẦU OUTPUT:
- Chỉ trả về text thuần, KHÔNG dùng markdown
- Format: ""Môn [tên môn học], Cấp [cấp học], Chủ đề: [chủ đề chính], Nội dung: [nội dung chi tiết]""
- Nếu có công thức toán học, viết dạng text (VD: x^2 + 2x + 1 = 0)
- Nếu không đọc được, trả về: ""Không đọc được ảnh""

VÍ DỤ:
Môn Toán, Cấp THCS, Chủ đề: Phương trình bậc 2, Nội dung: Giải phương trình x^2 + 5x + 6 = 0
";

            var result = await AskWithImageAsync(prompt, imageUrl);
            
            if (string.IsNullOrWhiteSpace(result) || result.Contains("Không đọc được"))
            {
                _logger.LogWarning("⚠️ Cannot extract text from image");
                return string.Empty;
            }

            _logger.LogInformation("✅ Extracted: {Text}", result.Substring(0, Math.Min(200, result.Length)));
            return result.Trim();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "💥 Error extracting text from image");
            return string.Empty;
        }
    }

    // ✅ CẬP NHẬT HÀM SearchDocumentsWithAI
    public async Task<DocumentSearchResponse> SearchDocumentsWithAI(string userQuery, string? imageUrl = null)
    {
        try
        {
            _logger.LogInformation($"📚 Document search - Query: '{userQuery}', Image: '{imageUrl}'");

            List<string> allKeywords = new();
            List<string> requiredKnowledge = new();
            string searchQuery = userQuery;

            // ✅ NẾU CÓ ẢNH → Phân tích chi tiết
            if (!string.IsNullOrWhiteSpace(imageUrl) && imageUrl != "/images/default.jpg")
            {
                _logger.LogInformation("🖼️ Analyzing image with multi-layer keywords...");
                
                var analysis = await AnalyzeImageWithKeywordsAsync(imageUrl, userQuery);
                
                if (analysis.Success)
                {
                    // ✅ Kết hợp 3 loại keyword
                    allKeywords.AddRange(analysis.DirectKeywords);
                    allKeywords.AddRange(analysis.AcademicKeywords);
                    
                    requiredKnowledge = analysis.TheoryKeywords;
                    
                    // ✅ Sử dụng combinedSearchQuery từ AI
                    searchQuery = string.IsNullOrWhiteSpace(userQuery)
                        ? analysis.CombinedSearchQuery
                        : $"{userQuery} {analysis.CombinedSearchQuery}";
                    
                    _logger.LogInformation("✅ Image analysis complete");
                    _logger.LogInformation("📊 Total keywords: {Count}", allKeywords.Count);
                    _logger.LogInformation("🎯 Search query: {Query}", searchQuery);
                }
                else
                {
                    _logger.LogWarning("⚠️ Image analysis failed, using query only");
                }
            }

            // ✅ BƯỚC 2: TÌM KIẾM TÀI LIỆU
            _logger.LogInformation("🔍 Searching documents with: {Query}", searchQuery);
            
            var documents = await _serpApi.SearchDocumentsAsync(searchQuery, "pdf");

            if (documents.Count == 0)
            {
                // ✅ FALLBACK: Thử tìm với từng keyword riêng lẻ
                if (allKeywords.Count > 0)
                {
                    _logger.LogInformation("🔄 Trying individual keywords...");
                    foreach (var keyword in allKeywords.Take(3)) // Thử 3 keyword đầu
                    {
                        var fallbackDocs = await _serpApi.SearchDocumentsAsync(keyword, "pdf");
                        documents.AddRange(fallbackDocs);
                        if (documents.Count >= 5) break;
                    }
                    
                    // Remove duplicates
                    documents = documents
                        .GroupBy(d => d.Url)
                        .Select(g => g.First())
                        .Take(5)
                        .ToList();
                }
            }

            if (documents.Count == 0)
            {
                return new DocumentSearchResponse
                {
                    Message = "😔 Không tìm thấy tài liệu phù hợp. Hãy thử tìm kiếm với từ khóa cụ thể hơn.",
                    Documents = new(),
                    RequiredKnowledge = requiredKnowledge,
                    ExtractedKeywords = allKeywords
                };
            }

            // ✅ BƯỚC 3: AI VIẾT LỜI GIỚI THIỆU
            var docTitles = string.Join("\n", documents.Select(d => $"- {d.Title}"));
            var theoryList = requiredKnowledge.Count > 0
                ? string.Join("\n", requiredKnowledge.Select(k => $"• {k}"))
                : "";
            var keywordList = allKeywords.Count > 0
                ? string.Join(", ", allKeywords.Take(5))
                : "";

            var summaryPrompt = $@"
Bạn là trợ lý học tập AI.

Bài toán liên quan đến: {keywordList}

Kiến thức nền cần học:
{theoryList}

Tài liệu đã tìm được:
{docTitles}

NHIỆM VỤ:
- Viết 3-4 câu bằng tiếng Việt
- Giải thích tài liệu này giúp học sinh như thế nào
- Khuyến khích học từ cơ bản đến nâng cao
- Động viên tinh thần

VÍ DỤ:
""Để giải được bài chuẩn độ này, bạn cần nắm vững kiến thức về phản ứng oxi hóa khử và cách tính nồng độ. Các tài liệu trên cung cấp lý thuyết từ cơ bản (số oxi hóa, cân bằng electron) đến phương pháp chuẩn độ iod. Hãy bắt đầu từ lý thuyết nền, sau đó nghiên cứu ví dụ minh họa. Chúc bạn học tốt!""
";

            var aiMessage = await AskAsync(summaryPrompt);

            return new DocumentSearchResponse
            {
                Message = aiMessage.Trim(),
                Documents = documents,
                RequiredKnowledge = requiredKnowledge,
                ExtractedKeywords = allKeywords
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "💥 SearchDocumentsWithAI error");
            return new DocumentSearchResponse
            {
                Message = "❌ Đã xảy ra lỗi khi tìm tài liệu.",
                Documents = new(),
                RequiredKnowledge = new(),
                ExtractedKeywords = new()
            };
        }
    }

    // ✅ HÀM MỚI: Phân tích ảnh và xác định kiến thức cần học
    public async Task<ProblemAnalysisResult> AnalyzeImageForLearningAsync(string imageUrl, string userQuery = "")
    {
        try
        {
            _logger.LogInformation("🔍 Analyzing image for learning requirements: {Url}", imageUrl);

            var prompt = @"
Bạn là chuyên gia phân tích bài tập học thuật.

NHIỆM VỤ:
1. Đọc và phân tích ảnh bài tập
2. Xác định:
   - Môn học (Toán/Lý/Hóa/Sinh/Văn/Anh...)
   - Cấp học (Tiểu học/THCS/THPT/Đại học)
   - Chủ đề chính (VD: phương trình bậc 2, định luật Newton, phản ứng oxi hóa...)
   - Các KIẾN THỨC CƠ BẢN cần nắm vững để giải được bài này

OUTPUT FORMAT (JSON STRICT):
{
  ""subject"": ""Tên môn học"",
  ""grade"": ""Cấp học"",
  ""mainTopic"": ""Chủ đề chính của bài"",
  ""requiredKnowledge"": [
    ""Kiến thức 1 (VD: Công thức phương trình bậc 2)"",
    ""Kiến thức 2 (VD: Cách giải phương trình)"",
    ""Kiến thức 3...""
  ],
  ""searchKeyword"": ""Từ khóa tối ưu để tìm tài liệu học""
}

VÍ DỤ với bài Hóa về chuẩn độ:
{
  ""subject"": ""Hóa học"",
  ""grade"": ""THPT"",
  ""mainTopic"": ""Chuẩn độ oxi hóa khử - Định lượng vitamin C"",
  ""requiredKnowledge"": [
    ""Phản ứng oxi hóa khử cơ bản"",
    ""Phương pháp chuẩn độ iod"",
    ""Công thức tính nồng độ và khối lượng"",
    ""Tính toán hóa học định lượng""
  ],
  ""searchKeyword"": ""chuẩn độ oxi hóa khử iod vitamin C THPT""
}
";

            var result = await AskWithImageAsync(prompt, imageUrl);
            
            if (string.IsNullOrWhiteSpace(result))
            {
                _logger.LogWarning("⚠️ Empty result from image analysis");
                return new ProblemAnalysisResult { Success = false };
            }

            _logger.LogInformation("📄 Raw AI response: {Response}", result);

            // ✅ Parse JSON response
            try
            {
                var analysis = JsonSerializer.Deserialize<ProblemAnalysisResult>(result);
                if (analysis != null)
                {
                    analysis.Success = true;
                    _logger.LogInformation("✅ Analysis successful: {Subject} - {Topic}", 
                        analysis.Subject, analysis.MainTopic);
                    return analysis;
                }
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex, "⚠️ Failed to parse JSON, trying to extract manually");
                
                // Fallback: Extract manually
                return new ProblemAnalysisResult
                {
                    Success = true,
                    Subject = "Chưa xác định",
                    Grade = "THPT",
                    MainTopic = userQuery,
                    RequiredKnowledge = new List<string> { "Kiến thức cơ bản về môn học" },
                    SearchKeyword = userQuery
                };
            }

            return new ProblemAnalysisResult { Success = false };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "💥 Error analyzing image for learning");
            return new ProblemAnalysisResult { Success = false };
        }
    }

    // ✅ MODEL MỚI: Kết quả phân tích ảnh chi tiết
    public class ImageAnalysisResult
    {
        public bool Success { get; set; }
        public string ExtractedText { get; set; } = ""; // Text đầy đủ từ OCR
        public string Subject { get; set; } = ""; // Môn học
        public string Grade { get; set; } = ""; // Cấp học
        public string MainTopic { get; set; } = ""; // Chủ đề chính
        
        // ✅ 3 LOẠI KEYWORD
        public List<string> DirectKeywords { get; set; } = new(); // Từ khóa trực tiếp từ ảnh
        public List<string> AcademicKeywords { get; set; } = new(); // Thuật ngữ học thuật
        public List<string> TheoryKeywords { get; set; } = new(); // Lý thuyết nền cần học
        
        public string CombinedSearchQuery { get; set; } = ""; // Query tổng hợp
    }

    // ✅ HÀM MỚI: Phân tích ảnh chi tiết với 3 tầng keyword
    public async Task<ImageAnalysisResult> AnalyzeImageWithKeywordsAsync(string imageUrl, string userQuery = "")
    {
        try
        {
            _logger.LogInformation("🔍 Analyzing image with multi-layer keywords: {Url}", imageUrl);

            var prompt = @"
Bạn là hệ thống phân tích bài tập học thuật chuyên nghiệp.

NHIỆM VỤ - 4 BƯỚC:

BƯỚC 1: OCR - Đọc toàn bộ text trong ảnh
- Trích xuất chính xác mọi chữ, số, công thức
- Giữ nguyên format, dấu câu

BƯỚC 2: Nhận diện chủ đề
- Môn học: Toán/Lý/Hóa/Sinh/Văn/Anh/Sử/Địa...
- Cấp học: Tiểu học/THCS/THPT/Đại học
- Lĩnh vực: VD: Đại số, Hình học, Cơ học, Hóa hữu cơ...

BƯỚC 3: Trích xuất 3 LOẠI KEYWORD

A) KEYWORD TRỰC TIẾP (từ text trong ảnh):
   - Các thuật ngữ, khái niệm xuất hiện trong đề bài
   - VD: ""phương trình bậc 2"", ""định luật Newton"", ""chuẩn độ iod""

B) KEYWORD HỌC THUẬT (thuật ngữ chuyên môn):
   - Tên chính thức của phương pháp/công thức
   - VD: ""phản ứng oxi hóa khử"", ""phương trình bậc hai một ẩn""

C) KEYWORD LÝ THUYẾT NỀN (kiến thức cần học trước):
   - Kiến thức cơ bản để hiểu bài này
   - VD: ""số oxi hóa"", ""cân bằng electron"", ""công thức nghiệm""

OUTPUT FORMAT (STRICT JSON):
{
  ""extractedText"": ""Toàn bộ text từ OCR..."",
  ""subject"": ""Tên môn học"",
  ""grade"": ""Cấp học"",
  ""mainTopic"": ""Chủ đề chính"",
  ""directKeywords"": [""keyword1"", ""keyword2""...],
  ""academicKeywords"": [""thuật ngữ1"", ""thuật ngữ2""...],
  ""theoryKeywords"": [""lý thuyết1"", ""lý thuyết2""...],
  ""combinedSearchQuery"": ""Query tối ưu để tìm tài liệu""
}

VÍ DỤ với bài Hóa về chuẩn độ vitamin C:

{
  ""extractedText"": ""Câu 13. Hàm lượng vitamin C (ascorbic acid) trong các loại đồ uống thể thao có thể xác định được bằng cách chuẩn độ với dung dịch iodine..."",
  ""subject"": ""Hóa học"",
  ""grade"": ""THPT"",
  ""mainTopic"": ""Chuẩn độ oxi hóa khử - Định lượng vitamin C"",
  ""directKeywords"": [
    ""chuẩn độ vitamin C"",
    ""dung dịch iodine"",
    ""ascorbic acid"",
    ""oxi hóa khử""
  ],
  ""academicKeywords"": [
    ""phương pháp chuẩn độ iod"",
    ""phản ứng oxi hóa khử"",
    ""định lượng hóa học"",
    ""tính toán nồng độ mol""
  ],
  ""theoryKeywords"": [
    ""số oxi hóa"",
    ""cân bằng phương trình oxi hóa khử"",
    ""công thức tính nồng độ mol"",
    ""khối lượng mol phân tử"",
    ""quy tắc bảo toàn electron""
  ],
  ""combinedSearchQuery"": ""chuẩn độ oxi hóa khử iod vitamin C hóa học THPT""
}

QUAN TRỌNG:
- Chỉ trả về JSON, không thêm markdown hay text khác
- Nếu không đọc được ảnh, trả về: {""extractedText"": ""Không đọc được ảnh""}
";

            var result = await AskWithImageAsync(prompt, imageUrl);

            if (string.IsNullOrWhiteSpace(result) || result.Contains("Không đọc được"))
            {
                _logger.LogWarning("⚠️ Cannot extract from image");
                return new ImageAnalysisResult { Success = false };
            }

            _logger.LogInformation("📄 Raw AI response length: {Length}", result.Length);

            // ✅ Clean JSON (remove markdown if exists)
            var jsonContent = result.Trim();
            if (jsonContent.StartsWith("```json"))
            {
                jsonContent = jsonContent.Replace("```json", "").Replace("```", "").Trim();
            }

            try
            {
                var analysis = JsonSerializer.Deserialize<ImageAnalysisResult>(jsonContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (analysis != null)
                {
                    analysis.Success = true;

                    _logger.LogInformation("✅ Analysis successful");
                    _logger.LogInformation("📚 Subject: {Subject} - {Topic}", analysis.Subject, analysis.MainTopic);
                    _logger.LogInformation("🔑 Direct keywords: {Count}", analysis.DirectKeywords.Count);
                    _logger.LogInformation("🎓 Academic keywords: {Count}", analysis.AcademicKeywords.Count);
                    _logger.LogInformation("📖 Theory keywords: {Count}", analysis.TheoryKeywords.Count);

                    return analysis;
                }
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "❌ JSON parsing failed. Content: {Content}",
                    jsonContent.Substring(0, Math.Min(500, jsonContent.Length)));
            }

            return new ImageAnalysisResult { Success = false };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "💥 Error analyzing image with keywords");
            return new ImageAnalysisResult { Success = false };
        }
    }



}

public class DocumentSearchResponse
{
    public string Message { get; set; } = string.Empty;
    public List<Webgiasu.Services.SearchResult> Documents { get; set; } = new();
    public List<string> RequiredKnowledge { get; set; } = new(); 
    public List<string> ExtractedKeywords { get; set; } = new(); // ✅ THÊM TRƯỜNG keywords
}

// ✅ Model cho kết quả phân tích
public class ProblemAnalysisResult
{
    public bool Success { get; set; }
    public string Subject { get; set; } = "";
    public string Grade { get; set; } = "";
    public string MainTopic { get; set; } = "";
    public List<string> RequiredKnowledge { get; set; } = new();
    public string SearchKeyword { get; set; } = "";
}
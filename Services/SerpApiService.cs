using System.Text.Json;
using RestSharp;

namespace Webgiasu.Services
{
    public interface ISerpApiService
    {
        Task<List<SearchResult>> SearchDocumentsAsync(string query, string fileType = "pdf");
    }

    public class SerpApiService : ISerpApiService
    {
        private readonly string _apiKey;
        private readonly ILogger<SerpApiService> _logger;
        private readonly RestClient _client;

        private static readonly string[] HighTrustDomains =
{
    ".edu", ".edu.vn", ".ac.vn", ".ac.uk",
    ".gov", ".gov.vn",
    "mit.edu", "stanford.edu",
    "springer.com", "elsevier.com",
    "sciencedirect.com", "arxiv.org",
    "ieee.org", "nih.gov", "nasa.gov"
};

        private static readonly string[] BlacklistDomains =
        {
    "facebook.com", "youtube.com", "tiktok.com",
    "scribd.com", "slideshare.net",
    "blogspot", "wordpress.com",
    "medium.com", "docplayer"
};

        public SerpApiService(IConfiguration config, ILogger<SerpApiService> logger)
        {
            _apiKey = config["SerpApi:ApiKey"] ?? throw new Exception("SerpApi:ApiKey not found");
            _logger = logger;
            _client = new RestClient("https://serpapi.com");
        }

        public async Task<List<SearchResult>> SearchDocumentsAsync(
    string query,
    string fileType = "pdf")
        {
            try
            {
                _logger.LogInformation("🔍 Google Search (SerpApi): {Query}", query);

                // ✅ Thử tìm kiếm có site: restriction trước
                var finalQuery = $"{query} filetype:{fileType} (site:edu OR site:edu.vn OR site:ac.vn OR site:gov)";

                var request = new RestRequest("/search", Method.Get);
                request.AddParameter("engine", "google_scholar");
                request.AddParameter("q", finalQuery);
                request.AddParameter("api_key", _apiKey);
                request.AddParameter("num", "20");
                request.AddParameter("hl", "vi");

                _logger.LogInformation("📤 Full query: {FullQuery}", finalQuery);

                var response = await _client.ExecuteAsync(request);

                // ✅ LOG TOÀN BỘ RESPONSE
                _logger.LogInformation("📥 SerpApi Status: {Status}", response.StatusCode);
                _logger.LogInformation("📥 SerpApi Response Length: {Length}", response.Content?.Length ?? 0);
                
                if (!string.IsNullOrWhiteSpace(response.Content))
                {
                    _logger.LogInformation("📥 Response preview: {Preview}", 
                        response.Content.Substring(0, Math.Min(1000, response.Content.Length)));
                }

                if (!response.IsSuccessful || string.IsNullOrWhiteSpace(response.Content))
                {
                    _logger.LogError("❌ SerpApi failed: {Status} - {Error}",
                        response.StatusCode, response.ErrorMessage ?? "No content");

                    // ✅ FALLBACK
                    _logger.LogInformation("🔄 Retrying without site restriction...");
                    return await SearchWithoutSiteRestriction(query, fileType);
                }

                using var jsonDoc = JsonDocument.Parse(response.Content);

                // ✅ LOG CẤU TRÚC JSON
                if (jsonDoc.RootElement.TryGetProperty("search_metadata", out var metadata))
                {
                    _logger.LogInformation("🔍 Search metadata: {Meta}", metadata.ToString());
                }

                if (!jsonDoc.RootElement.TryGetProperty("organic_results", out var organic))
                {
                    _logger.LogWarning("⚠️ No organic_results in response");
                    
                    // ✅ LOG ALL PROPERTIES để biết cấu trúc response
                    _logger.LogInformation("📋 Available properties:");
                    foreach (var prop in jsonDoc.RootElement.EnumerateObject())
                    {
                        _logger.LogInformation("  - {Name}", prop.Name);
                    }

                    return await SearchWithoutSiteRestriction(query, fileType);
                }

                _logger.LogInformation("✅ Found {Count} organic results", organic.GetArrayLength());

                var results = new List<SearchResult>();
                int processedCount = 0;
                int rejectedCount = 0;

                foreach (var item in organic.EnumerateArray())
                {
                    processedCount++;
                    
                    if (!item.TryGetProperty("link", out var linkProp)) 
                    {
                        rejectedCount++;
                        _logger.LogDebug("⚠️ Item {Index} has no link", processedCount);
                        continue;
                    }
                    
                    var link = linkProp.GetString();
                    if (string.IsNullOrWhiteSpace(link)) 
                    {
                        rejectedCount++;
                        continue;
                    }

                    _logger.LogDebug("🔗 Checking link {Index}: {Link}", processedCount, link);

                    if (!link.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                    {
                        rejectedCount++;
                        _logger.LogDebug("❌ Not a PDF: {Link}", link);
                        continue;
                    }

                    if (BlacklistDomains.Any(b => link.Contains(b, StringComparison.OrdinalIgnoreCase)))
                    {
                        rejectedCount++;
                        _logger.LogDebug("❌ Blacklisted: {Link}", link);
                        continue;
                    }

                    var score = CalculateQualityScore(link);
                    if (score < 40) 
                    {
                        rejectedCount++;
                        _logger.LogDebug("❌ Low quality score ({Score}): {Link}", score, link);
                        continue;
                    }

                    var title = item.TryGetProperty("title", out var t)
                        ? t.GetString() ?? ""
                        : "";

                    var snippet = item.TryGetProperty("snippet", out var s)
                        ? s.GetString() ?? ""
                        : "";

                    var domain = "";
                    try { domain = new Uri(link).Host; } catch { }

                    results.Add(new SearchResult
                    {
                        Title = title,
                        Url = link,
                        Snippet = snippet,
                        FileType = "pdf",
                        QualityScore = score,
                        SourceDomain = domain
                    });

                    _logger.LogInformation("✅ Added result: {Title} (score: {Score})", title, score);
                }

                _logger.LogInformation("📊 Processed: {Total}, Rejected: {Rejected}, Accepted: {Accepted}",
                    processedCount, rejectedCount, results.Count);

                var finalResults = results
                    .GroupBy(r => r.Url)
                    .Select(g => g.First())
                    .OrderByDescending(r => r.QualityScore)
                    .Take(5)
                    .ToList();

                _logger.LogInformation("✅ Final result count: {Count}", finalResults.Count);

                return finalResults;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "💥 SerpApi fatal error");
                return new();
            }
        }

        // ✅ THÊM HÀM FALLBACK
        private async Task<List<SearchResult>> SearchWithoutSiteRestriction(string query, string fileType)
        {
            try
            {
                var fallbackQuery = $"{query} filetype:{fileType} tài liệu học tập";

                var request = new RestRequest("/search", Method.Get);
                request.AddParameter("engine", "google");
                request.AddParameter("q", fallbackQuery);
                request.AddParameter("api_key", _apiKey);
                request.AddParameter("num", "10");
                request.AddParameter("hl", "vi");

                var response = await _client.ExecuteAsync(request);

                if (!response.IsSuccessful)
                {
                    _logger.LogError("❌ Fallback search also failed");
                    return new();
                }

                // Parse giống như trên...
                using var jsonDoc = JsonDocument.Parse(response.Content);
                if (!jsonDoc.RootElement.TryGetProperty("organic_results", out var organic))
                    return new();

                var results = new List<SearchResult>();

                foreach (var item in organic.EnumerateArray())
                {
                    if (!item.TryGetProperty("link", out var linkProp)) continue;
                    var link = linkProp.GetString();
                    if (string.IsNullOrWhiteSpace(link)) continue;

                    if (!link.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                        continue;

                    if (BlacklistDomains.Any(b =>
                        link.Contains(b, StringComparison.OrdinalIgnoreCase)))
                        continue;

                    var score = CalculateQualityScore(link);
                    if (score < 40) continue;

                    var title = item.TryGetProperty("title", out var t)
                        ? t.GetString() ?? ""
                        : "";

                    var snippet = item.TryGetProperty("snippet", out var s)
                        ? s.GetString() ?? ""
                        : "";

                    var domain = "";
                    try { domain = new Uri(link).Host; } catch { }

                    results.Add(new SearchResult
                    {
                        Title = title,
                        Url = link,
                        Snippet = snippet,
                        FileType = "pdf",
                        QualityScore = score,
                        SourceDomain = domain
                    });
                }

                return results.Take(5).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "💥 Fallback search error");
                return new();
            }
        }

        private int CalculateQualityScore(string url)
        {
            var lower = url.ToLowerInvariant();
            var score = 0;

            if (lower.EndsWith(".pdf")) score += 40;
            if (lower.StartsWith("https://")) score += 5;

            foreach (var d in HighTrustDomains)
                if (lower.Contains(d)) score += 30;

            foreach (var d in BlacklistDomains)
                if (lower.Contains(d)) score -= 80;

            if (url.Length < 160) score += 5;

            return score;
        }

    }




    public class SearchResult
    {
        public string Title { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public string Snippet { get; set; } = string.Empty;
        public string FileType { get; set; } = "pdf";

        public int QualityScore { get; set; }
        public string SourceDomain { get; set; } = "";
    }
}
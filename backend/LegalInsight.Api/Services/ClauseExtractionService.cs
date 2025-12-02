using System.Text.Json;
using LegalInsight.Core.Models;

namespace LegalInsight.Api.Services;
public class ClauseExtractionService
{
    public async Task<List<ClauseHit>> ExtractClausesAsync(string industry, string text)
    {
        var hits = new List<ClauseHit>();
        try
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "IndustryKeywordSets", $"{industry.ToLower()}.json");
            if (!File.Exists(filePath))
            {
                // fallback to tech
                filePath = Path.Combine(Directory.GetCurrentDirectory(), "IndustryKeywordSets", "tech.json");
            }

            var keywords = JsonSerializer.Deserialize<List<string>>(File.ReadAllText(filePath)) ?? new List<string>();

            foreach (var kw in keywords)
            {
                if (string.IsNullOrWhiteSpace(kw)) continue;
                var idx = text.IndexOf(kw, StringComparison.OrdinalIgnoreCase);
                if (idx >= 0)
                {
                    hits.Add(new ClauseHit
                    {
                        Clause = kw,
                        Excerpt = ExtractNearby(text, idx, kw.Length),
                        Risk = DetermineRisk(kw)
                    });
                }
            }
        }
        catch
        {
            // ignore errors and return what we have
        }
        return await Task.FromResult(hits);
    }

    private string ExtractNearby(string text, int idx, int length)
    {
        int start = Math.Max(0, idx - 150);
        int end = Math.Min(text.Length, idx + length + 150);
        return text.Substring(start, end - start).Trim();
    }

    private string DetermineRisk(string keyword)
    {
        var highRisk = new[] { "terminate", "termination", "waive", "arbitration", "indemnify", "not liable", "not be liable" };
        var medRisk = new[] { "data", "privacy", "share", "refund", "fees", "renew" };

        if (highRisk.Any(k => keyword.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0)) return "High";
        if (medRisk.Any(k => keyword.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0)) return "Medium";
        return "Neutral";
    }
}

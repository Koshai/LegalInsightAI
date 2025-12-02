using System.Text.Json;
using System.Text.RegularExpressions;
using LegalInsight.Core.Models;

namespace LegalInsight.Api.Services;

public class EnhancedClauseExtractionService
{
    public async Task<List<ClauseHit>> ExtractClausesAsync(string industry, string text)
    {
        var hits = new List<ClauseHit>();

        // Extract specific values first (fees, rates, penalties, etc.)
        hits.AddRange(ExtractSpecificValues(text));

        // Then extract policy-based clauses
        hits.AddRange(ExtractPolicyClauses(text, industry));

        return await Task.FromResult(hits);
    }

    private List<ClauseHit> ExtractSpecificValues(string text)
    {
        var hits = new List<ClauseHit>();

        // Extract monetary fees (annual fee, late fee, etc.)
        var feePattern = @"(annual|monthly|late|overdraft|transaction|maintenance|service|processing|penalty)\s+(fee|charge)[s]?[:\s]*(is|are|of)?\s*\$?(\d+(?:,\d{3})*(?:\.\d{2})?)";
        foreach (Match match in Regex.Matches(text, feePattern, RegexOptions.IgnoreCase))
        {
            hits.Add(new ClauseHit
            {
                Clause = $"{ToTitleCase(match.Groups[1].Value)} {ToTitleCase(match.Groups[2].Value)}",
                Excerpt = $"${match.Groups[4].Value}",
                Risk = DetermineRiskByAmount(match.Groups[4].Value)
            });
        }

        // Extract interest rates
        var ratePattern = @"(interest|APR|annual percentage)\s+rate[s]?[:\s]*(is|are|of)?\s*(\d+(?:\.\d+)?)\s*%";
        foreach (Match match in Regex.Matches(text, ratePattern, RegexOptions.IgnoreCase))
        {
            hits.Add(new ClauseHit
            {
                Clause = $"{ToTitleCase(match.Groups[1].Value)} Rate",
                Excerpt = $"{match.Groups[3].Value}%",
                Risk = DetermineRiskByRate(match.Groups[3].Value)
            });
        }

        // Extract percentages (penalties, etc.)
        var penaltyPattern = @"(penalty|fine|charge)[s]?[:\s]*(is|are|of)?\s*\$?(\d+(?:,\d{3})*(?:\.\d{2})?|\d+(?:\.\d+)?%?)";
        foreach (Match match in Regex.Matches(text, penaltyPattern, RegexOptions.IgnoreCase))
        {
            if (!hits.Any(h => h.Clause.Contains("Penalty")))
            {
                hits.Add(new ClauseHit
                {
                    Clause = "Penalty",
                    Excerpt = match.Groups[3].Value.StartsWith("$") ? match.Groups[3].Value : "$" + match.Groups[3].Value,
                    Risk = "High"
                });
            }
        }

        // Extract time periods (notice period, contract length)
        var timePattern = @"(notice|termination|cancellation|contract)\s+(period|term)[s]?[:\s]*(is|are|of)?\s*(\d+)\s*(day|week|month|year)[s]?";
        foreach (Match match in Regex.Matches(text, timePattern, RegexOptions.IgnoreCase))
        {
            hits.Add(new ClauseHit
            {
                Clause = $"{ToTitleCase(match.Groups[1].Value)} {ToTitleCase(match.Groups[2].Value)}",
                Excerpt = $"{match.Groups[4].Value} {match.Groups[5].Value}(s)",
                Risk = "Medium"
            });
        }

        return hits;
    }

    private List<ClauseHit> ExtractPolicyClauses(string text, string industry)
    {
        var hits = new List<ClauseHit>();

        try
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "IndustryKeywordSets", $"{industry.ToLower()}.json");
            if (!File.Exists(filePath))
            {
                filePath = Path.Combine(Directory.GetCurrentDirectory(), "IndustryKeywordSets", "tech.json");
            }

            var keywords = JsonSerializer.Deserialize<List<string>>(File.ReadAllText(filePath)) ?? new List<string>();

            // Add termination reasons extraction
            var terminationPattern = @"(termination|terminate|dismissed?|fired?)[s]?\s+(for|if|when|includes?|reasons?)[:\s]*(.*?)(?:\.|;|\n)";
            foreach (Match match in Regex.Matches(text, terminationPattern, RegexOptions.IgnoreCase))
            {
                var reason = match.Groups[3].Value.Trim();
                if (!string.IsNullOrWhiteSpace(reason) && reason.Length > 10 && reason.Length < 200)
                {
                    // Check for common termination reasons
                    if (Regex.IsMatch(reason, @"(harass|violence|theft|fraud|insubordination|misconduct)", RegexOptions.IgnoreCase))
                    {
                        hits.Add(new ClauseHit
                        {
                            Clause = "Termination Grounds",
                            Excerpt = CleanExcerpt(reason),
                            Risk = "High"
                        });
                    }
                }
            }

            // Extract policy clauses
            foreach (var kw in keywords)
            {
                if (string.IsNullOrWhiteSpace(kw)) continue;

                // Look for the keyword in context
                var pattern = $@"([^.]*?{Regex.Escape(kw)}[^.]*?\.)";
                var matches = Regex.Matches(text, pattern, RegexOptions.IgnoreCase);

                if (matches.Count > 0)
                {
                    var match = matches[0];
                    var sentence = match.Groups[1].Value.Trim();

                    // Only add if we haven't already extracted this as a specific value
                    if (!hits.Any(h => h.Excerpt.Contains(sentence.Substring(0, Math.Min(50, sentence.Length)))))
                    {
                        hits.Add(new ClauseHit
                        {
                            Clause = ToTitleCase(kw),
                            Excerpt = CleanExcerpt(sentence),
                            Risk = DetermineRisk(kw)
                        });
                    }
                }
            }
        }
        catch
        {
            // ignore errors and return what we have
        }

        return hits;
    }

    private string ToTitleCase(string text)
    {
        if (string.IsNullOrEmpty(text)) return text;
        return System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(text.ToLower());
    }

    private string CleanExcerpt(string text)
    {
        // Remove extra whitespace
        text = Regex.Replace(text, @"\s+", " ").Trim();
        // Limit length
        if (text.Length > 300)
        {
            text = text.Substring(0, 297) + "...";
        }
        return text;
    }

    private string DetermineRiskByAmount(string amount)
    {
        if (decimal.TryParse(amount.Replace(",", ""), out var value))
        {
            if (value > 100) return "High";
            if (value > 25) return "Medium";
        }
        return "Neutral";
    }

    private string DetermineRiskByRate(string rate)
    {
        if (decimal.TryParse(rate, out var value))
        {
            if (value > 20) return "High";
            if (value > 10) return "Medium";
        }
        return "Neutral";
    }

    private string DetermineRisk(string keyword)
    {
        var highRisk = new[] { "terminate", "termination", "waive", "arbitration", "indemnify", "not liable", "not be liable", "penalty" };
        var medRisk = new[] { "data", "privacy", "share", "refund", "fees", "renew" };

        if (highRisk.Any(k => keyword.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0)) return "High";
        if (medRisk.Any(k => keyword.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0)) return "Medium";
        return "Neutral";
    }
}

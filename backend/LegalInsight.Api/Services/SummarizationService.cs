using System.Net.Http;
using System.Net.Http.Json;
using LegalInsight.Core.Models;
using System.Text.Json;

namespace LegalInsight.Api.Services;
public class SummarizationService
{
    private readonly HttpClient _http;

    public SummarizationService(HttpClient http)
    {
        _http = http;
    }

    public async Task<string> SummarizeAsync(string text, string industry, List<ClauseHit> clauses)
    {
        // If OPENAI_API_KEY is set in environment, call OpenAI; otherwise return a short local summary.
        var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
        if (!string.IsNullOrWhiteSpace(apiKey))
        {
            var clausesText = string.Join("\n", clauses.Select(c => $"- {c.Clause}: {c.Excerpt}"));
            var prompt = $@"Analyze this legal document for the {industry} industry and provide a clear, actionable summary.

Key Information Extracted:
{clausesText}

Format your response as:

**Key Points:**
- [Specific actionable points about what the document allows/prohibits]
- [Include specific fees, rates, penalties with exact amounts]
- [Termination grounds and notice periods]

**Your Obligations:**
- [What you must do]
- [What you cannot do]

**Risks & Penalties:**
- [Consequences of violations with specific amounts/terms]

**Bottom Line:**
[One sentence summarizing if this is favorable/unfavorable and why]

Document:
{text.Substring(0, Math.Min(text.Length, 4000))}";

            var body = new
            {
                model = "gpt-4o-mini",
                messages = new[] {
                    new { role = "system", content = "You are a legal analyst who provides clear, actionable summaries with specific details. Always include exact figures, timeframes, and consequences. Be direct and practical." },
                    new { role = "user", content = prompt }
                },
                max_tokens = 800,
                temperature = 0.3
            };

            var req = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/chat/completions");
            req.Headers.Add("Authorization", $"Bearer {apiKey}");
            req.Content = JsonContent.Create(body);
            var resp = await _http.SendAsync(req);
            if (resp.IsSuccessStatusCode)
            {
                var data = JsonSerializer.Deserialize<JsonElement>(await resp.Content.ReadAsStringAsync());
                try
                {
                    var content = data.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();
                    if (!string.IsNullOrEmpty(content)) return content;
                }
                catch { }
            }
        }

        // Local fallback summary with actionable points
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("**Key Points:**");

        if (clauses != null && clauses.Count > 0)
        {
            // Group by risk level
            var highRisk = clauses.Where(c => c.Risk == "High").ToList();
            var mediumRisk = clauses.Where(c => c.Risk == "Medium").ToList();
            var neutral = clauses.Where(c => c.Risk == "Neutral").ToList();

            foreach (var c in highRisk)
            {
                sb.AppendLine($"- {c.Clause}: {c.Excerpt}");
            }
            foreach (var c in mediumRisk)
            {
                sb.AppendLine($"- {c.Clause}: {c.Excerpt}");
            }
        }

        sb.AppendLine();
        sb.AppendLine("**Bottom Line:**");
        sb.AppendLine($"This {industry} document contains {clauses.Count(c => c.Risk == "High")} high-risk clauses. Review carefully before accepting.");

        return sb.ToString();
    }
}

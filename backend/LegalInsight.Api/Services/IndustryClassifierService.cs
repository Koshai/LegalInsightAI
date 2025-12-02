using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Text.Json;

namespace LegalInsight.Api.Services;
public class IndustryClassifierService
{
    private readonly HttpClient _http;

    public IndustryClassifierService(HttpClient http)
    {
        _http = http;
    }

    public async Task<string> ClassifyAsync(string text)
    {
        // Very simple heuristic fallback: keyword match from local JSON sets.
        var setsDir = Path.Combine(Directory.GetCurrentDirectory(), "IndustryKeywordSets");
        if (Directory.Exists(setsDir))
        {
            foreach (var file in Directory.GetFiles(setsDir, "*.json"))
            {
                var list = JsonSerializer.Deserialize<List<string>>(File.ReadAllText(file)) ?? new List<string>();
                foreach (var kw in list)
                {
                    if (!string.IsNullOrWhiteSpace(kw) && text.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        var name = Path.GetFileNameWithoutExtension(file);
                        return name.First().ToString().ToUpper() + name.Substring(1); // e.g., tech -> Tech
                    }
                }
            }
        }

        // If nothing matches, default to Tech
        return await Task.FromResult("Tech");
    }
}

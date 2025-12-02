namespace LegalInsight.Core.Models;

public class SummarizeResponse
{
    public string? Industry { get; set; }
    public string? Summary { get; set; }
    public List<ClauseHit> Clauses { get; set; } = new List<ClauseHit>();
    public string? OverallRisk { get; set; }
}

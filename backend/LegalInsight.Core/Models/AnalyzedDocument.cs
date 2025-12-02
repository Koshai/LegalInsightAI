namespace LegalInsight.Core.Models;

public class AnalyzedDocument
{
    public int Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public DocumentCategory Category { get; set; }
    public string Industry { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public List<ClauseHit> Clauses { get; set; } = new List<ClauseHit>();
    public string OverallRisk { get; set; } = string.Empty;
    public DateTime AnalyzedAt { get; set; }
    public string RawText { get; set; } = string.Empty;
}

public class AnalyzedDocumentListItem
{
    public int Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public DocumentCategory Category { get; set; }
    public string Industry { get; set; } = string.Empty;
    public string OverallRisk { get; set; } = string.Empty;
    public DateTime AnalyzedAt { get; set; }
    public int ClauseCount { get; set; }
}

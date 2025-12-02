namespace LegalInsight.Core.Models;

public class SummarizeRequest
{
    public string? Text { get; set; }
    public string? Industry { get; set; }
    public string? FileName { get; set; }
    public bool SaveToHistory { get; set; } = true;
}

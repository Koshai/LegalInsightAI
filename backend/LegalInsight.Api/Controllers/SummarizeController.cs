using Microsoft.AspNetCore.Mvc;
using LegalInsight.Core.Models;
using LegalInsight.Core.Data;
using LegalInsight.Api.Services;

namespace LegalInsight.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SummarizeController : ControllerBase
{
    private readonly SummarizationService _summarizer;
    private readonly IndustryClassifierService _classifier;
    private readonly EnhancedClauseExtractionService _extractor;
    private readonly DocumentCategorizationService _categorizer;
    private readonly LegalInsightDbContext _context;

    public SummarizeController(
        SummarizationService summarizer,
        IndustryClassifierService classifier,
        EnhancedClauseExtractionService extractor,
        DocumentCategorizationService categorizer,
        LegalInsightDbContext context)
    {
        _summarizer = summarizer;
        _classifier = classifier;
        _extractor = extractor;
        _categorizer = categorizer;
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> Summarize([FromBody] SummarizeRequest req)
    {
        if (req == null || string.IsNullOrWhiteSpace(req.Text))
            return BadRequest("Text is required.");

        // Validate text length (max 1MB of text)
        if (req.Text.Length > 1_000_000)
            return BadRequest("Text is too long. Maximum allowed length is 1,000,000 characters.");

        if (req.Text.Length < 50)
            return BadRequest("Text is too short. Please provide at least 50 characters.");

        try
        {
            var industry = req.Industry;
            if (string.IsNullOrWhiteSpace(industry))
                industry = await _classifier.ClassifyAsync(req.Text);

            var clauses = await _extractor.ExtractClausesAsync(industry, req.Text);
            var summary = await _summarizer.SummarizeAsync(req.Text, industry, clauses);

            var overall = CalculateRisk(clauses);

            var response = new SummarizeResponse
            {
                Industry = industry,
                Summary = summary ?? string.Empty,
                Clauses = clauses,
                OverallRisk = overall
            };

            // Auto-save to history if requested
            if (req.SaveToHistory)
            {
                var category = _categorizer.CategorizeDocument(req.Text, req.FileName ?? "Unknown");
                var analyzedDoc = new AnalyzedDocument
                {
                    FileName = req.FileName ?? "Pasted Text",
                    Category = category,
                    Industry = industry ?? "General",
                    Summary = summary ?? string.Empty,
                    Clauses = clauses,
                    OverallRisk = overall,
                    AnalyzedAt = DateTime.UtcNow,
                    RawText = req.Text.Length > 50000 ? req.Text.Substring(0, 50000) : req.Text // Store first 50k chars
                };

                _context.AnalyzedDocuments.Add(analyzedDoc);
                await _context.SaveChangesAsync();
            }

            return Ok(response);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred while processing the document: {ex.Message}");
        }
    }

    private string CalculateRisk(List<ClauseHit> clauses)
    {
        if (clauses == null || clauses.Count == 0) return "Low";
        var score = clauses.Count(c => c.Risk == "High") * 2 + clauses.Count(c => c.Risk == "Medium");
        var avg = score / (double)clauses.Count;
        if (avg > 1.5) return "High";
        if (avg > 0.8) return "Medium";
        return "Low";
    }
}

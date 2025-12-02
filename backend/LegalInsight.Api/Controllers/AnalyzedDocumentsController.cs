using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LegalInsight.Core.Models;
using LegalInsight.Core.Data;

namespace LegalInsight.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AnalyzedDocumentsController : ControllerBase
{
    private readonly LegalInsightDbContext _context;

    public AnalyzedDocumentsController(LegalInsightDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<AnalyzedDocumentListItem>>> GetAll([FromQuery] DocumentCategory? category = null)
    {
        var query = _context.AnalyzedDocuments.AsQueryable();

        if (category.HasValue)
        {
            query = query.Where(d => d.Category == category.Value);
        }

        var documents = await query
            .OrderByDescending(d => d.AnalyzedAt)
            .Select(d => new AnalyzedDocumentListItem
            {
                Id = d.Id,
                FileName = d.FileName,
                Category = d.Category,
                Industry = d.Industry,
                OverallRisk = d.OverallRisk,
                AnalyzedAt = d.AnalyzedAt,
                ClauseCount = d.Clauses.Count
            })
            .ToListAsync();

        return Ok(documents);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AnalyzedDocument>> GetById(int id)
    {
        var document = await _context.AnalyzedDocuments.FindAsync(id);

        if (document == null)
            return NotFound();

        return Ok(document);
    }

    [HttpPost]
    public async Task<ActionResult<AnalyzedDocument>> Create([FromBody] AnalyzedDocument document)
    {
        document.AnalyzedAt = DateTime.UtcNow;
        _context.AnalyzedDocuments.Add(document);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = document.Id }, document);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var document = await _context.AnalyzedDocuments.FindAsync(id);
        if (document == null)
            return NotFound();

        _context.AnalyzedDocuments.Remove(document);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("stats")]
    public async Task<ActionResult<Dictionary<string, int>>> GetStats()
    {
        var stats = await _context.AnalyzedDocuments
            .GroupBy(d => d.Category)
            .Select(g => new { Category = g.Key, Count = g.Count() })
            .ToListAsync();

        var result = new Dictionary<string, int>();
        foreach (var stat in stats)
        {
            result[stat.Category.ToString()] = stat.Count;
        }

        return Ok(result);
    }
}

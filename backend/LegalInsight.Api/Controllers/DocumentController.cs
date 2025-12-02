using Microsoft.AspNetCore.Mvc;
using LegalInsight.Core.Models;
using LegalInsight.Core.Helpers;

namespace LegalInsight.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentController : ControllerBase
{
    [HttpPost("extract")]
    public async Task<ActionResult<Document>> Extract(IFormFile file)
    {
        if (file == null)
            return BadRequest("No file uploaded.");

        // Validate file size (max 10MB)
        if (file.Length > 10_000_000)
            return BadRequest("File is too large. Maximum file size is 10MB.");

        if (file.Length == 0)
            return BadRequest("File is empty.");

        // Validate file extension
        var allowedExtensions = new[] { ".pdf", ".txt" };
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!allowedExtensions.Contains(extension))
            return BadRequest($"File type not supported. Allowed types: {string.Join(", ", allowedExtensions)}");

        try
        {
            using var stream = file.OpenReadStream();
            var text = PdfExtractor.ExtractText(stream, file.FileName);

            if (string.IsNullOrWhiteSpace(text))
                return BadRequest("No text could be extracted from the file.");

            var doc = new Document { Title = file.FileName, RawText = text };
            return Ok(doc);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Error processing file: {ex.Message}");
        }
    }
}

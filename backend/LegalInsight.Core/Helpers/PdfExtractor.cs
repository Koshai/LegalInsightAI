using UglyToad.PdfPig;
using System.Text;

namespace LegalInsight.Core.Helpers;
public static class PdfExtractor
{
    public static string ExtractText(Stream stream, string fileName)
    {
        try
        {
            // Check if it's a PDF file by extension
            if (fileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                return ExtractFromPdf(stream);
            }
            else
            {
                // For text files or other formats, try to read as UTF-8
                using var reader = new StreamReader(stream, Encoding.UTF8);
                return reader.ReadToEnd();
            }
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to extract text from file: {ex.Message}", ex);
        }
    }

    private static string ExtractFromPdf(Stream stream)
    {
        try
        {
            using var pdfDocument = PdfDocument.Open(stream);
            var textBuilder = new StringBuilder();

            foreach (var page in pdfDocument.GetPages())
            {
                var text = page.Text;
                if (!string.IsNullOrWhiteSpace(text))
                {
                    textBuilder.AppendLine(text);
                }
            }

            var result = textBuilder.ToString().Trim();

            // If no text was extracted, provide a helpful error message
            if (string.IsNullOrWhiteSpace(result))
            {
                throw new InvalidOperationException(
                    "The PDF appears to contain no extractable text. " +
                    "This usually means the PDF is image-based (scanned document) or encrypted. " +
                    "Please try converting it to text first or use OCR software."
                );
            }

            return result;
        }
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            throw new InvalidOperationException(
                $"Failed to read PDF file. The file might be corrupted, encrypted, or in an unsupported format. Error: {ex.Message}",
                ex
            );
        }
    }
}

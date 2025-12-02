using LegalInsight.Core.Models;

namespace LegalInsight.Api.Services;

public class DocumentCategorizationService
{
    public DocumentCategory CategorizeDocument(string text, string fileName)
    {
        var lowerText = text.ToLower();
        var lowerFileName = fileName.ToLower();

        // NDA - Non-Disclosure Agreement
        if (ContainsKeywords(lowerText, lowerFileName, new[] { "nda", "non-disclosure", "confidentiality agreement", "confidential information" }))
            return DocumentCategory.NDA;

        // Privacy Policy
        if (ContainsKeywords(lowerText, lowerFileName, new[] { "privacy policy", "data protection", "personal information", "gdpr", "ccpa", "data processing" }))
            return DocumentCategory.PrivacyPolicy;

        // Terms of Service
        if (ContainsKeywords(lowerText, lowerFileName, new[] { "terms of service", "terms of use", "user agreement", "acceptable use" }))
            return DocumentCategory.TermsOfService;

        // License Agreement
        if (ContainsKeywords(lowerText, lowerFileName, new[] { "license agreement", "software license", "end user license", "eula", "licensing terms" }))
            return DocumentCategory.License;

        // Employment Agreement
        if (ContainsKeywords(lowerText, lowerFileName, new[] { "employment agreement", "employment contract", "offer letter", "job offer", "employee", "employer" }))
            return DocumentCategory.EmploymentAgreement;

        // Contract - General
        if (ContainsKeywords(lowerText, lowerFileName, new[] { "contract", "agreement", "party", "parties", "whereas" }))
            return DocumentCategory.Contract;

        // Default to Other
        return DocumentCategory.Other;
    }

    private bool ContainsKeywords(string text, string fileName, string[] keywords)
    {
        // Check if any keyword appears in text or filename
        return keywords.Any(keyword =>
            text.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
            fileName.Contains(keyword, StringComparison.OrdinalIgnoreCase));
    }
}

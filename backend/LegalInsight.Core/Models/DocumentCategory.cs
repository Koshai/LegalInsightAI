namespace LegalInsight.Core.Models;

public enum DocumentCategory
{
    Contract,
    NDA,
    PrivacyPolicy,
    TermsOfService,
    License,
    EmploymentAgreement,
    Other
}

public static class DocumentCategoryExtensions
{
    public static string ToDisplayName(this DocumentCategory category)
    {
        return category switch
        {
            DocumentCategory.Contract => "Contracts",
            DocumentCategory.NDA => "NDAs",
            DocumentCategory.PrivacyPolicy => "Privacy Policies",
            DocumentCategory.TermsOfService => "Terms of Service",
            DocumentCategory.License => "Licenses",
            DocumentCategory.EmploymentAgreement => "Employment Agreements",
            DocumentCategory.Other => "Other Documents",
            _ => "Unknown"
        };
    }

    public static string GetIcon(this DocumentCategory category)
    {
        return category switch
        {
            DocumentCategory.Contract => "📝",
            DocumentCategory.NDA => "🤐",
            DocumentCategory.PrivacyPolicy => "🔒",
            DocumentCategory.TermsOfService => "📜",
            DocumentCategory.License => "⚖️",
            DocumentCategory.EmploymentAgreement => "💼",
            DocumentCategory.Other => "📄",
            _ => "📄"
        };
    }

    public static string GetDescription(this DocumentCategory category)
    {
        return category switch
        {
            DocumentCategory.Contract => "Service agreements, vendor contracts, and business deals",
            DocumentCategory.NDA => "Non-disclosure and confidentiality agreements",
            DocumentCategory.PrivacyPolicy => "Privacy policies and data protection agreements",
            DocumentCategory.TermsOfService => "Terms of use, service terms, and user agreements",
            DocumentCategory.License => "Software licenses, IP licenses, and usage rights",
            DocumentCategory.EmploymentAgreement => "Employment contracts, offer letters, and labor agreements",
            DocumentCategory.Other => "Other legal documents",
            _ => ""
        };
    }

    public static string GetAnalysisPrompt(this DocumentCategory category)
    {
        return category switch
        {
            DocumentCategory.Contract => "Focus on payment terms, deliverables, termination clauses, liability limitations, and renewal conditions.",
            DocumentCategory.NDA => "Focus on confidentiality scope, duration, permitted disclosures, return of information, and breach consequences.",
            DocumentCategory.PrivacyPolicy => "Focus on data collection practices, third-party sharing, user rights, data retention, and compliance with regulations (GDPR, CCPA).",
            DocumentCategory.TermsOfService => "Focus on user obligations, prohibited activities, account termination, dispute resolution, and limitation of liability.",
            DocumentCategory.License => "Focus on usage rights, restrictions, attribution requirements, warranty disclaimers, and license duration.",
            DocumentCategory.EmploymentAgreement => "Focus on compensation, benefits, job responsibilities, non-compete clauses, termination conditions, and intellectual property ownership.",
            DocumentCategory.Other => "Identify key legal obligations, rights, restrictions, and potential risks.",
            _ => "Analyze the document for key legal points."
        };
    }
}

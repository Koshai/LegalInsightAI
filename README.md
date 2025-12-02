# LegalInsightAI

> AI-powered legal document analysis platform with automatic categorization, risk assessment, and intelligent clause extraction

![License](https://img.shields.io/badge/license-MIT-blue.svg)
![.NET](https://img.shields.io/badge/.NET-9.0-purple.svg)
![Blazor](https://img.shields.io/badge/Blazor-Server-blue.svg)

## Overview

LegalInsightAI is a comprehensive legal document analysis platform that helps individuals and businesses understand complex legal documents through AI-powered insights. Upload any legal document (contracts, NDAs, privacy policies, etc.) and receive:

- **Plain-English summaries** tailored to your industry
- **Automatic document categorization** into 7 predefined categories
- **Risk assessment** with highlighted high-risk clauses
- **Clause extraction** with contextual excerpts
- **Document history** with powerful filtering and search capabilities

## Features

### 🎯 Smart Document Analysis
- **Automatic Categorization**: Documents are intelligently categorized into:
  - 📝 Contracts - Service agreements, vendor contracts
  - 🤐 NDAs - Non-disclosure and confidentiality agreements
  - 🔒 Privacy Policies - Data protection documents (GDPR, CCPA)
  - 📜 Terms of Service - User agreements and terms of use
  - ⚖️ Licenses - Software licenses and IP agreements
  - 💼 Employment Agreements - Job contracts and offer letters
  - 📄 Other Documents - Miscellaneous legal documents

### 🧠 Industry-Aware Analysis
- Automatically detects document industry context (Tech, Finance, Healthcare, E-commerce, Real Estate, etc.)
- Applies industry-specific analysis and clause extraction
- Customized risk assessment based on industry standards

### 📊 Modern Dashboard
- Real-time statistics (total documents, risk levels)
- Category-based organization with visual cards
- Recent document quick access
- Responsive grid layout inspired by 2025 Bento design trends

### 🔍 Advanced Document History
- Filter documents by category
- Full-text search capabilities
- Click to view detailed analysis in modal
- Delete unwanted analyses
- Sort by date, risk, or category

### 🎨 Beautiful UI/UX
- Modern card-based layout
- Smooth animations and transitions
- Color-coded risk indicators (Green/Yellow/Red)
- Responsive design for all screen sizes
- Clean, professional typography

### 📁 File Support
- **PDF Documents**: Automatic text extraction using PdfPig
- **Text Files**: Direct upload support
- **Paste Text**: Manual text input option
- **File Size**: Up to 10MB per document

## Technology Stack

### Backend
- **.NET 9.0** - Latest .NET framework
- **ASP.NET Core Web API** - RESTful API architecture
- **Entity Framework Core 8.0** - ORM with SQLite database
- **Swagger/OpenAPI** - API documentation
- **PdfPig** - PDF text extraction library

### Frontend
- **Blazor Server** - Interactive web UI framework
- **Server-Side Rendering** - Fast initial load
- **Real-time Updates** - SignalR-powered interactivity
- **Modern CSS** - Custom design system with CSS variables

### Database
- **SQLite** - Lightweight, embedded database
- **Automatic Migrations** - Database created on first run
- **JSON Storage** - Clause data stored as JSON in database

### AI/NLP Components
- **Industry Classification** - Keyword-based industry detection
- **Clause Extraction** - Pattern matching for legal clauses
- **Risk Assessment** - Multi-factor risk scoring
- **Text Summarization** - Context-aware summarization
- **Document Categorization** - ML-ready categorization service

## Architecture

```
LegalInsightAI/
├── backend/
│   ├── LegalInsight.Api/          # REST API Controllers & Services
│   │   ├── Controllers/
│   │   │   ├── DocumentController.cs
│   │   │   ├── SummarizeController.cs
│   │   │   └── AnalyzedDocumentsController.cs
│   │   ├── Services/
│   │   │   ├── SummarizationService.cs
│   │   │   ├── IndustryClassifierService.cs
│   │   │   ├── EnhancedClauseExtractionService.cs
│   │   │   └── DocumentCategorizationService.cs
│   │   └── Program.cs
│   └── LegalInsight.Core/         # Shared Models & Data
│       ├── Models/
│       │   ├── Document.cs
│       │   ├── AnalyzedDocument.cs
│       │   ├── DocumentCategory.cs
│       │   ├── SummarizeRequest.cs
│       │   ├── SummarizeResponse.cs
│       │   └── ClauseHit.cs
│       ├── Data/
│       │   └── LegalInsightDbContext.cs
│       └── Helpers/
│           └── PdfExtractor.cs
├── frontend/
│   └── LegalInsight.Blazor/       # Blazor Server UI
│       ├── Pages/
│       │   ├── Index.razor        # Dashboard
│       │   ├── Upload.razor       # Document Upload & Analysis
│       │   └── History.razor      # Document History
│       ├── Shared/
│       │   └── MainLayout.razor
│       └── wwwroot/css/
│           └── modern.css         # Custom styling
└── README.md
```

## Installation & Setup

### Prerequisites
- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- Git
- A code editor (Visual Studio, VS Code, or Rider)

### Clone Repository
```bash
git clone <repository-url>
cd LegalInsightAI
```

### Install Dependencies
Dependencies are automatically restored when you build the project:
```bash
dotnet restore
```

### Configuration
The application uses SQLite and requires no additional configuration. The database file (`legalinsight.db`) is created automatically on first run.

Optional: Set OpenAI API key for enhanced summarization (if you plan to integrate OpenAI):
```bash
# Windows (PowerShell)
$env:OPENAI_API_KEY="your-api-key-here"

# macOS/Linux
export OPENAI_API_KEY="your-api-key-here"
```

## Running the Application

### Option 1: Run Both Services Separately (Recommended)

**Terminal 1 - Backend API:**
```bash
cd backend/LegalInsight.Api
dotnet run
```
Backend will start at: `http://localhost:5000`

**Terminal 2 - Frontend:**
```bash
cd frontend/LegalInsight.Blazor
dotnet run
```
Frontend will start at: `http://localhost:5001`

### Option 2: Using Visual Studio
1. Open `LegalInsightAI.sln`
2. Set multiple startup projects (both API and Blazor)
3. Press F5 to run

### Access the Application
Open your browser and navigate to: **http://localhost:5001**

## Usage Guide

### 1. Analyzing a Document

**Upload Method:**
1. Navigate to "Analyze Document" page
2. Click "Upload File" tab
3. Select a PDF or TXT file (max 10MB)
4. Click "Analyze Document"

**Paste Method:**
1. Navigate to "Analyze Document" page
2. Click "Paste Text" tab
3. Paste your document text
4. Click "Analyze Document"

### 2. Viewing Results
After analysis, you'll see:
- **Industry Badge**: Detected industry context
- **Risk Level**: Overall risk assessment (High/Medium/Low)
- **Summary**: Plain-English summary of the document
- **Key Clauses**: Extracted clauses with risk ratings and excerpts

### 3. Document History
- Click "View History" to see all analyzed documents
- Filter by category using the chips at the top
- Click any document to view full details
- Delete unwanted documents

### 4. Dashboard
- View statistics (total documents, risk breakdown)
- Browse by category
- Quick access to recent analyses

## API Endpoints

### Document Management
```
POST   /api/document/extract          # Extract text from uploaded file
GET    /api/analyzeddocuments         # Get all analyzed documents
GET    /api/analyzeddocuments/{id}    # Get specific document
POST   /api/analyzeddocuments         # Save analyzed document
DELETE /api/analyzeddocuments/{id}    # Delete document
GET    /api/analyzeddocuments/stats   # Get category statistics
```

### Analysis
```
POST   /api/summarize                 # Analyze and summarize document
```

### API Documentation
Swagger UI is available at: `http://localhost:5000/swagger`

## Database Schema

### AnalyzedDocuments Table
| Column       | Type     | Description                    |
|-------------|----------|--------------------------------|
| Id          | INTEGER  | Primary key (auto-increment)   |
| FileName    | TEXT     | Original filename              |
| Category    | INTEGER  | Document category enum         |
| Industry    | TEXT     | Detected industry              |
| Summary     | TEXT     | Generated summary              |
| Clauses     | TEXT     | JSON array of extracted clauses|
| OverallRisk | TEXT     | Risk level (High/Medium/Low)   |
| AnalyzedAt  | TEXT     | Timestamp (UTC)                |
| RawText     | TEXT     | Original document text (50k max)|

## Development

### Project Structure
- **Backend API** (`LegalInsight.Api`): RESTful web services
- **Core Library** (`LegalInsight.Core`): Shared models and data access
- **Frontend** (`LegalInsight.Blazor`): Server-side Blazor UI

### Building
```bash
# Build entire solution
dotnet build

# Build specific project
dotnet build backend/LegalInsight.Api
dotnet build frontend/LegalInsight.Blazor
```

### Running Tests
```bash
dotnet test
```

### Code Style
- Follow C# coding conventions
- Use async/await for I/O operations
- Prefer dependency injection
- Add XML comments to public APIs

## Troubleshooting

### Common Issues

**Port Already in Use:**
```bash
# Check what's using port 5000 or 5001
netstat -ano | findstr :5000

# Kill the process or change ports in Program.cs
```

**Database Locked:**
```bash
# Stop all running instances
# Delete legalinsight.db files
# Restart the application
```

**PDF Text Extraction Fails:**
- Ensure PDF is not password-protected
- Scanned PDFs (images) require OCR (not currently supported)
- Try converting PDF to text first

**Build Errors:**
```bash
# Clean and rebuild
dotnet clean
dotnet restore
dotnet build
```

## Roadmap

### Planned Features
- [ ] OpenAI integration for advanced summarization
- [ ] OCR support for scanned documents
- [ ] Bulk document upload
- [ ] Document comparison tool
- [ ] Export to PDF/Word
- [ ] User authentication and multi-tenancy
- [ ] Advanced search with filters
- [ ] Document versioning
- [ ] Email notifications
- [ ] REST API rate limiting
- [ ] Docker containerization
- [ ] Cloud deployment guides (Azure, AWS)

### Enhancement Ideas
- Machine learning model training for better categorization
- Natural Language Processing improvements
- Integration with document signing services
- Collaboration features (comments, sharing)
- Mobile app (Xamarin/MAUI)
- Browser extensions
- Slack/Teams integration

## Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

1. Fork the repository
2. Create your feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## License

This project is licensed under the MIT License - see the LICENSE file for details.

## Acknowledgments

- **UglyToad.PdfPig** - PDF text extraction
- **Entity Framework Core** - Database ORM
- **Blazor** - Web UI framework
- **Modern UI Design** - Inspired by 2025 Bento Grid trends

## Support

For issues, questions, or suggestions:
- Open an issue on GitHub
- Contact: [your-email@example.com]

## Screenshots

### Dashboard
![Dashboard](docs/screenshots/dashboard.png)

### Document Analysis
![Analysis](docs/screenshots/analysis.png)

### History with Filtering
![History](docs/screenshots/history.png)

---

**Built with ❤️ using .NET 9 and Blazor**


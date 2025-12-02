using Microsoft.OpenApi.Models;
using Microsoft.EntityFrameworkCore;
using LegalInsight.Core.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "LegalInsight API", Version = "v1" });
});
builder.Services.AddHttpClient();

// Add Database
builder.Services.AddDbContext<LegalInsightDbContext>(options =>
    options.UseSqlite("Data Source=legalinsight.db"));

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5001", "https://localhost:5002")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Custom services
builder.Services.AddScoped<LegalInsight.Api.Services.SummarizationService>();
builder.Services.AddScoped<LegalInsight.Api.Services.IndustryClassifierService>();
builder.Services.AddScoped<LegalInsight.Api.Services.EnhancedClauseExtractionService>();
builder.Services.AddScoped<LegalInsight.Api.Services.DocumentCategorizationService>();

var app = builder.Build();

// Create database and apply migrations
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<LegalInsightDbContext>();
    db.Database.EnsureCreated();
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("AllowFrontend");

app.UseRouting();
app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
});

app.Run();

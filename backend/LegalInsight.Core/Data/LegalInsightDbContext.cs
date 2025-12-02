using Microsoft.EntityFrameworkCore;
using LegalInsight.Core.Models;
using System.Text.Json;

namespace LegalInsight.Core.Data;

public class LegalInsightDbContext : DbContext
{
    public DbSet<AnalyzedDocument> AnalyzedDocuments { get; set; }

    public LegalInsightDbContext(DbContextOptions<LegalInsightDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AnalyzedDocument>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FileName).IsRequired().HasMaxLength(500);
            entity.Property(e => e.Category).IsRequired();
            entity.Property(e => e.Industry).HasMaxLength(100);
            entity.Property(e => e.Summary).IsRequired();
            entity.Property(e => e.OverallRisk).HasMaxLength(50);
            entity.Property(e => e.AnalyzedAt).IsRequired();
            entity.Property(e => e.RawText).IsRequired();

            // Store Clauses as JSON
            entity.Property(e => e.Clauses)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => JsonSerializer.Deserialize<List<ClauseHit>>(v, (JsonSerializerOptions?)null) ?? new List<ClauseHit>()
                );
        });
    }
}

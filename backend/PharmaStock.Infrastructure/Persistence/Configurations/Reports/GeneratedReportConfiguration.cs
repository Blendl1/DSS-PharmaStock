using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmaStock.Domain.Reports;

namespace PharmaStock.Infrastructure.Persistence.Configurations.Reports;

public class GeneratedReportConfiguration : IEntityTypeConfiguration<GeneratedReport>
{
    public void Configure(EntityTypeBuilder<GeneratedReport> builder)
    {
        builder.ToTable("GeneratedReports");

        builder.Property(r => r.ReportType).HasConversion<string>().HasMaxLength(30);
        builder.Property(r => r.Title).HasMaxLength(150).IsRequired();
        builder.Property(r => r.Parameters).HasMaxLength(300);
        builder.Property(r => r.Format).HasMaxLength(10).IsRequired();
        builder.Property(r => r.GeneratedBy).HasMaxLength(100).IsRequired();

        builder.HasIndex(r => r.GeneratedAt);
    }
}

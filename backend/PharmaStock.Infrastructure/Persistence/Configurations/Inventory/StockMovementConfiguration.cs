using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmaStock.Domain.Inventory;
using PharmaStock.Domain.Medicines;

namespace PharmaStock.Infrastructure.Persistence.Configurations.Inventory;

public class StockMovementConfiguration : IEntityTypeConfiguration<StockMovement>
{
    public void Configure(EntityTypeBuilder<StockMovement> builder)
    {
        builder.ToTable("StockMovements");

        builder.Property(m => m.MovementType).HasConversion<string>().HasMaxLength(20);
        builder.Property(m => m.Reason).HasMaxLength(250);
        builder.Property(m => m.PerformedBy).HasMaxLength(100).IsRequired();

        builder.HasOne(m => m.Batch)
            .WithMany()
            .HasForeignKey(m => m.BatchId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Medicine>()
            .WithMany()
            .HasForeignKey(m => m.MedicineId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(m => m.OccurredAt);
        builder.HasIndex(m => new { m.MedicineId, m.OccurredAt });
    }
}

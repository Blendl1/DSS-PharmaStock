using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmaStock.Domain.Inventory;
using PharmaStock.Domain.Medicines;
using PharmaStock.Domain.Supplies;

namespace PharmaStock.Infrastructure.Persistence.Configurations.Inventory;

public class BatchConfiguration : IEntityTypeConfiguration<Batch>
{
    public void Configure(EntityTypeBuilder<Batch> builder)
    {
        builder.ToTable("Batches", t =>
        {
            t.HasCheckConstraint("CK_Batches_QuantityOnHand", "[QuantityOnHand] >= 0");
            t.HasCheckConstraint("CK_Batches_QuantityReceived", "[QuantityReceived] >= 0");
            t.HasCheckConstraint("CK_Batches_UnitCost", "[UnitCost] >= 0");
        });

        builder.Property(b => b.BatchNumber).HasMaxLength(50).IsRequired();
        builder.Property(b => b.UnitCost).HasPrecision(10, 2);
        builder.Property(b => b.Status).HasConversion<string>().HasMaxLength(20);

        // Optimistic concurrency: two users dispensing from the same batch at the same
        // time cannot both succeed with stale quantities.
        builder.Property(b => b.RowVersion).IsRowVersion();

        builder.HasOne<Medicine>()
            .WithMany()
            .HasForeignKey(b => b.MedicineId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<SupplyItem>()
            .WithMany()
            .HasForeignKey(b => b.SupplyItemId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(b => new { b.MedicineId, b.BatchNumber }).IsUnique();
        builder.HasIndex(b => b.ExpirationDate);
    }
}

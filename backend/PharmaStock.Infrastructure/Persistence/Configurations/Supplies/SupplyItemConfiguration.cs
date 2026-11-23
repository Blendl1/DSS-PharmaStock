using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmaStock.Domain.Medicines;
using PharmaStock.Domain.Supplies;

namespace PharmaStock.Infrastructure.Persistence.Configurations.Supplies;

public class SupplyItemConfiguration : IEntityTypeConfiguration<SupplyItem>
{
    public void Configure(EntityTypeBuilder<SupplyItem> builder)
    {
        builder.ToTable("SupplyItems", t =>
        {
            t.HasCheckConstraint("CK_SupplyItems_OrderedQuantity", "[OrderedQuantity] > 0");
            t.HasCheckConstraint("CK_SupplyItems_ReceivedQuantity", "[ReceivedQuantity] IS NULL OR [ReceivedQuantity] >= 0");
            t.HasCheckConstraint("CK_SupplyItems_UnitCost", "[UnitCost] >= 0");
        });

        builder.Property(i => i.UnitCost).HasPrecision(10, 2);
        builder.Property(i => i.BatchNumber).HasMaxLength(50);

        builder.Ignore(i => i.EffectiveQuantity);
        builder.Ignore(i => i.LineTotal);

        // Foreign key to the catalog without a navigation property: the Supply module only
        // stores the id and asks IMedicineCatalog for details.
        builder.HasOne<Medicine>()
            .WithMany()
            .HasForeignKey(i => i.MedicineId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

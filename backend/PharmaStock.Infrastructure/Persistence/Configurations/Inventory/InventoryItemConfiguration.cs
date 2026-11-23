using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmaStock.Domain.Inventory;
using PharmaStock.Domain.Medicines;

namespace PharmaStock.Infrastructure.Persistence.Configurations.Inventory;

public class InventoryItemConfiguration : IEntityTypeConfiguration<InventoryItem>
{
    public void Configure(EntityTypeBuilder<InventoryItem> builder)
    {
        builder.ToTable("InventoryItems", t => t.HasCheckConstraint("CK_InventoryItems_MinimumStockLevel", "[MinimumStockLevel] >= 0"));

        builder.Property(i => i.StorageLocation).HasMaxLength(50);

        builder.HasOne<Medicine>()
            .WithOne()
            .HasForeignKey<InventoryItem>(i => i.MedicineId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(i => i.MedicineId).IsUnique();
    }
}

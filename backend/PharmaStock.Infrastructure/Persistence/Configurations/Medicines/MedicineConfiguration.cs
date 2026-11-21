using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmaStock.Domain.Medicines;

namespace PharmaStock.Infrastructure.Persistence.Configurations.Medicines;

public class MedicineConfiguration : IEntityTypeConfiguration<Medicine>
{
    public void Configure(EntityTypeBuilder<Medicine> builder)
    {
        builder.ToTable("Medicines", t => t.HasCheckConstraint("CK_Medicines_UnitPrice", "[UnitPrice] >= 0"));

        builder.Property(m => m.Name).HasMaxLength(150).IsRequired();
        builder.Property(m => m.ActiveIngredient).HasMaxLength(150).IsRequired();
        builder.Property(m => m.Description).HasMaxLength(1000);
        builder.Property(m => m.Manufacturer).HasMaxLength(150).IsRequired();
        builder.Property(m => m.Barcode).HasMaxLength(50);
        builder.Property(m => m.Strength).HasMaxLength(50).IsRequired();
        builder.Property(m => m.DosageForm).HasConversion<string>().HasMaxLength(30);
        builder.Property(m => m.UnitPrice).HasPrecision(10, 2);

        builder.HasOne(m => m.Category)
            .WithMany(c => c.Medicines)
            .HasForeignKey(m => m.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(m => m.Barcode).IsUnique().HasFilter("[Barcode] IS NOT NULL");
        builder.HasIndex(m => m.Name);
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmaStock.Domain.Supplies;

namespace PharmaStock.Infrastructure.Persistence.Configurations.Supplies;

public class SupplyConfiguration : IEntityTypeConfiguration<Supply>
{
    public void Configure(EntityTypeBuilder<Supply> builder)
    {
        builder.ToTable("Supplies");

        builder.Property(s => s.ReferenceNumber).HasMaxLength(30).IsRequired();
        builder.Property(s => s.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(s => s.Notes).HasMaxLength(500);
        builder.Property(s => s.CreatedBy).HasMaxLength(100).IsRequired();
        builder.Property(s => s.ReceivedBy).HasMaxLength(100);

        builder.Ignore(s => s.TotalCost);
        builder.Ignore(s => s.IsEditable);

        builder.HasOne(s => s.Supplier)
            .WithMany(p => p.Supplies)
            .HasForeignKey(s => s.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(s => s.Items)
            .WithOne(i => i.Supply)
            .HasForeignKey(i => i.SupplyId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(s => s.ReferenceNumber).IsUnique();
        builder.HasIndex(s => new { s.Status, s.OrderDate });
    }
}

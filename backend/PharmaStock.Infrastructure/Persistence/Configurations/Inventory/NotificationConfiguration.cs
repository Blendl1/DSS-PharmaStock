using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmaStock.Domain.Inventory;
using PharmaStock.Domain.Medicines;

namespace PharmaStock.Infrastructure.Persistence.Configurations.Inventory;

public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.ToTable("Notifications");

        builder.Property(n => n.Type).HasConversion<string>().HasMaxLength(20);
        builder.Property(n => n.Severity).HasConversion<string>().HasMaxLength(20);
        builder.Property(n => n.Title).HasMaxLength(150).IsRequired();
        builder.Property(n => n.Message).HasMaxLength(500).IsRequired();

        builder.HasOne<Medicine>()
            .WithMany()
            .HasForeignKey(n => n.MedicineId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(n => n.Batch)
            .WithMany()
            .HasForeignKey(n => n.BatchId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(n => new { n.IsRead, n.CreatedAt });
    }
}

using IMS.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IMS.Infrastructure.Configurations;

public class StockAdjustmentsConfiguration: IEntityTypeConfiguration<StockAdjustments>
{


    public void Configure(EntityTypeBuilder<StockAdjustments> builder)
    {
        builder.ToTable("StockAdjustments");
        builder.HasKey(a => a.Id);

            builder.Property(a => a.Reason)
                  .IsRequired()
                  .HasMaxLength(500);

            builder.Property(a => a.AdjustmentDate)
                  .IsRequired()
                  .HasDefaultValueSql("NOW()");

            builder.HasOne(a => a.Products)
                  .WithMany(p => p.StockAdjustments)
                  .HasForeignKey(a => a.ProductId)
                  .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(a => a.ProductId).HasDatabaseName("IX_StockAdjustments_ProductId");
    }
}

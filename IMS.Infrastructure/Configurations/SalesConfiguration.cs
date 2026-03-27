using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using IMS.Domain.Models;

namespace IMS.Infrastructure.Configurations;

public class SalesConfiguration : IEntityTypeConfiguration<Sales>
{
    public void Configure(EntityTypeBuilder<Sales> builder)
    {
        builder.ToTable("Sales");

        builder.HasKey(s => s.Id);

            builder.Property(s => s.QuantitySold)
                  .IsRequired();

            builder.Property(s => s.SaleDate)
                  .IsRequired()
                  .HasDefaultValueSql("NOW()");

            builder.HasOne(s => s.Products)
                  .WithMany(p => p.Sales)
                  .HasForeignKey(s => s.ProductId)
                  .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(s => s.SaleDate).HasDatabaseName("IX_Sales_SaleDate");
            builder.HasIndex(s => s.ProductId).HasDatabaseName("IX_Sales_ProductId");
    }
}

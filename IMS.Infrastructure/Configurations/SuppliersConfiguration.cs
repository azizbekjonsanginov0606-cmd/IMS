using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using IMS.Domain.Models;

namespace IMS.Infrastructure.Configurations;

public class SuppliersConfiguration : IEntityTypeConfiguration<Suppliers>
{


    public void Configure(EntityTypeBuilder<Suppliers> builder)
    {
        builder.ToTable("Suppliers");
        
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Name)
              .IsRequired()
              .HasMaxLength(200);

        builder.Property(s => s.Phone)
                      .IsRequired()
                      .HasMaxLength(20);
    }
}

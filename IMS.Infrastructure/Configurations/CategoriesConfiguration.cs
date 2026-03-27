using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using IMS.Domain.Models;

namespace IMS.Infrastructure.Configurations;

public class CategoriesConfiguration : IEntityTypeConfiguration<Categories>
{
    public void Configure(EntityTypeBuilder<Categories> builder)
    {
        builder.ToTable("Categories");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
              .IsRequired()
              .HasMaxLength(100);

        builder.HasIndex(c => c.Name)
              .IsUnique()
              .HasDatabaseName("IX_Categories_Name_Unique");
    }
}

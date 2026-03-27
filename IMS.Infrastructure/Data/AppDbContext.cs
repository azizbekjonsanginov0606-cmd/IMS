using Microsoft.EntityFrameworkCore;
using IMS.Domain.Models;
using IMS.Infrastructure.Configurations;
namespace IMS.Infrastructure.Data;
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){}
    public DbSet<Products> Products { get; set; }
    public DbSet<Categories> Categories { get; set; }
    public DbSet<Sales> Sales { get; set; }
    public DbSet<Suppliers> Suppliers { get; set; }
    public DbSet<StockAdjustments> StockAdjustments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AppDbContext).Assembly
        );
    }
}

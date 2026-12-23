using SimpleShop.Entities;
using Microsoft.EntityFrameworkCore;

namespace SimpleShop.Data;

public class ShopDbContext(DbContextOptions<ShopDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        var product = builder.Entity<Product>();
        product.ToTable("Products", table =>
        {
            table.HasCheckConstraint("CK_Price", "Price > 0");
            table.HasCheckConstraint("CK_Stock", "Stock >= 0");
        });
        product.Property(p => p.Name).HasMaxLength(150);
        product.Property(p => p.Version).IsRowVersion();
    }
}

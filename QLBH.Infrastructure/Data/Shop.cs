using Microsoft.EntityFrameworkCore;
using QLBH.Domain;
namespace QLBH.Infrastructure;

public class Shop(DbContextOptions<Shop> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Purchase> Purchases => Set<Purchase>();
    public DbSet<PurchaseLine> PurchaseLines => Set<PurchaseLine>();
    public DbSet<Coupon> Coupons => Set<Coupon>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    public DbSet<UserSession> UserSessions => Set<UserSession>();
    public DbSet<PasswordResetToken> PasswordResetTokens => Set<PasswordResetToken>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        var u = b.Entity<User>();
        u.HasAlternateKey(x => x.Email);
        u.Property(x => x.Email).UseCollation("Latin1_General_100_CI_AS");
        u.Property(x => x.Role).HasDefaultValue("Customer");
        u.ToTable(t => t.HasCheckConstraint("CK_User", "LEN(LTRIM(FullName))>0 AND LEN(PasswordHash)>0 AND LEN(Email)>0 AND Role IN ('Admin','Customer')"));
        var p = b.Entity<Product>();
        var cart = b.Entity<CartItem>();
        var order = b.Entity<Purchase>();
        order.HasOne<User>().WithMany().HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.SetNull);
        order.HasIndex(x => new { x.CustomerId, x.Id });
        order.Property(x => x.Total).HasPrecision(29, 2);
        order.Property(x => x.Discount).HasPrecision(29, 2);
        order.ToTable(t => t.HasCheckConstraint("CK_PurchaseTotal", "Total > 0 AND Discount BETWEEN 0 AND Total"));
        var line = b.Entity<PurchaseLine>();
        line.HasKey(x => new { x.PurchaseId, x.ProductId });
        line.Property(x => x.Price).HasPrecision(18, 2);
        line.ToTable(t => t.HasCheckConstraint("CK_PurchaseLine", "Price > 0 AND Quantity > 0"));
        b.Entity<Coupon>().ToTable(t => t.HasCheckConstraint("CK_Coupon",
            "[Percent] BETWEEN 1 AND 100 AND MaxDiscount > 0"));
        b.Entity<Coupon>().HasData(new Coupon { Code = "SHOP15", Percent = 15, MaxDiscount = 100_000 });
        cart.HasKey(x => new { x.UserId, x.ProductId });
        cart.HasOne<User>().WithMany().HasForeignKey(x => x.UserId);
        cart.ToTable(t => t.HasCheckConstraint("CK_CartQuantity", "Quantity > 0"));
        p.Property(x => x.Price).IsConcurrencyToken();
        p.Property(x => x.Stock).IsConcurrencyToken();
        var movement = b.Entity<StockMovement>();
        movement.HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.SetNull);
        movement.HasIndex(x => new { x.ProductId, x.Id });
        movement.ToTable(t => t.HasCheckConstraint("CK_StockMovement",
            "[Before] >= 0 AND [After] >= 0 AND [Before] <> [After] AND LEN(Reason)>0"));
        p.Property(x => x.Price).HasPrecision(18, 2);
        p.Property(x => x.Name).UseCollation("Vietnamese_100_CI_AI");
        p.HasIndex(x => x.Name); p.HasIndex(x => x.Price); p.HasIndex(x => new { x.Category, x.Color, x.Size });
        p.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Inventory", "Price>=0 AND Stock>=0");
            t.HasCheckConstraint("CK_Product", "LEN(LTRIM(Name))>0 AND LEN(LTRIM(Category))>0 AND LEN(LTRIM(Color))>0 AND Size IN ('S','M','L','XL','XXL')");
        });
        b.Entity<UserSession>().HasIndex(x => x.RefreshTokenHash).IsUnique();
        b.Entity<PasswordResetToken>().HasIndex(x => x.TokenHash).IsUnique();
        b.Entity<UserSession>().ToTable(t => t.HasCheckConstraint("CK_Session", "ExpiresAt>CreatedAt AND LEN(RefreshTokenHash)=64"));
        b.Entity<PasswordResetToken>().ToTable(t => t.HasCheckConstraint("CK_Reset", "ExpiresAt>CreatedAt AND LEN(TokenHash)=64"));
    }
}

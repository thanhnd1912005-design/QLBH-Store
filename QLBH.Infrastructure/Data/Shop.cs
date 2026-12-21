using Microsoft.EntityFrameworkCore;
using QLBH.Domain;
namespace QLBH.Infrastructure;

public class Shop(DbContextOptions<Shop> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Product> Products => Set<Product>();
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

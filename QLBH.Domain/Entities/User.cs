using System.ComponentModel.DataAnnotations;
namespace QLBH.Domain;

public class User
{
    public int Id { get; set; }
    [MaxLength(100)] public string FullName { get; set; } = "";
    [MaxLength(255)] public string Email { get; set; } = "";
    [ConcurrencyCheck] public string PasswordHash { get; set; } = "";
    [MaxLength(20)] public string? Phone { get; set; }
    [MaxLength(10)] public string Role { get; set; } = "Customer";
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public Profile Public() => new(Id, FullName, Email, Phone, Role);
}
public class UserSession
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    [MaxLength(64)] public string RefreshTokenHash { get; set; } = "";
    public DateTime ExpiresAt { get; set; }
    [ConcurrencyCheck] public DateTime? RevokedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
public class PasswordResetToken
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    [MaxLength(64)] public string TokenHash { get; set; } = "";
    public DateTime ExpiresAt { get; set; }
    [ConcurrencyCheck] public DateTime? UsedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

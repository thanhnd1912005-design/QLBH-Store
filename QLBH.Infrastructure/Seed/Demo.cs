using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using QLBH.Domain;
namespace QLBH.Infrastructure;

public static class Demo
{
    public static async Task Seed(Shop db, string password)
    {
        await using var tx = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        if (await db.Users.AnyAsync() || await db.Products.AnyAsync()) return;
        using var reader = new StreamReader(typeof(Demo).Assembly.GetManifestResourceStream("QLBH.Infrastructure.seed.sql")!);
        await db.Database.ExecuteSqlRawAsync(await reader.ReadToEndAsync());
        var names = "An Bình Châu Dũng Giang Hà Hải Hạnh Hùng Khoa Lan Linh Minh Nam Ngọc Phúc Quân Sơn Thảo Yến".Split();
        var now = DateTime.UtcNow;
        for (int i = 0; i < 20; i++)
        {
            var u = new User { FullName = (i % 2 == 0 ? "Nguyễn Minh " : "Trần Thanh ") + names[i], Email = $"{(i < 2 ? "admin" : "customer")}{i + 1}@example.test", Phone = $"00000000{i:00}", Role = i < 2 ? "Admin" : "Customer", CreatedAt = now.AddDays(-31) };
            u.PasswordHash = new PasswordHasher<User>().HashPassword(u, password);
            db.UserSessions.Add(new() { User = u, RefreshTokenHash = Convert.ToHexString(RandomNumberGenerator.GetBytes(32)), CreatedAt = now.AddDays(-30), ExpiresAt = now.AddDays(-23), RevokedAt = now.AddDays(-29) });
            db.PasswordResetTokens.Add(new() { User = u, TokenHash = Convert.ToHexString(RandomNumberGenerator.GetBytes(32)), CreatedAt = now.AddDays(-20), ExpiresAt = now.AddDays(-20).AddMinutes(15), UsedAt = now.AddDays(-20).AddMinutes(2) });
        }
        await db.SaveChangesAsync(); await tx.CommitAsync();
    }
}

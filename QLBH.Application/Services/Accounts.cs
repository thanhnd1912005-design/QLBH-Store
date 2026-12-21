using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QLBH.Domain;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;
namespace QLBH.Application;

public record RegisterInput([Required, MaxLength(100)] string FullName, [EmailAddress, Required, MaxLength(255)] string Email, [Phone, MaxLength(20)] string? Phone, [Required, StringLength(128, MinimumLength = 8)] string Password);
public record Credentials([Required, EmailAddress] string Email, [Required, MaxLength(128)] string Password);
public record Forgot([Required, EmailAddress] string Email);
public record Reset([Required] string Token, [Required, StringLength(128, MinimumLength = 8)] string NewPassword);
public class Accounts(IStore repo, ITokens tokens)
{
    readonly PasswordHasher<User> hasher = new();
    static string RandomToken() => Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
    static string Hash(string s) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s)));
    Task<User?> Find(string email) => repo.Query<User>().SingleOrDefaultAsync(u => u.Email == email.Trim().ToLowerInvariant());
    static Failure Invalid() => new(401, "Thông tin đăng nhập hoặc phiên không hợp lệ.");
    public async Task<Profile> Register(RegisterInput input)
    {
        if (await Find(input.Email) != null) throw new Failure(409, "Email đã đăng ký.");
        var u = new User { FullName = input.FullName.Trim(), Email = input.Email.Trim().ToLowerInvariant(), Phone = input.Phone };
        u.PasswordHash = hasher.HashPassword(u, input.Password);
        repo.Add(u); await repo.Save(); return u.Public();
    }
    public async Task<(LoginResult, string)> Login(Credentials input)
    {
        var u = await Find(input.Email);
        if (u == null || !u.IsActive || hasher.VerifyHashedPassword(u, u.PasswordHash, input.Password) == PasswordVerificationResult.Failed) throw Invalid();
        return await Issue(u);
    }
    async Task<(LoginResult, string)> Issue(User u)
    {
        var raw = RandomToken();
        var s = new UserSession { User = u, ExpiresAt = DateTime.UtcNow.AddDays(tokens.Days), RefreshTokenHash = Hash(raw) };
        repo.Add(s); await repo.Save();
        return (new(tokens.Sign(s), u.Public()), raw);
    }
    public async Task<(LoginResult, string)> Refresh(string raw)
    {
        var hash = Hash(raw);
        var s = await repo.Query<UserSession>().Include(x => x.User).SingleOrDefaultAsync(x => x.RefreshTokenHash == hash);
        if (s == null || s.RevokedAt != null || s.ExpiresAt <= DateTime.UtcNow || !s.User.IsActive || s.CreatedAt < s.User.UpdatedAt) throw Invalid();
        s.RevokedAt = DateTime.UtcNow;
        return await Issue(s.User);
    }
    public async Task Logout(Guid id)
    {
        var s = await repo.Query<UserSession>().SingleAsync(x => x.Id == id);
        s.RevokedAt = DateTime.UtcNow; await repo.Save();
    }
    public async Task ForgotPassword(Forgot input)
    {
        var u = await Find(input.Email); if (u == null || !u.IsActive) return;
        var raw = RandomToken();
        repo.Add(new PasswordResetToken { User = u, TokenHash = Hash(raw), ExpiresAt = DateTime.UtcNow.AddMinutes(15) });
        await repo.Save(); await tokens.Mail(u.Email, raw);
    }
    public async Task ResetPassword(Reset input)
    {
        var hash = Hash(input.Token); var now = DateTime.UtcNow;
        var t = await repo.Query<PasswordResetToken>().Include(x => x.User).SingleOrDefaultAsync(x => x.TokenHash == hash);
        if (t == null || t.UsedAt != null || t.ExpiresAt <= now || t.CreatedAt < t.User.UpdatedAt || !t.User.IsActive) throw new Failure(400, "Liên kết đã dùng hoặc hết hạn.");
        t.UsedAt = now; t.User.PasswordHash = hasher.HashPassword(t.User, input.NewPassword); t.User.UpdatedAt = now;
        foreach (var s in await repo.Query<UserSession>().Where(x => x.UserId == t.UserId && x.RevokedAt == null).ToListAsync()) s.RevokedAt = now;
        await repo.Save();
    }
}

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
public record ProfileInput([Required, MaxLength(100)] string FullName, [Phone, MaxLength(20)] string? Phone);
public record VerifyPassword([Required, MaxLength(128)] string CurrentPassword);
public record ChangePasswordInput([Required, MaxLength(128)] string CurrentPassword,
    [Required, StringLength(128, MinimumLength = 8)] string NewPassword,
    [Required, MaxLength(128)] string ConfirmPassword);
public record Reset([Required, EmailAddress, MaxLength(255)] string Email,
    [Required, RegularExpression(@"[0-9]{8}")] string Code,
    [Required, StringLength(128, MinimumLength = 8)] string NewPassword);
public class Accounts(IStore repo, ITokens tokens)
{
    readonly PasswordHasher<User> hasher = new();
    static string RandomToken() => Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
    static string Hash(string s) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s)));
    Task<User?> Find(string email) => repo.Query<User>().SingleOrDefaultAsync(u => u.Email == email.Trim().ToLowerInvariant());
    static Failure Invalid() => new(401, "Thông tin đăng nhập hoặc phiên không hợp lệ.");
    public async Task<Profile> UpdateProfile(int userId, ProfileInput input)
    {
        var user = await repo.Query<User>().SingleOrDefaultAsync(u => u.Id == userId && u.IsActive)
            ?? throw Invalid();
        user.FullName = input.FullName.Trim();
        user.Phone = string.IsNullOrWhiteSpace(input.Phone) ? null : input.Phone.Trim();
        // UpdatedAt is the session revocation cutoff for security changes.
        await repo.Save();
        return user.Public();
    }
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
    async Task<User> CheckCurrent(int id, string currentPassword)
    {
        var user = await repo.Query<User>().SingleOrDefaultAsync(u => u.Id == id && u.IsActive) ?? throw Invalid();
        if (hasher.VerifyHashedPassword(user, user.PasswordHash, currentPassword) == PasswordVerificationResult.Failed)
            throw new Failure(400, "Mật khẩu hiện tại không đúng.");
        return user;
    }

    public async Task VerifyCurrent(int id, VerifyPassword input) =>
        await CheckCurrent(id, input.CurrentPassword);

    public async Task ChangePassword(int id, ChangePasswordInput input)
    {
        // Never rely on the browser having completed the first step.
        var user = await CheckCurrent(id, input.CurrentPassword);
        if (input.NewPassword != input.ConfirmPassword) throw new Failure(400, "Mật khẩu xác nhận không khớp.");
        if (input.NewPassword == input.CurrentPassword) throw new Failure(400, "Mật khẩu mới phải khác mật khẩu hiện tại.");
        await ReplacePassword(user, input.NewPassword);
    }

    public async Task ForgotPassword(Forgot input)
    {
        var user = await Find(input.Email);
        if (user == null || !user.IsActive) return;
        var code = RandomNumberGenerator.GetInt32(100_000_000).ToString("D8");
        var now = DateTime.UtcNow;
        foreach (var old in await repo.Query<PasswordResetToken>()
            .Where(t => t.UserId == user.Id && t.UsedAt == null && t.ExpiresAt > now).ToListAsync())
            old.UsedAt = now;
        var requestId = Guid.NewGuid();
        repo.Add(new PasswordResetToken { Id = requestId, User = user, TokenHash = tokens.ResetHash(user.Id, requestId, code),
            CreatedAt = now, ExpiresAt = now.AddMinutes(15) });
        await repo.Save();
        await tokens.Mail(user.Email, code);
    }

    public async Task ResetPassword(Reset input)
    {
        var user = await Find(input.Email);
        var invalid = new Failure(400, "Mã xác thực không đúng hoặc đã hết hạn.");
        if (user == null || !user.IsActive) throw invalid;
        var now = DateTime.UtcNow;
        var token = await repo.Query<PasswordResetToken>()
            .Where(t => t.UserId == user.Id && t.UsedAt == null && t.ExpiresAt > now)
            .OrderByDescending(t => t.CreatedAt).FirstOrDefaultAsync();
        if (token == null || token.CreatedAt < user.UpdatedAt ||
            !CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(token.TokenHash),
                Encoding.ASCII.GetBytes(tokens.ResetHash(user.Id, token.Id, input.Code)))) throw invalid;
        token.UsedAt = now;
        await ReplacePassword(user, input.NewPassword);
    }

    async Task ReplacePassword(User user, string password)
    {
        var now = DateTime.UtcNow;
        user.PasswordHash = hasher.HashPassword(user, password);
        user.UpdatedAt = now;
        foreach (var session in await repo.Query<UserSession>().Where(s => s.UserId == user.Id && s.RevokedAt == null).ToListAsync())
            session.RevokedAt = now;
        await repo.Save();
    }
}
using System.IdentityModel.Tokens.Jwt;
using System.Net.Mail;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using QLBH.Domain;
using QLBH.Application;
public class Tokens(IConfiguration config, SymmetricSecurityKey key, ILogger<Tokens> log) : ITokens
{
    public int Days => config.GetValue("RefreshDays", 7);
    public string Sign(UserSession s) => new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken("QLBH", "Client",
    [new Claim("sub", s.User.Id.ToString()), new Claim("role", s.User.Role), new Claim("sid", s.Id.ToString())],
    expires: DateTime.UtcNow.AddMinutes(config.GetValue("AccessMinutes", 15)), signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)));
    public string ResetHash(int userId, Guid requestId, string code) =>
        Convert.ToHexString(System.Security.Cryptography.HMACSHA256.HashData(key.Key,
            System.Text.Encoding.UTF8.GetBytes($"qlbh:password-reset:{userId}:{requestId:N}:{code}")));

    public async Task Mail(string email, string token)
    {
        using var smtp = new SmtpClient("127.0.0.1", 1025);
        using var mail = new MailMessage("shop@example.test", email, "QLBH · Đặt lại mật khẩu", $"Mã xác thực của bạn: {token}\nMã có hiệu lực trong 15 phút. Không chia sẻ mã này với bất kỳ ai.");
        try { await smtp.SendMailAsync(mail); } catch (SmtpException) { log.LogError("SMTP unavailable"); }
    }
}

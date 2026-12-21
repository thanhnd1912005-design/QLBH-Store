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
    public async Task Mail(string email, string token)
    {
        using var smtp = new SmtpClient("127.0.0.1", 1025);
        using var mail = new MailMessage("shop@example.test", email, "QLBH · Đặt lại mật khẩu", $"Liên kết có hiệu lực 15 phút: {config["Site"]}/reset-password#token={token}");
        try { await smtp.SendMailAsync(mail); } catch (SmtpException) { log.LogError("SMTP unavailable"); }
    }
}

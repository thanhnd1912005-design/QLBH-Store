using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using QLBH.Application;
using QLBH.Domain;
[ApiController, Route("api/v1/auth")]
public class AuthController(Accounts accounts, ITokens tokens) : ControllerBase
{
    CookieOptions Options() => new() { HttpOnly = true, SameSite = SameSiteMode.Strict, Secure = Request.IsHttps, Path = "/api/v1/auth", Expires = DateTimeOffset.UtcNow.AddDays(tokens.Days) };
    IActionResult Issue((LoginResult data, string raw) pair)
    {
        Response.Cookies.Append("refresh", pair.raw, Options()); Response.Headers.CacheControl = "no-store"; return Ok(pair.data);
    }
    [HttpPost("register")] public async Task<IActionResult> Register(RegisterInput input) => Created("/api/v1/me", await accounts.Register(input));
    [HttpPost("login")] public async Task<IActionResult> Login(Credentials input) => Issue(await accounts.Login(input));
    [HttpPost("refresh")] public async Task<IActionResult> Refresh() => Request.Headers["X-QLBH"] == "1" ? Issue(await accounts.Refresh(Request.Cookies["refresh"] ?? "")) : Forbid();
    [Authorize, HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        if (Request.Headers["X-QLBH"] != "1") return Forbid();
        await accounts.Logout(Guid.Parse(User.FindFirst("sid")!.Value)); Response.Cookies.Delete("refresh", Options()); return NoContent();
    }
    [Authorize, HttpGet("/api/v1/me")] public IActionResult Me() => Ok(HttpContext.Items["profile"]);
    [Authorize, HttpPut("/api/v1/me")]
    public Task<Profile> UpdateProfile(ProfileInput input) =>
        accounts.UpdateProfile(((Profile)HttpContext.Items["profile"]!).Id, input);
    [EnableRateLimiting("forgot"), HttpPost("forgot-password")] public async Task<IActionResult> Forgot(Forgot input) { await accounts.ForgotPassword(input); return Ok(new { message = "Nếu tài khoản tồn tại, hãy kiểm tra email." }); }
    [Authorize, EnableRateLimiting("password"), HttpPost("verify-password")]
    public async Task<IActionResult> Verify(VerifyPassword input)
    {
        await accounts.VerifyCurrent(((Profile)HttpContext.Items["profile"]!).Id, input);
        return NoContent();
    }
    [Authorize, EnableRateLimiting("password"), HttpPost("change-password")]
    public async Task<IActionResult> Change(ChangePasswordInput input)
    {
        await accounts.ChangePassword(((Profile)HttpContext.Items["profile"]!).Id, input);
        Response.Cookies.Delete("refresh", Options());
        return NoContent();
    }
    [EnableRateLimiting("password"), HttpPost("reset-password")] public async Task<IActionResult> Reset(Reset input) { await accounts.ResetPassword(input); Response.Cookies.Delete("refresh", Options()); return NoContent(); }
}

using QLBH.Infrastructure;
using QLBH.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Threading.RateLimiting;
using Microsoft.Data.SqlClient;
var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
services.AddScoped<UserManagement>();
services.AddScoped<Shopping>();
services.AddDbContext<Shop>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("Shop")));
services.AddScoped<IStore, Store>(); services.AddScoped<Products>(); services.AddScoped<Accounts>(); services.AddScoped<ITokens, Tokens>();
services.AddControllers(); services.AddSwaggerGen(); services.AddProblemDetails();
services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = 429;
    o.AddPolicy("password", c => RateLimitPartition.GetFixedWindowLimiter(c.Connection.RemoteIpAddress?.ToString() ?? "local", _ => new() { PermitLimit = 10, Window = TimeSpan.FromMinutes(5) }));
    o.AddPolicy("forgot", c => RateLimitPartition.GetFixedWindowLimiter(c.Connection.RemoteIpAddress?.ToString() ?? "local", _ => new() { PermitLimit = 5, Window = TimeSpan.FromMinutes(10) }));
});
var key = new SymmetricSecurityKey(Convert.FromBase64String(builder.Configuration["JwtKey"] ?? throw new InvalidOperationException("Set JwtKey")));
services.AddSingleton(key);
services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
{
    o.MapInboundClaims = false; o.IncludeErrorDetails = false;
    o.TokenValidationParameters = new() { ValidIssuer = "QLBH", ValidAudience = "Client", ValidateIssuerSigningKey = true, IssuerSigningKey = key, ValidAlgorithms = [SecurityAlgorithms.HmacSha256], ValidateLifetime = true, ClockSkew = TimeSpan.Zero, RoleClaimType = "role" };
    o.Events = new()
    {
        OnTokenValidated = async ctx =>
        {
            var db = ctx.HttpContext.RequestServices.GetRequiredService<Shop>();
            var principal = ctx.Principal!;
            if (!Guid.TryParse(principal.FindFirst("sid")?.Value, out var id)) { ctx.Fail("sid"); return; }
            var s = await db.UserSessions.AsNoTracking().Include(x => x.User).SingleOrDefaultAsync(x => x.Id == id);
            if (s == null || s.RevokedAt != null || s.ExpiresAt <= DateTime.UtcNow || !s.User.IsActive || s.CreatedAt < s.User.UpdatedAt || principal.FindFirst("sub")?.Value != s.UserId.ToString() || principal.FindFirst("role")?.Value != s.User.Role) { ctx.Fail("session"); return; }
            ctx.HttpContext.Items["profile"] = s.User.Public();
        }
    };
});
var app = builder.Build();
if (args.Contains("--seed"))
{
    if (!app.Environment.IsDevelopment()) throw new InvalidOperationException();
    using var scope = app.Services.CreateScope();
    await Demo.Seed(scope.ServiceProvider.GetRequiredService<Shop>(), app.Configuration["DemoPassword"] ?? throw new InvalidOperationException("DemoPassword"));
    return;
}
app.Use(async (ctx, next) =>
{
    try { await next(); }
    catch (Exception ex) when (!ctx.Response.HasStarted)
    {
        var (code, msg) = ex switch
        {
            Failure f => (f.Code, f.Message),
            DbUpdateConcurrencyException => (401, "Phiên đã thay đổi."),
            DbUpdateException { InnerException: SqlException { Number: 2601 or 2627 } } => (409, "Dữ liệu trùng."),
            System.Text.Json.JsonException => (400, "Dữ liệu sai định dạng."),
            _ => (500, "Lỗi xử lý yêu cầu.")
        };
        if (code == 500) app.Logger.LogError("Unhandled {Type}", ex.GetType().Name);
        await Results.Problem(statusCode: code, detail: msg).ExecuteAsync(ctx);
    }
});
app.UseStatusCodePages();
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
app.UseBlazorFrameworkFiles(); app.UseStaticFiles(); app.UseRouting(); app.UseRateLimiter(); app.UseAuthentication(); app.UseAuthorization();
app.MapGet("/health", async (Shop db) => await db.Database.CanConnectAsync() ? Results.Ok("SQL Server connected") : Results.StatusCode(503));
app.MapControllers(); app.MapFallback("/api/{**path}", () => Results.NotFound()); app.MapFallbackToFile("index.html");
app.Run();
public partial class Program { }

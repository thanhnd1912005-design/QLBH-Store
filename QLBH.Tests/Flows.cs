using Xunit;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using QLBH.Infrastructure;
using QLBH.Domain;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using Microsoft.Extensions.Configuration;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
public partial class Flows : IAsyncLifetime
{
    readonly string name = "QLBH_Test_" + Guid.NewGuid().ToString("N");
    readonly string password = Guid.NewGuid().ToString("N");
    readonly string key = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));
    WebApplicationFactory<Program> factory = null!;
    IServiceScope scope = null!;
    Shop db = null!;
    HttpClient c = null!;
    public async Task InitializeAsync()
    {
        factory = new WebApplicationFactory<Program>().WithWebHostBuilder(b => b.UseEnvironment("Development").UseSetting("ConnectionStrings:Shop", $"Server=.;Database={name};Integrated Security=true;TrustServerCertificate=true").UseSetting("JwtKey", key));
        scope = factory.Services.CreateScope(); db = scope.ServiceProvider.GetRequiredService<Shop>();
        Assert.Equal(name, db.Database.GetDbConnection().Database);
        await db.Database.MigrateAsync(); await Demo.Seed(db, password); db.ChangeTracker.Clear();
        c = factory.CreateClient(); c.BaseAddress = new("http://localhost/api/v1/"); c.DefaultRequestHeaders.Add("X-QLBH", "1");
    }
    public async Task DisposeAsync()
    {
        if (db?.Database.GetDbConnection().Database == name) await db.Database.EnsureDeletedAsync();
        scope?.Dispose(); factory?.Dispose();
    }
    async Task<HttpResponseMessage> Check(string method, string url, int expected, object? input = null)
    {
        var r = await c.SendAsync(new(new HttpMethod(method), url) { Content = input == null ? null : JsonContent.Create(input) });
        Assert.True((int)r.StatusCode == expected, $"{method} {url} expected {expected}, received {r.StatusCode}"); return r;
    }
    void Bearer(string jwt) => c.DefaultRequestHeaders.Authorization = new("Bearer", jwt);
    string cookie = "";
    async Task ReuseCookie(string value, int status)
    {
        using var replay = factory.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = false });
        replay.DefaultRequestHeaders.Add("Cookie", value);
        replay.DefaultRequestHeaders.Add("X-QLBH", "1");
        using var response = await replay.PostAsync("/api/v1/auth/refresh", null);
        Assert.Equal(status, (int)response.StatusCode);
    }
    async Task<LoginResult> Login(string email, string? pass = null)
    {
        var response = await Check("POST", "auth/login", 200, new { email, password = pass ?? password });
        cookie = response.Headers.GetValues("Set-Cookie").Single().Split(';')[0];
        var data = (await response.Content.ReadFromJsonAsync<LoginResult>())!; Bearer(data.AccessToken); return data;
    }
    [Fact]
    public async Task Database()
    {
        await Demo.Seed(db, password);
        Assert.Equal(20, await db.Users.CountAsync()); Assert.Equal(20, await db.Products.CountAsync()); Assert.Equal(20, await db.UserSessions.CountAsync()); Assert.Equal(20, await db.PasswordResetTokens.CountAsync());
        Assert.Equal(2, await db.Users.CountAsync(x => x.Role == "Admin"));
        Assert.Equal(9, await db.Database.SqlQuery<int>($"SELECT COUNT(*) AS [Value] FROM sys.key_constraints WHERE type='PK' AND parent_object_id<>OBJECT_ID('__EFMigrationsHistory')").SingleAsync());
        foreach (var sql in new[] { "UPDATE Products SET Stock=-1", "UPDATE UserSessions SET UserId=-1", "UPDATE Users SET Email='duplicate@example.test'" })
            await Assert.ThrowsAsync<Microsoft.Data.SqlClient.SqlException>(() => db.Database.ExecuteSqlRawAsync(sql));
    }
    [Fact]
    public async Task Auth()
    {
        var email = "test@example.test"; var body = new { email, password, fullName = "Test", role = "Admin" };
        await Check("POST", "auth/register", 400, new { email = "bad" }); await Check("POST", "auth/register", 201, body); await Check("POST", "auth/register", 409, body);
        await Check("POST", "auth/login", 401, new { email, password = "wrong" });
        var login = await Login(email); Assert.Equal("Customer", login.User.Role);
        await Check("GET", "me", 200); Bearer(login.AccessToken + "A"); await Check("GET", "me", 401);
        var handler = new JwtSecurityTokenHandler();
        Bearer(handler.WriteToken(new JwtSecurityToken("QLBH", "Client", handler.ReadJwtToken(login.AccessToken).Claims.Where(x => x.Type is "sid" or "sub" or "role"), expires: DateTime.UtcNow.AddMinutes(-2), signingCredentials: new SigningCredentials(new SymmetricSecurityKey(Convert.FromBase64String(key)), "HS256"))));
        await Check("GET", "me", 401);
        var old = await db.UserSessions.SingleAsync(s => s.RevokedAt == null);
        var rotated = await Check("POST", "auth/refresh", 200);
        await ReuseCookie(cookie, 401);
        var rotatedCookie = rotated.Headers.GetValues("Set-Cookie").Single().Split(';')[0];
        await db.Entry(old).ReloadAsync(); Assert.NotNull(old.RevokedAt);
        Bearer(login.AccessToken); await Check("GET", "me", 401);
        Bearer((await rotated.Content.ReadFromJsonAsync<LoginResult>())!.AccessToken);
        await Check("POST", "auth/logout", 204); await Check("GET", "me", 401); await Check("POST", "auth/refresh", 401);
        await ReuseCookie(rotatedCookie, 401);
    }
    [Fact]
    public async Task Inventory()
    {
        object Body(int stock = 1, int price = 300000) => new { name = "Áo đặc biệt", category = "Áo", description = "Cotton", color = "Đen", size = "L", stock, price };
        await Check("GET", "products", 200);
        await Check("GET", "products/1", 200);
        await Check("POST", "products", 401, Body());
        await Check("PATCH", "products/1", 401, Body());
        await Check("DELETE", "products/1", 401);
        await Check("GET", "admin/dashboard", 401);
        await Login("customer3@example.test");
        await Check("GET", "products", 200);
        await Check("GET", "products/1", 200);
        await Check("POST", "products", 403, Body()); await Check("PATCH", "products/1", 403, Body()); await Check("DELETE", "products/1", 403); await Check("GET", "admin/dashboard", 403);
        await Login("admin1@example.test"); await Check("GET", "admin/dashboard", 200);
        foreach (var invalid in new object[] { new { }, Body(-1), Body(1, -1) }) await Check("POST", "products", 400, invalid);
        var p = (await (await Check("POST", "products", 201, Body())).Content.ReadFromJsonAsync<Product>())!;
        var path = "products/" + p.Id; await Check("GET", path, 200); await Check("PATCH", path, 400, new { id = 3 });
        await Check("PATCH", path, 200, new { stock = 9 }); var saved = await db.Products.FindAsync(p.Id); Assert.Equal(9, saved!.Stock); Assert.Equal(p.Name, saved.Name);
        var result = await c.GetFromJsonAsync<Catalog>("products?keyword=ao&color=Đen&category=Áo&size=L&minPrice=299999&maxPrice=300001");
        Assert.Equal(p.Id, Assert.Single(result!.Items).Id);
        Assert.Empty((await c.GetFromJsonAsync<Catalog>("products?keyword=zzz"))!.Items);
        var page = await c.GetFromJsonAsync<Catalog>("products?sortBy=price&sortOrder=asc&page=2&pageSize=2");
        Assert.Equal(new decimal[] { 207000, 246000 }, page!.Items.Select(x => x.Price));
        await Check("GET", "products?minPrice=9&maxPrice=1", 400); await Check("GET", "products?pageSize=500", 400);
        await Check("DELETE", path, 204); await Check("GET", path, 404);
    }
    [Fact]
    public async Task Recovery()
    {
        var email = Guid.NewGuid() + "@example.test"; await Check("POST", "auth/register", 201, new { email, password, fullName = "Mail Test" }); await Login(email);
        await Check("POST", "auth/forgot-password", 200, new { email = "missing@example.test" });
        using var mail = new HttpClient { BaseAddress = new("http://127.0.0.1:8025/api/v1/") };
        async Task<string> Send()
        {
            await Check("POST", "auth/forgot-password", 200, new { email });
            for (int i = 0; i < 20; i++)
            {
                await Task.Delay(200);
                var items = (await mail.GetFromJsonAsync<JsonElement>("messages")).GetProperty("messages");
                foreach (var m in items.EnumerateArray()) if (m.GetProperty("To")[0].GetProperty("Address").GetString() == email)
                {
                    var msg = await mail.GetFromJsonAsync<JsonElement>("message/" + m.GetProperty("ID").GetString());
                    return Regex.Match(msg.GetProperty("Text").GetString()!, "([0-9]{8})").Groups[1].Value;
                }
            }
            throw new Exception("Mailpit timeout");
        }
        var newPassword = Guid.NewGuid().ToString("N"); var expired = await Send();
        var t = await db.PasswordResetTokens.SingleAsync(x => x.UsedAt == null); t.CreatedAt = DateTime.UtcNow.AddHours(-2); t.ExpiresAt = DateTime.UtcNow.AddHours(-1); await db.SaveChangesAsync();
        await Check("POST", "auth/reset-password", 400, new { email, code = expired, newPassword });
        var token = await Send(); await Check("POST", "auth/reset-password", 204, new { email, code = token, newPassword }); await Check("POST", "auth/reset-password", 400, new { email, code = token, newPassword });
        await Check("GET", "me", 401); await Check("POST", "auth/login", 401, new { email, password }); await Login(email, newPassword);
    }
}


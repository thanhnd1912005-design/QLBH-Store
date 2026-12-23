using Microsoft.EntityFrameworkCore;
using QLBH.Domain;
using System.Net.Http.Json;
using Xunit;

public partial class Flows
{
    [Fact]
    public async Task RevokeOneSession()
    {
        const string email = "customer3@example.test";
        await Check("GET", "admin/users/3/sessions", 401);
        var first = await Login(email);
        var oldCookie = cookie;
        var id = first.User.Id;
        var sid = await db.UserSessions.Where(s => s.UserId == id && s.RevokedAt == null).Select(s => s.Id).SingleAsync();
        var path = $"admin/users/{id}/sessions";
        var revoke = $"{path}/{sid}/force-logout";
        await Check("GET", path, 403);
        await Check("POST", revoke, 403);
        var second = await Login(email);
        var admin = await Login("admin1@example.test");
        var result = await Check("GET", path, 200);
        var json = await result.Content.ReadAsStringAsync();
        foreach (var forbidden in new[] { "password", "token", "hash" })
            Assert.DoesNotContain(forbidden, json, StringComparison.OrdinalIgnoreCase);
        var history = await result.Content.ReadFromJsonAsync<SessionRow[]>();
        Assert.Equal(2, history!.Count(s => s.IsActive));
        Assert.Contains(history!, s => !s.IsActive);
        await Check("POST", $"admin/users/{admin.User.Id}/sessions/{sid}/force-logout", 409);
        var otherCustomer = await db.Users.Where(u => u.Role == "Customer" && u.Id != id).Select(u => u.Id).FirstAsync();
        await Check("POST", $"admin/users/{otherCustomer}/sessions/{sid}/force-logout", 404);
        await Check("POST", revoke, 204);
        await Check("POST", revoke, 409);
        Bearer(first.AccessToken);
        await Check("GET", "me", 401);
        await ReuseCookie(oldCookie, 401);
        Bearer(second.AccessToken);
        await Check("GET", "me", 200);
    }

    [Fact]
    public async Task OtherAdminExposesOnlyEmail()
    {
        var peer = await Login("admin2@example.test");
        var path = $"admin/users/{peer.User.Id}";
        var history = await c.GetFromJsonAsync<SessionRow[]>(path + "/sessions");
        var session = Assert.Single(history!, s => s.IsActive);
        var actor = await Login("admin1@example.test");
        var users = await c.GetFromJsonAsync<System.Text.Json.JsonElement[]>("admin/users");
        var row = Assert.Single(users!, u => u.GetProperty("email").GetString() == peer.User.Email);
        Assert.Equal("email", Assert.Single(row.EnumerateObject()).Name);
        await Check("GET", path + "/sessions", 403);
        await Check("PATCH", path + "/lock", 403);
        await Check("PATCH", path + "/unlock", 403);
        await Check("POST", path + "/force-logout", 403);
        await Check("POST", $"{path}/sessions/{session.Id}/force-logout", 403);
        await Check("DELETE", path, 403);
        Bearer(peer.AccessToken);
        await Check("GET", $"admin/users/{actor.User.Id}/sessions", 403);
        await Check("GET", "me", 200);
    }

    [Fact]
    public async Task ManageAccounts()
    {
        const string root = "admin/users";
        const string email = "customer3@example.test";
        async Task Denied(int code)
        {
            await Check("GET", root, code);
            await Check("PATCH", root + "/1/lock", code);
            await Check("PATCH", root + "/1/unlock", code);
            await Check("POST", root + "/1/force-logout", code);
            await Check("DELETE", root + "/1", code);
        }
        await Denied(401);
        var first = await Login(email);
        var firstCookie = cookie;
        await Denied(403);
        var second = await Login(email);
        var secondCookie = cookie;
        var admin = await Login("admin1@example.test");
        var self = $"{root}/{admin.User.Id}";
        var id = first.User.Id;
        var path = $"{root}/{id}";
        await Check("PATCH", self + "/lock", 409);
        await Check("POST", self + "/force-logout", 409);
        await Check("DELETE", self, 409);
        var otherAdmin = await db.Users.SingleAsync(u => u.Role == "Admin" && u.Id != admin.User.Id);
        await Check("DELETE", $"{root}/{otherAdmin.Id}", 403);
        Assert.True(await db.Users.AnyAsync(u => u.Id == otherAdmin.Id && u.Role == "Admin"));
        await Check("DELETE", root + "/999999", 404);
        var response = await Check("GET", root, 200);
        Assert.DoesNotContain("password", await response.Content.ReadAsStringAsync(), StringComparison.OrdinalIgnoreCase);
        var rows = await response.Content.ReadFromJsonAsync<AccountRow[]>();
        Assert.Equal(2, rows!.Single(x => x.Id == id).Sessions);
        await Check("POST", path + "/force-logout", 204);
        Bearer(first.AccessToken);
        await Check("GET", "me", 401);
        Bearer(second.AccessToken);
        await Check("GET", "me", 401);
        await ReuseCookie(firstCookie, 401);
        await ReuseCookie(secondCookie, 401);
        var fresh = await Login(email);
        var freshCookie = cookie;
        Bearer(admin.AccessToken);
        await Check("PATCH", path + "/lock", 204);
        await Check("POST", "auth/login", 401, new { email, password });
        await Check("PATCH", path + "/unlock", 204);
        await ReuseCookie(freshCookie, 401);
        Bearer(fresh.AccessToken);
        await Check("GET", "me", 401);
        var current = await Login(email);
        Bearer(admin.AccessToken);
        await Check("DELETE", path, 204);
        Bearer(current.AccessToken);
        await Check("GET", "me", 401);
        await ReuseCookie(cookie, 401);
        Assert.False(await db.Users.AnyAsync(u => u.Id == id));
        Assert.False(await db.UserSessions.AnyAsync(s => s.UserId == id));
        Assert.False(await db.PasswordResetTokens.AnyAsync(t => t.UserId == id));
        Assert.Equal(19, await db.Users.CountAsync());
    }
}

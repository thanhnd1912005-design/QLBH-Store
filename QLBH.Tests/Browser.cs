using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Playwright;
using Microsoft.EntityFrameworkCore;
using Xunit;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
public partial class Flows
{
    [Fact]
    public async Task Browser()
    {
        using var host = factory.WithWebHostBuilder(b => b.UseStaticWebAssets());
        host.UseKestrel(0);
        var url = host.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.First();
        using var pw = await Playwright.CreateAsync();
        await using var browser = await pw.Chromium.LaunchAsync(new() { Channel = "msedge", Headless = true });
        var page = await browser.NewPageAsync();
        page.SetDefaultTimeout(12000);
        page.Dialog += async (_, d) => await d.AcceptAsync();
        Task Fill(string label, string value) => page.GetByLabel(label, new() { Exact = true }).FillAsync(value);
        Task Button(string text) => page.GetByRole(AriaRole.Button, new() { Name = text, Exact = true }).ClickAsync();
        Task Link(string text) => page.GetByRole(AriaRole.Link, new() { Name = text, Exact = true }).ClickAsync();
        async Task See(string text) { try { await page.GetByText(text, new() { Exact = true }).First.WaitForAsync(); } catch { throw new Exception(await page.Locator("body").InnerTextAsync()); } }
        var email = Guid.NewGuid() + "@example.test";
        async Task SignIn(string address, string pass)
        {
            await Fill("Email", address); await Fill("Mật khẩu", pass); await Button("Đăng nhập");
        }
        await page.GotoAsync(url + "/register");
        await Fill("Họ tên", "Khách thử"); await Fill("Email", email); await Fill("Mật khẩu", password); await Fill("Nhập lại mật khẩu", password); await Button("Đăng ký");
        await See("Thành công. Bạn có thể đăng nhập.");
        Assert.True(await db.Users.AnyAsync(x => x.Email == email));
        await SignIn(email, password); await See("QLBH / 20 SẢN PHẨM");
        await page.GetByPlaceholder("Tìm theo tên").FillAsync("ao");
        await page.GetByPlaceholder("Giá từ").FillAsync("125000"); await page.GetByPlaceholder("Đến giá").FillAsync("130000");
        await page.GetByLabel("Màu").SelectOptionAsync(new SelectOptionValue { Label = "Kem" }); await Button("Tìm kiếm");
        await See("Áo thun Basic"); await See("QLBH / 1 SẢN PHẨM");
        await page.GotoAsync(url + "/admin/products"); await page.GetByText("Cần tài khoản quản trị.").WaitForAsync();
        await Link("Khách thử"); await Button("Đăng xuất"); await Link("Quên mật khẩu?");
        await Fill("Email", email); await Button("Gửi liên kết"); await See("Nếu tài khoản tồn tại, hãy kiểm tra email.");
        using var mail = new HttpClient { BaseAddress = new("http://127.0.0.1:8025/api/v1/") };
        var m = (await mail.GetFromJsonAsync<JsonElement>("messages")).GetProperty("messages").EnumerateArray().First(x => x.GetProperty("To")[0].GetProperty("Address").GetString() == email);
        var msg = await mail.GetFromJsonAsync<JsonElement>("message/" + m.GetProperty("ID").GetString());
        var fragment = Regex.Match(msg.GetProperty("Text").GetString()!, "#token=[A-F0-9]{64}").Value;
        await page.GotoAsync(url + "/reset-password" + fragment);
        await Fill("Mật khẩu", password + "a"); await Fill("Nhập lại mật khẩu", password + "a"); await Button("Đặt lại mật khẩu");
        await See("Thành công. Bạn có thể đăng nhập."); await SignIn(email, password + "a"); await Link("Khách thử"); await Button("Đăng xuất");
        await See("Thành công. Bạn có thể đăng nhập."); await SignIn("admin1@example.test", password);
        await See("Mẫu mới nhất"); await Link("+ Thêm mẫu");
        await Fill("Tên", "Mẫu thử"); await Fill("Màu", "Kem"); await Fill("Danh mục", "Áo"); await Fill("Giá", "200000"); await Fill("Tồn kho", "8"); await Fill("Mô tả", "Cotton"); await Button("Lưu sản phẩm"); await See("Mẫu thử");
        Assert.Equal(21, await db.Products.CountAsync());
        var row = page.Locator("tr").Filter(new() { HasText = "Mẫu thử" });
        await row.GetByText("Sửa").ClickAsync(); await Fill("Tồn kho", "5"); await Button("Lưu sản phẩm"); await See("Mẫu thử");
        Assert.True(await db.Products.AnyAsync(x => x.Name == "Mẫu thử" && x.Stock == 5));
        await row.GetByText("Xóa").ClickAsync(); await See("Đã xóa sản phẩm."); Assert.Equal(20, await db.Products.CountAsync());
    }
}


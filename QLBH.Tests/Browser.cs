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
        var avatar = page.Locator(".u408-av");
        var menu = page.Locator(".u408-m");
        var options = menu.GetByRole(AriaRole.Menuitem);
        foreach (var mobile in new[] { false, true })
        {
            await page.SetViewportSizeAsync(mobile ? 360 : 1280, 820);
            await page.EmulateMediaAsync(new() {
                ColorScheme = mobile ? ColorScheme.Dark : ColorScheme.Light,
                ReducedMotion = mobile ? ReducedMotion.Reduce : ReducedMotion.NoPreference
            });
            await avatar.ClickAsync();
            await Assertions.Expect(menu).ToBeVisibleAsync();
            await Assertions.Expect(menu).ToHaveCSSAsync("color-scheme", mobile ? "dark" : "light");
            await Assertions.Expect(menu).ToContainTextAsync(email);
            await Assertions.Expect(menu).ToHaveCSSAsync("transform","none");
            var bounds = (await menu.BoundingBoxAsync())!;
            Assert.True(bounds.X >= 0 && bounds.X + bounds.Width <= (mobile ? 360 : 1280));
            await avatar.ClickAsync();
            await Assertions.Expect(menu).ToBeHiddenAsync();
            await avatar.PressAsync("ArrowUp");
            await Assertions.Expect(options.Last).ToBeFocusedAsync();
            await page.Keyboard.PressAsync("ArrowDown");
            await Assertions.Expect(options.First).ToBeFocusedAsync();
            await page.Keyboard.PressAsync("End");
            await Assertions.Expect(options.Last).ToBeFocusedAsync();
            await page.Keyboard.PressAsync("Home");
            await Assertions.Expect(options.First).ToBeFocusedAsync();
            await page.Keyboard.PressAsync("Escape");
            await Assertions.Expect(avatar).ToBeFocusedAsync();
            await avatar.ClickAsync();
            await page.Locator("main h1").First.ClickAsync(new() { Position = new() { X = 1, Y = 2 } });
            await Assertions.Expect(menu).ToBeHiddenAsync();
        }
        await page.SetViewportSizeAsync(1280,720);
        await page.EmulateMediaAsync(new() { ColorScheme=ColorScheme.Light, ReducedMotion=ReducedMotion.NoPreference });
        await avatar.ClickAsync();
        await options.Nth(1).ClickAsync();
        await See("Xác nhận mật khẩu");
        await See("Quên mật khẩu?");
        await Fill("Mật khẩu hiện tại", password + "wrong");
        await Button("Xác nhận mật khẩu");
        await See("Mật khẩu hiện tại không đúng.");
        await Fill("Mật khẩu hiện tại", password);
        await Button("Xác nhận mật khẩu");
        await Fill("Mật khẩu mới", password + "draft");
        await Assertions.Expect(page.GetByText("Nhập lại mật khẩu hiện tại")).ToHaveCountAsync(0);
        await Assertions.Expect(page.GetByText("Quên mật khẩu?")).ToHaveCountAsync(0);
        await Button("Hủy");
        await See("Hồ sơ của tôi");
        await Link("Cài đặt mật khẩu");
        await Assertions.Expect(page.GetByLabel("Mật khẩu hiện tại")).ToHaveValueAsync("");
        await Fill("Mật khẩu hiện tại", password);
        await Button("Xác nhận mật khẩu");
        await Fill("Mật khẩu mới", password + "new");
        await Fill("Nhập lại mật khẩu mới", password + "bad");
        await Button("Lưu mật khẩu mới");
        await See("Mật khẩu xác nhận không khớp.");
        await Fill("Nhập lại mật khẩu mới", password + "new");
        await Button("Lưu mật khẩu mới");
        await See("Đã cập nhật mật khẩu. Hãy đăng nhập lại.");
        await SignIn(email, password + "new");
        await See("QLBH / 20 SẢN PHẨM");
        await avatar.ClickAsync();
        await options.Nth(2).ClickAsync();
        await See("Mua sản phẩm");
        await page.GetByRole(AriaRole.Link, new() { Name="Bộ sưu tập" }).First.ClickAsync();
        await See("QLBH / 20 SẢN PHẨM");
        await page.GetByPlaceholder("Tìm theo tên").FillAsync("ao");
        await page.GetByPlaceholder("Giá từ").FillAsync("125000"); await page.GetByPlaceholder("Đến giá").FillAsync("130000");
        await page.GetByLabel("Màu").SelectOptionAsync(new SelectOptionValue { Label = "Kem" }); await Button("Tìm kiếm");
        await See("Áo thun Basic"); await See("QLBH / 1 SẢN PHẨM");
        Assert.Equal(0, await page.Locator(".product-actions").CountAsync());
        await Assertions.Expect(page.GetByText("SHOP15")).ToHaveCountAsync(0);
        var sample = await db.Products.AsNoTracking().FirstAsync(p => p.Stock >= 3 && p.Price > 250000 && p.Price <= 450000);
        await page.GotoAsync(url + "/products/" + sample.Id);
        var primary = page.Locator(".u221-mb");
        var sticky = page.Locator(".u221-by");
        var sheet = page.GetByRole(AriaRole.Dialog);
        await primary.WaitForAsync(new() { Timeout = 25000 });
        await Assertions.Expect(page.GetByText("SHOP15")).ToHaveCountAsync(0);
        await page.Locator(".u221-related").WaitForAsync();
        foreach (var mobile in new[] {false,true})
        {
            await page.SetViewportSizeAsync(mobile ? 360 : 1280, 720);
            await page.EmulateMediaAsync(new() {
                ColorScheme = mobile ? ColorScheme.Dark : ColorScheme.Light,
                ReducedMotion = mobile ? ReducedMotion.Reduce : ReducedMotion.NoPreference
            });
            await primary.ScrollIntoViewIfNeededAsync();
            await Assertions.Expect(page.Locator(".u221[data-gone]")).ToHaveCountAsync(0);
            await primary.PressAsync("Enter");
            await Assertions.Expect(sheet).ToBeVisibleAsync();
            await Assertions.Expect(sheet.Locator(".u221-ad")).ToBeDisabledAsync();
            await Assertions.Expect(sheet.Locator(".u221-sz:enabled").First).ToBeFocusedAsync();
            await page.Keyboard.PressAsync("Escape");
            await Assertions.Expect(primary).ToBeFocusedAsync();
            await page.EvaluateAsync("window.scrollTo(0, document.documentElement.scrollHeight)");
            await Assertions.Expect(page.Locator(".u221[data-gone]")).ToHaveCountAsync(1);
            await Assertions.Expect(page.Locator(".u221-br")).ToHaveCSSAsync("transform","none");
            await sticky.ClickAsync();
            await Assertions.Expect(sheet).ToBeVisibleAsync();
            await Assertions.Expect(sheet).ToHaveCSSAsync("color-scheme",mobile ? "dark" : "light");
            Assert.True(await page.EvaluateAsync<bool>("document.documentElement.scrollWidth <= innerWidth"));
            await page.Locator(".u221-x").ClickAsync();
            await Assertions.Expect(sticky).ToBeFocusedAsync();
            await primary.ScrollIntoViewIfNeededAsync();
            await Assertions.Expect(page.Locator(".u221[data-gone]")).ToHaveCountAsync(0);
        }
        await page.EvaluateAsync("window.scrollTo(0, document.documentElement.scrollHeight)");
        await Assertions.Expect(page.Locator(".u221[data-gone]")).ToHaveCountAsync(1);
        await sticky.ClickAsync();
        await Assertions.Expect(sheet.Locator(".u221-sz:enabled").First).ToBeFocusedAsync();
        await page.Keyboard.PressAsync("Space");
        await Button("Thêm vào giỏ");
        await Assertions.Expect(page.Locator(".u221-ad")).ToHaveTextAsync("Đã thêm");
        await Assertions.Expect(sheet).ToHaveCountAsync(0);
        await page.Locator(".u221-rw a").ClickAsync();
        await page.EmulateMediaAsync(new() {ColorScheme=ColorScheme.Light,ReducedMotion=ReducedMotion.NoPreference});
        await page.Locator(".u445").GetByText("Chưa đủ điều kiện").WaitForAsync();
        var back = page.Locator("main > .back-link-row:first-child > a.back-link");
        await Assertions.Expect(back).ToHaveAttributeAsync("href", "/products");
        foreach (var width in new[] { 390, 1600 })
        {
            await page.SetViewportSizeAsync(width, 900);
            var logo = (await page.Locator(".brand").BoundingBoxAsync())!;
            var link = (await back.BoundingBoxAsync())!;
            var caption = (await page.Locator("main > small").First.BoundingBoxAsync())!;
            Assert.True(caption.Y >= link.Y + link.Height + 12);
            Assert.True(Math.Abs(logo.X - link.X) < 1 && link.Y >= logo.Y + logo.Height);
        }
        await page.SetViewportSizeAsync(1280, 720);
        var voucher = page.Locator(".u445-tk");
        await Assertions.Expect(voucher).ToHaveCountAsync(1);
        await Assertions.Expect(voucher).ToBeDisabledAsync();
        await Button("Tăng");
        var field = page.GetByLabel("Mã giảm giá", new() { Exact = true });
        var samplePrice = (sample.Price * 2 - Math.Min(sample.Price * 0.30m, 100000m))
            .ToString("#,0.##", System.Globalization.CultureInfo.GetCultureInfo("vi-VN")) + " ₫";
        foreach (var dark in new[] { false, true })
        {
            await page.SetViewportSizeAsync(dark ? 360 : 1280, 850);
            await page.EmulateMediaAsync(new() {
                ColorScheme = dark ? ColorScheme.Dark : ColorScheme.Light,
                ReducedMotion = dark ? ReducedMotion.Reduce : ReducedMotion.NoPreference
            });
            await Assertions.Expect(page.Locator(".u445")).ToHaveCSSAsync("color-scheme", dark ? "dark" : "light");
            Assert.True(await page.EvaluateAsync<bool>("document.documentElement.scrollWidth <= innerWidth"));
            await field.FillAsync("wrong");
            await field.PressAsync("Enter");
            await page.GetByText("Mã giảm giá không hợp lệ.").WaitForAsync();
            await field.FillAsync("shop 15");
            await field.PressAsync("Enter");
            await Assertions.Expect(voucher).ToHaveAttributeAsync("aria-pressed","true");
            await Assertions.Expect(page.Locator(".u445-new")).ToHaveTextAsync(samplePrice);
            await Assertions.Expect(page.Locator(".u445-stamp")).ToHaveCSSAsync("opacity","1");
            await page.GetByRole(AriaRole.Button,new() {Name="Bỏ mã",Exact=true}).PressAsync("Space");
            await Assertions.Expect(voucher).ToHaveAttributeAsync("aria-pressed","false");
        }
        await page.SetViewportSizeAsync(1280,720);
        await page.EmulateMediaAsync(new() {ColorScheme=ColorScheme.Light, ReducedMotion=ReducedMotion.NoPreference});
        await voucher.ClickAsync();
        await page.Locator(".bill").GetByText("Giảm SHOP15").WaitForAsync();
        await voucher.ClickAsync();
        await Assertions.Expect(voucher).ToHaveAttributeAsync("aria-pressed","false");
        await Assertions.Expect(page.Locator(".bill").GetByText("Giảm SHOP15")).ToHaveCountAsync(0);
        await voucher.ClickAsync();
        await Assertions.Expect(voucher).ToHaveAttributeAsync("aria-pressed","true");
        await Button("Giảm");
        await Assertions.Expect(voucher).ToBeDisabledAsync();
        await Assertions.Expect(voucher).ToHaveAttributeAsync("aria-pressed","false");
        await Button("Tăng");
        await voucher.ClickAsync();
        await Assertions.Expect(voucher).ToHaveAttributeAsync("aria-pressed","true");
        await Button("Xác nhận mua");
        await See("Mua hàng thành công");
        await Link("Xem đơn hàng đã mua →");
        await page.Locator("#orders summary").ClickAsync();
        await Assertions.Expect(page.Locator("#orders .order-row")).ToContainTextAsync(sample.Name);
        await Assertions.Expect(page.Locator("#orders .order-totals")).ToContainTextAsync(samplePrice);
        await Assertions.Expect(page.Locator("#orders .order-totals")).ToContainTextAsync("SHOP15");
        Assert.Equal(sample.Stock - 2, await db.Products.Where(p => p.Id == sample.Id).Select(p => p.Stock).SingleAsync());
        await page.GotoAsync(url + "/admin/products"); await page.GetByText("Cần tài khoản quản trị.").WaitForAsync();
        await avatar.ClickAsync(); await options.Last.ClickAsync(); await Link("Quên mật khẩu?");
        await Fill("Email", email); await Button("Gửi mã xác thực"); await See($"Nếu tài khoản tồn tại, mã đã được gửi đến {email}. Mã có hiệu lực 15 phút.");
        using var mail = new HttpClient { BaseAddress = new("http://127.0.0.1:8025/api/v1/") };
        var m = (await mail.GetFromJsonAsync<JsonElement>("messages")).GetProperty("messages").EnumerateArray().First(x => x.GetProperty("To")[0].GetProperty("Address").GetString() == email);
        var msg = await mail.GetFromJsonAsync<JsonElement>("message/" + m.GetProperty("ID").GetString());
        var otp = Regex.Match(msg.GetProperty("Text").GetString()!, "[0-9]{8}").Value;
        await Fill("Mã xác thực", otp);
        await Fill("Mật khẩu mới", password + "a"); await Fill("Nhập lại mật khẩu mới", password + "a"); await Button("Lưu mật khẩu mới");
        await See("Đã cập nhật mật khẩu. Hãy đăng nhập lại."); await SignIn(email, password + "a");
        await avatar.ClickAsync(); await options.First.ClickAsync();
        await See("Hồ sơ của tôi");
        await Button("Chỉnh sửa");
        await Fill("Họ và tên", "Tên chưa lưu");
        await Button("Hủy");
        await Assertions.Expect(page.Locator(".identity-card h2")).ToHaveTextAsync("Khách thử");
        await page.SetViewportSizeAsync(360,800);
        await page.EmulateMediaAsync(new() { ColorScheme=ColorScheme.Dark });
        await Button("Chỉnh sửa");
        await Fill("Họ và tên", "Khách mới");
        await Fill("Số điện thoại","abc");
        await Button("Lưu thay đổi");
        await See("Số điện thoại không hợp lệ.");
        await Fill("Số điện thoại","0901234567");
        await Button("Lưu thay đổi");
        await See("Đã lưu thay đổi.");
        Assert.True(await page.EvaluateAsync<bool>("document.documentElement.scrollWidth <= innerWidth"));
        await avatar.ClickAsync();
        await Assertions.Expect(menu).ToContainTextAsync("Khách mới");
        await page.ReloadAsync();
        await See("0901234567");
        await page.SetViewportSizeAsync(1280,720);
        await page.EmulateMediaAsync(new() { ColorScheme=ColorScheme.Light });
        await Button("Đăng xuất");
        await See("Thành công. Bạn có thể đăng nhập."); await SignIn("admin1@example.test", password);
        await See("Mẫu mới nhất");
        Assert.Equal("/admin/dashboard", new Uri(page.Url).AbsolutePath);
        var counts = new[] {
            await db.Products.CountAsync(),
            await db.Products.CountAsync(p => p.Stock > 0),
            await db.Products.CountAsync(p => p.Stock == 0),
            await db.Products.Select(p => p.Category).Distinct().CountAsync()
        };
        Assert.Equal(counts.Select(n => n.ToString()), await page.Locator("article h1").AllTextContentsAsync());
        Assert.Equal(5, await page.Locator("main section a[href^='/admin/products/edit/']").CountAsync());
        await page.ReloadAsync();
        await See("Mẫu mới nhất");
        await Link("Kho hàng");
        await See("QLBH / 20 SẢN PHẨM");
        Assert.Equal(12, await page.Locator("tbody tr").CountAsync());
        await Button("Sau");
        await Assertions.Expect(page.Locator("tbody tr")).ToHaveCountAsync(8);
        await Link("+ Thêm mẫu");
        await See("Thêm sản phẩm");
        await Link("Hủy");
        await See("QLBH / 20 SẢN PHẨM");
        await Link("Bộ sưu tập"); await Link("+ Thêm sản phẩm");
        await Fill("Tên", "Mẫu thử"); await Fill("Màu", "Kem"); await Fill("Danh mục", "Áo"); await Fill("Giá", "200000"); await Fill("Tồn kho", "8"); await Fill("Mô tả", "Cotton"); await Button("Lưu sản phẩm"); await See("Mẫu thử");
        Assert.Equal(21, await db.Products.CountAsync());
        await page.Locator("tr").Filter(new() { HasText = "Mẫu thử" }).GetByText("Nhập / xuất").ClickAsync();
        await Fill("Số lượng", "3");
        await Fill("Lý do", "Bổ sung hàng");
        await Button("Ghi nhận");
        await See("Bổ sung hàng");
        Assert.True(await db.Products.AnyAsync(p => p.Name == "Mẫu thử" && p.Stock == 11));
        await Link("Lịch sử kho");
        await See("Bổ sung hàng");
        await Link("Bộ sưu tập");
        var row = page.Locator(".grid > div").Filter(new() { HasText = "Mẫu thử" });
        await row.GetByText("Sửa").ClickAsync(); await Fill("Tồn kho", "5"); await Button("Lưu sản phẩm"); await See("Mẫu thử");
        Assert.True(await db.Products.AnyAsync(x => x.Name == "Mẫu thử" && x.Stock == 5));
        await Link("Bộ sưu tập");
        await row.GetByText("Xóa").ClickAsync(); await See("Đã xóa sản phẩm."); Assert.Equal(20, await db.Products.CountAsync());
        var customer = await browser.NewPageAsync();
        await customer.GotoAsync(url + "/login");
        await customer.GetByLabel("Email").FillAsync(email);
        await customer.GetByLabel("Mật khẩu", new() { Exact = true }).FillAsync(password + "a");
        await customer.GetByRole(AriaRole.Button, new() { Name = "Đăng nhập" }).ClickAsync();
        await customer.Locator(".u408-av").WaitForAsync();
        await Link("Quản trị");
        await Link("Quản lý người dùng");
        var otherAdmin = page.Locator("tr").Filter(new() { HasText = "admin2@example.test" });
        await otherAdmin.WaitForAsync();
        Assert.Equal("admin2@example.test", (await otherAdmin.InnerTextAsync()).Trim());
        Assert.Equal(0, await otherAdmin.Locator("button,a,input").CountAsync());
        await page.GetByLabel("Tìm người dùng").FillAsync(email);
        await page.Locator("button.identity").Filter(new() { HasText = email }).ClickAsync();
        await See($"Lịch sử phiên · {email}");
        await Button("Buộc đăng xuất");
        await See($"Đã thu hồi một phiên của {email}.");
        await Assertions.Expect(page.Locator(".history button")).ToHaveCountAsync(0);
        await customer.GetByText("Phiên đã kết thúc. Vui lòng đăng nhập lại.").WaitForAsync(new() { Timeout = 25000 });
        await Button("Khóa");
        await See("Đã khóa");
        await Button("Mở khóa");
        await See("Hoạt động");
        await Button("Xóa");
        await See("Không tìm thấy người dùng.");
        Assert.False(await db.Users.AnyAsync(x => x.Email == email));
        await avatar.ClickAsync(); await options.First.ClickAsync();
        await Assertions.Expect(page.Locator(".profile-data dd").Last).ToHaveTextAsync("admin1@example.test");
        await See("Quản trị viên");
        await Button("Đăng xuất");
        await See("Thành công. Bạn có thể đăng nhập.");
        await page.GotoAsync(url + "/admin/dashboard");
        await page.GetByText("Cần tài khoản quản trị.").WaitForAsync();
        Assert.Equal(0, await page.Locator("aside").CountAsync());
        var toggle = page.GetByRole(AriaRole.Switch, new() { Name = "Chế độ tối" });
        await page.SetViewportSizeAsync(360, 800);
        await page.EmulateMediaAsync(new() { ColorScheme = ColorScheme.Light, ReducedMotion = ReducedMotion.Reduce });
        await Assertions.Expect(toggle).ToHaveAttributeAsync("aria-checked", "false");
        await toggle.PressAsync("Space");
        await Assertions.Expect(page.Locator(".u447")).ToHaveCSSAsync("color-scheme", "dark");
        await Assertions.Expect(page.Locator(".u447-ngt")).ToHaveCSSAsync("opacity", "1");
        await Assertions.Expect(page.Locator(".u447-sr path").First).ToHaveCSSAsync("animation-name", "none");
        await Assertions.Expect(page.Locator(".u447-th circle").First).ToHaveCSSAsync("opacity", "1");
        Assert.True(await page.EvaluateAsync<bool>("document.documentElement.scrollWidth <= innerWidth"));
        await page.ReloadAsync();
        await Assertions.Expect(toggle).ToHaveAttributeAsync("aria-checked", "true");
        await toggle.PressAsync("Enter");
        await Assertions.Expect(page.Locator(".u447")).ToHaveCSSAsync("color-scheme", "light");
        await Assertions.Expect(page.Locator(".u447-sr")).ToHaveCSSAsync("opacity", "0");
        await page.SetViewportSizeAsync(1280, 820);
        await page.EmulateMediaAsync(new() { ReducedMotion = ReducedMotion.NoPreference });
        await toggle.ClickAsync();
        await Assertions.Expect(page.Locator(".u447-sr")).ToHaveCSSAsync("opacity", "1");
        await toggle.ClickAsync();
        await Assertions.Expect(page.Locator(".u447-ngt")).ToHaveCSSAsync("opacity", "0");
    }
}


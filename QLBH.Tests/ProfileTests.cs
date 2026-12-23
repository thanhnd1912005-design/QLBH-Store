using Microsoft.EntityFrameworkCore;
using Xunit;

public partial class Flows
{
    [Fact]
    public async Task ProfileUpdate()
    {
        var admin = await db.Users.AsNoTracking().SingleAsync(u => u.Email == "admin1@example.test");
        var input = new { id = admin.Id, role = "Admin", email = admin.Email, fullName = "  An  ", phone = "0901234567" };
        await Check("PUT", "me", 401, input);
        var customer = await Login("customer3@example.test");
        await Check("PUT", "me", 400, new {fullName = "   "});
        await Check("PUT", "me", 400, new {fullName = "An", phone = "abc"});
        await Check("PUT", "me", 200, input);
        await Check("GET", "me", 200);
        var saved = await db.Users.AsNoTracking().SingleAsync(u => u.Id == customer.User.Id);
        Assert.Equal("An", saved.FullName);
        Assert.Equal(input.phone, saved.Phone);
        Assert.Equal(customer.User.Email, saved.Email);
        Assert.Equal("Customer", saved.Role);
        Assert.Equal(admin.FullName, (await db.Users.AsNoTracking().SingleAsync(u=>u.Id==admin.Id)).FullName);
        await Check("PUT", "me", 200, new {fullName = "An"});
        Assert.Null((await db.Users.AsNoTracking().SingleAsync(u=>u.Id==customer.User.Id)).Phone);
    }
}

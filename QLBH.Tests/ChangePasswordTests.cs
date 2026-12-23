using Microsoft.EntityFrameworkCore;
using Xunit;

public partial class Flows
{
    [Fact]
    public async Task ChangePassword()
    {
        const string email = "customer3@example.test";
        var next = Guid.NewGuid().ToString("N");
        var input = new {currentPassword = password, newPassword = next, confirmPassword = next};
        var count = await db.PasswordResetTokens.CountAsync();
        await Check("POST","auth/change-password",401,input);
        await Login(email);
        await Check("POST","auth/verify-password",204,new {currentPassword=password});
        await Check("POST","auth/change-password",400,input with {currentPassword=next});
        await Check("POST","auth/change-password",400,input with {confirmPassword=password});
        await Check("POST","auth/change-password",400,input with {newPassword=password,confirmPassword=password});
        await Check("POST","auth/change-password",204,input);
        Assert.Equal(count, await db.PasswordResetTokens.CountAsync());
        await Check("GET","me",401);
        await Check("POST","auth/login",401,new {email,password});
        await Login(email,next);
    }
}

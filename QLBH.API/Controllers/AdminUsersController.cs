using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QLBH.Application;
using QLBH.Domain;

[ApiController, Route("api/v1/admin/users"), Authorize(Roles = "Admin")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class AdminUsersController(UserManagement users) : ControllerBase
{
    [HttpGet]
    public Task<AccountRow[]> List() => users.List(int.Parse(User.FindFirst("sub")!.Value));

    [HttpGet("{id:int}/sessions")]
    public Task<SessionRow[]> History(int id) => users.History(id, int.Parse(User.FindFirst("sub")!.Value));

    [HttpPost("{id:int}/sessions/{sessionId:guid}/force-logout")]
    public async Task<IActionResult> Revoke(int id, Guid sessionId)
    {
        await users.Change(Guid.Parse(User.FindFirst("sid")!.Value), id, AccountAction.ForceLogout, sessionId);
        return NoContent();
    }

    [HttpPatch("{id:int}/lock")]
    public Task<IActionResult> Lock(int id) => Change(id, AccountAction.Lock);

    [HttpPatch("{id:int}/unlock")]
    public Task<IActionResult> Unlock(int id) => Change(id, AccountAction.Unlock);

    [HttpPost("{id:int}/force-logout")]
    public Task<IActionResult> ForceLogout(int id) => Change(id, AccountAction.ForceLogout);

    [HttpDelete("{id:int}")]
    public Task<IActionResult> Delete(int id) => Change(id, AccountAction.Delete);

    private async Task<IActionResult> Change(int id, AccountAction action)
    {
        await users.Change(Guid.Parse(User.FindFirst("sid")!.Value), id, action);
        return NoContent();
    }
}

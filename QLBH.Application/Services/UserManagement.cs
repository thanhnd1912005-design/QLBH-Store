using Microsoft.EntityFrameworkCore;
using QLBH.Domain;

namespace QLBH.Application;

public enum AccountAction { Lock, Unlock, ForceLogout, Delete }

public class UserManagement(IStore store)
{
    public Task<AccountRow[]> List(int actorId)
    {
        var now = DateTime.UtcNow;
        var sessions = store.Query<UserSession>();
        return store.Query<User>().OrderBy(u => u.Id)
            .Select(u => u.Id != actorId && u.Role != "Customer"
                ? new AccountRow(null, null, u.Email, null, null, null)
                : new AccountRow(u.Id, u.FullName, u.Email, u.Role, u.IsActive,
                sessions.Count(s => s.UserId == u.Id && s.RevokedAt == null &&
                    s.ExpiresAt > now && s.CreatedAt >= u.UpdatedAt && u.IsActive)))
            .ToArrayAsync();
    }

    public async Task<SessionRow[]> History(int id, int actorId)
    {
        var role = await store.Query<User>().Where(u => u.Id == id).Select(u => u.Role).SingleOrDefaultAsync()
            ?? throw new Failure(404, "Không tìm thấy tài khoản.");
        if (id != actorId && role != "Customer")
            throw new Failure(403, "Không được xem phiên của quản trị viên khác.");
        var now = DateTime.UtcNow;
        return await store.Query<UserSession>().Where(s => s.UserId == id)
            .OrderByDescending(s => s.CreatedAt).ThenBy(s => s.Id)
            .Select(s => new SessionRow(s.Id, s.CreatedAt, s.ExpiresAt, s.RevokedAt,
                s.RevokedAt == null && s.ExpiresAt > now && s.User.IsActive && s.CreatedAt >= s.User.UpdatedAt))
            .ToArrayAsync();
    }

    public Task Change(Guid sessionId, int id, AccountAction action, Guid? targetSession = null) => store.InTransaction(async () =>
    {
        // Check both the acting session and target role inside the transaction.
        var actor = await store.Query<UserSession>()
            .Where(s => s.Id == sessionId && s.RevokedAt == null && s.ExpiresAt > DateTime.UtcNow &&
                        s.User.IsActive && s.User.Role == "Admin" && s.CreatedAt >= s.User.UpdatedAt)
            .Select(s => (int?)s.UserId).SingleOrDefaultAsync();
        if (actor == null) throw new Failure(401, "Phiên quản trị đã hết hiệu lực.");
        if (actor == id) throw new Failure(409, "Không thể thao tác trên chính tài khoản đang quản trị.");

        var user = await store.Query<User>().SingleOrDefaultAsync(u => u.Id == id)
            ?? throw new Failure(404, "Không tìm thấy tài khoản.");
        if (user.Role != "Customer")
            throw new Failure(403, "Không được thao tác trên tài khoản quản trị khác.");
        if (targetSession is Guid target)
        {
            var session = await store.Query<UserSession>().SingleOrDefaultAsync(s => s.Id == target && s.UserId == id)
                ?? throw new Failure(404, "Không tìm thấy phiên của tài khoản này.");
            var now = DateTime.UtcNow;
            if (session.RevokedAt != null || session.ExpiresAt <= now || !user.IsActive || session.CreatedAt < user.UpdatedAt)
                throw new Failure(409, "Phiên đã kết thúc. Hãy làm mới danh sách.");
            session.RevokedAt = now;
        }
        else if (action == AccountAction.Delete)
        {
            // SQL Server cascades to sessions and password reset tokens.
            store.Remove(user);
        }
        else if (action == AccountAction.Unlock)
        {
            if (user.IsActive) return;
            user.IsActive = true;
            user.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            if (action == AccountAction.Lock)
            {
                user.IsActive = false;
                user.UpdatedAt = DateTime.UtcNow;
            }
            var now = DateTime.UtcNow;
            var sessions = await store.Query<UserSession>()
                .Where(s => s.UserId == id && s.RevokedAt == null && s.ExpiresAt > now).ToListAsync();
            foreach (var session in sessions) session.RevokedAt = now;
        }
        await store.Save();
    });
}

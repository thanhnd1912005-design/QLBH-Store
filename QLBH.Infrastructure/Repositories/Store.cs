using Microsoft.EntityFrameworkCore;
using QLBH.Application;
using QLBH.Domain;
namespace QLBH.Infrastructure;

public class Store(Shop db) : IStore
{
    public IQueryable<T> Query<T>() where T : class => db.Set<T>();
    public void Add<T>(T entity) where T : class => db.Add(entity);
    public void Remove(Product p) => db.Remove(p);
    public void Remove(CartItem item) => db.Remove(item);
    public void Remove(User user) => db.Remove(user);
    public async Task InTransaction(Func<Task> action)
    {
        await using var tx = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        await action();
        await tx.CommitAsync();
    }
    public Task Save() => db.SaveChangesAsync();
}

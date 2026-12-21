using QLBH.Application;
using QLBH.Domain;
namespace QLBH.Infrastructure;

public class Store(Shop db) : IStore
{
    public IQueryable<T> Query<T>() where T : class => db.Set<T>();
    public void Add<T>(T entity) where T : class => db.Add(entity);
    public void Remove(Product p) => db.Remove(p);
    public Task Save() => db.SaveChangesAsync();
}

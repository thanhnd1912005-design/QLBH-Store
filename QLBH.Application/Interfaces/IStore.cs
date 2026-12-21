using QLBH.Domain;
namespace QLBH.Application;

public interface IStore
{
    IQueryable<T> Query<T>() where T : class;
    void Add<T>(T entity) where T : class;
    void Remove(Product p);
    Task Save();
}
public interface ITokens
{
    string Sign(UserSession session);
    int Days { get; }
    Task Mail(string email, string token);
}
public class Failure(int code, string message) : Exception(message) { public int Code => code; }

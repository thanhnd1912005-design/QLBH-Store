using SimpleShop.Data;
using SimpleShop.Entities;
using Microsoft.EntityFrameworkCore;

namespace SimpleShop.Repositories;

public class ProductRepository(ShopDbContext db)
{
    public Task<List<Product>> Search(string? search, long? min, long? max)
    {
        // Ghép các điều kiện để SQL Server lọc cả tên và giá trong một truy vấn.
        var query = db.Products.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search)) query = query.Where(p => p.Name.Contains(search.Trim()));
        if (min.HasValue) query = query.Where(p => p.Price >= min.Value);
        if (max.HasValue) query = query.Where(p => p.Price <= max.Value);
        return query.OrderByDescending(p => p.Id).ToListAsync();
    }

    public ValueTask<Product?> FindProduct(int id) => db.Products.FindAsync(id);

    public async Task SaveProduct(Product product, byte[]? version)
    {
        if (product.Id == 0) db.Products.Add(product);
        else db.Entry(product).Property(p => p.Version).OriginalValue = version!;
        await db.SaveChangesAsync();
    }

    public Task<int> DeleteProduct(int id, byte[] version) =>
        db.Products.Where(p => p.Id == id && p.Version == version).ExecuteDeleteAsync();

    // Kiểm tra và trừ tồn trong cùng lệnh UPDATE vì có thể có người mua sau lần đọc.
    public Task<int> Deduct(Product product, int quantity) =>
        db.Products.Where(p => p.Id == product.Id && p.Price == product.Price && p.Stock >= quantity)
            .ExecuteUpdateAsync(update => update.SetProperty(p => p.Stock, p => p.Stock - quantity));
}

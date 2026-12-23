using SimpleShop.DTOs;
using SimpleShop.Entities;
using SimpleShop.Models;
using SimpleShop.Repositories;
using Microsoft.EntityFrameworkCore;

namespace SimpleShop.Services;

public class ProductService(ProductRepository repository)
{
    private const decimal DiscountThreshold = 500_000m;
    private const decimal DiscountRate = 0.10m;

    public async Task<Catalog> List(string? search, long? min, long? max)
    {
        if (min < 0 || max < 0 || min > max) throw new ShopException("Khoảng giá không hợp lệ.");
        return new(await repository.Search(search, min, max), search, min, max);
    }

    private async Task<Product> Get(int id) =>
        await repository.FindProduct(id) ?? throw new ShopException("Không tìm thấy sản phẩm.");

    public async Task Save(int id, ProductForm form)
    {
        var name = form.Name?.Trim();
        if (string.IsNullOrEmpty(name) || name.Length > 150)
            throw new ShopException("Tên phải có từ 1 đến 150 ký tự.");
        if (form.Price <= 0) throw new ShopException("Giá bán phải lớn hơn 0.");
        if (form.Stock is not int stock || stock < 0)
            throw new ShopException("Hãy nhập tồn kho là số nguyên không âm.");
        if (id != 0 && form.Version is not { Length: 8 }) throw new ShopException("Thiếu phiên bản.");
        var product = id == 0 ? new Product { Name = name } : await Get(id);
        product.Name = name;
        product.Price = form.Price;
        product.Stock = stock;
        try
        {
            await repository.SaveProduct(product, form.Version);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ShopException("Dữ liệu đã thay đổi. Vui lòng sửa lại.");
        }
    }

    public async Task Delete(int id, byte[] version)
    {
        if (await repository.DeleteProduct(id, version) == 0)
            throw new ShopException("Sản phẩm đã thay đổi hoặc đã bị xóa.");
    }

    public async Task<Receipt> Buy(PurchaseRequest request)
    {
        if (request.Quantity <= 0) throw new ShopException("Số lượng mua phải dương.");
        var product = await Get(request.Id);
        if (request.Quantity > product.Stock) throw new ShopException("Không đủ hàng.");
        // Dùng giá trong SQL Server. Chuyển sang decimal trước khi nhân để tránh tràn long.
        decimal total = (decimal)product.Price * request.Quantity;
        decimal discount = total >= DiscountThreshold ? total * DiscountRate : 0;
        if (await repository.Deduct(product, request.Quantity) != 1)
            throw new ShopException("Giá hoặc tồn kho đã thay đổi. Vui lòng kiểm tra lại.");
        return new(product.Name, request.Quantity, total, discount);
    }
}

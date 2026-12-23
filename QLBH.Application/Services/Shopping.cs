using Microsoft.EntityFrameworkCore;
using QLBH.Domain;

namespace QLBH.Application;

public class Shopping(IStore store)
{
    IQueryable<CartItem> Cart(int user) => store.Query<CartItem>()
        .Where(i => i.UserId == user).Include(i => i.Product).OrderBy(i => i.ProductId);

    static Failure Changed() => new(409, "Giỏ hàng, giá hoặc tồn kho đã thay đổi. Hãy tải lại giỏ.");

    public async Task Change(int user, int id, int quantity, bool add = false)
    {
        var row = await Cart(user).SingleOrDefaultAsync(i => i.ProductId == id);
        if (quantity == 0)
        {
            if (row != null) store.Remove(row);
        }
        else
        {
            if (!add && row == null) throw Changed();
            var product = row?.Product ?? await store.Query<Product>().SingleOrDefaultAsync(p => p.Id == id)
                ?? throw new Failure(404, "Sản phẩm không còn tồn tại.");
            long count = (long)quantity + (add ? row?.Quantity ?? 0 : 0);
            if (product.Price <= 0 || count < 1 || count > product.Stock)
                throw new Failure(400, "Giá không hợp lệ hoặc số lượng trong giỏ vượt tồn kho.");
            if (row == null) store.Add(new CartItem { UserId = user, Product = product, Quantity = quantity });
            else row.Quantity = quantity;
        }
        await Save();
    }

    async Task Save()
    {
        try { await store.Save(); }
        catch (DbUpdateConcurrencyException) { throw Changed(); }
    }

    static string Label(Product p) => $"{p.Name} · {p.Color} · {p.Size}";

    async Task<CartQuote> Calculate(List<CartItem> rows, string? code)
    {
        var items = rows.Select(i => new CartLine(i.ProductId, Label(i.Product), i.Product.Price,
            i.Quantity, i.Product.Stock, Convert.ToBase64String(i.Version))).ToArray();
        var total = items.Sum(i => i.Amount);
        var featured = await store.Query<Coupon>().AsNoTracking().SingleOrDefaultAsync(c =>
            c.Code == "SHOP15" && c.Percent == 15 && c.Active &&
            (c.ExpiresUtc == null || c.ExpiresUtc > DateTime.UtcNow));
        var saving = featured != null && CartQuote.Eligible(total)
            ? decimal.Round(Math.Min(total * 0.15m, featured.MaxDiscount), 2, MidpointRounding.AwayFromZero)
            : 0m;
        string? applied = null;
        if (!string.IsNullOrWhiteSpace(code))
        {
            if (featured == null || !string.Equals(code.Trim(), featured.Code, StringComparison.OrdinalIgnoreCase))
                throw new Failure(400, "Voucher không hợp lệ hoặc đã hết hạn.");
            if (saving > 0) applied = featured.Code;
        }
        var discount = applied == null ? 0m : saving;
        // Phiên bản dòng thay đổi khi sửa giỏ. Giá được đối chiếu lại khi xác nhận.
        var revision = string.Join("|", items.Select(i =>
            FormattableString.Invariant($"{i.ProductId}:{i.Version}:{i.Price:F2}"))) +
            FormattableString.Invariant($"/{applied}/{discount:F2}");
        return new(items, total, discount, applied, revision, featured, saving);
    }

    public async Task<CartQuote> Quote(int user, string? code) =>
        await Calculate(await Cart(user).AsNoTracking().ToListAsync(), code);

    public async Task<CartQuote> Place(int user, Checkout input)
    {
        var rows = await Cart(user).ToListAsync();
        var quote = await Calculate(rows, input.Code);
        if (!quote.Ready || quote.Revision != input.Revision ||
            (!string.IsNullOrWhiteSpace(input.Code) && quote.Code == null)) throw Changed();
        var purchase = new Purchase
        {
            CustomerId = user, Total = quote.Total, Discount = quote.Discount, Code = quote.Code,
            Lines = quote.Items.Select(i => new PurchaseLine
            {
                ProductId = i.ProductId, Label = i.Label, Price = i.Price, Quantity = i.Quantity
            }).ToList()
        };
        store.Add(purchase);
        foreach (var row in rows)
        {
            var p = row.Product;
            var before = p.Stock;
            p.Stock -= row.Quantity;
            p.UpdatedAt = DateTime.UtcNow;
            store.Add(new StockMovement { Product = p, Label = Label(p), Before = before,
                After = p.Stock, Reason = "Khách mua hàng" });
            store.Remove(row);
        }
        // EF ghi toàn bộ trong một giao dịch. Không để hai yêu cầu cùng chốt một giỏ.
        await Save();
        return quote with { PurchaseId = purchase.Id };
    }

    public async Task<PurchasePage> History(int customer, long? before)
    {
        const int pageSize = 5;
        var orders = store.Query<Purchase>().AsNoTracking().Where(o => o.CustomerId == customer);
        if (before.HasValue) orders = orders.Where(o => o.Id < before.Value);
        var page = await orders.OrderByDescending(o => o.Id).Take(pageSize + 1)
            .Select(o => new PurchaseReceipt(o.Id, o.PurchasedAt, o.Total, o.Discount, o.Code,
                o.Lines.OrderBy(i => i.ProductId)
                    .Select(i => new PurchasedItem(i.Label, i.Price, i.Quantity)).ToArray()))
            .ToArrayAsync();
        return new(page.Take(pageSize).ToArray(), page.Length > pageSize);
    }
}

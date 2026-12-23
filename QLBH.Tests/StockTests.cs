using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using QLBH.Domain;
using Xunit;

public partial class Flows
{
    [Fact]
    public async Task InventoryHistory()
    {
        var id = await db.Products.Where(p => p.Stock == 0).Select(p => p.Id).FirstAsync();
        var path = $"admin/stock/{id}";
        var inbound = new StockChange(8, false, "Nhập thử", 0);
        await Check("POST", path, 401, inbound);
        await Login("customer3@example.test");
        await Check("GET", "admin/stock", 403);
        await Check("POST", path, 403, inbound);
        await Login("admin1@example.test");
        await Check("POST", path, 400, inbound with { Quantity = 0 });
        await Check("POST", path, 200, inbound);
        await Check("POST", path, 409, inbound);
        await Check("PATCH", $"products/{id}?expectedStock=0", 409, new { stock = 4 });
        await Check("POST", path, 400, new StockChange(9, true, "Xuất quá tồn", 8));
        await Check("POST", path, 200, new StockChange(5, true, "Xuất thử", 8));
        var history = await c.GetFromJsonAsync<StockLog>($"admin/stock?productId={id}");
        Assert.Equal(2, history!.Total);
        Assert.Equal(3, history.Items[0].After);
        Assert.Equal(8, history.Items[0].Before);
        var low = await c.GetFromJsonAsync<Catalog>("products?availability=low");
        Assert.Contains(low!.Items, p => p.Id == id);
        Assert.All(low.Items, p => Assert.InRange(p.Stock, 1, 5));
        await Check("DELETE", $"products/{id}", 204);
        Assert.Equal(3, await db.StockMovements.CountAsync(m => m.ProductId == null));
    }
}

using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Nodes;
using QLBH.Domain;
using System.ComponentModel.DataAnnotations;
namespace QLBH.Application;

public class Search
{
    public string? Keyword { get; set; }
    public string? Category { get; set; }
    public string? Color { get; set; }
    public string? Size { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string SortBy { get; set; } = "createdAt"; public string SortOrder { get; set; } = "desc";
    [Range(1, 10000000)] public int Page { get; set; } = 1;
    [Range(1, 100)] public int PageSize { get; set; } = 12;
}
public class Products(IStore store)
{
    IQueryable<Product> All => store.Query<Product>();
    static Failure Bad() => new(400, "Kiểm tra trường dữ liệu, giá, tồn kho và kích cỡ.");
    public async Task<Product> Get(int id) => await All.SingleOrDefaultAsync(x => x.Id == id) ?? throw new Failure(404, "Không tìm thấy sản phẩm.");
    public async Task<Catalog> List(Search s)
    {
        if (s.MinPrice < 0 || s.MaxPrice < 0 || s.MinPrice > s.MaxPrice || s.SortOrder is not ("asc" or "desc")) throw Bad();
        var q = All.AsNoTracking();
        if (s.Keyword != null) q = q.Where(x => x.Name.Contains(s.Keyword));
        if (s.Category != null) q = q.Where(x => x.Category == s.Category);
        if (s.Color != null) q = q.Where(x => x.Color == s.Color);
        if (s.Size != null) q = q.Where(x => x.Size == s.Size);
        if (s.MinPrice != null) q = q.Where(x => x.Price >= s.MinPrice);
        if (s.MaxPrice != null) q = q.Where(x => x.Price <= s.MaxPrice);
        bool asc = s.SortOrder == "asc";
        var sorted = s.SortBy switch
        {
            "price" => asc ? q.OrderBy(x => x.Price) : q.OrderByDescending(x => x.Price),
            "name" => asc ? q.OrderBy(x => x.Name) : q.OrderByDescending(x => x.Name),
            "createdAt" => asc ? q.OrderBy(x => x.CreatedAt) : q.OrderByDescending(x => x.CreatedAt),
            _ => throw Bad()
        };
        return new(await sorted.ThenBy(x => x.Id).Skip((s.Page - 1) * s.PageSize).Take(s.PageSize).ToArrayAsync(), await q.CountAsync(), await All.Select(x => x.Category).Distinct().Order().ToArrayAsync(), await All.Select(x => x.Color).Distinct().Order().ToArrayAsync());
    }
    public async Task<Stats> Dashboard() => new(await All.CountAsync(), await All.CountAsync(x => x.Stock > 0), await All.CountAsync(x => x.Stock == 0), await All.Select(x => x.Category).Distinct().CountAsync(), await All.OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id).Take(5).ToArrayAsync());
    static readonly string[] Allowed = ["name", "category", "description", "color", "size", "stock", "price", "imageUrl"];
    public async Task<Product> Write(int? id, JsonObject body)
    {
        if (body.Count == 0 || body.Any(k => !Allowed.Contains(k.Key) || (k.Value == null && k.Key != "imageUrl")) || id == null && Allowed.Take(7).Any(k => !body.ContainsKey(k))) throw Bad();
        var p = id.HasValue ? await Get(id.Value) : new Product();
        var options = JsonSerializerOptions.Web;
        var merged = JsonSerializer.SerializeToNode(p, options)!;
        foreach (var field in body) merged[field.Key] = field.Value?.DeepClone();
        var next = merged.Deserialize<Product>(options)!;
        if (!Validator.TryValidateObject(next, new(next), null, true) || decimal.Round(next.Price, 2) != next.Price) throw Bad();
        foreach (var key in body.Select(f => f.Key))
        {
            var prop = typeof(Product).GetProperty(char.ToUpperInvariant(key[0]) + key[1..])!;
            prop.SetValue(p, prop.GetValue(next));
        }
        p.UpdatedAt = DateTime.UtcNow; if (id == null) store.Add(p); await store.Save(); return p;
    }
    public async Task Delete(int id) { store.Remove(await Get(id)); await store.Save(); }
}

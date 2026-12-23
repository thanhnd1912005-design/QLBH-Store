using SimpleShop.Entities;
namespace SimpleShop.Models;

public record Catalog(List<Product> Items, string? Search, long? Min, long? Max);

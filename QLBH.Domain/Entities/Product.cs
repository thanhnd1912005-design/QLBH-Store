using System.ComponentModel.DataAnnotations;
namespace QLBH.Domain;

public class Product
{
    public int Id { get; set; }
    [Required, MaxLength(200)] public string Name { get; set; } = "";
    [Required, MaxLength(100)] public string Category { get; set; } = "";
    [Required] public string Description { get; set; } = "";
    [Range(typeof(decimal), "0.01", "9999999999999999.99")] public decimal Price { get; set; }
    [Required, MaxLength(50)] public string Color { get; set; } = "";
    [Required, MaxLength(20), RegularExpression("S|M|L|XL|XXL")] public string Size { get; set; } = "M";
    [Range(0, int.MaxValue)] public int Stock { get; set; }
    public string? ImageUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
public record Catalog(Product[] Items, int Total, string[] Categories, string[] Colors);
public record Stats(int Total, int Available, int SoldOut, int Categories, Product[] Recent);
public record Profile(int Id, string FullName, string Email, string? Phone, string Role);
public record LoginResult(string AccessToken, Profile User);

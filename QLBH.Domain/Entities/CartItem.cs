using System.ComponentModel.DataAnnotations;

namespace QLBH.Domain;

public class CartItem
{
    public int UserId { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int Quantity { get; set; }
    [Timestamp] public byte[] Version { get; set; } = [];
}

public record CartChange([Range(1, int.MaxValue)] int Quantity);
public record CartLine(int ProductId, string Label, decimal Price, int Quantity, int Stock, string Version)
{
    public decimal Amount => Price * Quantity;
}
public record CartQuote(CartLine[] Items, decimal Total, decimal Discount, string? Code, string Revision,
    Coupon? Featured, decimal FeaturedSaving)
{
    public const decimal Threshold = 500_000m;
    public long? PurchaseId { get; init; }
    public static bool Eligible(decimal total) => total > Threshold;
    public decimal Payable => Total - Discount;
    public bool Ready => Items.Length > 0 && Items.All(i => i.Stock >= i.Quantity && i.Price > 0);
}

public record Checkout([Required] string Revision, string? Code);

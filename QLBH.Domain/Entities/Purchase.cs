using System.ComponentModel.DataAnnotations;

namespace QLBH.Domain;

public class Purchase
{
    public long Id { get; set; }
    public int? CustomerId { get; set; }
    public DateTimeOffset PurchasedAt { get; set; } = DateTimeOffset.UtcNow;
    public decimal Total { get; set; }
    public decimal Discount { get; set; }
    [MaxLength(20)] public string? Code { get; set; }
    public List<PurchaseLine> Lines { get; set; } = [];
}

// Snapshot independent of subsequent catalog changes or product deletion.
public class PurchaseLine
{
    public long PurchaseId { get; set; }
    public int ProductId { get; set; }
    [MaxLength(300)] public string Label { get; set; } = "";
    public decimal Price { get; set; }
    public int Quantity { get; set; }
}

public record PurchasedItem(string Label, decimal Price, int Quantity);
public record PurchaseReceipt(long Id, DateTimeOffset PurchasedAt, decimal Total,
    decimal Discount, string? Code, PurchasedItem[] Items)
{
    public decimal Payable => Total - Discount;
}
public record PurchasePage(PurchaseReceipt[] Orders, bool HasMore);

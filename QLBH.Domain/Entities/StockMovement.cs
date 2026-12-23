using System.ComponentModel.DataAnnotations;

namespace QLBH.Domain;

public class StockMovement
{
    public int Id { get; set; }
    public int? ProductId { get; set; }
    public Product? Product { get; set; }
    [MaxLength(300)] public string Label { get; set; } = "";
    public int Before { get; set; }
    public int After { get; set; }
    [MaxLength(200)] public string Reason { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public record StockChange([Range(1, int.MaxValue)] int Quantity, bool Outgoing,
    [Required, MaxLength(200)] string Reason, [Range(0, int.MaxValue)] int ExpectedStock);
public record StockLog(StockMovement[] Items, int Total);

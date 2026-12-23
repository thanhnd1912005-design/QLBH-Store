using System.ComponentModel.DataAnnotations;

namespace QLBH.Domain;

public class Coupon
{
    [Key, MaxLength(20)] public string Code { get; set; } = "";
    public int Percent { get; set; }
    public long MaxDiscount { get; set; }
    public bool Active { get; set; } = true;
    public DateTime? ExpiresUtc { get; set; }
}

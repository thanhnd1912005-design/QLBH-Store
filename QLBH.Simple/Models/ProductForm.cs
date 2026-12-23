namespace SimpleShop.Models;

// Phân biệt bỏ trống tồn kho với chủ động nhập 0 (hết hàng).
public record ProductForm(string? Name, long Price, int? Stock, byte[]? Version);

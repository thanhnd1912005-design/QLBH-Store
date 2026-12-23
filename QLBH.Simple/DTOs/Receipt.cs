namespace SimpleShop.DTOs;

public record Receipt(string ProductName, int Quantity, decimal Total, decimal Discount)
{
    public decimal Payable => Total - Discount;
}

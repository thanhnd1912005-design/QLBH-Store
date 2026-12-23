namespace SimpleShop.Entities;

public class Product
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public long Price { get; set; }
    public int Stock { get; set; }
    public byte[] Version { get; set; } = [];
}

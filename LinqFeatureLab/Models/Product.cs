namespace LinqFeatureLab.Models;

public sealed class Product
{
    public int Id { get; init; }
    public string Name { get; init; } = "";
    public string Category { get; init; } = "";
    public decimal Price { get; init; }
    public int StockQuantity { get; set; }
    public bool IsAvailable { get; set; }
}

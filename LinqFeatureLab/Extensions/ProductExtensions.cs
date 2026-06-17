using LinqFeatureLab.Models;

namespace LinqFeatureLab.Extensions;

public static class ProductExtensions
{
    // These custom extension methods make domain-specific LINQ pipelines read naturally.
    public static IEnumerable<Product> ExpensiveProducts(this IEnumerable<Product> products, decimal minimumPrice) =>
        products.Where(product => product.Price >= minimumPrice);

    public static IEnumerable<Product> InCategory(this IEnumerable<Product> products, string category) =>
        products.Where(product => product.Category.Equals(category, StringComparison.OrdinalIgnoreCase));

    public static IEnumerable<Product> AvailableProducts(this IEnumerable<Product> products) =>
        products.Where(product => product.IsAvailable);

    public static decimal TotalInventoryValue(this IEnumerable<Product> products) =>
        products.Sum(product => product.Price * product.StockQuantity);
}

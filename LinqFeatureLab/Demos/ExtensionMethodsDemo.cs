using LinqFeatureLab.Data;
using LinqFeatureLab.Extensions;

namespace LinqFeatureLab.Demos;

public static class ExtensionMethodsDemo
{
    public static void Run()
    {
        var products = SampleData.CreateProducts();

        DemoPrinter.Header("Extension Methods");
        Console.WriteLine("LINQ works because IEnumerable<T> is extended with query operators like Where, Select, OrderBy, and GroupBy.");

        var builtInPipeline = products
            .Where(product => product.IsAvailable)
            .GroupBy(product => product.Category)
            .OrderBy(group => group.Key)
            .Select(group => new { Category = group.Key, Count = group.Count() });

        foreach (var item in builtInPipeline) Console.WriteLine($"{item.Category}: {item.Count}");

        DemoPrinter.Section("Custom extension methods");
        var customPipeline = products
            .AvailableProducts()
            .InCategory("Software")
            .ExpensiveProducts(100)
            .OrderBy(product => product.Name);

        foreach (var product in customPipeline) Console.WriteLine($"{product.Name}: {product.Price:C}");
        Console.WriteLine($"Total inventory value: {products.TotalInventoryValue():C}");
    }
}

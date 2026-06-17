using LinqFeatureLab.Data;
using LinqFeatureLab.Reports;

namespace LinqFeatureLab.Demos;

public static class QueryComposabilityDemo
{
    public static void Run()
    {
        var products = SampleData.CreateProducts();

        DemoPrinter.Header("Query Composability");

        bool onlyAvailable = true;
        string? categoryFilter = "Software";
        decimal? minimumPrice = 100m;
        string? searchText = "Course";
        bool orderByPrice = true;

        var query = LinqQueries.ComposeProductQuery(products, onlyAvailable, categoryFilter, minimumPrice, searchText, orderByPrice);

        Console.WriteLine("The query was built step by step and executes only when we iterate it.");
        foreach (var product in query) Console.WriteLine($"{product.Name}: {product.Price:C}");

        var tooEarly = products.ToList();
        Console.WriteLine($"Calling ToList early created {tooEarly.Count} in-memory items before the filters were chosen.");
    }
}

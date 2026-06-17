using LinqFeatureLab.Models;

namespace LinqFeatureLab.Demos;

public static class DeferredExecutionDemo
{
    public static IEnumerable<Product> CreateDeferredQuery(List<Product> products) =>
        products.Where(product => product.Price >= 100);

    public static IReadOnlyList<Product> CreateImmediateQuery(List<Product> products) =>
        products.Where(product => product.Price >= 100).ToList();

    public static void Run()
    {
        DemoPrinter.Header("Deferred Execution");

        var products = new List<Product>
        {
            new() { Id = 1, Name = "Notebook", Category = "Books", Price = 18m, StockQuantity = 10, IsAvailable = true },
            new() { Id = 2, Name = "Course", Category = "Software", Price = 129m, StockQuantity = 10, IsAvailable = true }
        };

        var deferredQuery = CreateDeferredQuery(products);
        Console.WriteLine("The query is defined, but it has not run yet.");

        products.Add(new Product { Id = 3, Name = "Workshop", Category = "Services", Price = 250m, StockQuantity = 5, IsAvailable = true });

        Console.WriteLine("Deferred query results after adding a product:");
        foreach (var product in deferredQuery) Console.WriteLine(product.Name);

        var immediateResults = CreateImmediateQuery(products);
        products.Add(new Product { Id = 4, Name = "Consulting", Category = "Services", Price = 500m, StockQuantity = 2, IsAvailable = true });

        Console.WriteLine("ToList materialized the query, so the later product is not included:");
        foreach (var product in immediateResults) Console.WriteLine(product.Name);

        Console.WriteLine("ToList, ToArray, Count, First, and similar methods execute a query immediately.");
    }
}

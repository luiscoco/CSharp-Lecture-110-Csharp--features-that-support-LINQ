using LinqFeatureLab.Models;

namespace LinqFeatureLab.Demos;

public static class InitializerDemo
{
    public static void Run()
    {
        DemoPrinter.Header("Object and Collection Initializers");

        var product = new Product { Id = 101, Name = "Mentoring Call", Category = "Services", Price = 150m, StockQuantity = 10, IsAvailable = true };
        var customer = new Customer { Id = 201, Name = "Fatima Noor", Email = "fatima@example.com" };

        var products = new List<Product>
        {
            product,
            new() { Id = 102, Name = "Testing Workshop", Category = "Software", Price = 220m, StockQuantity = 7, IsAvailable = true },
            new() { Id = 103, Name = "Desk Mat", Category = "Hardware", Price = 29m, StockQuantity = 25, IsAvailable = true }
        };

        var order = new Order
        {
            Id = 9001,
            CustomerId = customer.Id,
            OrderedAt = DateTime.Today,
            Lines =
            [
                new() { ProductId = 101, Quantity = 1, UnitPrice = 150m },
                new() { ProductId = 102, Quantity = 2, UnitPrice = 220m }
            ]
        };

        var report =
            from line in order.Lines
            join item in products on line.ProductId equals item.Id
            select new { item.Name, line.Quantity, line.LineTotal };

        Console.WriteLine("Initializers reduce boilerplate and make test data easier to build for LINQ queries.");
        foreach (var item in report) Console.WriteLine($"{item.Name}: {item.Quantity} x = {item.LineTotal:C}");
    }
}

using LinqFeatureLab.Models;

namespace LinqFeatureLab.Data;

public static class SampleData
{
    // Object and collection initializers keep sample data compact and readable.
    public static List<Product> CreateProducts() =>
    [
        new() { Id = 1, Name = "C# Fundamentals Course", Category = "Software", Price = 129m, StockQuantity = 100, IsAvailable = true },
        new() { Id = 2, Name = "LINQ Deep Dive Course", Category = "Software", Price = 179m, StockQuantity = 80, IsAvailable = true },
        new() { Id = 3, Name = "Mechanical Keyboard", Category = "Hardware", Price = 145m, StockQuantity = 14, IsAvailable = true },
        new() { Id = 4, Name = "USB-C Dock", Category = "Hardware", Price = 89m, StockQuantity = 6, IsAvailable = true },
        new() { Id = 5, Name = "Cloud Hosting Credit", Category = "Services", Price = 250m, StockQuantity = 30, IsAvailable = true },
        new() { Id = 6, Name = "Code Review Session", Category = "Services", Price = 320m, StockQuantity = 5, IsAvailable = true },
        new() { Id = 7, Name = "Notebook", Category = "Books", Price = 18m, StockQuantity = 200, IsAvailable = true },
        new() { Id = 8, Name = "C# Pocket Guide", Category = "Books", Price = 42m, StockQuantity = 0, IsAvailable = false },
        new() { Id = 9, Name = "Refactoring Workshop", Category = "Software", Price = 480m, StockQuantity = 12, IsAvailable = true },
        new() { Id = 10, Name = "Legacy Adapter", Category = "Hardware", Price = 35m, StockQuantity = 2, IsAvailable = true }
    ];

    public static List<Customer> CreateCustomers() =>
    [
        new() { Id = 1, Name = "Ava Johnson", Email = "ava@example.com" },
        new() { Id = 2, Name = "Ben Carter", Email = "ben@example.com" },
        new() { Id = 3, Name = "Chen Wu", Email = "chen@example.com" },
        new() { Id = 4, Name = "Dina Singh", Email = "dina@example.com" },
        new() { Id = 5, Name = "Elena Rossi", Email = "elena@example.com" }
    ];

    public static List<Order> CreateOrders() =>
    [
        new()
        {
            Id = 1001, CustomerId = 1, OrderedAt = new DateTime(2026, 1, 12),
            Lines =
            [
                new() { ProductId = 1, Quantity = 1, UnitPrice = 129m },
                new() { ProductId = 3, Quantity = 1, UnitPrice = 145m }
            ]
        },
        new()
        {
            Id = 1002, CustomerId = 2, OrderedAt = new DateTime(2026, 1, 24),
            Lines =
            [
                new() { ProductId = 2, Quantity = 2, UnitPrice = 169m },
                new() { ProductId = 7, Quantity = 3, UnitPrice = 18m }
            ]
        },
        new()
        {
            Id = 1003, CustomerId = 1, OrderedAt = new DateTime(2026, 2, 8),
            Lines =
            [
                new() { ProductId = 5, Quantity = 1, UnitPrice = 250m },
                new() { ProductId = 6, Quantity = 1, UnitPrice = 320m }
            ]
        },
        new()
        {
            Id = 1004, CustomerId = 3, OrderedAt = new DateTime(2026, 2, 17),
            Lines =
            [
                new() { ProductId = 9, Quantity = 1, UnitPrice = 480m },
                new() { ProductId = 4, Quantity = 1, UnitPrice = 89m }
            ]
        },
        new()
        {
            Id = 1005, CustomerId = 2, OrderedAt = new DateTime(2026, 3, 3),
            Lines =
            [
                new() { ProductId = 2, Quantity = 1, UnitPrice = 179m },
                new() { ProductId = 5, Quantity = 2, UnitPrice = 240m }
            ]
        },
        new()
        {
            Id = 1006, CustomerId = 4, OrderedAt = new DateTime(2026, 3, 14),
            Lines =
            [
                new() { ProductId = 3, Quantity = 2, UnitPrice = 140m }
            ]
        }
    ];
}

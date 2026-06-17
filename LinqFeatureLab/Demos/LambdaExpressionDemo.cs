using LinqFeatureLab.Data;
using LinqFeatureLab.Reports;

namespace LinqFeatureLab.Demos;

public static class LambdaExpressionDemo
{
    public static void Run()
    {
        var products = SampleData.CreateProducts();
        var customers = SampleData.CreateCustomers();
        var orders = SampleData.CreateOrders();

        DemoPrinter.Header("Lambda Expressions");
        Console.WriteLine("In product => product.Price > 100, product is the input, => is the lambda operator, and the expression returns a bool.");

        foreach (var product in products.Where(product => product.Price > 100))
            Console.WriteLine($"Where: {product.Name}");

        foreach (var name in products.Select(product => product.Name.ToUpperInvariant()).Take(3))
            Console.WriteLine($"Select: {name}");

        foreach (var product in products.OrderBy(product => product.Name).Take(3))
            Console.WriteLine($"OrderBy: {product.Name}");

        Console.WriteLine($"Any expensive orders: {orders.Any(order => LinqQueries.CalculateOrderTotal(order) > 500)}");
        Console.WriteLine($"All products have names: {products.All(product => !string.IsNullOrWhiteSpace(product.Name))}");
        Console.WriteLine($"Available product count: {products.Count(product => product.IsAvailable)}");
        Console.WriteLine($"First unavailable product: {products.FirstOrDefault(product => !product.IsAvailable)?.Name ?? "None"}");
        Console.WriteLine($"Total sales amount: {orders.Sum(LinqQueries.CalculateOrderTotal):C}");
        Console.WriteLine($"Customers with orders: {customers.Count(customer => orders.Any(order => order.CustomerId == customer.Id))}");
    }
}

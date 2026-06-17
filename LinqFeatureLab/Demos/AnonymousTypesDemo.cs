using LinqFeatureLab.Data;
using LinqFeatureLab.Reports;

namespace LinqFeatureLab.Demos;

public static class AnonymousTypesDemo
{
    public static void Run()
    {
        var products = SampleData.CreateProducts();
        var customers = SampleData.CreateCustomers();
        var orders = SampleData.CreateOrders();

        DemoPrinter.Header("Anonymous Types");
        Console.WriteLine("Anonymous types are compiler-created types for temporary query results, not public API return types.");

        foreach (var item in products.Select(product => new { product.Name, product.Price }).Take(4))
            Console.WriteLine($"{item.Name}: {item.Price:C}");

        var customerTotals =
            from customer in customers
            join order in orders on customer.Id equals order.CustomerId into customerOrders
            select new { customer.Name, Total = customerOrders.Sum(LinqQueries.CalculateOrderTotal) };

        foreach (var item in customerTotals) Console.WriteLine($"{item.Name}: {item.Total:C}");

        foreach (var item in products.GroupBy(product => product.Category).Select(group => new { Category = group.Key, Count = group.Count() }))
            Console.WriteLine($"{item.Category}: {item.Count}");

        var orderSummaries = orders.Join(customers, order => order.CustomerId, customer => customer.Id,
            (order, customer) => new { OrderId = order.Id, Customer = customer.Name, Total = LinqQueries.CalculateOrderTotal(order) });

        foreach (var item in orderSummaries) Console.WriteLine($"Order {item.OrderId}: {item.Customer}, {item.Total:C}");
    }
}

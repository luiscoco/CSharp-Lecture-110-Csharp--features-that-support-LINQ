using LinqFeatureLab.Data;
using LinqFeatureLab.Models;
using LinqFeatureLab.Reports;

namespace LinqFeatureLab.Demos;

public static class ImperativeToLinqRefactoringDemo
{
    public static void Run()
    {
        var products = SampleData.CreateProducts();
        var orders = SampleData.CreateOrders();
        var customers = SampleData.CreateCustomers();

        DemoPrinter.Header("Imperative Code Refactored into LINQ");

        var expensiveWithLoop = new List<Product>();
        foreach (var product in products)
        {
            if (product.Price >= 100) expensiveWithLoop.Add(product);
        }

        var expensiveWithLinq = products.Where(product => product.Price >= 100);
        Console.WriteLine($"Filter products: loop={expensiveWithLoop.Count}, LINQ={expensiveWithLinq.Count()}");

        decimal loopRevenue = 0;
        foreach (var order in orders)
        {
            foreach (var line in order.Lines) loopRevenue += line.LineTotal;
        }

        var linqRevenue = orders.SelectMany(order => order.Lines).Sum(line => line.LineTotal);
        Console.WriteLine($"Total revenue: loop={loopRevenue:C}, LINQ={linqRevenue:C}");

        var loopGroups = new Dictionary<string, List<Product>>();
        foreach (var product in products)
        {
            loopGroups.TryAdd(product.Category, []);
            loopGroups[product.Category].Add(product);
        }

        var linqGroups = products.GroupBy(product => product.Category);
        Console.WriteLine($"Group products: loop={loopGroups.Count}, LINQ={linqGroups.Count()}");

        var customersWithOrdersLoop = new List<Customer>();
        foreach (var customer in customers)
        {
            if (orders.Any(order => order.CustomerId == customer.Id)) customersWithOrdersLoop.Add(customer);
        }

        var customersWithOrdersLinq = customers.Where(customer => orders.Any(order => order.CustomerId == customer.Id));
        Console.WriteLine($"Customers with orders: loop={customersWithOrdersLoop.Count}, LINQ={customersWithOrdersLinq.Count()}");

        var summariesWithLoop = new List<string>();
        foreach (var product in products)
        {
            summariesWithLoop.Add($"{product.Name} ({product.Category}) - {product.Price:C}");
        }

        var summariesWithLinq = products.Select(product => $"{product.Name} ({product.Category}) - {product.Price:C}");
        foreach (var summary in summariesWithLinq.Take(3)) Console.WriteLine(summary);

        Console.WriteLine("LINQ improves readability for filtering, projection, grouping, and aggregation. A loop can still be clearer for complex step-by-step algorithms.");
    }
}

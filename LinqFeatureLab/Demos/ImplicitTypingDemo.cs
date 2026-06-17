using LinqFeatureLab.Data;
using LinqFeatureLab.Reports;

namespace LinqFeatureLab.Demos;

public static class ImplicitTypingDemo
{
    public static void Run()
    {
        var products = SampleData.CreateProducts();
        var customers = SampleData.CreateCustomers();
        var orders = SampleData.CreateOrders();

        DemoPrinter.Header("Implicit Typing with var");
        Console.WriteLine("var is not dynamic typing. The compiler still knows the real type at compile time.");

        var filteredProducts = products.Where(product => product.Price > 100);
        Console.WriteLine($"Filtered query runtime type: {filteredProducts.GetType().Name}");

        var projectedProducts = products.Select(product => new { product.Name, product.Price });
        Console.WriteLine($"Anonymous projection runtime type: {projectedProducts.GetType().Name}");
        foreach (var item in projectedProducts.Take(3)) Console.WriteLine($"{item.Name}: {item.Price:C}");

        var groupedProducts = products.GroupBy(product => product.Category);
        foreach (var group in groupedProducts) Console.WriteLine($"{group.Key}: {group.Count()} products");

        var joinedResults = customers.Join(
            orders,
            customer => customer.Id,
            order => order.CustomerId,
            (customer, order) => new { Customer = customer.Name, order.Id, Total = LinqQueries.CalculateOrderTotal(order) });
        foreach (var item in joinedResults.Take(3)) Console.WriteLine($"{item.Customer} placed order {item.Id} for {item.Total:C}");

        decimal taxRate = 0.21m;
        Console.WriteLine($"Explicit decimal taxRate = {taxRate:P0} is clearer than var when the numeric type matters.");
    }
}

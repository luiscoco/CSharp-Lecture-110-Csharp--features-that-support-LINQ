using LinqFeatureLab.Data;
using LinqFeatureLab.Reports;

namespace LinqFeatureLab.Demos;

public static class QueryExpressionDemo
{
    public static void Run()
    {
        var products = SampleData.CreateProducts();
        var customers = SampleData.CreateCustomers();
        var orders = SampleData.CreateOrders();

        DemoPrinter.Header("Query Expression Demo");
        Console.WriteLine("Query syntax is translated by the compiler into method calls like Where, Select, OrderBy, GroupBy, and Join.");

        DemoPrinter.Section("from / where / orderby / select");
        var querySyntax =
            from product in products
            where product.IsAvailable && product.Price >= 100
            orderby product.Price descending
            select new { product.Name, product.Price };

        var methodSyntax = products
            .Where(product => product.IsAvailable && product.Price >= 100)
            .OrderByDescending(product => product.Price)
            .Select(product => new { product.Name, product.Price });

        Console.WriteLine("Query syntax:");
        foreach (var item in querySyntax) Console.WriteLine($"{item.Name}: {item.Price:C}");
        Console.WriteLine("Method syntax:");
        foreach (var item in methodSyntax) Console.WriteLine($"{item.Name}: {item.Price:C}");

        DemoPrinter.Section("join");
        var joinedQuery =
            from order in orders
            join customer in customers on order.CustomerId equals customer.Id
            select new { order.Id, Customer = customer.Name, Total = LinqQueries.CalculateOrderTotal(order) };

        var joinedMethod = orders.Join(
            customers,
            order => order.CustomerId,
            customer => customer.Id,
            (order, customer) => new { order.Id, Customer = customer.Name, Total = LinqQueries.CalculateOrderTotal(order) });

        foreach (var item in joinedQuery) Console.WriteLine($"Query: Order {item.Id}, {item.Customer}, {item.Total:C}");
        foreach (var item in joinedMethod) Console.WriteLine($"Method: Order {item.Id}, {item.Customer}, {item.Total:C}");

        DemoPrinter.Section("group by");
        var groupedQuery =
            from product in products
            group product by product.Category into categoryGroup
            orderby categoryGroup.Key
            select new { Category = categoryGroup.Key, Count = categoryGroup.Count() };

        var groupedMethod = products
            .GroupBy(product => product.Category)
            .OrderBy(group => group.Key)
            .Select(group => new { Category = group.Key, Count = group.Count() });

        foreach (var item in groupedQuery) Console.WriteLine($"Query: {item.Category}: {item.Count}");
        foreach (var item in groupedMethod) Console.WriteLine($"Method: {item.Category}: {item.Count}");
    }
}

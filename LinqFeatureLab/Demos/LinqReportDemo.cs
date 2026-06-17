using LinqFeatureLab.Data;
using LinqFeatureLab.Reports;

namespace LinqFeatureLab.Demos;

public static class LinqReportDemo
{
    public static void Run()
    {
        var products = SampleData.CreateProducts();
        var customers = SampleData.CreateCustomers();
        var orders = SampleData.CreateOrders();

        DemoPrinter.Header("Full LINQ Business Report");

        DemoPrinter.Section("Top 5 products by revenue");
        foreach (var item in LinqQueries.TopProductsByRevenue(products, orders, 5))
            Console.WriteLine($"{item.ProductName}: {item.Revenue:C}");

        DemoPrinter.Section("Total revenue by customer");
        foreach (var item in LinqQueries.TotalRevenueByCustomer(customers, orders))
            Console.WriteLine($"{item.CustomerName}: {item.Revenue:C}");

        DemoPrinter.Section("Total revenue by category");
        foreach (var item in LinqQueries.TotalRevenueByCategory(products, orders))
            Console.WriteLine($"{item.Category}: {item.Revenue:C}");

        DemoPrinter.Section("Customers with no orders");
        foreach (var customer in LinqQueries.CustomersWithNoOrders(customers, orders))
            Console.WriteLine(customer.Name);

        DemoPrinter.Section("Orders above average order value");
        foreach (var order in LinqQueries.OrdersAboveAverageValue(orders))
            Console.WriteLine($"Order {order.Id}: {LinqQueries.CalculateOrderTotal(order):C}");

        DemoPrinter.Section("Products never ordered");
        foreach (var product in LinqQueries.ProductsNeverOrdered(products, orders))
            Console.WriteLine(product.Name);

        DemoPrinter.Section("Monthly sales summary");
        foreach (var item in LinqQueries.MonthlySalesSummary(orders))
            Console.WriteLine($"{item.Year}-{item.Month:00}: {item.Revenue:C}");
    }
}

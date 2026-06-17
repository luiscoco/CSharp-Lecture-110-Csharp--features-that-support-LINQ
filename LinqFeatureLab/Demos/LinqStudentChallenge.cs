using LinqFeatureLab.Data;
using LinqFeatureLab.Reports;

namespace LinqFeatureLab.Demos;

public static class LinqStudentChallenge
{
    public static void Run()
    {
        DemoPrinter.Header("Student Challenge");
        Console.WriteLine("Write LINQ queries to answer these questions before viewing ShowSolutions:");
        Console.WriteLine("1. Which customer generated the highest revenue?");
        Console.WriteLine("2. Which product category has the highest average product price?");
        Console.WriteLine("3. Which products are available but have never been ordered?");
        Console.WriteLine("4. Which customers placed more than two orders?");
        Console.WriteLine("5. Which order has the highest total value?");
        Console.WriteLine("6. Which products have low stock but high revenue?");
        Console.WriteLine("7. Which customers have ordered products from more than one category?");
    }

    public static void ShowSolutions()
    {
        var products = SampleData.CreateProducts();
        var customers = SampleData.CreateCustomers();
        var orders = SampleData.CreateOrders();

        DemoPrinter.Header("Student Challenge Solutions");

        var highestCustomer = LinqQueries.TotalRevenueByCustomer(customers, orders).First();
        Console.WriteLine($"1. Highest revenue customer: {highestCustomer.CustomerName} ({highestCustomer.Revenue:C})");

        var highestAverageCategory = products
            .GroupBy(product => product.Category)
            .Select(group => new { Category = group.Key, AveragePrice = group.Average(product => product.Price) })
            .OrderByDescending(item => item.AveragePrice)
            .First();
        Console.WriteLine($"2. Highest average price category: {highestAverageCategory.Category} ({highestAverageCategory.AveragePrice:C})");

        var availableNeverOrdered = LinqQueries.ProductsNeverOrdered(products, orders).Where(product => product.IsAvailable);
        Console.WriteLine("3. Available products never ordered: " + string.Join(", ", availableNeverOrdered.Select(product => product.Name)));

        var customersWithMoreThanTwoOrders = customers
            .Where(customer => orders.Count(order => order.CustomerId == customer.Id) > 2);
        Console.WriteLine("4. Customers with more than two orders: " + string.Join(", ", customersWithMoreThanTwoOrders.Select(customer => customer.Name)));

        var highestOrder = orders.OrderByDescending(LinqQueries.CalculateOrderTotal).First();
        Console.WriteLine($"5. Highest value order: {highestOrder.Id} ({LinqQueries.CalculateOrderTotal(highestOrder):C})");

        var lowStockHighRevenue = LinqQueries.TopProductsByRevenue(products, orders, products.Count)
            .Join(products, revenue => revenue.ProductId, product => product.Id, (revenue, product) => new { product.Name, product.StockQuantity, revenue.Revenue })
            .Where(item => item.StockQuantity <= 10 && item.Revenue >= 250);
        Console.WriteLine("6. Low stock but high revenue: " + string.Join(", ", lowStockHighRevenue.Select(item => item.Name)));

        var multiCategoryCustomers = customers
            .Where(customer => orders
                .Where(order => order.CustomerId == customer.Id)
                .SelectMany(order => order.Lines)
                .Join(products, line => line.ProductId, product => product.Id, (line, product) => product.Category)
                .Distinct()
                .Count() > 1);
        Console.WriteLine("7. Customers with orders from more than one category: " + string.Join(", ", multiCategoryCustomers.Select(customer => customer.Name)));
    }
}

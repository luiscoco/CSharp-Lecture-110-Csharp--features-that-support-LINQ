using LinqFeatureLab.Models;

namespace LinqFeatureLab.Reports;

public sealed record ProductRevenue(int ProductId, string ProductName, decimal Revenue);
public sealed record CustomerRevenue(int CustomerId, string CustomerName, decimal Revenue);
public sealed record CategoryRevenue(string Category, decimal Revenue);
public sealed record MonthlySales(int Year, int Month, decimal Revenue);

public static class LinqQueries
{
    public static IEnumerable<Product> FilterProductsByMinimumPrice(IEnumerable<Product> products, decimal minimumPrice) =>
        products.Where(product => product.Price >= minimumPrice);

    public static IEnumerable<Product> SortProductsByPrice(IEnumerable<Product> products) =>
        products.OrderBy(product => product.Price);

    public static IEnumerable<IGrouping<string, Product>> GroupProductsByCategory(IEnumerable<Product> products) =>
        products.GroupBy(product => product.Category);

    public static decimal CalculateOrderTotal(Order order) =>
        order.Lines.Sum(line => line.LineTotal);

    public static decimal CalculateTotalRevenue(IEnumerable<Order> orders) =>
        orders.SelectMany(order => order.Lines).Sum(line => line.LineTotal);

    public static IEnumerable<ProductRevenue> TopProductsByRevenue(
        IEnumerable<Product> products,
        IEnumerable<Order> orders,
        int count)
    {
        return orders
            .SelectMany(order => order.Lines)
            .GroupBy(line => line.ProductId)
            .Join(
                products,
                group => group.Key,
                product => product.Id,
                (group, product) => new ProductRevenue(
                    product.Id,
                    product.Name,
                    group.Sum(line => line.LineTotal)))
            .OrderByDescending(product => product.Revenue)
            .Take(count);
    }

    public static IEnumerable<CustomerRevenue> TotalRevenueByCustomer(
        IEnumerable<Customer> customers,
        IEnumerable<Order> orders)
    {
        return customers
            .GroupJoin(
                orders,
                customer => customer.Id,
                order => order.CustomerId,
                (customer, customerOrders) => new CustomerRevenue(
                    customer.Id,
                    customer.Name,
                    customerOrders.Sum(CalculateOrderTotal)))
            .OrderByDescending(customer => customer.Revenue);
    }

    public static IEnumerable<CategoryRevenue> TotalRevenueByCategory(
        IEnumerable<Product> products,
        IEnumerable<Order> orders)
    {
        return orders
            .SelectMany(order => order.Lines)
            .Join(products, line => line.ProductId, product => product.Id, (line, product) => new
            {
                product.Category,
                line.LineTotal
            })
            .GroupBy(item => item.Category)
            .Select(group => new CategoryRevenue(group.Key, group.Sum(item => item.LineTotal)))
            .OrderByDescending(category => category.Revenue);
    }

    public static IEnumerable<Customer> CustomersWithNoOrders(
        IEnumerable<Customer> customers,
        IEnumerable<Order> orders)
    {
        return customers.Where(customer => !orders.Any(order => order.CustomerId == customer.Id));
    }

    public static IEnumerable<Order> OrdersAboveAverageValue(IEnumerable<Order> orders)
    {
        var materializedOrders = orders.ToList();
        var averageOrderValue = materializedOrders.Average(CalculateOrderTotal);
        return materializedOrders.Where(order => CalculateOrderTotal(order) > averageOrderValue);
    }

    public static IEnumerable<Product> ProductsNeverOrdered(
        IEnumerable<Product> products,
        IEnumerable<Order> orders)
    {
        var orderedProductIds = orders
            .SelectMany(order => order.Lines)
            .Select(line => line.ProductId)
            .ToHashSet();

        return products.Where(product => !orderedProductIds.Contains(product.Id));
    }

    public static IEnumerable<MonthlySales> MonthlySalesSummary(IEnumerable<Order> orders)
    {
        return orders
            .GroupBy(order => new { order.OrderedAt.Year, order.OrderedAt.Month })
            .Select(group => new MonthlySales(
                group.Key.Year,
                group.Key.Month,
                group.Sum(CalculateOrderTotal)))
            .OrderBy(summary => summary.Year)
            .ThenBy(summary => summary.Month);
    }

    public static IEnumerable<Product> ComposeProductQuery(
        IEnumerable<Product> products,
        bool onlyAvailable,
        string? categoryFilter,
        decimal? minimumPrice,
        string? searchText,
        bool orderByPrice)
    {
        IEnumerable<Product> query = products;

        if (onlyAvailable)
        {
            query = query.Where(product => product.IsAvailable);
        }

        if (!string.IsNullOrWhiteSpace(categoryFilter))
        {
            query = query.Where(product => product.Category.Equals(categoryFilter, StringComparison.OrdinalIgnoreCase));
        }

        if (minimumPrice is not null)
        {
            query = query.Where(product => product.Price >= minimumPrice.Value);
        }

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            query = query.Where(product => product.Name.Contains(searchText, StringComparison.OrdinalIgnoreCase));
        }

        if (orderByPrice)
        {
            query = query.OrderBy(product => product.Price);
        }

        return query;
    }
}

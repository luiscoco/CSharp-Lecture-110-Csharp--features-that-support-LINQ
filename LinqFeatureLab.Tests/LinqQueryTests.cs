using LinqFeatureLab.Data;
using LinqFeatureLab.Demos;
using LinqFeatureLab.Extensions;
using LinqFeatureLab.Models;
using LinqFeatureLab.Reports;

namespace LinqFeatureLab.Tests;

[TestClass]
public sealed class LinqQueryTests
{
    [TestMethod]
    public void FilterProductsByMinimumPrice_ReturnsOnlyMatchingProducts()
    {
        var products = SampleData.CreateProducts();

        var result = LinqQueries.FilterProductsByMinimumPrice(products, 200m).ToList();

        Assert.IsTrue(result.All(product => product.Price >= 200m));
    }

    [TestMethod]
    public void SortProductsByPrice_ReturnsAscendingPrices()
    {
        var products = SampleData.CreateProducts();

        var prices = LinqQueries.SortProductsByPrice(products).Select(product => product.Price).ToList();

        CollectionAssert.AreEqual(prices.OrderBy(price => price).ToList(), prices);
    }

    [TestMethod]
    public void GroupProductsByCategory_CreatesExpectedGroups()
    {
        var products = SampleData.CreateProducts();

        var groups = LinqQueries.GroupProductsByCategory(products).ToDictionary(group => group.Key, group => group.Count());

        Assert.IsTrue(groups.ContainsKey("Software"));
        Assert.IsGreaterThanOrEqualTo(groups["Software"], 3);
    }

    [TestMethod]
    public void CalculateOrderTotal_SumsOrderLines()
    {
        var order = new Order
        {
            Id = 1,
            CustomerId = 1,
            OrderedAt = DateTime.Today,
            Lines =
            [
                new() { ProductId = 1, Quantity = 2, UnitPrice = 10m },
                new() { ProductId = 2, Quantity = 3, UnitPrice = 5m }
            ]
        };

        var total = LinqQueries.CalculateOrderTotal(order);

        Assert.AreEqual(35m, total);
    }

    [TestMethod]
    public void TopProductsByRevenue_ReturnsHighestRevenueFirst()
    {
        var products = SampleData.CreateProducts();
        var orders = SampleData.CreateOrders();

        var result = LinqQueries.TopProductsByRevenue(products, orders, 3).ToList();

        Assert.HasCount(3, result);
        Assert.IsGreaterThanOrEqualTo(result[1].Revenue, result[0].Revenue);
    }

    [TestMethod]
    public void CustomersWithNoOrders_ReturnsCustomersWithoutAnyOrders()
    {
        var customers = SampleData.CreateCustomers();
        var orders = SampleData.CreateOrders();

        var result = LinqQueries.CustomersWithNoOrders(customers, orders).ToList();

        Assert.HasCount(1, result);
        Assert.AreEqual("Elena Rossi", result[0].Name);
    }

    [TestMethod]
    public void DeferredQuery_IncludesItemsAddedBeforeEnumeration()
    {
        var products = new List<Product>
        {
            new() { Id = 1, Name = "Small", Category = "Books", Price = 10m, StockQuantity = 1, IsAvailable = true }
        };
        var query = DeferredExecutionDemo.CreateDeferredQuery(products);

        products.Add(new Product { Id = 2, Name = "Large", Category = "Services", Price = 200m, StockQuantity = 1, IsAvailable = true });

        Assert.AreEqual("Large", query.Single().Name);
    }

    [TestMethod]
    public void ComposeProductQuery_AppliesOptionalFilters()
    {
        var products = SampleData.CreateProducts();

        var result = LinqQueries.ComposeProductQuery(products, true, "Software", 150m, "Course", true).ToList();

        Assert.IsTrue(result.All(product => product.IsAvailable));
        Assert.IsTrue(result.All(product => product.Category == "Software"));
        Assert.IsTrue(result.All(product => product.Price >= 150m));
        Assert.IsTrue(result.All(product => product.Name.Contains("Course", StringComparison.OrdinalIgnoreCase)));
    }

    [TestMethod]
    public void CustomExtensionMethods_CanBeComposed()
    {
        var products = SampleData.CreateProducts();

        var result = products.AvailableProducts().InCategory("Software").ExpensiveProducts(150m).ToList();

        Assert.IsNotEmpty(result);
        Assert.IsTrue(result.All(product => product.IsAvailable && product.Category == "Software" && product.Price >= 150m));
    }
}

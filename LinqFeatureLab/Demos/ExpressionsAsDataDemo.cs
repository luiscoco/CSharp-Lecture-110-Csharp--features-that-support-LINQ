using System.Linq.Expressions;
using LinqFeatureLab.Data;
using LinqFeatureLab.Models;

namespace LinqFeatureLab.Demos;

public static class ExpressionsAsDataDemo
{
    public static void Run()
    {
        var products = SampleData.CreateProducts();

        DemoPrinter.Header("Expressions as Data");

        Func<Product, bool> expensiveFunc = product => product.Price > 100;
        Expression<Func<Product, bool>> expensiveExpression = product => product.Price > 100;
        Expression<Func<Product, bool>> softwareExpression = product => product.Category == "Software";
        Expression<Func<Product, bool>> availableExpression = product => product.IsAvailable;

        Console.WriteLine("Func<Product, bool> is executable code:");
        foreach (var product in products.Where(expensiveFunc).Take(3)) Console.WriteLine(product.Name);

        Console.WriteLine("Expression<Func<Product, bool>> stores the structure of code as data:");
        Console.WriteLine(expensiveExpression.Body);
        Console.WriteLine(softwareExpression.Body);
        Console.WriteLine(availableExpression.Body);
        Console.WriteLine("LINQ providers such as EF Core can inspect expression trees and translate them, for example into SQL.");
    }
}

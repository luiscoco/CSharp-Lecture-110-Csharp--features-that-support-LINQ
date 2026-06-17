# Lecture 109 LINQ Practice

## Summary

LINQ lets C# code query objects, collections, XML, databases, and other data sources with a consistent style. This lab focuses on the C# language features that make LINQ readable and flexible.

## Seven C# Features That Support LINQ

1. Query expressions: SQL-like syntax using `from`, `where`, `orderby`, `select`, `join`, and `group`.
2. Implicit typing with `var`: lets the compiler infer complex query result types.
3. Object and collection initializers: make sample data concise.
4. Anonymous types: create temporary projection shapes with `new { ... }`.
5. Extension methods: let LINQ methods appear on `IEnumerable<T>`.
6. Lambda expressions: pass behavior into methods like `Where`, `Select`, and `OrderBy`.
7. Expressions as data: `Expression<Func<T, bool>>` stores code structure so providers can translate it.

## Practice Exercises

- Write a query expression that lists available products ordered by price.
- Rewrite the same query with method syntax.
- Project products into anonymous objects with name, category, and price.
- Group products by category and calculate the average price.
- Join orders to customers and print order totals.
- Use `var` for a grouped query and explain the inferred type.
- Write a custom extension method for discounted products.
- Demonstrate deferred execution by adding an item after defining a query.
- Build a query step by step with optional filters.
- Print the body of an `Expression<Func<Product, bool>>`.

## Mini Challenges

- Which customer generated the highest revenue?
- Which category has the highest average product price?
- Which available products have never been ordered?
- Which customers placed more than two orders?
- Which order has the highest total value?
- Which low-stock products have high revenue?
- Which customers ordered products from more than one category?

## Reflection Questions

- When is query syntax easier to read than method syntax?
- When does method syntax make the query clearer?
- Why can calling `ToList()` too early be a problem?
- Why are anonymous types useful for reports?
- Why should anonymous types not be public API return types?
- How do lambdas let us pass behavior into LINQ?
- Why do LINQ providers need expression trees?

## Common Mistakes to Avoid

- Calling `ToList()` before all filters are applied.
- Writing one long LINQ query that is hard to read.
- Using `var` when the explicit type would clarify important intent.
- Enumerating the same expensive query many times.
- Using anonymous types where a named DTO would make the code clearer.
- Replacing a simple readable loop with complicated LINQ.
- Forgetting that deferred queries run when they are enumerated, not when they are defined.

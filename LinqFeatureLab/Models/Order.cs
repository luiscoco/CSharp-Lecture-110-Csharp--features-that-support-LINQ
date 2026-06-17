namespace LinqFeatureLab.Models;

public sealed class Order
{
    public int Id { get; init; }
    public int CustomerId { get; init; }
    public DateTime OrderedAt { get; init; }
    public List<OrderLine> Lines { get; init; } = [];
}

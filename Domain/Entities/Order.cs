namespace APITest.Domain.Entities;

/// <summary>
/// Order entity.
/// </summary>
public class Order
{
    /// <summary>
    /// Internal order identifier.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Business order code.
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Items associated with the order.
    /// </summary>
    public List<OrderItem> Items { get; set; } = [];

    /// <summary>
    /// Total quantity across all order items.
    /// </summary>
    public int TotalItems => Items.Sum(x => x.Quantity);

    /// <summary>
    /// Total monetary value across all order items.
    /// </summary>
    public decimal TotalValue => Items.Sum(x => x.UnitPrice * x.Quantity);
}

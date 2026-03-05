namespace APITest.Domain.Entities;

/// <summary>
/// Order item entity.
/// </summary>
public class OrderItem
{
    /// <summary>
    /// Internal item identifier.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Foreign key to the order.
    /// </summary>
    public int OrderId { get; set; }

    /// <summary>
    /// Item description.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Item unit price.
    /// </summary>
    public decimal UnitPrice { get; set; }

    /// <summary>
    /// Item quantity.
    /// </summary>
    public int Quantity { get; set; }
}

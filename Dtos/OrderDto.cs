namespace APITest.Dtos;

/// <summary>
/// Output DTO for an order.
/// </summary>
public class OrderDto
{
    /// <summary>
    /// Order code.
    /// </summary>
    public string Pedido { get; set; } = string.Empty;

    /// <summary>
    /// Order items.
    /// </summary>
    public List<OrderItemDto> Itens { get; set; } = [];

    /// <summary>
    /// Total quantity of order items.
    /// </summary>
    public int QuantidadeTotalItens { get; set; }

    /// <summary>
    /// Total order value.
    /// </summary>
    public decimal ValorTotal { get; set; }
}

/// <summary>
/// Output DTO for an order item.
/// </summary>
public class OrderItemDto
{
    /// <summary>
    /// Item description.
    /// </summary>
    public string Descricao { get; set; } = string.Empty;

    /// <summary>
    /// Item unit price.
    /// </summary>
    public decimal PrecoUnitario { get; set; }

    /// <summary>
    /// Item quantity.
    /// </summary>
    public int Qtd { get; set; }

    /// <summary>
    /// Item total value (unit price x quantity).
    /// </summary>
    public decimal ValorTotalItem { get; set; }
}

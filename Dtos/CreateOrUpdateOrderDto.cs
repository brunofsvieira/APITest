using System.ComponentModel.DataAnnotations;

namespace APITest.Dtos;

/// <summary>
/// Input DTO used to create or update an order.
/// </summary>
public class CreateOrUpdateOrderDto
{
    /// <summary>
    /// Order code.
    /// </summary>
    [Required]
    [MinLength(1)]
    public string Pedido { get; set; } = string.Empty;

    /// <summary>
    /// Order items list.
    /// </summary>
    [Required]
    [MinLength(1)]
    public List<CreateOrUpdateOrderItemDto> Itens { get; set; } = [];
}

/// <summary>
/// Input DTO used to create or update an order item.
/// </summary>
public class CreateOrUpdateOrderItemDto
{
    /// <summary>
    /// Item description.
    /// </summary>
    [Required]
    [MinLength(1)]
    public string Descricao { get; set; } = string.Empty;

    /// <summary>
    /// Item unit price.
    /// </summary>
    [Range(0.01, double.MaxValue)]
    public decimal PrecoUnitario { get; set; }

    /// <summary>
    /// Item quantity.
    /// </summary>
    [Range(1, int.MaxValue)]
    public int Qtd { get; set; }
}

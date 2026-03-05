using APITest.Dtos;
using APITest.Domain.Entities;

namespace APITest.Mappers;

/// <summary>
/// Mapping extensions between order DTOs and entities.
/// </summary>
public static class OrderMapper
{
    /// <summary>
    /// Converts create/update DTO into order entity.
    /// </summary>
    public static Order ToEntity(this CreateOrUpdateOrderDto request)
    {
        return new Order
        {
            Code = request.Pedido.Trim(),
            Items = request.Itens.Select(x => new OrderItem
            {
                Description = x.Descricao.Trim(),
                UnitPrice = x.PrecoUnitario,
                Quantity = x.Qtd
            }).ToList()
        };
    }

    /// <summary>
    /// Updates an order entity from a create/update DTO.
    /// </summary>
    public static void UpdateFrom(this Order order, CreateOrUpdateOrderDto request)
    {
        order.Code = request.Pedido.Trim();
        order.Items.Clear();
        foreach (var item in request.Itens)
        {
            order.Items.Add(new OrderItem
            {
                Description = item.Descricao.Trim(),
                UnitPrice = item.PrecoUnitario,
                Quantity = item.Qtd
            });
        }
    }

    /// <summary>
    /// Converts order entity into output DTO.
    /// </summary>
    public static OrderDto ToResponse(this Order order)
    {
        return new OrderDto
        {
            Pedido = order.Code,
            QuantidadeTotalItens = order.TotalItems,
            ValorTotal = order.TotalValue,
            Itens = order.Items.Select(x => new OrderItemDto
            {
                Descricao = x.Description,
                PrecoUnitario = x.UnitPrice,
                Qtd = x.Quantity,
                ValorTotalItem = x.UnitPrice * x.Quantity
            }).ToList()
        };
    }
}

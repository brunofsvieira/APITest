using APITest.Dtos;
using APITest.Domain.Constants;
using APITest.Mappers;
using APITest.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace APITest.Controllers;

/// <summary>
/// Controller responsible for order CRUD operations.
/// </summary>
[ApiController]
[Route("api/pedido")]
public class OrderRequestController(IOrderRepository orderRepository) : ControllerBase
{
    /// <summary>
    /// Returns all stored orders.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<OrderDto>>> GetAll(CancellationToken cancellationToken)
    {
        var orders = await orderRepository.GetAllAsync(cancellationToken);
        return Ok(orders.Select(x => x.ToResponse()).ToList());
    }

    /// <summary>
    /// Returns one order by code.
    /// </summary>
    [HttpGet("{pedido}")]
    public async Task<ActionResult<OrderDto>> GetByCode(string pedido, CancellationToken cancellationToken)
    {
        var order = await orderRepository.GetByCodeAsync(pedido.Trim(), asNoTracking: true, cancellationToken);

        if (order is null)
        {
            return NotFound();
        }

        return Ok(order.ToResponse());
    }

    /// <summary>
    /// Creates a new order.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<OrderDto>> Create([FromBody] CreateOrUpdateOrderDto request, CancellationToken cancellationToken)
    {
        var code = request.Pedido.Trim();
        var alreadyExists = await orderRepository.ExistsByCodeAsync(code, cancellationToken);
        if (alreadyExists)
        {
            return Conflict(new { message = ApiMessages.OrderAlreadyRegistered });
        }

        var order = request.ToEntity();
        await orderRepository.AddAsync(order, cancellationToken);
        await orderRepository.SaveChangesAsync(cancellationToken);

        var response = order.ToResponse();
        return CreatedAtAction(nameof(GetByCode), new { pedido = response.Pedido }, response);
    }

    /// <summary>
    /// Updates an existing order.
    /// </summary>
    [HttpPut("{pedido}")]
    public async Task<ActionResult<OrderDto>> Update(string pedido, [FromBody] CreateOrUpdateOrderDto request, CancellationToken cancellationToken)
    {
        var currentCode = pedido.Trim();
        var targetCode = request.Pedido.Trim();

        var existingOrder = await orderRepository.GetByCodeAsync(currentCode, asNoTracking: false, cancellationToken);

        if (existingOrder is null)
        {
            return NotFound();
        }

        if (!currentCode.Equals(targetCode, StringComparison.Ordinal) &&
            await orderRepository.ExistsByCodeAsync(targetCode, cancellationToken))
        {
            return Conflict(new { message = ApiMessages.OrderAlreadyRegistered });
        }

        existingOrder.UpdateFrom(request);

        await orderRepository.SaveChangesAsync(cancellationToken);
        return Ok(existingOrder.ToResponse());
    }

    /// <summary>
    /// Deletes an existing order.
    /// </summary>
    [HttpDelete("{pedido}")]
    public async Task<IActionResult> Delete(string pedido, CancellationToken cancellationToken)
    {
        var normalizedCode = pedido.Trim();

        var existingOrder = await orderRepository.GetByCodeAsync(normalizedCode, asNoTracking: false, cancellationToken);

        if (existingOrder is null)
        {
            return NotFound();
        }

        orderRepository.Delete(existingOrder);
        await orderRepository.SaveChangesAsync(cancellationToken);

        return NoContent();
    }
}

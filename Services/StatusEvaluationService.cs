using APITest.Dtos;
using APITest.Domain.Constants;
using APITest.Repositories;

namespace APITest.Services;

/// <summary>
/// Service that applies status evaluation business rules.
/// </summary>
public class StatusEvaluationService(IOrderRepository orderRepository) : IStatusEvaluationService
{
    /// <summary>
    /// Evaluates incoming status against order data.
    /// </summary>
    public async Task<StatusResultDto> EvaluateAsync(StatusDto request, CancellationToken cancellationToken)
    {
        var normalizedStatus = request.Status.Trim().ToUpperInvariant();
        var normalizedCode = request.Pedido.Trim();

        var order = await orderRepository.GetByCodeAsync(normalizedCode, asNoTracking: true, cancellationToken);

        if (order is null)
        {
            return new StatusResultDto
            {
                Pedido = normalizedCode,
                Status = [OrderStatusCodes.CodigoPedidoInvalido]
            };
        }

        if (normalizedStatus == OrderStatusCodes.Reprovado)
        {
            return new StatusResultDto
            {
                Pedido = order.Code,
                Status = [OrderStatusCodes.Reprovado]
            };
        }

        var statuses = new List<string>();

        if (normalizedStatus == OrderStatusCodes.Aprovado)
        {
            if (request.ValorAprovado < order.TotalValue)
            {
                statuses.Add(OrderStatusCodes.AprovadoValorMenor);
            }
            else if (request.ValorAprovado > order.TotalValue)
            {
                statuses.Add(OrderStatusCodes.AprovadoValorMaior);
            }

            if (request.ItensAprovados < order.TotalItems)
            {
                statuses.Add(OrderStatusCodes.AprovadoQtdMenor);
            }
            else if (request.ItensAprovados > order.TotalItems)
            {
                statuses.Add(OrderStatusCodes.AprovadoQtdMaior);
            }

            if (statuses.Count == 0)
            {
                statuses.Add(OrderStatusCodes.Aprovado);
            }
        }

        if (statuses.Count == 0)
        {
            statuses.Add(OrderStatusCodes.StatusInvalido);
        }

        return new StatusResultDto
        {
            Pedido = order.Code,
            Status = statuses
        };
    }
}

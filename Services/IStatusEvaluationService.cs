using APITest.Dtos;

namespace APITest.Services;

/// <summary>
/// Contract for order status evaluation.
/// </summary>
public interface IStatusEvaluationService
{
    /// <summary>
    /// Evaluates an incoming status using business rules.
    /// </summary>
    Task<StatusResultDto> EvaluateAsync(StatusDto request, CancellationToken cancellationToken);
}

using APITest.Domain.Entities;

namespace APITest.Repositories;

/// <summary>
/// Data access contract for orders.
/// </summary>
public interface IOrderRepository
{
    /// <summary>
    /// Gets all orders including items.
    /// </summary>
    Task<IReadOnlyCollection<Order>> GetAllAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Gets an order by code.
    /// </summary>
    /// <param name="code">Order code.</param>
    /// <param name="asNoTracking">Defines whether query tracking is disabled.</param>
    Task<Order?> GetByCodeAsync(string code, bool asNoTracking, CancellationToken cancellationToken);

    /// <summary>
    /// Checks if an order exists for the given code.
    /// </summary>
    Task<bool> ExistsByCodeAsync(string code, CancellationToken cancellationToken);

    /// <summary>
    /// Adds a new order.
    /// </summary>
    Task AddAsync(Order order, CancellationToken cancellationToken);

    /// <summary>
    /// Removes an existing order.
    /// </summary>
    void Delete(Order order);

    /// <summary>
    /// Persists pending changes.
    /// </summary>
    Task SaveChangesAsync(CancellationToken cancellationToken);
}

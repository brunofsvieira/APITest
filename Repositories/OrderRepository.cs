using APITest.Data;
using APITest.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace APITest.Repositories;

/// <summary>
/// EF Core implementation of the order repository.
/// </summary>
public class OrderRepository(AppDbContext dbContext) : IOrderRepository
{
    /// <summary>
    /// Gets all orders including items.
    /// </summary>
    public async Task<IReadOnlyCollection<Order>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await dbContext.Orders
            .AsNoTracking()
            .Include(x => x.Items)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Gets an order by code, with optional tracking.
    /// </summary>
    public async Task<Order?> GetByCodeAsync(string code, bool asNoTracking, CancellationToken cancellationToken)
    {
        IQueryable<Order> query = dbContext.Orders
            .Include(x => x.Items)
            .Where(x => x.Code == code);

        if (asNoTracking)
        {
            query = query.AsNoTracking();
        }

        return await query.FirstOrDefaultAsync(cancellationToken);
    }

    /// <summary>
    /// Checks if an order already exists for the given code.
    /// </summary>
    public Task<bool> ExistsByCodeAsync(string code, CancellationToken cancellationToken)
    {
        return dbContext.Orders.AnyAsync(x => x.Code == code, cancellationToken);
    }

    /// <summary>
    /// Adds an order to the context.
    /// </summary>
    public async Task AddAsync(Order order, CancellationToken cancellationToken)
    {
        await dbContext.Orders.AddAsync(order, cancellationToken);
    }

    /// <summary>
    /// Removes an order from the context.
    /// </summary>
    public void Delete(Order order)
    {
        dbContext.Orders.Remove(order);
    }

    /// <summary>
    /// Persists context changes.
    /// </summary>
    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}

using APITest.Data;
using APITest.Domain.Entities;
using APITest.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace APITest.Tests;

/// <summary>
/// Unit tests for the order repository layer.
/// </summary>
public class OrderRepositoryTests
{
    /// <summary>
    /// Ensures add and get by code return an order with items.
    /// </summary>
    [Fact]
    public async Task Add_And_GetByCode_Should_Return_Order_With_Items()
    {
        var dbContext = CreateContext();
        var repository = new OrderRepository(dbContext);

        var order = new Order
        {
            Code = "R-001",
            Items =
            [
                new() { Description = "Item A", UnitPrice = 2, Quantity = 3 }
            ]
        };

        await repository.AddAsync(order, CancellationToken.None);
        await repository.SaveChangesAsync(CancellationToken.None);

        var found = await repository.GetByCodeAsync("R-001", asNoTracking: true, CancellationToken.None);

        Assert.NotNull(found);
        Assert.Equal("R-001", found.Code);
        Assert.Single(found.Items);
    }

    /// <summary>
    /// Ensures ExistsByCode returns true when order exists.
    /// </summary>
    [Fact]
    public async Task ExistsByCode_Should_Return_True_When_Order_Exists()
    {
        var dbContext = CreateContext();
        var repository = new OrderRepository(dbContext);

        await repository.AddAsync(new Order
        {
            Code = "R-002",
            Items = [new() { Description = "Item", UnitPrice = 1, Quantity = 1 }]
        }, CancellationToken.None);
        await repository.SaveChangesAsync(CancellationToken.None);

        var exists = await repository.ExistsByCodeAsync("R-002", CancellationToken.None);

        Assert.True(exists);
    }

    /// <summary>
    /// Ensures delete removes the order from repository.
    /// </summary>
    [Fact]
    public async Task Delete_Should_Remove_Order()
    {
        var dbContext = CreateContext();
        var repository = new OrderRepository(dbContext);

        var order = new Order
        {
            Code = "R-003",
            Items = [new() { Description = "Item", UnitPrice = 1, Quantity = 1 }]
        };

        await repository.AddAsync(order, CancellationToken.None);
        await repository.SaveChangesAsync(CancellationToken.None);

        var tracked = await repository.GetByCodeAsync("R-003", asNoTracking: false, CancellationToken.None);
        Assert.NotNull(tracked);

        repository.Delete(tracked);
        await repository.SaveChangesAsync(CancellationToken.None);

        var afterDelete = await repository.GetByCodeAsync("R-003", asNoTracking: true, CancellationToken.None);
        Assert.Null(afterDelete);
    }

    /// <summary>
    /// Creates context with isolated in-memory database.
    /// </summary>
    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }
}

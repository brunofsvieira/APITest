using APITest.Data;
using APITest.Dtos;
using APITest.Domain.Constants;
using APITest.Domain.Entities;
using APITest.Repositories;
using APITest.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace APITest.Tests;

/// <summary>
/// Unit tests for status evaluation business logic.
/// </summary>
public class StatusEvaluationServiceTests
{
    /// <summary>
    /// Ensures invalid order code is returned when order does not exist.
    /// </summary>
    [Fact]
    public async Task Should_Return_CodigoPedidoInvalido_When_Order_Does_Not_Exist()
    {
        var dbContext = CreateContext();
        var repository = new OrderRepository(dbContext);
        var service = new StatusEvaluationService(repository);

        var response = await service.EvaluateAsync(new StatusDto
        {
            Status = "APROVADO",
            ItensAprovados = 3,
            ValorAprovado = 20,
            Pedido = "inexistente"
        }, CancellationToken.None);

        Assert.Equal("inexistente", response.Pedido);
        Assert.Equal(["CODIGO_PEDIDO_INVALIDO"], response.Status);
    }

    /// <summary>
    /// Ensures REPROVADO is returned when incoming status is rejected.
    /// </summary>
    [Fact]
    public async Task Should_Return_Reprovado_When_Status_Is_Reprovado()
    {
        var dbContext = await CreateContextWithDefaultOrderAsync();
        var repository = new OrderRepository(dbContext);
        var service = new StatusEvaluationService(repository);

        var response = await service.EvaluateAsync(new StatusDto
        {
            Status = "REPROVADO",
            ItensAprovados = 0,
            ValorAprovado = 0,
            Pedido = "123456"
        }, CancellationToken.None);

        Assert.Equal(["REPROVADO"], response.Status);
    }

    /// <summary>
    /// Ensures APROVADO is returned when approved quantity and value match.
    /// </summary>
    [Fact]
    public async Task Should_Return_Aprovado_When_Values_Match_Order()
    {
        var dbContext = await CreateContextWithDefaultOrderAsync();
        var repository = new OrderRepository(dbContext);
        var service = new StatusEvaluationService(repository);

        var response = await service.EvaluateAsync(new StatusDto
        {
            Status = "APROVADO",
            ItensAprovados = 3,
            ValorAprovado = 20,
            Pedido = "123456"
        }, CancellationToken.None);

        Assert.Equal(["APROVADO"], response.Status);
    }

    /// <summary>
    /// Ensures APROVADO_VALOR_A_MENOR is returned when approved value is lower.
    /// </summary>
    [Fact]
    public async Task Should_Return_AprovadoValorMenor_When_ApprovedValue_Is_Lower()
    {
        var dbContext = await CreateContextWithDefaultOrderAsync();
        var repository = new OrderRepository(dbContext);
        var service = new StatusEvaluationService(repository);

        var response = await service.EvaluateAsync(new StatusDto
        {
            Status = "APROVADO",
            ItensAprovados = 3,
            ValorAprovado = 10,
            Pedido = "123456"
        }, CancellationToken.None);

        Assert.Equal(["APROVADO_VALOR_A_MENOR"], response.Status);
    }

    /// <summary>
    /// Ensures multiple statuses are returned when value and quantity are higher.
    /// </summary>
    [Fact]
    public async Task Should_Return_Multiple_Statuses_When_Value_And_Quantity_Are_Higher()
    {
        var dbContext = await CreateContextWithDefaultOrderAsync();
        var repository = new OrderRepository(dbContext);
        var service = new StatusEvaluationService(repository);

        var response = await service.EvaluateAsync(new StatusDto
        {
            Status = "APROVADO",
            ItensAprovados = 4,
            ValorAprovado = 21,
            Pedido = "123456"
        }, CancellationToken.None);

        Assert.Equal(["APROVADO_VALOR_A_MAIOR", "APROVADO_QTD_A_MAIOR"], response.Status);
    }

    /// <summary>
    /// Ensures APROVADO_QTD_A_MENOR is returned when approved quantity is lower.
    /// </summary>
    [Fact]
    public async Task Should_Return_AprovadoQtdMenor_When_ApprovedQuantity_Is_Lower()
    {
        var dbContext = await CreateContextWithDefaultOrderAsync();
        var repository = new OrderRepository(dbContext);
        var service = new StatusEvaluationService(repository);

        var response = await service.EvaluateAsync(new StatusDto
        {
            Status = "APROVADO",
            ItensAprovados = 2,
            ValorAprovado = 20,
            Pedido = "123456"
        }, CancellationToken.None);

        Assert.Equal(["APROVADO_QTD_A_MENOR"], response.Status);
    }

    /// <summary>
    /// Ensures STATUS_INVALIDO is returned when incoming status is unknown.
    /// </summary>
    [Fact]
    public async Task Should_Return_StatusInvalido_When_Status_Is_Unknown()
    {
        var dbContext = await CreateContextWithDefaultOrderAsync();
        var repository = new OrderRepository(dbContext);
        var service = new StatusEvaluationService(repository);

        var response = await service.EvaluateAsync(new StatusDto
        {
            Status = "PENDENTE",
            ItensAprovados = 3,
            ValorAprovado = 20,
            Pedido = "123456"
        }, CancellationToken.None);

        Assert.Equal([OrderStatusCodes.StatusInvalido], response.Status);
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

    /// <summary>
    /// Creates context with a default order used by tests.
    /// </summary>
    private static async Task<AppDbContext> CreateContextWithDefaultOrderAsync()
    {
        var dbContext = CreateContext();
        dbContext.Orders.Add(new Order
        {
            Code = "123456",
            Items =
            [
                new() { Description = "Item A", UnitPrice = 10, Quantity = 1 },
                new() { Description = "Item B", UnitPrice = 5, Quantity = 2 }
            ]
        });

        await dbContext.SaveChangesAsync();
        return dbContext;
    }
}

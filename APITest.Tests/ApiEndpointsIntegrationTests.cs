using System.Net;
using System.Net.Http.Json;
using APITest.Dtos;
using APITest.Domain.Constants;
using APITest.Tests.Infrastructure;
using Xunit;

namespace APITest.Tests;

/// <summary>
/// HTTP integration tests for API endpoints.
/// </summary>
public class ApiEndpointsIntegrationTests
{
    /// <summary>
    /// Validates full CRUD flow on the order endpoint.
    /// </summary>
    [Fact]
    public async Task Pedido_Endpoints_Should_Support_Crud()
    {
        await using var factory = CreateFactory();
        using var client = factory.CreateClient();

        var createPayload = new CreateOrUpdateOrderDto
        {
            Pedido = "P-001",
            Itens =
            [
                new() { Descricao = "Item A", PrecoUnitario = 10, Qtd = 1 },
                new() { Descricao = "Item B", PrecoUnitario = 5, Qtd = 2 }
            ]
        };

        var createResponse = await client.PostAsJsonAsync("/api/pedido", createPayload);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var createdOrder = await createResponse.Content.ReadFromJsonAsync<OrderDto>();
        Assert.NotNull(createdOrder);
        Assert.Equal("P-001", createdOrder.Pedido);
        Assert.Equal(3, createdOrder.QuantidadeTotalItens);
        Assert.Equal(20, createdOrder.ValorTotal);

        var getResponse = await client.GetAsync("/api/pedido/P-001");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var fetchedOrder = await getResponse.Content.ReadFromJsonAsync<OrderDto>();
        Assert.NotNull(fetchedOrder);
        Assert.Equal("P-001", fetchedOrder.Pedido);

        var updatePayload = new CreateOrUpdateOrderDto
        {
            Pedido = "P-001",
            Itens =
            [
                new() { Descricao = "Item C", PrecoUnitario = 3, Qtd = 5 }
            ]
        };

        var updateResponse = await client.PutAsJsonAsync("/api/pedido/P-001", updatePayload);
        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);

        var updatedOrder = await updateResponse.Content.ReadFromJsonAsync<OrderDto>();
        Assert.NotNull(updatedOrder);
        Assert.Equal(5, updatedOrder.QuantidadeTotalItens);
        Assert.Equal(15, updatedOrder.ValorTotal);

        var deleteResponse = await client.DeleteAsync("/api/pedido/P-001");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var getAfterDeleteResponse = await client.GetAsync("/api/pedido/P-001");
        Assert.Equal(HttpStatusCode.NotFound, getAfterDeleteResponse.StatusCode);
    }

    /// <summary>
    /// Validates APROVADO result when approved values match the order.
    /// </summary>
    [Fact]
    public async Task Status_Endpoint_Should_Return_Approved_For_Matching_Values()
    {
        await using var factory = CreateFactory();
        using var client = factory.CreateClient();

        var createPayload = new CreateOrUpdateOrderDto
        {
            Pedido = "123456",
            Itens =
            [
                new() { Descricao = "Item A", PrecoUnitario = 10, Qtd = 1 },
                new() { Descricao = "Item B", PrecoUnitario = 5, Qtd = 2 }
            ]
        };
        await client.PostAsJsonAsync("/api/pedido", createPayload);

        var statusPayload = new StatusDto
        {
            Status = "APROVADO",
            ItensAprovados = 3,
            ValorAprovado = 20,
            Pedido = "123456"
        };

        var statusResponse = await client.PostAsJsonAsync("/api/status", statusPayload);
        Assert.Equal(HttpStatusCode.OK, statusResponse.StatusCode);

        var result = await statusResponse.Content.ReadFromJsonAsync<StatusResultDto>();
        Assert.NotNull(result);
        Assert.Equal("123456", result.Pedido);
        Assert.Equal(["APROVADO"], result.Status);
    }

    /// <summary>
    /// Validates invalid order code when order is not found.
    /// </summary>
    [Fact]
    public async Task Status_Endpoint_Should_Return_CodigoPedidoInvalido_For_Unknown_Order()
    {
        await using var factory = CreateFactory();
        using var client = factory.CreateClient();

        var statusPayload = new StatusDto
        {
            Status = "APROVADO",
            ItensAprovados = 1,
            ValorAprovado = 1,
            Pedido = "NAO-EXISTE"
        };

        var statusResponse = await client.PostAsJsonAsync("/api/status", statusPayload);
        Assert.Equal(HttpStatusCode.OK, statusResponse.StatusCode);

        var result = await statusResponse.Content.ReadFromJsonAsync<StatusResultDto>();
        Assert.NotNull(result);
        Assert.Equal(["CODIGO_PEDIDO_INVALIDO"], result.Status);
    }

    /// <summary>
    /// Validates conflict when trying to create a duplicate order code.
    /// </summary>
    [Fact]
    public async Task Pedido_Post_Should_Return_Conflict_When_Order_Already_Exists()
    {
        await using var factory = CreateFactory();
        using var client = factory.CreateClient();

        var payload = new CreateOrUpdateOrderDto
        {
            Pedido = "P-100",
            Itens =
            [
                new() { Descricao = "Item", PrecoUnitario = 10, Qtd = 1 }
            ]
        };

        var firstCreate = await client.PostAsJsonAsync("/api/pedido", payload);
        Assert.Equal(HttpStatusCode.Created, firstCreate.StatusCode);

        var duplicateCreate = await client.PostAsJsonAsync("/api/pedido", payload);
        Assert.Equal(HttpStatusCode.Conflict, duplicateCreate.StatusCode);

        var responseBody = await duplicateCreate.Content.ReadFromJsonAsync<Dictionary<string, string>>();
        Assert.NotNull(responseBody);
        Assert.True(responseBody.TryGetValue("message", out var message));
        Assert.Equal(ApiMessages.OrderAlreadyRegistered, message);
    }

    /// <summary>
    /// Validates conflict when updating an order code to another existing code.
    /// </summary>
    [Fact]
    public async Task Pedido_Put_Should_Return_Conflict_When_Target_Code_Already_Exists()
    {
        await using var factory = CreateFactory();
        using var client = factory.CreateClient();

        var firstOrder = new CreateOrUpdateOrderDto
        {
            Pedido = "P-201",
            Itens =
            [
                new() { Descricao = "Item A", PrecoUnitario = 10, Qtd = 1 }
            ]
        };

        var secondOrder = new CreateOrUpdateOrderDto
        {
            Pedido = "P-202",
            Itens =
            [
                new() { Descricao = "Item B", PrecoUnitario = 20, Qtd = 1 }
            ]
        };

        Assert.Equal(HttpStatusCode.Created, (await client.PostAsJsonAsync("/api/pedido", firstOrder)).StatusCode);
        Assert.Equal(HttpStatusCode.Created, (await client.PostAsJsonAsync("/api/pedido", secondOrder)).StatusCode);

        var updatePayload = new CreateOrUpdateOrderDto
        {
            Pedido = "P-202",
            Itens =
            [
                new() { Descricao = "Item A1", PrecoUnitario = 15, Qtd = 1 }
            ]
        };

        var updateResponse = await client.PutAsJsonAsync("/api/pedido/P-201", updatePayload);
        Assert.Equal(HttpStatusCode.Conflict, updateResponse.StatusCode);

        var responseBody = await updateResponse.Content.ReadFromJsonAsync<Dictionary<string, string>>();
        Assert.NotNull(responseBody);
        Assert.True(responseBody.TryGetValue("message", out var message));
        Assert.Equal(ApiMessages.OrderAlreadyRegistered, message);
    }

    /// <summary>
    /// Validates not found responses when updating or deleting a non-existing order.
    /// </summary>
    [Fact]
    public async Task Pedido_Put_And_Delete_Should_Return_NotFound_For_Unknown_Order()
    {
        await using var factory = CreateFactory();
        using var client = factory.CreateClient();

        var updatePayload = new CreateOrUpdateOrderDto
        {
            Pedido = "P-404",
            Itens =
            [
                new() { Descricao = "Item", PrecoUnitario = 10, Qtd = 1 }
            ]
        };

        var updateResponse = await client.PutAsJsonAsync("/api/pedido/P-404", updatePayload);
        Assert.Equal(HttpStatusCode.NotFound, updateResponse.StatusCode);

        var deleteResponse = await client.DeleteAsync("/api/pedido/P-404");
        Assert.Equal(HttpStatusCode.NotFound, deleteResponse.StatusCode);
    }

    /// <summary>
    /// Validates empty list result when there are no orders.
    /// </summary>
    [Fact]
    public async Task Pedido_GetAll_Should_Return_Empty_List_When_No_Orders()
    {
        await using var factory = CreateFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/pedido");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var orders = await response.Content.ReadFromJsonAsync<List<OrderDto>>();
        Assert.NotNull(orders);
        Assert.Empty(orders);
    }

    /// <summary>
    /// Validates model validation for invalid create payloads.
    /// </summary>
    [Fact]
    public async Task Pedido_Post_Should_Return_BadRequest_For_Invalid_Payloads()
    {
        await using var factory = CreateFactory();
        using var client = factory.CreateClient();

        var emptyPedidoPayload = new CreateOrUpdateOrderDto
        {
            Pedido = string.Empty,
            Itens =
            [
                new() { Descricao = "Item", PrecoUnitario = 1, Qtd = 1 }
            ]
        };

        var emptyItemsPayload = new CreateOrUpdateOrderDto
        {
            Pedido = "P-VAL-1",
            Itens = []
        };

        var invalidItemPayload = new CreateOrUpdateOrderDto
        {
            Pedido = "P-VAL-2",
            Itens =
            [
                new() { Descricao = "Item", PrecoUnitario = 0, Qtd = 0 }
            ]
        };

        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsJsonAsync("/api/pedido", emptyPedidoPayload)).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsJsonAsync("/api/pedido", emptyItemsPayload)).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsJsonAsync("/api/pedido", invalidItemPayload)).StatusCode);
    }

    /// <summary>
    /// Validates order code normalization on GET by code.
    /// </summary>
    [Fact]
    public async Task Pedido_GetByCode_Should_Trim_Route_Value()
    {
        await using var factory = CreateFactory();
        using var client = factory.CreateClient();

        var payload = new CreateOrUpdateOrderDto
        {
            Pedido = "P-TRIM-1",
            Itens =
            [
                new() { Descricao = "Item", PrecoUnitario = 10, Qtd = 1 }
            ]
        };

        Assert.Equal(HttpStatusCode.Created, (await client.PostAsJsonAsync("/api/pedido", payload)).StatusCode);

        var response = await client.GetAsync("/api/pedido/%20%20P-TRIM-1%20%20");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    /// <summary>
    /// Validates update with the same code does not trigger conflict.
    /// </summary>
    [Fact]
    public async Task Pedido_Put_Should_Update_When_Code_Remains_The_Same()
    {
        await using var factory = CreateFactory();
        using var client = factory.CreateClient();

        var createPayload = new CreateOrUpdateOrderDto
        {
            Pedido = "P-UPD-1",
            Itens =
            [
                new() { Descricao = "Item A", PrecoUnitario = 10, Qtd = 1 }
            ]
        };

        Assert.Equal(HttpStatusCode.Created, (await client.PostAsJsonAsync("/api/pedido", createPayload)).StatusCode);

        var updatePayload = new CreateOrUpdateOrderDto
        {
            Pedido = "P-UPD-1",
            Itens =
            [
                new() { Descricao = "Item B", PrecoUnitario = 2, Qtd = 5 }
            ]
        };

        var updateResponse = await client.PutAsJsonAsync("/api/pedido/P-UPD-1", updatePayload);
        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);

        var updatedOrder = await updateResponse.Content.ReadFromJsonAsync<OrderDto>();
        Assert.NotNull(updatedOrder);
        Assert.Equal("P-UPD-1", updatedOrder.Pedido);
        Assert.Equal(5, updatedOrder.QuantidadeTotalItens);
        Assert.Equal(10, updatedOrder.ValorTotal);
    }

    /// <summary>
    /// Validates case-insensitive and trim normalization for approved status.
    /// </summary>
    [Fact]
    public async Task Status_Endpoint_Should_Normalize_Status_And_Pedido()
    {
        await using var factory = CreateFactory();
        using var client = factory.CreateClient();

        var createPayload = new CreateOrUpdateOrderDto
        {
            Pedido = "P-STS-1",
            Itens =
            [
                new() { Descricao = "Item A", PrecoUnitario = 10, Qtd = 1 },
                new() { Descricao = "Item B", PrecoUnitario = 5, Qtd = 2 }
            ]
        };

        Assert.Equal(HttpStatusCode.Created, (await client.PostAsJsonAsync("/api/pedido", createPayload)).StatusCode);

        var statusPayload = new StatusDto
        {
            Status = " aprovado ",
            ItensAprovados = 3,
            ValorAprovado = 20,
            Pedido = "  P-STS-1  "
        };

        var statusResponse = await client.PostAsJsonAsync("/api/status", statusPayload);
        Assert.Equal(HttpStatusCode.OK, statusResponse.StatusCode);

        var result = await statusResponse.Content.ReadFromJsonAsync<StatusResultDto>();
        Assert.NotNull(result);
        Assert.Equal("P-STS-1", result.Pedido);
        Assert.Equal([OrderStatusCodes.Aprovado], result.Status);
    }

    /// <summary>
    /// Validates model validation for invalid status payload.
    /// </summary>
    [Fact]
    public async Task Status_Endpoint_Should_Return_BadRequest_For_Invalid_Payload()
    {
        await using var factory = CreateFactory();
        using var client = factory.CreateClient();

        var invalidPayload = new StatusDto
        {
            Status = string.Empty,
            ItensAprovados = 0,
            ValorAprovado = 0,
            Pedido = string.Empty
        };

        var response = await client.PostAsJsonAsync("/api/status", invalidPayload);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    /// <summary>
    /// Creates API factory with isolated database.
    /// </summary>
    private static ApiWebApplicationFactory CreateFactory()
    {
        return new ApiWebApplicationFactory($"db-{Guid.NewGuid():N}");
    }
}

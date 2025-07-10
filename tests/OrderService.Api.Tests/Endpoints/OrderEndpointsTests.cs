using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using OrderService.Application.Orders.Commands.CreateOrder;
using OrderService.Application.Orders.Dtos;
using OrderService.Api.Tests.Common;

namespace OrderService.Api.Tests.Endpoints;

// A interface IClassFixture diz ao xUnit para criar uma única instância da nossa fábrica
// e compartilhá-la entre todos os testes nesta classe.
public class OrderEndpointsTests(IntegrationTestWebAppFactory factory) : IClassFixture<IntegrationTestWebAppFactory>, IAsyncLifetime
{
  private readonly HttpClient _httpClient = factory.HttpClient;
  private readonly IntegrationTestWebAppFactory _factory = factory;

  public Task InitializeAsync() => _factory.ResetDatabaseAsync();

  public Task DisposeAsync() => Task.CompletedTask;

  [Fact]
  public async Task PostOrder_WhenRequestIsValid_ShouldCreateOrderAndReturnCreated()
  {
    // Arrange
    var idempotencyKey = Guid.NewGuid().ToString();
    var createOrderCommand = new CreateOrderCommand(
        Guid.NewGuid(),
        new ShippingAddressDto("123 Test St", "Testville", "Testland", "54321", "TS"),
        [new(Guid.NewGuid(), 2, 50.0m)]);

    _httpClient.DefaultRequestHeaders.Clear();
    // Adiciona o header de idempotência à requisição
    _httpClient.DefaultRequestHeaders.Add("Idempotency-Key", idempotencyKey);

    // Act
    var response = await _httpClient.PostAsJsonAsync("/api/v1/orders", createOrderCommand);

    // Assert
    // Verifica se a resposta HTTP está correta
    response.StatusCode.Should().Be(HttpStatusCode.Created);
    var createOrderResponse = await response.Content.ReadFromJsonAsync<CreateOrderResponse>();
    createOrderResponse.Should().NotBeNull();
    createOrderResponse!.OrderId.Should().NotBeEmpty();

    // Verifica se o recurso foi realmente criado, chamando o endpoint GET
    var getResponse = await _httpClient.GetAsync($"/api/v1/orders/{createOrderResponse.OrderId}");
    getResponse.StatusCode.Should().Be(HttpStatusCode.OK);
    var orderDto = await getResponse.Content.ReadFromJsonAsync<OrderDto>();
    orderDto.Should().NotBeNull();
    orderDto!.Id.Should().Be(createOrderResponse.OrderId);
    orderDto.TotalAmount.Should().Be(100.0m);
  }

  [Fact]
  public async Task PostOrder_WithSameIdempotencyKey_ShouldReturnSameResultWithoutProcessing()
  {
    // Arrange
    var idempotencyKey = Guid.NewGuid().ToString();
    var createOrderCommand = new CreateOrderCommand(
        Guid.NewGuid(),
        new ShippingAddressDto("123 Test St", "Testville", "Testland", "54321", "TS"),
        new List<OrderItemDto> { new(Guid.NewGuid(), 1, 75.0m) });

    _httpClient.DefaultRequestHeaders.Clear();
    _httpClient.DefaultRequestHeaders.Add("Idempotency-Key", idempotencyKey);

    // Act
    // Primeira chamada - deve processar e retornar 201 Created
    var firstResponse = await _httpClient.PostAsJsonAsync("/api/v1/orders", createOrderCommand);

    // Segunda chamada com a mesma chave - deve retornar a resposta do cache
    var secondResponse = await _httpClient.PostAsJsonAsync("/api/v1/orders", createOrderCommand);

    // Assert
    firstResponse.StatusCode.Should().Be(HttpStatusCode.Created);
    secondResponse.StatusCode.Should().Be(HttpStatusCode.Created); // Verifica se o status code do cache está correto

    var firstBody = await firstResponse.Content.ReadFromJsonAsync<CreateOrderResponse>();
    var secondBody = await secondResponse.Content.ReadFromJsonAsync<CreateOrderResponse>();

    // O mais importante: os IDs dos pedidos devem ser idênticos
    firstBody!.OrderId.Should().Be(secondBody!.OrderId);
  }
}
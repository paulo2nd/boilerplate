using Asp.Versioning.Builder;
using MediatR;
using OrderService.Application.Orders.Commands.CreateOrder;
using OrderService.Application.Orders.Queries.GetOrderById;
using OrderService.Application.Orders.Dtos;
using OrderService.Domain.Primitives;
using OrderService.Api.Common;

namespace OrderService.Api.Endpoints;

/// <summary>
/// Endpoints para gerenciar pedidos.
/// </summary>
public static class OrderEndpoints
{
  public static void MapOrderEndpoints(this IEndpointRouteBuilder app)
  {
    var versionSet = app.NewApiVersionSet()
        .HasApiVersion(new Asp.Versioning.ApiVersion(1))
        .ReportApiVersions()
        .Build();

    var group = app.MapGroup("/api/v{version:apiVersion}/orders")
        .WithApiVersionSet(versionSet)
        .WithTags("Orders");

    /// <summary>
    /// Obtém um pedido pelo ID.
    /// </summary>
    group.MapGet("/{id:guid}", async (Guid id, ISender sender) =>
    {
      Result<OrderDto> result = await sender.Send(new GetOrderByIdQuery(id));

      return result.IsSuccess
              ? Results.Ok(result.Value)
              : ApiResults.HandleFailure(result.Error);
    })
    .WithName("GetOrderById")
    .Produces<OrderDto>(200)
    .ProducesProblem(404)
    .ProducesProblem(400);

    /// <summary>
    /// Cria um novo pedido.
    /// </summary>
    group.MapPost("/", async (CreateOrderCommand command, ISender sender, ILogger<CreateOrderCommand> logger) =>
    {
      logger.LogInformation("Recebida requisição para criar pedido para o cliente {CustomerId} com {ItemCount} itens.",
              command.CustomerId, command.Items.Count);

      Result<Guid> result = await sender.Send(command);

      if (result.IsFailure)
      {
        return ApiResults.HandleFailure(result.Error);
      }

      var apiVersion = new Asp.Versioning.ApiVersion(1);
      var responseDto = new CreateOrderResponse(result.Value);

      return Results.CreatedAtRoute("GetOrderById", new { id = result.Value, version = apiVersion.ToString() }, responseDto);
    })
    .Produces<CreateOrderResponse>(201)
    .ProducesProblem(400)
    .ProducesProblem(404);
  }
}
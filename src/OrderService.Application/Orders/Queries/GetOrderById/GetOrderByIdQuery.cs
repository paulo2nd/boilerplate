using MediatR;
using OrderService.Application.Orders.Dtos;
using OrderService.Domain.Primitives;

namespace OrderService.Application.Orders.Queries.GetOrderById;

public record GetOrderByIdQuery(Guid Id) : IRequest<Result<OrderDto>>;
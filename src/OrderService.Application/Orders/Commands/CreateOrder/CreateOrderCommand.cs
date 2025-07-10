using MediatR;
using OrderService.Application.Orders.Dtos;
using OrderService.Domain.Primitives;

namespace OrderService.Application.Orders.Commands.CreateOrder;

public record CreateOrderResponse(Guid OrderId);
public record CreateOrderCommand(Guid CustomerId, ShippingAddressDto ShippingAddress, List<OrderItemDto> Items) : IRequest<Result<Guid>>;

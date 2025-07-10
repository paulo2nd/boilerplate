using OrderService.Application.Orders.Dtos;
using OrderService.Domain.Entities;
using OrderService.Application.Common.Mapping;
using OrderService.Domain.ValueObjects;

namespace OrderService.Application.Orders.Mapping;

/// <summary>
/// Mapeia entidades de Pedido para DTOs e vice-versa.
/// </summary>
public sealed class OrderMapper : IMapper<Order, OrderDto>
{
  /// <summary>
  /// Mapeia uma entidade Order para um OrderDto.
  /// </summary>
  public OrderDto Map(Order order)
  {
    return new OrderDto(
        order.Id,
        order.CustomerId,
        order.OrderDate,
        order.Status,
        order.TotalAmount,
        MapShippingAddress(order.ShippingAddress),
        [.. order.Items.Select(MapOrderItem)]
    );
  }

  /// <summary>
  /// Mapeia um Value Object ShippingAddress para um ShippingAddressDto.
  /// </summary>
  private static ShippingAddressDto MapShippingAddress(ShippingAddress address)
  {
    return new ShippingAddressDto(
        address.Street,
        address.City,
        address.State,
        address.ZipCode,
        address.Country
    );
  }

  private static OrderItemDto MapOrderItem(OrderItem item)
  {
    return new OrderItemDto(
        item.ProductId,
        item.Quantity,
        item.Price
    );
  }
}
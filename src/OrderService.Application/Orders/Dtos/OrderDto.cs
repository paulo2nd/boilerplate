using OrderService.Domain.Enums;

namespace OrderService.Application.Orders.Dtos;

/// <summary>
/// Representa os dados de um pedido.
/// </summary>
public record OrderDto(
    Guid Id,
    Guid CustomerId,
    DateTime OrderDate,
    OrderStatus Status,
    decimal TotalAmount,
    ShippingAddressDto ShippingAddress,
    List<OrderItemDto> Items
);

/// <summary>
/// Representa os dados de um endereço de entrega.
/// </summary>
public record ShippingAddressDto(
    string Street,
    string City,
    string State,
    string ZipCode,
    string Country
);

/// <summary>
/// Representa um item de pedido.
/// </summary>
public record OrderItemDto(
    Guid ProductId,
    int Quantity,
    decimal Price
);
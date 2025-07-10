namespace OrderService.Domain.Enums;

/// <summary>
/// Enumeração que representa os diferentes estados de um pedido.
/// </summary>
public enum OrderStatus
{
  Pending,
  Confirmed,
  Shipped,
  Delivered,
  Cancelled
}
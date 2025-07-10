using OrderService.Domain.Primitives;

namespace OrderService.Domain.Entities;

/// <summary>
/// Representa um item de pedido no sistema.
/// </summary>
public class OrderItem : Entity
{
  public Guid OrderId { get; private set; }
  public Guid ProductId { get; private set; }
  public int Quantity { get; private set; }
  public decimal Price { get; private set; }

  // Construtor para o EF Core
  private OrderItem() : base(Guid.NewGuid()) { }

  internal OrderItem(Guid id, Guid orderId, Guid productId, int quantity, decimal price) : base(id)
  {
    OrderId = orderId;
    ProductId = productId;
    Quantity = quantity;
    Price = price;
  }
}
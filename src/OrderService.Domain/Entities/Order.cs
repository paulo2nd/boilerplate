using OrderService.Domain.Enums;
using OrderService.Domain.Orders.Events;
using OrderService.Domain.Primitives;
using OrderService.Domain.ValueObjects;

namespace OrderService.Domain.Entities;

/// <summary>
/// Representa um pedido no sistema.
/// </summary>
public class Order : AggregateRoot
{
  private readonly List<OrderItem> _items = [];
  public Guid CustomerId { get; private set; }
  public DateTime OrderDate { get; private set; }
  public OrderStatus Status { get; private set; }
  public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();
  public decimal TotalAmount => _items.Sum(i => i.Price * i.Quantity);

  /// <summary>
  /// Obtém o endereço de entrega para este pedido.
  /// </summary>
  public ShippingAddress ShippingAddress { get; private set; }

  /// <summary>
  /// Construtor privado sem parâmetros exigido pelo Entity Framework Core.
  /// </summary>
  private Order() : base(Guid.NewGuid())
  {
      // Necessário para o EF Core, mas garante que as propriedades não sejam nulas.
      CustomerId = Guid.Empty;
      ShippingAddress = null!; // O EF Core irá popular esta propriedade após a criação.
  }

  private Order(Guid id, Guid customerId, ShippingAddress shippingAddress) : base(id)
  {
    CustomerId = customerId;
    ShippingAddress = shippingAddress;
    Status = OrderStatus.Pending;
    OrderDate = DateTime.UtcNow;
  }

  /// <summary>
  /// Cria uma nova instância de um Pedido.
  /// </summary>
  public static Order Create(Guid customerId, ShippingAddress shippingAddress)
  {
    var order = new Order(Guid.NewGuid(), customerId, shippingAddress);
    order.RaiseDomainEvent(new OrderCreatedEvent(order.Id));
    return order;
  }

  /// <summary>
  /// Adiciona um item ao pedido.
  /// Este método cria um novo OrderItem e o adiciona à coleção de itens do pedido.
  /// </summary>
  public void AddItem(Guid productId, int quantity, decimal price)
  {
    var item = new OrderItem(Guid.NewGuid(), Id, productId, quantity, price);
    _items.Add(item);
  }
}
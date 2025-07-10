using OrderService.Domain.Primitives;

namespace OrderService.Domain.Orders.Events;

/// <summary>
/// Evento disparado quando um novo pedido é criado.
/// </summary>
public sealed record OrderCreatedEvent(Guid OrderId) : IDomainEvent;

using MediatR;
using Microsoft.Extensions.Logging;
using OrderService.Application.Common.DomainEvents;
using OrderService.Domain.Orders.Events;

namespace OrderService.Application.Orders.Events;

/// <summary>
/// Manipulador de evento para notificar o sistema de logística quando um pedido é criado.
/// </summary>
public sealed class NotifyLogisticsHandler(ILogger<NotifyLogisticsHandler> logger) : INotificationHandler<DomainEventNotification<OrderCreatedEvent>>
{
  private readonly ILogger<NotifyLogisticsHandler> _logger = logger;

  public Task Handle(DomainEventNotification<OrderCreatedEvent> notification, CancellationToken cancellationToken)
  {
    // Em um projeto real, aqui você enviaria uma mensagem para uma fila (RabbitMQ, SQS) ou chamaria outra API.
    _logger.LogInformation("[Domain Event] Simulação: Notificando sistema de logística sobre o Pedido ID: {OrderId}", notification.DomainEvent.OrderId);
    return Task.CompletedTask;
  }
}
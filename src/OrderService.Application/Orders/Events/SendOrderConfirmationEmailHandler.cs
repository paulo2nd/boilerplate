using MediatR;
using Microsoft.Extensions.Logging;
using OrderService.Application.Common.DomainEvents;
using OrderService.Domain.Orders.Events;

namespace OrderService.Application.Orders.Events;

/// <summary>
/// SendOrderConfirmationEmailHandler é um manipulador de eventos que envia um e-mail de confirmação quando um pedido é criado.
/// </summary>
public sealed class SendOrderConfirmationEmailHandler(ILogger<SendOrderConfirmationEmailHandler> logger) : INotificationHandler<DomainEventNotification<OrderCreatedEvent>>
{
  private readonly ILogger<SendOrderConfirmationEmailHandler> _logger = logger;

  public Task Handle(DomainEventNotification<OrderCreatedEvent> notification, CancellationToken cancellationToken)
  {
    _logger.LogInformation(
        "[Domain Event] Simulação: Enviando e-mail de confirmação para o Pedido ID: {OrderId}",
        notification.DomainEvent.OrderId);

    return Task.CompletedTask;
  }
}
using MediatR;
using OrderService.Domain.Primitives;

namespace OrderService.Application.Common.DomainEvents;

/// <summary>
/// Um "wrapper" que transforma qualquer IDomainEvent em uma notificação que o MediatR entende.
/// </summary>
public sealed record DomainEventNotification<TDomainEvent>(TDomainEvent DomainEvent) : INotification
    where TDomainEvent : IDomainEvent;
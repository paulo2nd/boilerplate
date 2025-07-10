using OrderService.Domain.Entities;

namespace OrderService.Domain.Repositories;

/// <summary>
/// Interface para o repositório de pedidos.
/// Define os métodos necessários para acessar e manipular pedidos no repositório.
/// </summary>
public interface IOrderRepository
{
  Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
  void Add(Order order);
}
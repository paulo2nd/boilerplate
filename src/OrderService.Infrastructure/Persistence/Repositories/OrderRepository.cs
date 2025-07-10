using Microsoft.EntityFrameworkCore;
using OrderService.Domain.Entities;
using OrderService.Domain.Repositories;

namespace OrderService.Infrastructure.Persistence.Repositories;

/// <summary>
/// Implementação do repositório de pedidos.
/// Fornece métodos para adicionar e recuperar pedidos do banco de dados.
/// </summary>
public sealed class OrderRepository : IOrderRepository
{
  private readonly ApplicationDbContext _dbContext;

  public OrderRepository(ApplicationDbContext dbContext) => _dbContext = dbContext;

  public void Add(Order order) => _dbContext.Set<Order>().Add(order);

  public async Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
      await _dbContext.Set<Order>().Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id, cancellationToken);
}
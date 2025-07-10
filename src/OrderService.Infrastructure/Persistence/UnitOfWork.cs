using OrderService.Application.Abstractions;

namespace OrderService.Infrastructure.Persistence;

/// <summary>
/// Implementação da unidade de trabalho.
/// A unidade de trabalho é responsável por gerenciar as transações e o ciclo de vida do contexto do banco de dados.
/// Ela encapsula o ApplicationDbContext e fornece um método para salvar as alterações.
/// </summary>
public sealed class UnitOfWork : IUnitOfWork
{
  private readonly ApplicationDbContext _dbContext;
  public UnitOfWork(ApplicationDbContext dbContext) => _dbContext = dbContext;
  public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) => _dbContext.SaveChangesAsync(cancellationToken);
}
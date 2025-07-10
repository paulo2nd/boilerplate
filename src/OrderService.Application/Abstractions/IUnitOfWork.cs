namespace OrderService.Application.Abstractions;

/// <summary>
/// Interface para o padrão Unit of Work.
/// Permite agrupar várias operações de banco de dados em uma única transação.
/// </summary>
public interface IUnitOfWork
{
  Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
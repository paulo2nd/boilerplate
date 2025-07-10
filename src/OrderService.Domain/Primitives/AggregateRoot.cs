namespace OrderService.Domain.Primitives;

/// <summary>
/// Classe base para agregados raiz no domínio.
/// Um agregado raiz é uma entidade que serve como ponto de entrada para um agregado,
/// que é um conjunto de entidades e objetos de valor que são tratados como uma unidade para fins
/// de consistência de dados.
/// </summary>
public abstract class AggregateRoot(Guid id) : Entity(id)
{
  private readonly List<IDomainEvent> _domainEvents = new();

  /// <summary>
  /// Retorna e limpa os eventos de domínio acumulados.
  /// </summary>
  public IReadOnlyCollection<IDomainEvent> PullDomainEvents()
  {
    var events = _domainEvents.ToList();
    _domainEvents.Clear();
    return events;
  }

  /// <summary>
  /// Adiciona um evento de domínio à lista de eventos a serem despachados.
  /// </summary>
  protected void RaiseDomainEvent(IDomainEvent domainEvent)
  {
    _domainEvents.Add(domainEvent);
  }
}
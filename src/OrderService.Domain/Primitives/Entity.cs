namespace OrderService.Domain.Primitives;

/// <summary>
/// Classe base para entidades no domínio.
/// Uma entidade é um objeto que possui uma identidade única e é definido por suas propriedades e comportamento.
/// As entidades são comparadas por identidade, não por valor.
/// </summary>
public abstract class Entity : IEquatable<Entity>
{
  public Guid Id { get; private set; }

  protected Entity(Guid id) => Id = id;

  public static bool operator ==(Entity? first, Entity? second) =>
      first is not null && second is not null && first.Equals(second);

  public static bool operator !=(Entity? first, Entity? second) =>
      !(first == second);

  public bool Equals(Entity? other)
  {
    if (other is null) return false;
    if (other.GetType() != GetType()) return false;
    return other.Id == Id;
  }

  public override bool Equals(object? obj)
  {
    if (obj is null) return false;
    if (obj.GetType() != GetType()) return false;
    if (obj is not Entity entity) return false;
    return entity.Id == Id;
  }

  public override int GetHashCode() => Id.GetHashCode() * 42;
}
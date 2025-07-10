namespace OrderService.Domain.Primitives;

/// <summary>
/// Representa um Value Object, um objeto definido por seus atributos em vez de um ID único.
/// A igualdade é baseada na comparação dos valores atômicos.
/// </summary>
public abstract class ValueObject : IEquatable<ValueObject>
{
  /// <summary>
  /// Obtém os componentes atômicos que definem o valor deste objeto.
  /// </summary>
  /// <returns>Uma sequência de objetos que compõem o valor.</returns>
  public abstract IEnumerable<object> GetAtomicValues();

  /// <summary>
  /// Compara este Value Object com outro para verificar a igualdade.
  /// </summary>
  public bool Equals(ValueObject? other)
  {
    return other is not null && ValuesAreEqual(other);
  }

  /// <summary>
  /// Compara este Value Object com outro objeto.
  /// </summary>
  public override bool Equals(object? obj)
  {
    return obj is ValueObject other && ValuesAreEqual(other);
  }

  /// <summary>
  /// Gera um hash code baseado nos valores atômicos do objeto.
  /// </summary>
  public override int GetHashCode()
  {
    return GetAtomicValues()
        .Aggregate(
            default(int),
            (hash, obj) => HashCode.Combine(hash, obj.GetHashCode()));
  }

  private bool ValuesAreEqual(ValueObject other)
  {
    return GetAtomicValues().SequenceEqual(other.GetAtomicValues());
  }
}
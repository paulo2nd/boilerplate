using OrderService.Domain.Primitives;

namespace OrderService.Domain.ValueObjects;

/// <summary>
/// Representa um endereço de entrega como um Value Object.
/// É imutável e sua igualdade é baseada em seus valores constituintes.
/// </summary>
/// <remarks>
/// Inicializa uma nova instância da classe <see cref="ShippingAddress"/>.
/// </remarks>
/// <remarks>
/// A validação dos dados de entrada é responsabilidade da camada de aplicação.
/// </remarks>
public sealed class ShippingAddress(string street, string city, string state, string zipCode, string country) : ValueObject
{
  public string Street { get; } = street;
  public string City { get; } = city;
  public string State { get; } = state;
  public string ZipCode { get; } = zipCode;
  public string Country { get; } = country;

  public override IEnumerable<object> GetAtomicValues()
  {
    yield return Street;
    yield return City;
    yield return State;
    yield return ZipCode;
    yield return Country;
  }
}
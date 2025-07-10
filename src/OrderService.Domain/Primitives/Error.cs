namespace OrderService.Domain.Primitives;

/// <summary>
/// Representa um erro de negócio específico.
/// </summary>
/// <param name="Code">Um código único para o erro (ex: "Orders.NotFound").</param>
/// <param name="Message">Uma mensagem descritiva do erro.</param>
public sealed record Error(string Code, string Message)
{
  public static readonly Error None = new(string.Empty, string.Empty);
}
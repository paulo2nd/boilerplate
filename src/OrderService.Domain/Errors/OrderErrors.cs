using OrderService.Domain.Primitives;

namespace OrderService.Domain.Errors;

/// <summary>
/// Contém os erros padrão para o domínio de Pedidos.
/// </summary>
public static class OrderErrors
{
  public static readonly Error NotFound = new(
      "Order.NotFound", "O pedido com o ID especificado não foi encontrado.");

  public static readonly Error CustomerNotValid = new(
      "Order.CustomerNotValid", "O cliente especificado para o pedido é inválido.");

  // Exemplo de outro erro de negócio que poderíamos ter:
  public static readonly Error AlreadyShipped = new(
      "Order.AlreadyShipped", "Não é possível modificar um pedido que já foi enviado.");
}
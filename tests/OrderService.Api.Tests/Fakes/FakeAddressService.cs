using OrderService.Application.Abstractions;
using OrderService.Domain.Primitives;
using OrderService.Domain.ValueObjects;

namespace OrderService.Api.Tests.Fakes;

/// <summary>
/// Uma implementação falsa do IAddressService para ser usada em testes de integração.
/// Ela isola os testes de chamadas de rede externas reais.
/// </summary>
public class FakeAddressService : IAddressService
{
  /// <summary>
  /// Simula a busca de um endereço. Para tornar os testes previsíveis,
  /// simulamos o cenário em que o CEP não é encontrado, forçando o
  /// command handler a usar os dados de fallback fornecidos na requisição.
  /// </summary>
  public Task<Result<ShippingAddress>> GetAddressFromZipCodeAsync(string zipCode, CancellationToken cancellationToken)
  {
    var result = Result.Failure<ShippingAddress>(
        new Error("FakeAddressService.NotAvailable", "O serviço externo de endereço não está disponível no ambiente de teste."));

    return Task.FromResult(result);
  }
}
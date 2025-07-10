using OrderService.Domain.Primitives;
using OrderService.Domain.ValueObjects;

namespace OrderService.Application.Abstractions;

/// <summary>
/// Define o contrato para um serviço que busca informações de endereço.
/// </summary>
public interface IAddressService
{
    /// <summary>
    /// Busca um endereço com base em um CEP.
    /// </summary>
    /// <param name="zipCode">O CEP a ser consultado.</param>
    /// <param name="cancellationToken">O token de cancelamento.</param>
    /// <returns>Um Result contendo o ShippingAddress se encontrado; caso contrário, um erro.</returns>
    Task<Result<ShippingAddress>> GetAddressFromZipCodeAsync(string zipCode, CancellationToken cancellationToken);
}

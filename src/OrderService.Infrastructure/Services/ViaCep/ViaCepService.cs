using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using OrderService.Application.Abstractions;
using OrderService.Domain.Primitives;
using OrderService.Domain.ValueObjects;

namespace OrderService.Infrastructure.Services.ViaCep;

/// <summary>
/// Implementação do IAddressService que utiliza a API do ViaCEP.
/// </summary>
public class ViaCepService : IAddressService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ViaCepService> _logger;

    public ViaCepService(HttpClient httpClient, ILogger<ViaCepService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<Result<ShippingAddress>> GetAddressFromZipCodeAsync(string zipCode, CancellationToken cancellationToken)
    {
        var response = await _httpClient.GetFromJsonAsync<ViaCepResponse>($"{zipCode}/json/", cancellationToken);

        if (response is null || response.HasError)
        {
            _logger.LogWarning("CEP {ZipCode} não encontrado na base do ViaCEP.", zipCode);
            return Result.Failure<ShippingAddress>(new Error("Address.NotFound", "O CEP informado não foi encontrado."));
        }

        // O ViaCEP retorna rua + bairro no campo logradouro para alguns CEPs.
        // Aqui poderíamos ter uma lógica mais inteligente para tratar isso, mas vamos simplificar.
        var street = string.IsNullOrWhiteSpace(response.Neighborhood)
            ? response.Street
            : $"{response.Street}, {response.Neighborhood}";

        return new ShippingAddress(
            street,
            response.City,
            response.State,
            response.ZipCode,
            "Brasil" // O ViaCEP é apenas para o Brasil
        );
    }
}

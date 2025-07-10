using System.Text.Json.Serialization;

namespace OrderService.Infrastructure.Services.ViaCep;

public sealed record ViaCepResponse
{
    [JsonPropertyName("cep")]
    public string ZipCode { get; init; } = string.Empty;

    [JsonPropertyName("logradouro")]
    public string Street { get; init; } = string.Empty;

    [JsonPropertyName("localidade")]
    public string City { get; init; } = string.Empty;

    [JsonPropertyName("uf")]
    public string State { get; init; } = string.Empty;

    [JsonPropertyName("bairro")]
    public string Neighborhood { get; init; } = string.Empty;

    // A API do ViaCEP retorna "true" (como string) se o CEP for inválido.
    [JsonPropertyName("erro")]
    public bool HasError { get; init; }
}

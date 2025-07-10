using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Polly;
using Polly.Extensions.Http;
using OrderService.Application.Abstractions;
using OrderService.Infrastructure.Services.ViaCep;

namespace OrderService.Infrastructure.Extensions;

/// <summary>
/// Extensões para configurar clientes HTTP com políticas de resiliência usando Polly.
/// </summary>
public static class HttpClientExtensions
{
    public static IServiceCollection AddHttpClients(this IServiceCollection services, IConfiguration configuration)
    {
        // Define as políticas de resiliência do Polly uma única vez.
        var retryPolicy = HttpPolicyExtensions
            .HandleTransientHttpError() // Lida com erros de rede comuns (5xx, 408)
            .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));

        var circuitBreakerPolicy = HttpPolicyExtensions
            .HandleTransientHttpError()
            .CircuitBreakerAsync(5, TimeSpan.FromSeconds(30));

        // Adiciona o ViaCepService
        services.AddHttpClient<IAddressService, ViaCepService>(client =>
         {
             var baseUrl = configuration.GetValue<string>("ExternalServices:ViaCep:BaseUrl") ??
             throw new InvalidOperationException(
                "A URL base para o serviço ViaCEP não está configurada. " +
                "Verifique a seção 'ExternalServices:ViaCep:BaseUrl' no appsettings.json");

             client.BaseAddress = new Uri(baseUrl);
         })
         .AddPolicyHandler(retryPolicy)
         .AddPolicyHandler(circuitBreakerPolicy);

        return services;
    }
}
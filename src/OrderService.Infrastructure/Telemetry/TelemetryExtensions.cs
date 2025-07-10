using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OpenTelemetry.Exporter;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace OrderService.Infrastructure.Telemetry;

/// <summary>
/// Extensões para configurar o OpenTelemetry no serviço de pedidos.
/// Esta classe define a configuração centralizada do OpenTelemetry para Traces, Metrics e Logs,
/// aplicando um recurso (nome do serviço) a todos os sinais.
/// Ela também integra o OpenTelemetry com o sistema de logging do .NET.
/// </summary>
public static class TelemetryExtensions
{
  public static IServiceCollection AddTelemetry(this IServiceCollection services, IConfiguration configuration)
  {

    var serviceName = configuration.GetValue<string>("Otel:ServiceName") ?? "OrderService.Api";
    // 1. Define o recurso (nome do serviço) que será aplicado a todos os sinais
    var resourceBuilder = ResourceBuilder.CreateDefault()
      .AddTelemetrySdk()
      .AddEnvironmentVariableDetector()
      .AddService(
          serviceName: serviceName,
          serviceInstanceId: Environment.MachineName);

    services.Configure<OtlpExporterOptions>(options =>
    {
      var otlpEndpoint = configuration.GetValue<string>("Otel:Exporter:Otlp:Endpoint")
          ?? throw new InvalidOperationException("O endpoint do OTEL Collector não está configurado.");

      options.Endpoint = new Uri(otlpEndpoint);
      options.Protocol = OtlpExportProtocol.Grpc;
      // Configura o HttpClient que será usado pelo exportador gRPC
    });

    // 2. Configuração centralizada do OpenTelemetry para Traces e Metrics
    services.AddOpenTelemetry()
        .WithTracing(tracerProviderBuilder =>
        {
          tracerProviderBuilder
                  .SetResourceBuilder(resourceBuilder)
                  .AddSource(serviceName)
                  .AddAspNetCoreInstrumentation()
                  .AddHttpClientInstrumentation()
                  .AddEntityFrameworkCoreInstrumentation()
                  .AddOtlpExporter(); // Exportador OTLP para Traces
        })
        .WithMetrics(meterProviderBuilder =>
        {
          meterProviderBuilder
                  .SetResourceBuilder(resourceBuilder)
                  .AddAspNetCoreInstrumentation()
                  .AddHttpClientInstrumentation()
                  .AddOtlpExporter(); // Exportador OTLP para Métricas
        });

    return services;
  }
}
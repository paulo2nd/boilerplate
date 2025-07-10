using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace OrderService.Api.Extensions;

/// <summary>
/// Configura os serviços de verificação de saúde (Health Checks) para a aplicação.
/// </summary>
public static class HealthCheckExtensions
{
  public static IServiceCollection AddHealthCheckServices(this IServiceCollection services, IConfiguration configuration)
  {
    services.AddHealthChecks()
            .AddMySql(
                connectionString: configuration.GetConnectionString("DefaultConnection")!,
                name: "MySQL Database",
                failureStatus: HealthStatus.Unhealthy,
                tags: ["database", "mysql"])
            .AddRedis(
                redisConnectionString: configuration.GetConnectionString("Redis")!,
                name: "Redis Cache",
                failureStatus: HealthStatus.Unhealthy,
                tags: ["cache", "redis"]);

    return services;
  }
}
namespace OrderService.Api.Extensions;

/// <summary>
/// Configura os serviços de cache para a aplicação.
/// </summary>
public static class CacheExtensions
{
    public static IServiceCollection AddCacheServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Configuração do Redis Cache
        services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = configuration.GetConnectionString("Redis");
            options.InstanceName = "OrderService_";
        });

        return services;
    }
}
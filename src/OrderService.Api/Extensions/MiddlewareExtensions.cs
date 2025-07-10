using OrderService.Api.Middleware;

namespace OrderService.Api.Extensions;

/// <summary>
/// Métodos de extensão para registrar os middlewares customizados na injeção de dependência.
/// </summary>
public static class MiddlewareExtensions
{
  public static IServiceCollection AddMiddlewareServices(this IServiceCollection services)
  {
    services.AddTransient<GlobalExceptionHandlingMiddleware>();

    return services;
  }
}
namespace OrderService.Api.Extensions;

/// <summary>
/// Configura a política de CORS para a aplicação.
/// </summary>
public static class CorsExtensions
{
  public static IServiceCollection AddCorsPolicy(this IServiceCollection services)
  {
    var myAllowSpecificOrigins = "_myAllowSpecificOrigins";

    services.AddCors(options =>
    {
      options.AddPolicy(name: myAllowSpecificOrigins,
              policy =>
              {
                policy.AllowAnyOrigin()
                          .AllowAnyHeader()
                          .AllowAnyMethod();
              });
    });

    return services;
  }
}
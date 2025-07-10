namespace OrderService.Api.Extensions;

/// <summary>
/// Extensões para configurar o versionamento da API.
/// </summary>
public static class VersioningExtensions
{
  public static IServiceCollection AddApiVersioningConfiguration(this IServiceCollection services)
  {
    services.AddApiVersioning(options =>
    {
      options.DefaultApiVersion = new Asp.Versioning.ApiVersion(1, 0);
      options.AssumeDefaultVersionWhenUnspecified = true;
      options.ReportApiVersions = true;
    }).AddApiExplorer(options =>
    {
      options.GroupNameFormat = "'v'VVV";
      options.SubstituteApiVersionInUrl = true;
    });

    return services;
  }
}
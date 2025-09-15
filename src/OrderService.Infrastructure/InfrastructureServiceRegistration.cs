using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OrderService.Application.Abstractions;
using OrderService.Domain.Repositories;
using OrderService.Infrastructure.Extensions;
using OrderService.Infrastructure.Persistence;
using OrderService.Infrastructure.Queries;
using OrderService.Infrastructure.Persistence.Repositories;

namespace OrderService.Infrastructure;

/// <summary>
/// Classe de registro de serviços de infraestrutura.
/// Esta classe é responsável por registrar os serviços de infraestrutura no contêiner de injeção
/// de dependências do ASP.NET Core.
/// </summary>
public static class InfrastructureServiceRegistration
{
  public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
  {
    // Usa o IOptions injetado para obter a connection string
    services.AddDbContext<ApplicationDbContext>((sp, options) =>
    {
      var connectionString = configuration.GetConnectionString("DefaultConnection");
      options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
    });

    services.AddScoped<IOrderRepository, OrderRepository>();
    services.AddScoped<IUnitOfWork, UnitOfWork>();

    services.AddScoped<IOrderReportQueries, OrderReportQueries>();

    services.AddHttpClients(configuration);

    return services;
  }
}
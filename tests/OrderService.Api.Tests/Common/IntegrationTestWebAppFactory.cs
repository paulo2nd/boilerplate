using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Caching.Distributed;
using OrderService.Infrastructure.Persistence;
using OrderService.Application.Abstractions;
using OrderService.Api.Tests.Fakes;
using StackExchange.Redis;
using Testcontainers.MySql;
using Testcontainers.Redis;
using Respawn;
using MySql.Data.MySqlClient;

namespace OrderService.Api.Tests.Common;

/// <summary>
/// Uma fábrica customizada para iniciar a API em memória para testes de integração.
/// Ela gerencia o ciclo de vida dos contêineres Docker para as dependências (MySQL, Redis).
/// </summary>
public class IntegrationTestWebAppFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
  private readonly MySqlContainer _dbContainer;
  private readonly RedisContainer _redisContainer;
  private MySqlConnection _dbConnection = null!;
  private Respawner? _respawner;
  public HttpClient HttpClient { get; private set; } = null!;

  public IntegrationTestWebAppFactory()
  {
    // Define as imagens e configurações dos nossos contêineres de dependência.
    _dbContainer = new MySqlBuilder()
        .WithImage("mysql:8.0")
        .WithDatabase("test_orderservicedb")
        .WithUsername("testuser")
        .WithPassword("testpass")
        .Build();

    _redisContainer = new RedisBuilder()
        .WithImage("redis:7-alpine")
        .Build();
  }

  // Este método é chamado pelo xUnit antes de os testes começarem.
  public async Task InitializeAsync()
  {
    // Inicia os contêineres em paralelo
    await _dbContainer.StartAsync();
    await _redisContainer.StartAsync();

    HttpClient = CreateClient();
    // Após iniciar os contêineres, aplicamos as migrações do EF Core.
    // Criamos um escopo de serviço para obter uma instância do nosso DbContext.
    using var scope = Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    // Executa as migrações no banco de dados de teste.
    await dbContext.Database.MigrateAsync();

    _dbConnection = new MySqlConnection(_dbContainer.GetConnectionString());
    await _dbConnection.OpenAsync();
    _respawner = await Respawner.CreateAsync(_dbConnection, new RespawnerOptions
    {
      DbAdapter = DbAdapter.MySql,
      SchemasToInclude = ["test_orderservicedb"]
    });
  }

  // Este método é chamado pelo xUnit após todos os testes terminarem.
  public async Task ResetDatabaseAsync()
  {
    if (_respawner is not null)
    {
      await _respawner.ResetAsync(_dbConnection);
    }
  }

  public new async Task DisposeAsync()
  {
    // Para e destrói os contêineres.
    await _dbContainer.StopAsync();
    await _redisContainer.StopAsync();
  }

  // Este método é a chave. Ele permite sobrescrever a configuração da API.
  protected override void ConfigureWebHost(IWebHostBuilder builder)
  {
    builder.ConfigureTestServices(services =>
        {
          // Remove e substitui a configuração do DbContext
          services.RemoveAll(typeof(DbContextOptions<ApplicationDbContext>));
          services.AddDbContext<ApplicationDbContext>(options =>
          {
            options.UseMySql(_dbContainer.GetConnectionString(),
                  ServerVersion.AutoDetect(_dbContainer.GetConnectionString()));
          });

          // Remove e substitui a configuração do Redis
          services.RemoveAll(typeof(IConnectionMultiplexer));
          services.RemoveAll(typeof(IDistributedCache));
          services.AddStackExchangeRedisCache(options =>
          {
            options.Configuration = _redisContainer.GetConnectionString();
          });

          // Remove a implementação real do IAddressService (ViaCepService) que faz chamadas HTTP.
          services.RemoveAll(typeof(IAddressService));

          // Registra nossa implementação falsa (mock) no lugar, apenas para os testes.
          services.AddScoped<IAddressService, FakeAddressService>();
          // -----------------------------
        });
  }
}
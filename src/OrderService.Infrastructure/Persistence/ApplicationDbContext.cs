using MediatR;
using Microsoft.EntityFrameworkCore;
using OrderService.Domain.Entities;
using OrderService.Domain.Primitives;
using System.Reflection;

namespace OrderService.Infrastructure.Persistence;

/// <summary>
/// Contexto do Entity Framework Core para o serviço de pedidos.
/// Este contexto é responsável por gerenciar as entidades do domínio e suas interações com o banco de dados.
/// Ele herda de DbContext e define as entidades que serão mapeadas para o banco de dados.
/// </summary>
public class ApplicationDbContext : DbContext
{
  public DbSet<Order> Orders { get; set; }
  private readonly IPublisher _publisher;

  public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
  public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IPublisher publisher)
    : base(options)
  {
    _publisher = publisher;
  }

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    base.OnModelCreating(modelBuilder);
  }

  // Sobrescreva o SaveChangesAsync para interceptar e despachar os eventos
  public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
  {
    // 1. Encontra todas as entidades que são Agregados e possuem eventos de domínio
    var domainEvents = ChangeTracker
        .Entries<AggregateRoot>()
        .Select(e => e.Entity)
        .Where(e => e.PullDomainEvents().Count != 0)
        .SelectMany(e => e.PullDomainEvents())
        .ToList();

    // 2. Salva as alterações no banco de dados
    var result = await base.SaveChangesAsync(cancellationToken);

    // 3. Apenas se o save for bem-sucedido, despacha os eventos
    if (_publisher != null)
    {
      await Task.WhenAll(
        domainEvents.Select(domainEvent =>
          _publisher.Publish(domainEvent, cancellationToken)));
    }

    return result;
  }
}
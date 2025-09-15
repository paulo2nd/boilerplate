using Microsoft.EntityFrameworkCore;
using OrderService.Application.Abstractions;
using OrderService.Application.Reports.Dtos;
using OrderService.Infrastructure.Persistence;

namespace OrderService.Infrastructure.Queries;

/// <summary>
/// Implementação da interface de queries de relatório.
/// Esta classe vive na camada de Infraestrutura e pode usar o DbContext diretamente.
/// </summary>
public class OrderReportQueries(ApplicationDbContext dbContext) : IOrderReportQueries
{
  private readonly ApplicationDbContext _dbContext = dbContext;

  public async Task<IEnumerable<SalesReportDto>> GetSalesReportAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
  {
    var reportData = await _dbContext.Orders
        .AsNoTracking()
        .Where(o => o.OrderDate >= startDate && o.OrderDate <= endDate)
        .SelectMany(order => order.Items, (order, item) => new SalesReportDto
        {
          OrderId = order.Id,
          OrderDate = order.OrderDate,
          Quantity = item.Quantity,
          UnitPrice = item.Price,
          TotalPrice = item.Quantity * item.Price
          // TODO: Adicione JOINS com outras tabelas (Clientes, Produtos) aqui, se necessário.
        })
        .ToListAsync(cancellationToken);

    return reportData;
  }
}
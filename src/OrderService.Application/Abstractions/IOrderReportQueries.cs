using OrderService.Application.Reports.Dtos;

namespace OrderService.Application.Abstractions;

/// <summary>
/// Contrato para consultas de leitura otimizadas relacionadas a relatórios de pedidos.
/// Esta interface vive na camada de Aplicação.
/// </summary>
public interface IOrderReportQueries
{
  /// <summary>
  /// Busca dados para um relatório de vendas em um determinado período.
  /// </summary>
  /// <returns>Uma coleção de DTOs prontos para exibição.</returns>
  Task<IEnumerable<SalesReportDto>> GetSalesReportAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
}
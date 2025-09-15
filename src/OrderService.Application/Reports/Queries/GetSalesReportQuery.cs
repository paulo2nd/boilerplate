using MediatR;
using OrderService.Application.Reports.Dtos;

namespace OrderService.Application.Reports.Queries;

/// <summary>
/// Query para solicitar a geração de um relatório de vendas em um período.
/// </summary>
public class GetSalesReportQuery : IRequest<IEnumerable<SalesReportDto>>
{
  public DateTime StartDate { get; set; }
  public DateTime EndDate { get; set; }
}
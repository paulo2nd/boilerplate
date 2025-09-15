using MediatR;
using OrderService.Application.Abstractions;
using OrderService.Application.Reports.Dtos;

namespace OrderService.Application.Reports.Queries;

/// <summary>
/// Handler para a query de geração de relatório de vendas.
/// </summary>
public class GetSalesReportQueryHandler(IOrderReportQueries reportQueries) : IRequestHandler<GetSalesReportQuery, IEnumerable<SalesReportDto>>
{
  private readonly IOrderReportQueries _reportQueries = reportQueries;

  public async Task<IEnumerable<SalesReportDto>> Handle(GetSalesReportQuery request, CancellationToken cancellationToken)
  {
    return await _reportQueries.GetSalesReportAsync(request.StartDate, request.EndDate, cancellationToken);
  }
}
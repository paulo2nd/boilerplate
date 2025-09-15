namespace OrderService.Application.Reports.Dtos;

/// <summary>
/// Representa uma linha individual em um relatório de vendas.
/// Este é um shrinked DTO, otimizado para leitura e exibição.
/// </summary>
public class SalesReportDto
{
  public Guid OrderId { get; set; }
  public DateTime OrderDate { get; set; }
  public int Quantity { get; set; }
  public decimal UnitPrice { get; set; }
  public decimal TotalPrice { get; set; }

  // TODO: Podem ser adicionados outros campos de tabelas relacionadas, se necessário.
  // Ex: public string? CustomerName { get; set; }
  // Ex: public string? ProductName { get; set; }
}
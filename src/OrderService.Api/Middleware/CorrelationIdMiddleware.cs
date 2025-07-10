using System.Diagnostics;
using Serilog.Context;

namespace OrderService.Api.Middleware;

/// <summary>
/// Middleware para gerenciar IDs de correlação nas requisições HTTP.
/// </summary>
public class CorrelationIdMiddleware(RequestDelegate next)
{
  private readonly RequestDelegate _next = next;
  private const string CorrelationIdHeaderName = "X-Correlation-ID";

  public async Task InvokeAsync(HttpContext context)
  {
    var correlationId = GetOrSetCorrelationId(context);

    // Adiciona o ID como uma tag no trace do OpenTelemetry
    Activity.Current?.AddTag("correlation.id", correlationId);
    LogContext.PushProperty("CorrelationId", correlationId);

    await _next(context);
  }

  private string GetOrSetCorrelationId(HttpContext context)
  {
    // Tenta obter o ID do header da requisição, se um cliente já o enviou
    if (context.Request.Headers.TryGetValue(CorrelationIdHeaderName, out var correlationIdValues))
    {
      context.TraceIdentifier = correlationIdValues[0]!;
    }
    else
    {
      // Se não existir, cria um novo e o adiciona ao header da requisição
      context.TraceIdentifier = Guid.NewGuid().ToString();
      context.Request.Headers.Append(CorrelationIdHeaderName, context.TraceIdentifier);
    }

    // Garante que o ID de correlação seja retornado no header da resposta
    if (!context.Response.Headers.ContainsKey(CorrelationIdHeaderName))
    {
      context.Response.Headers.Append(CorrelationIdHeaderName, context.TraceIdentifier);
    }

    return context.TraceIdentifier;
  }
}
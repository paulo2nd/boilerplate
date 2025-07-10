using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Text.Json;
using FluentValidation;

namespace OrderService.Api.Middleware;

/// <summary>
/// Middleware para tratamento global de exceções na API.
/// </summary>
public class GlobalExceptionHandlingMiddleware(ILogger<GlobalExceptionHandlingMiddleware> logger) : IMiddleware
{
  private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger = logger;

  public async Task InvokeAsync(HttpContext context, RequestDelegate next)
  {
    try
    {
      await next(context);
    }
    catch (Exception ex)
    {
      // Loga a exceção. O NLog automaticamente adicionará o correlationId, traceId, etc.
      _logger.LogError(ex, "Uma exceção não tratada foi capturada pelo middleware: {ErrorMessage}", ex.Message);

      var problemDetails = CreateProblemDetails(ex);

      context.Response.StatusCode = problemDetails.Status!.Value;
      context.Response.ContentType = "application/problem+json";

      var jsonResponse = JsonSerializer.Serialize(problemDetails);
      await context.Response.WriteAsync(jsonResponse);
    }
  }

  private static ProblemDetails CreateProblemDetails(Exception ex)
  {
    // Mapeia tipos de exceção para respostas HTTP apropriadas
    var (statusCode, title) = ex switch
    {
      ValidationException => (HttpStatusCode.BadRequest, "Requisição Inválida"),
      // TODO: Adicionar exceções de domínio customizadas aqui, se necessário.
      // ex: NotFoundException => (HttpStatusCode.NotFound, "Recurso Não Encontrado"),
      _ => (HttpStatusCode.InternalServerError, "Erro Interno no Servidor")
    };

    var problemDetails = new ProblemDetails
    {
      Title = title,
      Status = (int)statusCode,
      Detail = ex.Message,
    };

    // Se for uma exceção de validação do FluentValidation, anexa os erros detalhados.
    if (ex is ValidationException validationException)
    {
      problemDetails.Extensions["errors"] = validationException.Errors
          .GroupBy(e => e.PropertyName)
          .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
    }

    return problemDetails;
  }
}
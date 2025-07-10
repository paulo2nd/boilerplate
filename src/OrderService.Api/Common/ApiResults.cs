using OrderService.Domain.Primitives;

namespace OrderService.Api.Common;

/// <summary>
/// Contém métodos de ajuda estáticos para manipular resultados de API e mapear erros de domínio para IResult,
/// seguindo as práticas de Minimal APIs.
/// </summary>
public static class ApiResults
{
  /// <summary>
  /// Mapeia um objeto Error de domínio para uma resposta HTTP apropriada, usando a factory Results.Problem.
  /// </summary>
  /// <param name="error">O erro de negócio que ocorreu.</param>
  /// <returns>Um IResult representando a resposta de erro HTTP.</returns>
  public static IResult HandleFailure(Error error)
  {
    // Mapeia o código do erro para um StatusCode HTTP específico
    var statusCode = error.Code switch
    {
      _ when error.Code.Contains("NotFound") => StatusCodes.Status404NotFound,
      _ when error.Code.Contains("Conflict") => StatusCodes.Status409Conflict,
      _ => StatusCodes.Status400BadRequest
    };

    // --- A CORREÇÃO ESTÁ AQUI ---
    // Usamos a factory Results.Problem, que é nativa de Minimal APIs e não depende de MVC.
    // Ela cria o corpo da resposta no formato padrão ProblemDetails (RFC 7807) para nós.
    return Results.Problem(
        statusCode: statusCode,
        title: "Erro de Negócio",
        detail: error.Message,
        extensions: new Dictionary<string, object?>
        {
                { "errorCode", error.Code }
        }
    );
  }
}
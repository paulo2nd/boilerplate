namespace OrderService.Domain.Primitives;

/// <summary>
/// Métodos de extensão para a classe Result que permitem um estilo de programação funcional (chaining).
/// </summary>
public static class ResultExtensions
{
  /// <summary>
  /// Executa uma ação se o resultado for um sucesso.
  /// </summary>
  public static Result OnSuccess(this Result result, Action action)
  {
    if (result.IsSuccess)
    {
      action();
    }
    return result;
  }

  /// <summary>
  /// Executa uma função se o resultado for um sucesso, retornando um novo resultado.
  /// </summary>
  public static Result<TOut> OnSuccess<TIn, TOut>(this Result<TIn> result, Func<TIn, TOut> func)
  {
    return result.IsSuccess
        ? Result.Success(func(result.Value))
        : Result.Failure<TOut>(result.Error);
  }

  /// <summary>
  /// Executa uma função se o resultado for um sucesso, retornando um novo resultado (versão assíncrona).
  /// </summary>
  public static async Task<Result<TOut>> OnSuccess<TIn, TOut>(this Result<TIn> result, Func<TIn, Task<Result<TOut>>> func)
  {
    return result.IsSuccess
        ? await func(result.Value)
        : Result.Failure<TOut>(result.Error);
  }

  /// <summary>
  /// Executa uma ação se o resultado for uma falha.
  /// </summary>
  public static Result OnFailure(this Result result, Action<Error> action)
  {
    if (result.IsFailure)
    {
      action(result.Error);
    }
    return result;
  }
}
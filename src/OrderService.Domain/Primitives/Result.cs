using System.Diagnostics.CodeAnalysis;

namespace OrderService.Domain.Primitives;

/// <summary>
/// Representa o resultado de uma operação, que pode ser um sucesso ou uma falha.
/// </summary>
public class Result
{
  public bool IsSuccess { get; }
  public bool IsFailure => !IsSuccess;
  public Error Error { get; }

  protected Result(bool isSuccess, Error error)
  {
    if (isSuccess && error != Error.None)
    {
      throw new InvalidOperationException();
    }

    if (!isSuccess && error == Error.None)
    {
      throw new InvalidOperationException();
    }

    IsSuccess = isSuccess;
    Error = error;
  }

  public static Result Success() => new(true, Error.None);
  public static Result Failure(Error error) => new(false, error);

  public static Result<TValue> Success<TValue>(TValue value) => new(value, true, Error.None);
  public static Result<TValue> Failure<TValue>(Error error) => new(default, false, error);
}

/// <summary>
/// Representa um resultado de sucesso com um valor.
/// </summary>
public class Result<TValue> : Result
{
  private readonly TValue? _value;

  public TValue Value => IsSuccess
      ? _value!
      : throw new InvalidOperationException("O resultado de falha não possui um valor.");

  protected internal Result(TValue? value, bool isSuccess, Error error)
      : base(isSuccess, error)
  {
    _value = value;
  }

  // Permite conversão implícita de TValue para um Result<TValue> de sucesso.
  // Ex: return 5; se torna return Result.Success(5);
  public static implicit operator Result<TValue>(TValue value) => Success(value);
}
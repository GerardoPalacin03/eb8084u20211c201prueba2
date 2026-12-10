namespace LuzDelSur.GridOperations.u20211c201prueba2.Shared.Application.Model;

/// <summary>Outcome of a command: a value on success or an error on failure.</summary>
/// <typeparam name="T">Value type.</typeparam>
/// <remarks>Gerardo Palacin</remarks>
public class Result<T>
{
    private Result(T? value, Enum? error)
    {
        Value = value;
        Error = error;
    }

    /// <summary>Value of a successful result.</summary>
    public T? Value { get; }

    /// <summary>Error of a failed result.</summary>
    public Enum? Error { get; }

    /// <summary>Whether the command succeeded.</summary>
    public bool IsSuccess => Error is null;

    /// <summary>Creates a successful result.</summary>
    public static Result<T> Success(T value) => new(value, null);

    /// <summary>Creates a failed result.</summary>
    public static Result<T> Failure(Enum error) => new(default, error);
}

namespace LuzDelSur.GridOperations.u20211c201prueba2.Shared.Domain.Model.Exceptions;

/// <summary>Thrown when a value breaks a domain invariant.</summary>
/// <param name="error">Error enum member; its name is also the localization key.</param>
/// <remarks>Gerardo Palacin</remarks>
public class DomainValidationException(Enum error) : ArgumentException(error.ToString())
{
    /// <summary>The broken rule.</summary>
    public Enum Error { get; } = error;
}

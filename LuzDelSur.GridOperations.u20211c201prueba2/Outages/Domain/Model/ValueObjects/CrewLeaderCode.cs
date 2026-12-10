using System.Text.RegularExpressions;
using LuzDelSur.GridOperations.u20211c201prueba2.Outages.Domain.Model.Errors;
using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Domain.Model.Exceptions;

namespace LuzDelSur.GridOperations.u20211c201prueba2.Outages.Domain.Model.ValueObjects;

/// <summary>Code of a crew leader: LDS-CREW-001 to LDS-CREW-999.</summary>
/// <remarks>Gerardo Palacin</remarks>
public partial record CrewLeaderCode
{
    /// <summary>Creates a valid code.</summary>
    /// <param name="value">The code.</param>
    public CrewLeaderCode(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || !CodeRegex().IsMatch(value))
            throw new DomainValidationException(OutagesError.InvalidCrewLeaderCode);
        Value = value;
    }

    /// <summary>The code.</summary>
    public string Value { get; }

    // (?!000) forbids the correlative 000
    [GeneratedRegex(@"\ALDS-CREW-(?!000)[0-9]{3}\z")]
    private static partial Regex CodeRegex();
}

namespace LuzDelSur.GridOperations.u20211c201prueba2.Substations.Interfaces.Acl;

/// <summary>What the Substations context offers to other contexts.</summary>
/// <remarks>Gerardo Palacin</remarks>
public interface ISubstationsContextFacade
{
    /// <summary>Grid readiness of a feeder.</summary>
    /// <returns>Energized, InspectionRequired, or null when the feeder does not exist.</returns>
    Task<string?> FetchGridReadinessByFeederIdAsync(int feederId, CancellationToken cancellationToken);

    /// <summary>Whether a feeder has no active dispatch order.</summary>
    Task<bool> IsFeederAvailableForDispatchAsync(int feederId, CancellationToken cancellationToken);
}

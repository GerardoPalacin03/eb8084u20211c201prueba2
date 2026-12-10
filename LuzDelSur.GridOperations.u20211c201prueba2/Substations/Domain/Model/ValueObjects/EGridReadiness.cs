namespace LuzDelSur.GridOperations.u20211c201prueba2.Substations.Domain.Model.ValueObjects;

/// <summary>Operational availability of a feeder.</summary>
/// <remarks>Gerardo Palacin</remarks>
public enum EGridReadiness
{
    /// <summary>The certification is in force.</summary>
    Energized,

    /// <summary>The certification is not in force.</summary>
    InspectionRequired
}

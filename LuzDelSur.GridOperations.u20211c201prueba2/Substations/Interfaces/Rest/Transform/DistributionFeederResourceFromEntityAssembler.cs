using LuzDelSur.GridOperations.u20211c201prueba2.Substations.Domain.Model.Aggregates;
using LuzDelSur.GridOperations.u20211c201prueba2.Substations.Interfaces.Rest.Resources;

namespace LuzDelSur.GridOperations.u20211c201prueba2.Substations.Interfaces.Rest.Transform;

/// <summary>Maps a feeder to its resource.</summary>
/// <remarks>Gerardo Palacin</remarks>
public static class DistributionFeederResourceFromEntityAssembler
{
    /// <summary>Creates the resource.</summary>
    public static DistributionFeederResource ToResourceFromEntity(DistributionFeeder feeder) =>
        new(feeder.Id,
            feeder.FeederCode,
            feeder.VoltageLevel,
            new CertificationWindowResource(feeder.CertificationWindow.StartDate, feeder.CertificationWindow.EndDate),
            feeder.ActiveDispatchOrderId,
            feeder.GridReadiness.ToString());
}

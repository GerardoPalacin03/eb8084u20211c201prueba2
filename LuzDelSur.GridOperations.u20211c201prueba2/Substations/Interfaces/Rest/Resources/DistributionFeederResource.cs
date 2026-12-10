namespace LuzDelSur.GridOperations.u20211c201prueba2.Substations.Interfaces.Rest.Resources;

/// <summary>Certification period in a response.</summary>
/// <remarks>Gerardo Palacin</remarks>
public record CertificationWindowResource(DateOnly StartDate, DateOnly EndDate);

/// <summary>Distribution feeder in a response.</summary>
/// <remarks>Gerardo Palacin</remarks>
public record DistributionFeederResource(
    int Id,
    string FeederCode,
    string VoltageLevel,
    CertificationWindowResource CertificationWindow,
    Guid? ActiveDispatchOrderId,
    string GridReadiness);

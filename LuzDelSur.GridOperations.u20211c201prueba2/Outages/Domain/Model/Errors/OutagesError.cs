namespace LuzDelSur.GridOperations.u20211c201prueba2.Outages.Domain.Model.Errors;

/// <summary>Errors of the Outages context. Each name is a localization key.</summary>
/// <remarks>Gerardo Palacin</remarks>
public enum OutagesError
{
    InvalidAffectedCustomersCount,
    InvalidIncidentCategory,
    InvalidCrewLeaderCode,
    InvalidOrderStatus,
    InvalidReportedAt,
    FutureReportedAt,
    FeederNotFound,
    FeederRequiresInspection,
    FeederNotAvailable,
    DuplicateDispatchOrder
}

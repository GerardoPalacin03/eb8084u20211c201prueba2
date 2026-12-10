namespace LuzDelSur.GridOperations.u20211c201prueba2.Outages.Interfaces.Rest.Resources;

/// <summary>Dispatch order in a response.</summary>
/// <remarks>Gerardo Palacin</remarks>
public record OutageDispatchOrderResource(
    int Id,
    int FeederId,
    int AffectedCustomersCount,
    string IncidentCategory,
    decimal EstimatedCompensationPenalty,
    string CrewLeaderCode,
    string OrderStatus,
    string ReportedAt);

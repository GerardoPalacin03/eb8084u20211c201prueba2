namespace LuzDelSur.GridOperations.u20211c201prueba2.Outages.Domain.Model.Commands;

/// <summary>Command to register a dispatch order.</summary>
/// <remarks>Gerardo Palacin</remarks>
public record CreateOutageDispatchOrderCommand(
    int FeederId,
    int AffectedCustomersCount,
    string IncidentCategory,
    string CrewLeaderCode,
    string OrderStatus,
    string ReportedAt);

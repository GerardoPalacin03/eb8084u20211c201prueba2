using System.ComponentModel.DataAnnotations;

namespace LuzDelSur.GridOperations.u20211c201prueba2.Outages.Interfaces.Rest.Resources;

/// <summary>Request to register a dispatch order.</summary>
/// <remarks>Gerardo Palacin</remarks>
public record CreateOutageDispatchOrderResource(
    [Required] int? FeederId,
    [Required] int? AffectedCustomersCount,
    [Required] string? IncidentCategory,
    [Required] string? CrewLeaderCode,
    [Required] string? OrderStatus,
    [Required] string? ReportedAt);

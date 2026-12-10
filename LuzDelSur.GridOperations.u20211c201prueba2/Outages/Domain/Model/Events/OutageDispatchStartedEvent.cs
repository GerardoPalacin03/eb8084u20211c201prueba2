using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Domain.Model.Events;

namespace LuzDelSur.GridOperations.u20211c201prueba2.Outages.Domain.Model.Events;

/// <summary>A crew was dispatched to a feeder.</summary>
/// <remarks>Gerardo Palacin</remarks>
public record OutageDispatchStartedEvent(int FeederId, Guid DispatchOrderId, DateTime ReportedAt) : IEvent;

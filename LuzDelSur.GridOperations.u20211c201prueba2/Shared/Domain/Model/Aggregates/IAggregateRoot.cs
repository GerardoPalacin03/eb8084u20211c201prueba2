using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Domain.Model.Events;

namespace LuzDelSur.GridOperations.u20211c201prueba2.Shared.Domain.Model.Aggregates;

/// <summary>Contract of an aggregate root that records domain events.</summary>
/// <remarks>Gerardo Palacin</remarks>
public interface IAggregateRoot
{
    /// <summary>Events pending to be published.</summary>
    IReadOnlyCollection<IEvent> DomainEvents { get; }

    /// <summary>Removes the pending events.</summary>
    void ClearDomainEvents();
}

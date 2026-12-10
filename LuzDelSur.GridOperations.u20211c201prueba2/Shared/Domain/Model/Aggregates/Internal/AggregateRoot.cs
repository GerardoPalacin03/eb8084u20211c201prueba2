using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Domain.Model.Events;

namespace LuzDelSur.GridOperations.u20211c201prueba2.Shared.Domain.Model.Aggregates.Internal;

/// <summary>Base class of the aggregate roots.</summary>
/// <remarks>Gerardo Palacin</remarks>
public abstract class AggregateRoot : IAggregateRoot
{
    private readonly List<IEvent> _domainEvents = [];

    /// <inheritdoc />
    public IReadOnlyCollection<IEvent> DomainEvents => _domainEvents.AsReadOnly();

    /// <inheritdoc />
    public void ClearDomainEvents() => _domainEvents.Clear();

    /// <summary>Records an event to be published when the aggregate is saved.</summary>
    /// <param name="domainEvent">The event.</param>
    protected void AddDomainEvent(IEvent domainEvent) => _domainEvents.Add(domainEvent);
}

using Cortex.Mediator;
using Microsoft.EntityFrameworkCore.Diagnostics;
using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Domain.Model.Aggregates;

namespace LuzDelSur.GridOperations.u20211c201prueba2.Shared.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;

/// <summary>Publishes the domain events of the aggregates being saved.</summary>
/// <param name="mediator">The mediator.</param>
/// <remarks>Gerardo Palacin</remarks>
public sealed class DispatchDomainEventsInterceptor(IMediator mediator) : SaveChangesInterceptor
{
    /// <inheritdoc />
    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData,
        InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        var aggregateRoots = eventData.Context?.ChangeTracker.Entries<IAggregateRoot>()
            .Select(entry => entry.Entity)
            .Where(entity => entity.DomainEvents.Count > 0)
            .ToList() ?? [];
        var domainEvents = aggregateRoots.SelectMany(entity => entity.DomainEvents).ToList();
        aggregateRoots.ForEach(entity => entity.ClearDomainEvents());

        foreach (var domainEvent in domainEvents)
            // dynamic keeps the concrete event type, so its handlers are found
            await mediator.PublishAsync((dynamic)domainEvent, cancellationToken);

        return await base.SavingChangesAsync(eventData, result, cancellationToken);
    }
}

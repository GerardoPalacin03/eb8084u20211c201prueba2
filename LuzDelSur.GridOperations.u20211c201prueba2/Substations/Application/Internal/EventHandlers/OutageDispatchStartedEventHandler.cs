using LuzDelSur.GridOperations.u20211c201prueba2.Outages.Domain.Model.Events;
using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Application.Internal.EventHandlers;
using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Domain.Repositories;
using LuzDelSur.GridOperations.u20211c201prueba2.Substations.Domain.Repositories;

namespace LuzDelSur.GridOperations.u20211c201prueba2.Substations.Application.Internal.EventHandlers;

/// <summary>Marks the feeder as busy when a crew is dispatched.</summary>
/// <remarks>Gerardo Palacin</remarks>
public class OutageDispatchStartedEventHandler(
    IDistributionFeederRepository feederRepository,
    IUnitOfWork unitOfWork) : IEventHandler<OutageDispatchStartedEvent>
{
    /// <summary>Updates the active dispatch order of the feeder. It is idempotent.</summary>
    /// <param name="domainEvent">The event.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    public async Task Handle(OutageDispatchStartedEvent domainEvent, CancellationToken cancellationToken)
    {
        await unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            var feeder = await feederRepository.FindByIdAsync(domainEvent.FeederId, cancellationToken);
            if (feeder is null || !feeder.StartDispatch(domainEvent.DispatchOrderId)) return;
            await unitOfWork.CompleteAsync(cancellationToken);
        }, cancellationToken);
    }
}

using LuzDelSur.GridOperations.u20211c201prueba2.Outages.Application.CommandServices;
using LuzDelSur.GridOperations.u20211c201prueba2.Outages.Domain.Model.Aggregates;
using LuzDelSur.GridOperations.u20211c201prueba2.Outages.Domain.Model.Commands;
using LuzDelSur.GridOperations.u20211c201prueba2.Outages.Domain.Model.Errors;
using LuzDelSur.GridOperations.u20211c201prueba2.Outages.Domain.Repositories;
using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Application.Model;
using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Domain.Model.Exceptions;
using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Domain.Repositories;
using LuzDelSur.GridOperations.u20211c201prueba2.Substations.Interfaces.Acl;

namespace LuzDelSur.GridOperations.u20211c201prueba2.Outages.Application.Internal.CommandServices;

/// <summary>Handles the commands of dispatch orders.</summary>
/// <remarks>Gerardo Palacin</remarks>
public class OutageDispatchOrderCommandService(
    IOutageDispatchOrderRepository orderRepository,
    ISubstationsContextFacade substationsContextFacade,
    IUnitOfWork unitOfWork) : IOutageDispatchOrderCommandService
{
    /// <inheritdoc />
    public async Task<Result<OutageDispatchOrder>> Handle(CreateOutageDispatchOrderCommand command,
        CancellationToken cancellationToken)
    {
        OutageDispatchOrder order;
        try
        {
            order = new OutageDispatchOrder(command);
        }
        catch (DomainValidationException exception)
        {
            return Result<OutageDispatchOrder>.Failure(exception.Error);
        }

        // The feeder is consulted through the anti-corruption layer
        var gridReadiness = await substationsContextFacade
            .FetchGridReadinessByFeederIdAsync(order.FeederId, cancellationToken);
        if (gridReadiness is null)
            return Result<OutageDispatchOrder>.Failure(OutagesError.FeederNotFound);
        if (gridReadiness == "InspectionRequired")
            return Result<OutageDispatchOrder>.Failure(OutagesError.FeederRequiresInspection);
        if (!await substationsContextFacade.IsFeederAvailableForDispatchAsync(order.FeederId, cancellationToken))
            return Result<OutageDispatchOrder>.Failure(OutagesError.FeederNotAvailable);
        if (await orderRepository.ExistsByDispatchOrderIdAsync(order.DispatchOrderId, cancellationToken))
            return Result<OutageDispatchOrder>.Failure(OutagesError.DuplicateDispatchOrder);

        // The order and the feeder update are saved together or not at all
        await unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            await orderRepository.AddAsync(order, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
        }, cancellationToken);

        return Result<OutageDispatchOrder>.Success(order);
    }
}

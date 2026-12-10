using LuzDelSur.GridOperations.u20211c201prueba2.Outages.Domain.Model.Aggregates;
using LuzDelSur.GridOperations.u20211c201prueba2.Outages.Domain.Model.Commands;
using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Application.Model;

namespace LuzDelSur.GridOperations.u20211c201prueba2.Outages.Application.CommandServices;

/// <summary>Command side of dispatch orders.</summary>
/// <remarks>Gerardo Palacin</remarks>
public interface IOutageDispatchOrderCommandService
{
    /// <summary>Registers a dispatch order.</summary>
    /// <returns>The order, or the business error.</returns>
    Task<Result<OutageDispatchOrder>> Handle(CreateOutageDispatchOrderCommand command,
        CancellationToken cancellationToken);
}

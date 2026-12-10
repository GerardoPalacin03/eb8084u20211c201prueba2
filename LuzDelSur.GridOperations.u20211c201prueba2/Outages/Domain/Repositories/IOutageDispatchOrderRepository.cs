using LuzDelSur.GridOperations.u20211c201prueba2.Outages.Domain.Model.Aggregates;
using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Domain.Repositories;

namespace LuzDelSur.GridOperations.u20211c201prueba2.Outages.Domain.Repositories;

/// <summary>Repository of dispatch orders.</summary>
/// <remarks>Gerardo Palacin</remarks>
public interface IOutageDispatchOrderRepository : IBaseRepository<OutageDispatchOrder>
{
    /// <summary>Whether a dispatch identifier is already registered.</summary>
    Task<bool> ExistsByDispatchOrderIdAsync(Guid dispatchOrderId, CancellationToken cancellationToken);
}

using Microsoft.EntityFrameworkCore;
using LuzDelSur.GridOperations.u20211c201prueba2.Outages.Domain.Model.Aggregates;
using LuzDelSur.GridOperations.u20211c201prueba2.Outages.Domain.Repositories;
using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace LuzDelSur.GridOperations.u20211c201prueba2.Outages.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>Entity Framework repository of dispatch orders.</summary>
/// <param name="context">Database context.</param>
/// <remarks>Gerardo Palacin</remarks>
public class OutageDispatchOrderRepository(AppDbContext context)
    : BaseRepository<OutageDispatchOrder>(context), IOutageDispatchOrderRepository
{
    /// <inheritdoc />
    public Task<bool> ExistsByDispatchOrderIdAsync(Guid dispatchOrderId, CancellationToken cancellationToken) =>
        Context.Set<OutageDispatchOrder>()
            .AnyAsync(o => o.DispatchOrderId == dispatchOrderId, cancellationToken);
}

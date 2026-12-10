using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using LuzDelSur.GridOperations.u20211c201prueba2.Substations.Domain.Model.Aggregates;
using LuzDelSur.GridOperations.u20211c201prueba2.Substations.Domain.Repositories;

namespace LuzDelSur.GridOperations.u20211c201prueba2.Substations.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>Entity Framework repository of distribution feeders.</summary>
/// <param name="context">Database context.</param>
/// <remarks>Gerardo Palacin</remarks>
public class DistributionFeederRepository(AppDbContext context)
    : BaseRepository<DistributionFeeder>(context), IDistributionFeederRepository
{
}

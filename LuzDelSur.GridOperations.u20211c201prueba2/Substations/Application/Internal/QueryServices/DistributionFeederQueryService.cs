using LuzDelSur.GridOperations.u20211c201prueba2.Substations.Application.QueryServices;
using LuzDelSur.GridOperations.u20211c201prueba2.Substations.Domain.Model.Aggregates;
using LuzDelSur.GridOperations.u20211c201prueba2.Substations.Domain.Model.Queries;
using LuzDelSur.GridOperations.u20211c201prueba2.Substations.Domain.Repositories;

namespace LuzDelSur.GridOperations.u20211c201prueba2.Substations.Application.Internal.QueryServices;

/// <summary>Handles the queries of distribution feeders.</summary>
/// <remarks>Gerardo Palacin</remarks>
public class DistributionFeederQueryService(IDistributionFeederRepository feederRepository)
    : IDistributionFeederQueryService
{
    /// <inheritdoc />
    public Task<IEnumerable<DistributionFeeder>> Handle(GetAllDistributionFeedersQuery query,
        CancellationToken cancellationToken) => feederRepository.ListAsNoTrackingAsync(cancellationToken);
}
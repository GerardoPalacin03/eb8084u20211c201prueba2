using LuzDelSur.GridOperations.u20211c201prueba2.Substations.Domain.Model.Aggregates;
using LuzDelSur.GridOperations.u20211c201prueba2.Substations.Domain.Model.Queries;

namespace LuzDelSur.GridOperations.u20211c201prueba2.Substations.Application.QueryServices;

/// <summary>Query side of distribution feeders.</summary>
/// <remarks>Gerardo Palacin</remarks>
public interface IDistributionFeederQueryService
{
    /// <summary>Returns all the feeders.</summary>
    Task<IEnumerable<DistributionFeeder>> Handle(GetAllDistributionFeedersQuery query,
        CancellationToken cancellationToken);
}

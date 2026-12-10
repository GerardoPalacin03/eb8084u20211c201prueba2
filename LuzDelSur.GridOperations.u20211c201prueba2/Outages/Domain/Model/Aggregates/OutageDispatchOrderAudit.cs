using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Domain.Model.Entities;

namespace LuzDelSur.GridOperations.u20211c201prueba2.Outages.Domain.Model.Aggregates;

/// <summary>Audit attributes of the dispatch order.</summary>
/// <remarks>Gerardo Palacin</remarks>
public partial class OutageDispatchOrder : IAuditableEntity
{
    /// <inheritdoc />
    public DateTimeOffset? CreatedAt { get; set; }

    /// <inheritdoc />
    public DateTimeOffset? UpdatedAt { get; set; }
}

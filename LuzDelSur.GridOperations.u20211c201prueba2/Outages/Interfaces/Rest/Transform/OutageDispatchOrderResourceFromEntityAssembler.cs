using System.Globalization;
using LuzDelSur.GridOperations.u20211c201prueba2.Outages.Domain.Model.Aggregates;
using LuzDelSur.GridOperations.u20211c201prueba2.Outages.Interfaces.Rest.Resources;

namespace LuzDelSur.GridOperations.u20211c201prueba2.Outages.Interfaces.Rest.Transform;

/// <summary>Maps a dispatch order to its resource.</summary>
/// <remarks>Gerardo Palacin</remarks>
public static class OutageDispatchOrderResourceFromEntityAssembler
{
    /// <summary>Creates the resource.</summary>
    public static OutageDispatchOrderResource ToResourceFromEntity(OutageDispatchOrder order) =>
        new(order.Id,
            order.FeederId,
            order.AffectedCustomersCount,
            order.IncidentCategory.ToString(),
            order.EstimatedCompensationPenalty,
            order.CrewLeaderCode.Value,
            order.OrderStatus.ToString(),
            order.ReportedAt.ToString(OutageDispatchOrder.ReportedAtFormat, CultureInfo.InvariantCulture));
}

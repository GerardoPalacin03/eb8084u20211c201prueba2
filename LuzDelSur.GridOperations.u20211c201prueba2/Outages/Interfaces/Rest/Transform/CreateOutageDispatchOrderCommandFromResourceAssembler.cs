using LuzDelSur.GridOperations.u20211c201prueba2.Outages.Domain.Model.Commands;
using LuzDelSur.GridOperations.u20211c201prueba2.Outages.Interfaces.Rest.Resources;

namespace LuzDelSur.GridOperations.u20211c201prueba2.Outages.Interfaces.Rest.Transform;

/// <summary>Maps the request to the command.</summary>
/// <remarks>Gerardo Palacin</remarks>
public static class CreateOutageDispatchOrderCommandFromResourceAssembler
{
    /// <summary>Creates the command. The resource was already validated as complete.</summary>
    public static CreateOutageDispatchOrderCommand ToCommandFromResource(CreateOutageDispatchOrderResource resource) =>
        new(resource.FeederId!.Value,
            resource.AffectedCustomersCount!.Value,
            resource.IncidentCategory!,
            resource.CrewLeaderCode!,
            resource.OrderStatus!,
            resource.ReportedAt!);
}

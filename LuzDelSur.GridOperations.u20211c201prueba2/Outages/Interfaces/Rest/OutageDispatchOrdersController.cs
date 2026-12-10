using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using LuzDelSur.GridOperations.u20211c201prueba2.Outages.Application.CommandServices;
using LuzDelSur.GridOperations.u20211c201prueba2.Outages.Interfaces.Rest.Resources;
using LuzDelSur.GridOperations.u20211c201prueba2.Outages.Interfaces.Rest.Transform;
using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Interfaces.Rest.ProblemDetails;

namespace LuzDelSur.GridOperations.u20211c201prueba2.Outages.Interfaces.Rest;

/// <summary>Endpoints of outage dispatch orders.</summary>
/// <remarks>Gerardo Palacin</remarks>
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Outage Dispatch Orders")]
public class OutageDispatchOrdersController(
    IOutageDispatchOrderCommandService commandService,
    ProblemDetailsFactory problemDetailsFactory) : ControllerBase
{
    /// <summary>Registers a dispatch order.</summary>
    /// <param name="resource">Order data.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>201 with the order, or the error.</returns>
    [HttpPost]
    [EndpointSummary("Create an outage dispatch order")]
    [EndpointDescription("Dispatches a crew to an energized and available feeder. reportedAt is UTC, yyyy-MM-dd HH:mm:ss.")]
    [ProducesResponseType<OutageDispatchOrderResource>(StatusCodes.Status201Created)]
    [ProducesResponseType<Microsoft.AspNetCore.Mvc.ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<Microsoft.AspNetCore.Mvc.ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<Microsoft.AspNetCore.Mvc.ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateOutageDispatchOrder(
        [FromBody] CreateOutageDispatchOrderResource resource, CancellationToken cancellationToken)
    {
        var command = CreateOutageDispatchOrderCommandFromResourceAssembler.ToCommandFromResource(resource);
        var result = await commandService.Handle(command, cancellationToken);
        return OutagesActionResultAssembler.ToActionResultFromCreateOutageDispatchOrderResult(
            this, result, problemDetailsFactory,
            order => StatusCode(StatusCodes.Status201Created,
                OutageDispatchOrderResourceFromEntityAssembler.ToResourceFromEntity(order)));
    }
}

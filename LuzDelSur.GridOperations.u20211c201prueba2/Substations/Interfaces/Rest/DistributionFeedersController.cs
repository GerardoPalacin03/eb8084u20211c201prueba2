using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using LuzDelSur.GridOperations.u20211c201prueba2.Substations.Application.QueryServices;
using LuzDelSur.GridOperations.u20211c201prueba2.Substations.Domain.Model.Queries;
using LuzDelSur.GridOperations.u20211c201prueba2.Substations.Interfaces.Rest.Resources;
using LuzDelSur.GridOperations.u20211c201prueba2.Substations.Interfaces.Rest.Transform;

namespace LuzDelSur.GridOperations.u20211c201prueba2.Substations.Interfaces.Rest;

/// <summary>Endpoints of distribution feeders.</summary>
/// <remarks>Gerardo Palacin</remarks>
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Distribution Feeders")]
public class DistributionFeedersController(IDistributionFeederQueryService queryService) : ControllerBase
{
    /// <summary>Returns all the distribution feeders.</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>200 with the feeders.</returns>
    [HttpGet]
    [EndpointSummary("Get all distribution feeders")]
    [EndpointDescription("Returns the stored feeders with their calculated grid readiness.")]
    [ProducesResponseType<IEnumerable<DistributionFeederResource>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllDistributionFeeders(CancellationToken cancellationToken)
    {
        var feeders = await queryService.Handle(new GetAllDistributionFeedersQuery(), cancellationToken);
        return Ok(feeders.Select(DistributionFeederResourceFromEntityAssembler.ToResourceFromEntity));
    }
}

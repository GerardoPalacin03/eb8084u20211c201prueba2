using Microsoft.AspNetCore.Mvc;
using LuzDelSur.GridOperations.u20211c201prueba2.Outages.Domain.Model.Aggregates;
using LuzDelSur.GridOperations.u20211c201prueba2.Outages.Domain.Model.Errors;
using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Application.Model;
using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Interfaces.Rest.ProblemDetails;

namespace LuzDelSur.GridOperations.u20211c201prueba2.Outages.Interfaces.Rest.Transform;

/// <summary>Maps command results to HTTP responses.</summary>
/// <remarks>Gerardo Palacin</remarks>
public static class OutagesActionResultAssembler
{
    /// <summary>Response of the order registration.</summary>
    public static IActionResult ToActionResultFromCreateOutageDispatchOrderResult(
        ControllerBase controller,
        Result<OutageDispatchOrder> result,
        ProblemDetailsFactory problemDetailsFactory,
        Func<OutageDispatchOrder, IActionResult> successAction)
    {
        if (result.IsSuccess) return successAction(result.Value!);
        var statusCode = result.Error switch
        {
            OutagesError.FeederNotFound => StatusCodes.Status404NotFound,
            OutagesError.FeederNotAvailable => StatusCodes.Status409Conflict,
            OutagesError.DuplicateDispatchOrder => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status400BadRequest
        };
        return problemDetailsFactory.CreateProblemDetails(controller, statusCode, result.Error!);
    }
}

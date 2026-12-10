using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Resources;
using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Resources.Errors;

namespace LuzDelSur.GridOperations.u20211c201prueba2.Shared.Interfaces.Rest.ProblemDetails;

/// <summary>Localized response for requests with missing fields or wrong types.</summary>
/// <remarks>Gerardo Palacin</remarks>
public static class InvalidRequestResponseFactory
{
    /// <summary>Creates the 400 response.</summary>
    /// <param name="context">Action context.</param>
    /// <returns>The error response.</returns>
    public static IActionResult Create(ActionContext context)
    {
        var services = context.HttpContext.RequestServices;
        return new BadRequestObjectResult(new Microsoft.AspNetCore.Mvc.ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = services.GetRequiredService<IStringLocalizer<CommonMessages>>()["Status400"],
            Detail = services.GetRequiredService<IStringLocalizer<ErrorMessages>>()["InvalidRequest"],
            Instance = context.HttpContext.Request.Path
        });
    }
}

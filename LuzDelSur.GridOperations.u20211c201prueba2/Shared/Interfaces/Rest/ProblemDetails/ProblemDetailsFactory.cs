using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Resources;
using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Resources.Errors;

namespace LuzDelSur.GridOperations.u20211c201prueba2.Shared.Interfaces.Rest.ProblemDetails;

/// <summary>Builds localized problem details responses.</summary>
/// <remarks>Gerardo Palacin</remarks>
public class ProblemDetailsFactory(
    IStringLocalizer<ErrorMessages> errorLocalizer,
    IStringLocalizer<CommonMessages> commonLocalizer)
{
    /// <summary>Creates the response of a business error.</summary>
    /// <param name="controller">Current controller.</param>
    /// <param name="statusCode">HTTP status code.</param>
    /// <param name="error">Error enum member.</param>
    /// <returns>The error response.</returns>
    public IActionResult CreateProblemDetails(ControllerBase controller, int statusCode, Enum error) =>
        controller.StatusCode(statusCode, new Microsoft.AspNetCore.Mvc.ProblemDetails
        {
            Status = statusCode,
            Title = commonLocalizer[$"Status{statusCode}"],
            Detail = errorLocalizer[error.ToString()],
            Instance = controller.HttpContext.Request.Path
        });
}

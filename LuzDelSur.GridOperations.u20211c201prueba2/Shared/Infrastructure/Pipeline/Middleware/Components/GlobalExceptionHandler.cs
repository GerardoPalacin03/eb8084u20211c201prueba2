using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Resources;
using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Resources.Errors;

namespace LuzDelSur.GridOperations.u20211c201prueba2.Shared.Infrastructure.Pipeline.Middleware.Components;

/// <summary>Turns unhandled exceptions into localized problem details.</summary>
/// <remarks>Gerardo Palacin</remarks>
public class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger,
    IProblemDetailsService problemDetailsService,
    IStringLocalizer<ErrorMessages> errorLocalizer,
    IStringLocalizer<CommonMessages> commonLocalizer) : IExceptionHandler
{
    /// <inheritdoc />
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception,
        CancellationToken cancellationToken)
    {
        logger.LogError(exception, "Unhandled exception");
        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = commonLocalizer["InternalServerError"],
                Detail = errorLocalizer["GenericError"],
                Instance = httpContext.Request.Path
            }
        });
    }
}

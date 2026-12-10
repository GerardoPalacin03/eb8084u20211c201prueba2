using Microsoft.AspNetCore.Mvc.ApplicationModels;
using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Infrastructure.Interfaces.AspNetCore.Configuration.Extensions;

namespace LuzDelSur.GridOperations.u20211c201prueba2.Shared.Infrastructure.Interfaces.AspNetCore.Configuration;

/// <summary>Writes controller route names in kebab-case.</summary>
/// <remarks>Gerardo Palacin</remarks>
public class KebabCaseRouteNamingConvention : IControllerModelConvention
{
    /// <inheritdoc />
    public void Apply(ControllerModel controller)
    {
        foreach (var selector in controller.Selectors.Concat(controller.Actions.SelectMany(action => action.Selectors)))
        {
            var route = selector.AttributeRouteModel;
            if (route?.Template is null) continue;
            route.Template = route.Template.Replace("[controller]", controller.ControllerName.ToKebabCase());
        }
    }
}

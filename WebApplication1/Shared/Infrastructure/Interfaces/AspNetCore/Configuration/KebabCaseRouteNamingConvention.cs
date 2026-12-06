using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Portchain.BerthManagement.Platform.u20241f027.Shared.Infrastructure.Interfaces.AspNetCore.Configuration.Extensions;

namespace Portchain.BerthManagement.Platform.u20241f027.Shared.Infrastructure.Interfaces.AspNetCore.Configuration;

/// <summary>
/// ASP.NET Core convention converting controller route templates to lowercase kebab-case.
/// </summary>
/// <remarks>César Alejandro Alca Morán</remarks>
public class KebabCaseRouteNamingConvention : IControllerModelConvention
{
    private static AttributeRouteModel? ReplaceControllerTemplate(SelectorModel selector, string name) =>
        selector.AttributeRouteModel != null
            ? new AttributeRouteModel
            {
                Template = selector.AttributeRouteModel.Template?.Replace("[controller]", name.ToKebabCase())
            }
            : null;

    /// <summary>Applies kebab-case transformation to controller and action routes.</summary>
    /// <param name="controller">Controller model being configured.</param>
    public void Apply(ControllerModel controller)
    {
        foreach (var selector in controller.Selectors)
            selector.AttributeRouteModel = ReplaceControllerTemplate(selector, controller.ControllerName);

        foreach (var selector in controller.Actions.SelectMany(a => a.Selectors))
            selector.AttributeRouteModel = ReplaceControllerTemplate(selector, controller.ControllerName);
    }
}

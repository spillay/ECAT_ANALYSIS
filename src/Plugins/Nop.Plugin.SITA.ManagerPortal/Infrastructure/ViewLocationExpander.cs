using Microsoft.AspNetCore.Mvc.Razor;
using System.Collections.Generic;
using System.Linq;

namespace Nop.Plugin.SITA.ManagerPortal.Infrastructure
{
    public class ViewLocationExpander : IViewLocationExpander
    {
        public void PopulateValues(ViewLocationExpanderContext context)
        {
        }

        public IEnumerable<string> ExpandViewLocations(ViewLocationExpanderContext context, IEnumerable<string> viewLocations)
        {
            if (context.ControllerName == "ManagerPortal")
            {
                return new[]
{
            $"/Plugins/Nop.Plugin.SITA.ManagerPortal/Views/{{1}}/{{0}}.cshtml",
  $"/Plugins/SITA.ManagerPortal/Views/{{1}}/{{0}}.cshtml",
    $"/Plugins/Nop.Plugin.SITA.ManagerPortal/Views/Shared/{{0}}.cshtml",
            $"/Plugins/SITA.ManagerPortal/Views/Shared/{{0}}.cshtml"
     }.Concat(viewLocations);
            }

   return viewLocations;
        }
    }
}

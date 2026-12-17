using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Nop.Web.Framework.Mvc.Routing;

namespace Nop.Plugin.ThemeKit.LlmsTxt.Infrastructure;

/// <summary>
/// Maps the public /llms.txt and /llms-full.txt endpoints.
/// Registered before the generic {SeName} slug route so the files are never
/// swallowed by the SEO route.
/// </summary>
public class RouteProvider : IRouteProvider
{
    public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
    {
        endpointRouteBuilder.MapControllerRoute(
            name: "ThemeKitLlmsTxt",
            pattern: LlmsTxtDefaults.LlmsFileName,
            defaults: new { controller = "LlmsTxt", action = "Llms" });

        endpointRouteBuilder.MapControllerRoute(
            name: "ThemeKitLlmsTxtFull",
            pattern: LlmsTxtDefaults.LlmsFullFileName,
            defaults: new { controller = "LlmsTxt", action = "LlmsFull" });
    }

    public int Priority => 1000;
}

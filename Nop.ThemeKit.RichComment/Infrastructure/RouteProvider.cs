using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Nop.Web.Framework.Mvc.Routing;

namespace Nop.Plugin.ThemeKit.RichComment.Infrastructure;

/// <summary>
/// Maps the public AJAX endpoints used by the comment image uploader.
/// Registered before the generic {SeName} slug route.
/// </summary>
public class RouteProvider : IRouteProvider
{
    public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
    {
        endpointRouteBuilder.MapControllerRoute(
            name: "ThemeKitRichCommentUpload",
            pattern: RichCommentDefaults.UploadPath,
            defaults: new { controller = "RichCommentUpload", action = "Upload" });

        endpointRouteBuilder.MapControllerRoute(
            name: "ThemeKitRichCommentRemove",
            pattern: RichCommentDefaults.RemovePath,
            defaults: new { controller = "RichCommentUpload", action = "Remove" });
    }

    public int Priority => 1000;
}

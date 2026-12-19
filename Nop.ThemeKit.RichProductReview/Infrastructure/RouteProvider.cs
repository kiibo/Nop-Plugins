using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Nop.Web.Framework.Mvc.Routing;

namespace Nop.Plugin.ThemeKit.RichProductReview.Infrastructure;

/// <summary>
/// Maps the public AJAX endpoints used by the product review image uploader.
/// Registered before the generic {SeName} slug route.
/// </summary>
public class RouteProvider : IRouteProvider
{
    public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
    {
        endpointRouteBuilder.MapControllerRoute(
            name: "ThemeKitRichProductReviewUpload",
            pattern: RichProductReviewDefaults.UploadPath,
            defaults: new { controller = "RichProductReviewUpload", action = "Upload" });

        endpointRouteBuilder.MapControllerRoute(
            name: "ThemeKitRichProductReviewRemove",
            pattern: RichProductReviewDefaults.RemovePath,
            defaults: new { controller = "RichProductReviewUpload", action = "Remove" });
    }

    public int Priority => 1000;
}

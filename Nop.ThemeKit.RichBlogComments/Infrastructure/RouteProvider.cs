using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Nop.Web.Framework.Mvc.Routing;

namespace Nop.Plugin.ThemeKit.RichBlogComments.Infrastructure;

/// <summary>
/// Maps the public AJAX endpoints used by the blog comment image uploader.
/// Registered before the generic {SeName} slug route.
/// </summary>
public class RouteProvider : IRouteProvider
{
    public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
    {
        endpointRouteBuilder.MapControllerRoute(
            name: "ThemeKitRichBlogCommentUpload",
            pattern: RichBlogCommentDefaults.UploadPath,
            defaults: new { controller = "RichBlogCommentUpload", action = "Upload" });

        endpointRouteBuilder.MapControllerRoute(
            name: "ThemeKitRichBlogCommentRemove",
            pattern: RichBlogCommentDefaults.RemovePath,
            defaults: new { controller = "RichBlogCommentUpload", action = "Remove" });

        endpointRouteBuilder.MapControllerRoute(
            name: "ThemeKitRichBlogCommentReply",
            pattern: RichBlogCommentDefaults.ReplyPath,
            defaults: new { controller = "RichBlogCommentReply", action = "Reply" });
    }

    public int Priority => 1000;
}

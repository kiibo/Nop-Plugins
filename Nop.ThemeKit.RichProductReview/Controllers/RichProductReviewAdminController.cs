using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.ThemeKit.RichProductReview.Services;
using Nop.Services.Media;
using Nop.Services.Security;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.ThemeKit.RichProductReview.Controllers;

/// <summary>
/// Admin AJAX endpoints backing the "images" column of the Product reviews grid.
/// </summary>
[AuthorizeAdmin]
[Area(AreaNames.ADMIN)]
public class RichProductReviewAdminController : BasePluginController
{
    protected readonly IRichProductReviewService _richProductReviewService;
    protected readonly IPictureService _pictureService;

    public RichProductReviewAdminController(IRichProductReviewService richProductReviewService,
        IPictureService pictureService)
    {
        _richProductReviewService = richProductReviewService;
        _pictureService = pictureService;
    }

    /// <summary>
    /// Gets the pictures of the given product reviews.
    /// GET /Admin/RichProductReviewAdmin/Pictures?ids=1,2,3
    /// </summary>
    [HttpGet]
    [CheckPermission(StandardPermission.Catalog.PRODUCT_REVIEWS_VIEW)]
    public async Task<IActionResult> Pictures(string? ids)
    {
        var commentIds = (ids ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(id => int.TryParse(id, out var value) ? value : 0)
            .Where(id => id > 0)
            .Distinct()
            .Take(200)
            .ToList();

        var result = new Dictionary<string, object>();
        if (commentIds.Count > 0)
        {
            var rows = await _richProductReviewService.GetReviewPicturesAsync(commentIds);
            foreach (var group in rows.GroupBy(p => p.ProductReviewId))
            {
                var items = new List<object>();
                foreach (var row in group.OrderBy(p => p.Id))
                {
                    items.Add(new
                    {
                        thumbUrl = await _pictureService.GetPictureUrlAsync(row.PictureId, 48),
                        fullUrl = await _pictureService.GetPictureUrlAsync(row.PictureId, 0),
                        approved = row.IsApproved
                    });
                }

                result[group.Key.ToString()] = items;
            }
        }

        return Json(new { pictures = result });
    }
}

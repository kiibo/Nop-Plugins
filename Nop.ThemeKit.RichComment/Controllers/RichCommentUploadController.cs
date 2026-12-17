using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Plugin.ThemeKit.RichComment.Services;
using Nop.Services.Configuration;
using Nop.Services.Media;
using Nop.Web.Framework.Controllers;

namespace Nop.Plugin.ThemeKit.RichComment.Controllers;

/// <summary>
/// Public AJAX endpoints used by the comment image uploader.
/// </summary>
public class RichCommentUploadController : BasePluginController
{
    protected readonly ISettingService _settingService;
    protected readonly IRichCommentService _richCommentService;
    protected readonly IPictureService _pictureService;
    protected readonly IWorkContext _workContext;

    public RichCommentUploadController(ISettingService settingService,
        IRichCommentService richCommentService,
        IPictureService pictureService,
        IWorkContext workContext)
    {
        _settingService = settingService;
        _richCommentService = richCommentService;
        _pictureService = pictureService;
        _workContext = workContext;
    }

    [HttpPost]
    public async Task<IActionResult> Upload(int commentType, IFormFile? file)
    {
        var settings = await _settingService.LoadSettingAsync<RichCommentSettings>();
        if (!settings.Enabled || !IsSurfaceEnabled(settings, commentType))
            return Json(new { success = false, message = "Image upload is disabled." });

        try
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            var row = await _richCommentService.AddPendingPictureAsync(customer.Id, commentType, file!);

            var thumbUrl = await _pictureService.GetPictureUrlAsync(row.PictureId, Math.Max(0, settings.ThumbSize));
            var fullUrl = await _pictureService.GetPictureUrlAsync(row.PictureId, Math.Max(0, settings.FullSize));

            return Json(new { success = true, id = row.Id, thumbUrl, fullUrl });
        }
        catch (RichCommentException ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Remove(int id)
    {
        var customer = await _workContext.GetCurrentCustomerAsync();
        var row = await _richCommentService.GetPictureRowByIdAsync(id);

        //only own, still-pending pictures may be removed from the storefront
        if (row == null || row.CustomerId != customer.Id || row.CommentId != 0)
            return Json(new { success = false });

        await _richCommentService.DeletePictureAsync(row);
        return Json(new { success = true });
    }

    protected static bool IsSurfaceEnabled(RichCommentSettings settings, int commentType) =>
        commentType == (int)RichCommentCommentType.ProductReview ? settings.EnableProductReviewImages
        : commentType == (int)RichCommentCommentType.BlogComment ? settings.EnableBlogCommentImages
        : false;
}

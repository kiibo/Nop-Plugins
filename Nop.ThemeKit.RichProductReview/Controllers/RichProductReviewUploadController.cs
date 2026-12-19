using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Plugin.ThemeKit.RichProductReview.Services;
using Nop.Services.Configuration;
using Nop.Services.Media;
using Nop.Web.Framework.Controllers;

namespace Nop.Plugin.ThemeKit.RichProductReview.Controllers;

/// <summary>
/// Public AJAX endpoints used by the product review image uploader.
/// </summary>
public class RichProductReviewUploadController : BasePluginController
{
    protected readonly ISettingService _settingService;
    protected readonly IRichProductReviewService _richProductReviewService;
    protected readonly IPictureService _pictureService;
    protected readonly IWorkContext _workContext;

    public RichProductReviewUploadController(ISettingService settingService,
        IRichProductReviewService richProductReviewService,
        IPictureService pictureService,
        IWorkContext workContext)
    {
        _settingService = settingService;
        _richProductReviewService = richProductReviewService;
        _pictureService = pictureService;
        _workContext = workContext;
    }

    [HttpPost]
    public async Task<IActionResult> Upload(IFormFile? file)
    {
        var settings = await _settingService.LoadSettingAsync<RichProductReviewSettings>();
        if (!settings.Enabled)
            return Json(new { success = false, message = "Image upload is disabled." });

        try
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            var row = await _richProductReviewService.AddPendingPictureAsync(customer.Id, file!);

            var thumbUrl = await _pictureService.GetPictureUrlAsync(row.PictureId, Math.Max(0, settings.ThumbSize));
            var fullUrl = await _pictureService.GetPictureUrlAsync(row.PictureId, Math.Max(0, settings.FullSize));

            return Json(new { success = true, id = row.Id, thumbUrl, fullUrl });
        }
        catch (RichProductReviewException ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Remove(int id)
    {
        var customer = await _workContext.GetCurrentCustomerAsync();
        var row = await _richProductReviewService.GetPictureRowByIdAsync(id);

        //only own, still-pending pictures may be removed from the storefront
        if (row == null || row.CustomerId != customer.Id || row.ProductReviewId != 0)
            return Json(new { success = false });

        await _richProductReviewService.DeletePictureAsync(row);
        return Json(new { success = true });
    }
}

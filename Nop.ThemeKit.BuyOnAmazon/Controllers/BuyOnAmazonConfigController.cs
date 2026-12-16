using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.ThemeKit.BuyOnAmazon.Models;
using Nop.Plugin.ThemeKit.BuyOnAmazon.Services;
using Nop.Services.Catalog;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Media;
using Nop.Services.Messages;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.ThemeKit.BuyOnAmazon.Controllers;

[AuthorizeAdmin]
[Area(AreaNames.ADMIN)]
public class BuyOnAmazonConfigController : BasePluginController
{
    private readonly ISettingService _settingService;
    private readonly ILocalizationService _localizationService;
    private readonly INotificationService _notificationService;
    private readonly IAmazonLinkService _amazonLinkService;
    private readonly IProductService _productService;
    private readonly IPictureService _pictureService;

    public BuyOnAmazonConfigController(ISettingService settingService,
        ILocalizationService localizationService,
        INotificationService notificationService,
        IAmazonLinkService amazonLinkService,
        IProductService productService,
        IPictureService pictureService)
    {
        _settingService = settingService;
        _localizationService = localizationService;
        _notificationService = notificationService;
        _amazonLinkService = amazonLinkService;
        _productService = productService;
        _pictureService = pictureService;
    }

    [HttpGet]
    public async Task<IActionResult> Configure()
    {
        await EnsureHintResourcesAsync();
        return View("~/Plugins/ThemeKit.BuyOnAmazon/Views/Configure.cshtml", await PrepareModelAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Configure(ConfigurationModel model)
    {
        var settings = await _settingService.LoadSettingAsync<BuyOnAmazonSettings>();
        settings.Enabled = model.Enabled;
        settings.ButtonText = string.IsNullOrWhiteSpace(model.ButtonText) ? "Buy on Amazon" : model.ButtonText.Trim();
        settings.ButtonBackgroundColor = IsColor(model.ButtonBackgroundColor) ? model.ButtonBackgroundColor.Trim() : "#FF9900";
        settings.ButtonTextColor = IsColor(model.ButtonTextColor) ? model.ButtonTextColor.Trim() : "#111111";
        settings.OpenInNewTab = model.OpenInNewTab;
        settings.BorderRadius = Math.Max(0, Math.Min(40, model.BorderRadius));
        settings.ShowOnAllProducts = model.ShowOnAllProducts;
        settings.GlobalLinkUrl = (model.GlobalLinkUrl ?? string.Empty).Trim();

        await _settingService.SaveSettingAsync(settings);
        _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Plugins.Saved"));
        return RedirectToAction("Configure");
    }

    /// <summary>Inline save from the Individual product links table.</summary>
    [HttpPost]
    public async Task<IActionResult> UpdateLink(int productId, string url)
    {
        await _amazonLinkService.SaveUrlAsync(productId, url);
        _notificationService.SuccessNotification("Link saved");
        return RedirectToAction("Configure");
    }

    /// <summary>Remove an individual link (button hides again unless global fallback applies).</summary>
    [HttpGet]
    public async Task<IActionResult> DeleteLink(int productId)
    {
        await _amazonLinkService.SaveUrlAsync(productId, string.Empty);
        _notificationService.SuccessNotification("Link removed");
        return RedirectToAction("Configure");
    }

    [NonAction]
    private async Task<ConfigurationModel> PrepareModelAsync()
    {
        var settings = await _settingService.LoadSettingAsync<BuyOnAmazonSettings>();
        var model = new ConfigurationModel
        {
            Enabled = settings.Enabled,
            ButtonText = settings.ButtonText,
            ButtonBackgroundColor = settings.ButtonBackgroundColor,
            ButtonTextColor = settings.ButtonTextColor,
            OpenInNewTab = settings.OpenInNewTab,
            BorderRadius = settings.BorderRadius,
            ShowOnAllProducts = settings.ShowOnAllProducts,
            GlobalLinkUrl = settings.GlobalLinkUrl
        };

        foreach (var link in await _amazonLinkService.GetAllAsync())
        {
            var product = await _productService.GetProductByIdAsync(link.ProductId);
            if (product == null)
                continue;

            var pictures = await _productService.GetProductPicturesByProductIdAsync(product.Id);
            var pictureUrl = string.Empty;
            if (pictures.Count > 0)
            {
                pictureUrl = await _pictureService.GetPictureUrlAsync(pictures[0].PictureId);
            }

            model.Links.Add(new IndividualLinkModel
            {
                ProductId = product.Id,
                ProductName = product.Name,
                PictureUrl = pictureUrl,
                Url = link.Url
            });
        }

        return model;
    }

    private static bool IsColor(string? value) =>
        !string.IsNullOrWhiteSpace(value)
        && System.Text.RegularExpressions.Regex.IsMatch(value.Trim(), "^#([0-9a-fA-F]{3}|[0-9a-fA-F]{6})$");

    /// <summary>
    /// nop-native label + hint resources (the ? tooltip on admin labels).
    /// Idempotent — also covers upgrades where InstallAsync did not run again.
    /// </summary>
    [NonAction]
    public static async Task EnsureHintResourcesAsync(ILocalizationService localizationService)
    {
        var resources = new Dictionary<string, string>
        {
            ["Plugins.ThemeKit.BuyOnAmazon.Enabled"] = "Enabled",
            ["Plugins.ThemeKit.BuyOnAmazon.Enabled.Hint"] = "Master switch. When disabled, the button is hidden on every product page.",
            ["Plugins.ThemeKit.BuyOnAmazon.ButtonText"] = "Button text",
            ["Plugins.ThemeKit.BuyOnAmazon.ButtonText.Hint"] = "Button caption shown on the product page, e.g. \"Buy on Amazon\", \"Order on Amazon\", \"Get it on Amazon\".",
            ["Plugins.ThemeKit.BuyOnAmazon.ButtonBackgroundColor"] = "Button background colour",
            ["Plugins.ThemeKit.BuyOnAmazon.ButtonBackgroundColor.Hint"] = "Button background colour — pick a preset swatch or type any hex colour (#RGB or #RRGGBB).",
            ["Plugins.ThemeKit.BuyOnAmazon.ButtonTextColor"] = "Button text colour",
            ["Plugins.ThemeKit.BuyOnAmazon.ButtonTextColor.Hint"] = "Colour of the button label text.",
            ["Plugins.ThemeKit.BuyOnAmazon.BorderRadius"] = "Corner radius (px)",
            ["Plugins.ThemeKit.BuyOnAmazon.BorderRadius.Hint"] = "Button corner radius in px. 0 = square corners, 999 = fully rounded pill shape.",
            ["Plugins.ThemeKit.BuyOnAmazon.OpenInNewTab"] = "Open in a new tab",
            ["Plugins.ThemeKit.BuyOnAmazon.OpenInNewTab.Hint"] = "Open the Amazon link in a new browser tab (recommended — keeps the shop tab open).",
            ["Plugins.ThemeKit.BuyOnAmazon.ShowOnAllProducts"] = "Show on all products",
            ["Plugins.ThemeKit.BuyOnAmazon.ShowOnAllProducts.Hint"] = "Show the button on every product. Products without an individual link fall back to the Global link URL. If unchecked, only products with their own link show the button.",
            ["Plugins.ThemeKit.BuyOnAmazon.GlobalLinkUrl"] = "Global link URL",
            ["Plugins.ThemeKit.BuyOnAmazon.GlobalLinkUrl.Hint"] = "Fallback link used when \"Show on all products\" is checked and a product has no individual link — e.g. your Amazon storefront or search results page."
        };
        await localizationService.AddOrUpdateLocaleResourceAsync(resources);
    }

    private async Task EnsureHintResourcesAsync() =>
        await EnsureHintResourcesAsync(_localizationService);
}

using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.ThemeKit.BuyOnAmazon.Services;
using Nop.Services.Configuration;
using Nop.Web.Framework.Components;

namespace Nop.Plugin.ThemeKit.BuyOnAmazon.Components;

/// <summary>
/// Storefront: renders the Buy on Amazon button in the product add-to-cart area and
/// moves it directly after the PayPal button container (theme-agnostic).
/// Hidden completely when the product has no link.
/// </summary>
public class AmazonButtonViewComponent : NopViewComponent
{
    private readonly IAmazonLinkService _amazonLinkService;
    private readonly ISettingService _settingService;

    public AmazonButtonViewComponent(IAmazonLinkService amazonLinkService,
        ISettingService settingService)
    {
        _amazonLinkService = amazonLinkService;
        _settingService = settingService;
    }

    public async Task<IViewComponentResult> InvokeAsync(string widgetZone, object? additionalData)
    {
        var settings = await _settingService.LoadSettingAsync<BuyOnAmazonSettings>();
        if (!settings.Enabled)
            return Content("");

        var productId = ResolveProductId(additionalData);
        if (productId <= 0)
            return Content("");

        // individual link wins; global fallback when "Show on all products" is on
        var url = await _amazonLinkService.GetUrlAsync(productId);
        if (string.IsNullOrWhiteSpace(url))
        {
            if (!settings.ShowOnAllProducts || string.IsNullOrWhiteSpace(settings.GlobalLinkUrl))
                return Content("");
            url = settings.GlobalLinkUrl.Trim();
        }

        var model = new AmazonButtonModel
        {
            Url = url,
            Text = string.IsNullOrWhiteSpace(settings.ButtonText) ? "Buy on Amazon" : settings.ButtonText,
            BackgroundColor = NormalizeColor(settings.ButtonBackgroundColor, "#FF9900"),
            TextColor = NormalizeColor(settings.ButtonTextColor, "#111111"),
            OpenInNewTab = settings.OpenInNewTab,
            BorderRadius = Math.Max(0, Math.Min(40, settings.BorderRadius))
        };

        return View("~/Plugins/ThemeKit.BuyOnAmazon/Views/PublicButton.cshtml", model);
    }

    protected virtual int ResolveProductId(object? additionalData)
    {
        if (additionalData == null)
            return 0;

        // depending on the zone the payload is ProductDetailsModel (Id),
        // AddToCartModel (ProductId) or ProductModel (Id)
        foreach (var name in new[] { "Id", "ProductId" })
        {
            var prop = additionalData.GetType().GetProperty(name);
            if (prop?.GetValue(additionalData) is int id && id > 0)
                return id;
        }

        return 0;
    }

    protected static string NormalizeColor(string? color, string fallback)
    {
        color = (color ?? string.Empty).Trim();
        return System.Text.RegularExpressions.Regex.IsMatch(color, "^#([0-9a-fA-F]{3}|[0-9a-fA-F]{6})$")
            ? color
            : fallback;
    }
}

public class AmazonButtonModel
{
    public string Url { get; set; } = string.Empty;
    public string Text { get; set; } = "Buy on Amazon";
    public string BackgroundColor { get; set; } = "#FF9900";
    public string TextColor { get; set; } = "#111111";
    public bool OpenInNewTab { get; set; }
    public int BorderRadius { get; set; } = 999;
}

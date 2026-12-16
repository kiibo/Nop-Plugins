using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.ThemeKit.BuyOnAmazon.Services;
using Nop.Web.Framework.Components;

namespace Nop.Plugin.ThemeKit.BuyOnAmazon.Components;

/// <summary>Admin: the "Buy on Amazon" panel inside the native product edit form.</summary>
public class ProductAmazonPanelViewComponent : NopViewComponent
{
    private readonly IAmazonLinkService _amazonLinkService;

    public ProductAmazonPanelViewComponent(IAmazonLinkService amazonLinkService)
    {
        _amazonLinkService = amazonLinkService;
    }

    public async Task<IViewComponentResult> InvokeAsync(string widgetZone, object? additionalData)
    {
        var productId = 0;
        if (additionalData != null)
        {
            var prop = additionalData.GetType().GetProperty("Id");
            if (prop?.GetValue(additionalData) is int id)
                productId = id;
        }

        var model = new ProductAmazonPanelModel
        {
            ProductId = productId,
            Url = productId > 0 ? await _amazonLinkService.GetUrlAsync(productId) : string.Empty
        };

        return View("~/Plugins/ThemeKit.BuyOnAmazon/Views/ProductPanel.cshtml", model);
    }
}

public class ProductAmazonPanelModel
{
    public int ProductId { get; set; }
    public string Url { get; set; } = string.Empty;
}

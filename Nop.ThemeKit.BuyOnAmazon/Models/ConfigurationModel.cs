using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Plugin.ThemeKit.BuyOnAmazon.Models;

public class ConfigurationModel
{
    [NopResourceDisplayName("Plugins.ThemeKit.BuyOnAmazon.Enabled")]
    public bool Enabled { get; set; } = true;

    [NopResourceDisplayName("Plugins.ThemeKit.BuyOnAmazon.ButtonText")]
    public string? ButtonText { get; set; } = "Buy on Amazon";

    [NopResourceDisplayName("Plugins.ThemeKit.BuyOnAmazon.ButtonBackgroundColor")]
    public string? ButtonBackgroundColor { get; set; } = "#FF9900";

    [NopResourceDisplayName("Plugins.ThemeKit.BuyOnAmazon.ButtonTextColor")]
    public string? ButtonTextColor { get; set; } = "#111111";

    [NopResourceDisplayName("Plugins.ThemeKit.BuyOnAmazon.OpenInNewTab")]
    public bool OpenInNewTab { get; set; } = true;

    [NopResourceDisplayName("Plugins.ThemeKit.BuyOnAmazon.BorderRadius")]
    public int BorderRadius { get; set; } = 999;

    [NopResourceDisplayName("Plugins.ThemeKit.BuyOnAmazon.ShowOnAllProducts")]
    public bool ShowOnAllProducts { get; set; }

    [NopResourceDisplayName("Plugins.ThemeKit.BuyOnAmazon.GlobalLinkUrl")]
    public string? GlobalLinkUrl { get; set; } = string.Empty;

    public List<IndividualLinkModel> Links { get; set; } = new();
}

/// <summary>One row of the "Individual product links" table.</summary>
public class IndividualLinkModel
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string PictureUrl { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
}

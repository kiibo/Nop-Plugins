using Nop.Core;
using Nop.Core.Configuration;

namespace Nop.Plugin.ThemeKit.BuyOnAmazon;

public class BuyOnAmazonSettings : ISettings
{
    public bool Enabled { get; set; } = true;

    /// <summary>Button caption, e.g. "Buy on Amazon".</summary>
    public string ButtonText { get; set; } = "Buy on Amazon";

    /// <summary>Button background colour (hex).</summary>
    public string ButtonBackgroundColor { get; set; } = "#FF9900";

    /// <summary>Button label colour (hex).</summary>
    public string ButtonTextColor { get; set; } = "#111111";

    /// <summary>Open the link in a new tab.</summary>
    public bool OpenInNewTab { get; set; } = true;

    /// <summary>Button corner radius in px.</summary>
    public int BorderRadius { get; set; } = 999;

    /// <summary>Show the button on ALL products, falling back to the global link when a product has no individual link.</summary>
    public bool ShowOnAllProducts { get; set; } = false;

    /// <summary>Fallback link used when ShowOnAllProducts is on and the product has no individual link.</summary>
    public string GlobalLinkUrl { get; set; } = string.Empty;
}

public static class BuyOnAmazonDefaults
{
    public const string SystemName = "ThemeKit.BuyOnAmazon";
    public const string FolderName = "ThemeKit.BuyOnAmazon";
    public const string CachePrefix = "themetkit.buyonamazon";

    /// <summary>Form field carrying the per-product URL on the native product edit form.</summary>
    public const string AmazonUrlField = "tk-amazon-url";
}

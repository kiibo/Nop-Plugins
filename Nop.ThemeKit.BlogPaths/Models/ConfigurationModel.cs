using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Plugin.ThemeKit.BlogPaths.Models;

public class ConfigurationModel
{
    [NopResourceDisplayName("Plugins.ThemeKit.BlogPaths.Enabled")]
    public bool Enabled { get; set; } = true;

    [NopResourceDisplayName("Plugins.ThemeKit.BlogPaths.BlogPrefix")]
    public string? BlogPrefix { get; set; }

    [NopResourceDisplayName("Plugins.ThemeKit.BlogPaths.RedirectOldUrls")]
    public bool RedirectOldUrls { get; set; } = true;

    /// <summary>Example URL shown on the config page (read only).</summary>
    public string ExampleUrl { get; set; } = string.Empty;
}

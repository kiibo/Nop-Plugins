using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Plugin.ThemeKit.LlmsTxt.Models;

public class ConfigurationModel
{
    [NopResourceDisplayName("Plugins.ThemeKit.LlmsTxt.Enabled")]
    public bool Enabled { get; set; } = true;

    [NopResourceDisplayName("Plugins.ThemeKit.LlmsTxt.ShowFooterLinks")]
    public bool ShowFooterLinks { get; set; } = true;

    [NopResourceDisplayName("Plugins.ThemeKit.LlmsTxt.FooterLinkText")]
    public string? FooterLinkText { get; set; }

    [NopResourceDisplayName("Plugins.ThemeKit.LlmsTxt.ShowHeadLinks")]
    public bool ShowHeadLinks { get; set; } = true;

    [NopResourceDisplayName("Plugins.ThemeKit.LlmsTxt.IncludePages")]
    public bool IncludePages { get; set; } = true;

    [NopResourceDisplayName("Plugins.ThemeKit.LlmsTxt.IncludeCategories")]
    public bool IncludeCategories { get; set; } = true;

    [NopResourceDisplayName("Plugins.ThemeKit.LlmsTxt.IncludeBrands")]
    public bool IncludeBrands { get; set; } = true;

    [NopResourceDisplayName("Plugins.ThemeKit.LlmsTxt.IncludeProducts")]
    public bool IncludeProducts { get; set; } = true;

    [NopResourceDisplayName("Plugins.ThemeKit.LlmsTxt.IncludeBlogPosts")]
    public bool IncludeBlogPosts { get; set; } = true;

    [NopResourceDisplayName("Plugins.ThemeKit.LlmsTxt.MaxItemsPerSection")]
    public int MaxItemsPerSection { get; set; } = 200;

    [NopResourceDisplayName("Plugins.ThemeKit.LlmsTxt.SummaryLength")]
    public int SummaryLength { get; set; } = 300;

    [NopResourceDisplayName("Plugins.ThemeKit.LlmsTxt.CacheMinutes")]
    public int CacheMinutes { get; set; } = 30;

    [NopResourceDisplayName("Plugins.ThemeKit.LlmsTxt.SiteSummary")]
    public string? SiteSummary { get; set; }

    /// <summary>Read-only preview of the currently generated llms.txt.</summary>
    public string LlmsPreview { get; set; } = string.Empty;

    /// <summary>Read-only preview of the currently generated llms-full.txt.</summary>
    public string LlmsFullPreview { get; set; } = string.Empty;
}

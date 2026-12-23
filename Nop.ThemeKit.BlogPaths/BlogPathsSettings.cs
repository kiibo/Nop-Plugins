using Nop.Core.Configuration;

namespace Nop.Plugin.ThemeKit.BlogPaths;

public class BlogPathsSettings : ISettings
{
    /// <summary>Master switch. When disabled, blog posts keep the default flat URLs.</summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// URL path segment in front of the blog post slug, e.g. "blog" for /blog/my-post.
    /// Letters, digits and dashes only; changing it requires an application restart.
    /// </summary>
    public string BlogPrefix { get; set; } = "blog";

    /// <summary>
    /// Permanently redirect (301) the old flat URLs (/{slug}) to /{prefix}/{slug}
    /// so search engines transfer the existing rankings to the new URLs.
    /// </summary>
    public bool RedirectOldUrls { get; set; } = true;
}

public static class BlogPathsDefaults
{
    public const string SystemName = "ThemeKit.BlogPaths";
    public const string FolderName = "ThemeKit.BlogPaths";
    public const string DefaultPrefix = "blog";
    public const string PrefixPattern = "^[a-z0-9][a-z0-9-]{0,18}[a-z0-9]$";

    /// <summary>Locale resource prefix.</summary>
    public const string ResourcesPrefix = "Plugins.ThemeKit.BlogPaths";
}

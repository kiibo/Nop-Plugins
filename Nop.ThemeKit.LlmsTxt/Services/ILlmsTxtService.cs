namespace Nop.Plugin.ThemeKit.LlmsTxt.Services;

/// <summary>
/// Builds and caches the llms.txt / llms-full.txt documents from the store content.
/// </summary>
public interface ILlmsTxtService
{
    /// <summary>Concise file (link index with short descriptions) per llmstxt.org.</summary>
    Task<string> GetLlmsTxtAsync();

    /// <summary>Full file (complete content of every included page) per llmstxt.org.</summary>
    Task<string> GetLlmsFullTxtAsync();

    /// <summary>Drops the cached documents so they are rebuilt from current content on the next request.</summary>
    Task ClearCacheAsync();
}

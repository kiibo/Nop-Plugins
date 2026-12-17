namespace Nop.Plugin.ThemeKit.LlmsTxt.Models;

/// <summary>Shared model for the public footer link block and the head discovery tags.</summary>
public class FooterLinksModel
{
    public string Label { get; set; } = "AI-readable site info";
    public string LlmsUrl { get; set; } = "/llms.txt";
    public string LlmsFullUrl { get; set; } = "/llms-full.txt";
}

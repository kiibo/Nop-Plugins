using Nop.Core;

namespace Nop.Plugin.ThemeKit.Deals.Domain;

/// <summary>
/// Localized content of one deal for one language (nopCommerce locale pattern):
/// product name, description and buy button text. Missing values fall back to the
/// deal's base (entered) values on the storefront.
/// </summary>
public class DealLocale : BaseEntity
{
    public int DealId { get; set; }

    /// <summary>Language identifier the values below belong to.</summary>
    public int LanguageId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string BuyButtonText { get; set; } = string.Empty;
}

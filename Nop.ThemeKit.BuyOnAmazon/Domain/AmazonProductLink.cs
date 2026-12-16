using Nop.Core;

namespace Nop.Plugin.ThemeKit.BuyOnAmazon.Domain;

/// <summary>Per-product Amazon (or any external shop) redirect URL.</summary>
public class AmazonProductLink : BaseEntity
{
    public int ProductId { get; set; }

    public string Url { get; set; } = string.Empty;

    public DateTime UpdatedOnUtc { get; set; } = DateTime.UtcNow;
}

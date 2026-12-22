using Nop.Core;

namespace Nop.Plugin.ThemeKit.Deals.Domain;

/// <summary>
/// One tracked interaction with a deal page.
/// <para>
/// Rows are distinguished by the <see cref="Campaign"/> column:
/// <c>"page-view"</c> rows record a deal page visit (see <see cref="DealsDefaults.PageViewCampaign"/>),
/// every other value records a purchase link click (the campaign parameter of the outbound link,
/// or <c>"direct"</c>).
/// </para>
/// </summary>
public class DealClick : BaseEntity
{
    public int DealId { get; set; }

    public DateTime ClickedOnUtc { get; set; } = DateTime.UtcNow;

    /// <summary>HTTP referrer of the visit / click (empty for direct traffic).</summary>
    public string Referrer { get; set; } = string.Empty;

    /// <summary>"page-view" for page visits, otherwise the campaign of the purchase link click.</summary>
    public string Campaign { get; set; } = string.Empty;
}

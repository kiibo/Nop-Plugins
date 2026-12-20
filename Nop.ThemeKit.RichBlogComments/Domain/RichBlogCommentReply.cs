using Nop.Core;

namespace Nop.Plugin.ThemeKit.RichBlogComments.Domain;

/// <summary>
/// A reply to a blog comment (one level deep — replies are attached to the comment
/// itself, never to another reply). Either written by a store administrator
/// (<see cref="IsAdminReply"/>) or by a customer; customer replies are subject
/// to moderation (<see cref="IsApproved"/>).
/// </summary>
public class RichBlogCommentReply : BaseEntity
{
    /// <summary>The blog comment this reply belongs to.</summary>
    public int BlogCommentId { get; set; }

    /// <summary>Customer who wrote the reply (0 for store replies written in the admin area).</summary>
    public int CustomerId { get; set; }

    /// <summary>Display name of the reply author, stored at submission time.</summary>
    public string AuthorName { get; set; } = string.Empty;

    /// <summary>The reply text (plain text, rendered with the nop text formatter).</summary>
    public string ReplyText { get; set; } = string.Empty;

    /// <summary>A value indicating whether the reply was written by a store administrator.</summary>
    public bool IsAdminReply { get; set; }

    /// <summary>A value indicating whether the reply is approved and visible in the storefront.</summary>
    public bool IsApproved { get; set; }

    /// <summary>The date and time of instance creation.</summary>
    public DateTime CreatedOnUtc { get; set; }
}

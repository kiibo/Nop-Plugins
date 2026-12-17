using Nop.Core;

namespace Nop.Plugin.ThemeKit.RichComment.Domain;

/// <summary>
/// A picture attached to a comment (product review or blog comment).
/// CommentId = 0 means the picture is still pending (uploaded but the comment
/// has not been submitted yet); it is attached automatically when the comment
/// is created (see RichCommentConsumers).
/// </summary>
public class RichCommentPicture : BaseEntity
{
    /// <summary>Comment surface (see <see cref="RichCommentCommentType"/>): 0 = product review, 1 = blog comment.</summary>
    public int CommentType { get; set; }

    /// <summary>Comment identifier; 0 while pending.</summary>
    public int CommentId { get; set; }

    /// <summary>Customer who uploaded the picture (works for guests too — guest accounts have ids).</summary>
    public int CustomerId { get; set; }

    /// <summary>Picture identifier (nopCommerce <c>Picture</c> table — thumbnails handled by IPictureService).</summary>
    public int PictureId { get; set; }

    /// <summary>A value indicating whether the picture is approved by a store administrator.</summary>
    public bool IsApproved { get; set; }

    /// <summary>The date and time of instance creation.</summary>
    public DateTime CreatedOnUtc { get; set; }
}

using Nop.Core.Configuration;

namespace Nop.Plugin.ThemeKit.RichBlogComments;

public class RichBlogCommentSettings : ISettings
{
    /// <summary>Master switch. When disabled, neither upload nor picture display is rendered.</summary>
    public bool Enabled { get; set; } = true;

    /// <summary>Show uploaded pictures immediately without admin approval.</summary>
    public bool AutoApprove { get; set; } = true;

    /// <summary>Max images per comment.</summary>
    public int MaxImagesPerComment { get; set; } = 5;

    /// <summary>Max single image size in KB.</summary>
    public int MaxFileSizeKb { get; set; } = 2048;

    /// <summary>Comma-separated list of allowed file extensions.</summary>
    public string AllowedExtensions { get; set; } = "jpg,jpeg,png,gif,webp";

    /// <summary>Thumbnail (longest side) size in px used in the comment picture grid and admin column.</summary>
    public int ThumbSize { get; set; } = 200;

    /// <summary>Full-size (longest side) target in px used when an image is opened; 0 = original.</summary>
    public int FullSize { get; set; } = 1200;

    /// <summary>Allow customers to reply to blog comments (one level deep).</summary>
    public bool EnableCustomerReplies { get; set; } = true;

    /// <summary>Customer replies must be approved by a store administrator before they are visible.</summary>
    public bool RepliesRequireApproval { get; set; } = true;

    /// <summary>Max length of a reply in characters.</summary>
    public int MaxReplyLength { get; set; } = 1000;
}

public static class RichBlogCommentDefaults
{
    public const string SystemName = "ThemeKit.RichBlogComments";
    public const string FolderName = "ThemeKit.RichBlogComments";

    /// <summary>Physical table name for the picture link table.</summary>
    public const string PicturesTableName = "TK_RBC_CommentPicture";

    /// <summary>Physical table name for the reply table.</summary>
    public const string RepliesTableName = "TK_RBC_CommentReply";

    /// <summary>Upload endpoint (relative to the store root).</summary>
    public const string UploadPath = "richblogcomment/upload";

    /// <summary>Remove-pending endpoint (relative to the store root).</summary>
    public const string RemovePath = "richblogcomment/remove";

    /// <summary>Reply-to-comment endpoint (relative to the store root).</summary>
    public const string ReplyPath = "richblogcomment/reply";

    /// <summary>Admin AJAX endpoint returning the pictures of the comments shown in the grid.</summary>
    public const string AdminPicturesPath = "Admin/RichBlogCommentAdmin/Pictures";

    /// <summary>Pending images older than this are treated as stale and cleaned up.</summary>
    public const int PendingLifetimeHours = 24;

    /// <summary>Pictures are attached to the comment created within this window after upload.</summary>
    public const int AttachWindowHours = 2;
}

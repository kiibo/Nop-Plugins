using Nop.Core.Configuration;

namespace Nop.Plugin.ThemeKit.RichComment;

public class RichCommentSettings : ISettings
{
    /// <summary>Master switch. When disabled, neither upload nor picture display is rendered.</summary>
    public bool Enabled { get; set; } = true;

    /// <summary>Enable images on product reviews.</summary>
    public bool EnableProductReviewImages { get; set; } = true;

    /// <summary>Enable images on blog comments.</summary>
    public bool EnableBlogCommentImages { get; set; } = true;

    /// <summary>Show uploaded pictures immediately without admin approval.</summary>
    public bool AutoApprove { get; set; } = true;

    /// <summary>Max images per comment.</summary>
    public int MaxImagesPerComment { get; set; } = 5;

    /// <summary>Max single image size in KB.</summary>
    public int MaxFileSizeKb { get; set; } = 2048;

    /// <summary>Comma-separated list of allowed file extensions.</summary>
    public string AllowedExtensions { get; set; } = "jpg,jpeg,png,gif,webp";

    /// <summary>Thumbnail (longest side) size in px used in the comment picture grid.</summary>
    public int ThumbSize { get; set; } = 200;

    /// <summary>Full-size (longest side) target in px used when an image is opened; 0 = original.</summary>
    public int FullSize { get; set; } = 1200;
}

/// <summary>Comment surfaces supported by the plugin.</summary>
public enum RichCommentCommentType
{
    ProductReview = 0,
    BlogComment = 1
}

public static class RichCommentDefaults
{
    public const string SystemName = "ThemeKit.RichComment";
    public const string FolderName = "ThemeKit.RichComment";
    public const string CachePrefix = "themetkit.richcomment";

    /// <summary>Physical table name for the picture link table.</summary>
    public const string PicturesTableName = "TK_RC_CommentPicture";

    /// <summary>Upload endpoint (relative to the store root).</summary>
    public const string UploadPath = "richcomment/upload";

    /// <summary>Remove-pending endpoint (relative to the store root).</summary>
    public const string RemovePath = "richcomment/remove";

    /// <summary>Pending images older than this are treated as stale and cleaned up.</summary>
    public const int PendingLifetimeHours = 24;

    /// <summary>Pictures are attached to the comment created within this window after upload.</summary>
    public const int AttachWindowHours = 2;
}

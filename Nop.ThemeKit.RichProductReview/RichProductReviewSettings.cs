using Nop.Core.Configuration;

namespace Nop.Plugin.ThemeKit.RichProductReview;

public class RichProductReviewSettings : ISettings
{
    /// <summary>Master switch. When disabled, neither upload nor picture display is rendered.</summary>
    public bool Enabled { get; set; } = true;

    /// <summary>Show uploaded pictures immediately without admin approval.</summary>
    public bool AutoApprove { get; set; } = true;

    /// <summary>Max images per review.</summary>
    public int MaxImagesPerReview { get; set; } = 5;

    /// <summary>Max single image size in KB.</summary>
    public int MaxFileSizeKb { get; set; } = 2048;

    /// <summary>Comma-separated list of allowed file extensions.</summary>
    public string AllowedExtensions { get; set; } = "jpg,jpeg,png,gif,webp";

    /// <summary>Thumbnail (longest side) size in px used in the comment picture grid and admin column.</summary>
    public int ThumbSize { get; set; } = 200;

    /// <summary>Full-size (longest side) target in px used when an image is opened; 0 = original.</summary>
    public int FullSize { get; set; } = 1200;
}

public static class RichProductReviewDefaults
{
    public const string SystemName = "ThemeKit.RichProductReview";
    public const string FolderName = "ThemeKit.RichProductReview";

    /// <summary>Physical table name for the picture link table.</summary>
    public const string PicturesTableName = "TK_RPR_ReviewPicture";

    /// <summary>Upload endpoint (relative to the store root).</summary>
    public const string UploadPath = "richproductreview/upload";

    /// <summary>Remove-pending endpoint (relative to the store root).</summary>
    public const string RemovePath = "richproductreview/remove";

    /// <summary>Admin AJAX endpoint returning the pictures of the comments shown in the grid.</summary>
    public const string AdminPicturesPath = "Admin/RichProductReviewAdmin/Pictures";

    /// <summary>Pending images older than this are treated as stale and cleaned up.</summary>
    public const int PendingLifetimeHours = 24;

    /// <summary>Pictures are attached to the comment created within this window after upload.</summary>
    public const int AttachWindowHours = 2;
}

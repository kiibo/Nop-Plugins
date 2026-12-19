using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Plugin.ThemeKit.RichProductReview.Models;

public class ConfigurationModel
{
    [NopResourceDisplayName("Plugins.ThemeKit.RichProductReview.Enabled")]
    public bool Enabled { get; set; } = true;

    [NopResourceDisplayName("Plugins.ThemeKit.RichProductReview.AutoApprove")]
    public bool AutoApprove { get; set; } = true;

    [NopResourceDisplayName("Plugins.ThemeKit.RichProductReview.MaxImagesPerReview")]
    public int MaxImagesPerReview { get; set; } = 5;

    [NopResourceDisplayName("Plugins.ThemeKit.RichProductReview.MaxFileSizeKb")]
    public int MaxFileSizeKb { get; set; } = 2048;

    [NopResourceDisplayName("Plugins.ThemeKit.RichProductReview.AllowedExtensions")]
    public string? AllowedExtensions { get; set; }

    [NopResourceDisplayName("Plugins.ThemeKit.RichProductReview.ThumbSize")]
    public int ThumbSize { get; set; } = 200;

    [NopResourceDisplayName("Plugins.ThemeKit.RichProductReview.FullSize")]
    public int FullSize { get; set; } = 1200;

    public List<AdminPictureModel> RecentPictures { get; set; } = new();
}

/// <summary>One row of the admin moderation table.</summary>
public class AdminPictureModel
{
    public int Id { get; set; }
    public string ThumbUrl { get; set; } = string.Empty;
    public int ProductReviewId { get; set; }
    public int CustomerId { get; set; }
    public bool IsApproved { get; set; }
    public string CreatedOn { get; set; } = string.Empty;
}

/// <summary>Picture grid rendered inside a product review.</summary>
public class PicturesModel
{
    public List<PictureItemModel> Items { get; set; } = new();
}

public class PictureItemModel
{
    public string ThumbUrl { get; set; } = string.Empty;
    public string FullUrl { get; set; } = string.Empty;
}

/// <summary>Uploader widget injected into the product review form.</summary>
public class UploadModel
{
    public string UploadUrl { get; set; } = string.Empty;
    public string RemoveUrl { get; set; } = string.Empty;
    public int MaxImages { get; set; }
    public long MaxFileSizeBytes { get; set; }
    public string AllowedExtensions { get; set; } = string.Empty;
    public string Label { get; set; } = "Add pictures to your review";
}

/// <summary>Admin Product reviews grid: the injected "pictures" column.</summary>
public class AdminImagesColumnModel
{
    /// <summary>AJAX endpoint returning the pictures of the visible comments.</summary>
    public string PicturesUrl { get; set; } = string.Empty;

    /// <summary>Column header text.</summary>
    public string ImagesTitle { get; set; } = "Images";

    /// <summary>Localized header text of the review-text column, used to locate the insert position.</summary>
    public string AnchorTitle { get; set; } = "Review text";

    /// <summary>Size of the thumbnails rendered inside the column.</summary>
    public int ThumbSize { get; set; } = 48;

    /// <summary>Tooltip for pictures still waiting for approval.</summary>
    public string PendingTitle { get; set; } = "Not approved yet";
}

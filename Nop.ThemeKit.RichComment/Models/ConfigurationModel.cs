using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Plugin.ThemeKit.RichComment.Models;

public class ConfigurationModel
{
    [NopResourceDisplayName("Plugins.ThemeKit.RichComment.Enabled")]
    public bool Enabled { get; set; } = true;

    [NopResourceDisplayName("Plugins.ThemeKit.RichComment.EnableProductReviewImages")]
    public bool EnableProductReviewImages { get; set; } = true;

    [NopResourceDisplayName("Plugins.ThemeKit.RichComment.EnableBlogCommentImages")]
    public bool EnableBlogCommentImages { get; set; } = true;

    [NopResourceDisplayName("Plugins.ThemeKit.RichComment.AutoApprove")]
    public bool AutoApprove { get; set; } = true;

    [NopResourceDisplayName("Plugins.ThemeKit.RichComment.MaxImagesPerComment")]
    public int MaxImagesPerComment { get; set; } = 5;

    [NopResourceDisplayName("Plugins.ThemeKit.RichComment.MaxFileSizeKb")]
    public int MaxFileSizeKb { get; set; } = 2048;

    [NopResourceDisplayName("Plugins.ThemeKit.RichComment.AllowedExtensions")]
    public string? AllowedExtensions { get; set; }

    [NopResourceDisplayName("Plugins.ThemeKit.RichComment.ThumbSize")]
    public int ThumbSize { get; set; } = 200;

    [NopResourceDisplayName("Plugins.ThemeKit.RichComment.FullSize")]
    public int FullSize { get; set; } = 1200;

    public List<AdminPictureModel> RecentPictures { get; set; } = new();
}

/// <summary>One row of the admin moderation table.</summary>
public class AdminPictureModel
{
    public int Id { get; set; }
    public string ThumbUrl { get; set; } = string.Empty;
    public string CommentType { get; set; } = string.Empty;
    public int CommentId { get; set; }
    public int CustomerId { get; set; }
    public bool IsApproved { get; set; }
    public string CreatedOn { get; set; } = string.Empty;
}

/// <summary>Picture grid rendered inside a comment.</summary>
public class PicturesModel
{
    public List<PictureItemModel> Items { get; set; } = new();
}

public class PictureItemModel
{
    public string ThumbUrl { get; set; } = string.Empty;
    public string FullUrl { get; set; } = string.Empty;
}

/// <summary>Uploader widget injected into the comment form.</summary>
public class UploadModel
{
    public int CommentType { get; set; }
    public string UploadUrl { get; set; } = string.Empty;
    public string RemoveUrl { get; set; } = string.Empty;
    public int MaxImages { get; set; }
    public long MaxFileSizeBytes { get; set; }
    public string AllowedExtensions { get; set; } = string.Empty;
    public string Label { get; set; } = "Add pictures";
}

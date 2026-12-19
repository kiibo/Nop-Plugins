using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Plugin.ThemeKit.RichBlogComments.Models;

public class ConfigurationModel
{
    [NopResourceDisplayName("Plugins.ThemeKit.RichBlogComments.Enabled")]
    public bool Enabled { get; set; } = true;

    [NopResourceDisplayName("Plugins.ThemeKit.RichBlogComments.AutoApprove")]
    public bool AutoApprove { get; set; } = true;

    [NopResourceDisplayName("Plugins.ThemeKit.RichBlogComments.MaxImagesPerComment")]
    public int MaxImagesPerComment { get; set; } = 5;

    [NopResourceDisplayName("Plugins.ThemeKit.RichBlogComments.MaxFileSizeKb")]
    public int MaxFileSizeKb { get; set; } = 2048;

    [NopResourceDisplayName("Plugins.ThemeKit.RichBlogComments.AllowedExtensions")]
    public string? AllowedExtensions { get; set; }

    [NopResourceDisplayName("Plugins.ThemeKit.RichBlogComments.ThumbSize")]
    public int ThumbSize { get; set; } = 200;

    [NopResourceDisplayName("Plugins.ThemeKit.RichBlogComments.FullSize")]
    public int FullSize { get; set; } = 1200;

    public List<AdminPictureModel> RecentPictures { get; set; } = new();
}

/// <summary>One row of the admin moderation table.</summary>
public class AdminPictureModel
{
    public int Id { get; set; }
    public string ThumbUrl { get; set; } = string.Empty;
    public int BlogCommentId { get; set; }
    public int CustomerId { get; set; }
    public bool IsApproved { get; set; }
    public string CreatedOn { get; set; } = string.Empty;
}

/// <summary>Picture grid rendered inside a blog comment.</summary>
public class PicturesModel
{
    public List<PictureItemModel> Items { get; set; } = new();
}

public class PictureItemModel
{
    public string ThumbUrl { get; set; } = string.Empty;
    public string FullUrl { get; set; } = string.Empty;
}

/// <summary>Uploader widget injected into the blog comment form.</summary>
public class UploadModel
{
    public string UploadUrl { get; set; } = string.Empty;
    public string RemoveUrl { get; set; } = string.Empty;
    public int MaxImages { get; set; }
    public long MaxFileSizeBytes { get; set; }
    public string AllowedExtensions { get; set; } = string.Empty;
    public string Label { get; set; } = "Add pictures to your comment";
}

/// <summary>Admin Blog comments grid: the injected "pictures" column.</summary>
public class AdminImagesColumnModel
{
    /// <summary>AJAX endpoint returning the pictures of the visible comments.</summary>
    public string PicturesUrl { get; set; } = string.Empty;

    /// <summary>Column header text.</summary>
    public string ImagesTitle { get; set; } = "Images";

    /// <summary>Size of the thumbnails rendered inside the column.</summary>
    public int ThumbSize { get; set; } = 48;

    /// <summary>Tooltip for pictures still waiting for approval.</summary>
    public string PendingTitle { get; set; } = "Not approved yet";
}

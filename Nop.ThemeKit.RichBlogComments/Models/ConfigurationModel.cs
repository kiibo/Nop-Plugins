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

    [NopResourceDisplayName("Plugins.ThemeKit.RichBlogComments.EnableCustomerReplies")]
    public bool EnableCustomerReplies { get; set; } = true;

    [NopResourceDisplayName("Plugins.ThemeKit.RichBlogComments.RepliesRequireApproval")]
    public bool RepliesRequireApproval { get; set; } = true;

    [NopResourceDisplayName("Plugins.ThemeKit.RichBlogComments.MaxReplyLength")]
    public int MaxReplyLength { get; set; } = 1000;

    public List<AdminPictureModel> RecentPictures { get; set; } = new();

    public List<AdminReplyModel> RecentReplies { get; set; } = new();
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
    /// <summary>The blog comment this block belongs to (used by the reply form).</summary>
    public int CommentId { get; set; }

    public List<PictureItemModel> Items { get; set; } = new();

    /// <summary>Approved replies of the comment (admin + customer).</summary>
    public List<ReplyItemModel> Replies { get; set; } = new();

    /// <summary>Whether the current visitor may reply to this comment.</summary>
    public bool CanReply { get; set; }

    /// <summary>AJAX endpoint used to submit a reply to a comment.</summary>
    public string ReplyUrl { get; set; } = string.Empty;

    /// <summary>Max length of a reply in characters.</summary>
    public int MaxReplyLength { get; set; } = 1000;

    /// <summary>Whether a captcha has to be solved before submitting a reply.</summary>
    public bool ShowCaptcha { get; set; }
}

public class PictureItemModel
{
    public string ThumbUrl { get; set; } = string.Empty;
    public string FullUrl { get; set; } = string.Empty;
}

/// <summary>One reply rendered under a blog comment.</summary>
public class ReplyItemModel
{
    public int Id { get; set; }
    public bool IsAdminReply { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public string ReplyTextHtml { get; set; } = string.Empty;
    public string CreatedOn { get; set; } = string.Empty;
}

/// <summary>One row of the admin reply moderation table.</summary>
public class AdminReplyModel
{
    public int Id { get; set; }
    public int BlogCommentId { get; set; }
    public bool IsAdminReply { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public string ReplyText { get; set; } = string.Empty;
    public bool IsApproved { get; set; }
    public string CreatedOn { get; set; } = string.Empty;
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

    /// <summary>AJAX endpoint used to submit a reply to a comment.</summary>
    public string ReplyUrl { get; set; } = string.Empty;

    /// <summary>Whether the shared reply form should be rendered.</summary>
    public bool ShowReplyForm { get; set; }

    /// <summary>Max length of a reply in characters.</summary>
    public int MaxReplyLength { get; set; } = 1000;

    /// <summary>Whether a captcha has to be solved before submitting a reply.</summary>
    public bool ShowCaptcha { get; set; }
}

/// <summary>Admin Blog comments grid: the injected "pictures" column.</summary>
public class AdminImagesColumnModel
{
    /// <summary>AJAX endpoint returning the pictures of the visible comments.</summary>
    public string PicturesUrl { get; set; } = string.Empty;

    /// <summary>Admin AJAX endpoint writing a store reply.</summary>
    public string ReplyUrl { get; set; } = string.Empty;

    /// <summary>Admin AJAX endpoint approving / hiding a reply.</summary>
    public string ApproveReplyUrl { get; set; } = string.Empty;

    /// <summary>Admin AJAX endpoint deleting a reply.</summary>
    public string DeleteReplyUrl { get; set; } = string.Empty;

    /// <summary>Column header text.</summary>
    public string ImagesTitle { get; set; } = "Images";

    /// <summary>Localized header text of the comment column, used to locate the insert position.</summary>
    public string AnchorTitle { get; set; } = "Comment";

    /// <summary>Size of the thumbnails rendered inside the column.</summary>
    public int ThumbSize { get; set; } = 48;

    /// <summary>Tooltip for pictures still waiting for approval.</summary>
    public string PendingTitle { get; set; } = "Not approved yet";
}

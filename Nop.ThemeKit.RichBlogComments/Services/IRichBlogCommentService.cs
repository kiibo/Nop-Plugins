using Microsoft.AspNetCore.Http;
using Nop.Plugin.ThemeKit.RichBlogComments.Domain;

namespace Nop.Plugin.ThemeKit.RichBlogComments.Services;

public interface IRichBlogCommentService
{
    /// <summary>Gets a picture link row by id (null when not found).</summary>
    Task<RichBlogCommentPicture?> GetPictureRowByIdAsync(int id);

    /// <summary>Gets the pictures of a blog comment (pending rows are never returned here).</summary>
    Task<IList<RichBlogCommentPicture>> GetCommentPicturesAsync(int blogCommentId, bool approvedOnly = true);

    /// <summary>Gets the pictures of several blog comments at once (admin grid column).</summary>
    Task<IList<RichBlogCommentPicture>> GetCommentPicturesAsync(IEnumerable<int> blogCommentIds);

    /// <summary>Gets the pending (not yet attached) pictures uploaded by a customer.</summary>
    Task<IList<RichBlogCommentPicture>> GetPendingPicturesAsync(int customerId);

    /// <summary>
    /// Validates and stores an uploaded image, creating a pending picture row for the customer.
    /// Throws <see cref="RichBlogCommentException"/> with a user-facing message on validation failure.
    /// </summary>
    Task<RichBlogCommentPicture> AddPendingPictureAsync(int customerId, IFormFile file);

    /// <summary>
    /// Attaches the customer's pending pictures to a freshly created blog comment and returns how many were attached.
    /// Only pictures uploaded within the attach window are considered.
    /// </summary>
    Task<int> AttachPendingPicturesAsync(int blogCommentId, int customerId);

    /// <summary>Deletes a picture row together with the underlying picture.</summary>
    Task DeletePictureAsync(RichBlogCommentPicture row);

    /// <summary>Approves or hides a picture.</summary>
    Task SetApprovedAsync(int id, bool approved);

    /// <summary>Gets the most recently uploaded pictures (admin moderation list).</summary>
    Task<IList<RichBlogCommentPicture>> GetLatestPicturesAsync(int count);

    /// <summary>Deletes stale pending rows (uploaded but never submitted) and their pictures.</summary>
    Task CleanupStalePendingAsync();
}

/// <summary>Raised on validation failures; the message is safe to show to the end user.</summary>
public class RichBlogCommentException : Exception
{
    public RichBlogCommentException(string message) : base(message)
    {
    }
}

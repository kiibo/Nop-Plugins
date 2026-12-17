using Microsoft.AspNetCore.Http;
using Nop.Plugin.ThemeKit.RichComment.Domain;

namespace Nop.Plugin.ThemeKit.RichComment.Services;

public interface IRichCommentService
{
    /// <summary>Gets a picture link row by id (null when not found).</summary>
    Task<RichCommentPicture?> GetPictureRowByIdAsync(int id);

    /// <summary>Gets the pictures of a comment (pending rows are never returned here).</summary>
    Task<IList<RichCommentPicture>> GetCommentPicturesAsync(int commentTypeId, int commentId, bool approvedOnly = true);

    /// <summary>Gets the pending (not yet attached) pictures uploaded by a customer for a surface.</summary>
    Task<IList<RichCommentPicture>> GetPendingPicturesAsync(int customerId, int commentTypeId);

    /// <summary>
    /// Validates and stores an uploaded image, creating a pending picture row for the customer.
    /// Throws <see cref="RichCommentException"/> with a user-facing message on validation failure.
    /// </summary>
    Task<RichCommentPicture> AddPendingPictureAsync(int customerId, int commentTypeId, IFormFile file);

    /// <summary>
    /// Attaches the customer's pending pictures to a freshly created comment and returns how many were attached.
    /// Only pictures uploaded within the attach window are considered.
    /// </summary>
    Task<int> AttachPendingPicturesAsync(int commentTypeId, int commentId, int customerId);

    /// <summary>Deletes a picture row together with the underlying picture.</summary>
    Task DeletePictureAsync(RichCommentPicture row);

    /// <summary>Approves or hides a picture.</summary>
    Task SetApprovedAsync(int id, bool approved);

    /// <summary>Gets the most recently uploaded pictures (admin moderation list).</summary>
    Task<IList<RichCommentPicture>> GetLatestPicturesAsync(int count);

    /// <summary>Deletes stale pending rows (uploaded but never submitted) and their pictures.</summary>
    Task CleanupStalePendingAsync();
}

/// <summary>Raised on validation failures; the message is safe to show to the end user.</summary>
public class RichCommentException : Exception
{
    public RichCommentException(string message) : base(message)
    {
    }
}

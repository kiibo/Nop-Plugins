using Microsoft.AspNetCore.Http;
using Nop.Plugin.ThemeKit.RichProductReview.Domain;

namespace Nop.Plugin.ThemeKit.RichProductReview.Services;

public interface IRichProductReviewService
{
    /// <summary>Gets a picture link row by id (null when not found).</summary>
    Task<RichProductReviewPicture?> GetPictureRowByIdAsync(int id);

    /// <summary>Gets the pictures of a product review (pending rows are never returned here).</summary>
    Task<IList<RichProductReviewPicture>> GetReviewPicturesAsync(int productReviewId, bool approvedOnly = true);

    /// <summary>Gets the pictures of several product reviews at once (admin grid column).</summary>
    Task<IList<RichProductReviewPicture>> GetReviewPicturesAsync(IEnumerable<int> productReviewIds);

    /// <summary>Gets the pending (not yet attached) pictures uploaded by a customer.</summary>
    Task<IList<RichProductReviewPicture>> GetPendingPicturesAsync(int customerId);

    /// <summary>
    /// Validates and stores an uploaded image, creating a pending picture row for the customer.
    /// Throws <see cref="RichProductReviewException"/> with a user-facing message on validation failure.
    /// </summary>
    Task<RichProductReviewPicture> AddPendingPictureAsync(int customerId, IFormFile file);

    /// <summary>
    /// Attaches the customer's pending pictures to a freshly created product review and returns how many were attached.
    /// Only pictures uploaded within the attach window are considered.
    /// </summary>
    Task<int> AttachPendingPicturesAsync(int productReviewId, int customerId);

    /// <summary>Deletes a picture row together with the underlying picture.</summary>
    Task DeletePictureAsync(RichProductReviewPicture row);

    /// <summary>Deletes all pictures (rows + underlying pictures) attached to a product review.</summary>
    Task<int> DeleteReviewPicturesAsync(int productReviewId);

    /// <summary>Approves or hides a picture.</summary>
    Task SetApprovedAsync(int id, bool approved);

    /// <summary>Gets the most recently uploaded pictures (admin moderation list).</summary>
    Task<IList<RichProductReviewPicture>> GetLatestPicturesAsync(int count);

    /// <summary>Deletes stale pending rows (uploaded but never submitted) and their pictures.</summary>
    Task CleanupStalePendingAsync();
}

/// <summary>Raised on validation failures; the message is safe to show to the end user.</summary>
public class RichProductReviewException : Exception
{
    public RichProductReviewException(string message) : base(message)
    {
    }
}

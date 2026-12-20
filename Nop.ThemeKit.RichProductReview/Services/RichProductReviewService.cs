using Microsoft.AspNetCore.Http;
using Nop.Data;
using Nop.Plugin.ThemeKit.RichProductReview.Domain;
using Nop.Services.Configuration;
using Nop.Services.Media;

namespace Nop.Plugin.ThemeKit.RichProductReview.Services;

public class RichProductReviewService : IRichProductReviewService
{
    protected readonly IRepository<RichProductReviewPicture> _pictureRepository;
    protected readonly IPictureService _pictureService;
    protected readonly ISettingService _settingService;

    public RichProductReviewService(IRepository<RichProductReviewPicture> pictureRepository,
        IPictureService pictureService,
        ISettingService settingService)
    {
        _pictureRepository = pictureRepository;
        _pictureService = pictureService;
        _settingService = settingService;
    }

    public virtual async Task<RichProductReviewPicture?> GetPictureRowByIdAsync(int id) =>
        await _pictureRepository.GetByIdAsync(id);

    public virtual async Task<IList<RichProductReviewPicture>> GetReviewPicturesAsync(int productReviewId, bool approvedOnly = true)
    {
        if (productReviewId <= 0)
            return new List<RichProductReviewPicture>();

        var query = _pictureRepository.Table
            .Where(p => p.ProductReviewId == productReviewId);

        if (approvedOnly)
            query = query.Where(p => p.IsApproved);

        return await query.OrderBy(p => p.Id).ToListAsync();
    }

    public virtual async Task<IList<RichProductReviewPicture>> GetReviewPicturesAsync(IEnumerable<int> productReviewIds)
    {
        var ids = (productReviewIds ?? Enumerable.Empty<int>()).Where(id => id > 0).Distinct().ToList();
        if (ids.Count == 0)
            return new List<RichProductReviewPicture>();

        return await _pictureRepository.Table
            .Where(p => ids.Contains(p.ProductReviewId))
            .OrderBy(p => p.Id)
            .ToListAsync();
    }

    public virtual async Task<IList<RichProductReviewPicture>> GetPendingPicturesAsync(int customerId) =>
        await _pictureRepository.Table
            .Where(p => p.CustomerId == customerId && p.ProductReviewId == 0)
            .OrderBy(p => p.Id)
            .ToListAsync();

    public virtual async Task<RichProductReviewPicture> AddPendingPictureAsync(int customerId, IFormFile file)
    {
        var settings = await _settingService.LoadSettingAsync<RichProductReviewSettings>();

        if (file == null || file.Length == 0)
            throw new RichProductReviewException("No file uploaded.");

        var extension = Path.GetExtension(file.FileName)?.TrimStart('.').ToLowerInvariant() ?? string.Empty;
        var allowed = (settings.AllowedExtensions ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(e => e.TrimStart('.').ToLowerInvariant())
            .ToList();

        if (string.IsNullOrEmpty(extension) || !allowed.Contains(extension))
            throw new RichProductReviewException($"Only {string.Join(", ", allowed)} images are allowed.");

        if (file.Length > Math.Max(1, settings.MaxFileSizeKb) * 1024L)
            throw new RichProductReviewException($"Image is too large (max {Math.Max(1, settings.MaxFileSizeKb)} KB).");

        //only staged pictures that would actually attach to the next comment count
        //towards the limit (rows outside the attach window are stale leftovers)
        var since = DateTime.UtcNow.AddHours(-RichProductReviewDefaults.AttachWindowHours);
        var staged = (await GetPendingPicturesAsync(customerId)).Count(p => p.CreatedOnUtc >= since);
        if (staged >= Math.Max(1, settings.MaxImagesPerReview))
            throw new RichProductReviewException($"You can upload at most {Math.Max(1, settings.MaxImagesPerReview)} images per review.");

        var picture = await _pictureService.InsertPictureAsync(file);
        if (picture == null)
            throw new RichProductReviewException("The image could not be saved.");

        var row = new RichProductReviewPicture
        {
            ProductReviewId = 0,
            CustomerId = customerId,
            PictureId = picture.Id,
            IsApproved = settings.AutoApprove,
            CreatedOnUtc = DateTime.UtcNow
        };
        await _pictureRepository.InsertAsync(row);

        await CleanupStalePendingAsync();

        return row;
    }

    public virtual async Task<int> AttachPendingPicturesAsync(int productReviewId, int customerId)
    {
        if (productReviewId <= 0 || customerId <= 0)
            return 0;

        var since = DateTime.UtcNow.AddHours(-RichProductReviewDefaults.AttachWindowHours);
        var pending = await _pictureRepository.Table
            .Where(p => p.CustomerId == customerId
                        && p.ProductReviewId == 0
                        && p.CreatedOnUtc >= since)
            .OrderBy(p => p.Id)
            .ToListAsync();

        foreach (var row in pending)
        {
            row.ProductReviewId = productReviewId;
            await _pictureRepository.UpdateAsync(row);
        }

        return pending.Count;
    }

    public virtual async Task DeletePictureAsync(RichProductReviewPicture row)
    {
        if (row == null)
            return;

        await _pictureRepository.DeleteAsync(row);

        var picture = await _pictureService.GetPictureByIdAsync(row.PictureId);
        if (picture != null)
            await _pictureService.DeletePictureAsync(picture);
    }

    public virtual async Task<int> DeleteReviewPicturesAsync(int productReviewId)
    {
        if (productReviewId <= 0)
            return 0;

        var rows = await _pictureRepository.Table
            .Where(p => p.ProductReviewId == productReviewId)
            .ToListAsync();

        foreach (var row in rows)
            await DeletePictureAsync(row);

        return rows.Count;
    }

    public virtual async Task SetApprovedAsync(int id, bool approved)
    {
        var row = await GetPictureRowByIdAsync(id);
        if (row == null)
            return;

        row.IsApproved = approved;
        await _pictureRepository.UpdateAsync(row);
    }

    public virtual async Task<IList<RichProductReviewPicture>> GetLatestPicturesAsync(int count) =>
        await _pictureRepository.Table
            .OrderByDescending(p => p.Id)
            .Take(Math.Max(1, count))
            .ToListAsync();

    public virtual async Task CleanupStalePendingAsync()
    {
        var threshold = DateTime.UtcNow.AddHours(-RichProductReviewDefaults.PendingLifetimeHours);
        var stale = await _pictureRepository.Table
            .Where(p => p.ProductReviewId == 0 && p.CreatedOnUtc < threshold)
            .ToListAsync();

        foreach (var row in stale)
            await DeletePictureAsync(row);
    }
}

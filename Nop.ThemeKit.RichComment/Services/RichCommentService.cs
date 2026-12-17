using Microsoft.AspNetCore.Http;
using Nop.Data;
using Nop.Plugin.ThemeKit.RichComment.Domain;
using Nop.Services.Configuration;
using Nop.Services.Media;

namespace Nop.Plugin.ThemeKit.RichComment.Services;

public class RichCommentService : IRichCommentService
{
    protected readonly IRepository<RichCommentPicture> _pictureRepository;
    protected readonly IPictureService _pictureService;
    protected readonly ISettingService _settingService;

    public RichCommentService(IRepository<RichCommentPicture> pictureRepository,
        IPictureService pictureService,
        ISettingService settingService)
    {
        _pictureRepository = pictureRepository;
        _pictureService = pictureService;
        _settingService = settingService;
    }

    public virtual async Task<RichCommentPicture?> GetPictureRowByIdAsync(int id) =>
        await _pictureRepository.GetByIdAsync(id);

    public virtual async Task<IList<RichCommentPicture>> GetCommentPicturesAsync(int commentTypeId, int commentId, bool approvedOnly = true)
    {
        if (commentId <= 0)
            return new List<RichCommentPicture>();

        var query = _pictureRepository.Table
            .Where(p => p.CommentType == commentTypeId && p.CommentId == commentId);

        if (approvedOnly)
            query = query.Where(p => p.IsApproved);

        return await query.OrderBy(p => p.Id).ToListAsync();
    }

    public virtual async Task<IList<RichCommentPicture>> GetPendingPicturesAsync(int customerId, int commentTypeId) =>
        await _pictureRepository.Table
            .Where(p => p.CustomerId == customerId && p.CommentType == commentTypeId && p.CommentId == 0)
            .OrderBy(p => p.Id)
            .ToListAsync();

    public virtual async Task<RichCommentPicture> AddPendingPictureAsync(int customerId, int commentTypeId, IFormFile file)
    {
        var settings = await _settingService.LoadSettingAsync<RichCommentSettings>();

        if (file == null || file.Length == 0)
            throw new RichCommentException("No file uploaded.");

        var extension = Path.GetExtension(file.FileName)?.TrimStart('.').ToLowerInvariant() ?? string.Empty;
        var allowed = (settings.AllowedExtensions ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(e => e.TrimStart('.').ToLowerInvariant())
            .ToList();

        if (string.IsNullOrEmpty(extension) || !allowed.Contains(extension))
            throw new RichCommentException($"Only {string.Join(", ", allowed)} images are allowed.");

        if (file.Length > Math.Max(1, settings.MaxFileSizeKb) * 1024L)
            throw new RichCommentException($"Image is too large (max {Math.Max(1, settings.MaxFileSizeKb)} KB).");

        //only staged pictures that would actually attach to the next comment count
        //towards the limit (rows outside the attach window are stale leftovers)
        var since = DateTime.UtcNow.AddHours(-RichCommentDefaults.AttachWindowHours);
        var staged = (await GetPendingPicturesAsync(customerId, commentTypeId))
            .Count(p => p.CreatedOnUtc >= since);
        if (staged >= Math.Max(1, settings.MaxImagesPerComment))
            throw new RichCommentException($"You can upload at most {Math.Max(1, settings.MaxImagesPerComment)} images per comment.");

        var picture = await _pictureService.InsertPictureAsync(file);
        if (picture == null)
            throw new RichCommentException("The image could not be saved.");

        var row = new RichCommentPicture
        {
            CommentType = commentTypeId,
            CommentId = 0,
            CustomerId = customerId,
            PictureId = picture.Id,
            IsApproved = settings.AutoApprove,
            CreatedOnUtc = DateTime.UtcNow
        };
        await _pictureRepository.InsertAsync(row);

        await CleanupStalePendingAsync();

        return row;
    }

    public virtual async Task<int> AttachPendingPicturesAsync(int commentTypeId, int commentId, int customerId)
    {
        if (commentId <= 0 || customerId <= 0)
            return 0;

        var since = DateTime.UtcNow.AddHours(-RichCommentDefaults.AttachWindowHours);
        var pending = await _pictureRepository.Table
            .Where(p => p.CustomerId == customerId
                        && p.CommentType == commentTypeId
                        && p.CommentId == 0
                        && p.CreatedOnUtc >= since)
            .OrderBy(p => p.Id)
            .ToListAsync();

        foreach (var row in pending)
        {
            row.CommentId = commentId;
            await _pictureRepository.UpdateAsync(row);
        }

        return pending.Count;
    }

    public virtual async Task DeletePictureAsync(RichCommentPicture row)
    {
        if (row == null)
            return;

        await _pictureRepository.DeleteAsync(row);

        var picture = await _pictureService.GetPictureByIdAsync(row.PictureId);
        if (picture != null)
            await _pictureService.DeletePictureAsync(picture);
    }

    public virtual async Task SetApprovedAsync(int id, bool approved)
    {
        var row = await GetPictureRowByIdAsync(id);
        if (row == null)
            return;

        row.IsApproved = approved;
        await _pictureRepository.UpdateAsync(row);
    }

    public virtual async Task<IList<RichCommentPicture>> GetLatestPicturesAsync(int count) =>
        await _pictureRepository.Table
            .OrderByDescending(p => p.Id)
            .Take(Math.Max(1, count))
            .ToListAsync();

    public virtual async Task CleanupStalePendingAsync()
    {
        var threshold = DateTime.UtcNow.AddHours(-RichCommentDefaults.PendingLifetimeHours);
        var stale = await _pictureRepository.Table
            .Where(p => p.CommentId == 0 && p.CreatedOnUtc < threshold)
            .ToListAsync();

        foreach (var row in stale)
            await DeletePictureAsync(row);
    }
}

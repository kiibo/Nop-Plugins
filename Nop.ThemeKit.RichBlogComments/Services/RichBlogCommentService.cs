using Microsoft.AspNetCore.Http;
using Nop.Data;
using Nop.Plugin.ThemeKit.RichBlogComments.Domain;
using Nop.Services.Configuration;
using Nop.Services.Media;

namespace Nop.Plugin.ThemeKit.RichBlogComments.Services;

public class RichBlogCommentService : IRichBlogCommentService
{
    protected readonly IRepository<RichBlogCommentPicture> _pictureRepository;
    protected readonly IRepository<RichBlogCommentReply> _replyRepository;
    protected readonly IPictureService _pictureService;
    protected readonly ISettingService _settingService;

    public RichBlogCommentService(IRepository<RichBlogCommentPicture> pictureRepository,
        IRepository<RichBlogCommentReply> replyRepository,
        IPictureService pictureService,
        ISettingService settingService)
    {
        _pictureRepository = pictureRepository;
        _replyRepository = replyRepository;
        _pictureService = pictureService;
        _settingService = settingService;
    }

    public virtual async Task<RichBlogCommentPicture?> GetPictureRowByIdAsync(int id) =>
        await _pictureRepository.GetByIdAsync(id);

    public virtual async Task<IList<RichBlogCommentPicture>> GetCommentPicturesAsync(int blogCommentId, bool approvedOnly = true)
    {
        if (blogCommentId <= 0)
            return new List<RichBlogCommentPicture>();

        var query = _pictureRepository.Table
            .Where(p => p.BlogCommentId == blogCommentId);

        if (approvedOnly)
            query = query.Where(p => p.IsApproved);

        return await query.OrderBy(p => p.Id).ToListAsync();
    }

    public virtual async Task<IList<RichBlogCommentPicture>> GetCommentPicturesAsync(IEnumerable<int> blogCommentIds)
    {
        var ids = (blogCommentIds ?? Enumerable.Empty<int>()).Where(id => id > 0).Distinct().ToList();
        if (ids.Count == 0)
            return new List<RichBlogCommentPicture>();

        return await _pictureRepository.Table
            .Where(p => ids.Contains(p.BlogCommentId))
            .OrderBy(p => p.Id)
            .ToListAsync();
    }

    public virtual async Task<IList<RichBlogCommentPicture>> GetPendingPicturesAsync(int customerId) =>
        await _pictureRepository.Table
            .Where(p => p.CustomerId == customerId && p.BlogCommentId == 0)
            .OrderBy(p => p.Id)
            .ToListAsync();

    public virtual async Task<RichBlogCommentPicture> AddPendingPictureAsync(int customerId, IFormFile file)
    {
        var settings = await _settingService.LoadSettingAsync<RichBlogCommentSettings>();

        if (file == null || file.Length == 0)
            throw new RichBlogCommentException("No file uploaded.");

        var extension = Path.GetExtension(file.FileName)?.TrimStart('.').ToLowerInvariant() ?? string.Empty;
        var allowed = (settings.AllowedExtensions ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(e => e.TrimStart('.').ToLowerInvariant())
            .ToList();

        if (string.IsNullOrEmpty(extension) || !allowed.Contains(extension))
            throw new RichBlogCommentException($"Only {string.Join(", ", allowed)} images are allowed.");

        if (file.Length > Math.Max(1, settings.MaxFileSizeKb) * 1024L)
            throw new RichBlogCommentException($"Image is too large (max {Math.Max(1, settings.MaxFileSizeKb)} KB).");

        //only staged pictures that would actually attach to the next comment count
        //towards the limit (rows outside the attach window are stale leftovers)
        var since = DateTime.UtcNow.AddHours(-RichBlogCommentDefaults.AttachWindowHours);
        var staged = (await GetPendingPicturesAsync(customerId)).Count(p => p.CreatedOnUtc >= since);
        if (staged >= Math.Max(1, settings.MaxImagesPerComment))
            throw new RichBlogCommentException($"You can upload at most {Math.Max(1, settings.MaxImagesPerComment)} images per comment.");

        var picture = await _pictureService.InsertPictureAsync(file);
        if (picture == null)
            throw new RichBlogCommentException("The image could not be saved.");

        var row = new RichBlogCommentPicture
        {
            BlogCommentId = 0,
            CustomerId = customerId,
            PictureId = picture.Id,
            IsApproved = settings.AutoApprove,
            CreatedOnUtc = DateTime.UtcNow
        };
        await _pictureRepository.InsertAsync(row);

        await CleanupStalePendingAsync();

        return row;
    }

    public virtual async Task<int> AttachPendingPicturesAsync(int blogCommentId, int customerId)
    {
        if (blogCommentId <= 0 || customerId <= 0)
            return 0;

        var since = DateTime.UtcNow.AddHours(-RichBlogCommentDefaults.AttachWindowHours);
        var pending = await _pictureRepository.Table
            .Where(p => p.CustomerId == customerId
                        && p.BlogCommentId == 0
                        && p.CreatedOnUtc >= since)
            .OrderBy(p => p.Id)
            .ToListAsync();

        foreach (var row in pending)
        {
            row.BlogCommentId = blogCommentId;
            await _pictureRepository.UpdateAsync(row);
        }

        return pending.Count;
    }

    public virtual async Task DeletePictureAsync(RichBlogCommentPicture row)
    {
        if (row == null)
            return;

        await _pictureRepository.DeleteAsync(row);

        var picture = await _pictureService.GetPictureByIdAsync(row.PictureId);
        if (picture != null)
            await _pictureService.DeletePictureAsync(picture);
    }

    public virtual async Task<int> DeleteCommentPicturesAsync(int blogCommentId)
    {
        if (blogCommentId <= 0)
            return 0;

        var rows = await _pictureRepository.Table
            .Where(p => p.BlogCommentId == blogCommentId)
            .ToListAsync();

        foreach (var row in rows)
            await DeletePictureAsync(row);

        return rows.Count;
    }

    public virtual async Task<int> DeleteCommentRepliesAsync(int blogCommentId)
    {
        if (blogCommentId <= 0)
            return 0;

        var rows = await _replyRepository.Table
            .Where(r => r.BlogCommentId == blogCommentId)
            .ToListAsync();

        foreach (var row in rows)
            await _replyRepository.DeleteAsync(row);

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

    public virtual async Task<IList<RichBlogCommentPicture>> GetLatestPicturesAsync(int count) =>
        await _pictureRepository.Table
            .OrderByDescending(p => p.Id)
            .Take(Math.Max(1, count))
            .ToListAsync();

    public virtual async Task<RichBlogCommentReply?> GetReplyByIdAsync(int id) =>
        await _replyRepository.GetByIdAsync(id);

    public virtual async Task<IList<RichBlogCommentReply>> GetCommentRepliesAsync(int blogCommentId, bool approvedOnly = true)
    {
        if (blogCommentId <= 0)
            return new List<RichBlogCommentReply>();

        var query = _replyRepository.Table
            .Where(r => r.BlogCommentId == blogCommentId);

        if (approvedOnly)
            query = query.Where(r => r.IsApproved);

        return await query.OrderBy(r => r.Id).ToListAsync();
    }

    public virtual async Task<IList<RichBlogCommentReply>> GetRepliesByCommentIdsAsync(IEnumerable<int> blogCommentIds, bool approvedOnly = false)
    {
        var ids = (blogCommentIds ?? Enumerable.Empty<int>()).Where(id => id > 0).Distinct().ToList();
        if (ids.Count == 0)
            return new List<RichBlogCommentReply>();

        var query = _replyRepository.Table
            .Where(r => ids.Contains(r.BlogCommentId));

        if (approvedOnly)
            query = query.Where(r => r.IsApproved);

        return await query.OrderBy(r => r.Id).ToListAsync();
    }

    public virtual async Task<RichBlogCommentReply> AddReplyAsync(RichBlogCommentReply reply)
    {
        if (reply == null)
            throw new ArgumentNullException(nameof(reply));

        await _replyRepository.InsertAsync(reply);
        return reply;
    }

    public virtual async Task DeleteReplyAsync(int id)
    {
        var reply = await GetReplyByIdAsync(id);
        if (reply != null)
            await _replyRepository.DeleteAsync(reply);
    }

    public virtual async Task SetReplyApprovedAsync(int id, bool approved)
    {
        var reply = await GetReplyByIdAsync(id);
        if (reply == null)
            return;

        reply.IsApproved = approved;
        await _replyRepository.UpdateAsync(reply);
    }

    public virtual async Task<IList<RichBlogCommentReply>> GetLatestRepliesAsync(int count) =>
        await _replyRepository.Table
            .OrderByDescending(r => r.Id)
            .Take(Math.Max(1, count))
            .ToListAsync();

    public virtual async Task CleanupStalePendingAsync()
    {
        var threshold = DateTime.UtcNow.AddHours(-RichBlogCommentDefaults.PendingLifetimeHours);
        var stale = await _pictureRepository.Table
            .Where(p => p.BlogCommentId == 0 && p.CreatedOnUtc < threshold)
            .ToListAsync();

        foreach (var row in stale)
            await DeletePictureAsync(row);
    }
}

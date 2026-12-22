using Nop.Plugin.ThemeKit.Deals.Services;
using Nop.Services.ScheduleTasks;

namespace Nop.Plugin.ThemeKit.Deals.Tasks;

/// <summary>
/// Scheduled "Deal expiry check": moves deals whose expire date has passed to the
/// Expired status (validity management). Registered on plugin installation.
/// </summary>
public class DealExpirationTask : IScheduleTask
{
    protected readonly IDealService _dealService;

    public DealExpirationTask(IDealService dealService)
    {
        _dealService = dealService;
    }

    public async Task ExecuteAsync()
    {
        await _dealService.RunValidityMaintenanceAsync();
    }
}

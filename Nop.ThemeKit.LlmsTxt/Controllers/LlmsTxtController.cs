using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.ThemeKit.LlmsTxt.Services;
using Nop.Services.Configuration;
using Nop.Web.Framework.Controllers;

namespace Nop.Plugin.ThemeKit.LlmsTxt.Controllers;

/// <summary>
/// Public endpoints serving the generated AI-readable documents.
/// </summary>
public class LlmsTxtController : BasePluginController
{
    protected readonly ISettingService _settingService;
    protected readonly ILlmsTxtService _llmsTxtService;

    public LlmsTxtController(ISettingService settingService, ILlmsTxtService llmsTxtService)
    {
        _settingService = settingService;
        _llmsTxtService = llmsTxtService;
    }

    [HttpGet]
    public async Task<IActionResult> Llms()
    {
        if (!(await _settingService.LoadSettingAsync<LlmsTxtSettings>()).Enabled)
            return NotFound();

        var content = await _llmsTxtService.GetLlmsTxtAsync();
        return Content(content, "text/plain; charset=utf-8");
    }

    [HttpGet]
    public async Task<IActionResult> LlmsFull()
    {
        if (!(await _settingService.LoadSettingAsync<LlmsTxtSettings>()).Enabled)
            return NotFound();

        var content = await _llmsTxtService.GetLlmsFullTxtAsync();
        return Content(content, "text/plain; charset=utf-8");
    }
}

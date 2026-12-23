using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Nop.Core.Infrastructure;
using Nop.Data;
using Nop.Services.Configuration;
using Nop.Web.Framework.Mvc.Routing;

namespace Nop.Plugin.ThemeKit.BlogPaths.Infrastructure;

/// <summary>
/// Registers the /{prefix}/{seName} blog post pattern on top of nop's own
/// <see cref="SlugRouteTransformer"/> — so slug resolution, inactive slug handling and
/// the GenericRoutingEvent behave exactly like native URLs.
/// Registered before the generic slug routes (see GenericUrlRouteProvider, priority -1000000).
/// </summary>
public class BlogPathsRouteProvider : IRouteProvider
{
    public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
    {
        if (!DataSettingsManager.IsDatabaseInstalled())
            return;

        var prefix = ResolvePrefix();

        endpointRouteBuilder.MapDynamicControllerRoute<SlugRouteTransformer>(
            $"{prefix}/{{seName}}");
    }

    public int Priority => 1000;

    /// <summary>
    /// The prefix is a plugin setting but route patterns are built once at application
    /// startup — changing it takes effect after a restart (noted on the config page).
    /// </summary>
    protected virtual string ResolvePrefix()
    {
        try
        {
            var settingService = EngineContext.Current.Resolve<ISettingService>();
            var settings = settingService.LoadSettingAsync<BlogPathsSettings>().GetAwaiter().GetResult();
            var prefix = (settings.BlogPrefix ?? string.Empty).Trim().Trim('/').ToLowerInvariant();
            return prefix.Length == 0 ? BlogPathsDefaults.DefaultPrefix : prefix;
        }
        catch
        {
            return BlogPathsDefaults.DefaultPrefix;
        }
    }
}

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nop.Core.Infrastructure;
using Nop.Plugin.ThemeKit.BuyOnAmazon.Services;
using Nop.Web.Framework.Infrastructure;

namespace Nop.Plugin.ThemeKit.BuyOnAmazon.Infrastructure;

public class NopStartup : INopStartup
{
    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IAmazonLinkService, AmazonLinkService>();

        // persists the Amazon URL from the native product edit form
        services.AddScoped<ProductAdminSaveFilter>();
        services.Configure<MvcOptions>(options =>
        {
            options.Filters.AddService<ProductAdminSaveFilter>();
        });
    }

    public void Configure(IApplicationBuilder application)
    {
    }

    public int Order => 0;
}

/// <summary>
/// Reads the `tk-amazon-url` field our admin panel adds to the NATIVE product form
/// and stores it after ProductController.Create/Edit succeeded (the new product id
/// is taken from the redirect target on Create).
/// </summary>
public class ProductAdminSaveFilter : IAsyncActionFilter
{
    protected readonly IAmazonLinkService _amazonLinkService;

    public ProductAdminSaveFilter(IAmazonLinkService amazonLinkService)
    {
        _amazonLinkService = amazonLinkService;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var result = await next();

        if (!IsProductSave(context))
            return;

        var httpContext = context.HttpContext;
        if (!httpContext.Request.HasFormContentType)
            return;

        var productId = ResolveProductId(context, result);
        if (productId <= 0)
            return;

        var form = await httpContext.Request.ReadFormAsync();
        var url = form[BuyOnAmazonDefaults.AmazonUrlField].ToString();
        await _amazonLinkService.SaveUrlAsync(productId, url);
    }

    protected virtual bool IsProductSave(ActionExecutingContext context)
    {
        if (!string.Equals(context.HttpContext.Request.Method, "POST", StringComparison.OrdinalIgnoreCase))
            return false;

        if (context.ActionDescriptor is not ControllerActionDescriptor descriptor)
            return false;

        if (!descriptor.ControllerName.Equals("Product", StringComparison.OrdinalIgnoreCase))
            return false;

        return descriptor.ActionName.Equals("Edit", StringComparison.OrdinalIgnoreCase)
            || descriptor.ActionName.Equals("Create", StringComparison.OrdinalIgnoreCase);
    }

    protected virtual int ResolveProductId(ActionExecutingContext context, ActionExecutedContext result)
    {
        // Edit: the posted model carries the id
        foreach (var arg in context.ActionArguments.Values)
        {
            var prop = arg?.GetType().GetProperty("Id");
            if (prop != null && prop.GetValue(arg) is int id && id > 0)
                return id;
        }

        // Create: the redirect to Edit carries the new id
        if (result.Result is RedirectToActionResult redirect && redirect.RouteValues != null)
        {
            foreach (var key in new[] { "id", "Id" })
            {
                if (redirect.RouteValues.TryGetValue(key, out var raw)
                    && int.TryParse(raw?.ToString(), out var id) && id > 0)
                {
                    return id;
                }
            }
        }

        // route fallback
        if (context.RouteData.Values.TryGetValue("id", out var routeRaw)
            && int.TryParse(routeRaw?.ToString(), out var routeId) && routeId > 0)
        {
            return routeId;
        }

        return 0;
    }
}

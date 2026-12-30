using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nop.Core.Infrastructure;
using Nop.Plugin.ThemeKit.Deals.Services;

namespace Nop.Plugin.ThemeKit.Deals.Infrastructure;

public class NopStartup : INopStartup
{
    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        //module 1 — Deal Collector
        services.AddScoped<IDealService, DealService>();

        //module 2 — Deal Validator
        services.AddScoped<IDealValidationService, DealValidationService>();

        //module 3 — Deal Publisher
        services.AddScoped<IDealPublisherService, DealPublisherService>();

        //module 4 — Deal Analytics
        services.AddScoped<IDealAnalyticsService, DealAnalyticsService>();

        //visitor country gate (Cloudflare CF-IPCountry)
        services.AddScoped<IDealGeoService, DealGeoService>();
    }

    public void Configure(IApplicationBuilder application)
    {
    }

    public int Order => 0;
}

using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nop.Core.Infrastructure;
using Nop.Plugin.ThemeKit.LlmsTxt.Services;

namespace Nop.Plugin.ThemeKit.LlmsTxt.Infrastructure;

public class NopStartup : INopStartup
{
    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<ILlmsTxtService, LlmsTxtService>();
    }

    public void Configure(IApplicationBuilder application)
    {
    }

    public int Order => 0;
}

using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nop.Core.Infrastructure;
using Nop.Plugin.ThemeKit.RichBlogComments.Services;

namespace Nop.Plugin.ThemeKit.RichBlogComments.Infrastructure;

public class NopStartup : INopStartup
{
    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IRichBlogCommentService, RichBlogCommentService>();
    }

    public void Configure(IApplicationBuilder application)
    {
    }

    public int Order => 0;
}

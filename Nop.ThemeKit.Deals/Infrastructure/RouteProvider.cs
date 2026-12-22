using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Nop.Web.Framework.Mvc.Routing;

namespace Nop.Plugin.ThemeKit.Deals.Infrastructure;

/// <summary>
/// Public routes of the generated deal pages. Registered with a high priority so the
/// literal segments win over the generic {SeName} SEO route.
/// </summary>
public class RouteProvider : IRouteProvider
{
    public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
    {
        //listing page: /deals
        endpointRouteBuilder.MapControllerRoute(
            name: DealsDefaults.ListRouteName,
            pattern: "deals",
            defaults: new { controller = "Deals", action = "Index" });

        //category listing: /deals/category/{categoryId}
        endpointRouteBuilder.MapControllerRoute(
            name: DealsDefaults.CategoryRouteName,
            pattern: "deals/category/{categoryId:int}",
            defaults: new { controller = "Deals", action = "Index" });

        //detail page: /deal/{id}
        endpointRouteBuilder.MapControllerRoute(
            name: DealsDefaults.DetailsRouteName,
            pattern: "deal/{id:int}",
            defaults: new { controller = "Deals", action = "Details" });

        //tracked purchase link: /deal/{id}/buy
        endpointRouteBuilder.MapControllerRoute(
            name: DealsDefaults.BuyRouteName,
            pattern: "deal/{id:int}/buy",
            defaults: new { controller = "Deals", action = "Buy" });

        //supplier / data source submission API: /deals-api/submit
        endpointRouteBuilder.MapControllerRoute(
            name: DealsDefaults.ApiRouteName,
            pattern: "deals-api/submit",
            defaults: new { controller = "DealsApi", action = "Submit" });
    }

    public int Priority => 1000;
}

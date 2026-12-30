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

        //detail page (legacy id form): /deal/{id} — kept for old links, 301-redirected to the SEO URL
        endpointRouteBuilder.MapControllerRoute(
            name: DealsDefaults.DetailsRouteName,
            pattern: "deal/{id:int}",
            defaults: new { controller = "Deals", action = "Details" });

        //SEO detail page: /deal/{seName}, e.g. /deal/2026-12-30-amazon-baseus-picogo-power-bank-5000mah
        //(registered after the {id:int} route, so plain integers keep matching the legacy route)
        endpointRouteBuilder.MapControllerRoute(
            name: DealsDefaults.DetailsSeoRouteName,
            pattern: "deal/{seName}",
            defaults: new { controller = "Deals", action = "DetailsBySlug" });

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

        //site-to-site deal sync export API: /deals-api/export
        endpointRouteBuilder.MapControllerRoute(
            name: DealsDefaults.ApiExportRouteName,
            pattern: "deals-api/export",
            defaults: new { controller = "DealsApi", action = "Export" });
    }

    public int Priority => 1000;
}

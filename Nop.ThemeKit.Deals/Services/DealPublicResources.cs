using Nop.Services.Localization;

namespace Nop.Plugin.ThemeKit.Deals.Services;

/// <summary>
/// Installs the public (storefront) locale resources of the deal module: English defaults
/// plus Spanish (Mexico) translations. Existing values are never overwritten, so merchants
/// can customize any wording from admin → Configuration → Languages → Locale resources.
/// </summary>
public static class DealPublicResources
{
    public static readonly Dictionary<string, (string En, string EsMx)> Resources = new()
    {
        ["Plugins.ThemeKit.Deals.Public.ViewAllDeals"] = ("View all deals", "Ver todas las ofertas"),
        ["Plugins.ThemeKit.Deals.Public.AllDeals"] = ("All deals", "Todas las ofertas"),
        ["Plugins.ThemeKit.Deals.Public.NoDealsMatch"] = ("No deals match your filter.", "Ninguna oferta coincide con tu filtro."),
        ["Plugins.ThemeKit.Deals.Public.NoLiveDeals"] = ("No live deals right now — please check back soon.", "No hay ofertas activas en este momento — vuelve pronto."),
        ["Plugins.ThemeKit.Deals.Public.ShowAllDeals"] = ("Show all deals", "Mostrar todas las ofertas"),
        ["Plugins.ThemeKit.Deals.Public.Previous"] = ("Previous", "Anterior"),
        ["Plugins.ThemeKit.Deals.Public.Next"] = ("Next", "Siguiente"),
        ["Plugins.ThemeKit.Deals.Public.Page"] = ("Page", "Página"),
        ["Plugins.ThemeKit.Deals.Public.GetThisDeal"] = ("Get this deal", "Obtener esta oferta"),
        ["Plugins.ThemeKit.Deals.Public.ClickToCopyCode"] = ("Click to copy code", "Haz clic para copiar el código"),
        ["Plugins.ThemeKit.Deals.Public.Copied"] = ("Copied!", "¡Copiado!"),
        ["Plugins.ThemeKit.Deals.Public.CopyCode"] = ("Copy code", "Copiar código"),
        ["Plugins.ThemeKit.Deals.Public.BackToDeals"] = ("Back to deals", "Volver a ofertas"),
        ["Plugins.ThemeKit.Deals.Public.Deals"] = ("Deals", "Ofertas"),
        ["Plugins.ThemeKit.Deals.Public.DealDetails"] = ("Deal details", "Detalles de la oferta"),
        ["Plugins.ThemeKit.Deals.Public.Discount"] = ("Discount", "Descuento"),
        ["Plugins.ThemeKit.Deals.Public.Price"] = ("Price", "Precio"),
        ["Plugins.ThemeKit.Deals.Public.OriginalPrice"] = ("Original price", "Precio original"),
        ["Plugins.ThemeKit.Deals.Public.Starts"] = ("Starts", "Inicio"),
        ["Plugins.ThemeKit.Deals.Public.Ends"] = ("Ends", "Fin"),
        ["Plugins.ThemeKit.Deals.Public.Asin"] = ("ASIN", "ASIN"),
        ["Plugins.ThemeKit.Deals.Public.Source"] = ("Source", "Fuente"),
        ["Plugins.ThemeKit.Deals.Public.VerifiedPrice"] = ("Verified price", "Precio verificado"),
        ["Plugins.ThemeKit.Deals.Public.PromoCode"] = ("Promo code", "Código promocional"),
        ["Plugins.ThemeKit.Deals.Public.CouponHint"] = ("Enter this code at checkout to get the deal.", "Ingresa este código al finalizar la compra para obtener la oferta."),
        ["Plugins.ThemeKit.Deals.Public.AboutThisDeal"] = ("About this deal", "Acerca de esta oferta"),
        ["Plugins.ThemeKit.Deals.Public.PriceHistory"] = ("Price verification history", "Historial de verificación de precios"),
        ["Plugins.ThemeKit.Deals.Public.Recorded"] = ("Recorded", "Registrado"),
        ["Plugins.ThemeKit.Deals.Public.VerifiedBy"] = ("Verified by", "Verificado por"),
        ["Plugins.ThemeKit.Deals.Public.OtherDeals"] = ("Other deals", "Otras ofertas"),
        ["Plugins.ThemeKit.Deals.Public.Share"] = ("Share", "Compartir"),
        ["Plugins.ThemeKit.Deals.Public.LinkCopied"] = ("Link copied", "Enlace copiado"),
        ["Plugins.ThemeKit.Deals.Public.ViewProductDetails"] = ("View product details on Amazon", "Ver detalles del producto en Amazon"),
        ["Plugins.ThemeKit.Deals.Public.ShareDeal"] = ("Share deal", "Compartir oferta"),
        ["Plugins.ThemeKit.Deals.Public.ShareSubtitle"] = ("Copy the link or send it out fast.", "Copia el enlace o compártelo al instante."),
        ["Plugins.ThemeKit.Deals.Public.CopyLink"] = ("Copy link", "Copiar enlace"),
        ["Plugins.ThemeKit.Deals.Public.Facebook"] = ("Facebook", "Facebook"),
        ["Plugins.ThemeKit.Deals.Public.AffiliateDisclaimer"] = ("As an Amazon Associate, we earn from qualifying purchases. This site is a participant in the Amazon Services LLC Associates Program, an affiliate advertising program designed to provide a means for sites to earn advertising fees by advertising and linking to Amazon.com. Prices and availability are subject to change — see Amazon for the current price.", "Como asociado de Amazon, obtenemos ingresos por las compras que califican. Este sitio participa en el Programa de Asociados de Amazon Services LLC, un programa de publicidad de afiliados diseñado para proporcionar un medio para que los sitios ganen tarifas de publicidad mediante publicidad y enlaces a Amazon.com. Los precios y la disponibilidad están sujetos a cambios — consulta Amazon para ver el precio actual."),
        ["Plugins.ThemeKit.Deals.Public.ExpiredAlert"] = ("This deal has expired — the offer may no longer be available.", "Esta oferta ha expirado — puede que ya no esté disponible."),
        ["Plugins.ThemeKit.Deals.Public.StartsSoonAlert"] = ("This deal starts soon:", "Esta oferta comienza pronto:"),
        ["Plugins.ThemeKit.Deals.Public.Uncategorized"] = ("Uncategorized", "Sin categoría"),
        ["Plugins.ThemeKit.Deals.Public.EndsToday"] = ("Ends today", "Termina hoy"),
        ["Plugins.ThemeKit.Deals.Public.EndsTomorrow"] = ("Ends tomorrow", "Termina mañana"),
        ["Plugins.ThemeKit.Deals.Public.EndsInDays"] = ("Ends in {0} days", "Termina en {0} días"),
        ["Plugins.ThemeKit.Deals.Public.Expired"] = ("Expired", "Expirada"),
        ["Plugins.ThemeKit.Deals.Public.PercentOff"] = ("{0}% off", "{0}% de descuento"),
        ["Plugins.ThemeKit.Deals.Public.ReducedPrice"] = ("Reduced price", "Precio reducido"),
        ["Plugins.ThemeKit.Deals.Public.CouponDeal"] = ("Coupon deal", "Oferta con cupón"),
        ["Plugins.ThemeKit.Deals.Public.BuyOneGetOne"] = ("Buy one get one", "Compra uno y lleva otro"),
        ["Plugins.ThemeKit.Deals.Public.FreeShipping"] = ("Free shipping", "Envío gratis"),
        ["Plugins.ThemeKit.Deals.Public.SpecialDeal"] = ("Special deal", "Oferta especial"),
        ["Plugins.ThemeKit.Deals.Public.PercentOffFallback"] = ("Percent off", "Porcentaje de descuento")
    };

    /// <summary>Installs the resources for all active languages (es* cultures get the Spanish values, everything else English).</summary>
    public static async Task InstallAsync(ILocalizationService localizationService, ILanguageService languageService,
        string? heading = null, string? subHeading = null)
    {
        var all = new Dictionary<string, (string En, string EsMx)>(Resources);
        if (!string.IsNullOrWhiteSpace(heading))
            all["Plugins.ThemeKit.Deals.Public.Heading"] = (heading, heading);
        if (!string.IsNullOrWhiteSpace(subHeading))
            all["Plugins.ThemeKit.Deals.Public.SubHeading"] = (subHeading, subHeading);

        var languages = await languageService.GetAllLanguagesAsync(false);
        foreach (var language in languages)
        {
            var culture = (language.LanguageCulture ?? string.Empty).ToLowerInvariant();
            var isSpanish = culture.StartsWith("es");
            foreach (var (key, values) in all)
            {
                var value = isSpanish ? values.EsMx : values.En;

                //never overwrite wording the merchant may have customized
                var existing = await localizationService.GetResourceAsync(key, language.Id,
                    logIfNotFound: false, defaultValue: string.Empty, returnEmptyIfNotFound: true);
                if (string.IsNullOrEmpty(existing))
                    await localizationService.AddOrUpdateLocaleResourceAsync(
                        new Dictionary<string, string> { [key] = value }, language.Id);
            }
        }
    }
}

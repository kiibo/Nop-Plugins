# Nop-Plugins

nopCommerce **5.00** plugin collection (ThemeKit series) · Nopcommerce plugins for nopCommerce 5.00

| Plugin | Version | Description |
|---|---|---|
| [Nop.ThemeKit.RichBlogComments](Nop.ThemeKit.RichBlogComments) | 5.00.5 | Blog comments with pictures & replies: image upload, pictures inside comments, customer replies, store replies — plus an "Images" column in the admin Blog comments list for comment+picture moderation |
| [Nop.ThemeKit.RichProductReview](Nop.ThemeKit.RichProductReview) | 5.00.3 | Product reviews with pictures: image upload, pictures inside reviews — plus an "Images" column in the admin Product reviews list for review+picture moderation |
| [Nop.ThemeKit.LlmsTxt](Nop.ThemeKit.LlmsTxt) | 5.00.1 | Generates `/llms.txt` and `/llms-full.txt` with AI-readable site information, linked from the footer |
| [Nop.ThemeKit.BuyOnAmazon](Nop.ThemeKit.BuyOnAmazon) | 5.00.4 | "Buy on Amazon" button on product pages, per-product links with a global fallback, customisable look |
| [Nop.ThemeKit.Deals](Nop.ThemeKit.Deals) | 5.00.5 | "Discover Better Deals" deal manager: collector (manual entry + authorized source / supplier submissions), validator (product matching, ASIN checks, deal verification, validity management), publisher (auto-generated English deal pages with product images, categories, SEO metadata and SEO-friendly /deal/{date}-{platform}-{product-name} URLs, legacy /deal/{id} 301-redirected) and analytics (page views, purchase link clicks, expired deal ratio) |
| [Nop.ThemeKit.BlogPaths](Nop.ThemeKit.BlogPaths) | 5.00.1 | SEO-friendly blog URLs: blog posts live under /blog/{slug} instead of the flat /{slug} path — internal links, canonical tags and the sitemap are rewritten automatically, old flat URLs are 301-redirected (no core changes, nop routing hooks only) |

**Requirements**: nopCommerce 5.00 (`SupportedVersions: ["5.00"]`, target framework `net10.0`)

---

## Build (all plugins)

Every plugin points `NopRepoDir` at a local nopCommerce source checkout (project references to `Nop.Core` / `Nop.Services` / `Nop.Web.Framework`):

```bash
# prepare the nopCommerce 5.00 sources (official 5.00 release or the 5.00-bug-fixes branch)
git clone --depth 1 --branch 5.00-bug-fixes https://github.com/nopSolutions/nopCommerce.git

# build a single plugin
cd Nop.ThemeKit.RichBlogComments     # or any other plugin
dotnet build -c Release -p:NopRepoDir=/path/to/nopCommerce
```

> Without `-p:NopRepoDir`, the default is `..\..\..\projects\nopCommerce` (three levels above the plugin directory).

Output lands in `bin/Release/net10.0/`.

## Install (all plugins)

**Option A — upload in the admin area (recommended)**

Package the zip per the nopCommerce plugin upload rules: **the zip contains a single root folder** whose name equals the plugin `SystemName`, with `plugin.json` inside it:

```
ThemeKit.RichBlogComments/       ← root folder (= SystemName)
├── Nop.ThemeKit.RichBlogComments.dll
├── Nop.ThemeKit.RichBlogComments.deps.json
├── plugin.json
├── logo.png
├── Views/
└── refs/
```

Then: admin area → Configuration → Plugins & Themes → **Upload plugin**, pick the zip, and **Install** the plugin in the list.

**Option B — manual deployment**

Copy the `bin/Release/net10.0/` output into the site's `Plugins/<SystemName>/` folder (e.g. `Plugins/ThemeKit.RichBlogComments/`), restart the site, and install the plugin in the admin area.

> Do **not** ship `Nop.Core.dll` / `Nop.Services.dll` or other framework assemblies (the site already has them; duplicates trigger the plugin conflict detection) and no `*.pdb` files.

---

## Nop.ThemeKit.RichBlogComments — blog comments with pictures & replies

Adds **image upload** (live preview, per-image delete) to the blog comment form, renders the **pictures inside each comment**, provides **replies** (customer replies on the storefront, store replies from the admin area) and adds an **Images** column to the native admin **Blog comments** list so comment+picture moderation is a one-glance job. The native comment flow stays untouched.

- **Zero invasion**: pictures are staged via AJAX and attached automatically on `EntityInsertedEvent<BlogComment>`; the admin column is injected through the native `admin_blog_comment_list_buttons` widget zone — no native views are modified
- **Images column**: thumbnails inside the row, pending images dimmed (tooltip), click for full size, "—" for comments without pictures; reloads on paging / searching / sorting
- **Customer replies**: an inline reply form right under the comment (one level deep — no nested threads), moderated by default, follows the native "registered users only" and captcha settings
- **Store replies**: written inline in the admin grid cell, shown under the comment with a **Store** badge (multiple replies supported — Q&A style)
- **Moderation**: approve / hide / delete replies in the grid cell or on the plugin config page; approve / hide / delete comment+picture in the native list
- **Limits**: images per comment, image size, extensions, thumbnail / full-size targets, reply length — all configurable

> ⚠️ If the legacy **ThemeKit Rich Comment** plugin (retired from this repo) is still installed, uninstall it or disable its blog image option — otherwise the blog comment form shows two uploaders.

See [Nop.ThemeKit.RichBlogComments/README.md](Nop.ThemeKit.RichBlogComments/README.md).

---

## Nop.ThemeKit.RichProductReview — product reviews with pictures

Adds **image upload** (live preview, per-image delete) to the product review form, renders the **pictures inside each review** and adds an **Images** column to the native admin **Product reviews** list.

- **Zero invasion**: pictures are staged via AJAX and attached automatically on `EntityInsertedEvent<ProductReview>`; the admin column is injected through the native `admin_product_review_list_buttons` widget zone — no native views are modified
- **Images column**: pending images dimmed (tooltip), click for full size, "—" for reviews without pictures; reloads on paging / searching / sorting
- **Moderation**: approve / hide / delete review+picture in the native list; picture-level approve / hide / delete on the plugin config page
- **Limits**: images per review, image size, extensions, thumbnail / full-size targets — all configurable
- Does not conflict with [Nop.ThemeKit.RichBlogComments](Nop.ThemeKit.RichBlogComments); both can be installed side by side. If the legacy ThemeKit Rich Comment plugin (retired) is still installed, uninstall it or disable its product review image option

See [Nop.ThemeKit.RichProductReview/README.md](Nop.ThemeKit.RichProductReview/README.md).

---

## Nop.ThemeKit.LlmsTxt — AI-readable site information (llms.txt)

Generates the two Markdown files of the [llmstxt.org](https://llmstxt.org/) standard for the store, so AI agents can consume the site:

| File | Content |
|---|---|
| `/llms.txt` | Short version: site summary + link list of all sections, each with a one-line description |
| `/llms-full.txt` | Full version: complete text of every page / category / brand / product / blog post |

### Features

- **Existing content is included automatically**: content pages (about us, privacy policy, …), categories, brands, products and blog posts are collected per configuration
- **New / changed content is included automatically**: entity change events trigger regeneration; a TTL cache (default 30 minutes) is the fallback
- **Footer links**: `llms.txt · llms-full.txt` (text customisable)
- **`<head>` discovery tags**: `<link rel="alternate" type="text/plain">` for AI crawlers (can be disabled)
- **Admin configuration page**: section switches, entry caps, summary length, cache time, site summary, live preview of both files, one-click rebuild

### Settings

| Setting | Default | Description |
|---|---|---|
| Enabled | ✅ | Master switch; both files return 404 when off |
| Show footer links / Footer link text | ✅ / `AI-readable site information` | Footer links and their text |
| Add head discovery tags | ✅ | `<head>` discovery tags |
| Include pages / categories / brands / products / blog posts | ✅ | Whether a section is collected |
| Max items per section | `200` | Entry cap per section (0 = unlimited) |
| Summary length | `300` | Max characters of the `/llms.txt` summary |
| Cache lifetime (minutes) | `30` | Cache time; content changes trigger an immediate rebuild |
| Site summary | empty | File header summary; when empty it is derived from the store name |

### Verification

1. `https://domain/llms.txt` and `https://domain/llms-full.txt` respond with `text/plain`
2. The footer shows the `llms.txt · llms-full.txt` links and `<head>` carries the discovery tags
3. Add a product in the admin area → refresh `/llms.txt` → the new product appears immediately

See [Nop.ThemeKit.LlmsTxt/README.md](Nop.ThemeKit.LlmsTxt/README.md).

---

## Nop.ThemeKit.BuyOnAmazon — "Buy on Amazon" button on product pages

Shows a customisable "Buy on Amazon" button in the add-to-cart area (after the PayPal button) to push off-site traffic to Amazon.

- **Per-product links**: fill in the Amazon link right in the native product edit form (no separate page to juggle)
- **Global fallback**: optionally show the button on all products; products without an individual link fall back to the global link (e.g. an Amazon shop / search page)
- **Look & feel**: button text, background / text colour (presets + any hex value), corner radius, new-tab behaviour
- **Hidden without a link**: products without a link (and no fallback) simply don't show the button

### Settings

| Setting | Description |
|---|---|
| Enabled | Master switch |
| Button text | Button label, e.g. `Buy on Amazon` |
| Button background colour / Text colour | Colours (`#RGB` or `#RRGGBB`) |
| Corner radius (px) | Radius; 0 = square, 999 = pill |
| Open in a new tab | New tab (recommended) |
| Show on all products | Show the button on every product |
| Global link URL | Global fallback link |
| Individual product links | Per-product link table (also manageable on the config page) |

See [Nop.ThemeKit.BuyOnAmazon/README.md](Nop.ThemeKit.BuyOnAmazon/README.md).

---

## Development notes

```
Nop-Plugins/
├── Nop.ThemeKit.RichBlogComments/     # plugin sources (csproj + plugin.json + sources + Views + logo)
├── Nop.ThemeKit.RichProductReview/    # plugin sources (same layout)
├── Nop.ThemeKit.LlmsTxt/              # plugin sources (same layout)
├── Nop.ThemeKit.BuyOnAmazon/          # plugin sources (same layout)
├── Nop.ThemeKit.Deals/               # plugin sources (same layout)
├── Nop.ThemeKit.BlogPaths/          # plugin sources (same layout)
├── LICENSE                            # MIT
└── README.md
```

- Naming convention: folder `Nop.ThemeKit.*`, namespace `Nop.Plugin.ThemeKit.*`, `SystemName` = `ThemeKit.*`, view paths `~/Plugins/<SystemName>/Views/...`
- All plugins are `BasePlugin` + `IWidgetPlugin` (public widget zones); admin configuration pages use `[AuthorizeAdmin]` + `Area(Admin)` controllers
- Only nopCommerce **5.00** is supported (its plugin API is not compatible with 4.x: `IWidgetPlugin.GetWidgetZonesAsync`, event consumers `IConsumer<T>.HandleEventAsync` etc. all have 5.00 signatures)
- Razor views are runtime-compiled: always verify that every `Model.X` / `asp-for="X"` reference in a plugin view exists on the bound model — a missing property only explodes at runtime
- Static assets (CSS/JS) referenced from plugin views must carry a version query string, e.g. `NopHtml.AddCssFileParts("~/Plugins/<SystemName>/Content/css/styles.css?v=5.00.5")` — CDNs (Cloudflare etc.) and browsers cache static files with long `max-age`; without changing the URL, users who install a new plugin version keep seeing the old styles. Bump the `?v=` value on every release. If an old release already shipped without it: purge the CDN cache for the asset path and hard-refresh the browser to recover (see the "静态资源缓存" section in the Deals plugin README for the full checklist)

## License

[MIT](LICENSE)

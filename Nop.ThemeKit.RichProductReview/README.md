# Nop.ThemeKit.RichProductReview

> nopCommerce **5.00** plugin: **product reviews with pictures** — image upload (live preview, per-image delete) on the product review form, pictures rendered inside each review, and an **Images** column in the native admin **Product reviews** list for review+picture moderation. The native review flow stays completely untouched.

## Features

- **Image upload**: "＋ Add pictures to your review" next to the review form — multi-file upload, live thumbnail preview, per-image delete
- **Pictures in reviews**: image grid rendered under the review text (click for full size)
- **Images column (admin)**: thumbnails inside the review row of the native Product reviews list (Content management → Catalog → Product reviews)
  - pending pictures are dimmed (tooltip "not approved yet"), click opens the full-size image
  - reviews without pictures show "—"
  - reloads automatically on paging / searching / sorting
- **Zero invasion**: pictures are staged via AJAX and attached automatically on `EntityInsertedEvent<ProductReview>`; the admin column is injected through the native `admin_product_review_list_buttons` widget zone — no native view is modified
- **URL auto-linking**: bare URLs in review text and the store reply are detected automatically and become clickable links (open in a new tab)
- **Delete cleanup**: deleting a review (single or bulk) removes its pictures (incl. the stored images); deleting a product cleans up the pictures of its reviews
- **Native picture pipeline**: pictures live in the nopCommerce `Picture` table (`IPictureService`), thumbnails handled natively
- **Moderation**: approve / hide / delete review+picture in the native list (hiding the review hides its pictures); picture-level approve / hide / delete on the plugin config page
- **Guests supported**: attachment is matched by CustomerId (guest accounts have ids too)
- **Auto cleanup**: staged pictures older than 24 hours are removed automatically

## Install

1. `dotnet build -c Release` (or pass `-p:NopRepoDir=<path-to-nopCommerce-sources>`)
2. Copy the `bin/Release/net10.0/` output to the site's `Plugins/ThemeKit.RichProductReview/` folder (without `Nop.*.dll` and `*.pdb`)
3. Admin area → Configuration → Plugins & Themes → install **ThemeKit Rich Product Review**

Uploading via the admin area also works: the zip must contain a single root folder `ThemeKit.RichProductReview/` with `plugin.json` inside.

Installation creates the `TK_RPR_ReviewPicture` table automatically (nopCommerce plugin migrations).

## Settings

| Setting | Default | Description |
|---|---|---|
| Enabled | ✅ | Master switch (turns off upload & pictures on the storefront; the admin images column stays available) |
| Auto-approve pictures | ✅ | Show uploaded pictures immediately; when off, pictures stay hidden on the product page until approved |
| Max images per review | `5` | Max images per review |
| Max image size (KB) | `2048` | Max size of a single image |
| Allowed file extensions | `jpg,jpeg,png,gif,webp` | Accepted extensions |
| Thumbnail size (px) | `200` | Thumbnail size in the review picture grid |
| Full-size target (px) | `1200` | Longest side of the opened image (0 = original) |

The bottom of the configuration page shows a **picture moderation list** (latest 50): approve / hide / delete (deleting also cleans up the `Picture` row).

## How it works

```
review form: pick pictures ──AJAX──▶ validate (extension/size/count) ──▶ IPictureService
                                                        └─▶ TK_RPR_ReviewPicture (ProductReviewId=0, staged)
                                                                 │
submit the review (native flow, untouched) ──▶ EntityInsertedEvent<ProductReview> ──┤ auto-attach
                                                                 ▼
                                   TK_RPR_ReviewPicture (ProductReviewId=review id)
                                    │                        │
review rendering ◀────────────────┘        admin images column ◀── bulk fetch per review id
```

- staged pictures older than **24 hours** are cleaned up; only pictures uploaded within **2 hours** before the review are attached
- pictures follow review visibility; `AutoApprove=false` hides unapproved pictures on the storefront
- the admin column always shows all pictures of a review (unapproved dimmed) for moderation

## Admin images column — how it is built

No nopCommerce native view is modified. The plugin injects a script through the native widget zone **`admin_product_review_list_buttons`** (buttons area of the Product reviews list page). The script extends the native DataTables definition (`#productreviews-grid`) with an **Images** column right after the **Review text** column and bulk-loads the pictures of the visible rows after every grid draw (`/Admin/RichProductReviewAdmin/Pictures?ids=...`).

- the column does not sort or search (`orderable:false, searchable:false`)
- the insert position is resolved from the DataTables column definition (`ReviewText`), with a localized-header DOM fallback — language/theme changes are fine
- paging, searching and inline editing of the native grid are unaffected

## Widget zones

| Zone | Purpose |
|---|---|
| `productreviews_page_top` | uploader injected into the review form |
| `productreviews_page_inside_review` | pictures grid inside each review |
| `admin_product_review_list_buttons` | "Images" column in the admin Product reviews list |

## Notes & limitations

- product reviews only; for blog comments use [Nop.ThemeKit.RichBlogComments](../Nop.ThemeKit.RichBlogComments) — both can be installed side by side
- ⚠️ If the legacy **ThemeKit Rich Comment** plugin (retired from this repo) is still installed, uninstall it or disable its product review image option — otherwise the product review form shows two uploaders
- uploader labels and hints are in English (`Views/PublicUpload.cshtml`, easy to customise)
- theme-agnostic: the uploader is relocated above the native form buttons, all styles are inline

## Folder layout

```
Nop.ThemeKit.RichProductReview/
├── Nop.ThemeKit.RichProductReview.csproj  # net10.0 (nopCommerce 5.00)
├── plugin.json                            # SupportedVersions: 5.00
├── RichProductReviewPlugin.cs             # plugin entry (IWidgetPlugin × 3 zones)
├── RichProductReviewSettings.cs           # settings + constants
├── Domain/                                # picture entity
├── Data/                                  # FluentMigrator mapping + installation migration
├── Services/                              # upload validation, attachment, moderation, cleanup
├── Infrastructure/                        # routes, DI, event consumers (auto-attach)
├── Controllers/                           # public AJAX + admin grid AJAX + configuration/moderation
├── Components/                            # uploader, pictures, admin column view components
├── Views/                                 # storefront widgets + admin column script + config page
└── logo.png
```

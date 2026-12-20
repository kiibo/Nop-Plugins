# Nop.ThemeKit.RichBlogComments

> nopCommerce **5.00** plugin: **blog comments with pictures & replies** — image upload (live preview, per-image delete) on the blog comment form, pictures rendered inside each comment, customer replies and store replies (one level deep), and an **Images** column in the native admin **Blog comments** list for comment+picture moderation. The native comment flow stays completely untouched.

## Features

- **Image upload**: "＋ Add pictures to your comment" next to the comment form — multi-file upload, live thumbnail preview, per-image delete
- **Pictures in comments**: image grid rendered under the comment text (click for full size)
- **Customer replies**: an inline reply form right under the comment (opened by the "Reply" link — no scrolling/jumping), **one level deep** (no nested threads)
  - replies are **moderated by default** (configurable) and follow the native "registered users only" and captcha settings
  - reply length limit configurable
- **Store replies**: written inline in the admin Blog comments grid, shown under the comment with a **Store** badge (multiple replies supported — Q&A style)
- **Reply moderation**: approve / hide / delete per reply inside the grid cell; a "Replies (latest 50)" card on the plugin config page
- **Images column (admin)**: thumbnails inside the comment row of the native Blog comments list
  - pending pictures are dimmed (tooltip "not approved yet"), click opens the full-size image
  - comments without pictures show "—"
  - reloads automatically on paging / searching / sorting
- **Zero invasion**: pictures are staged via AJAX and attached automatically on `EntityInsertedEvent<BlogComment>`; the admin column is injected through the native `admin_blog_comment_list_buttons` widget zone — no native view is modified
- **URL auto-linking**: bare URLs in comment text and replies are detected automatically and become clickable links (open in a new tab)
- **Delete cleanup**: deleting a comment (single, bulk, or via the native list) removes its pictures (incl. the stored images) and replies; deleting a blog post cleans up the data of its comments
- **Native picture pipeline**: pictures live in the nopCommerce `Picture` table (`IPictureService`), thumbnails handled natively
- **Guests supported**: attachment is matched by CustomerId (guest accounts have ids too)
- **Auto cleanup**: staged pictures older than 24 hours are removed automatically

## Install

1. `dotnet build -c Release` (or pass `-p:NopRepoDir=<path-to-nopCommerce-sources>`)
2. Copy the `bin/Release/net10.0/` output to the site's `Plugins/ThemeKit.RichBlogComments/` folder (without `Nop.*.dll` and `*.pdb`)
3. Admin area → Configuration → Plugins & Themes → install **ThemeKit Rich Blog Comments**

Uploading via the admin area also works: the zip must contain a single root folder `ThemeKit.RichBlogComments/` with `plugin.json` inside.

Installation creates the `TK_RBC_CommentPicture` and `TK_RBC_CommentReply` tables automatically (nopCommerce plugin migrations).

## Settings

| Setting | Default | Description |
|---|---|---|
| Enabled | ✅ | Master switch (turns off upload & pictures on the storefront; the admin images column stays available) |
| Auto-approve pictures | ✅ | Show uploaded pictures immediately; when off, pictures stay hidden on the blog post page until approved |
| Max images per comment | `5` | Max images per comment |
| Max image size (KB) | `2048` | Max size of a single image |
| Allowed file extensions | `jpg,jpeg,png,gif,webp` | Accepted extensions |
| Thumbnail size (px) | `200` | Thumbnail size in the comment picture grid |
| Full-size target (px) | `1200` | Longest side of the opened image (0 = original) |
| Customer replies | ✅ | Customers may reply to comments (one level deep) |
| Replies require approval | ✅ | Customer replies stay hidden until approved (store replies are always visible) |
| Max reply length | `1000` | Max reply length in characters |

The bottom of the configuration page shows moderation lists for **pictures** and **replies** (latest 50 each): approve / hide / delete (deleting a picture also cleans up the `Picture` row).

## How it works

```
comment form: pick pictures ──AJAX──▶ validate (extension/size/count) ──▶ IPictureService
                                                        └─▶ TK_RBC_CommentPicture (BlogCommentId=0, staged)
                                                                 │
submit the comment (native flow, untouched) ──▶ EntityInsertedEvent<BlogComment> ──┤ auto-attach
                                                                 ▼
                                   TK_RBC_CommentPicture (BlogCommentId=comment id)
                                    │                        │
comment rendering ◀────────────────┘        admin images column ◀── bulk fetch per comment id
```

- staged pictures older than **24 hours** are cleaned up; only pictures uploaded within **2 hours** before the comment are attached
- pictures follow comment visibility; `AutoApprove=false` hides unapproved pictures on the storefront
- the admin column always shows all pictures of a comment (unapproved dimmed) plus the reply block

### Replies

- replies are stored in `TK_RBC_CommentReply` (one level: a reply belongs to a comment, never to another reply)
- each comment carries its **own inline reply form** under the "Reply" link — opened in place, no scrolling
- one shared AJAX endpoint (`richblogcomment/reply`); captcha (when enabled for blog comments) is rendered inside each inline form — with reCAPTCHA v2 consider the widget quota, v3 or disabled captcha is recommended for blogs
- customer replies are hidden until approved (configurable); store replies (written in the admin grid) are always visible and carry a **Store** badge

## Admin images column — how it is built

No nopCommerce native view is modified. The plugin injects a script through the native widget zone **`admin_blog_comment_list_buttons`** (buttons area of the Blog comments list page). The script extends the native DataTables definition (`#comments-grid`) with an **Images** column right after the **Comment** column and bulk-loads pictures + replies for the visible rows after every grid draw (`/Admin/RichBlogCommentAdmin/Pictures?ids=...`).

- the column does not sort or search (`orderable:false, searchable:false`)
- the cell contains: thumbnails, a replies block (counts, per-reply approve / hide / delete) and an inline editor for store replies
- paging, searching and inline editing of the native grid are unaffected
- if the DataTables init patch ever misses (script timing changes), the script falls back to DOM column insertion — same result

## Widget zones

| Zone | Purpose |
|---|---|
| `blogpost_page_before_comments` | uploader injected into the comment form + reply behaviour script |
| `blogpost_page_inside_comment` | pictures grid, reply list and the inline reply form |
| `admin_blog_comment_list_buttons` | "Images" column (pictures + replies) in the admin Blog comments list |

## Notes & limitations

- blog comments only; for product reviews use [Nop.ThemeKit.RichProductReview](../Nop.ThemeKit.RichProductReview) — both can be installed side by side
- replies are **one level deep** (you can reply to a comment, not to a reply) — keeps threads sane
- uploader labels and hints are in English (`Views/PublicUpload.cshtml` / `Views/PublicPictures.cshtml`, easy to customise)
- theme-agnostic: the uploader is relocated above the native form buttons, all styles are inline

## Folder layout

```
Nop.ThemeKit.RichBlogComments/
├── Nop.ThemeKit.RichBlogComments.csproj  # net10.0 (nopCommerce 5.00)
├── plugin.json                           # SupportedVersions: 5.00
├── RichBlogCommentPlugin.cs              # plugin entry (IWidgetPlugin × 3 zones)
├── RichBlogCommentSettings.cs            # settings + constants
├── Domain/                               # picture & reply entities
├── Data/                                 # FluentMigrator mappings + installation migrations
├── Services/                             # upload validation, attachment, moderation, cleanup
├── Infrastructure/                       # routes, DI, event consumers (auto-attach)
├── Controllers/                          # public AJAX + admin grid AJAX + configuration/moderation
├── Components/                           # uploader, pictures+replies, admin column view components
├── Views/                                # storefront widgets + admin column script + config page
└── logo.png
```

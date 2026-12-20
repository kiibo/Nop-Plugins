# Changelog

## 5.00.5
- **URL auto-linking**: bare URLs in comment text and replies are detected automatically and open in a new tab (comment text is linkified client-side since the native view renders it; replies are linkified server-side; trailing punctuation is kept outside the link)
- **Delete cleanup**: deleting a comment (single, bulk or the native list) now also deletes its pictures (incl. the stored images) and replies; deleting a blog post cleans up the data of its comments (nopCommerce keeps those comments untouched, so the plugin removes its own rows)

## 5.00.4
- **Fixed the admin page crash** ("'AdminImagesColumnModel' does not contain a definition for 'AnchorTitle'"): the property was missing from the blog plugin model. Razor views are runtime-compiled, so `dotnet build` cannot catch this — a static model/view reference check is now part of the release routine
- **Inline reply forms**: the reply form now sits directly under each comment (opened in place by the "Reply" link) instead of one shared form at the top — no more scrolling/jumping. Captcha (when enabled) is rendered inside each inline form
- **README and changelog translated to English**

## 5.00.3
- **Customer replies**: "Reply" link under every comment with an inline reply form, replies shown one level deep (no nested threads), moderated by default (configurable), follows the native "registered users only" and captcha settings, configurable reply length
- **Store replies**: written inline in the admin Blog comments grid cell, shown under the comment with a "Store" badge (multiple replies supported)
- **Reply moderation**: approve / hide / delete per reply in the grid cell; "Replies (latest 50)" card on the config page
- New table `TK_RBC_CommentReply` (automatic migration, no breaking change)

## 5.00.2
- **Fixed the admin list load failure**: the images-column injector wrapped `$.fn.DataTable`/`$.fn.dataTable` without preserving their statics, so the native admin scripts (`$.fn.dataTable.tables()` in `admin.common.js`, `$.fn.DataTable.isDataTable()` in `admin.table.js`) threw during DOM-ready and aborted the jQuery ready chain before the grid could initialise — leaving the lists empty. Now only `$.fn.DataTable` is wrapped and the wrapper inherits all static members (verified against real DataTables)
- **English-only UI texts** (upload button / limits / error messages)

## 5.00.1
- Initial release: blog comment image upload, pictures inside comments, "Images" column in the admin Blog comments list

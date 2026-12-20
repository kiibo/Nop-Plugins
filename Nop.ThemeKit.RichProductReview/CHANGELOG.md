# Changelog

## 5.00.3
- **URL auto-linking**: bare URLs in review text and the store reply are detected automatically and open in a new tab (linkified client-side since the native views render them; trailing punctuation is kept outside the link)
- **Delete cleanup**: deleting a review (single or bulk) now also deletes its pictures (incl. the stored images); deleting a product cleans up the pictures of its reviews

## 5.00.2
- **Fixed the admin list load failure**: the images-column injector wrapped `$.fn.DataTable`/`$.fn.dataTable` without preserving their statics, so the native admin scripts (`$.fn.dataTable.tables()` in `admin.common.js`, `$.fn.DataTable.isDataTable()` in `admin.table.js`) threw during DOM-ready and aborted the jQuery ready chain before the grid could initialise — leaving the lists empty. Now only `$.fn.DataTable` is wrapped and the wrapper inherits all static members (verified against real DataTables)
- **English-only UI texts** (upload button / limits / error messages)

## 5.00.1
- Initial release: product review image upload, pictures inside reviews, "Images" column in the admin Product reviews list

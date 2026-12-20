## 更新记录

### 5.00.2
- **修复后台列表加载失败**：图片列注入脚本此前包装了 `$.fn.DataTable`/`$.fn.dataTable` 但未保留其静态方法（原生 `admin.common.js` 的 `$.fn.dataTable.tables()`、`admin.table.js` 的 `$.fn.DataTable.isDataTable()` 因此抛错，导致 Product reviews 列表无法初始化）。现在只包装 `$.fn.DataTable` 并完整继承静态成员，原生脚本不受影响（已用真实 DataTables 回归验证）
- **界面提示统一为英文**（上传按钮 / 限额提示 / 错误消息）

### 5.00.1
- 首个版本：商品评论图片上传、评论内显示图片、后台 Product reviews 列表"图片"列

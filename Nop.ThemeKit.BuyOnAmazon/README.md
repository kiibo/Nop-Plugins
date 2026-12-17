# Nop.ThemeKit.BuyOnAmazon

> nopCommerce **5.00** 插件：在商品详情页加购区域（PayPal 按钮之后）显示可自定义的 **"Buy on Amazon"** 跳转按钮，支持逐商品链接与全局兜底。

## 功能

- **逐商品链接**：在原生商品编辑表单中直接填写该商品的 Amazon 链接（新商品保存后自动挂接，无需二次编辑）
- **全局兜底**：可开启"所有商品显示按钮"，未单独设置的商品回退到全局链接（如 Amazon 店铺页 / 搜索结果页）
- **外观自定义**：按钮文字、背景色 / 文字色（预设色板 + 任意 `#RGB`/`#RRGGBB`）、圆角（0 = 直角，999 = 胶囊）、是否新标签页打开
- **无链接自动隐藏**：商品未设置链接（且无全局兜底）时按钮不显示，不影响原页面布局
- **主题无关**：按钮自动移动到 PayPal 按钮容器之后（脚本重定位，兼容 PayPal 按钮异步渲染）

## 安装

1. `dotnet build -c Release`（或通过 `-p:NopRepoDir=<nopCommerce源码目录>` 指定源码位置）
2. 将 `bin/Release/net10.0/` 输出复制到站点 `Plugins/ThemeKit.BuyOnAmazon/`（无需带 `Nop.*.dll` 框架程序集与 `*.pdb`）
3. 后台 → 配置 → 插件与主题 → 插件列表，安装 **ThemeKit buy on Amazon**

也支持后台"上传插件"安装：zip 内只放一个根目录 `ThemeKit.BuyOnAmazon/`，`plugin.json` 位于根目录内。

## 配置

后台插件配置页（Configuration）：

| 设置 | 默认 | 说明 |
|---|---|---|
| Enabled | ✅ | 总开关，关闭后所有商品页不显示按钮 |
| Button text | `Buy on Amazon` | 按钮文案 |
| Button background colour | `#FF9900` | 按钮背景色（预设色板或任意 hex） |
| Text colour | `#111111` | 按钮文字色 |
| Corner radius (px) | `999` | 圆角，0 = 直角，999 = 胶囊 |
| Open in a new tab | ✅ | 新标签页打开（推荐，保留商城页面） |
| Show on all products | ❌ | 所有商品显示按钮（无链接商品回退到全局链接） |
| Global link URL | 空 | 全局兜底链接 |

### 逐商品链接

两种方式均可维护：

1. **原生商品编辑页**：商品编辑表单内嵌面板直接填 Amazon 链接（保存即生效）
2. **插件配置页**：底部 Individual product links 表格，可增删改

优先级：**商品专属链接 > 全局兜底链接**；两者皆无则按钮隐藏。

## 说明与限制

- 按钮仅显示在商品详情页（`productdetails_add_info` 区块），位置在 PayPal 按钮之后
- 链接原样跳转，不做任何 Amazon 联盟参数处理（如需 `tag=` 联盟参数，请直接在链接里带上完整 URL）
- 目标框架 `net10.0`，仅支持 nopCommerce 5.00

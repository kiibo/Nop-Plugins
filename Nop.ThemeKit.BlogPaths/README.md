# Nop.ThemeKit.BlogPaths

> nopCommerce **5.00** 插件：博客文章使用语义化路径 **`/blog/{slug}`**（如 `/blog/my-post`），替代原来的平铺路径 `/{slug}`。站内链接、canonical、sitemap 全部自动改写，旧地址 **301** 跳转到新地址——对搜索引擎收录更友好。

## 为什么

| 之前 | 之后 |
|---|---|
| `/stroller-fan-search-trends-2026`（与商品/页面 URL 混在一起） | `/blog/stroller-fan-search-trends-2026` |

- **主题归类信号**：URL 层级清晰，用户与搜索引擎一眼看出这是博客内容
- **避免 slug 冲突**：博客、商品、分类不再抢同一个平铺地址
- **迁移安全**：301 + canonical 集中，权重无损传递，不会产生重复内容

> 说明：Google 官方口径是"URL 目录层级不是排名因素"，但语义化路径对点击率、站点结构、运维体验都有实际好处；关键是**全站一致 + 301 + canonical**，本插件三者都自动处理。

## 功能

- **博客文章路径加前缀**：`/blog/{slug}`（前缀可改，如 `/insights/{slug}`）
- **全站自动改写**：博客列表、首页博客 Widget、RSS、相关文章、**canonical 标签**、**sitemap** 中的博客链接
- **旧地址 301**：`/{slug}` → `/blog/{slug}`（可开关），文章改名后旧 slug 也 301 到新 slug
- **零核心改动**：只用 nop 官方路由钩子（`RouteUrlEvent` / `GenericRoutingEvent` + 复用 `SlugRouteTransformer`），与主题/其他插件兼容
- **不影响其他路径**：`/blog`（列表）、`/blog/tag/...`、`/blog/month/...`、`/blog/rss/...` 及商品/分类/页面 URL 均保持原样

## 安装

1. `dotnet build -c Release`（或 `-p:NopRepoDir=<nopCommerce源码目录>`）
2. 将 `bin/Release/net10.0/` 输出复制到站点 `Plugins/ThemeKit.BlogPaths/`（勿带 `Nop.*.dll` 与 `*.pdb`）
3. 后台 → 插件列表 → 安装 **ThemeKit Blog Paths**

也支持"上传插件"：zip 内单一根目录 `ThemeKit.BlogPaths/`，`plugin.json` 在根目录内。

## 配置

| 设置 | 默认 | 说明 |
|---|---|---|
| Enabled | ✅ | 总开关，关闭后恢复平铺路径 |
| URL path segment | `blog` | 路径前缀（2-20 位小写字母/数字/中划线），修改后需重启应用 |
| Redirect old flat URLs | ✅ | 旧地址 301 到新地址（上线后请保持开启） |

## 验证（安装后 1 分钟自查）

1. 打开 `/blog`，文章链接应为 `/blog/xxx`
2. 直接访问 `/blog/xxx` → 200 且内容是该文章（浏览器地址保持 `/blog/...`）
3. 访问旧地址 `/xxx` → **301** 跳转到 `/blog/xxx`
4. 查看页面源码：`<link rel="canonical" href=".../blog/xxx">`
5. `/sitemap.xml` 中博客 URL 为 `/blog/xxx`

## 说明与限制

- 前缀修改在应用重启后生效（路由在启动时注册）
- 多语言 SEO（`SeoFriendlyUrlsForLanguagesEnabled`）场景下生成的博客链接不带语言前缀，与 nop 默认 `RouteGenericUrlAsync` 输出一致
- 卸载后 URL 恢复平铺路径；如需保留新路径请勿卸载
- 目标框架 `net10.0`，仅支持 nopCommerce 5.00

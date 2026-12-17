# Nop.ThemeKit.LlmsTxt

> nopCommerce **5.00** 插件：为商城生成 **`/llms.txt`** 与 **`/llms-full.txt`**，并在**页脚加入 llms.txt / llms-full.txt 链接**，方便 AI Agent 获取网站信息。

按照 [llmstxt.org](https://llmstxt.org/) 标准输出 Markdown 文件：

| 文件 | 内容 |
|---|---|
| `/llms.txt` | 精简版：站点简介 + 各栏目链接清单，每项附一句话摘要 |
| `/llms-full.txt` | 完整版：每个页面/分类/品牌/商品/博客的**全文内容** |

## 功能

- **网站已有内容自动进入 llms 文件**：内容页（Topics：关于我们、隐私政策等）、分类、品牌、商品、博客文章，按配置自动收录
- **新增/修改内容自动进入 llms 文件**：
  - 监听商品/分类/品牌/内容页/博客的增删改事件，变更后下一次请求即重新生成
  - 另有 TTL 缓存兜底（默认 30 分钟自动重建）
- **页脚链接**：页脚显示 `llms.txt · llms-full.txt` 链接（文案可自定义）
- **`<head>` 发现标签**：`<link rel="alternate" type="text/plain">`，便于 AI 爬虫发现（可关闭）
- **后台配置页**：栏目开关、每栏目条目上限、摘要长度、缓存时间、站点摘要，并可实时预览两个文件、一键重建

## 安装

1. `dotnet build -c Release`（或用你现有的 nopCommerce 构建流程；通过 `-p:NopRepoDir=<nopCommerce源码目录>` 指定源码位置）
2. 将 `bin/Release/net10.0/` 下的输出复制到商城站点的 `Plugins/ThemeKit.LlmsTxt/` 目录
3. 后台 → 配置 → 插件与主题 → 插件列表，安装 **ThemeKit AI Info (llms.txt)**

安装后：

- 前台任意页面页脚出现 `llms.txt · llms-full.txt` 链接
- `/llms.txt`、`/llms-full.txt` 可直接访问（`text/plain; charset=utf-8`）

## 配置项

| 设置 | 默认 | 说明 |
|---|---|---|
| Enabled | ✅ | 总开关，关闭后两个文件返回 404 |
| Show footer links | ✅ | 页脚显示链接 |
| Footer link text | `AI 可读站点信息` | 页脚链接前的文案 |
| Add head discovery tags | ✅ | `<head>` 中输出 `<link rel="alternate" type="text/plain">` |
| Include pages / categories / brands / products / blog posts | ✅ | 各栏目是否收录 |
| Max items per section | `200` | 每栏目最多条目数（0 = 不限） |
| Summary length | `300` | `llms.txt` 中每项摘要最大字符数（`llms-full.txt` 始终为全文） |
| Cache lifetime (minutes) | `30` | 缓存时间；内容变更会立即触发重建 |
| Site summary | 空 | 文件头部 blockquote 简介；留空则按店铺名自动生成 |

## 更新机制

```
内容变更（后台保存商品/分类/品牌/内容页/博客）
        │
        ▼
事件消费者自动清空缓存（Infrastructure/LlmsTxtCacheInvalidator）
        │
        ▼
下一次 GET /llms.txt 或 /llms-full.txt 时按当前内容重新生成
```

即：**原有内容按当前内容写入文件，新增内容也会自动加入文件**，无需手动维护。

## 目录结构

```
Nop.ThemeKit.LlmsTxt/
├── Nop.ThemeKit.LlmsTxt.csproj      # 目标框架 net10.0（nopCommerce 5.00）
├── plugin.json                      # 插件清单（SupportedVersions: 5.00）
├── LlmsTxtPlugin.cs                 # 插件入口（IWidgetPlugin：footer + head 区块）
├── LlmsTxtSettings.cs               # 设置 + 常量
├── Controllers/
│   ├── LlmsTxtController.cs         # 公开路由：/llms.txt、/llms-full.txt
│   └── LlmsTxtConfigController.cs   # 后台配置页
├── Components/                      # 页脚链接、head 发现标签视图组件
├── Infrastructure/
│   ├── RouteProvider.cs             # 路由注册（优先于 SEO {SeName} 路由）
│   ├── LlmsTxtCacheInvalidator.cs   # 内容变更 → 自动重建
│   └── NopStartup.cs                # DI 注册
├── Models/
├── Services/
│   ├── ILlmsTxtService.cs
│   └── LlmsTxtService.cs            # 生成逻辑（HTML→纯文本、Markdown 组装、缓存）
├── Views/                           # 后台配置页 + 前台小部件视图
└── logo.png
```

## 说明与限制

- 输出语言跟随数据库中内容的默认语言文本
- 仅收录**已发布**内容（商品、分类、品牌、内容页、博客）
- 密码保护的内容页不收录
- 商品按目录顺序输出，未包含价格（价格随币种/税制变化，避免给 AI 错误信息）

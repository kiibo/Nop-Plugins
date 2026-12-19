# Nop-Plugins

nopCommerce **5.00** 插件集合（ThemeKit 系列） · Nopcommerce plugins for nopCommerce 5.00

| 插件 | 版本 | 一句话说明 |
|---|---|---|
| [Nop.ThemeKit.RichComment](Nop.ThemeKit.RichComment) | 5.00.1 | 富评论（带图评论）：商品评论 / 博客评论支持图片上传与带图显示，零侵入原生评论流程 |
| [Nop.ThemeKit.RichBlogComments](Nop.ThemeKit.RichBlogComments) | 5.00.1 | 博客带图评论：博客评论图片上传 + 带图显示，后台 Blog comments 列表新增"图片"列方便审核 |
| [Nop.ThemeKit.RichProductReview](Nop.ThemeKit.RichProductReview) | 5.00.1 | 商品带图评论：商品评论图片上传 + 带图显示，后台 Product reviews 列表新增"图片"列方便审核 |
| [Nop.ThemeKit.LlmsTxt](Nop.ThemeKit.LlmsTxt) | 5.00.1 | 生成 `/llms.txt` 与 `/llms-full.txt`，页脚加入 AI 可读站点信息链接，方便 AI Agent 获取网站信息 |
| [Nop.ThemeKit.BuyOnAmazon](Nop.ThemeKit.BuyOnAmazon) | 5.00.4 | 商品详情页 "Buy on Amazon" 跳转按钮，支持逐商品链接与全局兜底，外观可自定义 |

**环境要求**：nopCommerce 5.00（`SupportedVersions: ["5.00"]`，目标框架 `net10.0`）

---

## 构建（两个插件通用）

两个插件均通过 `NopRepoDir` 指向本地 nopCommerce 源码目录（项目引用 `Nop.Core` / `Nop.Services` / `Nop.Web.Framework`）：

```bash
# 准备 nopCommerce 5.00 源码（官方 5.00 发布版或 5.00-bug-fixes 分支均可）
git clone --depth 1 --branch 5.00-bug-fixes https://github.com/nopSolutions/nopCommerce.git

# 构建单个插件
cd Nop.ThemeKit.LlmsTxt        # 或 Nop.ThemeKit.BuyOnAmazon
dotnet build -c Release -p:NopRepoDir=/path/to/nopCommerce
```

> 不传 `-p:NopRepoDir` 时，默认取 `..\..\..\projects\nopCommerce`（相对插件目录三级向上）。

产物位于 `bin/Release/net10.0/`。

## 安装（两个插件通用）

**方式 A — 后台上传（推荐）**

按 nopCommerce 插件上传规则打包 zip：**zip 内只有一个根目录**，目录名 = 插件 `SystemName`，`plugin.json` 位于该根目录内：

```
ThemeKit.LlmsTxt/            ← 根目录（= SystemName）
├── Nop.ThemeKit.LlmsTxt.dll
├── Nop.ThemeKit.LlmsTxt.deps.json
├── plugin.json
├── logo.png
├── Views/
└── refs/
```

然后：后台 → 配置 → 插件与主题 → **上传插件** 选择该 zip → 在插件列表 **安装**。

**方式 B — 手动部署**

把 `bin/Release/net10.0/` 输出复制到站点 `Plugins/<SystemName>/` 目录（如 `Plugins/ThemeKit.LlmsTxt/`），重启站点，再在后台安装。

> 部署时无需包含 `Nop.Core.dll` / `Nop.Services.dll` 等框架程序集（站点自带；重复携带会触发插件冲突检测），也无需 `*.pdb`。

---

## Nop.ThemeKit.RichComment — 富评论（带图评论）

在原生**商品评论**与**博客评论**基础上增加图片上传（即时预览、逐张删除）与带图显示，完全不侵入原生评论提交流程。

### 功能

- **图片上传**：评论表单旁"＋ 添加图片"，多选上传、缩略图预览、逐张删除，扩展名/大小/数量可配置
- **带图显示**：图片网格渲染在评论内容下方（点开看大图）
- **零侵入**：图片 AJAX 暂存，提交评论时由事件消费者自动挂接（`EntityInsertedEvent<ProductReview/BlogComment>`）
- **原生图片管线**：图片存 nopCommerce `Picture` 表（`IPictureService`），缩略图自动处理
- **审核可控**：自动通过 / 人工审核（后台列表：通过、隐藏、删除）
- **自动清理**：暂存超过 24 小时未提交的图片自动清除

详见 [Nop.ThemeKit.RichComment/README.md](Nop.ThemeKit.RichComment/README.md)。

---

## Nop.ThemeKit.RichBlogComments — 博客带图评论（含后台图片列）

只做博客场景的带图评论：博客评论表单**图片上传**（即时预览）、评论内**显示图片**，并在后台 **Content management → Blog → Blog comments** 列表里自动新增 **Images** 列（缩略图直接落在评论行内），"评论 + 图片"一眼看清，审核更直观。

- **零侵入**：图片 AJAX 暂存，提交评论时事件消费者自动挂接（`EntityInsertedEvent<BlogComment>`）；后台列表通过原生 widget 区块 `admin_blog_comment_list_buttons` 注入，不改任何 nopCommerce 原生视图
- **图片列**：未过审图片半透明（悬停提示）、点开大图、无图显示"—"；翻页 / 搜索 / 排序后自动重新加载
- **审核**：原生列表直接通过 / 隐藏 / 删除评论；插件配置页可按图片通过 / 隐藏 / 删除
- **限额**：每评论图片数、单张大小、扩展名、缩略图 / 大图尺寸可配置

> ⚠️ 与 ThemeKit.RichComment 的"博客图片"功能重叠，两个插件同时安装时请在 Rich Comment 里关闭 "Images on blog comments"。

详见 [Nop.ThemeKit.RichBlogComments/README.md](Nop.ThemeKit.RichBlogComments/README.md)。

---

## Nop.ThemeKit.RichProductReview — 商品带图评论（含后台图片列）

商品页评论模块的带图评论：评论表单**图片上传**（即时预览、逐张删除）、评论内**显示图片**，并在后台 **Content management → Catalog → Product reviews** 列表里自动新增 **Images** 列（缩略图直接落在评论行内），审核更直观。

- **零侵入**：图片 AJAX 暂存，提交评论时事件消费者自动挂接（`EntityInsertedEvent<ProductReview>`）；后台列表通过原生 widget 区块 `admin_product_review_list_buttons` 注入，不改任何 nopCommerce 原生视图
- **图片列**：未过审图片半透明（悬停提示）、点开大图、无图显示"—"；翻页 / 搜索 / 排序后自动重新加载
- **审核**：原生列表直接通过 / 隐藏 / 删除评论；插件配置页可按图片通过 / 隐藏 / 删除
- **限额**：每评论图片数、单张大小、扩展名、缩略图 / 大图尺寸可配置
- 与 [Nop.ThemeKit.RichBlogComments](Nop.ThemeKit.RichBlogComments) 互不冲突，可同时安装；与 ThemeKit.RichComment 的"商品评论图片"重叠，同装时请在 Rich Comment 里关闭 "Images on product reviews"

详见 [Nop.ThemeKit.RichProductReview/README.md](Nop.ThemeKit.RichProductReview/README.md)。

---

## Nop.ThemeKit.LlmsTxt — AI 可读站点信息（llms.txt）

为商城生成 [llmstxt.org](https://llmstxt.org/) 标准的两份 Markdown 文件，供 AI Agent 抓取网站信息：

| 文件 | 内容 |
|---|---|
| `/llms.txt` | 精简版：站点简介 + 各栏目链接清单，每项附一句话摘要 |
| `/llms-full.txt` | 完整版：每个页面 / 分类 / 品牌 / 商品 / 博客的全文内容 |

### 功能

- **网站已有内容自动进入 llms 文件**：内容页（关于我们、隐私政策等 Topics）、分类、品牌、商品、博客文章，按配置自动收录
- **新增 / 修改内容自动进入 llms 文件**：监听商品、分类、品牌、内容页、博客的增删改事件，变更后下一次请求即重新生成；另有 TTL 缓存兜底（默认 30 分钟）
- **页脚链接**：页脚显示 `llms.txt · llms-full.txt`（文案可自定义）
- **`<head>` 发现标签**：输出 `<link rel="alternate" type="text/plain">`，便于 AI 爬虫发现（可关闭）
- **后台配置页**：栏目开关、条目上限、摘要长度、缓存时间、站点摘要，实时预览两份文件、一键重建

### 配置项

| 设置 | 默认 | 说明 |
|---|---|---|
| Enabled | ✅ | 总开关，关闭后两文件返回 404 |
| Show footer links / Footer link text | ✅ / `AI 可读站点信息` | 页脚链接与文案 |
| Add head discovery tags | ✅ | `<head>` 发现标签 |
| Include pages / categories / brands / products / blog posts | ✅ | 各栏目是否收录 |
| Max items per section | `200` | 每栏目条目上限（0 = 不限） |
| Summary length | `300` | `llms.txt` 摘要最大字符数 |
| Cache lifetime (minutes) | `30` | 缓存时间；内容变更立即触发重建 |
| Site summary | 空 | 文件头部简介，留空按店铺名自动生成 |

### 上线验证

1. `https://域名/llms.txt`、`https://域名/llms-full.txt` 可访问（`text/plain`）
2. 页脚出现 `llms.txt · llms-full.txt` 链接，`<head>` 有发现标签
3. 后台新增一个商品 → 刷新 `/llms.txt`，新商品立即出现

详见 [Nop.ThemeKit.LlmsTxt/README.md](Nop.ThemeKit.LlmsTxt/README.md)。

---

## Nop.ThemeKit.BuyOnAmazon — 商品页 "Buy on Amazon" 按钮

在商品详情页加购区域（PayPal 按钮之后）显示可自定义的 "Buy on Amazon" 跳转按钮，把站外流量导向 Amazon 成交。

### 功能

- **逐商品链接**：在原生商品编辑表单中直接填写该商品的 Amazon 链接（无需单独页面来回切换）
- **全局兜底**：可开启"所有商品显示按钮"，未单独设置的商品回退到全局链接（如 Amazon 店铺 / 搜索页）
- **外观自定义**：按钮文字、背景色 / 文字色（预设色板 + 任意十六进制）、圆角、是否新标签页打开
- **无链接自动隐藏**：商品未设置链接（且无全局兜底）时按钮不显示，不影响原页面

### 配置项

| 设置 | 说明 |
|---|---|
| Enabled | 总开关 |
| Button text | 按钮文案，如 `Buy on Amazon` / `去 Amazon 购买` |
| Button background colour / Text colour | 颜色（`#RGB` 或 `#RRGGBB`） |
| Corner radius (px) | 圆角，0 = 直角，999 = 胶囊 |
| Open in a new tab | 新标签页打开（推荐） |
| Show on all products | 所有商品显示按钮 |
| Global link URL | 全局兜底链接 |
| Individual product links | 逐商品链接管理表（在配置页也可增删改） |

详见 [Nop.ThemeKit.BuyOnAmazon/README.md](Nop.ThemeKit.BuyOnAmazon/README.md)。

---

## 开发说明

```
Nop-Plugins/
├── Nop.ThemeKit.RichComment/           # 插件源码（csproj + plugin.json + 源码 + Views + logo）
├── Nop.ThemeKit.RichBlogComments/      # 插件源码（同上）
├── Nop.ThemeKit.RichProductReview/     # 插件源码（同上）
├── Nop.ThemeKit.LlmsTxt/               # 插件源码（同上）
├── Nop.ThemeKit.BuyOnAmazon/          # 插件源码（同上）
├── LICENSE                          # MIT
└── README.md
```

- 命名约定：目录 `Nop.ThemeKit.*`，命名空间 `Nop.Plugin.ThemeKit.*`，`SystemName` = `ThemeKit.*`，视图路径 `~/Plugins/<SystemName>/Views/...`
- 两个插件均为 `BasePlugin` + `IWidgetPlugin`（挂前台 widget 区块），后台配置页走 `[AuthorizeAdmin]` + `Area(Admin)` 控制器
- 支持版本仅 nopCommerce **5.00**（其插件 API 与 4.x 不兼容：`IWidgetPlugin.GetWidgetZonesAsync`、事件消费者 `IConsumer<T>.HandleEventAsync` 等均为 5.00 签名）

## License

[MIT](LICENSE)

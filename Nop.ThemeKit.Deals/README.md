# Nop.ThemeKit.Deals

> nopCommerce **5.00** 插件：**Discover Better Deals** —— 优惠（Deal）采集、验证、发布与分析一体化。前台可控制是否显示在主页及显示位置，后台四大模块：Deal Collector / Deal Validator / Deal Publisher / Deal Analytics，3 张核心表：`TK_Deals_Deal`、`TK_Deals_PriceHistory`、`TK_Deals_Click`。

## 功能

### 前台

- **主页 Widget**：`Discover Better Deals - Find useful products, real savings and smarter buying ideas`（标题/副标题可改），可开关、可选显示位置（主页顶部 / 分类前 / 畅销前 / 商品前 / 主页底部）；标题居中，卡片行居中不贴左边缘，仅 1 条优惠时自动切换为居中横向特惠卡，桌面/平板/手机自适应（版本 5.00.3 UI 优化，5.00.4 修复静态资源缓存导致UI不更新，5.00.6 详情页/列表页采用暖石色卡片风UI（参考 sales-aholic），5.00.8 修复CSS语法错误导致的布局塌陷+CDN缓存污染（全新?v=参数），价格块/信息层次/移动端排版优化，5.00.7 修复 MySQL 下旧表重装报 "Key column 'SeName' doesn't exist" 的迁移缺陷）
- **产品图片**：Widget 卡片、列表页、详情页展示商品图（录入/提交时填 Image URL；未填时显示中性占位图）
- **自动生成英文优惠页**：
  - `/deals` —— 优惠列表（分类导航 + 搜索 + 分页）
  - `/deals/category/{categoryId}` —— 分类聚合页（按商城 Category 分组）
  - `/deal/{seo-slug}` —— 优惠详情页（折扣、优惠券码、有效期、验证价格、相关推荐），URL 为 SEO 友好的 `/deal/{日期}-{平台}-{产品名}`，如 `/deal/2026-12-30-amazon-baseus-picogo-power-bank-5000mah`；旧式 `/deal/{id}` 自动 301 到新 URL，已收录链接不失权
  - `/deal/{id}/buy` —— 带点击跟踪的购买跳转（Affiliate URL 优先，回退 Amazon URL）
- **SEO Metadata 自动生成（英文）**：每页独立 `<title>` / meta description / meta keywords / canonical / Open Graph + schema.org Product JSON-LD
- 主题无关、纯自包含样式（`Content/css/styles.css`）

### 后台 4 个模块

| 模块 | 功能 |
|---|---|
| **1. Deal Collector** | 人工录入（ASIN、商品名、描述、分类、Amazon/联盟链接、折扣类型/幅度、优惠券码、来源、有效期）；接收**授权数据源与供应商**通过 `POST /deals-api/submit` 提交的优惠信息（JSON + Token，落库为 Pending）；列表支持搜索 / 状态 / 分类 / 来源过滤与分页 |
| **2. Deal Validator** | **商品匹配**（按名称/SKU/ASIN 匹配商城商品，一键记录验证价格）、**ASIN 检查**（格式、唯一性、URL-ASIN 一致性）、**优惠验证**（折扣字段一致性、优惠券码、链接合法性、价格验证记录）、**有效期管理**（起止日期检查、+7/+30 天延期、立即过期、批准发布 / 驳回） |
| **3. Deal Publisher** | 自动生成英文优惠页面（列表 / 分类 / 详情），**分类**聚合（按商城 Category），**SEO Metadata** 预览（title / description / keywords 逐条展示），发布 / 取消发布 / 页面预览 |
| **4. Deal Analytics** | **页面访问**记录、**购买链接点击**记录（含 campaign 归因）、**过期优惠比例**、点击率（CTR）、Top 优惠、按日流量、campaign 分布、最近活动；一键运行过期巡检 |

## 数据库（3 张核心表）

| 表 | 列 |
|---|---|
| `TK_Deals_Deal` | Id, Asin, ProductName, ImageUrl, Description, CategoryId, AmazonUrl, AffiliateUrl, DiscountType, DiscountPercent, CouponCode, Source, Status, StartDate, ExpireDate, CreatedOnUtc |
| `TK_Deals_PriceHistory` | Id, DealId, Price, OriginalPrice, RecordedOnUtc, VerificationSource |
| `TK_Deals_Click` | Id, DealId, ClickedOnUtc, Referrer, Campaign |

- `CategoryId` 关联商城自带的 Category 表（无需额外分类表）
- `Status`：`Pending`(待验证) / `Active`(已发布) / `Rejected`(已驳回) / `Expired`(已过期) / `Disabled`(手动下架)
- `DiscountType`：`PercentOff` / `FixedAmount` / `CouponCode` / `BuyOneGetOne` / `FreeShipping` / `Other`
- `DealClick.Campaign` 约定：`"page-view"` 行 = 页面访问；其他值 = 购买链接点击（`?campaign=` 参数，缺省 `"direct"`）
- 索引：Deal(Asin / Status+ExpireDate / CategoryId)、PriceHistory(DealId)、Click(DealId+ClickedOnUtc)

## 供应商 / 数据源提交 API

```
POST /deals-api/submit
X-Deals-Token: <Settings 中配置的 ApiToken>
Content-Type: application/json

{
  "asin": "B01N5G5RNX",
  "productName": "Wireless Headphones",
  "imageUrl": "https://m.media-amazon.com/images/I/your-image.jpg",
  "description": "Noise cancelling, 30h battery",
  "categoryId": 12,
  "amazonUrl": "https://www.amazon.com/dp/B01N5G5RNX",
  "affiliateUrl": "https://www.amazon.com/dp/B01N5G5RNX?tag=yourtag-20",
  "discountType": "PercentOff",
  "discountPercent": 25,
  "couponCode": "",
  "source": "supplier-acme",
  "startDate": "2026-12-22",
  "expireDate": "2027-01-31"
}
```

- Token 也可放在 body 的 `token` 字段；比较使用定长时间哈希比较
- `source` 必须在 Settings 的 **Authorized sources** 列表中（列表为空则不限制）
- 提交成功 → 落库为 `Pending`，经 **Deal Validator** 批准后发布
- 返回：`{ "success": true, "dealId": 42, "message": "..." }` / 失败时 `400/401/403` + `errors[]`

## 安装

1. `dotnet build -c Release`（或通过 `-p:NopRepoDir=<nopCommerce源码目录>` 指定源码位置）
2. 将 `bin/Release/net10.0/` 输出复制到站点 `Plugins/ThemeKit.Deals/`（无需带 `Nop.*.dll` 框架程序集与 `*.pdb`）
3. 后台 → 配置 → 插件与主题 → 插件列表，安装 **ThemeKit Deals**

也支持后台"上传插件"安装：zip 内只放一个根目录 `ThemeKit.Deals/`，`plugin.json` 位于根目录内。

## 配置

后台插件配置页（Settings 标签页）：

| 设置 | 默认 | 说明 |
|---|---|---|
| Enabled | ✅ | 总开关，关闭后前台 Widget 与优惠页全部下线 |
| Show on home page | ✅ | 是否显示在主页 |
| Home page position | 顶部 | 显示位置：主页顶部 / 分类前 / 畅销前 / 商品前 / 主页底部 |
| Deals in the widget | `6` | 主页 Widget 展示条数 |
| Listing page size | `12` | 列表页每页条数 |
| Frontend title | `Discover Better Deals` | 前台标题（页面 `<title>` = 标题 - 副标题） |
| Frontend subtitle | `Find useful products, real savings and smarter buying ideas` | 前台副标题 |
| Buy button text | `Get This Deal` | 购买按钮文案 |
| Show coupon codes | ✅ | 详情页展示优惠券码 |
| Submission API enabled | ✅ | 是否接收供应商/数据源提交 |
| Submission API token | 空 | 提交鉴权 Token（为空则拒绝所有提交） |
| Authorized sources | 空 | 授权来源白名单（逗号分隔；空 = 不限） |
| Expiry check interval | `60` 分钟 | 定时任务"Deal expiry check"巡检周期（自动过期） |

## 5.01.0 功能

- **实际折扣价**：每条优惠可填 Deal price（现价）与 Original price（原价）——卡片与详情页显示大号加粗现价 + 划线原价 + 绿色 "N% off" 标签（百分比自动按两价计算）；不填价格时回退到折扣标签展示
- **列表页精简**：移除搜索框（每日少量优惠的场景不需要）
- **自由大类**：类目改为自由文本（如 Cooling、Power Banks），后台输入框带已有大类联想（datalist），前台列表页按大类分组筛选——不再依赖商店商品分类
- **访客国家限制（IP）**：后台可开关，默认开启且仅 **US、CA** 可见。国家判定读取 CDN 请求头（Cloudflare 的 `CF-IPCountry`，站点走 Cloudflare 代理时每个请求自动携带）；非允许国家访问时首页 Widget 不渲染、`/deals` 与 `/deal/*` 返回 404；可配置允许国家列表（留空=全球模式，为后续开放全球预留）、请求头名称、"无法判定国家时是否显示"开关。后台与提交 API 不受限制
- **多语言**：前台全部固定文案（按钮、标签、提示）已资源化（en 默认 + es-MX 西语随插件安装，可在 后台 → Languages → Locale resources 中自定义/新增语言）；切换商店语言即切换文案。优惠内容本身仍为录入时的原文
- **自定义跳转按钮文字**：每条优惠可单独设置购买按钮文字（如 `Go to Woot!`），留空用全局默认（`Get This Deal`）
- **标题/副标题多语言**：Widget 与 /deals 页的 Heading/Subtitle 按访客语言显示（资源 `Plugins.ThemeKit.Deals.Public.Heading` / `.SubHeading`，缺省回退配置值）；后台配置页可为每种语言分别编辑
- **详情页精简**：移除 "View product details on Amazon" 链接（跳转统一走购买按钮）
- **Amazon 联盟披露**：详情页、列表页与首页 Widget 底部显示联盟声明（"As an Amazon Associate, we earn from qualifying purchases..." + 价格以 Amazon 为准提示）——满足 Amazon Associates 运营协议对含联盟链接页面的披露要求；后台可开关、可自定义文案，默认文案已本地化（en/es-MX）
- **ASIN 可选**：优惠不再强制 ASIN（Woot 等非 Amazon 商家不填即可，Validator 显示通过不再报错误；填了但格式不对仅警告不阻塞发布）；Amazon deal 填 ASIN 仍可按 ASIN 自动取图、防重复
- **站点间 deals 同步**：在另一个也装了本插件的网站上，后台 → Import from site → 填源站 URL 与 API token（源站 Settings → Submission API 中启用并复制）→ Fetch deals → 勾选需要的 → Import selected。导入的 deal 记录来源（SourceSite + SourceDealId），重复导入自动去重，可选"更新已导入的"实现增量同步；多语言内容按语言 culture 匹配导入；可选直接发布或进入待审。源站只需开启 API（GET /deals-api/export 随插件提供），全程只读拉取，无需互相信任后台账号
- **统一购买链接**：后台只保留一个 "Product / purchase link" 字段（AffiliateUrl）——可指向 Amazon、Woot 或任意独立站；旧 AmazonUrl 字段已弃用（数据库列保留，升级时自动把旧数据的链接搬入 AffiliateUrl）；slug 平台段按链接域名推导（woot.com→woot、amazon→amazon、bestbuy.com→bestbuy 等）
- **从链接抓取产品信息**：后台 Edit Deal 表单粘贴产品/联盟链接 → Fetch 按钮自动跟随跳转（含 mavely.app.link 等深链）→ 抓取 og:title / og:description / og:image 预填产品名、描述、图片、URL；已有值的字段不覆盖；Cloudflare / 反爬拦截的页面会给出明确错误提示（实测 Woot 页面可完整抓取，Target/Walmart/BestBuy 会被拦）；含内网地址防护
- **分享**：列表卡片右上角分享图标、详情页 Share 按钮，点击弹出 "Share deal" 弹窗——Copy link（一键复制链接）+ Facebook 分享，文案随语言本地化
- **优惠内容多语言**：后台录入页可为每条优惠按语言填写翻译（产品名 / 描述 / 购买按钮文字）；前台按访客当前语言显示对应翻译，未填写的项自动回退基础值；翻译存独立表 `TK_Deals_DealLocale`（NoMatter 迁移自动建表）

## 说明与限制

- 优惠页 URL：`/deals`、`/deals/category/{id}`、`/deal/{seo-slug}`、`/deal/{id}/buy`（优先级高于 `{SeName}` 通用路由）；SEO slug 在优惠首次保存时生成（日期=创建日期 UTC + 平台=amazon/来源 + 产品名），之后保持不变，产品改名不会破坏已收录 URL；旧数据首次读取时自动补齐（版本 5.00.5 迁移自动加列）
- 商品图片支持绝对 `http(s)` 图片 URL（Amazon 图 / CDN 图均可）；从 5.00.1 升级无需重装，应用启动时自动加列（版本 5.00.2 迁移）
- 购买跳转仅允许绝对 `http(s)` URL（防开放重定向）；录入与提交文本自动剥离 HTML
- 日期按 **UTC** 处理；过期优惠自动转 `Expired`（定时任务 + 每次查询双重兜底，前台永不展示过期优惠）
- 卸载保留数据表（价格/点击历史不丢失），仅移除设置、资源、Widget 注册与定时任务
- 目标框架 `net10.0`，仅支持 nopCommerce 5.00

## 注意事项：静态资源缓存（升级后 UI 不生效必看）

**现象**：覆盖安装新版后，页面 HTML 已是新版本，但样式仍是旧的。

**原因**：`Content/css/styles.css` 等静态文件被 CDN（如 Cloudflare）以 `cache-control: max-age=31536000` 缓存，浏览器同样长期缓存；文件名不变则新旧内容无法区分。

**处理**：

1. 插件视图引用静态资源时必须带版本查询串：`NopHtml.AddCssFileParts("~/Plugins/ThemeKit.Deals/Content/css/styles.css?v=5.00.5")` —— 每次发布新版本同步更新 `?v=` 值，URL 变化会同时击穿 CDN 与浏览器缓存（本插件自 5.00.4 起已内置）；
2. 若旧版本未带版本参数：先在 Cloudflare 后台 Caching → Configuration → **Purge Cache**（Purge Everything 或按 URL 清除 `/Plugins/ThemeKit.Deals/Content/css/*`），再强制刷新浏览器（Ctrl+F5）；
3. 验证方法：`curl -I "https://域名/Plugins/ThemeKit.Deals/Content/css/styles.css?nocache=123"`，对比带随机参数与不带参数的响应内容/`cf-cache-status`，即可判断源站文件是否为新、CDN 是否在投喂旧缓存。

## 注意事项：数据库迁移（新增列/索引必看）

**现象**：MySQL 环境走"卸载 → 删除 → 重装"流程时安装报错 `Key column 'SeName' doesn't exist in table`，插件安装失败。

**原因**（nopCommerce 迁移机制的三个特性叠加）：

1. 本插件卸载**保留数据表** → 重装时表已存在但还是旧结构，`CreateTableIfNotExists` 是空操作，**不会补新列**；
2. 安装迁移（`[NopMigration(..., Installation)]`）里若直接对新列建索引，而列还不存在 → MySQL 直接报 `Key column ... doesn't exist`（SQLite 更阴险：带引号的 `CREATE INDEX` 会静默成功，留下引用不存在列的悬空索引）；
3. 安装时 nopCommerce 对 Update 迁移**只记录版本不执行**（`ApplyUpMigrations(assembly, Update, commitVersionOnly: true)`）→ 指望 Update 迁移在安装时补列是行不通的。

**规范**（本插件自 5.00.7 起已遵循）：

1. **加列的迁移必须用默认的 `MigrationProcessType.NoMatter`**（不写第三个参数即可）——安装和更新时都会真实执行，且内部用 `Column(...).Exists()` / `Index(...).Exists()` 守卫保证幂等；
2. **安装迁移里对新列建索引前必须先检查列存在**：`if (Schema.Table(t).Column(nameof(Entity.NewCol)).Exists()) CreateDealIndex(...)`；
3. 发布前用真实数据库验证四条路径：全新安装、旧结构表重装（卸载保留表的场景）、纯升级、重复执行幂等。

**每次发版检查清单**：所有视图中的 `styles.css?v=x.y.z` 必须与 plugin.json 的版本号一致——5.02.3 发布时忘记递增 `?v=`（停留在 5.01.0），CDN 继续投喂旧 CSS，新增样式全部丢失。发布前 `grep -rn "styles.css?v=" Views/` 自查。

**另一个真实教训（CDN 缓存投毒）**：5.00.6 发布前，开发时用最终 URL `styles.css?v=5.00.6` 探测过生产环境（当时源站还是旧文件），CDN 把**旧内容**以这个 URL 缓存了下来；用户安装新版后新视图恰好引用 `?v=5.00.6` → 所有访客拿到被污染的旧 CSS，新 UI 完全无样式。规则：**新版本的 `?v=` 值在新版本部署完成前，绝不能以最终形式请求生产环境**（探测时用随机参数如 `?v=5.00.8&probe=123`）；若已污染，只能换新的 `?v=` 值重新发版。

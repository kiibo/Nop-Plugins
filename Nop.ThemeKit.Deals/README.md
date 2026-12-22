# Nop.ThemeKit.Deals

> nopCommerce **5.00** 插件：**Discover Better Deals** —— 优惠（Deal）采集、验证、发布与分析一体化。前台可控制是否显示在主页及显示位置，后台四大模块：Deal Collector / Deal Validator / Deal Publisher / Deal Analytics，3 张核心表：`TK_Deals_Deal`、`TK_Deals_PriceHistory`、`TK_Deals_Click`。

## 功能

### 前台

- **主页 Widget**：`Discover Better Deals - Find useful products, real savings and smarter buying ideas`（标题/副标题可改），可开关、可选显示位置（主页顶部 / 分类前 / 畅销前 / 商品前 / 主页底部）
- **产品图片**：Widget 卡片、列表页、详情页展示商品图（录入/提交时填 Image URL；未填时显示中性占位图）
- **自动生成英文优惠页**：
  - `/deals` —— 优惠列表（分类导航 + 搜索 + 分页）
  - `/deals/category/{categoryId}` —— 分类聚合页（按商城 Category 分组）
  - `/deal/{id}` —— 优惠详情页（折扣、优惠券码、有效期、验证价格、相关推荐）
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

## 说明与限制

- 优惠页 URL：`/deals`、`/deals/category/{id}`、`/deal/{id}`、`/deal/{id}/buy`（优先级高于 `{SeName}` 通用路由）
- 商品图片支持绝对 `http(s)` 图片 URL（Amazon 图 / CDN 图均可）；从 5.00.1 升级无需重装，应用启动时自动加列（版本 5.00.2 迁移）
- 购买跳转仅允许绝对 `http(s)` URL（防开放重定向）；录入与提交文本自动剥离 HTML
- 日期按 **UTC** 处理；过期优惠自动转 `Expired`（定时任务 + 每次查询双重兜底，前台永不展示过期优惠）
- 卸载保留数据表（价格/点击历史不丢失），仅移除设置、资源、Widget 注册与定时任务
- 目标框架 `net10.0`，仅支持 nopCommerce 5.00

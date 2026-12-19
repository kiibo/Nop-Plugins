# Nop.ThemeKit.RichProductReview

> nopCommerce **5.00** 插件：**商品带图评论** —— 商品评论表单支持**图片上传**（即时预览、逐张删除），评论内**显示图片**，并在后台 **Product reviews 列表新增"图片"列**，一眼看清"评论 + 图片"，方便审核。完全不侵入原生评论提交流程。

## 功能

- **商品评论图片上传**：商品页评论表单旁"＋ Add pictures to your review"，多选上传、缩略图预览、逐张删除
- **带图显示**：图片网格渲染在评论内容下方（点击看大图）
- **后台图片列**：后台 → 内容管理 → 目录 → **Product reviews** 列表，在"评论内容"列后自动多出 **Images** 列，缩略图直接显示在该评论行内
  - 未过审图片半透明显示（悬停提示"未审核"），点缩略图开大图
  - 无图片的评论显示"—"，有无图片一目了然
  - 翻页 / 搜索 / 排序后自动重新加载
- **零侵入**：图片 AJAX 暂存，提交评论时由事件消费者自动挂接（`EntityInsertedEvent<ProductReview>`），原生表单、提交流程、审核开关均不改动
- **原生图片管线**：图片存 nopCommerce `Picture` 表（`IPictureService`），缩略图自动处理
- **审核可控**：自动通过 / 人工审核
  - 后台列表（原生）：直接通过 / 隐藏 / 删除**评论**（评论隐藏 = 图片随之不展示）
  - 插件配置页：图片级通过 / 隐藏 / 删除
- **访客可用**：挂接按 CustomerId（游客账号也有 ID）匹配，支持游客评论场景
- **自动清理**：暂存超过 24 小时未提交的图片自动清除

## 安装

1. `dotnet build -c Release`（或通过 `-p:NopRepoDir=<nopCommerce源码目录>` 指定源码位置）
2. 将 `bin/Release/net10.0/` 输出复制到站点 `Plugins/ThemeKit.RichProductReview/`（无需带 `Nop.*.dll` 与 `*.pdb`）
3. 后台 → 配置 → 插件与主题 → 插件列表，安装 **ThemeKit Rich Product Review**

也支持后台"上传插件"安装：zip 内只放一个根目录 `ThemeKit.RichProductReview/`，`plugin.json` 位于根目录内。

安装时自动创建数据表 `TK_RPR_ReviewPicture`（迁移由 nopCommerce 插件迁移机制执行）。

## 配置项

| 设置 | 默认 | 说明 |
|---|---|---|
| Enabled | ✅ | 总开关（关闭后前台不再显示上传 / 图片；后台图片列仍可用） |
| Auto-approve | ✅ | 上传后立即显示；关闭则前台不显示、需在下方列表或后台审核通过后才显示 |
| Max images per review | `5` | 每条评论最多图片数 |
| Max image size (KB) | `2048` | 单张大小上限 |
| Allowed file extensions | `jpg,jpeg,png,gif,webp` | 允许的扩展名 |
| Thumbnail size (px) | `200` | 评论内缩略图边长 |
| Full-size target (px) | `1200` | 点开大图的边长（0 = 原图） |

配置页底部为**图片审核列表**（最近 50 张）：缩略图、评论 ID、上传人、时间，可一键通过 / 隐藏 / 删除（删除同时清理 Picture 表）。

## 工作机制

```
商品评论表单旁选择图片 ──AJAX──▶ 校验(扩展名/大小/数量) ──▶ IPictureService 存图
                                                     └─▶ TK_RPR_ReviewPicture（ProductReviewId=0，暂存）
                                                              │
用户提交评论（原生流程，不改动）──▶ EntityInsertedEvent<ProductReview> ──┤ 自动挂接
                                                              ▼
                                        TK_RPR_ReviewPicture（ProductReviewId=评论ID）
                                         │                        │
评论渲染（productreviews_page_inside_review）◀┘   后台图片列 ◀── 按评论 ID 批量取图
```

- 暂存图片 **24 小时**未提交会被自动清理；挂接只匹配 **2 小时**内自己上传的图片
- 前台是否显示图片跟随评论本身是否被展示；`AutoApprove=false` 时前台只显示已通过的图片
- 后台图片列始终显示该评论的全部图片（未过审的半透明标注），便于审核

## 后台图片列的实现方式

不修改任何 nopCommerce 原生视图。插件通过原生 widget 区块 **`admin_product_review_list_buttons`**
（Product reviews 列表页头部按钮区）注入一段脚本，在原生 DataTables（`#productreviews-grid`）创建时
把 **Images** 列插到"评论内容（Review text）"列之后，并在每次表格绘制后按当前页评论 ID 批量拉取图片
（`/Admin/RichProductReviewAdmin/Pictures?ids=...`）填充。

- 列不参与排序 / 搜索（`orderable:false, searchable:false`）
- 翻页、搜索、行内编辑等原生行为不受影响
- 列定位优先按 DataTables 列定义（`ReviewText`），DOM 兜底时按本地化表头文案定位，主题 / 语言变化均可用

## 作用位置（widget 区块）

| 区块 | 作用 |
|---|---|
| `productreviews_page_top` | 商品评论表单注入上传控件 |
| `productreviews_page_inside_review` | 商品评论内显示图片网格 |
| `admin_product_review_list_buttons` | 后台 Product reviews 列表注入"图片"列 |

## 说明与限制

- 仅支持**商品评论**；博客评论带图请用 [Nop.ThemeKit.RichBlogComments](../Nop.ThemeKit.RichBlogComments)，两者可同时安装（互不冲突）
- ⚠️ 与 **ThemeKit Rich Comment** 的"商品评论图片"功能重叠：若两个插件同时安装，请在 Rich Comment 配置中关闭
  "Images on product reviews"，否则商品页评论表单会出现两个上传入口
- 上传按钮 / 提示文案为中英混合（见 `Views/PublicUpload.cshtml`，可自行修改）
- 与主题无关：控件自动挪入原生评论表单按钮区上方，样式全部内联

## 目录结构

```
Nop.ThemeKit.RichProductReview/
├── Nop.ThemeKit.RichProductReview.csproj  # net10.0（nopCommerce 5.00）
├── plugin.json                            # SupportedVersions: 5.00
├── RichProductReviewPlugin.cs             # 插件入口（IWidgetPlugin × 3 区块）
├── RichProductReviewSettings.cs           # 设置 + 常量
├── Domain/RichProductReviewPicture.cs     # 图片挂接表实体
├── Data/                                  # FluentMigrator 映射 + 安装迁移
├── Services/                              # 上传校验、挂接、审核、清理
├── Infrastructure/                        # 路由、DI、事件消费者（自动挂接）
├── Controllers/                           # 公开上传 AJAX + 后台图片列 AJAX + 配置/审核
├── Components/                            # 上传控件、图片网格、后台图片列视图组件
├── Views/                                 # 前台小部件 + 后台图片列脚本 + 配置页
└── logo.png
```

# Nop.ThemeKit.RichBlogComments

> nopCommerce **5.00** 插件：**博客带图评论** —— 博客评论表单支持**图片上传**（即时预览、逐张删除），评论内**显示图片**，并在后台 **Blog comments 列表新增"图片"列**，一眼看清"评论 + 图片"，方便审核。完全不侵入原生评论提交流程。

## 功能

- **博客评论图片上传**：评论表单旁"＋ Add pictures to your comment"，多选上传、缩略图预览、逐张删除
- **带图显示**：图片网格渲染在博客评论内容下方（点击看大图）
- **顾客回复评论**：每条评论下方"Reply"入口，共享回复表单（一页仅一个验证码控件），回复**一级**展示在评论下；默认需审核后显示，跟随原生"仅注册用户可评论"与验证码设置
- **店铺回复评论**：后台 Blog comments 列表的"图片"列内直接写回复，以 **Store** 标识显示在评论下（可多条，一问一答）
- **回复审核**：网格内对待审回复一键通过 / 隐藏 / 删除；配置页另有"Replies"审核列表
- **后台图片列**：后台 → 内容管理 → 博客 → **Blog comments** 列表，在"评论"列后自动多出 **Images** 列，缩略图直接显示在该评论行内
  - 未过审图片半透明显示（悬停提示"未审核"），点缩略图开大图
  - 无图片的评论显示"—"，有无图片一目了然
  - 翻页 / 搜索 / 排序后自动重新加载
- **零侵入**：图片 AJAX 暂存，提交评论时由事件消费者自动挂接（`EntityInsertedEvent<BlogComment>`），原生表单、提交流程、审核开关均不改动
- **原生图片管线**：图片存 nopCommerce `Picture` 表（`IPictureService`），缩略图自动处理
- **审核可控**：自动通过 / 人工审核
  - 后台列表（原生）：直接通过 / 隐藏 / 删除**评论**（评论隐藏 = 图片随之不展示）
  - 插件配置页：图片级通过 / 隐藏 / 删除
- **访客可用**：挂接按 CustomerId（游客账号也有 ID）匹配，支持游客评论场景
- **自动清理**：暂存超过 24 小时未提交的图片自动清除

## 安装

1. `dotnet build -c Release`（或通过 `-p:NopRepoDir=<nopCommerce源码目录>` 指定源码位置）
2. 将 `bin/Release/net10.0/` 输出复制到站点 `Plugins/ThemeKit.RichBlogComments/`（无需带 `Nop.*.dll` 与 `*.pdb`）
3. 后台 → 配置 → 插件与主题 → 插件列表，安装 **ThemeKit Rich Blog Comments**

也支持后台"上传插件"安装：zip 内只放一个根目录 `ThemeKit.RichBlogComments/`，`plugin.json` 位于根目录内。

安装时自动创建数据表 `TK_RBC_CommentPicture`（迁移由 nopCommerce 插件迁移机制执行）。

## 配置项

| 设置 | 默认 | 说明 |
|---|---|---|
| Enabled | ✅ | 总开关（关闭后前台不再显示上传 / 图片；后台图片列仍可用） |
| Auto-approve | ✅ | 上传后立即显示；关闭则前台不显示、需在下方列表或后台审核通过后才显示 |
| Max images per comment | `5` | 每条评论最多图片数 |
| Max image size (KB) | `2048` | 单张大小上限 |
| Allowed file extensions | `jpg,jpeg,png,gif,webp` | 允许的扩展名 |
| Thumbnail size (px) | `200` | 评论内缩略图边长 |
| Full-size target (px) | `1200` | 点开大图的边长（0 = 原图） |
| Customer replies | ✅ | 顾客可回复评论（一级） |
| Replies require approval | ✅ | 顾客回复需审核后显示（店铺回复始终显示） |
| Max reply length | `1000` | 回复字数上限 |

配置页底部为**图片审核列表**（最近 50 张）：缩略图、评论 ID、上传人、时间，可一键通过 / 隐藏 / 删除（删除同时清理 Picture 表）。

## 工作机制

```
博客评论表单旁选择图片 ──AJAX──▶ 校验(扩展名/大小/数量) ──▶ IPictureService 存图
                                                     └─▶ TK_RBC_CommentPicture（BlogCommentId=0，暂存）
                                                              │
用户提交评论（原生流程，不改动）──▶ EntityInsertedEvent<BlogComment> ──┤ 自动挂接
                                                              ▼
                                        TK_RBC_CommentPicture（BlogCommentId=评论ID）
                                         │                        │
评论渲染（blogpost_page_inside_comment）◀─┘   后台图片列 ◀── 按评论 ID 批量取图
```

- 暂存图片 **24 小时**未提交会被自动清理；挂接只匹配 **2 小时**内自己上传的图片
- 前台是否显示图片跟随评论本身是否被展示；`AutoApprove=false` 时前台只显示已通过的图片
- 后台图片列始终显示该评论的全部图片（未过审的半透明标注），便于审核

## 后台图片列的实现方式

不修改任何 nopCommerce 原生视图。插件通过原生 widget 区块 **`admin_blog_comment_list_buttons`**
（Blog comments 列表页头部按钮区）注入一段脚本，在原生 DataTables（`#comments-grid`）创建时
把 **Images** 列插到"评论"列之后，并在每次表格绘制后按当前页评论 ID 批量拉取图片
（`/Admin/RichBlogCommentAdmin/Pictures?ids=...`）填充。

- 列不参与排序 / 搜索（`orderable:false, searchable:false`）
- 列内除图片外还包含**回复区块**：回复数 / 待审数、逐条列表（通过 / 隐藏 / 删除）、内联"Reply"编辑器直接写店铺回复
- 分页、搜索、行内编辑等原生行为不受影响
- 若 DataTables 初始化脚本时序变化（补丁未命中），会自动退化为 DOM 插列方式，效果一致

## 作用位置（widget 区块）

| 区块 | 作用 |
|---|---|
| `blogpost_page_before_comments` | 博客评论表单注入上传控件 + 共享回复表单 |
| `blogpost_page_inside_comment` | 博客评论内显示图片网格、回复列表与 Reply 入口 |
| `admin_blog_comment_list_buttons` | 后台 Blog comments 列表注入"图片"列（含回复） |

## 说明与限制

- 仅支持**博客评论**；商品评论带图请用 [Nop.ThemeKit.RichProductReview](../Nop.ThemeKit.RichProductReview)，两者可同时安装（互不冲突）
- 回复只做**一级**（可回复评论，不支持回复"回复"），避免楼中楼爆炸
- ⚠️ 若站点仍装有旧版 **ThemeKit Rich Comment**（已从仓库下架），请卸载它或关闭其 "Images on blog comments"，否则博客评论表单会出现两个上传入口
- 上传按钮 / 提示文案为中英混合（见 `Views/PublicUpload.cshtml`，可自行修改）
- 与主题无关：控件自动挪入原生评论表单按钮区上方，样式全部内联

## 目录结构

```
Nop.ThemeKit.RichBlogComments/
├── Nop.ThemeKit.RichBlogComments.csproj   # net10.0（nopCommerce 5.00）
├── plugin.json                            # SupportedVersions: 5.00
├── RichBlogCommentPlugin.cs               # 插件入口（IWidgetPlugin × 3 区块）
├── RichBlogCommentSettings.cs             # 设置 + 常量
├── Domain/RichBlogCommentPicture.cs       # 图片挂接表实体
├── Data/                                  # FluentMigrator 映射 + 安装迁移
├── Services/                              # 上传校验、挂接、审核、清理
├── Infrastructure/                        # 路由、DI、事件消费者（自动挂接）
├── Controllers/                           # 公开上传 AJAX + 后台图片列 AJAX + 配置/审核
├── Components/                            # 上传控件、图片网格、后台图片列视图组件
├── Views/                                 # 前台小部件 + 后台图片列脚本 + 配置页
└── logo.png
```

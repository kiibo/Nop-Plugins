# Nop.ThemeKit.RichComment

> nopCommerce **5.00** 插件：**富评论（带图评论）** —— 在原生商品评论 / 博客评论基础上增加**图片上传**（即时预览）与**带图显示**，完全不侵入原生评论提交流程。

## 功能

- **图片上传**：商品评论与博客评论表单旁出现"＋ 添加图片"，支持多选、即时缩略图预览、逐张删除
- **带图显示**：图片网格直接渲染在评论内容下方（缩略图点击看大图），商品评论、博客评论都支持
- **零侵入**：不改主题、不动原生表单提交 —— 图片先经 AJAX 上传暂存，提交评论时由事件消费者（`EntityInsertedEvent<ProductReview/BlogComment>`）自动挂接到新评论上
- **原生图片管线**：图片存入 nopCommerce `Picture` 表（`IPictureService`），缩略图/大图尺寸自动处理
- **审核可控**：可设"自动通过"或人工审核（后台审核列表：通过 / 隐藏 / 删除）
- **限额**：每评论图片数上限、单张大小上限、允许的扩展名、缩略图/大图尺寸，均可配置
- **访客可用**：挂接按 CustomerId（游客账号也有 ID）匹配，支持游客评论场景

## 安装

1. `dotnet build -c Release`（或通过 `-p:NopRepoDir=<nopCommerce源码目录>` 指定源码位置）
2. 将 `bin/Release/net10.0/` 输出复制到站点 `Plugins/ThemeKit.RichComment/`（无需带 `Nop.*.dll` 与 `*.pdb`）
3. 后台 → 配置 → 插件与主题 → 插件列表，安装 **ThemeKit Rich Comment**

也支持后台"上传插件"安装：zip 内只放一个根目录 `ThemeKit.RichComment/`，`plugin.json` 位于根目录内。

安装时自动创建数据表 `TK_RC_CommentPicture`（迁移由 nopCommerce 插件迁移机制执行）。

## 配置项

| 设置 | 默认 | 说明 |
|---|---|---|
| Enabled | ✅ | 总开关 |
| Images on product reviews | ✅ | 商品评论启用图片 |
| Images on blog comments | ✅ | 博客评论启用图片 |
| Auto-approve pictures | ✅ | 上传后立即显示；关闭则需后台审核 |
| Max images per comment | `5` | 每条评论最多图片数 |
| Max image size (KB) | `2048` | 单张大小上限 |
| Allowed file extensions | `jpg,jpeg,png,gif,webp` | 允许的扩展名 |
| Thumbnail size (px) | `200` | 评论内缩略图边长 |
| Full-size target (px) | `1200` | 点开大图的边长（0 = 原图） |

后台配置页底部为**图片审核列表**（最近 50 张）：缩略图、来源（商品评论/博客评论）、评论 ID、上传人、时间，可一键通过/隐藏/删除（删除同时清理 Picture 表）。

## 工作机制

```
评论表单旁选择图片 ──AJAX──▶ 校验(扩展名/大小/数量) ──▶ IPictureService 存图
                                                  └─▶ TK_RC_CommentPicture（CommentId=0，暂存）
                                                              │
用户提交评论（原生流程，不改动）──▶ EntityInsertedEvent<...> ──┤ 自动挂接
                                                              ▼
                                        TK_RC_CommentPicture（CommentId=评论ID）
                                                              │
评论渲染（原生 widget 区块注入）◀── 按评论 ID 取已通过图片 ────┘
```

- 暂存图片 **24 小时**未提交会被自动清理；挂接只匹配 **2 小时**内自己上传的图片
- 评论是否显示图片跟随评论本身是否被展示；另有人工审核开关可独立控制图片可见性

## 作用位置（widget 区块）

| 区块 | 作用 |
|---|---|
| `productreviews_page_top` | 商品评论表单注入上传控件 |
| `productreviews_page_inside_review` | 商品评论内显示图片网格 |
| `blogpost_page_before_comments` | 博客评论表单注入上传控件 |
| `blogpost_page_inside_comment` | 博客评论内显示图片网格 |

## 说明与限制

- 商品评论、博客评论之外的评论面（如新闻评论——5.00 中已拆为独立插件、论坛帖子）暂不支持
- 上传按钮/提示文案为中英混合（见 `Views/PublicUpload.cshtml`，可自行修改）
- 图片审核列表仅展示最近 50 张；历史图片可按需在后台商城原生"图片"管理中查看

## 目录结构

```
Nop.ThemeKit.RichComment/
├── Nop.ThemeKit.RichComment.csproj      # net10.0（nopCommerce 5.00）
├── plugin.json                          # SupportedVersions: 5.00
├── RichCommentPlugin.cs                 # 插件入口（IWidgetPlugin × 4 区块）
├── RichCommentSettings.cs               # 设置 + 评论类型枚举 + 常量
├── Domain/RichCommentPicture.cs         # 图片挂接表实体
├── Data/                                # FluentMigrator 映射 + 安装迁移
├── Services/                            # 上传校验、挂接、审核、清理
├── Infrastructure/                      # 路由、DI、事件消费者（自动挂接）
├── Controllers/                         # 公开上传 AJAX + 后台配置/审核
├── Components/                          # 上传控件、图片网格视图组件
├── Views/                               # 前台小部件 + 后台配置页
└── logo.png
```

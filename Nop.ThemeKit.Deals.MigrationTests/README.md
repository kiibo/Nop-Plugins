# Nop.ThemeKit.Deals.MigrationTests

迁移回归测试：用与 nopCommerce 5.00 相同的 FluentMigrator 8.0.1 + 真实 SQLite 数据库，运行**真实的插件迁移类**，覆盖四条路径：

1. **S1 全新安装** —— 建表 + 全部迁移 + 重复执行幂等
2. **S2 旧结构表重装** —— 卸载保留数据表后 `TK_Deals_Deal` 缺 `SeName` 列，再走安装流程（历史上 MySQL 在此报 `Key column 'SeName' doesn't exist in table`；SQLite 的带引号 `CREATE INDEX` 会静默留下悬空索引，测试用索引-列一致性校验捕获）
3. **S2b 5.00.1 老表重装** —— 表同时缺 `ImageUrl` 和 `SeName`
4. **S3 纯升级路径** —— 只执行更新迁移

运行：

```bash
cd Nop.ThemeKit.Deals.MigrationTests
dotnet run -c Release        # 全部断言通过时退出码为 0
```

任何一条路径失败即退出码 1，应用于发布前验证。背景与规范见插件 README 的「注意事项：数据库迁移」章节。

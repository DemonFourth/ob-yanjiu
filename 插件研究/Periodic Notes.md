# Periodic Notes 插件研究

> 取证来源：本机已装 dist（`D:\OneDrive\Obsidian\法\.obsidian\plugins\periodic-notes`）+ data.json + vault 实际文件结构核对；功能面描述部分参考网页资料（已注明）。GitHub 本机不可达，最新版本无法确认。

## 基本信息

| 项 | 值 |
|---|---|
| 名称 | Periodic Notes |
| 社区 id | `periodic-notes` |
| 本机版本 | **0.0.17**（极老，minAppVersion 0.10.11，约 2021 年代版本；manifest 描述仍只写 daily/weekly/monthly，quarterly/yearly 是后来加的） |
| 作者 | Liam Cain（Calendar 插件同作者） |
| 状态 | 本机**已启用**（community-plugins.json 在列） |
| 定位 | 把日记概念扩展到 周/月/季/年 笔记：每种周期独立配置 文件夹/文件名格式/模板，提供打开与前后导航命令 |

## 功能面

- **每种周期独立三件套**：folder + format（文件名 pattern，可含 `/` 写出子目录）+ template；day/week/month/quarter/year 各一套，各自 enable 开关
- **命令**：每种周期 Open 命令（自动创建缺失文件）+ Next/Previous 周期导航命令
- **模板标签**：`{{date}}`/`{{time}}` 等，周笔记有专属标签（星期几日期等）
- **与 Calendar 插件集成**：Calendar 的周笔记行由它驱动；从 Calendar 迁移设置的机制（本机 data.json `hasMigratedDailyNoteSettings: true`、`hasMigratedWeeklyNoteSettings: false`）
- **被生态读取**：Gantt Calendar、Actions URI 等第三方插件对接其配置/接口

## 本机配置与实测（重要）

```json
daily:    { format: "YYYY/MM/YYYYMMDD_dddd", folder: "2-Areas/Journal", enabled: true }
weekly:   { format: "YYYY/MM/gggg-[W]WW[周总结日记]", folder: "2-Areas/Journal", enabled: true }
monthly:  { format: "YYYY/MM/YYYY-MM[月总结日记]", folder: "2-Areas/Journal", enabled: true }
yearly:   { format: "YYYY/YYYY[年总结日记]", folder: "2-Areas/Journal", enabled: true }
quarterly: { enabled: false }
```

### 实测发现

1. **日记实际落点是 `2-Areas/Journal/YYYY/MM/YYYYMMDD_dddd.md`**（如 `2026/10/20261026_星期一.md`），与 Periodic Notes daily 格式吻合——**实际日记由 Periodic Notes 的 daily 配置产出**，而非核心日记
2. **核心日记（daily-notes 核心插件，已启用）配置与实际脱节**：其 format 为 `YYYYMMDD_dddd`、无 `YYYY/MM` 子目录——任何走核心日记设置的入口（含 Notebook Navigator 日历的 daily-notes 模式、Hearth 的「创建今天的笔记」按钮、Quick Memo 的核心日记回退）若去创建新文件，会落到 `2-Areas/Journal/YYYYMMDD_dddd.md`，与现有 `2026/MM/` 结构分裂
3. **周/月/年总结笔记配置齐全但 vault 里一个文件都没有**（grep `总结` 零命中）——Periodic Notes 的周期笔记功能实际未用起来
4. Calendar 插件 `showWeeklyNote: false`、weeklyNote 配置全空——Calendar 未在用它的周笔记能力

## 与 Notebook Navigator 日历的关系

- Navigator **不读取 Periodic Notes 的任何设置**（bundle 无该插件 id 引用），periodic 三件套需在 Navigator 重新填写：模式切 `notebook-navigator` + 每周期 `calendarCustom*Pattern` + `periodicNotesFolder`
- Navigator 周 pattern 支持同类令牌（`GGGG/WW` Monday 系与 `gggg/ww` locale 系），但**禁止两系混用**（源码有 mixedWeekTokensWarning）；本机 weekly 格式 `gggg-[W]WW`（locale 年 + ISO 周）恰好踩混用线，迁移时需改为 `GGGG-[W]WW` 或 `gggg-[W]ww`
- Navigator 缺 Next/Previous 周期命令（只能日历 UI 点导航），且不被第三方生态读取
- 结论：路径指定能力等价可迁移；依赖前后导航命令或生态对接则留 Periodic Notes

## 谁在读 Periodic Notes 的配置（移除前必查，本机 grep 实测）

| 插件 | 引用方式 | 移除后影响 |
|---|---|---|
| **Journal Partner**（在用） | `shouldUsePeriodicNotesSettings` 链：**优先读 periodic-notes daily 设置** → 回退 Calendar → 回退核心日记，据此定位今天的日记文件 | **高**：回退到核心配置（无 `YYYY/MM` 子目录），时间戳会写到 `2-Areas/Journal/YYYYMMDD_dddd.md` 新文件，日记流断裂——须先把核心日记 format 改成 `YYYY/MM/YYYYMMDD_dddd` |
| Calendar（拟移除） | daily 圆点/weekly 行读其设置 | 无（随移除消失） |
| Natural Language Dates（在用） | 同款 shouldUse 链，daily 命令读其设置 | 低：回退核心配置，随核心 format 修正而一致 |
| Hearth（在用） | 有 periodic 卡类型可指定数据源 periodic-notes/journals，但**看板里 0 张 periodic 卡**；「创建今天的笔记」走核心日记命令 | 无实际影响 |
| Notebook Navigator（在用） | 不读取该插件，只走核心日记/自带配置 | 无 |
| obsidian-daily-stats | 目录仅剩 data.json（无 main.js，未启用） | 无 |

## 注意事项

1. 0.0.17 为老版本，quarterly/yearly 支持与新版可能有差异（新版行为未能联网核实，标注为不确定）
2. `hasMigratedWeeklyNoteSettings: false`——周设置尚未从 Calendar 迁移完成（本地数据状态，无实际影响迹象）
3. 若统一日记入口：建议要么把核心日记 format 改成 `YYYY/MM/YYYYMMDD_dddd`（让 Navigator daily-notes 模式/Hearth/Quick Memo 全部落点一致），要么全面切 Navigator notebook-navigator 模式自配全部周期 pattern——**两者择一，避免双落点**

# Quick Memo（swz-quick-memos）

## 基本信息

- **插件名称**：Quick Memo
- **插件 ID**：`swz-quick-memos`
- **仓库地址**：https://github.com/weblogicjava/swz-quick-memos
- **作者**：songwz
- **本 vault 安装版本**：0.2.10（见 `manifest.json`），最低 Obsidian 版本 1.7.2
- **定位**：Markdown 原生的「记录 / 闪念 / 待办」快速捕获插件，**无数据库**——Markdown 文件即唯一数据源，内存索引可随时重建。体验类似 Thino 的轻量版。

## 核心功能

- 侧边栏总览面板：选择类型（记录 / 闪念 / 待办）并快速保存
- 所有内容以纯 Markdown 列表项写入专属文件 `yyyy-MM-dd-quick-memos.md`，**不触碰普通日记 `yyyy-MM-dd.md`**
- 支持类型筛选、标签筛选、关键词搜索（回车 / 失焦触发）
- 近 90 天活动热力图（颜色深浅随当天条数变化）
- 待办可勾选完成，同步回写 `- [ ]` / `- [x]`
- 编辑、删除、复制块链接、打开源文件
- 块 ID（`^oqm-...`）用于稳定编辑 / 勾选 / 块链接

## 数据存储与路径解析（重点）

设置项「**使用自定义日记路径**」对应配置字段 `overrideDailyNotesConfig`（默认开启）。

| 开关状态 | 路径来源 |
|---|---|
| **开启** | 忽略 Obsidian 核心「日记」配置，用本插件设置里的「日记文件夹」+「日期格式」 |
| **关闭** | 读取 Obsidian 核心「日记」插件配置（`.obsidian/daily-notes.json` 的 `folder` / `format`） |

不管哪种模式，最终都会在生成的日期文件名后追加 `-quick-memos` 后缀，并只写入 `## <Quick Memo 标题>` 段落，**绝不修改普通日记文件**。

### 关闭时的完整规则（源码 `DailyNoteResolver.resolve`）

1. 通过 `app.internalPlugins.plugins['daily-notes']` 读取核心日记的 `folder` 与 `format`；
2. 文件名 = `moment(日期).format(format)` + `-quick-memos.md`；
3. 写入位置 = `folder/文件名`（`folder` 为空则写在 vault 根目录）；
4. 若核心日记的 `folder` 和 `format` **都为空**，则回退到插件自己的「日记文件夹」+「日期格式」。

### 本 vault 实测

- 插件配置 `.obsidian/plugins/swz-quick-memos/data.json`：`overrideDailyNotesConfig: false`（即「使用自定义日记路径」**已关闭**）
- 核心日记配置 `.obsidian/daily-notes.json`：`folder = 2-Areas/Journal`，`format = YYYYMMDD_dddd`
- 因此 memo 被写到：**`2-Areas/Journal/20261007_星期三-quick-memos.md`**
- 完整路径：`D:\OneDrive\Obsidian\法\2-Areas\Journal\20261007_星期三-quick-memos.md`（已确认存在）
- 文件内容示例：

```
## Quick Memo

- 09:50 [闪念] 记录 ^oqm-20261007-095000-02ii0s

- 09:50 [闪念] 啊啊啊啊 ^oqm-20261007-095000-1s1smu
```

### 为什么你「找不到」

1. **不在**插件设置里的「日记文件夹」`每日工作/` —— 那只在开关**开启**时才使用（当前 `每日工作/` 为空）。
2. **不是**普通日记 `20261007_星期三.md`，而是带 `-quick-memos` 后缀的独立文件。
3. **关键**：插件内部只识别文件名形如 `YYYY-MM-DD-quick-memos.md` 的文件（源码正则 `([0-9]{4})[-/]([0-9]{2})[-/]([0-9]{2})-quick-memos\.md$`，见 `src/daily-notes/path.ts`）。你的核心日记格式是 `YYYYMMDD_dddd`，生成的文件名是 `20261007_星期三-quick-memos.md`，**不匹配**该正则。结果：文件虽然被写出，但**插件自身无法索引 / 显示它**（不会出现在时间线和热力图里）。这很可能也是你在插件界面里找不到的原因。

> 备注：日期格式在运行时用 Obsidian 内置 `moment` 格式化，所以 `dddd`（星期）等 moment token 会生效（这就是文件名出现「星期三」的原因）；只有在 `window.moment` 不存在时才退回仅支持 `YYYY` / `MM` / `DD` 的简单格式化（源码 `src/main.ts` 的 `momentFormatter()`）。因此「关闭自定义路径」时，若核心日记格式不是 `YYYY-MM-DD` 之类的可识别写法，就会出现「写入成功但插件读不回」的问题。

## 核心配置项

设置 → Quick Memo：

| 设置 | 字段 | 默认值 |
|---|---|---|
| 用户名称 | `userName` | Quick Memo |
| Slogan | `userSlogan` | Capture the moment. |
| 头像路径或 URL | `avatar` | 空 |
| Quick Memo 标题 | `quickMemoHeading` | Quick Memo |
| 使用自定义日记路径 | `overrideDailyNotesConfig` | 开（true） |
| 日记文件夹 | `fallbackDailyNotesFolder` | 每日工作 |
| 日期格式 | `fallbackDateFormat` | YYYY/MM/YYYY-MM-DD |
| 启用块 ID | `enableBlockIds` | 开 |
| 默认记录类型 | `defaultRecordType` | 闪念（flash） |
| 记录排序 | `sortDirection` | 最新在上（desc） |

修改文件夹、日期格式、标题后会自动重建索引并刷新面板。

## 使用示例

记录的 Markdown 格式（写在 `## Quick Memo` 标题下）：

```
## Quick Memo

- 09:12 [闪念] 突然想到的点子 #灵感 ^oqm-20260621-091200-a1b2
  多行正文：缩进续行也算同一条记录
- [ ] 10:20 [待办] 完成某件事 #todo ^oqm-20260621-102000-c3d4
- [x] 11:00 [待办] 已完成的事 #todo ^oqm-20260621-110000-e5f6
```

命令：

| 命令 | 作用 |
|---|---|
| Quick Memo: Open Quick Memo overview | 打开总览面板 |
| Quick Memo: Rebuild Quick Memo index | 手动重建索引 |
| Quick Memo: Backfill missing Quick Memo block IDs for today | 为今天缺少块 ID 的记录补全 ID |

## 注意事项

- 插件只索引 / 读写文件名匹配 `YYYY-MM-DD-quick-memos.md` 的文件，普通 `YYYY-MM-DD.md` 日记会被有意忽略。
- 「使用自定义日记路径」建议**保持开启**（作者也标注「推荐开启，定位最稳定」）：此时路径完全由插件设置决定，文件名一定是 `YYYY-MM-DD-quick-memos.md`，可被正常索引。
- 「关闭自定义路径」改为跟随核心日记配置时，路径和文件名格式都会变；若核心日记格式不是 `YYYY-MM-DD` 形态，会出现「文件写出去了但插件不显示」的故障（本 vault 的 `YYYYMMDD_dddd` 即属此类）。
- 插件的自身配置存在 `.obsidian/plugins/swz-quick-memos/data.json`；卸载插件不会丢失已写下的 Markdown 记录。
- 数据可重建：索引只是缓存，可通过「Rebuild Quick Memo index」从 Markdown 重建。

## 关联

- 与 [Thino](./Thino.md) 定位相似（都是 memo 快速捕获），但二者实现不同：Thino 免费版仅日记模式、Pro 支持多源；Quick Memo 无数据库、只读写 `-quick-memos.md` 专属文件。两者互不依赖、可共存。

## 来源

- 源码（仓库 main 分支与已安装 0.2.10 的 `main.js` 行为一致）：`src/daily-notes/DailyNoteResolver.ts`、`src/daily-notes/path.ts`、`src/daily-notes/obsidianInternal.ts`、`src/settings/settings.ts`、`src/settings/settingDefinitions.ts`、`src/index/IndexService.ts`、`src/main.ts`
- 本 vault：`.obsidian/plugins/swz-quick-memos/data.json`、`.obsidian/daily-notes.json`、实际生成文件 `2-Areas/Journal/20261007_星期三-quick-memos.md`

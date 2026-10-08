# Linter（Obsidian Linter）

> 插件 ID：`obsidian-linter`　作者：Victor Tao（platers）　主页：https://platers.github.io/obsidian-linter/
> 本机版本：1.33.0（minAppVersion 1.13.0，manifest.json 实测）
> 定位：笔记格式化/规范化工具，100+ 规则覆盖 YAML、标题、列表、间距、粘贴行为等

## 功能描述

- 对 Markdown 文件执行一系列可单独开关的 lint 规则：YAML 属性整理、标题/列表/引用格式化、多余空格清理、中英文混排间距、粘贴内容规范化等。
- 规则分为 YAML、标题、脚注、内容、间距、粘贴几大类，每类内部有多条独立规则。
- 与本文直接相关的规则：**`yaml-timestamp`** —— 把文件系统时间的创建/修改时间写入 frontmatter，是 Obsidian 生态里让「每个文件的 YAML 显示时间」的常见实现方式。

## 核心配置项（本文重点：yaml-timestamp，本 vault data.json 实测）

```json
"enabled": true,
"date-created": true,              // 是否写创建时间
"date-created-key": "created",     // 写入的键名
"date-modified": true,             // 是否写修改时间
"date-modified-key": "modified",   // 写入的键名
"format": "YYYY-MM-DD HH:mm",      // 时间格式
"convert-to-utc": false,
"date-created-source-of-truth": "frontmatter",
// 创建时间来源：file system（用文件系统创建时间）| frontmatter（frontmatter 已有值则保留）
"date-modified-source-of-truth": "user or Linter edits",
"update-on-file-contents-updated": "after 1 minute"   // 内容变更后延时多久更新
```

其它顶层设置（本机）：
- `lintOnSave = False`、`lintOnFileChange = False` —— 本 vault 没有"保存/切换文件自动全量 lint"，时间戳更新走的是 yaml-timestamp 自己的内容变更钩子（编辑后约 5 秒）。
- 命令：`lint-file`、`lint-all-files`（"Lint all files"，可一次性补全全库）、文件夹 lint、忽略文件/文件夹。

## 时间戳来源与验证

- `created` 取 Obsidian 核心的文件系统创建时间（`file.stat.ctime`），`modified` 取修改时间（`file.stat.mtime`）。
- 实测比对：文件 `4-Archives/01随时笔记/.../提权命令.md` 的 Windows CreationTime `2025/8/19 11:18:48`、LastWriteTime `2026/10/8 9:53:54`，与 frontmatter `created: 2025-08-19 11:18`、`modified: 2026-10-08 09:53` 完全一致。
- **注意**：文件系统创建时间 = `.md` 文件落盘时间，不等于笔记内容最初撰写时间。文件被复制/导入/换位置新建（含 OneDrive 同步重生成）都会重置创建时间；本 vault 2544 个 md 中有 999 个创建于 2025-08-19，属批量导入日，因此大量老笔记的 `created` 会晚于文档内手工记录的原始日期。

## 使用示例

1. 让每个文件 YAML 显示创建/修改时间：启用 `yaml-timestamp` 规则 → 编辑文件约 5 秒后 `modified` 自动更新；
2. 一次性给全库补字段：命令面板运行 `Linter: Lint all files`（需确认弹窗，可在设置里关闭确认）；
3. 保留文档原始日期：把 `date-created-source-of-truth` 改为 `frontmatter`，并在文件里预填 `created` 值（Linter 会沿用）。

## 注意事项

- 运行 `Lint all files` 会执行**所有已启用规则**（不仅时间戳），可能大规模改写全库文件，建议先预览 diff（`enableDiffPreviewView` 已开）。
- `created`/`modified` 与 Dataview/Bases 的 `file.ctime`/`file.mtime` 同源（Obsidian 核心文件系统时间），但前者会写入 YAML，后者只读取不写文件。
- **跨设备同步**（本 vault 位于 OneDrive）：文件被下载/复制到新设备时，本地文件系统的创建时间通常被重置为「落地」时刻（实测全库 999 个文件创建时间落在 2025-08-19 同一天，即导入/同步重置创建时间的实证），故各设备 ile.stat.ctime 可能不同，而 frontmatter 文本随同步共享。本机 Linter 配置为 date-created-source-of-truth: file system 且编辑后 5 秒触发规则：在某台设备上编辑会把 created 覆盖为该设备本地创建时间并同步回其他设备（后写者胜）。如需跨设备保持 created 稳定，建议把来源改为 rontmatter 并在首次写入时填好期望日期。

## 报错排查：`date-created-source-of-truth: frontmatter` 下格式化报「无法解析或确定……创建日期」

> 报错原文：`Error "YAML 时间戳" encountered an 未知错误: 无法解析或确定'undefined'中的创建日期''的格式，创建日期未进行修改`（堆栈 `at Zt.handleDateCreatedValue`）

### 触发机制（v1.33.0 源码实测）

`handleDateCreatedValue` 的三个分支（正则用模板字面量构造，`key` 即 `date-created-key`，本 vault 为 `created`）：

1. 无键但有同键空行（`\ncreated:[ \t]*\n`）→ 填充时间，正常；
2. **键值行存在**（正则 `\ncreated: [^\n]+\n` 匹配成功）→ 走 frontmatter 模式校验：
   - 用 moment-parseformat 探测已有值格式 `p`；
   - 若 `source == "frontmatter" && 配置格式(YYYY-MM-DD HH:mm) !== p`，再尝试 `parseValueToCurrentFormatIfPossible`（moment 严格解析 + 格式探测）；
   - **解析不出 → `throw`**（即本报错），且不修改该日期；
3. 无键 → 插入 `created: <文件系统创建时间>`，正常。

### 报错文本中 `'undefined'` 和 `''` 的来源

- `{DATE}` = 从 frontmatter 提取的 `created` 键值。显示为 `undefined` 说明**当时 `created:` 键的值本身无法解析/为空**（JS `undefined` 被模板替换为字符串）。
- `{FILE_NAME}` = `options.fileName`。**安装版 main.js 实测：yaml-timestamp 在 `runAfterRegularRules` 阶段执行时（`Zt.applyIfEnabled(i,e.settings,this.disabledRules,{fileCreatedTime…,fileModifiedTime…,currentTime,alreadyModified,locale})`），调用方没有传 `fileName`**，故此处占位符被替换为 `undefined`/空（报错里显示为 `''`）。这是 v1.33.0 的实现遗留，与用户文件无关。

### 报错触发时文件内容推测

- 记录.md 当前 frontmatter **没有 `created` 键**（只有 Templater 旧字段 `date created` / `date modified`），按其内容走的是分支 3（插入），**理论上不应抛错**——报错说明**触发瞬间文件里存在无法解析的 `created:` 键值**（如 `created: undefined`、`created:` 后跟非日期文本等），或属性面板/其他插件写入过脏值。
- 全库扫描（2544 个 md，142 个含 `created:` 键）发现 2 个「必炸」文件：
  - `Learning Note Template.md`：`created: {{date:YYYY-MM-DD}}`（Templater 未渲染占位符）
  - `timeline callout….md`：`created:: "2022-04-05 10:24:09"`（带引号字符串值）
  这两个文件在 frontmatter 模式下被 lint 必然触发同款报错。

### 建议

1. **想保留原文档日期 + 让报错消失**：把 Templater 旧字段的日期值（`YYYY-MM-DD HH:mm:ss` 后带中文「星期四 晚上」等）迁移/清洗为可解析的 `created` 值，或删掉模板占位符行；否则 frontmatter 模式会持续报错。
2. **只想让 YAML 统一显示时间**：改回 `date-created-source-of-truth: "file system"`，由 Linter 用文件系统时间写入（会覆盖旧值，注意 OneDrive 跨设备创建时间重置问题，见下）。
3. **报错是「当前文件格式化」操作触发**：可在设置中把 `update-on-file-contents-updated` 调大/关闭，避免编辑后自动触发整文件 lint。

## 关联

- [Dataview](./Dataview.md)：`file.ctime` / `file.mtime` 只读展示，不写 YAML
- [Bases](./Bases.md)：`file.ctime` / `file.mtime` 属性列，同源只读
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
"date-created-source-of-truth": "file system",
// 创建时间来源：file system（用文件系统创建时间）| frontmatter（frontmatter 已有值则保留）
"date-modified-source-of-truth": "user or Linter edits",
"update-on-file-contents-updated": "after 5 seconds"   // 内容变更后延时多久更新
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

## 关联

- [Dataview](./Dataview.md)：`file.ctime` / `file.mtime` 只读展示，不写 YAML
- [Bases](./Bases.md)：`file.ctime` / `file.mtime` 属性列，同源只读
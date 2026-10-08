# Bases

- **插件名称**: Bases（核心插件）
- **类型**: Obsidian **核心插件**（非社区插件），产出 `.base` 文件（YAML 格式），可嵌入笔记为代码块
- **研究日期**: 2026-10-08
- **资料来源**: obsidian-help 仓库 `en/Bases/Bases syntax.md`、`en/Bases/Functions.md`（GitHub API 拉取原文）、https://obsidian.md/help/bases/syntax

## 功能描述

数据表式笔记视图：把 vault 中的文件按视图（table / kanban / map 等）展示，支持 `filters`、`formulas`、`sortBy`/`order`、`groupBy`、`summaries` 聚合。默认包含全部文件，**没有 SQL/Dataview 式的 `from` 来源子句**，靠 `filters` 收窄数据集。

## 属性体系（三类，与 Dataview 完全不同的命名空间）

| 类型 | 访问方式 | 示例 |
| --- | --- | --- |
| Note properties | `note.x` 或裸写 `x`（默认按 note 属性解析），仅 Markdown 文件 | `note.price`、`price` |
| **File properties** | 必须 `file.` 前缀，所有文件类型可用 | `file.ext`、`file.links` |
| Formula properties | `formula.<名>`，在 `.base` 的 `formulas` 段定义 | `formula.ppu` |

### file 属性表（官方 Bases syntax 页原文）

| 属性 | 类型 | 说明 |
| --- | --- | --- |
| `file.backlinks` | List | **入链**文件列表。官方注明：性能开销大，能反查时优先用 `file.links`；**vault 变化后不自动刷新** |
| `file.links` | List | **出链**：笔记内所有内部链接，**含 frontmatter 中的链接** |
| `file.embeds` | List | 所有嵌入（`![[...]]`） |
| `file.ctime` / `file.mtime` | Date | 创建/修改时间 |
| `file.ext` | String | 扩展名 |
| `file.file` | File | File 对象，仅特定函数可用 |
| `file.folder` / `file.path` / `file.name` | String | 路径信息 |
| `file.properties` | Object | 文件上全部属性；**不自动刷新** |
| `file.size` | Number | 字节数 |
| `file.tags` | List | 正文 + frontmatter 标签（含行内标签） |

## 出链 / 入链 / 孤立文件（本次问题）

> **踩坑**：Dataview 的隐式字段名 `file.outlinks` / `file.inlinks` 在 Bases 中**不存在**，公式栏会报「无法在类型 File 上找到 outlinks」。两套字段命名空间互不通用。

| 需求 | Bases 写法 |
| --- | --- |
| 列出本文出链 | 列直接加 `file.links` |
| 出链数量 | 公式 `file.links.length`（`length` 是**字段**不是函数，无括号） |
| 入链数量 | 公式 `file.backlinks.length` |
| 判断孤立（无入链） | 筛选 `file.backlinks.isEmpty()` 或 `file.backlinks.length == 0` |
| 完全孤立（无入链且无出链） | `file.backlinks.isEmpty() && file.links.isEmpty()` |
| 笔记 A 是否链接到 B | `file.hasLink(otherFile)`——例：`file.hasLink(this.file)` 复刻反向链接面板 |

官方对 `file.backlinks` 性能的建议：**反向查询**——把 base 放侧边栏时用 `file.hasLink(this.file)`（逐行判断"该行文件是否链向活动文件"），避免逐行算 backlinks。

## `this` 的语义（决定 `this.file` 指谁）

| base 位置 | `this` 指向 |
| --- | --- |
| 主内容区打开 | base 文件自身 |
| 嵌入在笔记/Canvas 中 | 嵌入它的文件 |
| 侧边栏 | 主内容区当前活动文件（可做"活动笔记相关"查询） |

## 链接相关常用函数（Functions.md）

- `file.hasLink(other: file|string): boolean` — `file` 是否链接到 `other`
- `link(path, display?)` — 构造 Link 对象；`file.asLink(display?)` — File 转可点击链接
- `file(path|link|string)` — 转 File 对象；`link.asFile()` — Link 转 File（1.9.7+，配合 `File.properties` 可读链接目标的属性，有性能开销且不自动刷新）
- List 字段/函数：`list.length`（字段）、`isEmpty()`、`contains()`、`filter()`、`map()`、`reduce()`、`unique()`、`join()`
- `if(cond, a, b)`、`file()`、`link()` 为全局函数

## 注意事项

- **字段名与 Dataview 不通用**：`file.outlinks`/`file.inlinks` 是 Dataview 的（见 [Dataview](./Dataview.md)），Bases 用 `file.links`/`file.backlinks`
- `file.backlinks` 与 `file.properties` **vault 变更后不自动刷新**，需重开 base/视图
- `file.backlinks` 性能开销大，官方建议能反查就反查
- `::` 内联字段（Dataview 语法）Bases 不识别，只认 frontmatter（见 [Dataview](./Dataview.md) 注意事项）
- 公式结果类型由底层数据与函数返回值决定；YAML 中含引号的公式需嵌套引号写法

## 联动参考

- **[Dataview](./Dataview.md)**：同为"查链接/查属性"场景，但字段命名空间独立（`file.inlinks` vs `file.backlinks`），不可混用
- **[obsidian-maps](../仓库研究/obsidian-maps%20研究.md)**：Bases 的地图视图配套插件，依赖 Bases 框架
- **Backlink Cache**：本记录未核验其补丁是否影响 Bases 的 `file.backlinks`（官方 Bases 文档未提及，不作断言）

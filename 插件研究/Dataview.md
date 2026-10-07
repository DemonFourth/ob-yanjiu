# Dataview

- **插件名称**: Dataview
- **插件 ID**: `dataview`
- **作者**: Michael Brenan（blacksmithgu）
- **仓库**: https://github.com/blacksmithgu/obsidian-dataview
- **官方文档**: https://blacksmithgu.github.io/obsidian-dataview/
- **最新 release**: 0.5.70（2025-04-07 发布）；仓库最后 push 2025-11-17
- **本机已安装**: **0.5.68**（`D:\OneDrive\Obsidian\法\.obsidian\plugins\dataview\manifest.json`，minAppVersion 0.13.11，`isDesktopOnly: false`）
- **许可证**: MIT
- **Stars / Forks / Open issues**: 9380 / 570 / 665（2026-10-07 查询）
- **仓库创建**: 2021-01-13
- **社区插件市场**: 已收录（id `dataview`）
- **研究日期**: 2026-10-07（基于官方文档 Adding Metadata / Overview、GitHub API、本机安装文件；**查询语言与 JS API 未逐一核验**）

## 功能描述

Vault 元数据的**索引引擎 + 查询语言**：把 Markdown 中的字段（frontmatter、内联字段、标签、列表/任务等隐式字段）建立索引，然后用三种方式查询——

1. **DQL**（Dataview Query Language）：` ```dataview ` 代码块，`TABLE / LIST / CALENDAR / TASK` 四种查询类型；
2. **内联查询**：`= dv.page(...)`（前缀可在设置改）；
3. **JavaScript 查询**：` ```dataviewjs `（需设置开启）。

核心定位：**只读展示，不修改笔记**（官方文档明确"Dataview is about displaying, not editing"）。

## Inline Fields（`key:: value` 内联字段）——本记录重点

### 作用

**把"正文任意位置"的文本变成可查询的元数据字段**。Frontmatter 只能放在文件顶部、且一个文件只有一份；内联字段可以写在句子中间、列表项、任务里，让"数据就写在需要它的地方"，同时被 Dataview 索引、供查询和**供 ExcaliBrain 等消费方插件读取**（见联动）。

官方原文（Adding Metadata 页）：

> For those wanting a more natural-looking annotation, Dataview supports "inline" fields via a `Key:: Value` syntax that you can use everywhere in your file. This allows you to write your queryable data right where you need it - for example in the middle of a sentence.

### 三种语法变体

| 写法 | 场景 | 示例 |
| --- | --- | --- |
| `Key:: Value` | 字段独占一行（前面无其他内容）；`::` 后到换行为止全是值 | `Basic Field:: Some random Value` |
| `[Key:: Value]` | 嵌入句中 / 一行多个字段 / **列表项与任务只能用这种** | `- [ ] 发邮件 [due:: 2022-04-05].` |
| `(Key:: Value)` | 阅读模式下**隐藏 key 只显示 value** | `This will not show the (longKeyIDontNeedWhenReading:: key).` → 渲染为 "This will not show the key." |

- **必须是双冒号 `::`**（与 YAML frontmatter 的单冒号 `key: value` 相反）——这是官方明确提醒的点（"Mind the `::`"）；
- 同一文件可混用 frontmatter 与全部内联语法，索引后完全等价；
- **frontmatter 只作用于整页，内联字段是唯一能给单个列表项/任务单独加字段的方式**；
- 加粗等格式的 key（`**Bold Field**::`）索引时**去掉格式符号**，斜体/删除线同理，不会产生重复字段。

### 字段名清洗规则（查询时会用到）

| 文件里写的 key | 索引后的 sanitized key | 说明 |
| --- | --- | --- |
| `Basic Field`（含空格） | `basic-field` | 空格→连字符、全小写；**含空格的 key 不能直接用于查询**，要么用清洗版，要么用 `row` 变量语法 |
| `Bold Field`（大写/格式） | `bold-field` | 格式符号不计入 key；大小写不同的写法（`someMetadata`/`someMetaData`）可用清洗版统一查询 |
| `rating`（小写无空格） | 不变 | 原样可用 |

- 支持 UTF-8 非拉丁字符与 emoji key（emoji 必须加方括号 `[🎅:: ...]`），但跨系统 emoji 码位可能不同，官方提醒慎用——**即 key 不必是英文，中文、日文、法文等均可**，官方示例：`Noël:: Un jeu de console`、`クリスマス:: 家庭用ゲーム機`；value 是 `::` 后到换行的任意文本，同样不限语言（中文值就是 Text 类型，日期/数字会自动识别类型）；
- 与隐式字段（`file.cday`、`file.outlinks`、`file.etags`、`file.tasks` 等，无需手写即自动可用）共同构成查询数据源；
- **中文字段名在 ExcaliBrain 中的注意**：默认本体全是英文字段（`parent`/`supports` 等），中文 key（如 `父级:: [[X]]`）写出来后**不会自动成为显式关系**，需右键 → "Add to ExcaliBrain Ontology" 手动加入对应关系类才生效。

### 与 ExcaliBrain 的关系

ExcaliBrain 的**显式关系（Ontology）完全建立在这些字段之上**：`parent:: [[X]]`、`supports:: [[Y]]` 之所以能表达图谱关系，是因为 ExcaliBrain 通过 Dataview API 读取 `dvPage`（frontmatter + 内联字段一并索引）。详见 [ExcaliBrain](./ExcaliBrain.md) 的「`::` 语法详解」章节。

## 核心配置项（取自本机 `data.json`，即当前 vault 实际值）

| 配置项 | 当前值 | 说明 |
| --- | --- | --- |
| `enableInlineDataview` | true | 开启 DQL 内联查询（`= ...`） |
| `enableDataviewJs` | true | 开启 ```dataviewjs 代码块 |
| `enableInlineDataviewJs` | true | 开启内联 JS 查询（`$= ...`） |
| `prettyRenderInlineFields` | **true** | 阅读模式美化渲染内联字段 |
| `inlineQueryPrefix` / `inlineJsQueryPrefix` | `=` / `$=` | 内联查询触发前缀 |
| `refreshInterval` | 2500 ms | 索引刷新间隔 |
| `warnOnEmptyResult` / `showResultCount` | true | 空结果警告、显示结果计数 |
| `allowHtml` | true | 查询结果允许 HTML |
| `renderNullAs` | `\-` | 空值显示 |
| `taskCompletionTracking` 等 | false | 任务完成度追踪（未启用） |

## 安装方式

- 社区插件市场搜索 **Dataview**（id `dataview`）；本机 `法` vault 已安装 0.5.68（最新 release 0.5.70，可更新）。

## 注意事项

- **`::` 不是 Obsidian 原生语法**：Obsidian 核心/Properties 面板/Bases 都不读取内联字段，只有 Dataview（及依赖它的插件）识别；正文里的 `key:: value` 对 Obsidian 就是普通文本（Obsidian 论坛 2021-04 曾有请求原生支持的帖子）；
- 查询用 key 时注意**清洗规则**（空格→`-`、小写、去格式符号），否则查不到；
- 任务/列表项必须用 `[key:: value]` 括号语法，行首裸写不生效；
- 仓库 **665 个 open issues**（5 年+积累），最近一次 release 为 2025-04（0.5.70），最后 push 2025-11——维护节奏放缓但未停更（以 2026-10-07 查询为准）；
- 本机装的是 0.5.68，落后最新 release 两个小版本。

## 联动参考

- **[ExcaliBrain](./ExcaliBrain.md)**：**硬依赖**——ExcaliBrain 必须安装并启用 Dataview 才能工作，其显式关系字段（`parent::` 等）与 Ontology 本体全部经由 Dataview 索引读取；
- **[K-Plex](./K-Plex.md)**：兼容 Dataview 的字段语法（`key:: value`），但**不要求安装** Dataview（自带索引）；
- 其他依赖 Dataview 的已装插件：本 vault 还装有 breadcrumbs、homepage、periodic-notes 等（是否硬依赖未逐一核验，此处仅列装机事实）。

## 资料来源

- 官方文档：[Adding Metadata](https://blacksmithgu.github.io/obsidian-dataview/annotation/add-metadata/)（field 定义、Frontmatter 与 Inline Fields 三种语法、字段名清洗表、emoji 规则、Implicit fields）、[Overview](https://blacksmithgu.github.io/obsidian-dataview/)（`[key:: value]` 定义、"displaying not editing"）
- GitHub API：仓库信息（2021-01-13 创建、9380 stars、570 forks、665 open issues、MIT、最后 push 2025-11-17）、latest release 0.5.70（2025-04-07）
- 本机只读引用：`D:\OneDrive\Obsidian\法\.obsidian\plugins\dataview\manifest.json`（0.5.68）与 `data.json`（实际配置值）
- Obsidian 论坛 2021-04-24 "Native support for Inline (Intext) properties" 帖（佐证 `::` 非原生）

# ExcaliBrain

- **插件名称**: ExcaliBrain
- **插件 ID**: `excalibrain`
- **作者**: Zsolt Viczian（与 K-Plex、Excalidraw 同一作者）
- **仓库**: https://github.com/zsviczian/ExcaliBrain
- **最新版本**: 0.2.19（release 发布于 **2026-09-29**；上一版 0.2.18 发布于 2026-05-31）
- **最低 Obsidian**: 1.8.7；`isDesktopOnly: false`
- **许可证**: MIT
- **Stars / Forks / Open issues**: 1000 / 41 / 149（2026-10-06 查询）
- **仓库创建**: 2022-04-18（已运行 4 年+，最近提交 2026-09-29，仍在活跃维护）
- **社区插件市场**: 已收录（id `excalibrain`）
- **研究日期**: 2026-10-06（基于 README、manifest、语言模块源码与 GitHub API 发版数据）；**2026-10-08 补充**：`::` 语法详解、画布背景/样式控制（源码 + 本机 data.json 核验）

## 功能描述

一个基于 **Excalidraw 画布**的可交互、可编辑知识图谱视图，通过解读 Vault 中的链接、Dataview 字段、标签和 YAML frontmatter 生成（README 自述受 TheBrain 和 Breadcrumbs 启发）。

### 关系模型（README 原文的 5 类关系）

| 关系 | 说明 |
| --- | --- |
| Parents | 父 |
| Children | 子 |
| Friends | 友（左侧横向） |
| **Other Friends** | **右侧横向关系**（K-Plex 后来将其定名为 Challenger） |
| Siblings | 兄弟（父的子） |

**推断规则（无显式字段时）**：前向链接 → child；反链 → backlink → parent；**互相链接 → friend**；父的子 = siblings。显式关系优先，来源可以是 Dataview 字段（如 `Author:: [[Isaac Asimov]]`）、YAML frontmatter、标签。

**数据导入格式**（从其简体语言文件的错误文案可见）：JSON 包含 `parents` / `children` / `friends` / `nextFriends` 四个字符串数组键，值形如 `["Parent", "Parents", "up"]` —— 即本体字段名可自定义，且存在 `nextFriends`（顺序类）字段组。

### 硬性前置依赖（README 明确要求）

- **Dataview 插件**（必需）
- **Excalidraw 插件**（必需）
- 可选配合 Hover Editor 使用

即：ExcaliBrain 本身不带画布与查询引擎，靠这两个插件拼起来；K-Plex 则自带索引与画布、两者都不要求。

### `::` 语法详解（2026-10-07 补充，源码核验）

**`::` 由 Dataview 插件定义（Inline Fields 内联字段语法），不是 Obsidian 原生语法，也不是 ExcaliBrain 发明的**：

| 层 | 角色 | 依据 |
| --- | --- | --- |
| **Dataview** | **定义 `key:: value` 语法**并解析索引 | Dataview 官方文档 Overview 原文："add other data through fields, either on top of your file per YAML Frontmatter or in the middle of your content with **Inline Fields** via the `[key:: value]` syntax"（docs: annotation/add-metadata/#inline-fields） |
| Obsidian 核心 | 不识别 `::`（原生只有 frontmatter `key: value`，即 Properties）；正文里的 `key:: value` 只是普通文本，Properties 面板与 Bases 不读取 | Dataview 文档将该语法明确归为 Dataview 能力；Obsidian 论坛 2021-04 有"请求原生支持 `key:: value`"的帖子（说明非原生） |
| ExcaliBrain | **消费方**：通过 Dataview API 读取 YAML frontmatter + inline fields，把字段名映射到 6 类关系；另外自带 **Ontology Suggester**（`src/Suggesters/OntologySuggester.ts`，类名 `FieldSuggester`），输入 `::` 时弹出字段名补全，选中后插入 `字段名:: ` | ExcaliBrain README："Explicitly defined relationships specified by using dataview fields (e.g. `Author:: [[Isaac Asimov]]`)"；规格文档："DataView Plugin: Parses YAML/inline frontmatter fields for explicit relationship definitions" |

**写法（在笔记正文任意位置）**：

```markdown
parent:: [[某个概念]]            → 北/上方：父
children:: [[子概念]] [[另一个]]  → 南/下方：子（支持多链接）
supports:: [[论据A]]            → 左侧：友方
opposes:: [[反方观点]]           → 右侧：对立
next:: [[下一章]]               → 序列：后继
Author:: [[Isaac Asimov]]       → 未登记字段（需加入本体才生效）
```

- 值支持：单链接、`[[a]] [[b]]` 多链接、`[link1, link2]` 列表、字符串内嵌链接（`related:: [[n1]] and [[n2]] are similar`）——见规格文档 `getDVFieldLinksForPage()` 支持的 5 类值；
- **YAML frontmatter 等价可用**：`parent: [[概念]]` 同样生效（Dataview 把 frontmatter 与 inline fields 一并索引，ExcaliBrain 从 `dvPage` 统一读取）；
- **显式字段（DEFINED）永远优先于链接推断（INFERRED）**；
- 不写任何字段也能用：前向链接→child、反链→parent、互链→friend（推断规则）。

**默认本体字段**（源码核验，`src/constants/constants.ts` 的 `DEFAULT_HIERARCHY_DEFINITION`，可在 Settings 中增删）：

| 关系 | 默认字段名 |
| --- | --- |
| parents（北） | Parent, Parents, up, u, North, origin, inception, source, parent domain |
| children（南） | Children, Child, down, d, South, leads to, contributes to, nurtures |
| leftFriends（左） | Friends, Friend, Jump, Jumps, j, similar, supports, alternatives, advantages, pros |
| rightFriends（右） | opposes, disadvantages, missing, cons |
| previous（前） | Previous, Prev, West, w, Before |
| next（后） | Next, n, East, e, After |
| hidden（隐藏） | hidden |
| exclusions（忽略） | `excalidraw-*` 系列、`kanban-plugin` 等元字段 |

**Ontology Suggester 快捷触发**（`allowOntologySuggester` 设置开启时）：输入 `::` 列出全部本体字段；`::p` / `::c` / `::l` / `::r` / `::e` / `::n` 分别只列 parent / child / leftFriend / rightFriend / previous / next 类字段（触发器默认值见规格文档；字段匹配大小写不敏感）。自定义字段也可右键 → "Add to ExcaliBrain Ontology" 加入。注意：`Author::` 这类示例字段**不在默认本体里**，不加入 ontology 就不会产生显式关系。

## 汉化情况

**内置简体中文（这一点与 K-Plex 相反，对中文用户是关键差异）**：

- `src/lang/locale/` 下有 **24 个语言文件**，含 **`zh-cn.ts`（简体，14,234 字节，完整翻译）** 和 `zh-tw.ts`（繁体）；
- 选择机制（`src/lang/helpers.ts`）：`const locale = localeMap[moment.locale()]` —— 跟随 Obsidian 的 moment 区域设置（即界面语言），**查不到则逐键回退英文**（`locale[str] || en[str]`）；
- 因此 **Obsidian 界面设为简体中文 → ExcaliBrain 界面为简体中文**；与 K-Plex 发布版（0.0.5 全英文、语言包仅在 main 分支且只有繁中）形成鲜明对比。
- 实现方案抄自 obsidian-kanban 的语言助手（源码注释注明）。

## 成熟度评估（客观数据）

| 维度 | ExcaliBrain | K-Plex（对照） |
| --- | --- | --- |
| 仓库年龄 | 2022-04-18 创建，**4 年+** | 2026-09-20 创建，约 2.5 周 |
| 最新 release | **0.2.19（2026-09-29，一周前）** | 0.0.5（2026-09-24，此后无新 release） |
| 更新节奏 | 2026-05 出 0.2.18、2026-09 出 0.2.19 + beta，持续维护 | 4 天内连发 0.0.1→0.0.5，此后改动全在 main（含未发布的语言包） |
| Stars / Issues | 1000 / 149 open（4 年积累，含功能请求） | 71 / 21 open |
| 许可证 | MIT | AGPL-3.0 |
| 前置依赖 | **Dataview + Excalidraw 必装** | 无 |
| 简体中文 | **有（zh-cn）** | 无（发布版连繁中都未发布） |
| 移动端 | `isDesktopOnly: false`，但画布依赖 Excalidraw | 明确的触摸交互与手机/平板独立布局配置 |

**结论：ExcaliBrain 是"成熟且仍在维护"的项目**（不是弃坑老插件），149 个 open issue 需注意但属 4 年积累的常态，最新版一周前刚发布。

## 核心配置项（未逐一核验，以下为有依据的部分）

| 配置项 | 依据 |
| --- | --- |
| 本体字段 JSON：`parents` / `children` / `friends` / `nextFriends` | 其 `zh-cn.ts` 导入错误文案原文 |
| `primaryTagField`（标签样式字段） | K-Plex README：“Imported ExcaliBrain `primaryTagField` data is retained for compatibility” |
| 导入/导出（JSON） | 同上错误文案来自导入流程 |

其余设置项请以插件内 Settings 面板为准，本记录不臆测。

## 画布背景与样式控制（2026-10-08 补充，源码核验）

**背景由 ExcaliBrain 自己的设置项控制，与 Obsidian 明暗主题无关**：

- **设置路径**：ExcaliBrain 设置 → **「样式」区块 → 第一项「画布颜色」**（`CANVAS_BGCOLOR`，存 `settings.backgroundColor`），默认 **`#0c3e6aff`（深蓝）**；
- **应用方式**（`src/Scene.ts`）：场景初始化写入 `theme: "light"` + `viewBackgroundColor: settings.backgroundColor`，且**每次渲染**都执行 `updateViewSceneTransient(ea, {appState: {viewBackgroundColor: settings.backgroundColor}})`——背景色完全由该设置决定；
- **无主题联动选项**：`Settings.ts` 全文没有 theme 相关设置（仅 SVG 导出两处 `withTheme:false`），场景初始化还把 Excalidraw 的 theme 钉死为 `"light"` → **切换 Obsidian 亮/暗主题不会改变 ExcaliBrain 背景**；
- 设置面板里的节点/链接**预览图也用同一画布颜色渲染**（`updateNodeDemoImg()` 中 `ea.canvas.viewBackgroundColor = settings.backgroundColor`），所以设置预览同样偏暗。

**节点明暗的层叠控制**（「样式」区块，中文标签核验自 `zh-cn.ts`）：样式按顺序应用——①基本节点样式 → ②推断/虚拟节点样式覆盖 → ③具体类型（中心/兄弟/附件/文件夹/标签）；可调项：背景色、背景填充样式、文本色、边框色、字号等。相关标签：`画布颜色`、`基本节点样式`、`中心节点样式`、`推断节点样式`、`虚拟节点样式`、`兄弟节点样式`、`附件节点样式`、`文件夹节点样式`、`标签节点样式`、`颜色`（连线）。

**本机实际值（`法` vault data.json，v0.2.19，即"感觉暗"的直接来源）**：

| 项 | 值 | 效果 |
| --- | --- | --- |
| 画布颜色 | `#0c3e6aff`（默认深蓝） | 画布整体暗 |
| 基本节点样式·背景色 | `#00000066`（黑 40% 透明） | 普通节点叠在深蓝上显暗 |
| 推断节点样式·背景色 | `#000005b3`（近黑不透明）+ 浅蓝文字 | **最暗的一类节点** |
| 虚拟节点样式·背景色 | `#ff000066`（红 40% 透明） | 未解析链接节点偏暗红 |
| 中心节点样式·背景色 | `#B5B5B5`（浅灰）+ 黑字 | 中心节点是亮的 |
| 基础连线·颜色 | `#696969FF`（灰） | 深蓝底上对比一般 |

**调亮方法**：样式区块改「画布颜色」为浅色（如 `#ffffffff`），再按需改「基本节点样式」「推断节点样式」的背景色/文本色（浅底上记得把推断节点的浅蓝文字 `#95c7f3` 改深，否则看不清）。

## 安装方式

- 社区插件市场搜索 **ExcaliBrain**（id `excalibrain`）；
- 安装前需先装好 **Dataview** 与 **Excalidraw**。

## 注意事项

- **两个 vault 现均已安装 ExcaliBrain 0.2.19**（`法` 与 `test`，2026-10-08 实测确认；2026-10-06 首次研究时均未安装）；Dataview、Excalidraw 依赖已装齐（`法` 的 Dataview 为 0.5.68）；
- `法` vault 的 K-Plex 配置里残留 ExcaliBrain 本体字段（`excalibrainFilepath`、`hierarchy.*`、`primaryTagField`），说明其本体配置源自/兼容 ExcaliBrain 习惯（现已确认该 vault 同时装有 ExcaliBrain，二者可共存）；
- 界面语言跟随 Obsidian（含简体中文），但**图中渲染的笔记内容/字段名是你自己写的英文字段**时，图里仍会显示英文字段名——翻译只覆盖插件 UI 文案；
- 需要 Dataview 查询能力支撑，大库性能与 Dataview/Excalidraw 版本相关（未实测）。

## 联动参考

- **[K-Plex](./K-Plex.md)**：同一作者的**新一代继任者**。K-Plex 提供 `Settings → Compatibility → Import ExcaliBrain settings` 可导入其本体、图/节点/链接样式；README 明确“两款插件可在迁移期共存”。K-Plex 保留了 ExcaliBrain 的字段语义（parent/child/friend/challenger/previous/next）与 `primaryTagField` 兼容。
- **[Excalidraw](./Excalidraw.md)**：ExcaliBrain 的渲染画布（必需依赖）；K-Plex 仅把 Excalidraw 当可选的笔记类型。
- **Dataview**：ExcaliBrain 必需依赖；K-Plex 只兼容其字段语法、不要求安装。

## 资料来源

- 上游 README（5 类关系与推断规则、依赖声明）、`manifest.json`（0.2.19 / 1.8.7 / 非仅桌面）
- `src/lang/helpers.ts`（moment.locale() 语言选择与英文回退）、`src/lang/locale/` 文件清单与 `zh-cn.ts` 内容
- GitHub API：仓库创建时间、stars/forks/issues、releases（0.2.19/0.2.18）、最近提交时间
- 社区插件清单（community-plugins.json 中 `repo: zsviczian/ExcaliBrain` → id `excalibrain`）
- 对照数据见 [K-Plex](./K-Plex.md) 研究记录
- **`::` 语法补充（2026-10-07）**：Dataview 官方文档 Overview（`[key:: value]` Inline Fields 定义）、ExcaliBrain `EXCALIBRAIN_DETAILED_SPECIFICATION.md`（Ontology System / getDVFieldLinksForPage / OntologySuggester）、源码 `src/constants/constants.ts`（DEFAULT_HIERARCHY_DEFINITION 默认本体字段）、`src/Suggesters/OntologySuggester.ts`（FieldSuggester 触发逻辑与 `字段名:: ` 插入）、Obsidian 论坛 2021-04"Native support for Inline properties"帖（证明非 Obsidian 原生）
- **画布背景/样式补充（2026-10-08）**：源码 `src/Scene.ts`（初始化 `theme:"light"` + `viewBackgroundColor`、渲染时 `updateViewSceneTransient` 写背景）、`src/Settings.ts`（`CANVAS_BGCOLOR` 色选择器、`updateNodeDemoImg` 预览同色、全文无 theme 设置）、`src/lang/locale/zh-cn.ts`（样式区中文标签）、本机 `法` vault `excalibrain/data.json`（0.2.19 与各背景色实际值）与两 vault 插件目录 `Test-Path`（均已安装）
- 存疑项：Ontology Suggester 的 `::p`/`::c` 等触发器**默认值**来自规格文档，未从 `Settings.ts` 默认值逐一核验（本机 data.json 已确认实际值与规格一致）

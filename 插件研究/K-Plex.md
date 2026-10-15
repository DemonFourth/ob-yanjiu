# K-Plex

- **插件名称**: K-Plex（Knowledge Plex）
- **插件 ID**: `k-plex`
- **作者**: Zsolt Viczian（Obsidian Excalidraw Plugin 作者）
- **仓库**: https://github.com/zsviczian/kplex
- **版本**: **0.1.3（本机已于 2026-10-15 10:41 升级安装）**；上游 0.1.1（2026-10-10）→ 0.1.2（2026-10-10）→ 0.1.3（2026-10-13），0.1.0 之后 6 天内连发三版
- **最低 Obsidian**: 1.13.0；`isDesktopOnly: false`（桌面/平板/手机均可用）
- **许可证**: AGPL-3.0
- **Stars**: 72（2026-10-08）
- **社区插件市场**: 已收录，条目标注 “This plugin has not been manually reviewed by Obsidian staff.”
- **本地安装路径**: `D:\OneDrive\Obsidian\法\.obsidian\plugins\k-plex`（manifest.json / main.js / styles.css / data.json）
- **研究日期**: 2026-10-06（基于上游 main 分支克隆 + 本地实际配置文件）；0.1.0 更新核验：2026-10-08；**0.1.1–0.1.3 更新核验：2026-10-15（克隆上游 tag 做 diff + 本机 data.json/main.js 实测）**

## 功能描述

K-Plex 是一个**空间知识导航器**，灵感来自 TheBrain：始终以一篇笔记为中心，把相关笔记按关系类型放在**固定方位**，位置本身携带含义，而不是像力导向图那样每次都在变。插件拥有自己的索引系统，**不依赖 Excalidraw，也不依赖 Dataview**。

方位约定（README 的核心表格）：

| 关系 | 位置 |
| --- | --- |
| Parents（父） | 上方 |
| Children（子） | 下方 |
| Friends / Previous（友/前） | 左侧 |
| Challengers / Next（挑战者/后） | 右侧 |
| Siblings（兄弟节点） | 外围独立区域 |

### 核心功能

1. **结构化 Plex 导航**：单击/轻点节点设为中心，双击文件节点打开笔记，双击 URL 在浏览器打开；拖空白平移、滚轮/双指缩放；长按 = 右键菜单；有 Fit graph 回位；导航带方位动画（速度可在设置中调整或关闭）。
2. **搜索 / 历史 / 固定**：工具栏搜索框全库模糊搜索（含孤儿附件、Canvas、URL，匹配显示名/文件名/别名/路径）；`F4` 聚焦库内搜索（**0.1.1 起新库默认改为 `Alt/Option+/`，老库升级迁移保留 `F4`——本机即仍为 F4**，详见「0.1.1 → 0.1.3 更新」第 1 节）；Ctrl/Cmd+F 打开 Plex 内搜索（Enter/Shift+Enter 跳转）；**Past nodes** 历史支持前进后退，可把关系闸门拖到历史条目上直接建连；Pins 单独于历史，做稳定快捷方式。
3. **关系创建与编辑**：可直接从闸门、命令面板、节点/连接右键菜单创建 Parent/Child/Friend/Challenger；对话框支持模糊搜索已有笔记、模糊搜索本体字段、**新建 Markdown 笔记**、（装了 Excalidraw 时）**新建 Excalidraw 笔记**、记住每种关系的本体字段与创建类型、文件名校验与重名检测、`Open for editing` 开关、`Placeholder` 只建关系不建文件；也可把已有节点拖到另一关系区重新归类。
4. **占位符（Placeholder / 未解析节点）**：只存名称的未解析链接，物化时才分配真实路径（详见「新建文件位置」）。
5. **连接详情与解绑**：右键连接 → `Connection details…` 解释这条关系为什么成立（YAML 属性、正文字段、普通链接、文件夹/标签结构、URL、日期等来源，可跳转到每处来源）；`Unlink connection` 删除单一可编辑属性来源；`Go to source` 跳到原始笔记对应位置。
6. **Quick Filter 与 Graph Lenses**：快速过滤（关键词/标签/笔记类型）；Graph Lenses 是可复用的过滤 + 样式规则，可匹配笔记、关系、关系证据三类对象，支持 显示/隐藏/样式化，视觉化构建器（类 Obsidian Bases 的 字段-运算符-值），多镜头可叠加，`Keep layout`（保留原位）或 `Reflow`（重排）两种呈现。
7. **Markdown 按标题层级展开**：中心笔记可展开成标题折叠树，节内关系挂在对应节上，折叠时后代关系投影到最近可见节；双击节跳到源笔记该标题。
8. **展开关系视图**：在可见一级节点下再显示一层 children（更小更淡，多则局部滚动）。
9. **Companion Sidecar**：图旁开一个普通 Obsidian 笔记面板（可上/下/左/右、跟随中心、可折叠、可分离成独立面板），关闭 K-Plex 不会关掉正在读的文档；笔记标签页同步可设为 独立/跟随最近使用标签/固定某标签，另有一次性命令和 `Show linked/pinned tab`（高亮描边提示）。
10. **布局与外观**：父/子列数、各关系区高度上限、每区最大节点数、密度、直线/曲线连接、箭头与关系标签、动画速度、各类节点（附件/文件夹/标签/URL/未解析/推断关系）可见性、笔记类型样式；**桌面/平板/手机 × 标签页/弹窗/侧边栏可各存一套密度与列数**（本地 data.json 的 `layoutProfiles` 即此）。
11. **图片节点**：`thumbnail::`（小图 + 标签）与 `node-image::`（图替标签）两种属性/Dataview 内联字段；图片附件节点可显示 文件名 / 缩略图+文件名 / 纯图；属性值节点样式（默认 `Note type` 字段）可配图标/底色/文字/边框/字号，图标搜索 Obsidian 图标注册表。
12. **删除笔记/占位符**：右键 `Delete note…` / `Delete placeholder…`；删除后图上保留**幽灵节点**（中心笔记被删也不会跳走）；自动清理笔记属性里存的关系，但**正文链接/内联关系字段不会自动改写**，会弹 `Remaining references` 窗口让你手动核对；文件走 Obsidian 正常回收站流程。**⚠️ 0.1.3 已重写本节语义**：中心被删改为「回退到最近剩余节点或库根」，幽灵节点仅在「K-Plex 之外删文件」时出现，且新增 `Hide connection`/Hidden 属性与按属性确认的清理范围——以「0.1.1 → 0.1.3 更新」第 4 节为准。
13. **大库与索引**：启动时文件名/路径搜索和当前笔记的 Obsidian 已知关系在索引未完成时即可用，图缓存命中后启动很快；编辑一篇笔记通常是增量更新，全部 K-Plex 视图隐藏时暂停索引；数据陈旧可用工具栏刷新或 `Rebuild K-Plex index`。
14. **本体（Ontology）与 ExcaliBrain 迁移**：可配置 Parent/Child/Friend/Jumper/Previous/Next/Hidden 的字段名，支持 YAML frontmatter 与 Dataview 风格正文字段（无需安装 Dataview）；`Settings → Compatibility` 可**导入 ExcaliBrain 的本体、图/节点/链接样式**，两款插件可共存迁移（K-Plex 用自己的插件 ID `k-plex`）。

### 主要命令

- Open K-Plex / Focus active note in K-Plex / Open K-Plex in side panel / Open K-Plex in pop-out window（仅桌面）
- Rebuild K-Plex index
- Add parent / child / friend / challenger

### 设置分组（README）

1. **Plex behavior** — 导航、布局、可见性、动画、关系行为
2. **Ontology** — 关系字段、编辑器建议、已发现/未分配的库属性
3. **Visual styling** — 画布选项 + Node styling + Link styling
4. **Sidecar** — 伴侧面板行为与 Markdown 模式
5. **Compatibility** — ExcaliBrain 设置导入；0.1.1 起另含 Excalidraw 编辑器节点适配
6. **Actions and shortcuts**（0.1.1 新增）— 本地快捷键、动作是否发布到 Obsidian 命令面板、冲突诊断

## 汉化情况（重点）

> **❗ 再次更新（2026-10-15）：升级到 0.1.1–0.1.3 后，繁中覆盖率下降。** en 顶层键已从 979 涨到 **1,514**，`zh-TW.ts` 只有 **1,034**（缺 **480** 条 ≈32%），缺的正好是新功能文案（`actions.*` 382、`indexing.*` 32、`hotkeys.*` 20、`addRelated.*` 15、`wander.*` 10）；`src/lang/catalog.ts` 为此新增 `EnglishFallbackKey` 英文回退白名单。**简体仍未加入**（无 `zh.ts`）。详见「0.1.1 → 0.1.3 更新」第 8 节。
>
> **✅ 更新（2026-10-08）：语言包已随 0.1.0 正式发布，可以升级了。**
>
> 上游于 **2026-10-07 发布 0.1.0**（距 0.0.5 隔 13 天的首个新版），Release Notes 明确列出 "K-Plex now speaks more languages"，内置德/法/西/荷/日/**繁體中文**/俄 7 种 UI 翻译。
>
> 实测验证（直接下载 0.1.0 release 的 `main.js`，2,022,249 字节）：包内存在 `zh-tw` 键与 `getLanguage()`；语言文本以 `\uXXXX` ASCII 转义存储（45,202 个转义，解码后 CJK 10,545 字、假名 8,164 字），能找到 `開`/`這`/`們`/`設` 等**繁体**字符，**找不到 `简`/`设` 等简体字符**——即 0.1.0 确含繁中、仍无简体。
>
> **结论：升级到 0.1.0 后，Obsidian 界面切到「繁體中文」并重启，即可得到中文界面；简体界面（`zh`）仍回退英文。**（语言在插件加载时读取一次，切换语言后必须重启 Obsidian。）
>
> 历史记录：0.0.5 时期实测发布版 `main.js`（664,947 字节）CJK 计数为 0、无 `zh-tw` 键、英文硬编码——彼时语言包确实未发布（详见 commit `b06f27f`）。
>
> 以下分析基于源码（`src/lang/`，与 0.1.0 构建内容一致）。

### 结论先行

| Obsidian 界面语言 | `getLanguage()` 返回 | K-Plex 界面 |
| --- | --- | --- |
| 简体中文 | `zh` | **英文**（无简体中文目录，回退英文） |
| 繁體中文 | `zh-TW` | **繁体中文**（内置 `zh-TW` 目录，908 条全量命中） |
| 日语/德/法/西/荷/俄 | `ja`/`de`/`fr`/`es`/`nl`/`ru` | 对应语言 |
| 其他任何语言 | — | 英文 |

- **支持汉化，但只内置了繁体中文，没有简体中文。**
- **没有独立语言开关**：语言完全跟随 Obsidian 界面语言（设置 → 一般 → 语言），本地 `data.json` 中不存在任何 language 字段（已核对）。控制台日志、产品名、持久化键名、vault 内容不参与翻译。

### 依据（源码级）

- 语言目录位于 `src/lang/`：`en.ts`（英文源目录，**908 个键**）、`de/es/fr/nl/ja/ru/zh-TW.ts`（各 908 键，与英文键集完全一致——`catalog.ts` 的 `LocaleTranslationMap` 是对 `EnglishKey` 的映射类型，TypeScript 层面强制“每个键都必须翻译”才能编译）。
- 语言选择在 `src/adapters/obsidian/localization.ts`：`createTranslator(getLanguage() || "en")`，即调用 Obsidian 官方 `getLanguage()` API 自动检测。
- 回退规则在 `src/lang/index.ts`（`localeCandidates`）：**精确匹配 → 基础语言 → 英文**。例如 `de-DE`→`de`；`zh-TW`→注册表里的 `zh-tw` 命中；而 `zh` 的基础语言仍是 `zh`，注册表里没有 `zh` 键 → 英文。
- 语言代码依据：Obsidian 官方 `getLanguage()` 文档（返回当前界面语言的 ISO 代码，语言列表见 obsidianmd/obsidian-translations），该仓库语言表为 `zh | Chinese (Simplified) | 简体中文`、`zh-TW | Chinese (Traditional) | 繁體中文`。
- 文档依据：`docs/LOCALIZATION.md`、`docs/ARCHITECTURE.md` 明确“内置目录为 de/fr/es/nl/ja/zh-TW/ru，英文为源与回退”“不支持的语言回退英文”。

### 想要简体中文怎么办

- 上游尚无 `src/lang/zh.ts`；新增需按 `CONTRIBUTING.md` 提 PR、一次性翻译全部 908 条（类型强制，缺一条编译不过），复数形式还需覆盖 `Intl.PluralRules` 要求的类别。
- 短期只能：把 Obsidian 界面切到繁體中文使用 K-Plex（会得到繁体文案），或接受英文界面。

## 0.1.0 使用变化（依据：官方 Release Notes）

> **来源**：https://github.com/zsviczian/kplex/releases/tag/0.1.0 —— 2026-10-07 发布，Release Notes 由作者 zsviczian 撰写，2026-10-08 取回原文。以下 1–9 节全部为**该 Release Notes 的转述/归纳**（标注了原文关键措辞）；原文没有提到的升级细节一律放在最后「实测补充」，并注明核验方式，不与官方说明混同。

### 1. 启动与索引：默认按需索引，不再等全库跑完

原文："K-Plex no longer needs to finish processing your entire vault before it becomes useful."

- **按需索引（On-demand）成为默认**：优先处理你正在用的 Plex 和当下动作所需信息，全索引在后台继续；搜索、导航、局部图、关系编辑**在索引完成前即可用**。
- 可切回 **Eager**（后台跑完全量）；启动极早期就能搜索；缓存图可先显示、后台继续校验；新建/修改笔记不再触发全库重建。
- 新增 **`Settings → Indexing config`** 三项：`Indexing mode`（On-demand / Eager，**改动后需重启 Obsidian**）、`Background indexing speed`（Responsive 推荐 / Balanced / Faster，立即生效）、`Purge index cache`（含缓存体积估算，**清除后需重启**）。
- 默认配置 = **On-demand + Responsive**。原文提醒：索引未完成时"部分全局计数与关系会渐进填充"，由索引指示器显示当前状态。

### 2. 中心节点升级为可切换的内嵌编辑器

- 中心不再只是"代表当前笔记的节点"，可在**紧凑节点 ↔ 内嵌 Obsidian 编辑器**之间切换（Markdown 阅读/编辑、Excalidraw 图↔文切换与缩放适配、Canvas 文件、图片 contain-fit、网页、视频感知布局）。
- 周围的 Plex 会自动为编辑器让位（含调整大小/展开时）；从内嵌内容点开的链接继续遵循 K-Plex 导航与 Obsidian 标签页/窗格行为。

### 3. 搜索拆成两个（互相独立）

| 入口 | 范围 | 能力（原文要点） |
| --- | --- | --- |
| **Vault search — `F4`** | 全库（不局限于已索引的 Plex） | Markdown、附件（含孤立文件）、Canvas、URL、URL 别名 |
| **Find in Plex — `Ctrl/Cmd+F`** | 仅当前屏幕上的图 | 找显示中的笔记名与本体字段名、可选包含文件路径、揭示滚动区域里的匹配、`Enter`/`Shift+Enter` 跳转、**临时过滤匹配笔记并围绕中心重排** |

原文："finding something locally no longer changes your main navigation search."

### 4. 建关系更少弹窗（拖拽工作流）

- 拖**关系闸门**到历史节点/置顶笔记 → 直接建关系；拖**节点主体**到历史/置顶 → 弹出选关系类型。
- 从 Obsidian 文件管理器**拖文件进 K-Plex**：拖到中心=打开该笔记，拖到关系区=建关系；合法放置目标会高亮。
- 索引进行中仍可编辑关系，unlink 立即可用；可见节点的方向性关系计数更准确。
- Add Link / Add Child 对话框**桌面端可拖动**。

### 5. 导航改进

- 从文件管理器拖 Markdown 笔记到 K-Plex → 成为中心。
- 节点右键新增 **`Open` 子菜单**：已存在标签页 / 新标签页 / 相邻窗格 / 弹出窗口。
- 修复"标签组内最近标签页同步"；URL 节点遵循 Obsidian Web Viewer/浏览器偏好、**触摸双击打开**；新增 **`About vault`** 视图（vault 与索引信息）。

### 6. 布局直接在图上调节

- 新控件：横向密度、纵向密度、**1–3 个父列**、子列数、基础字号、节点最大宽度、标签换行、更灵活的长/双行标签。
- **关系区边界拖拽即缩放**；`Area settings` 可为所有区域（含空区域）暴露缩放手柄。
- 过滤器与 Graph Lenses 可重新定位；Plex Find 的过滤可临时隐藏不匹配节点并重排。

### 7. 多语言（详见上文「汉化情况」）

原文列出：German、French、Spanish、Dutch、Japanese、**Traditional Chinese**、Russian；不支持的语言回退英文。

### 8. ExcaliBrain 迁移增强（替代性的官方依据）

原文："The remaining ExcaliBrain compatibility path has been cleaned up and focused on what is useful when moving to K-Plex."

- 导入保留：本体配置、节点样式、**基于标签的节点样式**、关系/链接样式、相关图形样式；导入的样式在 K-Plex 样式管理器里可见可编辑。
- K-Plex 自身的 UI/导航/编辑器/索引偏好**不会被 ExcaliBrain 设置覆盖**。
- **命令统一为 K-Plex 规范 ID**，原文明确提醒："If you previously assigned hotkeys to legacy ExcaliBrain command IDs, review your Obsidian hotkey settings after upgrading."

### 9. 修复与打磨（原文清单摘录）

索引进行中的图形稳定性、可见节点样式恢复（含 Excalidraw 样式）、高引用 URL 的闪烁减少、索引缓存恢复可靠性、触摸交互一致性、图片缩略图、Canvas 缩放、工具栏换行与主题对比度、实时关系计数与过滤、大量移动端/平板/Sidecar/弹出窗布局修复。

### 实测补充（源码核验，Release Notes 未言明的升级细节）

> 核验方式：克隆上游 tag `0.0.5` 与 `0.1.0` 做 `git diff`（136 文件，+45,939/−6,632 行）+ 下载 release 构建产物检查。**以下条目不是官方 Release Notes 内容**。

1. **命令 ID 改名对照**（Release Notes 只提醒"要重查快捷键"，具体 ID 来自源码 diff）：
   | 0.0.5 旧 ID | 0.1.0 新 ID |
   | --- | --- |
   | `excalibrain-start` | `kplex-start` |
   | `excalibrain-rebuild-index` | `kplex-rebuild-index` |
   | `excalibrain-focus-active-note` | `kplex-focus-active-note` |
   | — | `kplex-copy-index-diagnostics`（新增） |
   `kplex-open-popout` / `kplex-open-sidepanel` / `kplex-search` / `kplex-sync-tab-from-plex` / `kplex-sync-plex-from-tab` 不变。
2. **设置文件迁移**（`src/settings.ts` 迁移函数）：`excalibrainFilepath` 字段被剥离（视为 legacy 丢弃）；旧 `compactingFactor` 映射为新键 `horizontalCompactingFactor`（横纵密度自此分离）；新增 `indexingMode` / `indexingThrottle` / `baseFontSize`（默认 12.4）/ `wrapNodeLabels` / `centralNodeMarkdownMode` / `maxWidth`（默认 286，中心 370）等键。
3. **内嵌编辑器默认关闭**：`embedCentralNode` 对已有用户按 `old.kplexInitialized ? Boolean(old.embedCentralNode) : false` 迁移——即老用户升级后**仍是关闭状态，需手动在设置里开启**。
4. **`documentSyncMode`（off/recent/pinned）语义与位置完全不变**（`main.ts` 同步闸门逻辑 0.1.0 仍在），上文「常见问题」的排查在 0.1.0 依旧适用。
5. **繁体语言包确实在 release 构建里**：0.1.0 `main.js`（2,022,249 字节）含 `zh-tw` 键与 `getLanguage()`，语言文本以 `\uXXXX` 转义存储（解码得 CJK 10,545 字、假名 8,164 字，繁体字在、简体字不在）——详见「汉化情况」。
6. **kplex 源码无 Siblings 概念**：`git grep -i sibling 0.1.0 -- src/` 零命中；`renderSiblings`/`siblingNodeStyle` 只作为 ExcaliBrain 遗留键出现在导入逻辑里。此点用于下节与 ExcaliBrain 的对比。

## 0.1.1 → 0.1.3 更新（2026-10-15 核验）

> 依据：上游 `zsviczian/kplex` tag 克隆后 `git diff/log`（`0.1.0..0.1.3` 共 75 提交，src 净 +12,450/−2,231 行）+ README 逐段 diff + 本机 `data.json`/`main.js` 实测。**注**：`0.1.2` 是几乎无功能的补丁版，真正的两波大改是 `0.1.1`（键盘/视图体系）与 `0.1.3`（Wander + 关系写入语义）。

### 版本节奏与体量

| 版本 | 发布（tag 提交时间） | src 改动 | 主题 |
| --- | --- | --- | --- |
| 0.1.1 | 2026-10-10 21:28 +0200 | 90 文件 +8,934/−1,605 | 键盘动作系统、全屏/Zen、排版分档、日期属性角色、启动与 URL 图性能 |
| 0.1.2 | 2026-10-10 21:59 +0200 | 3 文件 +16/−7 | 仅把「显示交叉链接」从快速过滤器补进插件设置页并纳入视图签名（`settingsPolicy.ts`） |
| 0.1.3 | 2026-10-13 19:37 +0200 | 51 文件 +3,560/−741 | **Wander 自动漫游**、Hide connection、删除流程重构、远程图片需同意、移动端侧栏跟随、重命名身份修复 |

### 1. 键盘动作系统「Actions and shortcuts」（0.1.1，最大的一项）

新增整层基础设施（`src/core/plex/actionPreferences.ts`、`internalHotkeys.ts`、`keyboardNavigation.ts`；`src/application/ActionManager.ts`；`src/ui/ActionSettingsController.ts`(542 行)、`ShortcutRecorder.ts`、`KeyboardHelpModal.ts`、`ActionMenuModal.ts`）：

- **图内键盘导航**：方向键在高亮节点间移动、`Alt/Option+方向`跨区跳转、`Enter` 把选中邻居设为中心（中心上是 Rename）、`Ctrl/Cmd+方向` 从中心直接建父/子/友/挑战者；`Backspace`/`Shift+Backspace` 前进后退历史。
- **打字即选节点**：图聚焦时直接输入字符串按标签匹配显示中的节点，`Tab`/`Shift+Tab` 跳下一个/上一个，`Backspace` 改词，`Escape` 清除（不影响 Vault 搜索与中心）。
- **K-Plex 命令面板** `Alt/Option+.`、**快捷键速查表** `Alt/Option+?`；`Ctrl/Cmd+Shift+G` 聚焦图、`Ctrl/Cmd+Shift+E` 聚焦其内嵌/Sidecar 编辑器。
- **设置页 `Settings → K-Plex → Actions and shortcuts`**（新第 6 组）：按动作名或按快捷键搜索，`All / Assigned / Assigned by me / Unassigned / Conflicts` 五种过滤，每个动作最多 4 条本地快捷键，可选「字符」或「物理键位」匹配，红色气泡与 `Conflicts` 标记冲突（K-Plex 内部冲突红字、与 Obsidian 命令冲突为警告色 + 地球图标），改动即时保存且**能进 Obsidian 的设置搜索**。
- **发布（Publication）与本地快捷键分离**：动作可选择是否出现在 Obsidian 命令面板并在全局 Hotkeys 里绑全局键；现有 `Add child/parent/friend/challenger` 四条命令改为**作用于 Plex 中心**（即使焦点在别的笔记编辑器），名字里明确写「selected node」的动作才需要先选中节点。
- 「跨区用方向键越界即离开该区」（`crossSections at arrow-key boundaries`）**新库默认开、老库升级保持关闭**。

⚠️ **对你这个 vault 的实测**：`data.json` 的 `actionPreferences.localBindings["search.focus"]` 迁移时**保留了 F4**，`internalHotkeys.focusSearch` 也是 F4 —— 即升级后 **F4 仍可用**；README 写的 `Alt/Option+/` 是新库默认值，不是你必须改用的键。

### 2. 显示模式与画布操作（0.1.1 起，0.1.3 补右键菜单）

- **Full-screen（Maximize/Minimize）**：桌面端让 K-Plex 盖住整个 Obsidian 工作区（仍在同一窗口内），切到其他原生面板或关闭视图即退出。
- **Zen mode（Expand/Shrink）**：隐藏顶栏工具条、pins 与底部历史，**平板/手机也可用**；两模式互相独立，右下角图控件（缩放/平移/选中）始终保留。
- **`Escape` 退出顺序**：图聚焦且无人占用 Escape 时，先退 Zen、再退全屏；搜索框/连接编辑/原生编辑器与对话框保留自己的 Escape 行为。两种模式只活当次视图会话。
- **Auto fit on navigation**：导航时中心保持居中并随新节点加载自动调整；手动平移/缩放后保持你的视角直到下次导航或 `Fit graph`。
- 空白处右键新增菜单：**K-Plex settings / Zen mode / Full-screen mode / Set background color… / Wander / Report a bug**（`Set background color…` 为 0.1.3 新增，`src/ui/PlexBackgroundModal.ts`，点 Save 才落盘）。
- **按设备分别存排版**（`typographyProfiles`，0.1.1）：字号/标签最大长度/节点最大宽度/标签换行可按 桌面·平板·手机 各配一套并单独重置。你本机该值目前为 `{}`（全用共享默认）。
- 内嵌 Markdown 编辑器新增 **「Scale text with Plex zoom」/「Keep text size」** 两种文字缩放模式，按笔记记忆（`centralNodeMarkdownZoomModes`，你本机 `{}`）；全屏编辑器恒用原生字号。

### 3. Wander —— 让插件带你逛图（0.1.3 新功能）

`src/application/WanderController.ts` + `src/core/plex/wanderRoute.ts` + `src/ui/features/WanderControls.tsx`：

- 入口：命令面板 / 右键空白 Plex → **Wander**（也可从节点菜单「Wander from current center」）。
- 行为：自动进入 Zen 模式，在当前已显示且可导航的节点里按路线漫游，每次移动前先高亮目的地。
- 底部控件：播放/暂停、**每步 3–15 秒**滑杆、`X` 停止；导航/编辑/平移或使用其他控件会暂停，按 Play 从当前中心继续；路线走尽或 Plex 暂不可用时暂停并提示；`X` 或 `Escape` 停止并恢复此前的 Zen 状态（全屏不受影响）。

### 4. 关系写入/删除语义变化（0.1.3，最需要留意的行为改动）

- **删除逻辑重写**（`aee8bbb` scope node deletion、`src/ui/DeleteNodeModal.ts` +180 行、新键 `removeOntologyLinksOnDelete` 默认 `true`）：README 原先「删除后图上保留幽灵节点、中心被删也不跳走」的描述**已被替换**为——删除走 Obsidian 回收站；K-Plex 从导航历史里移除它，**中心笔记被删时会回到最近剩余节点或库根**；只有在 K-Plex 之外删除文件时，中心节点才保留为占位符。
- 删除预览**默认只清理已配置的关系属性（含 Hidden 属性）里的引用**；其他属性保留，除非你对「该笔记 + 该属性」明确选择 `Remove references` 或 `Keep links and hide connection`。**Markdown 正文链接与 `key:: value` 内联字段一律保留供人工核对**（`Remaining references` 窗口继续存在，并新增「报告失败的来源」能力）。
- 新增 **Hide connection / Hidden 关系**（`src/ui/HiddenFieldSetupModal.ts`）：连接右键或 Connection details 里选「Hide connection」→ 保留所有源链接，改为在指定笔记写入一个 Hidden 关系属性；方向性明确（决定「哪个笔记作为中心时该连接被隐藏」，另一端为中心时连接仍可能显示）；未配置 Hidden 属性时会先引导你创建。
- 新增设置 `allowRemoteNodeImages`（**默认关**）：库内图片照常，`http(s)` 远程图片必须显式允许——官方说明它会带你的 IP 去请求对方主机，关掉不能撤回已发出的请求，被拦截的值回退本地图片或普通标签。
- `0bd2907` 修复：显式本体字段的**箭头方向优先级**得到保留（对应 `inverseArrowDirection`，你本机 `true`）。
- `3ab882` 修复：笔记重命名后原生图身份保持（issue #126）；`b76f7b7` 修复移动端侧边栏跟随与中心在主标签打开；`67c9652` 启动期复用已解析正文避免重复读取。

### 5. 关系来源从 9 种变 10 种，日期属性角色可配

- `src/core/graph/evidence.ts` 的 `EvidenceSourceKind` 新增 **`property-url`**（frontmatter 属性里的 URL），共 **10 种**；`EvidenceRole` 增加 `hidden`。
- **日期属性关系角色可配置**（`datePropertyRelations`，0.1.1，新键）：0.1.0 时日期证据恒为 `RelationType.INFERRED`，0.1.3 写成 `RelationType.DEFINED` 并可在下拉里选 `parent / left(friend) / child / right(challenger) / previous / next`；**你本机值 = `parent`**，即日记日期属性现在算「显式定义的父关系」。
- 0.1.3 起属性建议/本体补全对超长粘贴行的匹配做了上限约束（`8858259`）。

### 6. 性能与状态提示（0.1.1 为主）

- `perf: reduce cached URL graph restoration work`、`Reduce search allocations during dense URL publication`、`Improve cached source replay and dense URL update responsiveness`、`Bound startup cache restoration lifetimes` —— 针对「URL 节点多的库打开卡住 / 大段粘贴冻结」的一轮优化（对应 issue #34 水合调查、`docs/validation/large-paste-freeze-2026-10-09.md`）。
- 索引状态卡死修复（`indexing-status-stuck` PR #82，重写 `useIndexStatus`），0.1.3 又补了索引提示的 callout（`d6d3970`）。
- `Fix Plex slider gestures, semantic gate counts and Excalidraw follow`（`188f2b7`）：0.1.0 的区边界拖拽滑杆手感修正 + **闸门计数改成语义计数**（与本记录「边上 `○ 0/○ 1` 计数」一节相关，计数口径已变），Excalidraw 跟随修复。
- **Report a bug / 诊断报告**（0.1.1，`supportReport*.ts` + `SessionEventRecorder.ts`）：工具栏 Bug 图标复制诊断报告，内容含活动插件名与版本、自定义主题名、启用/可用的 CSS 片段数量，**明确排除笔记正文、路径与片段名**；Zen 模式下改从命令面板 `K-Plex: Report a bug` 进入；不自动提交任何东西。Zen 里图不可达时另加**浮动工具栏**（见 `filter`/`settings` 新键 `settings.ui.zen.floatingToolbar*`）。
- Excalidraw 兼容新增 `excalidrawFitOnNodeOpen`（**默认 true**）：在普通编辑器节点里打开/导航到 Excalidraw 绘图时自动适配画布（即使 Excalidraw 自己的 fit-on-open 关着），未交互的绘图在 Plex 缩放时也会重新适配；位置 `Settings → K-Plex → Compatibility → Excalidraw`。

### 7. 建关系对话框增强（0.1.1）

`src/ui/NewRelatedNoteModal.tsx` 改名为 `.ts` 并大改（+527 行）：可**显式选择创建后动作**（Return / Create another / Follow node / Edit note，默认遵循 `Open for editing`）、`Ctrl/Cmd+Shift+Enter` 用同一原点和本体继续加下一个节点、对话框打开期间导航到别处不会改变已捕获的原点、保存成功但图更新未跟上时提供定向刷新并防重复提交、部分创建失败给出「链接或打开已存在文件」的恢复入口。Previous/Next 也正式进入「可从 Plex 直接创建」的关系列表（README 那句从 Parent/Child/Friend/Challenger 补成六种）。

### 8. 汉化现状在 0.1.3 的回退（重要，见「汉化情况」结论更新）

- `src/lang/` 目录**仍无 `zh.ts`**：简体依旧回退英文（本机 0.1.3 `main.js` 2,464,294 字节内含 `zh-tw` 键，无简体字符）。
- 但**繁中覆盖率大幅下降**：en.ts 顶层键 979 → **1,514**，`zh-TW.ts` 仅 939 → **1,034**，即 **480 个键（约 32%）无繁体译文**；`src/lang/catalog.ts` 新增 `EnglishFallbackKey` 白名单机制（历史「英文回退许可」），**未译的正是新功能**：`actions.*` 382 条、`indexing.*` 32、`hotkeys.*` 20、`addRelated.*` 15、`wander.*` 10 等。日语/德语同为 1,034，各语言这次都没跟上。
- 结论：**升级到 0.1.1+ 后，即使界面切「繁體中文」，Actions and shortcuts 设置页、Wander 控件、索引状态等新 UI 仍会显示英文**（0.1.0 时「908 条全量命中」的说法只适用于 0.1.0）。

### 一句话回答「有没有大改进」

有：**0.1.1 的键盘动作系统 + 全屏/Zen + 按设备排版**把 K-Plex 从「鼠标点图」升级为「可键盘全程操作的工作台」，**0.1.3 的 Wander**是新增的独立玩法，**0.1.3 的删除/隐藏连接语义重写**则改变了插件对你笔记属性的写入范围（比前两者更需要注意）；同期还有 URL 图性能与索引状态卡顿的一轮修复。**没有**再动 0.1.0 那次的按需索引架构，也**没有**新增简体中文。


### 9. 上手与配置清单（0.1.3，按本机 data.json 实测取值）

> 入口名称用英文原文标注 —— 这些新 UI 的繁中键未译（第 8 节），中文界面下也是英文。

| 功能 | 入口/开关位置 | 本机现状 | 要做的事 |
| --- | --- | --- | --- |
| 键盘导航全套 | 先点图空白处让**图获得焦点**：方向键选节点、`Alt/Option+方向`跨区、`Enter`设中心、`Ctrl/Cmd+方向`建父/子/友/挑战者、直接打字按标签匹配、`Alt+.` 动作面板、`Alt+?` 快捷键表、`Ctrl/Cmd+Shift+E` 聚焦编辑器 | `localBindings` 已迁移 15 条（含 `search.focus = F4`）、`characterShortcutsEnabled: true` | 零配置可用；F4 仍有效 |
| 方向键越界跨区 | `Settings → K-Plex → Actions and shortcuts` → **Move across section boundaries** | `crossSectionAtBoundary: false`（老库默认关） | 想要就勾上 |
| 动作是否进 Obsidian 命令面板 | 同一页每项的 publication 开关；已默认可发布的命令 `kplex-wander`/`kplex-actions`/`kplex-support-report-bug`/`kplex-focus-graph`/`kplex-history-back`/`-forward`/`kplex-toggle-pin`/`kplex-open-pins` 可在 `设置 → 快捷键` 搜 K-Plex 绑全局键 | `publishedCommands: {}`（全用代码默认值） | 需要全局键再开 |
| Zen / 全屏 | 工具栏 **Expand / Shrink**（Zen）与 **Maximize / Minimize**（全屏，**仅桌面**，动作目录里名为 Toggle Zen mode / Toggle fullscreen），或右键空白 Plex 菜单；`Escape` 先退 Zen 再退全屏 | 视图会话级，不持久化 | 无需配置 |
| **Wander 漫游** | **右键空白 Plex → 第一项 Wander**（shuffle 图标）/ 命令面板 `K-Plex: Wander` | — | 零配置；底部滑杆调 3–15 秒/步 |
| 交叉链接显示 | `Settings → K-Plex → Plex behavior → Content visibility → Show cross links`（0.1.2 补进设置页） | `showCrossLinks: false`、`crossLinkOpacity: 85` | 想让外围节点之间的横向连线可见就打开 |
| 按设备排版 | `Settings → K-Plex → Visual styling` 的 **Shared typography defaults** 与 桌面/平板/手机 各自页 | `typographyProfiles: {}` | 有移动端字号需求再配 |
| 中心内嵌编辑器（`embedCentralNode`） | **不在设置页**（`src/settings.ts` 只有接口/默认值/迁移，没有对应控件）。实际入口两处：① **中心节点右上角的角标按钮**（`file-text` 图标，tooltip **Use editor as central node**，`PlexGraph.tsx` L3644-3657）→ 点一下即开启，开启后在编辑器工具条上用 **Use normal central node** 恢复（`CentralNodeEditor.tsx` L212）；② 图获得焦点时 `Alt/Option+.` 打开 K-Plex command palette → **Toggle center editor**（动作 ID `view.center-editor.toggle`，`App.tsx` L938） | `embedCentralNode: false` | 该动作**默认不发布**到 Obsidian 命令面板（不在 `NEW_PUBLISHED` 列表），要全局快捷键需先在 Actions and shortcuts 页打开它的 publication；前提条件 `centralEditorCapable` = 中心是支持内嵌的文件节点（或可嵌入的 URL） |
| 内嵌编辑器文字缩放 | 开启上面的内嵌编辑器后，编辑器工具条里选 **Scale text with Plex zoom / Keep text size**（按笔记记忆） | `centralNodeMarkdownZoomModes: {}` | 依赖上一行；Excalidraw 自动适配（`excalidrawFitOnNodeOpen: true`）同样只在编辑器节点里生效 |
| 隐藏连接（保留源链接） | 连接右键 → **Hide connection** | `hierarchy.hidden: ["hidden"]` 已配置 | 可直接用；注意方向性（只在写入该属性的笔记作中心时隐藏） |
| 删除笔记的清理范围 | 右键 → `Delete note…` 预览 | `removeOntologyLinksOnDelete: true`、`confirmFileDelete: true` | 无需配置；留意中心被删现在会跳回最近节点 |
| 远程图片 | `Settings → K-Plex → Visual styling → Node styling → Allow remote node images` | `allowRemoteNodeImages: false` | 除非确有需要，保持关闭（会把 IP 暴露给图片主机） |
| 日期属性角色 | `Settings → K-Plex → Plex behavior → Default Date role` | `datePropertyRelations: "parent"` | 已生效：解析到日记的日期属性算显式父关系 |
| 诊断报告 | 工具栏 **Bug 图标** → `Report a bug`（Zen 下用命令 `K-Plex: Report a bug`） | — | 复制前可预览，内容不含笔记正文/路径 |

## 能否替代 ExcaliBrain（2026-10-08 对比）

> 两侧信息均取自官方一手材料：K-Plex 行 = 0.1.0 官方 Release Notes + 本文件前文实测；ExcaliBrain 行 = 其仓库 README 与 manifest（2026-10-08 取回，另见 [ExcaliBrain.md](./ExcaliBrain.md)）。结论为在这些事实之上的判断。

| 维度 | K-Plex 0.1.0 | ExcaliBrain 0.2.19 |
| --- | --- | --- |
| 关系模型 | 上/下/左（Friend+Jump）/右（Challenger）/前/后 **6 类** | README 明确 **5 类**：Children / Parents / Friends / Other Friends（右侧横向）/ **Siblings** |
| 推断规则 | 前向→child、反链→parent、互链→friend（见「关系语义速查」） | README：同左，另加 **父的子 = Siblings** |
| 关系字段来源 | 自解析 Dataview 风格 `::` 内联字段 + frontmatter + 标签 + 链接，**无需装 Dataview** | README 前置条件：**Dataview 与 Excalidraw 都必装**；关系来自 dataview 字段、标签、YAML |
| 渲染方式 | 自带渲染器，固定方位自动布局（0.1.0 的拖拽用于建关系，未提供节点自由摆放） | Excalidraw 画布；manifest 描述自称 "editable graph view"（自由摆放程度未核实） |
| 0.1.0 带来的替代筹码 | F4 全库搜索、图内 Find、内嵌中心编辑器、按需索引、布局直调、Graph Lenses/Sidecar、移动端布局 | —（0.2.19 仍聚焦关系图本体 + Hover Editor 集成） |
| 中文界面 | **繁中**（0.1.0 起），**无简体** | **简体 + 繁中**（24 语言，`src/lang/locale/zh-cn.ts` 已核） |
| 成熟度 / 风险 | 项目 2.5 周，0.1.0 属早期；README 警告"可能改动 vault、先备份"（0.0.5 时读取） | 2022-04 创建、1000 stars、0.2.19 于 2026-09-29 发布，持续维护 |
| 迁移路径 | Release Notes 第 8 节：导入保留本体/节点/标签/链接样式，K-Plex 本地偏好不被覆盖，可双装共存 | 被迁移方 |

### 结论

**核心关系导航能力已经可以替代**：本体字段、推断规则、标签样式、导入迁移在 0.1.0 全部齐备——官方原话是把 ExcaliBrain 兼容路径"清理并聚焦于迁移到 K-Plex 时有用的部分"，且不再需要 Dataview + Excalidraw 两个前置插件；搜索/编辑/索引体验全面领先。作者的定位也很清楚：ExcaliBrain 是被迁移对象，K-Plex 是主线。

**三个仍不等价的点**（决定你是否立刻停用 ExcaliBrain）：

1. **Siblings 视角缺失**——kplex 源码零命中（见实测补充 6），"父的子互为兄弟"的外围区域没有对应物；
2. **简体中文界面**——kplex 只有繁中，简体回退英文；
3. **成熟度差一个量级**——4 年打磨 vs 2.5 周新项目，稳定性与数据安全风险不在同一档（官方仍建议备份后使用）。

**建议**：升级 0.1.0 后**先双装试用**（官方明确支持共存），以 K-Plex 当主视图跑 1–2 周；若你不依赖 Siblings 区、接受繁体/英文界面、期间无异常，再停用 ExcaliBrain；否则保留它作对照与回退。

## 使用该插件新建文件放置在哪里（重点）

### 路径 1：关系对话框的“新建笔记”（最常用）

代码：`src/main.ts` → `createNewRelatedFileForOrigin()`（L4466）：

```ts
// FileManager.getNewFileParent 是应用用户“新建笔记位置”偏好的公开 API
const configuredParent = this.app.fileManager.getNewFileParent(sourcePath, proposedName);
```

- 调用 Obsidian 公开 API `fileManager.getNewFileParent()`，即**完全遵循 Obsidian 全局「设置 → 文件与链接 → 新建笔记位置」**（仓库根目录 / 与当前文件相同文件夹 / 指定文件夹）。
- 基准路径 `sourcePath` 取自**关系起点（当前中心笔记）的路径**，而不是弹窗时恰好激活的标签页。
- 结果：`vault.create(文件夹/名称.md)`，落地前会 `ensureFolderPath()` **自动补建缺失的文件夹**；**重名不创建**并弹 Notice（`file.existsAt` / `note.existsNamed`）。
- **你 vault 的实测结果**：`app.json` 中 `newFileLocation: "folder"`（指定文件夹）+ `newFileFolderPath: "0-Inbox"` → 通过 K-Plex 关系对话框新建的笔记一律落在 **`0-Inbox/<名称>.md`**，与中心笔记在哪个文件夹无关。

### 路径 2：文件夹相关手势（显式指定文件夹，忽略全局设置）

- 从**文件夹节点的 Child 闸门**向外拖（`PlexGraph.tsx` L1991 `folderChildCreation`），或把**普通笔记的闸门拖到某个文件夹节点**上（L2496-2498）→ 打开 `CreateFolderNoteModal`（`src/ui/CreateFolderNoteModal.ts`）→ `createNewNodeInFolder()`（`main.ts` L4375）按 `folder.path`（`folder:/` 表示仓库根）**直接创建在该文件夹内**，不看全局“新建笔记位置”。
- 该对话框可选 Markdown 或 Excalidraw，支持 `Ctrl/Cmd+Enter` 快捷创建、`Open for editing` 开关。
- ⚠️ 你的配置里 `showFolderNodes: false`，**文件夹节点当前不可见，这套入口暂时用不到**；需在 Settings → K-Plex → Plex behavior 中打开文件夹节点显示。

### 路径 3：占位符（Placeholder）物化 —— 双击未解析链接创建缺失笔记

代码：`ghostCreationLocations()`（`main.ts` L4627）+ `createGhostNote()`（L4676）：

1. 占位名自带路径（如 `folder/note`）→ **用该显式文件夹**；
2. 否则取该节点的**每个语义父笔记**分别跑一次 `getNewFileParent()`，得到候选文件夹集合（去重）；集合为空则回退到 `settings.lastActivePath` 所在解析结果；
3. **只有一个候选文件夹且未安装 Excalidraw → 直接创建**（不留选择）；否则弹出 **`MaterializeGhostModal`** 让你选择 文件夹（候选列表，含“仓库根”标签）+ Markdown/Excalidraw 类型。
- **你 vault 的实测推演**：全局位置是指定 `0-Inbox`，所有候选都会解析成同一个 `0-Inbox`（集合大小为 1）；但你装了 Excalidraw → 仍会弹窗让你选 Markdown 还是 Excalidraw。

### 路径 4：Excalidraw 文件

`createNewFileInFolder()`（`main.ts` L4280）中 `kind === "excalidraw"` 分支：

- 文件夹与普通笔记相同（按上面三条规则确定）；
- 文件名：默认 `名称.excalidraw.md`（走 `ExcalidrawAutomate.create()`）；Excalidraw 兼容模式为 `名称.excalidraw`（走插件 `createDrawing()`）；关闭 `.excalidraw.md` 扩展名时为 `名称.md`；
- 装了 Excalidraw 才会出现该选项。

### 创建后的写入行为

- 新建笔记与关系**立即出现在 Plex**，不等 Obsidian 后台索引；
- 按 `nameFields`（你配置为 `aliases`）把自由输入的标题写进 frontmatter 显示名字段，非 `aliases` 字段则写原值，有 alias 则写 `aliases`；
- 关系写入起点/终点笔记的 YAML 属性或正文字段（新增属性追加在属性列表末尾）；
- 若开启 `Open for编辑`，新笔记成为中心并在 Sidecar 中用普通 Markdown 编辑器打开。

### 汇总表（结合你 vault 的实际设置）

| 创建入口 | 实际落盘位置（你的 vault） |
| --- | --- |
| 关系对话框 → Create new note | `0-Inbox/`（跟随全局「新建笔记位置=指定文件夹」） |
| 文件夹 Child 闸门拖出 / 笔记闸门拖到文件夹 | 该文件夹本身（需先开启 showFolderNodes） |
| 双击未解析链接 / Placeholder 物化 | 单候选 `0-Inbox` + 装了 Excalidraw → 弹窗选 Markdown/Excalidraw 后创建于 `0-Inbox` |
| Excalidraw 绘图 | 同上文件夹，`名称.excalidraw.md`（兼容模式 `名称.excalidraw`） |

## 关系语义速查（六个闸门分别是什么、什么时候用）

README 只给了方位表，语义要从本体默认字段与前代 ExcaliBrain 的定义里读（以下均有源码/文档依据）：

| 闸门 | 角色名 | 默认识别的字段（`src/settings.ts` L68-69） | 语义与典型用法 |
| --- | --- | --- | --- |
| 上 | Parent | `Parent`（及你迁移来的 inception/North/origin/source/u/up 等） | 上级/来源/所属 |
| 下 | Child | `Child`（及 leads to/contributes to/nurtures/South/d/down 等） | 下级/产出/推论 |
| **左** | **Friend / Jump** | `Friends, Friend, **Jump, Jumps, j**, similar, supports, alternatives, advantages, pros` | **平级横向关联（中性 + 正向）**，见下文详解 |
| **右** | **Challenger** | `Challenger, opposes, disadvantages, missing, cons` | **对立/反方/缺口**，见下文详解 |
| 左侧序列 | Previous | `Previous, Before, Prev, w, West` | 时序/阅读顺序的"前" |
| 右侧序列 | Next | `Next, After, e, East, n` | 时序/阅读顺序的"后" |

### 「跳转（Jump）」不是第五种关系，就是左侧 Friend 的另一个名字

- K-Plex 的 README 本体列表写作 **"Friend / Jump"（同一格）**；设置页里那个左侧文本框的文案 key 就叫 `settings.ui.left.friend.jump.fields`（界面显示 "Friend fields"）；
- 默认字段列表把 `Jump, Jumps, j` 和 `supports, similar, pros...` 放在**同一个 leftFriends 列表**里（`settings.ts` L68）；
- 语义来源是 TheBrain 的 jump link（K-Plex README 声明借鉴 TheBrain 导航模型）：**没有层级、也没有正反立场的"相关联、可横向跳过去"的笔记**——纯粹的旁挂链接。

**左侧（Friend/Jump）什么时候用**：

1. 中性跳转：两篇笔记相关但不构成上下级（同主题的另一面、参考资料、概念旁证）→ 用 Jump 类字段或干脆普通互链；
2. 正向互证：论证结构里的正方证据、同主题互替关系——默认字段本身就是这批词：`supports`（支持）、`pros`/`advantages`（优点）、`similar`（相似）、`alternatives`（替代方案）。

**右侧（Challenger）什么时候用**：对立面与缺口——`opposes`（反对）、`cons`/`disadvantages`（缺点）、`missing`（缺失/待补）。左右并排正好构成"正方 vs 反方"的论证视图；这继承自 ExcaliBrain 的 "Other Friends（右侧横向关系）"，K-Plex 把它定名为 Challenger（`settings.ts` L437 注释："K-Plex adds Challenger as the canonical right-gate ontology while retaining every imported field"）。

**Previous / Next**：只有顺序含义（时间线、阅读顺序、工作流步骤），放在左右两侧与"左=前、右=后"的时间轴直觉一致；与 Friend/Challenger 共用左右区域但是独立字段组。

### 没写字段时的推断规则（ExcaliBrain README + K-Plex en.ts）

- 前向链接（A 链到 B）→ A 是 B 的 **child**；
- 反链（backlink）→ **parent**；
- **互相链接 → friend**（`en.ts` L4046："Ordinary links provide evidence in both directions, so the pair resolves to an inferred friend relationship"）；
- 父的子 = **siblings**（外围区域）；
- 同一篇笔记同时命中多个角色字段 → 冲突时**横向按 friend 呈现**（`en.ts` L4041），且 frontmatter 字段优先于正文字段。

### 关系是否必须靠正文 `key:: value` 标明（否，0.1.3 起共 10 种来源）

> 依据：上游 `src/core/graph/evidence.ts`（`EvidenceSourceKind` 定义）、`src/core/graph/compiler.ts`、`resolver.ts`、README；原核验于 0.1.0 tag 之后 1 提交（2026-10-08），**2026-10-15 复核 0.1.3：新增 `property-url`，共 10 种**。

**结论：不是必须。** `key:: value`（正文内联字段）只是 10 种关系证据来源之一（`inline-ontology`）：

| 来源（sourceKind） | 写法/产生方式 | 关系类型 |
| --- | --- | --- |
| `obsidian-link` | 普通 `[[双链]]` | **推断**：A 链到 B → A 是 B 的 child；互链 → friend |
| `unresolved-link` | 未解析链接 / 占位符 | 推断 |
| `frontmatter-ontology` | YAML 属性，如 `Parent: [[笔记]]` | 定义（**优先级最高**） |
| `inline-ontology` | 正文 `key:: value` | 定义 |
| `body-url` | 正文 URL | 推断 |
| `property-url`（0.1.3 新增） | frontmatter 属性里的 URL | 推断 |
| `date-property` | 日期属性（解析到日记） | 推断（**0.1.3 起为「显式定义」且角色可配**，`datePropertyRelations` 默认 `parent`） |
| `file-tree` | 文件夹位置本身（folder→文件 = child） | 定义 |
| `tag-tree` | 标签层级、标签成员 | 定义 |
| `url-origin` | URL 来源节点 | 推断 |

README L123 原话："A visible connection may come from YAML properties, body fields, ordinary links, folder/tag structure, URLs, dates, or other supported sources."

要点：

1. **UI 建关系不碰正文**：拖闸门/命令面板/右键创建的关系由 `main.ts` `writeRelationship()` → `relationshipMetadataWrite.ts` L118 `app.fileManager.processFrontMatter()` **自动写进 YAML frontmatter**，字段名取 `relationDefaultFields`（默认 Parent/Child/Friend/Challenger/Previous/Next），新增属性追加在属性列表末尾。
2. **只靠双链即可出图**：无任何字段时按推断规则显示；默认 forward→child（`inverseInfer: false`）、互链 → friend（`resolver.ts` L258 `bidirectional-inferred`）；设置 `inferAllLinksAsFriends: false`（默认）表示不把普通链接全当 friend——三项均见 `settings.ts` L253-254。
3. **YAML 比正文 `::` 权威**：`evidence.ts` L495 `applyOntologyPrecedence()` —— 同一对笔记冲突时 frontmatter 胜出，正文 inline 证据保留但被标记 suppressed（`frontmatter-overrides-body-ontology`）。
4. **`key:: value` 实际只出现在两种场景**：手工书写或编辑器 OntologySuggester（`OntologySuggester.ts` L91 插入 `field:: `）；ExcaliBrain 遗留正文字段（K-Plex 自带解析，无需 Dataview）。
5. **本 vault 限制**：`showFolderNodes`/`showTagNodes` 均为 `false`，`file-tree`/`tag-tree` 两类来源当前不生效；实际可用的是 双链推断 + YAML 属性 + 正文 `::` + URL。

### 自定义字段映射

`Settings → K-Plex → Ontology → Relationship fields`（对应 `hierarchy.leftFriends` / `hierarchy.rightFriends` 两个多行文本框，一行一个字段名、按行优先级匹配）。你 vault 里已按 ExcaliBrain 习惯配置好了（左：advantages/alternatives/pros/similar/supports/Jump…；右：cons/disadvantages/missing/opposes）。

## 核心配置项（本地 data.json 节选）

| 配置项 | 当前值 | 说明 |
| --- | --- | --- |
| `nameFields` | `aliases` | 节点显示名来源字段（可填逗号分隔优先级列表，如 `title,aliases`） |
| `relationDefaultFields` | parent/child/left/right/previous/next 各有默认字段 | 每种关系默认写入的属性名 |
| `newNodeDefaultType` | `markdown` | 新建节点默认类型（markdown / excalidraw） |
| `editNewNodeAfterCreate` | `false` | 新建后是否自动打开编辑 |
| `showFolderNodes` / `showTagNodes` | `false` / `false` | 文件夹/标签节点可见性（关闭则无文件夹 Gate 手势） |
| `indexUpdateInterval` | `60000` | 索引刷新间隔（毫秒） |
| `animationSpeed` | `1` | 导航动画速度 |
| `graphDepth` | `1` | 图深度 |
| `parentColumns` / `childColumns` | 2 / 5 | 父/子区列数（另有 9 套 `layoutProfiles` 按设备×视图分别存） |
| `connectorStyle` | `bezier` | 连接线样式 |
| `followActiveFile` | `false` | 是否跟随当前活动笔记 |
| `sidecarPosition` / `sidecarMarkdownMode` | `right` / `source` | Sidecar 位置与编辑模式 |
| `thumbnailProperty` / `nodeImageProperty` | `thumbnail` / `node-image` | 图片节点属性名 |
| `primaryTagField` / `noteTypeField` | `Note type` | 属性值节点样式所用字段 |
| `confirmFileDelete` | `true` | 删除文件是否总是确认 |
| `graphLenses` | `[]` | 已保存的 Graph Lenses |
| `lastActivePath` | `0-Inbox/查询 Cloudflare 边缘节点位置.md` | 占位符物化的回退基准 |
| `navigationHistory` | 3 条 | 历史记录（也持久化） |

**本地 data.json 的额外观察**：其中包含大量 ExcaliBrain 遗留/兼容字段（`excalibrainFilepath`、`hierarchy.parents/children/leftFriends/...` 本体字段表、`ontologySuggester*Trigger` 触发词、`baseNodeStyle` 的 roughness/fillStyle 等 Excalidraw 风格参数、`primaryTagField`），说明该配置已按 `Settings → Compatibility` 导入过 ExcaliBrain 设置（或由其升级而来）；`kplexInitialized: true` 表示已完成初始化索引。

## 使用示例

1. 安装并启用 K-Plex（社区市场搜索 K-Plex，或 BRAT 指向 `zsviczian/kplex`）。
2. 命令面板执行 **Open K-Plex**（或侧边栏图标），首次等待索引完成，之后启动复用缓存很快。
3. 单击某笔记设为中心，围绕它的四个方向即父/子/友/挑战者区域。
4. 从节点闸门向外拖出空白处 → 弹出关系对话框 → 输入名称回车新建笔记（你的环境会创建到 `0-Inbox/`），或选择 Placeholder 只记一条未解析关系。
5. 右键连接 → `Connection details…` 查看该关系的来源（frontmatter 属性 / 正文字段 / 普通链接 / 文件夹 / 标签）。
6. 漏斗按钮做快速过滤；`Settings → ... → Graph Lenses` 建可复用镜头，例如“只显示 `working-on` 关系”并给它换颜色。

## 注意事项

- **上游仍处早期版本**（0.1.0，2026-10-07；0.0.5 时期 README 明确警告：**可能修改你的 vault，重要笔记操作前先备份**，先在小范围测试笔记上试）。0.1.0 是大改版（索引/编辑/搜索均有架构调整），从 0.0.5 升级前建议备份 `data.json` 与索引缓存。
- 社区市场条目标注“未经 Obsidian 员工人工审核”。
- 需要 **Obsidian ≥ 1.13.0**（旧版本装不上）。
- **简体中文用户会看到英文界面**（仅繁體中文命中内置翻译），无法在插件内切换语言。
- 删除只清理笔记属性中的关系，**正文里的链接不会被自动改写**，会弹 `Remaining references` 窗口要求人工核对——这既是保护也是手工负担。
- 文件夹 Gate、标签节点相关能力受 `showFolderNodes` / `showTagNodes` 开关影响（当前均为关闭）。
- 修改本体字段名/关系字段前，建议先用 `Import ExcaliBrain settings` 之外的干净配置试验，避免与既有 frontmatter 字段冲突。

## 联动参考

- **[ExcaliBrain](./ExcaliBrain.md)**：K-Plex 的直接前身/同作者插件，可在 `Settings → Compatibility` 导入其本体与图/节点/链接样式，两者可共存逐步迁移（`excalibrainFilepath` 等字段即迁移痕迹）。成熟度、依赖与汉化对比详见其研究记录。
- **[Excalidraw](./Excalidraw.md)**：可选依赖。安装后关系对话框与文件夹建笔记对话框多出“Excalidraw”按钮，创建 `*.excalidraw.md` 绘图；K-Plex 不强制要求。
- **Dataview**：兼容 Dataview 风格内联字段（如 `thumbnail:: [[img.jpg]]`）与 frontmatter 属性，但**无需安装 Dataview**。
- **Obsidian Bases**：Graph Lenses 的可视化构建器交互（字段-运算符-值）明确借鉴 Bases，但无功能依赖。
- 与 [Canvas Enhance](./Canvas%20Enhance.md)、[Advanced Canvas](./Advanced%20Canvas.md) 等 Canvas 类插件无直接联动（K-Plex 只把 Canvas 文件当作可搜索/可显示的节点）。

## 常见问题：边（连线）上没有关系文字

**原因：「显示关系标签」开关默认关闭（`baseLinkStyle.showLabel` 源码默认值 `false`，`src/settings.ts` L41），且通用 6 关系类型名字被内置屏蔽。** 源码链路（0.1.0+13 提交克隆）：

- `src/ui/PlexGraph.tsx` L635：`const label = style.showLabel ? relationLabel(edge.typeDefinition) : null` —— 开关关着时边上直接不渲染文字；
- 即使开关打开，`relationLabel()`（L372-376）会把 `GENERIC_RELATION_LABELS`（L127-134，含 parent/child/friend/challenger/previous/next 以及 folder-tree / tag-tree / inferred-link / attachment 等内置名）静默返回 null —— 只有**你重命名过、非通用自定义名**的本体字段（如 `hierarchy.parents` 填 `部署于`）才会在边上显示文字。

**开关位置（已更正，非「UI」分组）**：`Settings → K-Plex → Visual styling → Link styling 子页 → Link appearance 区块 → "Show relationship labels"`（`src/settings.ts` L1980-2044）。同分组还有「Relationship label color / size」可一起调。

**边上你看到的 `○ 0` / `○ 1` / `○ 9` 不是关系标签**，是节点连接端口（gate）旁的「该方向当前可见关系数量」，由 `showNeighborCount`（默认 true，`src/settings.ts` L308；源码 `src/ui/ThoughtNode.tsx` L238）渲染，受 `Plex behavior → Content visibility → Gate counts` 开关控制（L1890），与「边上有没有文字」无关。

**让线上有文字的唯一正确做法**：`Settings → K-Plex → Ontology → Relationship fields` 里把某方向的字段（`hierarchy.parents` / `hierarchy.children` / `hierarchy.leftFriends` / `hierarchy.rightFriends` / `hierarchy.previous` / `hierarchy.next`）填上自定义词（如「部署于」「依赖」「包含」），同时在笔记 frontmatter 或正文里实际写对应字段（`部署于:: xxx` 或 YAML `部署于: xxx`），K-Plex 识别到后才会在该条关系边上显示那个词；通用 6 类型永远显示不出来（设计屏蔽，非 bug）。

## 常见问题：切换/打开其它笔记后，K-Plex 中心不动，一直是第一次打开的那篇

**原因：笔记标签页同步 = off（默认值），属设计行为，不是 bug。** 你本地 `data.json` 中 `documentSyncMode: "off"`（同时 `followActiveFile: false`、`autoOpenCentralDocument: false`，三者由同一开关联动写入）。

源码链路（已核对上游 main）：

- `src/ui/App.tsx` L295-317：监听 `file-open` / `active-leaf-change` → `followFile()` → 只有 `plugin.shouldFollowDocumentFile(file)` 通过才 `activate(target)` 切换中心；
- `src/main.ts` L2029-2039 `shouldFollowDocumentFile()`：`if (!this.syncLeafToKplexEnabled()) return false;`；
- `syncLeafToKplexEnabled()` = `settings.documentSyncMode !== "off"`（L2027）→ off 时永远 false → **任何笔记的打开/切换都不会移动 K-Plex 中心**，中心停在 `lastActivePath`（本 vault 为 `0-Inbox/查询 Cloudflare 边缘节点位置.md`）。

**解决方法（三选一）：**

1. **改为持续跟随**：K-Plex 工具栏右上角同步按钮（off 时是断链 `unlink` 图标，在别名按钮左侧）→ 菜单选 **「K-Plex linked to most recent note tab」**（`link` 图标 = `documentSyncMode: "recent"`，跟随最近使用的笔记标签页）或 **「K-Plex pinned to one fixed note tab」**（`pin` 图标 = `pinned`，固定跟随某一个标签页）。选中后切笔记，中心自动跟随。
2. **一次性对齐**：同一菜单选 **「Sync K-Plex with most recent note tab」**，或命令面板执行 **`Sync current node with most recent note tab`**（命令 ID `kplex-sync-plex-from-tab`）/ **`Focus active note`**（`kplex-focus-active-note`）——把当前打开的笔记设为中心，不改同步模式。
3. **反向**：菜单 **「Sync most recent note tab with K-Plex」** 或命令 `sync-tab-from-plex`，把 K-Plex 当前中心发到最近的笔记标签页打开。

**该开关只在工具栏上**（README 明确：Note-tab synchronization 由实时工具栏控制，不放进 Settings），设置页里找不到是正常的。

**跟随模式的生效条件**（源码 L301-302、L2037-2038）：K-Plex 视图必须可见；目标笔记已被 K-Plex 索引（刚新建/改名的笔记索引未跟上时会暂时不跟随，可用工具栏刷新或 Rebuild index）；文件需打开在「最近的文档标签页」中（正常切标签页都算，点 K-Plex 视图内部不算）；启动初始化期间与「刚从 K-Plex 打开文件后」有短暂抑制，避免来回抖动。

## 常见问题：移动文档到其它目录后，K-Plex 中对应文档无法展开

**先说结论：不是某个开关没开。** K-Plex 没有类似 Obsidian「总是更新链接」的对应设置——它不读 Obsidian 的 `alwaysUpdateLinks`/`newLinkFormat`（源码 grep 零引用），也不依赖 Obsidian 改双链文本；移动文件后 K-Plex 靠监听 Obsidian 的 `vault.on("rename")` 事件自动做路径重映射，无需链接更新。Obsidian「总是更新链接」只管正文 `[[双链]]` 文本改写，跟 K-Plex 图索引是否跟上文件移动是两回事。

源码链路（已核对上游 main，0.1.0+13 提交克隆）：

- `src/main.ts` L747-782 `vault.on("rename")`：TFile → 调 `index.renameFile(oldPath, renamed)`，同时 `remapNavigationPaths`（L639，重映射 `lastActivePath`/`sidecarLastFilePath`/`navigationHistory`/`pinnedNodes` 等持久化路径）；TFolder → `index.renameFolder` 批量处理整棵子树，失败才回退 `scheduleRebuild("vault:rename-folder-failed")`；
- `src/index/GraphIndex.ts` L5659 `renameFile` / L5735 `renameTreeEndpoint`：O(degree) 的路径重映射（重映射该页的 `path`/`file`/`neighbours`、证据桶、搜索条目、字段缓存、指纹、目录入口、快照持久化），不触发全库重建、不重读 Markdown；注释明确「path changes should not invalidate note-owned ontology/body evidence」；
- 中心页身份跟踪 `src/ui/App.tsx` L287-307：按 **TFile 对象身份**（而非字符串路径）跟踪中心，rename 后 Obsidian 保留同一 TFile 对象身份，索引发布后中心自动 adopt 新路径；L361-365：中心缺失时经 `resolveNavigationFallbackPath` 回退（历史条目 → vault 根 `folder:/`）。

**那「无法展开」是什么导致的？** K-Plex 的「展开中心节」（`graph.expandSections`，把 Markdown 标题展开成临时子节点）的判定函数是 `src/index/SectionExpansion.ts` L53 `canExpandCentralSections(page, centerPath)`：

```
Boolean(page && page.path === centerPath && !page.transient && page.file?.extension === "md")
```

即中心页必须满足：存在、路径与当前 activePath 严格一致、非临时节点（如 section/placeholder）、且绑定的 TFile 是真实 `.md`。右键菜单里「展开节」入口的条件在 `src/ui/PlexGraph.tsx` L3410：`isCenter && isMarkdown && persistent && !page.transient && canExpand && !centralEditorAvailable`。任何一项不满足，右键「展开」入口就消失——这就是「无法展开」的直接原因。

移动文件后最常见的触发顺序：

1. **索引没跟上**（最可能）：`on-demand` 索引模式下（本 vault 即 `indexingMode: on-demand`），rename 触发的重映射会排入后台，若此时中心页在快照里是「旧路径已删、新路径未发布」的中间态，`index.get(activePath)` 拿不到匹配页 → `exactPage` 为空 → 回退到 fallback（历史或 `folder:/`）→ 中心页不是那个文档 → `canExpand` 为 false。
2. **中心回退到了旧路径**：`remapNavigationPaths` 在 rename 事件成功时同步更新了 `lastActivePath`，但如果该文件是**在 Obsidian 关闭期间**被移动（比如手动拖文件、OneDrive 同步、或跨应用移动），K-Plex 启动恢复快照时检测到 `persistedPhysicalPaths` 与当前物理文件清单不一致，诊断码 `possible-file-rename`（`GraphIndex.ts` L3824），快照降级为「增量恢复」而非 fresh，此时该文档节点可能尚未重建。
3. **该文档在移动后不是中心**：你移动文档后如果当前 K-Plex 中心是别的节点，「展开」本来就只能作用在中心节点上；文档只是普通节点，右键菜单里没有「展开」项，这是正常行为而非 bug。

**排查/解决路径（按性价比排序）：**

1. 先执行命令 **`Rebuild K-Plex index`**（命令 ID `kplex-rebuild-index`，对应源码 `operation("index.rebuild", ...) main.ts` L1472）强制全量重建，或工具栏刷新；然后重新单击该文档节点设为中心，看「展开」入口是否恢复。
2. 若仍不行，确认该文档是否已被 K-Plex 识别为「被索引」：搜索框（`kplex-search`，全库文件搜索）能否搜到它；搜不到说明索引确实没跟上，等后台 indexUpdateInterval（默认 60s）或手动 Rebuild。
3. 确认该文档当前是中心：在 K-Plex 里双击该节点，或用命令 `kplex-focus-active-note` / `kplex-sync-plex-from-tab`（见上一个常见问题章节的三个命令）。只有「当前中心」才可能出现「展开」入口。
4. 若文档是从 OneDrive / 手动拖拽移动到其它目录的，且 Obsidian 重启过，检查 K-Plex 工具栏「索引状态」（点 i 图标看详情）是否有 `possible-file-rename` / `missing-file-binding` 诊断码，有则 Rebuild。

**相关设置项：** `indexUpdateInterval`（默认 60000ms，设置里改小可让后台刷新更快跟上 rename 类事件，但对手动拖文件场景无效）；`indexingMode`（on-demand 时全库索引是渐进填充，刚移动的文档可能尚未被扫描）；`documentSyncMode`（off/recent/pinned，决定 K-Plex 中心是否跟随笔记标签页，与「展开」无直接关系但影响你是否需要手动点节点设中心）。

## 资料来源

- 0.1.1–0.1.3 更新核验（2026-10-15）：`git ls-remote --tags` + 部分克隆（`git clone --filter=blob:none`）后 `git log/diff 0.1.0..0.1.3`（75 提交）；README 逐段 diff；`src/settings.ts` 新增键（`internalHotkeys`/`actionPreferences`/`datePropertyRelations`/`typographyProfiles`/`showCrossLinks`/`excalidrawFitOnNodeOpen`/`centralNodeMarkdownZoomModes`/`allowRemoteNodeImages`/`removeOntologyLinksOnDelete`）；`src/core/plex/{actionPreferences,internalHotkeys,keyboardNavigation,wanderRoute}.ts`、`src/application/{ActionManager,WanderController,supportReport*}.ts`、`src/ui/{ActionSettingsController,ShortcutRecorder,KeyboardHelpModal,WanderControls.tsx,PlexBackgroundModal,HiddenFieldSetupModal,DeleteNodeModal}.ts(x)`、`src/lang/catalog.ts`（`EnglishFallbackKey`）；本机 `manifest.json`（0.1.3）、`main.js`（2,464,294 字节，含 `wander`/`zh-tw`）、`data.json`（120 键，含上述新键实际取值）
- 上游 README、`docs/LOCALIZATION.md`、`docs/ARCHITECTURE.md`、`src/main.ts`、`src/lang/*`（`en.ts`/`zh-TW.ts`/`index.ts`/`catalog.ts`）、`src/ui/CreateFolderNoteModal.ts`、`src/ui/NewRelatedNoteModal.tsx`、`src/ui/PlexGraph.tsx`
- 移动文档后无法展开排查（0.1.0+13 提交克隆，2026-10-09）：`src/main.ts` L747-782（`vault.on("rename")`）、L639（`remapNavigationPaths`）、`src/index/GraphIndex.ts` L5659/L5735（`renameFile`/`renameTreeEndpoint`）、L5858（`renameFolder`）、L3824（`possible-file-rename` 诊断码）、`src/index/SectionExpansion.ts` L53（`canExpandCentralSections`）、`src/ui/PlexGraph.tsx` L3410（右键「展开」入口条件）、`src/ui/App.tsx` L287-307/L361-365（中心身份跟踪与缺失回退）、`src/settings.ts` L286（`indexUpdateInterval` 默认值）、`src/main.ts` L1472（`index.rebuild` 命令）
- 边上无关系文字排查（0.1.0+13 提交克隆，2026-10-10）：`src/settings.ts` L41（`baseLinkStyle.showLabel` 默认 `false`）、L1890（`showNeighborCount` gate 计数开关）、L2044（「Show relationship labels」设置项位置）；`src/ui/PlexGraph.tsx` L127-134（`GENERIC_RELATION_LABELS` 屏蔽清单）、L372-376（`relationLabel`）、L635（边标签渲染入口）、`src/ui/ThoughtNode.tsx` L238（gate 计数渲染）
- 关系来源核验（0.1.0+1 提交克隆，2026-10-08）：`src/core/graph/evidence.ts`（9 种 sourceKind、frontmatter 优先级）、`src/core/graph/compiler.ts`（各来源如何落成证据）、`src/core/graph/resolver.ts`（双链推断判定）、`src/adapters/obsidian/relationshipMetadataWrite.ts`（UI 建关系写 frontmatter）、`src/editor/OntologySuggester.ts`、README L123
- 本地实际文件：`.obsidian/plugins/k-plex/manifest.json`、`data.json`、`.obsidian/app.json`（`newFileLocation`/`newFileFolderPath`）
- Obsidian 官方：`getLanguage()` API 文档、obsidianmd/obsidian-translations 语言表

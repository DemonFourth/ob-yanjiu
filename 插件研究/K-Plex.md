# K-Plex

- **插件名称**: K-Plex（Knowledge Plex）
- **插件 ID**: `k-plex`
- **作者**: Zsolt Viczian（Obsidian Excalidraw Plugin 作者）
- **仓库**: https://github.com/zsviczian/kplex
- **版本**: 0.0.5（两个 vault 的本地已安装版本）；**上游最新 0.1.0（2026-10-07 发布，已含多语言包）**
- **最低 Obsidian**: 1.13.0；`isDesktopOnly: false`（桌面/平板/手机均可用）
- **许可证**: AGPL-3.0
- **Stars**: 72（2026-10-08）
- **社区插件市场**: 已收录，条目标注 “This plugin has not been manually reviewed by Obsidian staff.”
- **本地安装路径**: `D:\OneDrive\Obsidian\法\.obsidian\plugins\k-plex`（manifest.json / main.js / styles.css / data.json）
- **研究日期**: 2026-10-06（基于上游 main 分支克隆 + 本地实际配置文件）；**0.1.0 更新核验：2026-10-08**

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
2. **搜索 / 历史 / 固定**：工具栏搜索框全库模糊搜索（含孤儿附件、Canvas、URL，匹配显示名/文件名/别名/路径）；`F4` 聚焦库内搜索；Ctrl/Cmd+F 打开 Plex 内搜索（Enter/Shift+Enter 跳转）；**Past nodes** 历史支持前进后退，可把关系闸门拖到历史条目上直接建连；Pins 单独于历史，做稳定快捷方式。
3. **关系创建与编辑**：可直接从闸门、命令面板、节点/连接右键菜单创建 Parent/Child/Friend/Challenger；对话框支持模糊搜索已有笔记、模糊搜索本体字段、**新建 Markdown 笔记**、（装了 Excalidraw 时）**新建 Excalidraw 笔记**、记住每种关系的本体字段与创建类型、文件名校验与重名检测、`Open for editing` 开关、`Placeholder` 只建关系不建文件；也可把已有节点拖到另一关系区重新归类。
4. **占位符（Placeholder / 未解析节点）**：只存名称的未解析链接，物化时才分配真实路径（详见「新建文件位置」）。
5. **连接详情与解绑**：右键连接 → `Connection details…` 解释这条关系为什么成立（YAML 属性、正文字段、普通链接、文件夹/标签结构、URL、日期等来源，可跳转到每处来源）；`Unlink connection` 删除单一可编辑属性来源；`Go to source` 跳到原始笔记对应位置。
6. **Quick Filter 与 Graph Lenses**：快速过滤（关键词/标签/笔记类型）；Graph Lenses 是可复用的过滤 + 样式规则，可匹配笔记、关系、关系证据三类对象，支持 显示/隐藏/样式化，视觉化构建器（类 Obsidian Bases 的 字段-运算符-值），多镜头可叠加，`Keep layout`（保留原位）或 `Reflow`（重排）两种呈现。
7. **Markdown 按标题层级展开**：中心笔记可展开成标题折叠树，节内关系挂在对应节上，折叠时后代关系投影到最近可见节；双击节跳到源笔记该标题。
8. **展开关系视图**：在可见一级节点下再显示一层 children（更小更淡，多则局部滚动）。
9. **Companion Sidecar**：图旁开一个普通 Obsidian 笔记面板（可上/下/左/右、跟随中心、可折叠、可分离成独立面板），关闭 K-Plex 不会关掉正在读的文档；笔记标签页同步可设为 独立/跟随最近使用标签/固定某标签，另有一次性命令和 `Show linked/pinned tab`（高亮描边提示）。
10. **布局与外观**：父/子列数、各关系区高度上限、每区最大节点数、密度、直线/曲线连接、箭头与关系标签、动画速度、各类节点（附件/文件夹/标签/URL/未解析/推断关系）可见性、笔记类型样式；**桌面/平板/手机 × 标签页/弹窗/侧边栏可各存一套密度与列数**（本地 data.json 的 `layoutProfiles` 即此）。
11. **图片节点**：`thumbnail::`（小图 + 标签）与 `node-image::`（图替标签）两种属性/Dataview 内联字段；图片附件节点可显示 文件名 / 缩略图+文件名 / 纯图；属性值节点样式（默认 `Note type` 字段）可配图标/底色/文字/边框/字号，图标搜索 Obsidian 图标注册表。
12. **删除笔记/占位符**：右键 `Delete note…` / `Delete placeholder…`；删除后图上保留**幽灵节点**（中心笔记被删也不会跳走）；自动清理笔记属性里存的关系，但**正文链接/内联关系字段不会自动改写**，会弹 `Remaining references` 窗口让你手动核对；文件走 Obsidian 正常回收站流程。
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
5. **Compatibility** — ExcaliBrain 设置导入

## 汉化情况（重点）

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

### 0.1.0 其他重要变化（Release Notes 摘要，2026-10-07）

- **按需索引成为默认**：启动不再等全库索引完成，先处理当前 Plex 与立即需要的信息，搜索/导航/建关系可在索引完成前使用；`Settings → Indexing config` 可切回 Eager 全量索引、调节后台速度（Responsive/Balanced/Faster）、清除索引缓存。
- **中心可切换为内嵌编辑器**：Markdown 读写、Excalidraw（含图/文切换与缩放适配）、Canvas、图片、网页、视频，周围节点自动让位。
- **搜索拆成两个**：`F4` 全库搜索（Markdown/附件含孤立文件/Canvas/URL）、`Ctrl+F` 图内查找（可临时过滤并重排布局）。
- **拖拽建关系**：关系闸门拖到历史/置顶节点直接建关系；可从 Obsidian 文件管理器拖文件进图（拖到中心=跳转，拖到关系区=建关系）。
- **布局直接可调**：横向/纵向密度、1–3 个父列、子列数、字号、节点最大宽度、标签换行；关系区可拖拽缩放。
- **ExcaliBrain 迁移增强**：导入保留本体、节点/标签/链接/图样式；**命令 ID 统一改为 K-Plex 规范名，此前绑到旧 ExcaliBrain 命令 ID 的快捷键升级后需重查**。
- 新增 `About vault` 视图、节点右键 `Open` 子菜单（新标签页/相邻窗格/弹出窗口）；大量移动端/弹出窗口/主题对比度修复。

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

## 使用该插件新建文件放置在哪里（重点）

**总原则：K-Plex 没有自己的“新建笔记文件夹”设置项**（本地 `data.json` 中无任何 folder 字段，已核对）。落盘位置由**创建入口**决定，共四条路径：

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

## 资料来源

- 上游 README、`docs/LOCALIZATION.md`、`docs/ARCHITECTURE.md`、`src/main.ts`、`src/lang/*`（`en.ts`/`zh-TW.ts`/`index.ts`/`catalog.ts`）、`src/ui/CreateFolderNoteModal.ts`、`src/ui/NewRelatedNoteModal.tsx`、`src/ui/PlexGraph.tsx`
- 本地实际文件：`.obsidian/plugins/k-plex/manifest.json`、`data.json`、`.obsidian/app.json`（`newFileLocation`/`newFileFolderPath`）
- Obsidian 官方：`getLanguage()` API 文档、obsidianmd/obsidian-translations 语言表

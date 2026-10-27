# gogoga Mind Map (jackweigogoga/gogoga-mindmap)

## 基本信息

- **插件 id：** `gogoga-mindmap`（`manifest.json`）
- **显示名：** gogoga Mind Map
- **作者：** jackwei（GitHub `JackWeiGogoga`，赞助 `afdian.com/a/jackweigogoga`）
- **版本：** 本机已装 **0.19.0**（`manifest.json`）；仓库最新 release **0.20.1**（2026-10-26，取自 GitHub releases 页）
- **minAppVersion：** 1.8.7
- **isDesktopOnly：** false（桌面 + 移动）
- **许可证 / Stars / 规模：** MIT，23 stars / 4 forks / 162 commits（2026-10-27 取自仓库首页）
- **发布时间线：** 0.18.0、0.18.1、0.19.0、0.20.0、0.20.1 五个 release **全部标注 2026-10-26** —— 项目极新、迭代极快，无稳定历史
- **安装方式：** README 只给 BRAT（加仓库 URL）或手动放 `main.js`/`manifest.json`/`styles.css`；**未在官方 `community-plugins.json` 取到证据，不能确认已进社区市场**
- **语言：** 内置中英语，`getLanguage()` 以 `zh` 开头即用中文表（`main.js:803`、`main.js:446`），无需语言包
- **定位一句话：** 把**普通 Markdown 笔记**（标题 + 列表）渲染成 XMind 风格脑图，脑图和 Markdown 双向同步，Markdown 是唯一事实源

## 取证来源

本机 `D:\OneDrive\Obsidian\法\.obsidian\plugins\gogoga-mindmap\`（只读）：`main.js` 442KB / 10700 行（**未压缩、保留 `// src/*.ts` 模块注释**，可直接读）、`manifest.json`、`data.json`、`styles.css`。外部信息（stars、release、README）来自 GitHub 仓库页与 releases 页。下文行号均为本机 0.19.0 的 `main.js`。

## 核心机制

### 1. Markdown ↔ 脑图映射（`src/markdown.ts`，`main.js:2450` 起）

- `parseMarkdown()`（`main.js:2656`）把整篇笔记解析成一棵树：
  - **根节点**：文件里**只有一个 H1** 且它是首个标题时，H1 即根（`rootFromHeading`，`main.js:2672`）；否则根用回退标题（文件名），正文从最浅标题层级开始
  - **标题**按 `#` 层级嵌套；**列表项**按缩进嵌套，挂在最近的标题节点下
  - **节点正文备注 note**：标题/列表项下方的普通行、代码块、引用等被收进该节点的 `note`（`main.js:2780`~`2786`），在脑图里作为节点备注弹窗显示，**不会被当成节点**
  - **列表项块 ID** `^abc123` 单独剥离保存（`splitBlockId`，`main.js:2457`），用于 Markdown→脑图的定位
  - **风格自适应**：缩进用 Tab 还是几空格、`-`/`*`/`+` 哪个列表符号、列表前要不要空行，都从现文检测后再写回（`detectIndent`/`mostCommon`，`main.js:2801`~`2812`）
- `serializeMarkdown()`（`main.js:2813`）按同一棵树整篇重写文件；`normalizeKinds()`（`main.js:2883`）保证层级合法：标题节点若父级不是标题、或层级超过 H6，就降级成列表项
- **写盘方式**：脑图视图继承 Obsidian 的可编辑视图协议（`getViewData`/`setViewData`/`clear` + `requestSave`，`main.js:9239`~`9267`），落盘由 Obsidian 完成；旁边 Markdown 编辑器正在改同一文件时走 `syncFromEditor()` 实时跟随（`main.js:9272`），脑图侧有未提交编辑则跳过以免覆盖

### 2. 视图与入口

- 注册两个视图类型：`mindmap`（脑图，`main.js:8997`）和 xmind 只读视图（`main.js:9967`）；`.xmind` 扩展名直接交给后者（`main.js:9968`）
- 打开脑图的四个入口：命令面板「切换视图」、文件右键/标签页 ⋯ 菜单「以思维导图打开」、右侧分屏预览命令（不写 frontmatter，`main.js:10247`）、工具栏铅笔（代码块内嵌）
- **`rememberView`（默认开）**：以脑图打开时会给笔记写入 `mindmap: true`（`main.js:10258`~`10266`）；关闭该设置则纯临时、不改文件

### 3. 全局 `setViewState` 补丁（重要副作用）

`patchSetViewState()`（`main.js:10153`）改写 `WorkspaceLeaf.prototype.setViewState`：**任何以 markdown 视图打开「带 `mindmap: true` 的笔记」的请求，都被重定向到脑图视图**。

- 影响面：其他插件/入口（Hearth 卡片、Notebook Navigator、QuickAdd、Kanban 等）用 `setViewState({type:"markdown"})` 打开这类笔记时，拿到的会是脑图视图
- 逃生口：`markdownOverride` 集合 —— 用户主动「以 Markdown 打开」的那次不会被弹回（`openAsMarkdown`，`main.js:10165` 起）；不给笔记写 frontmatter（关 `rememberView`）则完全不触发
- **同类补丁第二家**：Markmind 的 `registerMonkeyAround()` 也改写 `WorkspaceLeaf.prototype.setViewState`（外加 `detach`），用 `mindmapFileModes` 做同样的重定向。两者同装时补丁互相包裹、卸载时各自还原原函数，**叠加行为本机未实测**（详见 [Markmind](./Markmind.md)）

### 4. 三种承载形态

| 形态 | 触发 | 说明 |
| --- | --- | --- |
| 整篇笔记 | `mindmap: true` frontmatter | 主用法，Markdown 是源 |
| 代码块内嵌 | ` ```gogoga-mindmap ` 块；`claimMindmapBlock`（默认开）时同时接管 ` ```mindmap ` 块（`main.js:10521`~`10522`） | 块内容就是 Markdown，编辑后 `vault.process()` 原地替换块内文本（`main.js:10525`~`10542`），高度按布局自动收进 `codeBlockMaxHeight` |
| 笔记嵌入 | `![[某笔记]]` | 劫持 embedRegistry 的 `md` 处理器：被嵌入文件是脑图笔记时渲染成图，否则走原生（`registerMindMapEmbeds`，`main.js:9749`~`9768`）；`.xmind` 也可 `![[…]]` 嵌入；放进 Canvas 节点里时改为铺满卡片（`main.js:9782`） |

## 节点标记语法（写在行尾的 `%%…%%`）

分隔符用 Obsidian 原生注释语法，阅读视图不显形（`MARKER_RE`，`main.js:2455`；解析 `splitMarker` `main.js:2486`；写回 `formatMarker` `main.js:2528`）：

```markdown
## 中心主题 %%blue box=3 "分组名" summary=2 "小结文字"%%
	- 子节点 %%w=200 left fold%%
	- 浮动主题 %%float x=420 y=160%%
	- 备注节点 %%callout "多行<br>备注"%%
```

可识别的标记（未识别的 token 会让整段标记被忽略，即按普通文本处理）：

- **9 个颜色名** `red orange yellow green teal blue purple pink gray` 或十六进制 `#abc/ff0000`（`main.js:2451`、`2465`）
- `fold` 折叠、`w=<px>` 节点宽度（有上下限钳制）、`left`/`right` 指定左右侧（脑图结构下）、`sw=<px>` 小结宽度
- `box[=跨度] "标题"` 外框/分组边界、`summary[=跨度] "文字"` 总结括号、`callout "文字"` 便签（`<br>` 换行，可整体隐藏）
- `float x= y=` 自由主题及坐标（`x/y` 只在 `float` 存在时才生效，`main.js:2524`）

另有**行首 emoji 标记组**（`src/inline.ts`，`main.js:1914`~`1949`）：优先级 1️⃣–5️⃣（互斥）、进度 ⏳✅❌（互斥）、旗帜 🚩🟧🟨🟩🟪🟪系（可叠加）、符号 ⭐❗❓💡⚠️🔥❤️📌；`- [ ]/[x]` 任务框在节点内可直接点选切换（`toggleTask`，`main.js:1952`）。

## frontmatter 配置键

| 键 | 作用 | 来源 |
| --- | --- | --- |
| `mindmap: true` | 标记该笔记为脑图笔记 | `main.js:9918` |
| `icon: lucide:mindmap-tree` | Obsidian 原生属性图标，文件列表/标签页显示脑图图标 | `main.js:9920`、`10259` |
| `mindmap-structure` | 覆盖该文件的结构（等于全局默认时写 null 即删除键） | `main.js:9284` |
| `mindmap-theme` | 覆盖主题 | `main.js:9286` |
| `mindmap-edge` / `-edge-dash` / `-edge-corner` | 连线形状 / 虚线 / 直角或圆角 | `main.js:2338`、`9304` |

## 结构与主题

- **4 种结构**（`STRUCTURES`，`main.js:1412`）：`logic-right`（逻辑图，默认）、`mindmap`（左右脑图）、`org-down`（组织结构图，向下）、`tree-right`（树形图）
- **7 个内置主题**（`THEMES`，`main.js:2352`）：snow（肘形连线）、rainbow（分支配色+下划线）、business、warm、mono、line、forest（分支配色）；每个主题带自己的间距参数
- **自定义主题**：基于内置主题派生，可改连线形状/虚线/直角、分支配色、间距档位、各级下划线、粗体斜体、节点形状、边框、宽度、对齐（设置面板 `main.js:8168`~`8320`）；存 `customThemes[]`，通过向每个窗口注入自定义 CSS 生效（`injectCustomCss`，`main.js:9957`）

## 节点内富内容

自研轻量内联渲染器（`renderInline`/`TOKEN_RE`，`main.js:1973` 起），支持：`![[图片|尺寸]]`、`![alt](url)`、`$行内公式$` 与 `$$公式$$`（走 Obsidian `renderMath`/MathJax，`main.js:10581`）、`[[链接]]`/`[[链接|别名]]`、`[文字](url)`、粗体/斜体/下划线、行内代码 + Prism 高亮、`~~删除线~~`、`==高亮==`、`#标签`、裸 URL、`<iframe>`（视频）、`<br>` 换行、反斜杠转义。

- **粘贴/拖入图片**会自动存成附件并生成嵌入链接，文件名 `Pasted image <时间戳>.<ext>`（`saveImageFile`，`main.js:7556`）
- 因为是自己解析内联语法（不是调 Obsidian 完整 MarkdownRenderer），**表格、脚注、任务列表以外的块级语法在节点标题里不生效**，复杂内容建议放节点备注
- `registerHoverLinkSource(..., defaultMod: true)`（`main.js:9965`）：节点里的链接支持按住修饰键悬停预览

## 背诵模式（Recite）

命令/工具栏「切换背诵模式」：遮住 `==高亮==` 与选择题答案，单击逐个揭晓（`main.js:189`、`4988`~`5034`）。把脑图当记忆卡片用，配合任务框与优先级标记可做复习清单。

## XMind 导入

- 自研 ZIP 读取（不依赖第三方库）：手写 EOCD/中央目录解析 + `DecompressionStream("deflate-raw")` 解压（`readZip`/`inflateRaw`，`main.js:9371`~`9412`）
- 同时支持新版 `content.json` 与旧版 `content.xml`（`fromJsonTopic` `main.js:9419`、`fromXmlTopic` `main.js:9529`），多工作表按「工作表 {n}」命名
- 转换映射：边界 → `box`、概要 → `summary`、浮动主题 → `float x/y`、填充色 → 节点颜色；**评论、连线关系（relationships）、以及非根层的自由主题会被丢弃**，转换前用 Notice 明确告知丢了什么（`xmind.lost.*`，`main.js:131`~`136`、`9427`~`9453`）
- 打开 `.xmind` 是**只读**视图，命令「转换为 Markdown 笔记」才落盘

## 导出

命令：`export-png`（2 倍分辨率）、`export-svg`、`copy-png`（写系统剪贴板）。实现是把节点内联样式白名单（`INLINE_PROPS`，`main.js:8572`）序列化后离屏光栅化（`src/export.ts`，`main.js:8571` 起）。仅在当前活动视图是脑图时可用（`exportCommand` 的 `checkCallback`，`main.js:10298`）。

## 命令清单（`registerCommands`，`main.js:10277`~`10361`）

- 视图类：`toggle-view` 切换视图、`new-mindmap` 新建脑图（左侧ribbon 同功能）、`open-preview` 右侧分屏脑图、`reveal-in-markdown` 跳回 Markdown 并定位到选中节点行
- 节点类：`add-child`/`add-sibling`/`insert-before`/`insert-parent`/`edit-node`/`edit-callout`/`delete-node`/`delete-node-only`/`move-up`/`move-down`/`indent`/`outdent`/`expand-branch`/`expand-all`/`collapse-all`
- 画布类：`focus-branch`/`exit-focus`、`search`、`toggle-fold`、`show-level-1..5`、`fit-branch`、`toggle-outline`、`toggle-box`、`toggle-summary`、`toggle-recite`、`toggle-callouts`
- 关联与导出：`link-note`（⌘K 把选中节点变成笔记链接）、`copy-node-link`、`export-png`/`export-svg`/`copy-png`、`add-list-icons`（批量给所有脑图笔记补 `icon:` 属性，`main.js:10116`）

**快捷键全部是画布内部监听，插件没有注册任何 Obsidian hotkey**（源码无 `defaultModifier`/`hotkeys`）：Tab 建子节点、Enter 建同级、Delete 删除、⌘F 搜索、⌘K 链接笔记、Alt+方向键重排/升降级、`/` 折叠展开、数字 1–9 显示选中节点下 N 层。因此「设置→快捷键」里改不了这些键位，也不会与编辑器冲突（只在画布有焦点时生效）。

## 核心配置项（`DEFAULT_SETTINGS`，`main.js:8361`；括号为本机 `data.json` 实测值）

| 设置键 | 默认 | 可选值 / 含义 |
| --- | --- | --- |
| `rememberView` | true | 以脑图打开时是否把 `mindmap: true` 写进 frontmatter |
| `defaultStructure` | `logic-right`（同） | 4 种结构 |
| `defaultTheme` | `snow`（同） | 7 内置 + 自定义 |
| `maxHeadingLevel` | 3（同） | 2–6：在脑图里新建子节点时，超过该层就改用列表项而不是标题 |
| `indent` | `tab`（同） | `tab` / `2` / `4`：写回 Markdown 的缩进 |
| `codeBlockMaxHeight` | 600（同） | 内嵌代码块最大高度 px |
| `claimMindmapBlock` | true（同） | 是否接管 ` ```mindmap ` 代码块 |
| `wheelAction` | `pan`（同） | 滚轮 = 平移 / 缩放 |
| `leftDrag` | `pan`（同） | 左键拖 = 平移（Shift 框选）/ 框选（XMind 风格，右键或中键平移） |
| `editCaret` | `select`（同） | 进入编辑时光标「选中全部」还是「置末」 |
| `dragToFloat` | false（同） | 拖到空白处是否变成自由主题 |
| `rememberViewport` | true（同） | 按文件记住缩放/平移（存 `viewports{}`） |
| `toolbarPosition` | `bottom`（同） | bottom/top/left/right |
| `outlineOpen` | false | 大纲侧栏是否展开（运行态记忆） |
| `listIcon` | `lucide:mindmap-tree`（同） | 新建脑图笔记写入的 `icon:` 值，留空则不写 |
| `customThemes` | `[]` | 自定义主题数组 |
| `notePopoverSize` / `hiddenCallouts` | 未在默认值中 | 备注弹窗尺寸 / 按文件隐藏便签（`main.js:9944`、`10003`） |

## 与其他插件的联动

- **Notebook Navigator**（已研究，见 [Notebook Navigator](./Notebook%20Navigator.md)）：专设 `src/nn-menus.ts`（`main.js:1012`）读取 `plugins['notebook-navigator'].api.menus`，把「新建脑图」塞进 NN 自己的创建菜单并做分组归位。**装了 NN 时右键入口更顺，没装则这段自动失效**（返回 null）。
- **核心属性图标**：写的是 Obsidian 原生 `icon` 属性（`PropertyIconDecorator`，`main.js:9986`），与 Notebook Navigator / 原生文件列表图标体系兼容。
- **Canvas**：`![[脑图笔记]]` 嵌入 Canvas 节点时按卡片尺寸铺满（`main.js:9782`），可把脑图当作 Canvas 的一种卡片。
- **Markmind（本机已装 `obsidian-markmind` 3.7.4）**：它同样注册 ` ```mindmap ` 处理器，**但整段被 `settings.openCodeBlock` 门控**（`this.settings.openCodeBlock&&(registerMarkdownCodeBlockProcessor("mindmap",…),…)`），而本 vault 的 `data.json` 里**没有 `openCodeBlock` 键 → 当前未注册，本机实际不冲突**（取证见 [Markmind](./Markmind.md)）。若日后在 Markmind 设置里勾上「Support code block」，两者会争抢同一个语言名，此时生效者取决于插件加载顺序（**未实测**）；关本插件的 `claimMindmapBlock` 并改用 ` ```gogoga-mindmap ` 即可彻底避开。
- **Simple mind map（本机已装 `simple-mind-map` 0.2.10）**：只注册 ` ```smm `，与本插件无交集（见 [Simple mind map](./Simple%20mind%20map.md)）。
- **全局 `setViewState` 补丁**（见上）是本插件对其他插件影响面最大的一处，凡是「以 markdown 视图打开脑图笔记」的入口都可能被重定向。

## 注意事项

- 项目 2026-10-26 一天内连发 5 个版本、23 stars、无 CHANGELOG 文本可读：**属早期高频迭代**，行为契约随时可能变；本机 0.19.0 落后最新 0.20.1
- 在脑图里做任何改动会**整篇重写 Markdown**（`serializeMarkdown`）：列表缩进、列表符号、标题/列表层级互换都可能被规范化，与 Linter、`yaml-timestamp`、手工排版并存时需注意 diff 噪声
- 超过 H6 的层级会被降级成列表项（`normalizeKinds`，`main.js:2883`），深结构笔记转脑图后层级语义可能与设计不一致
- `%%…%%` 标记是**该插件私有约定**：其他 Markdown 工具只把它当注释丢掉；`box`/`summary`/`callout` 等属性无法被 Dataview/Bases 读取
- 视图类型 id 用的是通用词 `"mindmap"`（`main.js:8997`）。本机另两款不撞：Markmind 是 `mindmapview`、Simple mind map 是 `smm-file-preview-view`（均已核）；但 `mindmap` 这个 id 过于普通，未来若装别的脑图插件需先查其 `registerView` 类型名（工作区里 editing-toolbar / mermaid-tools / excalidraw-extras 的 `"mindmap"` 命中是命令名与图标名，非视图类型）
- README 承诺「无运行时依赖」，源码确为纯自研布局/ZIP/SVG（`main.js` 仅 `require("obsidian")` 系列），体积主要来自画布与解析逻辑

## 与已研究思维导图方案的定位差异

| 方案 | 数据载体 | 双向同步 | XMind 生态 | 中文 |
| --- | --- | --- | --- | --- |
| **gogoga Mind Map** | **普通 `.md`**（标题+列表） | 是，Markdown 为唯一源 | 可导入 `.xmind` 并转 Markdown | 内置 |
| [Simple mind map](./Simple%20mind%20map.md) | `.smm.md`（内含 base64 压缩 JSON + 明文 textdata） | 否（仅单向导出 md） | 导入 xmind/mm/opml/xlsx，导出 14 种格式 | 内置 |
| [Markmind](./Markmind.md) | `.md` + `mindmap-plugin: basic`（可读）/ `rich`（JSON） | 否（`Toggle` 命令只切视图、不改文件） | 导入未见，导出 xmind zen/pdf/html | 内置 |
| [Canvas MindMap](./Canvas%20MindMap.md) | `.canvas` | 否（画布即源） | 无 | 界面跟随 |
| [Advanced Canvas](./Advanced%20Canvas.md) / [Canvas Enhance](./Canvas%20Enhance.md) | `.canvas` | 否 | 无 | 需语言包 |
| [Enhanced Canvas](./Enhanced%20Canvas.md) | `.canvas` + frontmatter 属性 | 半（节点↔笔记双向链接） | 无 | 未内置 |
| [Excalidraw](./Excalidraw.md) 脚本 / [ExcaliBrain](./ExcaliBrain.md) | `.md`(Excalidraw) / 自动生成图 | ExcaliBrain 只读展示 | 无 | ExcaliBrain 内置简中 |
| [K-Plex](./K-Plex.md) / ExcaliBrain | 关系（frontmatter `::` / 链接） | 只读导航视图 | 无 | 繁中（K-Plex）/ 简中（ExcaliBrain） |

**选择要点：** 需要「大纲文本 ↔ 图形」可逆、且内容想留在普通 Markdown 里供搜索/Dataview/Bases 消费时，gogoga 是本机唯一直接命中的方案；需要自由连线、图形表达和空间导航时仍走 Canvas/Excalidraw/K-Plex 路线。它与 [Dataview](./Dataview.md) 的 `key:: value` 内联字段体系不在一层——gogoga 的节点属性走 `%%…%%` 私有标记，不被 Dataview 索引。

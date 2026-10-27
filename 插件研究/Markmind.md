# Markmind (MarkMindCkm/obsidian-markmind)

## 基本信息

- **插件 id / 显示名：** `obsidian-markmind` / "Markmind"（描述："This is a mindmap , outline software."）
- **作者：** Mark（GitHub `MarkMindCkm`）
- **本机版本：** **3.7.4 = 仓库最新**（2026-10-05 发布；此前 3.7.3 09-22、3.7.2 09-07、3.7.1 09-06、3.7.0 09-06）
- **规模：** 1.1k stars / 46 forks / **178 个 release**（仓库页与 releases.atom，2026-10-27 取证）
- **许可证：** 仓库页**未标注 LICENSE** → 无法确认开源许可（与 gogoga 的 MIT、Simple mind map 的 AGPL-3.0 不同）
- **minAppVersion：** 0.9.12（**代码里无版本校验分支**，属声明值；本机 Obsidian 远高于此）
- **isDesktopOnly：** false，但 20 条命令标了 `mobileOnly:!1`（移动端不可用）
- **商业模型：** 免费试用 + 付费激活。仓库页标注 **Catalyst 计划 $16 永久、30 天免费试用**；本机源码取证到判定逻辑（见「试用与激活」）。已通过 Obsidian 官方自动审核（社区市场有上架）
- **技术栈：** **Vue 2 + vue-i18n + markdown-it + pdf.js + 自研 SVG 布局引擎**（`kt` 布局类族），**不是** markmap 也不是 simple-mind-map 的封装 —— 由作者的独立 MarkMind Web 应用移植而来
- **bundle：** `main.js` 3.44MB / 348 行（压缩长行），`styles.css` 70KB
- **定位一句话：** 脑图 + 大纲 + 表格 + **PDF 阅读标注** 四合一工作台，用 frontmatter 标记普通 `.md` 文件

## 取证来源

本机 `D:\OneDrive\Obsidian\法\.obsidian\plugins\obsidian-markmind\`（只读）；外部信息来自 GitHub 仓库页/releases.atom。关键断言已用固定串计数与字节窗口复核，【】内为原文片段。

## 数据载体与四种形态（最重要的两条）

**没有注册任何自定义文件扩展名**（`registerExtensions` 0 命中，bundle 里不存在 `.markmind`/`.mm` 字符串），全部落在 **普通 `.md` + frontmatter `mindmap-plugin`**：

| 形态 | frontmatter | 文件体 | 可读性 |
| --- | --- | --- | --- |
| basic | `mindmap-plugin: basic` | **真 Markdown**（`# MainTopic` + 标题/列表） | 其他工具可读、可 diff |
| markdown | `mindmap-plugin: markdown` | 同上（markdown 模式，`canvasSize` 被强制抬到 160000） | 可读 |
| rich | `mindmap-plugin: rich` | ` ```json ` 围栏里**整棵脑图 JSON** | 非 Markdown 语义 |
| outline | `mindmap-plugin: basic` + `display-mode: outline` | 与脑图同一份 md，另一套渲染（`List` 组件） | 可读 |
| table | `… + display-mode: table` | 表格视图 | — |

- 判别函数：`isMindmap(e){…t=="rich"||t=="basic"||t=="markdown"}`，常量 `G1="mindmap-plugin"`
- **回写语义（2026-10-27 复核补正）**：保存函数体为 `var t=this.frontmatter, s=this.mindmap.getMarkdown(); if(this.mindmap._mode=="basic"||_mode=="table"||_mode=="markdown"){this.data=t+s} else {…rich 走 JSON…}` —— 即 **basic / table / markdown 三种模式下，脑图里的编辑会真回写成 Markdown 正文**（`this.data` 是 TextFileView 的内容，由 Obsidian 落盘），只有 **rich 模式**写 ` ```json `。上一轮「Markmind 不是双向同步」的说法只适用于那个 `Toggle` 显示模式命令，**不适用于 basic 模式的编辑**，此处更正
  - 回写的层级由 `headLevel`（本机 2）与 `exportMdModel:"default"`（内部 setting 默认值）控制；大纲侧 `this.list.getMarkdown()` 同理
- 解析管线：`getMdText(this.data)` → `mdToData(r)`；rich 分支 `JSON.parse(E)`
- 新建走 `fileManager.createNewMarkdownFile` + `vault.modify`（bundle 里 `vault.create` 0 次），保存用 `vault.adapter.write`
- **`display-mode` 说明「大纲」不是独立存储**：同一 md 换渲染器，`forceMindMapMode` 可强回脑图
- 派生文件：`<name>-basic.md`（rich→basic 导出）、`<name>-exportHighlight.md`、`<pdf>-annotate.md`、`<pdf>-translation`(JSON)、插件目录下 `file.html`（打印用）、`<x>.xmind`

## 注册点

- 视图类型：`mindmapview`（`const et="mindmapview"`，类 `Be extends TextFileView`）
- 代码块：**两个** —— ` ```mindmap ` 与 ` ```markmind `，**整体受 `settings.openCodeBlock` 门控**：`this.settings.openCodeBlock&&(registerMarkdownCodeBlockProcessor("mindmap",…),…("markmind",…))`
  - **本机 `data.json` 无 `openCodeBlock` 键 → 当前未注册**，与 [gogoga Mind Map](./gogoga%20Mind%20Map.md) 抢 `mindmap` 块的冲突在本机**并未实际发生**（修正 gogoga 文档里的表述）
  - `markmind` 块内容是 JSON `{path:"#^blockid"}`，用 `parseLinktext` 跨文件引用脑图块
- `registerMarkdownPostProcessor`：仅处理 frontmatter 含 `mindmap-plugin` 且落在 `.internal-embed` 里的转写（即 `![[脑图笔记]]` 嵌入渲染）
- `addStatusBarItem()`：显示 `Saving image/Saved`
- `registerObsidianProtocolHandler(settings.protocol)`（默认 `jump-to-pdf`），受 `openProtocol>0` 二次门控
- **未注册**：`addRibbonIcon`（0）、`registerHoverLinkSource`（0）、`registerEditorExtension`（0）、`registerSearchProvider`/`prepareSearchIndex`/`getBacklinksForFile`（0）
- **monkey-patch**：`registerMonkeyAround()` 用 `monkeyAround` 改写 `WorkspaceLeaf.prototype` 的 **`detach` 与 `setViewState`** —— 后者逻辑与 gogoga 同类：`s.type==="markdown" && s.state.file && mindmapFileModes[this.id||file]!=="markdown"` 时把打开请求改指向脑图视图。**两个插件同时给同一个原型方法打补丁，装配顺序决定谁在外层**（未在本机实测叠加行为）

## PDF 能力（本插件的特色，但本机未启用）

- 总开关 `settings.supportPDF` —— **本机 `data.json` 缺该键 → 功能关闭**，`showAnnotate` 退化为 `openLinkText(t,"","split")`
- **强依赖外部插件 PDF++**：`window.pdfPlus.lib.loadPDFDocument/getPage/pdfPageToImageDataUrl`，用 `#page=N&rect=x,y,w,h` 从 PDF 截区域图插入脑图节点
- 标注类型：`highlight` / `underline` / `strokout`(删除线) / `note` / `text` / `shape`（`Rect:矩形`、`Circle:圆`、`Pointer:点`）/ `area`
- 标注落盘：`<pdf去掉后缀>-annotate.md`，frontmatter 为 `id: <随机>` + `annotate-target: <pdf路径>`，正文按 `highlightFormat` 模板生成 Markdown；非 md 载体时 fallback 写 JSON
- 导出高亮模板（本机值）：`\nPage:{{page}}\n<span style="color:rgb({{color}})">■</span>:{{highlightText}}\nComment:{{comment}}\n[📌]({{link}})\n^{{id}}` —— `{{}}` 逐个替换并追加 **`^{{id}}` 块引用**
- `registerPdfEvent`：门控「点击 `.pdf` 文件即打开标注视图」的拦截
- `protocol`（`jump-to-pdf`）处理 `?pdf=&annotate=` 与 `?md=&node=` 参数，实现 PDF↔脑图双向跳转
- **PDF 的实际渲染容器不在本 bundle 内**：`this.iframe` 只被赋 null、无 src 赋值，`webview` 0 命中；`pdfjsPath` 也未配置 → 依赖 Obsidian 原生 PDF leaf 或外部 pdfjs 插件；桌面富模式另用 **Electron 子窗口** `new remote.BrowserWindow({webPreferences:{nodeIntegration:!0,webSecurity:!1,contextIsolation:!1}})` + `printToPDF`
- 命令可切换新旧 pdfjs：`Use new version of pdfjs` / `Use old version of pdfjs`

## 试用与激活（务必知道）

- `_judgeTime()`：首次把 `uid = il(new Date().getTime()+"")` 写进设置；`uid` 是**自写 base-54 编码的时间戳**（`crypto.randomUUID` 0 命中），与 `216e7ms` 比较判定试用是否过期，过期弹 `免费版或者激活码已过期`（`The probation period has ended`）
- `setup`：设置面板首次打开时写入的时间戳
- 激活码 `activeCode`：**纯本地校验**，用 bundle 内硬编码的 3 组 AES-192-CTR key 回退解密，payload `{plan, endDate}` → **无联网鉴权**
- 部分能力被试用期拦截，例如导出 XMind 命令里：`if(...d.period) return void new Notice(试用期已过)`，否则 `this.exportXmind()`
- 本 vault `data.json` **无 `activeCode`**，`uid` 为 `00p01101200t00s00q00r00q00t00o00q01300s`，`setup:1785423227012`

## 节点能力

支持：富文本（markdown-it）、`icons[]`（`{type,name}`）、`imageData`、`note`（独立便签编辑器）、`tag`、`link`（`getFirstLinkpathDest`/`.internal-embed`/`.internal-link`/mp4 视频附件）、`summary`、`callout`(460 次)、`induce`(329，概要)、`wireFrame`(219，外框)、`relateLink`（关联线）、`freeNode` 自由节点（长按创建）、`fold/isExpand`、`progress`(13)、`state`(46)、`priority`(4)、`stroke/color/fill`、手工 `size` 缩放、手绘 `useHandMode`、`table` 布局。

- **公式：`katex`/`latex` 均 0 命中**（`formula` 仅 2 次）→ 与 Simple mind map（mathml/KaTeX）和 gogoga（Obsidian `renderMath`）相比，**Markmind 没有公式支持**
- 浮动工具栏在源码里叫 `board`（`_nodeBoard`/`_linkboard`/`_setupAssistBoard`），**不是画布**；`showNodeBoard` 控制它。全 bundle 无 `@app/canvas`、无 Excalidraw 交互（`whiteboard` 仅 1 次字符串）

## 布局（注册表 `kt`，偏移 1153310）

`mindmap`、`mindmap1`、`mindmap2`、`mindmap6`、`mindmap7`、`fish`、`tree`、`multipleTree`、`vertical`、`htime`、`stime`、`vtime`、`table`（14 种）。**basic 模式 UI 只暴露 `mindmap6/mindmap2/fish/tree` 四种**；命令面板另有 `Change layout to mindmap|right|left|tree|fishRight|fishLeft`；`layoutDirect` 下拉为 `Centered|Right|Left`。

## 设置项语义（逐条对账本机 `data.json`）

| 键 | 本机值 | 语义 |
| --- | --- | --- |
| `mindmapmode` | `basic` | 新建时用哪套模板；UI 下拉只有 `Basic`/`Rich`（`markdown` 为第三种内部值） |
| `headLevel` | 2 | 脑图→Markdown 的最大标题层级 |
| `canvasSize` | 12000 | 画布边长 px；markdown 模式强制 ≥160000 |
| `fontSize` / `background` | 16 / transparent | 节点字号 / 背景 |
| `layout` / `layoutDirect` | mindmap / mindmap | 内部布局名（默认 `mindmap1`）与根方向 |
| `protocol` / `registerPdfEvent` | `jump-to-pdf` / true | obsidian:// 协议名 / 是否拦截 PDF 点击 |
| `showNodeBoard` | true | 节点浮动工具栏开关（`w.value=P.settings.showNodeBoard`） |
| `useCustomShortcut` | false | **为真时放行 Obsidian 原生 Enter/Tab；为假时插件拦截按键**做「展开/新增节点」（`if(r&&r.isEdit&&!this.useCustomShortcut&&(preventDefault,stopPropagation,…))`） |
| `highlightFormat` | 模板串 | 高亮导出到 Markdown 的格式 |
| `uid` / `setup` | 编码串 / 时间戳 | 试用起点 / 首次配置时间 |
| `parseMindMap` | true | **僵尸设置项**：全 bundle 只在 defaults 出现 1 次，无消费点（UI 上「Support code block」实际绑 `openCodeBlock`） |
| `viewerTheme` | 2 | **无功能消费点**（defaults + UI 读写各 1 次） |
| `annotateTop` / `annotateBottom` | 0 / 0 | UI 名「Fine tune height of annotate」，**未见功能读取** |
| （缺失） | — | `supportPDF`、`pdfjsPath`、`openCodeBlock`、`openProtocol`、`activeCode` 在本 vault 均无 → **代码块渲染、协议注册、PDF 标注在当前安装状态下都未启用** |

## 命令（共 57 条，节选）

新建：`Create New MindMap`、`Create New outline`；模式：`Toggle to markdown or mindmap`、`Change basic to outline mode`、`Change basic to table mode`、`Change basic mode to rich mode`、`Change rich mode to basic mode`、`Enter to read mode`、`Enter demonstration mode`/`Close`、`Auto scale demonstration page`；节点：`Add child node`/`Add brother node`/`Add Parent Node`/`Edit node`/`Cancel edit node`/`Delete node`/`Copy Node`/`Paste Node`/`Cover Node`/`Cancel Cover Node`/`Set node resize box`/`reset node size`/`Select all node`/`Copy node link`/`Copy node link only`；视图：`Auto adapt screen`、`Toggle show node image`/`Close`、`Collapse to root`、`Expand to node level 1..5|all`、`Toggle search box`、`Reset to default theme`、6 条 `Change layout to …`；导出：`Export to html`、`Export mindmap to pdf`、`Export mindmap to pdf (old version)`、`Export mindmap to xmind zen`；AI：`Generate mind maps by chatGTP`、`Generate mind maps by Q&A of chatGTP`；其他：`Get vault path`、`Use new/old version of pdfjs`、`Undo`/`Redo`/`File recovery`。命令名全走 `z()` i18n（内联中英词典）。

## 联网行为

真实外呼仅 3 类（`fetch(` 5 次、`XMLHttpRequest` 1 次，无 WebSocket/EventSource）：

| 目标 | 用途 |
| --- | --- |
| `https://api.openai.com/v1/chat/completions` | ChatGPT 生成脑图（Bearer key） |
| `http://api.fanyi.baidu.com/api/trans/vip/translate` | 百度翻译（需 `translateAppId`/key），配套 `<pdf>-translation` |
| **`https://kermitt2-grobid.hf.space/api/processFulltextDocument`** | **PDF 结构解析走第三方 Grobid 云**（提示 "Parsing PDF structure"） |

其余 `https://` 串是文案/命名空间：`www.w3.org`(287，SVG)、`www.markmind.net`(2，购买激活码文案)、`github.com`(2)、`bit.ly`(vue-i18n 报错文本)。**激活鉴权本身不联网**（本地 AES 解密）。

> 结论：想让 Markmind 完全离线，须避开「AI 生成脑图」「翻译」「PDF 结构解析」三个入口；后两者会把文档内容发到第三方服务器。

## 注意事项

- **付费/试用机制会影响长期可用性**：免费版有 250 天判定与功能拦截（如导出 XMind）；本机当前无 `activeCode`
- **rich 模式 = JSON 藏在 md 里**，语义对其他工具不可见；basic/outline 模式才是可读 Markdown。要在 Obsidian 体系里复用内容，**用 basic**
- 与 gogoga 的 `setViewState` 原型补丁同族（本机因 `openCodeBlock`/frontmatter 未打标而未实际冲突，但一旦两者都把笔记标成自己的脑图，补丁叠加行为需实测）
- PDF 标注依赖 **PDF++ 插件**且 `supportPDF` 默认未开；不开时点标注只是普通 `openLinkText`
- **无公式支持**，是三款脑图插件里唯一确认不支持 LaTeX 的
- `parseMindMap`、`viewerTheme`、`annotateTop/Bottom` 属**写了没用的设置项**，调它们不会有可见变化
- 无 ribbon 图标，入口靠命令面板 + 文件菜单 + `obsidian://jump-to-pdf` 协议

## 已知使用问题：「md 直接变导图」与「高度有上限、要手动调」

（2026-10-27 用户实测反馈 + 本机源码复核）

### 1. 「直接把 Markdown 文档转成导图」是视图层行为，不改文件

命令 `Toggle to markdown or mindmap` 的实现只往 `mindmapFileModes` 里记一条**按标签页/文件**的显示模式，然后换 leaf 的视图类型：

```js
s!=null?(this.mindmapFileModes[s.leaf.id||s.file.path]="markdown", this.setMarkdownView(s.leaf))
      :o!=null&&(this.mindmapFileModes[o.leaf.id||o.file.path]=et, this.setMindMapView(o.leaf))
```

- 因此**任何一篇普通 md 都能就地当脑图看**（走 `getMdText → mdToData` 把标题/列表拍成节点树），**不写 frontmatter、不改文件内容**，这与 [gogoga Mind Map](./gogoga%20Mind%20Map.md) 必须写 `mindmap: true` 且改动会整篇重写回文件不同
- 代价：这个状态是**易失的**（记在插件内存的 `mindmapFileModes`，按 `leaf.id||file.path` 键），重启 Obsidian / 关掉标签页后回到默认，需重新切

### 2. 「上限高度」有两处不同来源，解法不同

| 场景 | 根因（源码） | 可否配置 | 出口 |
| --- | --- | --- | --- |
| **整页脑图视图** | `setAppSetting()` 把 `appEl` 写成**正方形固定画布**：`appEl.style.width=height=\`${canvasSize}px\``；markdown 模式下 `canvasSize<16e4` 会被强行抬到 **160000**；节点从画布中心 `(canvasSize/2-60, /2-200)` 铺开 | 可改 `canvasSize`（本机 12000），但它只是画布边长，**不会让图自动铺满视口** | 命令 **「自适应屏幕」**（见下）+ 手动缩放/滚动 |
| **嵌入 / 代码块形态**（`![[脑图笔记]]`、` ```mindmap `） | `toDiv(e)` 在 `e` 为真时**硬编码内联样式** `containerEL.style.maxHeight="500px"`、`maxWidth="100%"`（`appEl` = 内容包围盒 +100px） | **没有任何设置项**（已核 defaults 与设置面板，无对应项）→ 只能 CSS 覆写内联样式 | 见下方 snippet |

- 导出走的 `toDiv()`（不带参）不套这层限制：它按可见节点包围盒算 `width+200 / height+200` 后写 `contentEL` 尺寸（`exportToPng`/`exportToPdf` 用）
- 容器基线样式：`.mm-mindmap-container{width:100%;height:100%;overflow:auto}`（`styles.css:1268`）→ 因 500px 是**内联**样式，覆写必须带 `!important`：

```css
/* Markmind 嵌入/代码块脑图：解除 500px 高度上限（toDiv(!0) 内联写死） */
.mm-mindmap-container { max-height: 1400px !important; }
```

### 3. 「自适应屏幕」只缩小，不放大

`autoadaptScreen()` 收集全部可见节点（含自由节点、概要、关联线）的包围盒，`d = min(容器宽/(w+60), 容器高/(h+60))`，**`if(100*d>100) return`** —— 即算出要放大到 100% 以上时**直接不执行**，只有超出视口才缩小；随后居中滚动并 `scale(mindScale)`。所以「图偏小、想撑满屏幕」这个方向它帮不上，仍需手动缩放。

- 另有**同名的空实现** `autoadaptScreen(){}`（`main.js` 偏移 1630280，位于处理 `_mode="table"` / `mmLayout` 的那个类）与带 `tableDom` 分支的完整实现（偏移 3199545）并存；命令 `Auto adapt screen` 调的是 `getActiveViewOfType(Be).mindmap.autoadaptScreen()`，**表格/大纲模式下是否命中空实现未实测**

## 三款脑图插件横评（本机同装）

| 维度 | gogoga Mind Map | Simple mind map | Markmind |
| --- | --- | --- | --- |
| 事实源 | **可读 Markdown**（标题+列表） | `.smm.md` 内 **base64 压缩 JSON** | `mindmap-plugin: basic` 可读 / `rich` 为 JSON |
| 双向同步 | 是（整篇重写） | 否（单向导出 md） | **是**（basic/table/markdown 模式 `this.data=frontmatter+getMarkdown()` 回写 md；rich 写 JSON）；`Toggle` 命令本身只是切显示模式 |
| 代码块 | `mindmap`（可关）+ `gogoga-mindmap` | `smm` | `mindmap` + `markmind`（本机未开） |
| 布局数 | 4 | **15** | 14（UI 暴露 4） |
| 主题 | 7 + 自定义 | ~30 + 自定义组 | 内置 + `Reset to default theme` |
| 公式 | 支持（MathJax） | 支持（mathml/KaTeX） | **不支持** |
| 导入 XMind | 支持（含 content.xml） | 支持 | 仅**导出** `.xmind`（且受试用拦截） |
| PDF 标注 | 无 | 无 | **有**（依赖 PDF++，`-annotate.md`） |
| 大纲/表格 | 大纲侧栏 | — | outline / table 同文件模式 |
| 许可 | MIT | AGPL-3.0 | **未标注** |
| 收费 | 免费（爱发电） | 免费 + VIP/Pro 功能门控 | **30 天试用 + $16 永久激活** |
| 联网 | 未见外呼 | 版本检查/pkmer 登录/AI/CDN/（打包件自带 GA） | OpenAI/百度翻译/Grobid 云 |
| bundle | 0.44MB（未压缩，可读） | **6.58MB** | 3.44MB |

**选型要点：** 要「文本即源、可 diff、可被搜索/Dataview 看到正文」→ gogoga；要「功能与样式最全的编辑器，接受专有格式」→ Simple mind map；要「读 PDF 并把标注长进脑图」→ Markmind（但需先装 PDF++、开 `supportPDF`、且注意付费与云解析）。三者代码块语言与视图类型 id 互不重叠（`smm` / `markmind` 独立，`mindmap` 一处冲突可控），可同时安装。

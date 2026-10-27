# Simple mind map (wanglin2/obsidian-simplemindmap)

## 基本信息

- **插件 id / 显示名：** `simple-mind-map` / "Simple mind map"
- **作者：** wanglin（`authorUrl` https://sxmind.cn ，国内生态位为 pkmer.cn）
- **上游仓库：** https://github.com/wanglin2/obsidian-simplemindmap
- **许可证：** **AGPL-3.0**（仓库标注；对二次开发并分发有传染性约束）
- **本机版本：** 0.2.10（`manifest.json`）；仓库最新 release **0.2.12（2026-10-25）**，0.2.11 同日、0.2.10 为 2026-09-30 —— **活跃维护**
- **规模：** 255 stars / 23 forks / 78 commits / 25 open issues（2026-10-27 取自仓库页）
- **minAppVersion：** 1.8.3；**isDesktopOnly：** false（桌面+移动）
- **社区市场：** 仓库页标注可在 Obsidian 插件商店安装（本机 `data.json` 有 `isFirstUse:false` 等运行态，但**安装渠道未取证**，不推断是市场还是 BRAT）
- **bundle 体量：** `main.js` **6.58MB / 2 行**（webpack 压缩），`styles.css` 797KB —— 本机脑图类插件里最重的一个
- **定位一句话：** 把开源脑图库 **simple-mind-map**（Vue 全家桶）整体搬进 Obsidian，功能最full 的「脑图编辑器」，数据存自有的 `.smm.md`

## 取证来源

本机 `D:\OneDrive\Obsidian\法\.obsidian\plugins\simple-mind-map\`（只读）`main.js`/`data.json`/`manifest.json`；外部信息来自 GitHub 仓库页与 releases.atom。该 bundle 为压缩单行，取证用固定串计数 + 字节窗口，下文【】内为匹配到的原文片段。

## 数据载体（最重要的一条）

新建文件为 **`<模板名>.smm.md`**，本质仍是 Markdown 文件，但结构分段（`fileNameFormat` 默认 `MindMap {date:YYYY-MM-DD HH.mm.ss}`）：

```
---                      ← YAML：path / tags / 自定义 yaml
> tip.mdModifyTip        ← 一行提示，警告不要手改
# metadata
```metadata             ← 【整棵脑图 JSON，lz-string compressToBase64 压缩】
# svgdata
```svgData               ← 或独立文件时写 ![[xxx.svg]] + > updateAt: 时间
# linkdata
- <被引用文件路径>
# textdata
<每个节点纯文本，空行分隔>  ← 供 Obsidian 全文搜索索引
```

- 证据：文件名拼接 `` `${e+"/"}${ooe(i)}.smm.md` ``、`/\*\.smm.*\.md$/`、`content:cre().compressToBase64(e)`、默认树 `{root:{data:{text}},children},theme:{template,config},layout`
- **含义：真正的源是那段 base64 压缩 JSON（含坐标/样式/主题/布局/自由节点）**；`# textdata` 只是明文副本，用于「能被搜到」。因此 Dataview/Bases/其他 Markdown 工具**读不到节点层级**，只能读到 textdata 的平铺文本
- `saveCanvasViewData` 关闭时保存会把 `view` 字段置 null（不落画布平移缩放）

## 注册点

- 视图类型：`smm-file-preview-view`（`registerView`，`main.js` 偏移 6551611 附近）
- 代码块语言：**只注册 `smm`**（`registerMarkdownCodeBlockProcessor("smm",…)`）—— **不与 gogoga / Markmind 抢 ` ```mindmap `**
- Ribbon：`addRibbonIcon("smm-icon", …)` + `addIcon("smm-icon", <svg>)`
- `registerMarkdownPostProcessor`：渲染 `.smm.md` 的阅读视图与特殊卡片（按 `data-heading==="linkdata"` 等识别）
- `addStatusBarItem()`：指示当前文件是否脑图
- 文件右键：在新窗口打开 / 移入新窗口 / `action.openAsMd` / `action.changeToMdFile`
- 移动端：`registerObsidianProtocolHandler("simplemindmap", …)`（仅 `Platform.isMobile` 时注册，给登录回调用）
- **未注册**：`registerExtensions`、`registerEditorExtension`、`registerHoverLinkSource`、`registerSearchProvider`（均 0 命中）→ 不声明自定义扩展名的打开方式、不提供链接悬停

## 布局（15 种，`LAYOUT` 常量原文）

`logicalStructure`、`logicalStructureLeft`、`mindMap`、`organizationStructure`、`catalogOrganization`、`timeline`、`timeline2`、`fishbone`、`fishbone2`、`rightFishbone`、`rightFishbone2`、`verticalTimeline`、`verticalTimeline2`、`verticalTimeline3`、`table`。默认 `logicalStructure`；`supportRightFishbone`、`setSupport…`、`supportHandDrawnLikeStyle`、`mindMapLayoutPro` 这类开关与 **VIP/Pro 门控**同族。

## 主题

内置模板名约 30 个（`default`、`skyGreen`、`classic`~`classic15`、`classicGreen`、`classicBlue`、`blueSky`、`brainImpairedPink`、`earthYellow`、`freshGreen`、`freshRed`、`romanticPurple`、`pinkGrape`、`mint`、`greenLeaf`、`dark`、`light`、`plain` …）；`themeMode` = `follow|light|dark`，本机浅/暗分别用 `classic13` / `classic`。支持自定义主题组（`extendThemeGroupList`）。**未发现在线主题商店 API**。

## 节点富内容能力

支持（括号内为 bundle 中出现次数，作能力存在性证据）：`richText`(96，Quill 富文本)、`number` 序号(540)、`tag`(298)、`formula`(81)、`generalization` 概括(89)、`outerFrame` 外框(27)、`associativeLine` 关联线(23)、`summary` 概要(10)、`attachment`(18)、`nodeImage`(13)、`note`、`hyperlink`、`icon`、`painter` 格式刷、`freeNodeTrees` 自由节点、`watermark` 水印、`demonstrate` 演示模式、`iteration`、`search`。

- 公式渲染模式 `formulaRenderMode:"mathml"`，并有 `$$smmformula$$` 占位；KaTeX 资源来自 `https://unpkg.com/katex`（偏移 840621）
- **未发现** `decorativeLine`、`extracting`、`encapsulatedStructure`、`mermaid`（0 命中）

## 导入 / 导出

- **导入**：`.md`、`.xmind`、`.xlsx`、FreeMind `.mm`、`.opml`、`.txt`、`.json`（`handleMd`/`handleXmind`/`handleExcel`/`handleMm`/`handleOpml`；受 `supportFreemind`/`supportExcel` 开关）
- **导出 14 种**（`downTypeList`）：`png` `svg` `pdf` `md` `txt` `json` `smm` `html` `xmind` `xlsx` `mm` `docx` `opml` `mmd`
- **导出 XMind 需外部插件**：`throw new Error("请注册ExportXMind插件")` —— 不是自带能力
- 复制为 `smm|json|md|txt|png` 到剪贴板；「脑图 → Markdown 文件」有覆盖/新建两种（`coverConvert`/`createConvert` → `vault.process(…, smmToMd)`），`nodeTextToMarkdownTitleMaxLevel` 控制层级转标题的深度

## 与 Obsidian 体系的联动

- 节点超链接对话框三页签：`普通网址 / Obsidian文件 / 本地文件`；选中后剥 `[[ ]]` 以 Quill 链接插入
- 跳转用 `workspace.openLinkText(path,"",newTab)`，路径解析走 `metadataCache.getFirstLinkpathDest` + `vault.adapter.getResourcePath`；`embedDblClickNewWindow` 决定内嵌块双击是否新标签页
- **全文搜索机制**：不注册 SearchProvider，而是把每个节点文本（含自由节点）写进 `# textdata` 段，靠 Obsidian 自身索引 `.md`；命中后用 `content.split("# textdata")` 定位（`supportObSearch` 控制）
- `linkdata` 段维护引用清单；未见 `getBacklinksForFile`（0 命中）→ 不接入反向链接面板计算
- 与 [Notebook Navigator](./Notebook%20Navigator.md) / [Hearth](./Hearth.md) 无专门适配代码

## 核心配置项（本机 `data.json` + 源码语义）

| 键 | 本机值 | 语义（源码依据） |
| --- | --- | --- |
| `fileNameFormat` | `MindMap {date:YYYY-MM-DD HH.mm.ss}` | Obsidian 变量式文件名模板（支持 `{notename}`），落为 `.smm.md` |
| `filePathType` / `filePath` | `root` / `""` | `root\|custom\|currentFileFolder`（`_getCreateFolderPath`） |
| `imagePathType` / `attachmentPathType` | `currentFileFolder` | 三档：当前文件夹 / 其子文件夹 / 自定义（`_getFileSavePath`） |
| `compressImage` + `…MaxWidth/MaxHeight/Quality/IsTransparent` | true / 1200 / 1200 / 0.8 / false | 粘贴图片压缩参数，也用于导出 |
| `autoSaveTime` | 5（秒） | `setTimeout(saveToLocal, 1e3*autoSaveTime)`，配合 `manuallySave` |
| `defaultLayout` / `defaultTheme` / `defaultThemeDark` | logicalStructure / classic13 / classic | 新建初值 |
| `themeMode` | follow | 跟随 Obsidian 明暗 |
| `lang` / `langFollowOb` | zh / true | 词典 en/zh/vi/zhtw；跟随时下拉显示 `follow` |
| `codeBlockInitHeight` | 300 | ` ```smm ` 内嵌块初始高度 |
| `supportObSearch` | true | 是否把节点文本写入 `textdata` 供搜索 |
| `saveCanvasViewData` | true | 是否持久化画布 view |
| `nodeTextToMarkdownTitleMaxLevel` | （默认 3） | 导出 md 时标题化的最大层级 |
| `embedDblClickNewWindow` | true | 内嵌双击新标签打开 |
| `embedImageIsSeparateFile` + `embedImageIsSeparateFileFolder` | —/`.smm-embed-image-files` | SVG 快照存独立文件而非内联 |
| `templatePath` | "" | 模板路径；单模板须名为 `Template.smm.md` |
| `mindMapLocalConfig.*` | isZenMode/useLeftKeySelectionRightKeyDrag/isUseHandDrawnLikeStyle/isUseMomentum/isUseSameNodeAlign/isShowScrollbar/isShowBottomToolbar/isDark/autoSaveTime | 编辑器本地偏好（禅模式、左键选择右键拖拽、手绘风格、惯性、对齐等） |
| `addedFonts` | [] | 追加字体 |
| `openVersionCheck` / `aiConfig` / `loginConfig` | 默认值 | 版本检查开关 / AI 配置 / pkmer 登录态 |

## 命令（6 条 Obsidian 命令）

`create-smm-mindmap`（新建脑图）、`create-smm-mindmap-insert-markdown`、`create-smm-mindmap-code-block-insert-markdown`（插 ` ```smm ` 块）、`preview-md-to-smm-mindmap`（把当前 md 预览成脑图）、`enter-smm-mindmap-demonstrate`（演示模式）、`save-smm-mindmap-and-update-image`（唯一带 `hotkeys:[Mod+Shift+…]` 的命令）。

## 联网行为（重点，逐条给域名与用途）

| 目标 | 用途 | 证据 |
| --- | --- | --- |
| `https://ob-simplemindmap.oss-cn-beijing.aliyuncs.com/version.json?t=<ts>` | 版本检查，24h 节流（`864e5`），受 `openVersionCheck` | `requestUrl({url:…})` |
| `https://api.pkmer.cn` + `/api/v1/oauth/{authorize,token,userinfo}` | pkmer 账号登录（VIP/Pro），`clientId:"pkmer_95be3c112d3979c86addd1e5a25baaed"`，scopes 含 `simpleMindMap`、`ai:token`，本地回调端口 `10890`，token 存 `pkmer-simplemindmap-oauth-*` | 源码常量 |
| `https://newapi.pkmer.cn/v1/chat/completions` | AI 生成/对话；也可用 `aiConfig.api` 自填第三方端点 | 源码常量 |
| `https://unpkg.com/katex` | KaTeX 资源 | 偏移 840621 |
| `https://www.sxmind.cn/docs/pro/`、`https://pkmer.cn/products/simplemindmap/` | 文档 / Pro 购买入口（文案链接） | i18n 文案 |
| `http://127.0.0.1:36677/upload` | PicGo 本地图床上传（`useImgHosting` 默认 false，即默认不外发） | 源码默认值 |
| `https://www.google-analytics.com/collect` | **遥测**：来自被打包的 TOAST UI 图表组件自带统计逻辑（`var i="TOAST UI "+e+" for "+n+": Statistics"`，7 天 localStorage 节流 `6048e5`），插件代码里**未见显式置 `window.tui.usageStatistics=false`** | 偏移 200730、2563314 |

> GA 那条是**静态取证**：能否实际发出取决于该组件是否被实例化，本机未做运行时抓包验证。想彻底断网可在防火墙拦 `google-analytics.com`，或关掉 `openVersionCheck` 并退出登录。

## 技术栈与体积线索

Vue（`__VUE_` 65 处）+ Element UI（`el-button` 62）+ Quill（284）+ KaTeX（417）+ SheetJS/xlsx（44）+ marked（9）+ pdf-lib + lz-string + uuid + TOAST UI 图表 + svg.js。无 `html2canvas`、无 `mermaid`。移动端分支：`Platform.isMobile` 5 处（桌面专属 UI 用 `Platform.isMobile||` 跳过，如导出按钮），登录走 `obsidian://simplemindmap`。

## 注意事项

- **AGPL-3.0**：与 gogoga（MIT）、多数 Obsidian 插件不同，二开分发要遵守 AGPL 开源义务
- `.smm.md` 的**事实源是压缩 JSON**，不是可读 Markdown：换插件/丢插件时迁移成本高（可用导出 `md`/`opml`/`json` 兜底），且手改文本段不会同步进节点树（文件里那句 `tip.mdModifyTip` 就是警告这一点）
- 功能多但**重度依赖 VIP 账号体系**（`loginConfig`、`supportRightFishbone`、`mindMapLayoutPro` 等 Pro 门控）
- 6.5MB bundle + Vue/Element/Quill 全量打包，首屏与内存开销在本机脑图方案里最大
- 界面语言 `langFollowOb` 跟随 Obsidian，词典含 zh —— 中文原生，无需语言包
- 与 [gogoga Mind Map](./gogoga%20Mind%20Map.md) 的关系：两者都「把脑图存在 .md 里」，但 gogoga 存**可读**标题/列表并双向同步，Simple mind map 存**压缩 JSON** 且以单向导出转 md；要「文本即源」选 gogoga，要「功能最全的脑图编辑器」选它

## 相关

- 同题竞品：[gogoga Mind Map](./gogoga%20Mind%20Map.md)、[Markmind](./Markmind.md)、[Canvas MindMap](./Canvas%20MindMap.md)、[Advanced Canvas](./Advanced%20Canvas.md)
- 上游 JS 库：`simple-mind-map`（wanglin2），插件是其 Obsidian 封装

# Notebook Navigator 插件研究

> 取证来源：本机已装 dist（`D:\OneDrive\Obsidian\法\.obsidian\plugins\notebook-navigator`，main.js 2.5MB bundle 反向检索）+ data.json 实测。GitHub 本机不可达（curl 实测 000），最新版本号/Changelog 无法确认；正文多数结论基于 3.4.3，2026-11-13 已在本机 3.5.1 上复核「隐藏规则与标签树」一节。

## 基本信息

| 项 | 值 |
|---|---|
| 名称 | Notebook Navigator |
| 社区 id | `notebook-navigator` |
| 本机版本 | 3.5.1（2026-11-11 落盘；2026-10-15 曾为 3.4.3） |
| minAppVersion | 1.13.0 |
| 作者 | Johan Sanneblad（[johansan/notebook-navigator](https://github.com/johansan/notebook-navigator)） |
| 平台 | 桌面 + 移动（isDesktopOnly: false） |
| 定位 | **替代默认文件浏览器**：双栏界面 = 左侧导航（文件夹树/标签/属性）+ 右侧文件列表 |
| 技术栈 | React 构建（bundle 内含 useState/jsx 运行时），esbuild 单文件 |

## 核心功能（data.json 实测 + 源码佐证）

### 双栏与导航
- **双窗格**：`dualPane`（本机开启、水平方向），窄边栏自动切单栏（`narrowSidebarLayout`），窗格切换动画 150ms
- **导航栏三段**：文件夹树 / 标签树 / 属性树（`showTags`/`showProperties` 均开），含「All tags」「All properties」汇总节点与「Untagged」
- **彩虹导航颜色**：`navRainbow` 按树层级渐变着色（本机 folders 段开启，hue 过渡、仅根层 `scope: "root"`），shortcuts/recent/tags/properties 段各自独立开关
- **折叠**：`collapseBehavior: all` + 智能折叠 `smartCollapse`，弹簧文件夹（悬停 0.5s 自动展开目标层级）
- **固定笔记区** `pinnedNotes`、**快捷方式区** `shortcuts`（badge 显示索引序号）、**最近笔记** 5 条
- 文件夹笔记（Folder Notes）：`{{folder}}` 同名笔记作为文件夹入口，列表中隐藏、侧栏显示最近文件夹笔记；配套命令 convert-to-folder-note / set-as / detach / pin-all-folder-notes

### 文件列表
- 标准视图 / 紧凑视图（行高 28px），按日期分组 `noteGrouping: date`、吸顶分组头
- 默认排序 `modified-desc`；可按 frontmatter 属性排序，**手动排序会把数字索引写回属性**（本机 `sort_index`，改动前有确认弹窗）
- `includeDescendantNotes: true`：列表含子孙文件夹笔记
- 每行可显示：特征图、正文摘录预览（2 行，跳过标题/代码块、去 HTML/LaTeX）、文件标签、属性、日期、父文件夹、字数（`word-goal` 属性为目标）、**任务进度条**（未完成任务红色背景 `#ef000050`）
- 标签/属性/文件夹/文件均可用 `fileColors`/`folderColors`/`tagColors`/`propertyColors` 等字典自定义颜色与背景，可由 frontmatter `icon`/`color`/`background` 字段驱动

### 图标系统
- 内置 Lucide；外部图标包 5 种：`bootstrap-icons`、`fontawesome-solid`、`material-icons`、`phosphor`、`rpg-awesome`（从远端拉取，IndexedDB 缓存）
- 按扩展名分类图标（pdf/doc/音视频/压缩包/代码等类型表内置）

### 日历（内置，非独立插件）
- 月视图（默认 6 周）+ 季/年视图，周末与今日高亮、周数/季度显示
- 点击日期建日记（可要求确认）
- **日记来源只有两种模式**（`calendarIntegrationMode`，下拉仅两项，源码实测）：
  - `daily-notes`：day 走**核心日记插件**设置（文件夹/格式/模板），未启用核心日记则弹警告；**不读取 Periodic Notes 社区插件**（bundle 全文无 `periodic-notes` 插件 id 引用）
  - `notebook-navigator`：全部周期走插件自己的配置
- **接管边界**：notebook-navigator 模式只接管 Navigator 自身（日历点击 + open-*-note 命令）；**Journal Partner / Natural Language Dates 的日记文件解析链终点是核心日记，Hearth 按钮硬编码核心日记命令——均不读 Navigator 的这套配置**。开启该模式不能替代「核心日记 format 修正」，删除 Periodic Notes 后 Journal Partner 仍回退核心配置
- **周/月/季/年笔记（open-weekly/monthly/quarterly/yearly-note 命令）在两种模式下都可用，但 pattern 必须自配**——源码 `Zp()` 中这四类 `fallbackPattern: ""`，未配置点命令直接弹解析警告；day 类有核心日记回退。周期笔记根目录用 Profile 的 `periodicNotesFolder`
- 自定义文件名 pattern（本机已配 `YYYY/YYYYMMDD`，该串在源码里只是设置框 placeholder，非默认值——**且与实际日记 `YYYY/MM/YYYYMMDD_dddd` 不符，若切 notebook-navigator 模式必须先改，否则再添新落点**）、周/月/季/年 pattern 与模板独立配置；周令牌禁混 `GGGG/WW`（Monday 系）与 `gggg/ww`（locale 系）
- 模板引擎 `templateEngine: automatic`：自动检测 **Templater / QuickAdd**（bundle 内引用 `templater-obsidian` id）

### 搜索
- 列表工具栏搜索：搜名称/标签/属性 token；**装有 Omnisearch 时自动委托全文搜索**（源码 `omnisearchService` + `useOmnisearch` 开关，共 10+ 处引用）
- 单独命令 `search-vault`（全库根搜索）

### 多 Profile 与同步
- `vaultProfiles` 多配置档（本机仅「默认」），每档独立：文件可见性（documents 等）、隐藏文件夹/标签/文件名/文件标签/属性
- `syncModes` 逐项声明 40+ 设置是否跨设备同步（synced / 不同步）——面向 Sync/iCloud 等多设备用户
- 主页 `homepage`：可指定启动文件/periodic note（缺失可自动创建），本机 `source: none`

### 与 Obsidian「忽略文件」的关系（2026-11-13，3.5.1 取证）

- **NN 不读 Obsidian 的排除名单**：main.js 中 `userIgnoreFilters` 出现 0 次。设置 → 文件与链接 → 忽略文件（英文 Excluded files）只影响 Obsidian 原生标签面板/搜索/关系图，NN 的导航、列表、标签树照旧索引。
- NN 按 vault profile 自带一套隐藏规则（`data.json` 的 `vaultProfiles[].*`）：`hiddenFolders`、`descendantExcludedFolders`、`hiddenTags`、`hiddenFileNames`、`hiddenFileTags`、`hiddenFileProperties`。
- 设置项名：**Hide folders (vault profile)**、**Hide tags (vault profile)**、**Hide notes with tags (vault profile)**、**Exclude folders from descendants (vault profile)**；支持名称模式 `assets*`、`*_temp` 与路径模式 `/archive`、`/projects/*`，逗号分隔。
- **隐藏目录会连带清掉标签树**：`ey()` 枚举文件时先用 `Bi()`（hiddenFolders）跳过整个文件夹子树，`mK()` 再用这批可见路径汇总标签树；因此把目录加入 Hide folders 后，该目录笔记的标签会从「标签」面板与文件卡片一起消失，无需逐个隐藏标签。
- **只隐藏标签不够**：`hideTags` 只过滤标签树节点，文件卡片上的标签 chips 另受 `hiddenFileTags` 控制；且 hex 颜色标签数量多、新增脚本会带来新值，隐藏目录比枚举标签稳。
- 实证场景：Excalidraw 脚本 `.md` 正文是裸 JS，`#1e1e1e` 等颜色值被当标签。Obsidian 侧加入「忽略文件」后原生标签面板已干净，但 NN 的「标签」面板仍残留；需在 NN 的 Hide folders 加 `Downloaded` 或 `/Excalidraw/Scripts/Downloaded`。

### 命令（约 35 个，源码逐个提取）
`open`、`toggle-left-sidebar`、`open-homepage`、`reveal-file`、`open-all-files`、`toggle-descendants/hidden/tag-sort/tags-by-selection/properties-by-selection/compact-mode/pinned-section`、`collapse-expand`、`toggle-dual-pane(-orientation)`、`toggle-calendar`、`open-daily/weekly/monthly/quarterly/yearly-note`、`select-vault-profile`、`new-note(-from-template)`、`move-files`、`merge-notes`、`select-next/previous-file`、`navigate-back/forward`（鼠标侧键映射 `mouseBackForwardAction`）、folder-note 系列 4 个、`delete-files`、`rebuild-cache`、`add-shortcut`、`open-shortcut-N`、`search`、`search-vault`、`restore-default-settings`

### 键盘导航
全键盘可操作且**快捷键可自定义**（`keyboardShortcuts` 存于 data.json）：方向键在导航↔列表间移动（Tab / Shift+Tab / 左右箭头），F2 重命名，Delete/Backspace 删除，Mod+A 全选，Shift+方向扩展选择，Mod+方向手动排序，Home/End 跳首尾

## i18n 机制（重要发现）

- 界面语言支持 `en`/`zh_cn`/`zh_tw`/`de`/`fr`/`es`/`it`/`pt_br`/`ja`/`vi`/`ar` 等十余种，跟随 Obsidian 界面语言自动选择
- **完整语言包不在插件包内**：bundle 内每语言只内置 bootstrap 提示（「正在下载语言…」）与少量 formatter；启动后从
  `https://github.com/johansan/notebook-navigator/releases/download/<版本>/languages.json` 下载
- 下载后严格校验（版本号一致 + 内容 id `e6a5d8c3…6918` 匹配 + 翻译键结构与内置英语逐键比对），通过后缓存到 IndexedDB `notebooknavigator/languages/<vaultId>`
- **下载失败 → 整个界面回退英语**（有「继续使用英语」弹窗）

## 外部网络点汇总

| 用途 | URL |
|---|---|
| 语言包 | `github.com/.../releases/download/<v>/languages.json` |
| 检查更新 | `api.github.com/repos/johansan/notebook-navigator/releases/latest`（`checkForUpdatesOnStart` 默认开） |
| 版本横幅视频 | `cdn.jsdelivr.net/gh/...@main/images/version-banners/*.mp4`、raw.githubusercontent（`showReleaseNotes` 默认开） |
| 外部图标包 | 远端拉取 + IndexedDB 缓存 |
| 特征图 | 笔记 frontmatter 里的外链图片直接 requestUrl 下载（HEAD 预检 + 超时限流），含 YouTube 缩略图 |

## 注意事项（本机环境）

1. **GitHub 本机不可达（实测 curl 000）** → 中文语言包下载必失败 → **界面实际运行在英语**，且每次启动重试下载；检查更新与版本横幅同样失败（静默）。**2026-11-13 复核：界面已显示「快捷方式 / 标签」等中文，说明本机 3.5.1 的语言包下载已成功，此条旧结论仅适用于 2026-10 的网络状态。**
2. 内置日历与 Calendar 社区插件功能重叠（月/周数/高亮/点击创建），可整体替代 Calendar；**但与 Periodic Notes 社区插件无任何集成**——不读取其设置，改用 Navigator 自己的 pattern/模板（见上「日历」节），Periodic Notes 现有配置需手动迁移
3. `useFrontmatterMetadata: false`（本机默认）——文件图标/颜色用 data.json 字典而非 frontmatter；开启后改读 `icon`/`color`/`background` 属性
4. 手动排序会**批量写回 frontmatter 数字索引**（弹窗明示条数），对只读约束文件慎用
5. 替代原生文件浏览器属视图层接管；与其他文件管理类增强插件（如各 Canvas/文件增强）一般无冲突，但与同类 explorer 替代品互斥
6. 索引/缩略图缓存存 IndexedDB `notebooknavigator/cache/<vaultId>` 与 `icons/`，清缓存可用命令 `rebuild-cache`

## 与其他已研究插件的关系

- **Quick Memo / Journal Partner**：日记类文件在 Navigator 中可作为普通文件被列表/日历访问；其日历创建走核心日记接口，与 Quick Memo 的自定义日记路径机制互不感知
- **Hearth**：Hearth 的主页是自绘看板视图；Navigator 的 `homepage` 是「启动时打开某文件」，两者互补不冲突
- **Omnisearch**：本机已装（插件目录在列）→ Navigator 搜索栏全文检索自动走 Omnisearch
- **Templater / QuickAdd**：`new-note-from-template` 与日历模板经 automatic 引擎接入
- 本机实测：`data.json` 显示用户已启用双栏、彩虹文件夹色、快捷方式区、日历（右侧边栏）、任务进度条等

## 版本动态

- GitHub 不可达，最新版本无法确认；bundle 内引用了 issue #1466/#1478/#1488/#1492/#1494（多为近期 bug 修复语境），项目处于活跃维护期

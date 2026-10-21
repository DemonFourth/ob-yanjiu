# Hearth（主页看板 / 启动面板）

- **插件名称**：Hearth（社区 id `hearth`）
- **作者**：ondreu（https://github.com/ondreu ，Ko-fi 赞助）
- **本机安装版本**：**3.4.0**；`minAppVersion: 1.8.7`；`isDesktopOnly: false`（桌面+移动通用）
- **manifest 描述**：A beautiful, customizable home screen for your vault — search, dashboard, and launcher in one.
- **本地安装路径**（只读参考）：`D:\OneDrive\Obsidian\法\.obsidian\plugins\hearth\`
- **取证说明**：GitHub / raw.githubusercontent / api.github 在本机均不可达（`curl` 返回 000 / exit 35），**本文全部结论来自本机已安装的 dist（`main.js` 打包产物 + `manifest.json` + `data.json`）与 vault 配置**；仓库星标数、release 时间线、Changelog、是否有比 3.4.0 更新的版本 **均无法确认**。

## 一、它是什么

Hearth 不是一个"把某个笔记当主页"的插件，而是**注册自己的自定义视图**，把主页画成一个可拖拽网格看板：

| 视图 id（源码 `registerView`） | 用途 |
|---|---|
| `hearth-home-view` | 主页看板本体（搜索栏 + 卡片网格 + 背景） |
| `hearth-folder-view` | 文件夹浏览视图（Folder 卡片/入口打开） |
| `hearth-rss-reader` | 内置 RSS 阅读器（RSS 卡片的无外链回退阅读面） |

**与 `homepage` 插件（novov，v4.2.2）的区别**：Homepage 是"启动时打开指定 `.md`/`.canvas`/`.base`/workspace 文件"，主页内容全靠 Dataview/Base 自己写；Hearth 是插件自绘的 UI 看板。**本 vault 两者都装了**：`homepage/data.json` 的 `openOnStartup: false`（主页文件 `HomePage` 只留 Ribbon 图标），`hearth/data.json` 的 `openOnStartup: true` → 启动主页实际由 Hearth 接管，无冲突。

主页由 **看板（dashboard/board）** 组成，可建多个，用命令 `hearth:next-dashboard` / `previous-dashboard` 或看板切换器轮换；本机只有一个，名为「主页」。

## 二、核心功能

1. **搜索栏（最强的一项）**：不只是找文件名。
   - 模糊匹配名称/路径（`find.name`：**跳字母也能命中**）、标签、属性；`searchContents: true` 时**还搜正文**并给片段。
   - **即时答案（Instant answers）**：直接在结果上方回答查询本身——四则运算、货币换算、股价、天气、Wikipedia 摘要等，可逐条勾选（`hiddenInstantAnswers`）。注意：**联网答案只对"需要联网的查询"才发请求**。
   - 可当命令面板用（占位符本机为 `Search or command`），可选搜索引擎为 **内置 / Omnisearch**（`searchEngine: "builtin"`，未装 Omnisearch 时设置页给出安装链接）。
   - 「搜索栏旁边的按钮」二选一：新建笔记 / 用搜索框内容做**在线搜索**（`newNoteButtonMode`，旧值 `split` 会被迁移为 `newNote`）。
   - 命令 `hearth:search-tips` 打开内置的「搜索栏能做什么」说明页。
2. **看板卡片**：12 列网格（本机 `gridColumns: 12`、`rowHeight: 92`），自由移动/缩放、可选自动避让（`tileAutoFlow`）、卡片可置顶（`pinnedCards`）、可扩展/折叠。
3. **首次设置向导**：命令 `hearth:run-setup`（设置 → About →「构建看板」）。回答"你怎么工作 / 装了哪些插件"后**自动生成一个全新看板**——源码明确：只加新看板，绝不改动已有看板，也**不会改 vault 级设置**，所有开关只落在那一个看板上。本机 `setupStatus: "done"`，「主页」看板即其产物。
4. **看板图库（Gallery）**：内置远程画廊浏览器（浏览/排序/发布他人做的 dashboard），URL 存 `galleryUrl`（本机 `https://gallery.o-uhnavy.com`）；`authorKey` 为发布用作者密钥（本机未设置）。分类含 Getting things done / Planning / Study / Writing / Work / Personal / Minimal / Information-dense，排序 Trending / Top / Newest / Most installed。
5. **外观**：背景类型（默认天空动画 `backgroundSkyDesign/SkyAnimate`、纯色、库内图片、外链图片 URL）+ 透明度/模糊/布局（整屏或横幅 `bannerHeight/bannerFade/bannerFullWidth`）；卡片表面（透明度、模糊、圆角、边框宽）；卡片设计语言 **Classic / Material 3 Expressive**（本机 `expressive`，标题栏可隐藏 `hideCardHeaders`）；标题取色目标 `themeColorTarget`（标题/Tab 图标/两者/不取）；内容宽度 `maxWidth: 1600` / `fullWidth`。
6. **省电/性能档**：`performanceTier`（`full` / `lowPower` 等，低电量下换纯色背景 `lowPowerBackgroundColor`）、`pauseWhenUnfocused: true` 失焦暂停动画、`mobilePerformanceTier: "balanced"`。
7. **手机端**：窄窗堆叠（`stackOnNarrow` + `narrowWidth: 700`）、`mobileSearchOnly`（手机只显示搜索框）、**底部动作栏** `mobileActionButtons`（本机 4 个：新建笔记 / 新建绘图 / 录音 / 今天的日记，全部是"命令按钮"可增删改）。
8. **隐私开关**：`disableExternalCalls: false`（开为 true 时**阻断 Hearth 发出的全部出站请求**：Jira、外部日历、RSS、计算器汇率、以及 URL 形式的背景/图标）。
9. **多设备同步友好**：`liveSettingsSync: true` → 别的设备改的看板布局，同步进来后**立刻生效**而不用重启；`liveRefresh: false` → 打开的主页是否随库变更实时刷新（Recent/Bookmarks/查询卡；实测切回 Hearth 标签总会刷新）。
10. **备份**：设置页 Backup 分区可导出/导入布局与设置（也支持把 `hearthSettings` 标记写进笔记之类的外壳，报错文案提到"没找到 hearthSettings 标记或布局"）。

## 三、卡片类型（源码 `uC` 分类表，41 种）

| 分类 | 卡片 |
|---|---|
| **notes** | Embedded note（嵌入笔记）、**Daily note (today)**、Periodic note、Journal note、Image、Slideshow、Canvas、Excalidraw、Base、Recent files、Folder、Favorites、Bookmarks |
| **planning** | Tasks、Calendar（schedule）、Mini calendar、Clock & greeting |
| **vault** | Query（保存的搜索）、Search bar、Vault statistics、Activity heatmap |
| **tools** | Links / launchpad、Commands、Text / jot-down、Calculator、Web page (iframe) |
| **integrations** | Templater、Dataview、Datacore、Git、Jira、RSS、Weather、Markets、World tension、Operon（tasks / board / agenda / timer）、Plugin view (beta，把任意 Obsidian 视图嵌进卡片) |
| **fun** | Pet、Vault Pet、Vault Pet House |

> `Journal note` 与 `Daily note (today)` 是**两种卡片**：后者读**核心日记插件**，前者是 `periodic` 卡的一种预设（`{kind:"periodic",periodic:{source:"journals"}}`，走 Periodic Notes 类插件的 journal 周期）。

## 四、命令（源码 `addCommand`，9 条 + 动态）

`hearth:open-home` 打开主页看板 / `new-note` 新建笔记（默认位置）/ `new-drawing` 新建 Excalidraw 绘图 / `record-voice` 开始-停止录音 / `open-daily-note` **打开今天的日记** / `run-setup` 运行设置向导 / `search-tips` 显示搜索技巧 / `next-dashboard`、`previous-dashboard` 切换看板；另有 `registerDashboardCommands()` 为每个看板注册的"切换到看板 N / 打开看板 N"。Ribbon 侧边栏图标 = Open Hearth home。

`new-drawing` 硬依赖 Excalidraw（未启用则提示"请启用 Excalidraw"），`record-voice` 硬依赖核心**录音机**插件。

## 五、设置页结构（8 个分区，索引页按 4 组归类）

分组：Look & feel / How it works / Data & plugins / Etc。

| 分区 | 管什么 |
|---|---|
| Appearance | 设计语言、标题与图标、背景、低电量、搜索栏显示/占位符/搜正文/即时答案/搜索引擎/在线搜索引擎、新建笔记按钮与其作用、新建笔记落点（模板/文件夹/文件名）、卡片主题取色 |
| Search | 搜索栏与各结果源 |
| Dashboard | 网格、卡片表面样式、整理按钮可见性、看板切换器可见性、fit to page、compact、隐藏筛选项 |
| Behaviour | 启动打开、替换空新标签、打开方式（`openIn` 可按 link/search/card/newNote 分别覆盖）、从外部打开链接时如何处理 Hearth 标签（`openFromOutside`）、实时刷新、外部设置热加载、禁用外部调用、性能档 |
| Mobile | 堆叠布局、窄宽阈值、仅搜索、手机动作栏按钮 |
| Integrations | TaskNotes/Kanban 字段名、文件图标（`customFileIcons` + `iconizeIconProperty: icon`）、frontmatter 标题（`frontMatterTitles`）、Operon（`operonIntegration` / `operonWrites` 写权限）、其它被读取的插件 |
| Backup | 导出/导入布局与设置 |
| About | 版本、What's new、设置向导、反馈/Ko-fi |

**注意层级**：大量"全局设置"其实**每张看板可各自覆盖**（本机「主页」看板自带 `header/showSearch/compact/background/backgroundLayout/fitToPage`）——看板设置弹窗里明确写"显示或隐藏**本看板**搜索栏旁按钮"等措辞。要改某块主页的外观，去那个看板的设置，而不是全局设置。

## 六、「创建今天的笔记」= 创建日志（本机问题的正解）

用户看到的「创建今天的笔记」是** Today 卡片（`kind:"daily"`）在"今天还没有笔记"时的空状态按钮**，链路在源码里是硬编码委托：

1. 卡片渲染函数 `Y_(view, card, el, ...)`：先用 `We(app)` 取**核心 Daily notes 内部插件**；取不到 → 卡片显示「请启用核心插件"日记"」空状态（`cards.empty.dailyEnable`）。
2. 有核心插件但今天的笔记不存在 → 画空状态 + 按钮 `cards.daily.createToday`（zh：**「创建今天的笔记」**），点击执行：
   ```js
   e.app.commands.executeCommandById("daily-notes")
   ```
   ——**直接调 Obsidian 核心日记插件的命令**，不是 Hearth 自己建文件。
3. 今天的笔记已存在 → 卡片变成该笔记的预览（或 `editable` 时的就地编辑器），右上角一个「打开今天的笔记」按钮（`cards.daily.openToday`，笔形图标，受 `showOpenButton` 控制）。
4. 卡片设置里 Hearth 自己也写明了这一点（`editors.daily.info`，名称「日记」）：*"今天的笔记按核心日记插件的日期格式与文件夹解析，编辑时卡片实时刷新。"*
5. Hearth 命令 `hearth:open-daily-note`（zh「打开今天的日记」）实现 `openDailyNote()` 第一件事也是检查核心 `daily-notes` 是否启用，未启用只弹提示 `notices.enableDailyNotes`（zh「Hearth：请启用核心插件"日记"」）。

本 vault 的落点由 `D:\OneDrive\Obsidian\法\.obsidian\daily-notes.json` 决定：

```json
{ "format": "YYYYMMDD_dddd", "folder": "2-Areas/Journal" }
```

**所以「创建今天的笔记」在 Hearth 里就是"创建今天的日记"**（写进 `2-Areas/Journal/20261019_星期日.md` 之类），命名与"日记/日志"位置都来自核心插件，Hearth 只是入口与展示层；这也与 Quick Memo 记忆里的日记路径一致。

### 能不能关掉？

**没有"Hearth 全局关掉日记功能"的开关**（设置页 8 个分区里没有 daily-note 项，daily 相关只有卡片自身设置）。要的是"主页上别出现它"，按入口分别处理：

| 入口 | 关法 | 说明 |
|---|---|---|
| Today 卡片整体 | 卡片设置（齿轮）→ 底部红色 **「移除卡片」** → 确认「从看板中移除"Today"吗？」 | 最直接。想留卡片只减干扰：`打开按钮`（`showOpenButton`）关掉可去掉"打开今天的笔记"按钮；但**空状态那个「创建今天的笔记」按钮没有独立开关**，源码里是无条件画的 |
| Quick actions 里的「今天的笔记」磁贴 | 该 `commands` 卡片的设置 → Commands 列表 → 该行垃圾桶图标「移除命令」 | 本机 `data.json` 里这条是 `{id:"daily-notes", name:"今天的笔记", icon:"calendar-check"}`，**存的是 Obsidian 命令 id**；由设置向导按"你用了日记"自动加（`nZ()`），删掉只影响这张卡片 |
| 手机端动作栏的「Daily note」 | 设置 → Mobile → 动作栏按钮，删/改 `hearth:open-daily-note` 那条 | 本机 4 个按钮之一 |
| 核心日记插件本身 | 关闭核心插件「日记」 | Hearth 的 Today 卡片会退化成「请启用核心插件"日记"」空状态，**不推荐**：不是隐藏而是报错 |

> 移除卡片是可逆的：以后在整理模式用「添加卡片 → notes → Daily note (today)」加回来即可，卡片配置只存在 `hearth/data.json` 的对应看板里。

## 七、联动与依赖（本机相关部分）

- **核心插件**：Daily notes（Today 卡片 / `open-daily-note`）、Audio recorder（录音）、Bases（`embed` 卡嵌 `.base` 时要启用）。
- **社区插件被 Hearth 直接读取**：Excalidraw（新建绘图 + Canvas/excalidraw 卡片）、Dataview、Datacore、Templater（一键用模板建笔记卡片）、TaskNotes、Kanban（Tasks 卡片列）、Git、Periodic Notes 类（Periodic/Journal 卡片）、Omnisearch（搜索引擎可切）、**Operon**（同作者的 TODO 插件，走其 Developer API；本机 `operonIntegration: true` 但 `operonWrites: false` = 只读）。
- **与 `journal-partner` 的关系**：两者互不相干。Journal Partner 是"在某标题下按时间戳追加段落"，Hearth 只负责把核心日记那条命令的入口画在主页上。
- **依赖 Dataview 的只有 Dataview 卡片**，其它卡片不硬依赖它。

## 八、注意事项

1. **主页不是文件**：`hearth-home-view` 是插件视图，不能像 `HomePage.md` 那样被链接/被其它插件当文件处理；想深链进主页只能靠命令。
2. **命令 id 会失效**：Commands/Links 卡片存的是命令 id 快照 + 一份本地化 `name`（本机「今天的笔记」）。若对应插件被禁用/改名，磁贴点了没反应（`notices.couldNotOpenDaily` 兜底弹提示）。
3. **联网的东西不少**：在线搜索、即时答案中的股价/汇率/天气、RSS、Markets、World tension、Jira、URL 形式的背景/图标、看板画廊。**只想要本机数据就把 `disableExternalCalls` 打开**。
4. **设置即数据**：所有看板布局都在 `plugins/hearth/data.json`（本机约 6.6 KB），手改/同步覆盖会被 `liveSettingsSync` 即时读回；备份它等于备份整个主页。
5. **向导不改全局**：`run-setup` 只会新增一个看板并把选择写在那块看板上；重复运行可生成多块对比。
6. **翻译**：dist 内内置多语言（含简体中文 `zh`），界面跟随 Obsidian 语言；本机可见 zh 文案（排列/卡片设置/移除卡片/可编辑/打开按钮等）。
7. **打包产物不可读性**：`main.js` 2.2 MB、esbuild 单文件、行超长，调试只能靠 `grep -o` 取上下文；`styles.css` 724 KB（含 Material 3 Expressive 令牌）。
8. **本机上手指引**：主页搜索栏旁按钮本机 `newNoteButtonMode: "newNote"`（新建笔记），且 `newNoteTemplate/newNoteFolder/newNoteFilename` **全为空** → 走 Obsidian 全局"新建笔记位置"（本 vault `app.json`：`newFileLocation: folder` + `newFileFolderPath: "0-Inbox"`）。

## 九、看板布局模型：自由画布，不是流式网格（加卡片会重叠的根因）

**几何存两套值**：每张卡片除网格 `x/y/w/h` 外还有 `fx/fw`（**横向位置与宽度 = 占看板宽度的百分比**）与 `fy/fh`（**纵坐标与高度 = 像素**）。CSS 上 `.hearth-grid{position:relative}`、`.hearth-card{position:absolute}`（`styles.css:1692/1716`）→ **卡片是按坐标贴上去的，天然允许重叠，不存在"往下排队"的自动流**。

1. **拖动确实存在，但只在排列模式下、且没有可见把手**：源码 `IF()` 给每张卡盖一层 `hearth-card-overlay`（`styles.css:10522`：`inset:0; z-index:5; cursor:grab; background:transparent`）+ **8 个方向手柄** `hearth-resize-handle is-{n,s,e,w,ne,nw,se,sw}`。所以：**按住卡片任意位置拖 = 移动；拖边/角 = 缩放**；光标变 grab 是唯一提示。松手时把落点像素矩形反算回 `fx/fy/fw/fh`（`V8()` 换算 → `ex()` 写回；**fit 模式走另一条 `Ry()`**）。
2. **有对齐吸附**：`q8()` 收集其它卡片的左/中/右、上/中/下边界（含 ±间距）作为 `xTargets/yTargets`，`Yd()` 在阈值内吸附并画出 `.hearth-align-guide` 辅助线。
3. **没有任何碰撞消解/自动重排**：全库无 `autoArrange`/`tidy`/`snap to grid` 类实现；唯一的打包算法 `rZ()`（内部 `Jx`/`aZ`/占用栅格 `_$`/碰撞检测 `Xx`）**只在设置向导生成看板时跑一次**，用户手动加卡片不走它。
4. **新卡片的自动落位算法 `Hy()` 会主动造成重叠**：它只在"**已有内容底部 p 之内**"按行(`rowHeight+间距`)、列(`列宽+间距`)步进找无碰撞的空位；**找不到就落到 `x=0, y = p − 自身高度`**（贴着内容底部、左上对齐）→ 必然压住左列最下面那张卡，**且不会把看板往下扩一行**。
   - 本机实测（`面板 2`，`data.json` 2026-10-19 10:26）：Folder `fy 0 / fh 416` ⇒ 内容底部 p=416；加 Activity（`fh 308`）得 `fy 108 = 416−308`；再加 Notes（`fh 200`）得 `fy 216 = 416−200` —— 与截图里三张卡叠在左上一模一样。
5. **「适应页面」会让"往下排"彻底做不到**：取值 `ma(board) = board.fitToPage ?? 全局 fitToPage`。本机「主页」看板显式 `fitToPage:false`（可滚动），而新建的「面板 2」没有该字段 → **跟随全局 `fitToPage:true`** → 看板被锁成一屏：CSS `.hearth-fit .hearth-grid{overflow:hidden}` 把超出部分裁掉，拖动时 `boardHeight = 视口高`（非 fit 模式是 `Infinity`）→ **纵向被夹在 `boardHeight − 卡片高`，拖不出这一屏**。
   - 解法：**面板设置 → 「适应页面」→ 选「滚动」**（三态下拉：`使用全局默认（适应）` / `适应` / `滚动`）。
6. **窄窗（stacked）模式下不能移动**：`isStacked() = isNarrow() && stackOnNarrow`（本机 `narrowWidth: 700`）。堆叠布局是流式的，改由 `RF()` 只挂**一个底部手柄** `hearth-resize-handle is-s is-stacked-grip` 调高度，位置由阅读顺序决定；键盘/TUI 路径（`onPointerDown`）在 `this.stacked` 时直接 return。
7. **不用拖也能摆**：卡片设置 →「尺寸」（`editors.size`）：宽 = 占看板百分比、高 = 像素，可直接填数字；说明文字本身写着"或者拖动卡片的任意边/角"；另有 `resetSize`「恢复默认大小」。

> 一句话：Hearth 的主页是**画布**（类 Figma 自由摆放 + 吸附），不是 widget 网格。加完卡片重叠是它的兜底落位行为，需要手动拖开；想"按顺序往下排"要么关「适应页面」后自己拖，要么用向导生成看板（那次会自动打包）。

### 删除某块看板（面板）

入口**只有一个**：排列工具条上的 **「面板设置」** 弹窗 → 底部红色 **「删除面板」**（`dashboards.modal.deleteDashboard`）；**没有对应的命令面板命令**。

- 该按钮**仅当 `settings.dashboards.length > 1` 时才渲染** → 只剩一块看板时删不掉（防删光）。
- 点击后确认弹窗：标题「删除面板？」，正文 `要删除"X"及其 N 张卡片吗？此操作无法撤销。`，按钮「删除」。
- 执行体 `qF()`：从 `dashboards` 数组 `splice` 掉该看板 → 若删的是当前激活看板，`activeDashboardId` 回退到 `dashboards[0].id` → 立即 `saveData` 写入 `plugins/hearth/data.json` → 重绘视图。
- **卡片随看板一起消失**（`cards` 数组嵌在看板对象内），不可撤销；例外是**置顶卡片**：可见卡片 = `[...board.cards, ...settings.pinnedCards]`（`gs()`），置顶动作会把卡片对象从看板数组**搬进**全局 `pinnedCards`，所以删看板不会带走它们，它们会继续显示在剩下的看板上（要清掉得单独取消置顶）。
- 保险做法：删之前 设置 → **Backup** 导出布局与设置，或直接复制一份 `plugins/hearth/data.json`。
- 只想删个别卡片而非整块看板：排列模式下每张卡右上角直接有垃圾桶图标（`removeCard`），或卡片设置 →「移除卡片」。

## 十、Markets（股票）卡：5 个数据源、3 个搜索源、代码语法

### 数据源（provider，卡片 UI 里的中文标注）

| provider | 报价接口 | 图表接口 | 覆盖 |
|---|---|---|---|
| `yahoo`（Yahoo Finance） | `query1/query2.finance.yahoo.com/v8/finance/chart/<symbol>`（报价也从中取） | 同左 | 美股/港股/指数/外汇的通用兜底 |
| `tencent`（腾讯） | `qt.gtimg.cn/q=<key>`（GBK，需解码） | `web.ifzq.gtimg.cn/appstock/app/minute/query`（分时）、`/appstock/app/fqkline/get?param=`（K线） | A股/沪深京指数/ETF/LOF/港股/美股（key 形如 `sh000001`、`sz159915`、`hk00700`、`usAAPL`） |
| `eastmoney`（东方财富） | `fundgz.1234567.com.cn/js/<6位代码>.js?rt=<ts>`（实时估值） | `fund.eastmoney.com/pingzhongdata/<代码>.js`（历史净值） | **仅场外基金** |
| `coingecko`（CoinGecko） | `/api/v3/coins/markets?ids=` | `/api/v3/coins/<id>/market_chart?vs_currency=&days=` | 加密货币 |
| `frankfurter`（欧洲央行） | `api.frankfurter.app/<起始日>..?from=USD&to=CNY` | 同左 | 外汇（symbol 必须是 `AAA/BBB`） |

刷新调度：`Hr()` 按 provider 分批（`hk=4`）轮转（`Xm()` 轮转游标）+ 缓存（`Ss`/`lu` map，`iW=30*6e4`=30 分钟级），过期判定 `RM()`；**`disableExternalCalls` 打开时整卡显示「已禁用外部请求，无法获取行情」**。

### 搜索源（`$i(query)`，三源并发、各自 `.catch(()=>[])` 静默失败）

1. `kW` = **Yahoo** `/v1/finance/search?q=&quotesCount=10&newsCount=0&listsCount=0`（query1 失败再试 query2）——**总是查询**。
2. `DW` = **腾讯 smartbox** `smartbox.gtimg.cn/s3/?v=2&q=<词>&t=all&c=1`——**仅当 `OM(query)` 为真才调用**：`OM = /[一-鿿]/.test(q) || /^\d{3,6}$/.test(q.trim())`，即**含汉字 或 纯 3–6 位数字**。响应是 `v_hint="市场~代码~名称~~类型^…"`，`DM()` 解析：类型 `ZS→指数`、`ETF/LOF/基金(jj)`、`GP*→股票`；市场映射 `sh/sz/bj → tencent:<市场><代码>`、`hk → tencent:hk<5位>`、`us → tencent:us<大写代码>`、`jj → eastmoney:<代码>`。
3. `SW` = **CoinGecko** `/api/v3/search?query=`（取前 3）——**总是查询**。

合并：中文/纯数字时顺序 `[腾讯, Yahoo, CoinGecko]`，否则 `[Yahoo, CoinGecko]`；`PM()` 按 `provider:symbol` 及其跨源别名去重后**截前 12 条**。

### 为什么「1A0001 上证指数」搜不到（本机实测，2026-10-19）

| 探测 | 结果 |
|---|---|
| `smartbox…q=1A0001` | `v_hint="N"`（无结果）——`1A0001` 是**东财/同花顺**的指数写法，腾讯体系里上证指数是 `sh000001` |
| `smartbox…q=上证指数` | 命中 `sh~000001~上证指数~szzs~ZS` + 一批上证综指 ETF ✓ |
| `smartbox…q=1A0001 上证指数` | `v_hint="N"` —— smartbox 按**整串**匹配，代码+名称拼一起必然空 |
| `smartbox…q=sh000001` | `v_hint="N"` —— **搜索不认带市场前缀的完整代码**（前缀代码只能走"按输入内容添加"） |
| `query1.finance.yahoo.com/v1/finance/search` | **HTTP 429 Too Many Requests**；`/v8/finance/chart/AAPL` 同样 429 → Yahoo 源在本机网络恒空（被 `.catch` 吞掉，表现为"没搜索结果"） |
| `api.coingecko.com/api/v3/search` | **连接超时（HTTP 000）** → 加密源在本机网络恒空 |
| `qt.gtimg.cn/q=sh000001` / `web.ifzq.gtimg.cn/…fqkline` / `fundgz.1234567.com.cn` / `api.frankfurter.app/2026-10-01..?from=USD&to=CNY` | 全部 200 可用 ✓ |

⇒ **本机可用面：腾讯（A股/指数/ETF/港美股）+ 东财基金 + Frankfurter 汇率；Yahoo 与 CoinGecko 被网络掐掉。**

### 添加行的正确姿势

- 搜索框：**只输一个词**——中文名（`上证指数`、`贵州茅台`、`沪深300ETF`）或纯数字代码（`000001`、`510300`）。
- 搜不到时用输入框下方的 **「按输入内容添加」(`addTyped`)**（搜索框标签本身就叫「添加」，提示词 `Apple, 沪深300, EUR/USD…`）。它走 `hM` 前缀表 + 正则解析：
  - 前缀：`yahoo:`/`y:`、`tencent:`/`qq:`/`cn:`、`fund:`/`eastmoney:`/`em:`、`cg:`/`coingecko:`/`crypto:`、`fx:`/`frankfurter:`/`ecb:`
  - `sh000001`/`sz159915`/`bj…` + 6 位 → 腾讯；`000001.SS|SH|SZ|BJ` → Yahoo（SH 归一为 SS）；`.HK`/`hk…` → 港；`USD/CNY`、`USD-CNY`、`USDCNY=X` → 同时生成 Yahoo `USD…=X` 与 frankfurter `USD/CNY` 两个等价 target
  - **纯 6 位数字**由 `pM()` 猜市场：**首位 5/6/9→sh、4/8→bj、其余(含 0)→sz** → 所以直接输 `000001` 得到的是 **`sz000001` 平安银行**，要上证指数必须写 `sh000001`
  - 都不匹配则**兜底当 Yahoo 代码大写**（`1A0001` 就是这样被存成 `yahoo:1A0001` → 卡片显示「暂无数据」）
- 其它：`styles` 有 8 种（minimal/spotlight/chart/list/tiles/ticker/**portfolio**/lookup），portfolio 模式每个标的可填「持仓数量 + 平均成本」并选基准货币；**「上涨颜色」支持中式配色**：`auto`（跟随 Obsidian 界面语言，中文即红涨绿跌）/ `green`（绿涨红跌）/ `red`（红涨绿跌）；区间 1日/5日/1月/6月/1年/5年。
- 搜索栏的**即时答案**里 `$AAPL`、`apple stock`、`bitcoin price` 复用同一套 provider（`instant.noQuote` = 「No market data for “X”」），所以本机同样拿不到 Yahoo 类答案。

### Markets 图表：纯 SVG 手写折线，无第三方图表库（移植取证）

**结论先行**：Hearth 3.4.0 的股票图全部由 `Wl(el, series, opts)` 手绘 SVG（`createSvg("svg")` + `polyline`/`polygon`/`line`），**没有引入 ECharts / Chart.js / D3 或任何图表依赖**；dist 中与图表相关的原语只有 `viewBox`、`polyline`、`vector-effect`。

#### 数据形状（移植时的输入契约）

```js
series = {
  points: [{ t: <毫秒时间戳>, v: <数字收盘价> }, ...], // 时间升序，不保证等间隔
  baseline: <数字|null>   // 虚线基准：1d 用昨收，其余用首点/首根K线
}
```

各 provider 解析器都归一成这个形状：

| provider | 解析函数 | 取点方式 | baseline |
|---|---|---|---|
| Yahoo | `lk()` | `timestamp[]` 与 `indicators.quote[0].close[]` 按下标配对，跳过空值 | `chartPreviousClose` |
| 腾讯分时 | `vM()` | 分钟串 `"HHMM 价格"`，拼上响应里的 `date`，时间按 `YYYYMMDDHHMMSS` 解析 | 昨收（`prevClose`） |
| 腾讯 K 线 | `kM()` | `qfqday/day/qfqweek/week` 取第一个数组；每根取第 3 列（收盘），时间统一 `T15:00:00+08:00` | **首根 K 线收盘价**，并从 points 中移除 |
| 东财基金 | `TM()` | `Data_netWorthTrend` 的 `{x,y}`（净值） | 窗口前一日的值 |
| CoinGecko | `xM()` | `prices[[ts,price]]`（自动按所选天数返回） | 首点 |
| Frankfurter | `AM()` | `rates[date][to]`，时间 `T16:00:00Z` | 前一日 |

缓存两层：报价 `Ss: Map<"provider:symbol", {value, fetched, failedAt}>`（`ge()` 读）、序列 `lu: Map<"provider:symbol@range">`（`mn()` 读）。

#### 绘制算法（`Wl`，核心不到 40 行）

1. 容器 `div.hearth-market-chart` 带方向 class（`is-up` / `is-down` / `is-flat`，由末值减 baseline 判断）；`points.length < 2` 直接返回空容器。
2. **固定坐标系**：`viewBox="0 0 100 40"` + `preserveAspectRatio="none"`，靠 CSS 拉伸到任意尺寸；`vector-effect="non-scaling-stroke"` 保证线宽不被横向拉伸。
3. **X 轴 = 索引等距，不是时间比例**：`x(i) = i/(N-1)*100` → 隔夜/停牌缺口不留空、直接连线。想要时间轴必须自己改这里。
4. **Y 轴自适应**：`min/max` 取所有 `v`（有 baseline 时也算入），`y(v) = min===max ? 20 : 37 - (v-min)/(max-min)*34`（上下各留 3px）。
5. 三笔图形：
   - `polygon.hearth-market-chart-fill`：`0,40 <全部点> 100,40`，`fill:currentColor; opacity:.1`（Expressive 主题 `.18`）
   - `polyline.hearth-market-chart-line`：`fill:none; stroke:currentColor; stroke-width:1.5px`（Expressive `2.75px`），`stroke-linejoin/linecap:round`
   - 可选 `line.hearth-market-chart-base`：baseline 虚线（`stroke-dasharray:3 3`，`var(--text-faint)`）
6. **无坐标轴、无刻度、无网格、无图例、无 tooltip 库、无曲线平滑**（折线直连）。
7. **无降采样**：点数即接口返回点数（Yahoo 1d/5m≈78、5y/1wk≈262；腾讯分时≈240）。

#### 交互（仅 spotlight / chart / 详情弹窗）

- `pointermove` 用 `clientX` 相对容器宽度的比例 → `round(ratio*(N-1))` 定位最近点。
- 三个 **DOM 覆盖层**（不是 SVG 内元素）：`.hearth-market-chart-cursor`（竖线）、`.hearth-market-chart-dot`（圆点，`translate(-50%,-50%)`）、`.hearth-market-chart-readout`（文本 `价格 · 涨跌% · 时间`），以 `left/top` 百分比定位；`ratio>0.5` 时加 `is-right` 把浮层翻到左侧。
- `pointerleave` / `pointercancel` 移除 `is-tracking`。
- 点击卡片 → `new vk(...)` 详情 Modal，Modal 复用同一个 `Wl`，只换容器 class。

#### 同一函数、三种尺寸

| 调用点 | class | CSS 尺寸 | 交互 |
|---|---|---|---|
| 列表/磁贴缩略图 `GM()` | `hearth-market-spark` | 64×26px | 无 |
| Spotlight `YM()` / Chart `EW()` 主图 | `hearth-market-chart-main` | `clamp(64px, 34cqh, 220px)` / Chart 用绝对定位 `inset:34% 0 34px` | 有 |
| 详情弹窗 `vk.draw()` | `hearth-market-chart-detail` | 220px | 有 |

#### 颜色语义（CSS 变量驱动，可直接抄）

```css
.hearth-market { --m-up: var(--color-green); --m-down: var(--color-red);
                 --m-flat: var(--text-muted); --m-dir: var(--m-flat); }
.hearth-market .is-up   { --m-dir: var(--m-up); }
.hearth-market .is-down { --m-dir: var(--m-down); }
.hearth-market.is-red-up { --m-up: var(--color-red); --m-down: var(--color-green); }
.hearth-market-chart { color: var(--m-dir); }  /* 线/填充全靠 currentColor */
```

`is-red-up` 来自设置 `upColor`：`auto` 跟随界面语言（zh/ja/ko → 红涨绿跌）/ `green` / `red`。

#### 8 种样式与图表的关系（`LW()` 分发）

| style | 展示 | 图表 |
|---|---|---|
| `minimal` | 单标的：价格 + 涨跌 | 无 |
| `spotlight` | 单标的：头部 + 主图 + 区间条 | 主图（交互） |
| `chart` | 单标的：全出血图，价格叠在图上 | 主图（交互） |
| `list`（默认） | 全部标的逐行 | 每行 64×26 缩略线 |
| `tiles` | 网格磁贴 | 磁贴内缩略线 |
| `ticker` | 横向跑马灯 | 无（CSS `@keyframes` 平移 -50%，悬停暂停） |
| `portfolio` | 总资产 + 盈亏 + 分配条 + 持仓 | 无 |
| `lookup` | 卡内搜索 → 选中后复用 spotlight | 选中后主图 |

单标的样式（minimal/spotlight/chart）顶部有 `hearth-market-switcher` 切换 rows，其余展示全部。

**为什么默认只看到当天曲线**：`fu()` 中 `range = e.range ?? "1d"`（本机 market 配置无 `range` 字段 → 1 日）；而 1 日数据走的是**分时接口**（腾讯 `minute/query`、Yahoo `1d/5m`），天然只有当天。区间 chips（中文「1日/5日/1月/6月/1年/5年」，源码 `bu()`）只出现在：

- spotlight / chart 样式的卡（图表下方 / 底部）；
- lookup 样式选中某个标的后的详情视图；
- 点击卡片打开的详情弹窗。

**lookup 列表、list、tiles 的每行缩略线没有 chips**，跨度由卡片设置里的「图表区间」下拉决定（`rangeNames` 中文：一天 / 五天 / 一个月 / 六个月 / 一年 / 五年）；该下拉对 ticker / portfolio / minimal 不显示，且选「一天」时字段不落盘（`range` 写为 `undefined`）。切到 5 日及以上后，腾讯走 `fqkline`、Yahoo 换 `range` 参数，曲线点数会明显变多。

#### 单标的数据字段（`quote` 对象）

`{target, name, currency, price, prevClose, change, changePct, open, dayHigh, dayLow, yearHigh, yearLow, volume, exchange, type, state, time, fetched}`

- 头部：名称/代码/交易所、价格+币种、涨跌（`change` 设置：百分比 / 绝对值 / 两者）、市场状态（`tW()` 读 Yahoo `currentTradingPeriod` → open/pre/post/closed）。
- 区间条 `rf()`：日内（dayLow–dayHigh）、52 周（yearLow–yearHigh），游标位置 `Ym(price, low, high)`。
- 事实行 `wk()`：开盘价、昨收、成交量（`LM` 缩写）。
- Portfolio：`Bi(quote, quantity, cost)` 算市值/今日盈亏/总盈亏；`Jm()` 汇总多币种，用 ECB 日汇率 `Dr()` 折算到基准货币（`baseCurrency`，默认取持仓最多的币种）；分配条 8 色循环 `nf`。
- 详情弹窗额外显示：数据源、数据时间（`asOf`）、外链按钮（Yahoo/Tencent/Eastmoney/CoinGecko，`Ii()`）。

#### 刷新与缓存

- 报价 `Hr()`：按 provider 批处理（`hk=4` 并发）+ 轮转游标 `Xm()` + 单飞去重 `Il()`；市场 `state==="closed"` 时 TTL 抬到至少 30 分钟（`dW()`）。
- 序列 `Xt()`：1d 用卡片 `refreshMin` 的 TTL，其它周期至少 60 分钟；同一标的的等价 target 依次尝试。
- `disableExternalCalls=true` → 整卡显示「已禁用外部请求，无法获取行情」。

## 十一、Weather 卡：地点识别走 Open-Meteo，卡片搜索漏传 language（中文地名搜不到的根因）

**唯一地点源 = Open-Meteo Geocoding**（免费、无需 key）：`uf(query, opts)` → `https://geocoding-api.open-meteo.com/v1/search?name=<词>&count=8&format=json`，可选 `&language=<zh|en|…>`；`try/catch` 后**失败一律返回空数组**（所以网络问题与"真没结果"在 UI 上长得一样）。结果 `yq()` 归一为 `{name, region, lat, lon, timezone, country}`；预报走 `api.open-meteo.com/v1/forecast`。

**全库只有两个调用点，参数不一致**：

| 调用点 | 传参 | 后果 |
|---|---|---|
| 搜索栏天气即时答案 `loadWeather()` → `uf(t,{language:r})`，`r = vN() = yN(界面语言) ?? "en"` | **带 language**（本机界面中文 → `zh`） | 中文地名可用；结果按 `语言\|小写查询` 缓存，**只取第一条** |
| **天气卡片设置里的「搜索」框** `kG()` → `uf(o,{disabled:t.disabled})` | **不传 language** | Open-Meteo 按默认（英文）名匹配 → **中文地名零结果** |

本机实测（2026-10-19，直连该 API）：

| 请求 | 结果 |
|---|---|
| `name=上海`（无 language） | `{"generationtime_ms":0.09}` —— **连 `results` 字段都没有** |
| `name=上海&language=zh` | ✅ 上海·上海市·中国 / 上海·浙江·中国 |
| `name=北京`（无 language） | 同样零结果 |
| `name=Shanghai`（无 language） | ✅ 返回 Shanghai, China（英文名可匹配） |

⇒ 卡片里搜「上海」没结果 = **Hearth 3.4.0 这个调用点漏传 `language` 参数**，不是网络、不是 Open-Meteo 不支持中文（它支持 `language=zh`）。

**三条可用路径**：

1. **搜英文名**：卡片里输 `Shanghai` / `Beijing` / `Tokyo` 即可命中（默认英文名匹配）。
2. **绕过搜索直接填坐标**：卡片设置 →「坐标」（`editors.coordinates`，说明文字就是"如果您不想搜索的话"）填 `纬度 31.2222` / `经度 121.4581`，再用「标签」(`placeName`) 给它起中文名「上海」。等价地，"地点"串本身可写成 `31.2222,121.4581,上海`（解析器 `fN()`：`lat,lon[,名字]`，校验 `|lat|≤90`、`|lon|≤180`）。
3. **用搜索栏的天气即时答案**（`weather Prague`、`london forecast`）——那条路带 `language=zh`，中文地名可用；但它只取第一条结果，可能不是你要的那个（如「上海」会先给上海市，浙江那个排后面）。

其它：卡片样式 6 种（`minimal`/`compact`/`detailed`/`forecast`/`artistic` 手绘天空/`moon` 当晚月相）；`design` 分 Classic 与 Material 3 Expressive；卡片设置里有**「单位」分区**：温度 `c/f`、风速 `kmh/ms/mph/kn`、降水 `mm/inch`（选"默认值"时不写字段）；新选地点时的初值由 `kN()` 按 `navigator.language` 后缀猜（`-US`/`-LR`/`-MM` → ℉/mph/inch，否则 ℃/kmh/mm）；`fixed:<天气>:<day|night>` 是把天空背景钉死为某种天气的写法；`disableExternalCalls` 打开时该卡显示「已禁用外部请求」。

## 十二、Links / launchpad 卡（`kind:"links"`）：三种磁贴的启动台

**定位**：手机主屏式的"图标启动台"。一张卡里摆 N 个磁贴，每个磁贴是 `{label, icon, type, target}`，`type` **只有三种**（zh 标签：笔记 / 网址 / 命令）。

点击行为（源码 `xD()`，逐类型硬分叉）：

| 类型 | 行为 | 备注 |
|---|---|---|
| `note` | `getAbstractFileByPath(target)` 命中 → 在 Obsidian 内打开（来源标记 `"link"`）；未命中 → 退化成 `openLinkText`（可能落到"不存在的新建页"） | **打开位置跟随 设置 → Behaviour → 打开方式 → 「Links」**（该项说明原文：*"笔记里的链接、任务，以及 Links 卡片"*），本机为 `default` → 继承全局 `openIn: "tab"`（新标签）。可选四态：新标签 / 当前标签（替换 Hearth）/ 分栏 / 新窗口 |
| `url` | `window.open(target, "_blank")` | **永远丢给系统浏览器**，不会在应用内显示；要在 Obsidian 里嵌网页得用 `web`（iframe）卡 |
| `command` | `executeCommandById(target)` | 存的是命令 id 快照，插件禁用/改名后静默失效（与 Commands 卡同病） |

**卡片设置里每行的控件**（`oK()`）：标签输入框 → 图标输入框 → 类型下拉 → （命令类型时）「选择命令…」按钮 / （笔记·网址时）目标输入框（占位符「目标（笔记路径）」或 URL）→ 上移 / 下移 / 移除；底部「添加链接」。用「选择命令…」时会自动回填 `target=命令id`、`label=命令名`、`icon=命令自带图标`（除非你已改过）。

**图标**（`editors.iconHelp`）：填 **Lucide 图标 id**（如 `home`、`star`、`calendar`，去 lucide.dev/icons 挑），或填 **库内图片路径**（如 `Attachments/icon.png`）用自定义图。

**磁贴排布**：卡内是自由摆放（可拖、可拖角缩放，`tileSizing` 默认 `scale`），并有一个 Commands 卡同款的 **「自动平移磁贴（beta）」**（`tileAutoFlow`，默认关）——开了以后磁贴会像手机 widget 那样互相挤开；**注意这只管卡片内部的磁贴，看板级的卡片仍然没有避让**（见 §九）。空卡显示占位提示 `cards.empty.linksEmpty`。

### 与两张近亲卡片的分工

| 卡 | 能放什么 | 适合 |
|---|---|---|
| **Links / launchpad** | 笔记 + 网址 + 命令，逐磁贴自定义图标/标签，可拖拽排版 | 混合启动台：每天要点开的几个外部站点 + 收件箱/项目主页 + 同步 Git、开 Excalidraw 这类命令 |
| **Commands**（`kind:"commands"`） | 只能放命令 | 纯"动作按钮区"（新建笔记/快速切换/搜索/命令面板），首次向导默认给的就是它 |
| **Favorites**（`kind:"favorites"`） | 收藏的**笔记**，列表或网格视图，勾选管理 | 一组"文档入口"，会跟着文件改名/移动自动更新；不能放网址和命令 |

> 手机端：底部**动作栏按钮与 Links 磁贴同构**——设置原文：*"每个按钮可以运行命令、打开笔记或文件、或打开网址，就像启动台磁贴一样"*；并且在"手机仅搜索"模式（`mobileSearchOnly`）下，这一排按钮会**取代搜索栏旁的「新建笔记」按钮**，改显示在搜索框与筛选下方。本机 4 个按钮恰好都配成了命令（新建笔记/新建绘图/录音/今天的日记）。

### Links 卡是否覆盖 Commands 卡？（源码对比：命令能力上是的，且更强；只少一个尺寸控件）

两张卡的磁贴**渲染与交互是同一套代码**：`lK()`(commands) 与 `iK()`(links) 都建 `hearth-link-tile`、都调 `Ll()` 定尺寸、`ad()` 画图标、`W()` 挂键盘可达，排列模式下都挂同一个 `Pl()`(拖角缩放)/`Ol()`(拖动+autoFlow)；点击分别是 `ED()`→`executeCommandById(t.id)` 与 `xD()` 的 `case"command"`→`executeCommandById(t.target)`，**行为等价**。两张卡的类型定义都带 `tileButtons:!0`，所以共用同一个「按钮」设置分区（尺寸模式：填满卡片 / 固定尺寸(legacy)；"填满"模式下另有「每行几个按钮」与「最小按钮尺寸」两个滑块）。

| 能力 | Links | Commands |
|---|---|---|
| 运行 Obsidian 命令 | ✅（类型选「命令」+「选择命令…」） | ✅ |
| 自定义显示名 | ✅ 每行有「标签」输入框 | ❌ **行里根本没有标签框**，只能用命令自带名 `a.name` |
| 打开笔记 / 网址 | ✅ | ❌ |
| 命令自带图标自动回填 | ✅（图标为空或仍是默认 `link` 时取命令 icon） | ✅ 同逻辑 |
| 拖角改单个磁贴尺寸（排列模式，支持半格步长） | ✅ | ✅ |
| **「按钮尺寸」全局滑块(60–180px) + 每行尺寸数字框** | ❌ 没有（固定尺寸模式下只能拖角） | ✅ **仅此一项独占**（`dK()` 里 `vs(n)==="fixed"` 分支） |

⇒ **要"能跑命令 + 还要别的入口"就只建 Links 卡**；Commands 卡唯一独占的是"固定尺寸"模式下那两个尺寸输入控件，Links 卡靠拖右下角能达到同样效果。已有的 Quick actions 卡不值得为这个迁移（要重配全部命令 id，收益只有"标签可改"）。

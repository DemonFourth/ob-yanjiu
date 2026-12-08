# AGENTS.md — Obsidian 研究与经验

## 仓库用途

本目录用于 **Obsidian 相关的研究与经验沉淀**，非实际插件开发项目。包含三类内容：

- **插件研究**：每研究一个插件，需记录该插件的核心功能与使用方式、多个插件之间可能存在的联动（如共享数据、互相调用、依赖关系等）
- **使用经验**：记录 Obsidian 本身及插件组合的使用经验、踩坑与解决方案
- **问题讨论**：围绕 Obsidian 的疑问、方案比较与结论讨论

## 目录结构

```
Obsidian-chajian/
├── AGENTS.md          # 本文件，索引与规范
├── 插件研究/          # 插件功能研究记录
├── 仓库研究/          # 上游仓库深度分析
├── 使用经验/          # Obsidian 使用经验记录（首次使用时创建）
├── 问题讨论/          # Obsidian 相关问题讨论（已创建：思维导图插件选型）
└── 模板/              # 交付给用户复制进 vault 的成品模板（UTF-8 无 BOM，非研究记录）
```

## 研究规范

- 所有记录以中文为主，使用 UTF-8 编码（BOM）写入
- **插件研究**：新建文件存入 `插件研究/` 目录，文件名格式：`<插件名>.md`
- **仓库研究**：新建文件存入 `仓库研究/` 目录，文件名格式：`<仓库名> 研究.md`
- **使用经验**：新建文件存入 `使用经验/` 目录，文件名格式：`<主题>.md`（如 `日记体系.md`）
- **问题讨论**：新建文件存入 `问题讨论/` 目录，文件名格式：`<问题主题>.md`
- 如有插件间联动，在对应文件中注明关联关系，或在 `联动.md` 中汇总
- 记录需包含：插件名称、版本、功能描述、核心配置项、使用示例、注意事项

## 工作流程

1. 用户提及某插件/主题/问题时，**先检查对应目录（`插件研究/`、`使用经验/`、`问题讨论/`）中是否已有相关 `.md` 文件**，如有则直接引用已有记录回答，不再重新研究
2. 若不存在，按研究规范新建文件记录，并写入 AGENTS.md 对应索引小节中
3. **新建文件后必须用 `Test-Path` 或 `Read` 验证文件已落盘**，确认存在后再向用户报告
4. 用户后续问起同一主题，从对应 `.md` 文件提取信息，无需重复调研
5. 每次研究完成后，执行 `git add -A && git commit -m "<描述>"`，确保变更已记录

## 已研究插件

### 插件研究

- [Custom Attachment Location](./插件研究/Custom%20Attachment%20Location.md) — 用 Token 变量（v17 为 `{{}}` 语法）自定义附件路径和文件名，重命名/删除拆分至 Advanced Rename and Delete Handler；含三踩坑：①`Only pasted images` 模式靠 60 秒新鲜度/截图路径判定「刚粘贴」，操作慢就漏改名（修法=改 `All`）；②收集附件 `collectedAttachmentFileName` 为空时回退保留原名，须先填模板再跑 `Collect attachments in current note`；③笔记改名时 `renamedAttachmentFileName` 为空会回退到 `{{originalAttachmentFileName}}`（登记表里的**原始名**），把 `image-笔记名-…` 改回 `Pasted image …`——想改名不动图填 `{{attachmentFileName}}`，想跟随新笔记名且保住原图时间用 `{{attachmentFileModificationDate:{…}}}`
- [Backlink Cache](./插件研究/Backlink%20Cache.md) — 缓存反向链接计算结果，加速 `getBacklinksForFile()`，对大 Vault 效果显著
- [Sidebar Highlights](./插件研究/Sidebar%20Highlights.md) — 侧边栏集中管理高亮、评论和任务，支持跨文件搜索、颜色编码、集合组织和自然语言日期
- [Thino](./插件研究/Thino.md) — 快速捕获 memo/想法，基于日记模式（指定标题下解析/插入），支持单文件/多文件/Canvas 模式自定义保存路径
- [Drag to Rearrange](./插件研究/Drag%20to%20Rearrange.md) — Obsidian 原生功能（非插件），标签页标题栏右键菜单中的拖拽排序开关
- [Claudian Plus](./插件研究/Claudian%20Plus.md) — 多 Provider AI 聊天工作区，支持意识/记忆系统、内联编辑、子代理自定义系统提示词，可通过全局 System Prompt 或 Sub-Agent 设定编辑行为约束（删除线标记、用户确认、修改标记）
- [Canvas Enhance](./插件研究/Canvas%20Enhance.md) — 视觉与交互增强：概览模式、思维导图、流程图样式、元数据缓存、传送门、聚焦模式等，基于 Advanced Canvas fork
- [Advanced Canvas](./插件研究/Advanced%20Canvas.md) — 社区原版，1.5k Stars，流程图形状、演示模式、PDF 注释、边寻路 A*、自定义 CSS 样式、Canvas Events 等，Canvas Enhance 的源头
- [Enhanced Canvas](./插件研究/Enhanced%20Canvas.md) — 双向链接同步：自动为 Canvas 节点/边生成 frontmatter 属性，实现 Canvas ↔ Notes 反向链接，支持按标题拆分节点和边优化命令
- [Canvas MindMap](./插件研究/Canvas%20MindMap.md) — 专注思维导图的轻量插件，Tab/Enter 建节点、自动布局、树形选择、边颜色自定义，374 Stars
- [K-Plex](./插件研究/K-Plex.md) — TheBrain 式空间知识导航器（方位固定的关系图），自带索引与 Graph Lenses；语言包（含繁体中文、无简体，`zh` 回退英文）**0.1.0（2026-10-07）起随包发布：界面切「繁體中文」+ 重启即中文**；0.1.0 另有按需索引默认、中心内嵌编辑器、F4 全库搜索等大改；**0.1.1/0.1.2/0.1.3（10-10、10-10、10-13，本机已升 0.1.3）：新增键盘动作系统「Actions and shortcuts」（方向键导航/打字选节点/命令面板 Alt+.）、全屏与 Zen 模式、按设备排版档、Wander 自动漫游；0.1.3 重写删除语义（中心被删改回退最近节点、清理范围收敛到已配置关系属性）并新增 Hide connection/Hidden 属性与远程图片默认禁止；繁中覆盖因新文案未译降至 1034/1514 键（约 32% 回退英文）**；关系来源 0.1.3 起共 10 种（新增 `property-url`；日期属性角色可配 `datePropertyRelations`，默认 parent），**不必须手写 `::` 字段，UI 建关系自动写 frontmatter 且优先级最高**；新建笔记遵循全局「新建笔记位置」（本 vault 为 `0-Inbox/`），文件夹手势则直接建在该文件夹；含常见问题：`documentSyncMode: off` 导致中心不跟随活动笔记的排查
- [Advanced Rename and Delete Handler](./插件研究/Advanced%20Rename%20and%20Delete%20Handler.md) — 统一 vault 重命名/删除：链接跟随、附件迁移、共享附件保护，CAL v12.0.0+ 必须依赖
- [Excalidraw](./插件研究/Excalidraw.md) — 手绘风格图表插件，9个脚本覆盖自动布局、思维导图、Frame管理、笔记捕获、漫画创作等功能；**「社区脚本」（Community scripts）硬编码从 `raw.githubusercontent.com` 拉 `ea-scripts/script-store.json`、无设置可改，失败即弹 Notice 并关窗**；含本机 hosts→Steam++ 加速器致 502 的取证与修复方向；**脚本正文是裸 JS（无围栏），`#1e1e1e` 等颜色值会被识别为标签**——`compileScript` 只剥 frontmatter、加 ``` 围栏会坏，原生解法=「忽略文件」/Excluded files 加 `Excalidraw/Scripts/`（中文包译作「忽略文件」而非「排除的文件」；`getTags()` 走 `iterateFileCache()`，会跳过 `isUserIgnored()` 路径）
- [ExcaliBrain](./插件研究/ExcaliBrain.md) — 同作者的前代知识图谱插件（基于 Excalidraw 画布），5 类关系（Parent/Child/Friend/Other Friends/Siblings + nextFriends），硬依赖 Dataview+Excalidraw；**内置简体中文**（24 语言，跟随界面语言），4 年+、最新版 0.2.19（2026-09-29）仍在维护，是 K-Plex 的前身，可与其共存迁移
- [Drawio](./插件研究/Drawio.md) — 嵌入/预览/编辑 draw.io 图表且完全离线（社区 id `drawio-editor`，v0.7.1 本机已装）；三种形态（` ```drawio ` 代码块 / `.drawio` 文件 / `![[…]]` 嵌入）+ 双格式 `.drawio.svg/.png`，预览内置 viewer 无 iframe 无联网；编辑仅桌面、移动仅预览；编辑器源分离线(需装 ~53MB)/在线/自定义 URL；多页支持 `#Page-2`；**v0.7.0+ 可迁移旧 Diagrams 插件（普通 `.svg` → `.drawio.svg`）**；「图片式+可编辑」框图首选，与 Excalidraw 互为替代（手绘 vs 双格式标准图）
- [StoryLine](./插件研究/StoryLine.md) — 小说策划+写作工作台（Scrivener 类），7 主视图（软木板/看板/情节网格/时间线/情节线/手稿/设定集）+ Navigator/场景详情/研究 3 侧边栏，v1.10.78，**界面全英文硬编码、无 i18n 基建，作者已 4 次拒绝**（issue #25/#196/#250/#261）；设置里的 "Default project language" 只影响字数/阅读时长/对白占比等**文本统计口径**，不影响菜单语言
- [Quick Memo](./插件研究/Quick%20Memo.md) — 无数据库的 Markdown 原生「记录/闪念/待办」捕获（类 Thino 轻量版），只读写 `YYYY-MM-DD-quick-memos.md` 专属文件；**「使用自定义日记路径」关闭后改用核心日记配置定位**（本 vault 为 `2-Areas/Journal/YYYYMMDD_dddd`），且核心格式若不含 `YYYY-MM-DD` 会导致文件写出但插件无法索引/显示
- [Media Extended](./插件研究/Media%20Extended.md) — 视频时间戳笔记插件，v4.2.7 活跃维护但 **v4 起闭源**；B 站支持 v4.2 起内置于 Web Viewer（需 main daemon，仅桌面端），**旧配套 mx-bili-plugin 已停止维护、无需安装**
- [Dataview](./插件研究/Dataview.md) — Vault 元数据索引与查询引擎（DQL/内联/JS 三种查询），**`key:: value` Inline Fields 内联字段语法的定义方**（`::` 非 Obsidian 原生），ExcaliBrain 的硬依赖；本机 0.5.68、最新 0.5.70
- [Bases](./插件研究/Bases.md) — Obsidian 核心数据表插件（`.base` 文件），file 属性体系（出链 `file.links`、入链 `file.backlinks`）与 Dataview 字段名不通用，`this` 三种指向语义，孤立文件筛选写法
- [Obsidian Git](./插件研究/Obsidian%20Git.md) — Git 同步/备份插件（社区市场名 **Git**，id `obsidian-git`，Vinzent03，MIT，v2.44.0 / 2026-11-23，minApp 1.13.0，桌面+移动，3.5M 下载；**商店要搜 Git**）；桌面=本机 git≥2.29 + simple-git，移动=isomorphic-git；默认全不自动：需开 `Auto commit-and-sync interval`（默认 0）、`Pull on startup`（默认关），`Push/Pull on commit-and-sync` 默认开，`Merge strategy` 默认 Merge；桌面 token 走 GCM/Windows 凭据管理器，移动走 Obsidian Secret Storage；坑：README 命令名与源码不一致、官方冲突页 404、移动端无 SSH/rebase/submodule、社区 scorecard Review Caution；**本库落地**=知识库已是 git 仓库且 remote 非空，勿 `Initialize a new repo`，先手动 push 现有提交再装插件开自动
- [Linter](./插件研究/Linter.md) — 笔记格式化工具，本机 v1.33.0；`yaml-timestamp` 规则把文件系统创建/修改时间写入 frontmatter（本 vault：`created`/`modified` 键、`YYYY-MM-DD HH:mm` 格式、内容变更后 1 分钟更新），`created` 即文件落盘时间（复制/导入会重置），与原文档手工记录日期可不一致；`date-created-source-of-truth` 设为 `frontmatter` 时，若文件里 `created:` 值不可解析（如 Templater 未渲染占位符 `{{date:YYYY-MM-DD}}`、带引号字符串）会报「无法解析或确定……创建日期」错误
- [Section Reader](./插件研究/Section%20Reader.md) — 按根级 `---` 分隔线把长笔记切成卡片逐段阅读，不拆文件；v0.3.1 起聚焦叠加在原生 Markdown 视图上，可选原生编辑（Templater 兼容）；仅 1 个设置项，内置中文，无默认快捷键，要求 Obsidian ≥ 1.8.7
- [Side-Notes](./插件研究/Side-Notes.md) — Tufte 式边注插件（GitHub `cparsell/sidenotes`，社区 id `side-notes`，v0.5.5 / 2026-10-06）；边注分「编号 Sidenote」与「无编号 Margin Note」两种，均可显示在左/右边距并支持边注内编辑（点击编辑、回车确认、Shift+Enter 换行）；两种书写格式（Markdown 脚注 `[^1]` 仅阅读模式 / HTML `<span>` 编辑阅读都生效且支持 PDF 导出）；动态字号、窄窗自动隐藏；原「Sidenotes」因社区重名改名 Side-Notes，灵感源自 FelixHT 同名插件
- [Journal Partner](./插件研究/Journal%20Partner.md) — 日记时间戳记录插件（id `journal-partner`，本机 v2.20.1）：在 `## Journal` 标题下写 `- HH:mm 内容` 列表项（时间戳纯文本、只读保护），侧栏快速捕获+SiliconFlow 语音转写+年度热力图；**时间戳非 frontmatter/内联字段，Dataview 不索引为日期**，关联须手写 `[[链接]]`、字段须用列表项括号语法 `[key:: value]`，汇总可用 `file.lists` 查询；**侧栏输入框是纯 textarea，补全只列文件/标签、不支持标题与块 `^` 补全**（写入路径逐字无转义，手打链接仍有效），块 ID 须先在编辑器手工生成
- [Notebook Navigator](./插件研究/Notebook%20Navigator.md) — 文件浏览器替代插件（id `notebook-navigator`，本机 v3.5.1，minApp 1.13.0，桌面+移动，React 构建）：双栏（文件夹树/标签/属性 + 文件列表）+ 固定/快捷方式/最近笔记 + 彩虹树着色 + Folder Notes + 内置日历（日记来源仅核心日记/自带配置两种模式，**不读取 Periodic Notes**）+ 手动排序写回 `sort_index` 属性；搜索装有 Omnisearch 自动委托全文检索；**语言包不内置，启动时从 GitHub Releases 下载 languages.json（校验版本+内容 id 后存 IndexedDB），失败回退英语**（2026-11-13 界面已为中文，说明本机下载已成功）；多 Vault Profile + 逐项 syncModes 跨设备同步声明；**不读 Obsidian 的「忽略文件」**（main.js 无 `userIgnoreFilters`）——标签污染须在 Profile 的 Hide folders/hideTags 单独处理，隐藏目录会连带清掉其标签树
- [Periodic Notes](./插件研究/Periodic%20Notes.md) — 周期笔记插件（id `periodic-notes`，Liam Cain，本机 v0.0.17 老版本）：day/week/month/quarter/year 各自独立 文件夹+format+template；**2026-10-26 已停用**——其 daily 配置副本与核心日记失同步（一次性迁移拷贝、无闸门）曾致双落点分裂，迁移后核心日记 format 统一为 `YYYY/MM/YYYYMMDD_dddd`（Journal 根目录实测无分裂文件），全插件扫描 9 引用方均带核心回退无硬依赖；周/月/年总结笔记配置齐全但 vault 内零文件（未用起来）；周/月/年路径指定能力可迁移至 Notebook Navigator 自带配置（注意其周令牌禁混 g 系与 W 系）
- [KnowStruct](./插件研究/KnowStruct.md) — 知识项目式的卡片/Canvas/OCR 管理（GitHub `Jackyun6/knowstruct`，id `knowstruct`，v2.9.1，minObsidian 1.7.2，PolyForm Noncommercial）；`.sccard` 卡片 + 原生 Canvas 白板（多级子白板/导图/框架容器）+ PDF 荧光笔与框选截图 + MinerU OCR；**选中文字浮出的「生成卡片」按钮为硬编码、无任何设置项可关**（`main.ts:3590` 无条件调用），可用 CSS snippet `display:none` 隐藏（workaround），等价入口为命令「将所选文本生成 Canvas 卡片」与编辑器右键菜单
- [Hearth](./插件研究/Hearth.md) — 自绘主页看板插件（id `hearth`，本机 v3.4.0，minApp 1.8.7，桌面+移动）；非"打开某笔记"而是注册 `hearth-home-view` 视图：多看板 12 列网格 + 41 种卡片（notes/planning/vault/tools/integrations/fun）+ 强搜索栏（模糊名/正文/**即时答案**：算式·货币·股价·天气·Wikipedia）+ 命令启动器；首次向导只新增看板不改全局；内置远程看板画廊 `gallery.o-uhnavy.com`；`disableExternalCalls` 一键断外网；**GitHub 本机不可达 → 星标/Changelog/最新版本无法确认，全文以本机 dist 取证**；**关键答疑**：卡片上「创建今天的笔记」按钮源码为 `executeCommandById("daily-notes")`，**硬编码委托核心日记插件**（本 vault 落点跟随核心日记 format，2026-10-26 统一迁移后为 `2-Areas/Journal/YYYY/MM/YYYYMMDD_dddd`），Hearth 无全局开关可关日记功能，只能在卡片设置里「移除卡片」/删 Quick actions 磁贴/删手机动作栏按钮（Today 卡空状态的创建按钮无独立开关）；**看板是绝对定位自由画布**（`.hearth-card{position:absolute}`，`fx/fw`=占看板宽百分比 + `fy/fh`=像素）→ 加卡片重叠是 `Hy()` 兜底落位（`x=0, y=内容底部−自身高`，本机以 108/216 两值实测证实），无自动避让；排列模式靠透明 `hearth-card-overlay`（cursor:grab）拖任意处移动 + 8 向手柄缩放 + 边界吸附辅助线；想纵向排开须先在「面板设置 → 适应页面」选「滚动」（fit 模式纵向被夹在一屏内且 `overflow:hidden`）；**Markets 卡 5 个数据源（Yahoo/腾讯/东财基金/CoinGecko/Frankfurter）但搜索只有 3 源**，腾讯 smartbox 仅在查询含汉字或纯 3–6 位数字时才查、且按整串匹配（`1A0001 上证指数`、`sh000001` 实测均 `v_hint="N"`），本机网络 Yahoo 恒 429、CoinGecko 超时；正解是搜「上证指数」或用「按输入内容添加」写 `sh000001`（纯 6 位会被 `pM()` 按首位猜成 sz），「上涨颜色」支持红涨绿跌（auto 跟随界面语言）；**Weather 卡地点识别只走 Open-Meteo geocoding，且卡片搜索调用点漏传 `language`（`uf(o,{disabled})`）→ 中文地名实测零结果，而搜索栏即时答案那条传了 `language=zh` 可用**；解法=搜英文名 `Shanghai` 或用卡片「坐标」填 `31.2222 / 121.4581` + 自定义标签；**Links/launchpad 卡 = 三种磁贴（笔记/网址/命令）**：网址永远 `window.open` 走外部浏览器、笔记走「打开方式→Links」、图标可填 Lucide id 或库内图片路径，手机动作栏与磁贴同构（也能放网址）
- [Simple mind map](./插件研究/Simple%20mind%20map.md) — 功能最全的脑图编辑器（GitHub `wanglin2/obsidian-simplemindmap`，id `simple-mind-map`，**AGPL-3.0**，255 stars，本机 0.2.10 / 最新 0.2.12（2026-10-25），minApp 1.8.3，桌面+移动，内置中文）；上游是 Vue 脑图库 simple-mind-map，bundle **6.58MB**（Vue+Element+Quill+KaTeX+SheetJS+pdf-lib+lz-string+TOAST UI）；**数据落在 `.smm.md`，事实源是 `# metadata` 段里 lz-string base64 压缩的整棵节点树 JSON**（`# textdata` 只是供全文搜索的明文副本，Dataview 读不到层级）；15 种布局 / ~30 内置主题 / 导入 md·xmind·xlsx·mm·opml·txt·json / 导出 14 种格式（导出 XMind 需另装 ExportXMind 插件）；只注册 ` ```smm ` 代码块（**不与其余两家抢 `mindmap`**），视图类型 `smm-file-preview-view`；**联网**：pkmer OAuth 登录与 VIP/Pro 门控、AI 走 `newapi.pkmer.cn`、版本检查走阿里云 OSS，另因打包的 TOAST UI 组件残留 **Google Analytics 统计代码**（插件未显式关闭，静态取证）
- [Markmind](./插件研究/Markmind.md) — 脑图+大纲+表格+PDF 标注四合一（GitHub `MarkMindCkm/obsidian-markmind`，id `obsidian-markmind`，**1.1k stars / 178 releases / 仓库未标 LICENSE**，本机 3.7.4 = 最新（2026-10-05），minApp 0.9.12 但代码无版本校验，桌面+移动但 20 条命令 `mobileOnly:!1`）；**商业插件**：README 标 30 天试用 + Catalyst $16 永久，源码 `_judgeTime()` 用自写 base-54 时间戳 `uid` + 250 天判定 + 硬编码 AES-192-CTR key 本地解密激活码（**鉴权不联网**），本机无 `activeCode`；数据落 `.md` + frontmatter `mindmap-plugin: basic|markdown|rich`（**basic/outline 为可读 Markdown，rich 为 ` ```json ` 整树**），`display-mode: outline|table` 是同文件换渲染器；视图 `mindmapview`，代码块 `mindmap`+`markmind` **受 `openCodeBlock` 门控（本机未开，故与 gogoga 当前不冲突）**；`registerMonkeyAround()` 与 gogoga 同类地补丁 `WorkspaceLeaf.prototype.setViewState`（另加 `detach`）；**PDF 标注是特色但本机未启用**（缺 `supportPDF`/`pdfjsPath`，且强依赖 PDF++ 插件），标注写 `<pdf>-annotate.md`，`obsidian://jump-to-pdf` 双向跳转；布局 14 种（UI 暴露 4）、命令 57 条；**确认不支持公式**（katex/latex 0 命中，三款里唯一）；**云调用**：OpenAI 生成脑图、百度翻译、**Grobid 公共云 `kermitt2-grobid.hf.space` 解析 PDF 结构**；`parseMindMap`/`viewerTheme`/`annotateTop·Bottom` 为**无消费点的僵尸设置项**；**使用侧取证**：`Toggle to markdown or mindmap` 只往内存 `mindmapFileModes` 记显示模式、**不改文件不写 frontmatter**（故任何普通 md 都能就地当脑图看，但重启即失），整页视图把 `appEl` 固定成正方形画布（`canvasSize`，markdown 模式强抬到 160000）故**不会按内容自适应**，嵌入/代码块形态的 `toDiv(!0)` **硬编码内联 `maxHeight:500px` 且无设置项**（覆写只能 CSS `!important` 打 `.mm-mindmap-container`），命令「自适应屏幕」`autoadaptScreen()` 算包围盒比例但 `if(100*d>100)return` → **只缩不放**
- [gogoga Mind Map](./插件研究/gogoga%20Mind%20Map.md) — XMind 风格脑图（GitHub `jackweigogoga/gogoga-mindmap`，id `gogoga-mindmap`，MIT，23 stars，本机 0.19.0 / 最新 0.20.1，minApp 1.8.7，桌面+移动，内置简中）；**数据载体是普通 `.md`**：标题+列表解析成树、脑图改动整篇 `serializeMarkdown` 重写（EditableFileView 落盘），Markdown 为唯一事实源；节点属性走行尾 Obsidian 注释 `%%blue box=2 "标题" summary=3 "文字" float x= y=%%`（**Dataview/Bases 不索引**）；4 结构 + 7 主题 + 自定义主题、`![[脑图笔记]]` 与 ` ```gogoga-mindmap `/` ```mindmap ` 块内嵌、自研 ZIP 解析导入 `.xmind`（评论/关系线/非根自由主题会丢弃并提示）、背诵模式遮 `==高亮==`、PNG(2×)/SVG 导出；**三处需留意的机制**：`patchSetViewState()` 全局改写 `WorkspaceLeaf.prototype.setViewState` 把「markdown 视图打开 `mindmap: true` 笔记」重定向到脑图（影响 Hearth/NN/QuickAdd 等入口，Markmind 也打同一处补丁，叠加行为未实测）、` ```mindmap ` 块与 Markmind 同名但**后者受 `openCodeBlock` 门控、本机未开故当前不冲突**（`claimMindmapBlock` 可关）、快捷键全为画布内部监听（无 Obsidian hotkey，设置里改不了）；README 仅给 BRAT/手动安装，**未确认进社区市场**；0.18.0~0.20.1 五个 release 全部标注 2026-10-26，属早期高频迭代
- [Quiet Outline](./插件研究/Quiet%20Outline.md) — 「安静且可检索」的大纲侧栏（id `obsidian-quiet-outline`，the_tree，本机 v0.5.21，minApp 1.7.2，桌面+移动）：不自动展开、顶部搜索+正则+隐藏未命中、标题按 Markdown 渲染/截断、彩虹线+分级字体色、拖拽标题改文档结构（默认关，会改内容）、层级切换与递归展开/折叠、复制/导出标题族、Canvas 与嵌入 md/Bases 大纲；**按路径记忆每篇笔记的滚动/光标/展开状态（`markdown-states.json`）**；⚠ **会注入历史 `cursor` 到 eState 并抢走新建笔记的标题焦点**（详见问题讨论「新建笔记光标落在正文」）；与核心大纲、floating toc 的覆盖关系见该文件的对比表——本机无可完全替代它的插件
- [ICAP Learning Agent](./插件研究/ICAP%20Learning%20Agent.md) — **无聊天面板**的学习型 agent（GitHub `EdwinZhanCN/obsidian-icap-agent`，id `icap-agent`，MIT，2026-11-04 建仓、15 天 12 个 release、2026-11-19 查询 76 stars/下载 1105，**已在社区市场**但条目带「未经人工审核」标记）：解释/回忆/检验/出题/请求块五种交互**全部内嵌在正文**，未 keep 的解释只活在 CodeMirror 装饰里（重载即失）、keep 后落成普通 Markdown（`> [!gloss]`、`> [!feedback]`、`> [!practice]`、`> [!request]` + `<!-- icap … -->` 注释，**格式契约 FORMAT.md 已到 v6**，`src/dsl/records.ts` 提供参考读器 + 夹具）；`ICAP/Activity.base` 任务笔记（`icap: task` + `icap-*` 属性，默认关）依赖核心 Bases；**一插件两后端**=桌面内嵌 Pi SDK（`mine` 模式带你的 skills/扩展/MCP/shell、可越权直接改文件）＝手机 ICAP 自研 loop 只用隔离模式（密钥存设备钥匙串，无会话缓存）；桌面需 **Node 22.18+（安装包 1.9.10+）**，`main.js` ≈13 MB；**正文第六章是完整上手手册**（安装三步、桌面/手机四条接模型路线、引导笔记五步、最小配置清单、五条日常动线、写笔记、活动、读资料、排错速查表）；坑：扫描版 PDF 无 OCR、自定义端点无 CORS 时整段返回且停止仍计费、Pi 扩展兼容问题（issue #3 已于 1.2.2 缓解）、单次请求 ttft 7–12 s（issue #4）
- [Tideline（潮线）](./插件研究/Tideline.md) — 手绘航海风八页工作台（GitHub `Qua-Drant/Tideline`，id `tideline`，MIT，2026-11-12 建仓、0.9.7 仍标 prerelease、2026-11-16 时 20 stars，**尚未进社区市场**，只手动装三件套）；`minAppVersion: 1.15.0` 且 `isDesktopOnly`（用 `loadLocalStorage`、`child_process`）；**数据全是普通 Markdown**：`FOLDERS` 写死 `日记/任务/项目/人物/目标/想法/文献/书籍/潮线/`（无设置项可改），日记只认 `日记/YYYY-MM-DD.md`，链接按文件名 `[[标题]]` 解析；任务=独立笔记 + frontmatter `status`（**不是复选框，与 Tasks 不互通**）；写回只走 `processFrontMatter`+`vault.process`，快照逐条比较只写变了的属性，CRLF 保留，删除只处理显式登记（进回收站）；重复任务完成时另建完成记录并顺延 `scheduled`、清空 `- [x]`；AI 是 **ACP 客户端**（Claude Agent/Codex/Gemini/CodeBuddy/DeepSeek/自定义，spawn 本机代理，密钥在 Obsidian 密钥库），三档权限、无「全部放行」、MCP 一律先问，代理改过文件插件不能回退；iCal 订阅只存本机（IndexedDB+ETag+60s 上限+429 退避），可选接 Zotero Integration 的导入文件夹；无遥测无版检，联网面只有 iCal 与代理；本机 Obsidian 1.15.0（`Obsidian.exe` 实测）已满足门槛，v0.9.7 已于 2026-11-15 手动装入法库（尚未起航）；**对法库数据仍错位**：日记文件名/文件夹双错位，跑起来只能另起平行体系
- [Block Editor](./插件研究/Block%20Editor.md) — Notion 风格块编辑（GitHub `MarcBolo/block-editor`，id `block-editor`，MIT，本机 v0.8.0 = 上游 main，minApp 1.13.0，**仅桌面**）：块手柄/拖拽排序/多选/18 类型互转/分栏/块颜色；**斜杠命令关键答疑**：设置「斜杠命令 · 插入类」只是 `/` 菜单条目开关，无独立命令或快捷键；行首（或仅空白/列表符/引用符后）`/` = 转换类+插入类全量，行内（`文字/图`）只给插入类；`/` 后**不能有空格或全角 `／`**（`/标题 1` 不触发，写 `/标题1` 或 `/h1`）；frontmatter/代码块/公式块/表格/未闭合 `[[`/链接/行内代码/行内数学内不触发，`C:/`、`https://` 豁免；0.8.0 行内实际出现全部 14 个插入条目（与设置文案「只给附件 4 项」不符）；**与核心 Slash commands 冲突**：本库 `core-plugins.json` 的 `slash-command: true`，两者都抢 `/`，EditorSuggest 管理器按注册顺序先命中先独占，核心插件先注册故 `/日期` 被截走且「日期」不是命令→无反应；解法=关核心「斜杠命令」（2026-12-08 用户实测关闭后 `/日期` 恢复正常），或在非空白字符后输入 `记录/日期` 走插件行内模式

## 已研究仓库

### 汇总索引
- [Obsidian 官方仓库分析（汇总）](./仓库研究/Obsidian%20官方仓库分析.md) — 11 个官方仓库分层架构、横向对比、关键信号解读，各仓库独立成文后在此汇总

### 单仓库研究
- [obsidian-sample-plugin 研究](./仓库研究/obsidian-sample-plugin%20研究.md) — 官方插件模板仓库深度分析，含目录结构、核心 API、完整开发/发布工作流
- [jsoncanvas 研究](./仓库研究/jsoncanvas%20研究.md) — Canvas 开放格式 schema，生态兼容列表，对 Canvas 类插件的约束
- [obsidian-api 研究](./仓库研究/obsidian-api%20研究.md) — TypeScript 类型声明，自动生成文档机制，与 CodeMirror/Lezer 深度集成
- [obsidian-help 研究](./仓库研究/obsidian-help%20研究.md) — 官方帮助文档源码，首次出现 Claude Skills 配置
- [obsidian-importer 研究](./仓库研究/obsidian-importer%20研究.md) — 15+ 数据源搬家工具，knap 模板语言生产落地，pnpm 技术栈
- [obsidian-developer-docs 研究](./仓库研究/obsidian-developer-docs%20研究.md) — JSDoc 自动生成 API 文档机制，与 obsidian-plugin-docs 互补
- [obsidian-maps 研究](./仓库研究/obsidian-maps%20研究.md) — Bases 地图视图插件，位置感知笔记新方向
- [obsidian-translations 研究](./仓库研究/obsidian-translations%20研究.md) — 界面文案翻译仓库，参与流程和中文现状
- [obsidian-sample-theme 研究](./仓库研究/obsidian-sample-theme%20研究.md) — 主题开发模板，与 sample-plugin 对称设计
- [obsidian-headless 研究](./仓库研究/obsidian-headless%20研究.md) — 无头 CLI 同步客户端，Dynalist 贡献，服务器/CI 场景
- [eslint-plugin-obsidianmd 研究](./仓库研究/eslint-plugin-obsidianmd%20研究.md) — 插件质量门禁，typescript-eslint projectService，内置 obsidian 类型
- [obsidian-plugin-docs 研究](./仓库研究/obsidian-plugin-docs%20研究.md) — 社区维护补充教程，Docusaurus，与官方文档对照使用 用法、完整开发/发布工作流
- [Obsidian 官方仓库深度研究](./仓库研究/Obsidian%20官方仓库深度研究.md) — 11 个官方仓库逐个详解：jsoncanvas/schema、obsidian-api 类型体系、importer 技术栈、headless CLI、eslint-plugin 规则、translations 翻译流程、sample-theme 对称设计等
- [app.json 研究](./仓库研究/app.json%20研究.md) — 用户 vault 全局配置解析：attachmentFolderPath / newFileLocation / userIgnoreFilters 等关键设置项
- [kepano-obsidian 研究](./仓库研究/kepano-obsidian%20研究.md) — Obsidian CEO 的**个人 vault 模板**（4.7k stars / MIT / 最后提交 2026-01-08），本机 clone 逐文件实读；**零社区插件**（`.obsidian` 仅 6 个 json，纯核心 Bases+Templates+Daily+zk-prefixer），三层骨架=`categories` **链接式分类**（`categories: ["[[Movies]]"]`，非 tag）+ 52 模板（`{{date}}` 烘焙进 frontmatter）+ **30 个 `.base` 集中放 `Templates/Bases/`**；21 个 `Categories/*.md` 每个只是 frontmatter + 一行 `![[X.base]]`（46 处嵌入、25 处带 `#视图名`）；六种范式含**宿主驱动视图 `list(x).contains(this)`（实测 44 处、配套 18 个「嵌 base 的模板」**，一个 base 服务 N 篇笔记，`Genre.base` 整表就是标签主页原型）、**日期索引零烘焙**（`Daily.base` 五条 `or`，用 `created.toString().contains(this.file.name)` 字符串匹配日期）、`file.hasLink(this)` 反查、formulas 派生列（`(now()-birthday).years.floor()`、`last > now() - "60d"` 证实**日期比较可用**）、cards/map 视图（`image: file.file`、`markerIcon: list(type)[0].asFile().properties.icon`）；**关键补充**：`.obsidian/types.json` 是 44 个 frontmatter 属性的类型登记表（`created/last/date… = date`）＝「Bases 把 YAML 值当日期还是字符串」的决定处；`sort` 的键 `property:` 与 `column:` 两种写法并存有效；全库 0 处 ` ```base ` 代码块与 0 处 `today()`；坐实了 [Bases 嵌入模板与日期标签筛选](./问题讨论/Bases%20嵌入模板与日期标签筛选.md) 的两项待实测并**改判其推荐口径**（动态锚定优于模板烘焙）
- [knap 研究](./仓库研究/knap%20研究.md) — Obsidian 官方 **Markdown 模板语言**（`obsidianmd/knap`，28 stars / MIT / 2026-08 建仓、0.2.x 极早期），定位类比 Jinja2 之于 Python、Mustache 之于 JS；意图统一当前分散且无逻辑的模板机制（内置 Templates 只静态替换 / Templater 强大但非官方 / clipper 模板无条件分支 / importer 各来源格式不一），**已在 `obsidian-importer` 生产落地**（`"knap": "^0.2.2"`）；下一个高概率场景是 clipper 剪藏模板，结论=持续关注但勿在关键插件里过早依赖
- [obsidian-clipper 研究](./仓库研究/obsidian-clipper%20研究.md) — 官方网页剪藏浏览器扩展（5121 stars / 701 forks / MIT / 2024-08 开源，官方仓库里**涨得最快**），核心=自定义剪藏模板（变量 `{{title}} {{url}} {{date}} {{content}} {{author}} {{tags}}`）+ 指定目标 vault 与保存路径 + 自动提取正文；与 importer 互补构成摄入链路（clipper 管日常增量、importer 管一次性搬家）；坑=需在 Obsidian 开「允许来自未验证插件的命令」才能用剪藏回调、模板暂不支持 if/else 条件逻辑

## 使用经验

- [002-如何记笔记 修订稿](./使用经验/002-如何记笔记%20修订稿.md) — **四入口版**：4 入口（问题 R / 发现 C / 经验 D / 兴趣 O）+ 1 生命周期（C→O→D→E→R）+ 1 验收器；C 是生命周期第一步、R 是问题入口与召回；保留 PARA/两行/案例/E/不做清单；**已回写 vault：`D:\OneDrive\Obsidian\法\002-如何记笔记-2026-10-28.md`（四入口版；旧 002 已移除；备份 `.qoder/002-original-backup.md`、`.qoder/002-r-first-backup.md`）**
- [文件创建与修改时间展示](./使用经验/文件创建与修改时间展示.md) — 内置时间是 `TFile.stat` 的 `ctime`/`mtime`（文件系统实时值、不写盘），不是 YAML；展示入口=文件树悬停提示（桌面，核心 `onFilePointerover`）、手机长按菜单（1.8.0+）、Bases 的 `file.ctime`/`file.mtime` 列、Dataview 查询/内联、Notebook Navigator 行内日期（本机 `showFileDate:true`、来源 mtime）；「所有属性/文件属性」侧栏只读 frontmatter，看不到内置时间；跨设备 ctime 会因复制/OneDrive 落地重置

## 问题讨论

- [新 AI 知识库设计](./问题讨论/新%20AI%20知识库设计.md) — 12-04 本地已建（commit 3584b33）：生命周期文件夹 + kepano 枢纽/Base + AI 提炼与三态归属；收件箱仅用户写入；v1.1 六条行为约束；GitHub 远程待登录
- [思维导图插件选型](./问题讨论/思维导图插件选型.md) — 本机三款（gogoga / Simple mind map / Markmind）五维对比与结论：**主用 gogoga**（唯一把 Markdown 当唯一事实源、MIT、无远程 API），护栏=关 `rememberView` 与 `claimMindmapBlock`；**Simple mind map 只作正式大图交付**（15 布局/导出 14 格式，但 `.smm.md` 是 base64 封闭格式）；**Markmind 建议降级/卸载**（招牌 PDF 标注 0 使用且依赖 PDF++、嵌入高度硬编码 500px、自适应只缩不放、无公式、30 天试用+无 LICENSE）；含 vault 实况=三款产物共 9 个文件**全在 `.trash/`**（选型未定，非用量对比）与 3 天验证清单
- [CODE + PARA 重构](./问题讨论/CODE%2BPARA%20重构.md) — 笔记记录方法诊断与新方案：**结论是不换方法**（`1-Projects` 80/80 篇活跃是最强证据），**病根是 CODE 的 D（Distill 提炼）缺失**（插件笔记 299/301 无 `description`）→ 导致 O（Organize）无法执行 → 88% 堆在 Archives → 需要时搜不到；方案=补全 CODE 并把 D 拆到 2 分钟/篇（只写「是什么 / 什么时候想用它」两行）、一次一篇；**改判：用户「一个主题一个文件夹」的习惯即原版 Resources 正解（`1-Projects/Obsidian/插件` 17 篇中 13 篇有 description=77%），保留不改，只需统一文件夹命名为主题名（类型交给 tag）**；含 PARA 原版定义（Forte 一手来源：PARA 是行动性光谱非流水线、Resources 按主题 vs Projects/Areas 按责任、P↔A 归属链）、1423 篇全库实测分布（标签规范但链接缺失：85/138 零链接；Archives 内部冷热已混：149 篇旧笔记 2026 年仍被回查）、两份手册冲突取证（000 封板令 vs 001 精简版、00-Home 三面板因 `status` 全库仅 5 篇而全空）与 7 条「不做」清单
- [记录触发模型](./问题讨论/记录触发模型.md) — 以**重复问题/场景**为单位的需求驱动记录：含**最终版一页纸（一个循环/两条线/一个验收器）**；核心是**检索判定**（没有就添加、有但不够也添加、够了就 OK），不是「第几次遇到」；并给出**问题驱动（反应式/深度）与兴趣驱动（主动/广度）两条记录线 + 输出/使用第三环**、**案例—原理—模块三层（应用优先 vs 体系优先、门槛概念）**、同/异问题落点规则、两行验收锚点、轻卡片与操作流程；对照 Forte 渐进式总结 L4、三次法则、JIT KM、DDA/PDA、检索练习，并列 10 条失效边界
- [新建笔记光标落在正文](./问题讨论/新建笔记光标落在正文.md) — 法库 Ctrl+N 新建笔记光标落正文、其他库正常：**根因是 Quiet Outline（v0.5.21）改写 `WorkspaceLeaf.prototype.setViewState`，把 `markdown-states.json` 里该文件路径的历史 `cursor`/`scroll` 注进 eState；Obsidian 编辑模式只要 eState 带 `cursor` 就强制 `focus()` 编辑器，夺走刚给内联标题的焦点**；证据= `0-Inbox/未命名.md` 有历史条目、`未命名 1.md` 无（对上「第一个失败、第二个正常」）；修法=关「保存和恢复光标位置」或清死条目；已撤回「冷启动时序竞争」的误判
- [Obsidian 代理与 VPN](./问题讨论/Obsidian%20代理与%20VPN.md) — **Obsidian 无内置代理/VPN 设置**（1.14.4 中文语言包「代理/proxy/VPN」0 命中、app.json 无相关键）；推荐**快捷方式加 `--proxy-server`** 实现进程级只让 Obsidian 走代理（Chromium 标准开关，覆盖 Web Viewer/内嵌网页/插件市场/`requestUrl`，不影响其他程序）；**`obsidian://` 启动不继承参数**（本机当前即以该方式启动）；插件侧 Global Proxy（id `global-proxy`，会话级 `session.setProxy`，v1.0.4 旧、覆盖存疑）、Market Proxy（只重写市场 GitHub 地址，非通用代理）；含会/不会走代理的请求清单、边界与验证步骤
- [Bases 嵌入模板与日期标签筛选](./问题讨论/Bases%20嵌入模板与日期标签筛选.md) — 「把 base 塞进模板按日期/tag 自动列笔记」**可行**：官方 `Create a base.md` 明确支持两种形态（` ```base ` 代码块写在笔记里 / `![[X.base#视图]]` 嵌入独立 `.base`），本机 1.14.4 asar 已注册 `base` 代码块处理器（`J7="base"`+`registerCodeBlockPostProcessor`）；日期三写法=模板烘焙 `{{date:YYYY-MM-DD}}`（推荐，可回填历史）/ `today()` 动态（只认真实今天）/ `== this.file.name`（文件名须是纯日期，本机 `YYYYMMDD_dddd` 对不上）；tag 用 `file.hasTag()` 而非 `file.tags.contains()`——源码 `tagMatches` 证实 `hasTag` 免 `#`、大小写不敏感、含嵌套子标签，另有通用模板 `file.hasTag(this.file.name)`（标题即标签）；坑=`ctime` 在 OneDrive 库≠撰写日（999 文件同落 2025-08-19）、base 无 `from` 只能 filters 收窄；附 3 项待实测
- [kepano 全中文最小库搭建](./问题讨论/kepano%20全中文最小库搭建.md) — **纯界面 + 原结构执行版**（先做后懂）：结构照示例库=独立 `.base` 文件 + 笔记里 `![[X.base]]` 嵌入；第 1-6 步跑通最小闭环（第 6 步看到表即里程碑），第 7-11 步加料，第二部分才讲原理；**不手建任何配置文件**——属性类型用「所有属性」或笔记属性区的类型图标设置（Obsidian 自动写 `.obsidian/types.json`），且必须先有属性才能设类型；**数据库用命令面板「新建数据库」创建、筛选/列/排序在数据库界面配置**（宿主驱动筛选走「高级筛选」`</>` 输入 `list(流派).contains(this)`）；日期页用 `file.ctime` 零属性维护；**Bases 只读不写：属性只能由用户/模板/Obsidian 自动写入——`开始`/`结束` 这类事件日期天然只能手填，最小库不需要**；代码块形态仅作附录备用

## 路径约束

- **只读引用路径**：`D:\OneDrive\Obsidian\法\.obsidian\plugins` — 该目录是用户的 Obsidian 插件安装目录，**仅可读取参考**，禁止写入或修改任何内容
- 研究记录文件仅写入本仓库（`C:\Users\28050050\Desktop\1\Obsidian-chajian`）

## 无额外约束

- 无构建/测试/类型检查流程
- 无约定格式化工具或代码风格
- 未来若有 `.obsidian/` 或 `opencode.json` 等配置，优先参考

## 回答规范

- 回答问题和建议必须基于实际来源（已有研究记录、官方文档、源码、插件发布页等）
- 不得凭空捏造功能、配置项、参数或行为
- 若不确定或没有确切依据，应明确说明「无法确认」而非猜测
- 引用插件功能时，优先从 `插件研究/` 目录下对应文件提取，并注明来源文件名

# StoryLine (PixeroJan/obsidian-storyline)

## 基本信息

- **作者：** Jan Sandström（GitHub: PixeroJan）
- **GitHub：** https://github.com/PixeroJan/obsidian-storyline
- **许可证：** MIT
- **Stars：** 291（Fork 42，Watchers 11）
- **插件 id：** `storyline`
- **版本：** 1.10.78（2026-09-25 发布，仓库最新 tag）
  - ⚠️ README 底部仍写 "StoryLine v1.8.4"，README 版本号已过期，以 manifest/releases 为准
- **minAppVersion：** 1.12.7
- **isDesktopOnly：** false（移动端可用，但 PDF 导出仅桌面）
- **定位：** 把 Obsidian vault 变成完整的「长篇小说策划 + 写作」工作台，对标 Scrivener
- **本地安装情况：** 未安装在 `D:\OneDrive\Obsidian\法\.obsidian\plugins`（该 vault 现有 60 个插件中无 storyline）

## 核心功能

### 视图总览（7 个主视图 + 3 个侧边栏）

| 视图 | 说明 |
| --- | --- |
| **Corkboard（软木板）** | Board 视图内的自由画布模式。文本便利贴 + 图片便利贴（可从 vault / 桌面拖入），支持 `[[wikilink]]` 说明文字、点击全屏 lightbox。便利贴存在 `Notes/`，转成场景后自动移入 `Scenes/`。位置按项目保存 |
| **Board（看板）** | Kanban 式场景卡片，按幕/章/状态分列。拖拽移动、多选批量编辑、按状态/POV/情绪/标签着色 |
| **Plotgrid（情节网格）** | 电子表格式网格，行=场景、列=情节线/主题/故事线。单元格可写富文本、染色、挂场景卡片，双击编辑；幕/章分隔带；点击行/列头跳转文件。**Auto-Note**（默认开）：往空单元格打字会自动建带 `#idea` + plotgrid 来源标签的便利贴。单元格自动显示识别到的角色/地点/Codex 彩色标签 |
| **Timeline（时间线）** | 按故事内时间排布的场景时间线，标记强度/状态/时长。支持按 POV/角色/地点/情节线分泳道 |
| **Plotlines（情节线）** | 两种模式：默认「地铁图」式 SVG 泳道（渐变连接线、幕分隔、标签胶囊、拖拽平移），或经典列表视图 |
| **Manuscript（手稿）** | Scrivener「拼贴视图」：每个场景内嵌一个 Live Preview 编辑器，按 幕→章→顺序 串成一页连续滚动。含 Plain Text / Lock Links / Focus Mode 三个开关（默认都开） |
| **Codex（设定集）** | v1.5.0 起 Characters + Locations + 任意自定义类别（道具/派系/魔法系统…）统一入口。每类独立文件夹/搜索/详情页 |
| **Navigator** | 紧凑侧边栏：搜索、5 种排序、情节线过滤（带色点和场景计数）、按幕分组折叠、置顶场景、进度条 |
| **Scene Details 侧边栏** | 独立 Inspector 面板，跟随当前编辑器文件自动切换 |
| **Research 侧边栏** | 存研究笔记/网页剪藏/图片/开放问题，支持搜索、标签过滤、类型过滤、按当前场景元数据自动推荐 |
| **Stats** | 8 个可折叠区：项目总览+目标追踪、写作冲刺计时（日/周/月进度环+连续天数）、写作历史柱状图（7/30/90/全部）、按状态/章/幕的进度分解、角色×章节覆盖热力图、Setup/Payoff 链式图、节奏与张力（对白比例、张力曲线、Pacing Coach）、文风分析（可读性、词频、重复措辞 Echo Finder、自动剧情漏洞警告） |

### 关键功能清单

- **Scrivener Import** — 导入 .scriv 项目（Scrivener 2 & 3）为新 StoryLine 项目，尽量转换场景/角色/地点/研究资料
- **自定义场景字段** — 自定义 Story Grid 职能、Truby 七大要素、beat sheet 标签等；可在 Inspector 编辑、按其分组看板、过滤、在卡片上显示徽章
- **Codex 双向变更检测** — 场景引用了被修改的设定条目时打标记
- **Codex Linking** — Inspector 里用标签胶囊输入关联，Plot Grid 同步时 Codex 类别可作列来源
- **场景配色** — 卡片自定义背景色（Board / Timeline / Navigator 右键菜单）
- **视图快照** — 保存/恢复项目级布局（软木板位置、Plot Grid 状态、场景顺序），激活时自动存，按项目存于 `System/Snapshots/`
- **场景归档** — 右键归档 → 移入 `Archive/` 并从所有视图隐藏；Board 工具栏可恢复
- **10 种非线性叙事模式** — 倒叙、预叙、平行、框架、同时、时间跳跃、梦境、神话、循环、线性
- **Beat Sheet 模板** — Save the Cat、三幕、英雄之旅、七点、故事圆环、Romancing the Beat、27 章法；模板名存进场景的 `beatsheet` YAML 字段
- **关系图 / 故事图** — 力导向关系图（6 种关系类型着色）+ 场景与角色/地点/道具的连接图（基于 `#标签` 和 `[[wikilink]]`）
- **链接扫描器** — 自动识别场景正文和实体字段里的 `[[wikilink]]`、`#标签`、纯文本姓名提及，并分类为角色/地点/Codex/其他
- **交叉引用** — 每个角色/地点/Codex 详情页的 "Referenced By" 面板，显示哪些实体和场景提到了它
- **隐藏/显示字段** — 鼠标悬停字段名点眼睛图标隐藏内置字段（数据不删除）
- **Setup / Payoff 追踪** — 关联伏笔与回收场景，未回收会警告；重命名场景时自动更新所有引用
- **剧情漏洞检测** — 6 类自动校验（时间线 / 角色 / 情节线 / Setup-Payoff / 结构 / 连续性与节奏）
- **字段模板** — 给角色/地点/场景定义可复用字段，支持 text / textarea / dropdown / 多选标签；多选选项可从 vault 文件夹拉取
- **图片画廊** — 每个角色/地点最多 10 张图，带说明、轮播、浮动 lightbox
- **系列模式（Series Mode）** — 多本书共享一份 Codex；v1.9.5 起可把单个实体「降级」为仅限某本书
- **其他源文件夹（实验）** — 指向任意 vault 文件夹，扫描所有 `.md` 并按 frontmatter 的 `type:` 路由到对应管理器
- **配色** — 16 套内置配色方案（4 Catppuccin + 12 情绪色板）；按标签着色可用 HSL 滑条微调；便利贴 6 套主题；可按项目单独保存
- **撤销/重做** — `Ctrl+Z` / `Ctrl+Shift+Z`，50 步栈
- **导出** — Markdown / JSON / CSV / HTML / PDF / DOCX，可导出大纲（元数据+统计）或全稿；DOCX 可配页面尺寸/页边距/字体/页眉样式

### 键盘快捷键

| 快捷键 | 动作 |
| --- | --- |
| `Ctrl+Shift+1–7` | 切换视图 |
| `Ctrl+Shift+N` | 快速新建场景 |
| `Ctrl+Shift+E` | 导出项目 |
| `Ctrl+Z` / `Ctrl+Shift+Z` | 撤销 / 重做 |

## 项目结构

```
StoryLine/
  My Novel.md              ← 项目文件（Markdown + YAML frontmatter）
  My Novel/
    Scenes/                ← 场景文件
    Notes/                 ← 软木板便利贴
    Archive/               ← 已归档场景
    Research/              ← 研究资料
    Codex/                 ← 设定集
      Characters/
      Locations/
      [Custom]/
    System/                ← 项目设置（JSON，自动管理）
    Exports/               ← 导出文件
```

系列项目则是 `series.json` + 系列级共享 `Codex/`，各书只有 `Scenes/` 和 `System/`。

所有文件都是标准 Markdown + YAML frontmatter，可直接在 Obsidian 里手改。

## 核心配置项

- **Settings → StoryLine → Default project language** — 新项目的默认语言（BCP-47），可选 `auto` 从正文检测
- **Settings → Custom Scene Fields** — 自定义场景字段
- **Settings → Custom Location Types** — 自定义地点类型（内置 City / Town / Wilderness 等）
- **Settings → Writing Goals** — 日/周/月字数目标（Stats 视图三个进度环）
- **Settings → Project Management** — Create Series / Add to Series / Remove / Rename book / Manage Series
- **Settings → Import** — Scrivener 导入

## ⚠️ 重要：菜单没有中文 —— 这不是配置问题

**结论：StoryLine 完全没有 UI 本地化，界面文案 100% 硬编码英文。**

### 证据

1. **仓库里没有 `langs/` 目录，也没有 `zh-cn.json` 之类的翻译文件**（已用 GitHub tree API 递归列举全仓库文件确认）
2. **没有 i18n 模块**：全仓库无 `i18n` / `translations` / `STRINGS` / `t()` 翻译函数 / `moment.locale` 调用
3. **`utils/locale.ts` 不是翻译层，是「文本分析语言表」**。文件头注释写得很清楚：
   > "Locale & i18n helpers for **word counting, reading time, dialogue, and prose analysis**"

   里面的 `PROFILES` 表是每种语言的**书写系统行为档案**（`script`、`wordsPerMinute`、`dialogueQuotes`、`sentenceTerminators`、`stopWords`、`minSignificantLength`、`supportsSyllables`），供分词、阅读时长、对白占比、停用词过滤、Flesch 可读性、PDF 换行使用。
4. **HELP.md 有 "Language Support" 一节，但说的是这个**（原文第 113–140 行）：
   > "StoryLine analyses your prose for **word counts, reading time, dialogue %, stop-words, readability and PDF line-wrapping**. From v1.10.12 these all respect the **project language**."

   也就是说设置里的 "Default project language" **只影响文本统计口径，不会把界面切成中文**。把 Obsidian 显示语言设成中文、或把项目语言设成 `zh`，菜单都还是英文。

### `zh` 代码存在 ≠ 界面中文

`SUPPORTED_STORYLINE_LOCALES` 下拉里确实有 `zh 中文 (Chinese)`，但它对应的是 `PROFILES.zh` 这条**分析档案**：`script: 'cjk'`、`charactersPerMinute: 300`、`dialogueQuotes: 中文引号`、`stopWords: 中文停用词`（于是 91 行的 `detectLocaleFromText` / `Cjk_kA 范围` / 191 行的 `hasCjkCharacters` 才有存在的意义）。

同理，Obsidian 官方界面翻译走的是 [obsidian-translations 仓库](./仓库研究/obsidian-translations%20研究.md)，那是 Obsidian 官方字符串，**社区插件不受其管辖**，StoryLine 的英文文案不会因为装了官方中文包而变中文。

### 作者已 4 次明确拒绝 i18n

仓库 issue 记录（全部 closed）：

| Issue | 时间 | 作者回复要点 |
| --- | --- | --- |
| **#25** "Boss, please make a Chinese version" | 2026-03-23 | "I don't have any current plans of making multi language support… Later maybe, but no promises." |
| **#196** "Obsidian in other languages" | 2026-07-01 | "Almost everything would need a remake. Since I am a single developer I do not wish to get stuck in fixing bugs for this, so… it won't happen anytime soon. Sorry." |
| **#250** "i18n implementation for the storyline gui" | 2026-08-09 | "I don't want to be stuck with fixing bugs for translations. Different languages take up different amount of space…"（PR 作者估算需外置 1000–1200 条文案） |
| **#261** "Feature Request: Add multilingual support" | 2026-09-03 | "Multilingual support is not planned. It would require a big rewrite that I'm not prepared to do at the moment." |

其他相关但非 i18n 的：`#144` 简化翻译流程、`#187` Codex 导出 + i18n、`#138` CJK 字数统计、`#240` 字数设置不作用于 Manuscript 视图。

### 实际可行的应对方式

1. **接受英文界面** — 该插件 UI 密度高、术语专有（plotline / setup-payoff / beatsheet），中英混用反而是当前最省事的方案
2. **用 Obsidian 自带的界面语言设置** — 只翻译 Obsidian 官方 UI（设置、命令面板、菜单骨架），StoryLine 自己的按钮/标签仍是英文
3. **自己汉化 `main.js`（不建议）** — 产物是 3 MB 的 esbuild bundle，文案散落其中、无 key、无对照表；每次插件更新即失效，且作者明确说过不想维护翻译 bug
4. **给上游提 PR 做 i18n 基建（不附翻译）** — issue #250 里作者对「只做 i18n 框架、由社区自行提供翻译」的回答是 "Not anytime soon at least"，短期不现实

## 注意事项

- **系列模式有硬前置条件**：创建/加入系列前必须打开 `Settings → Files & Links → Automatically update internal links`，否则文件搬迁会打断 `[[wikilink]]`，StoryLine 会直接阻止操作
- **README 版本号过期**（写 1.8.4，实际 1.10.78），功能清单以 README + `HELP.md` 为准，版本以 releases 为准
- **PDF 导出仅桌面端**；DOCX 和 HTML 导出移动端可用
- **Scrivener 导入结果不保证完整**，官方明确提示 "Results may vary — review imported data carefully"
- **`Scenes/` 与 `Notes/` 分离**：软木板便利贴放 `Notes/`，只有转成场景才移入 `Scenes/`，避免草稿污染场景目录
- **重命名场景会级联更新** setup/payoff 引用，但与其他插件的联动需自行验证
- 软木板位置、Plot Grid 状态等布局按项目存于 `System/`，跨设备同步依赖 vault 同步工具

## 联动关系

- **[Advanced Rename and Delete Handler](./Advanced%20Rename%20and%20Delete%20Handler.md)** — StoryLine 内部自带 `CascadeRenameService` 处理场景重命名和 setup/payoff 引用更新，与该插件的 vault 级重命名链路职责重叠；若两者同时开启，需实测是否会重复触发链接更新
- **[obsidian-translations](./仓库研究/obsidian-translations%20研究.md)** — 仅覆盖 Obsidian 官方 UI 字符串，**不覆盖** StoryLine 自身文案，是「菜单没有中文」问题的常见误解来源
- **[Backlink Cache](./Backlink%20Cache.md)** — StoryLine 的 Story Graph / Link Scanner / Referenced By 依赖 `[[wikilink]]` 与标签解析，大 vault 下该插件的 `getBacklinksForFile()` 缓存理论上可加速，但 StoryLine 是否走官方 API 需实测（本次未验证）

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

### Settings 全量默认值（HELP.md 第 1781–1805 行）

| Setting | 说明 | 默认 |
| --- | --- | --- |
| StoryLine Root | 所有项目的根文件夹 | `StoryLine` |
| Default Status | 新场景默认状态 | `idea` |
| Auto-generate Sequence | 自动编号新场景 | On |
| Default Target Word Count | 单场景字数目标 | `800` |
| Daily Word Goal | 每日目标 | `1000` |
| Weekly Word Goal | 每周目标 | `7000` |
| Monthly Word Goal | 每月目标 | `30000` |
| Project Word Goal | 整项目目标 | `80000` |
| Custom Location Types | 自定义地点类型 | — |
| Default View | 打开时默认视图 | `Board` |
| Color Coding | 卡片着色维度 | `status` |
| Color Scheme | 16 套配色 | `mocha` |
| Show Word Counts | 卡片显示字数 | On |
| Compact Card View | 紧凑卡片 | Off |
| Formatting Toolbar | 场景编辑器格式工具栏 | On |
| Plot Hole Detection | 启用 Validator 引擎 | On |
| Scene Templates | 自定义场景模板 | — |
| Additional Source Folders | 额外扫描文件夹（实验） | None |

## 上手指南

### 第 0 步（推荐）：先用官方示例项目试手，别急着建空项目

仓库根目录提供 **[`Sample Project.zip`](https://github.com/PixeroJan/obsidian-storyline/raw/main/Sample%20Project.zip)**（约 55 KB），已实测解压后包含一个完整可用的项目 **The Vanishing Tide**（悬疑/剧情，3 幕 9 章）：

- **12 个场景**：`Scenes/01-01 The Crossing.md` … `03-12 The Aftermath.md`，分布在 `Scenes/`、`Scenes/Act 2/`、`Scenes/Act 3/`
- **6 个角色**：`Codex/Characters/`（Emma Hartwell、Jack Mercer、Eleanor Hartwell、Thomas Hartwell、Maggie Shaw、Howard Blackwood）
- **6 个地点**：`Codex/Locations/`（The Harbor、The Lighthouse、Blackwood Manor 等）
- 便利贴 `Notes/`、以及 `System/` 下的 7 个 json（arcs / board / characters / plotgrid / plotlines / stats / timeline）
- 场景 frontmatter 完整展示了 `act` / `chapter` / `sequence` / `pov` / `characters` / `location` / `status` / `intensity` / `tags` / `payoff_scenes` / `wordcount` / `target_wordcount` / `notes` 的写法
- 角色 frontmatter 演示了 `custom:` 自定义字段块（`occupation` / `backstory` / `fear` / `theme_song` / `props` / `locations` 等）如何扩展

**用法**：解压后把 `Sample Project/` 文件夹整个放进 vault 的 `StoryLine/` 根目录下（zip 顶层就是 `Sample Project/`，内部含 `Sample Project.md` + `Sample Project/`，正好符合项目结构），然后 `Ctrl+P` → **Open/Switch StoryLine Project** → 选 "Sample Project"。

⚠️ 实测该 zip 里**同时存在** `Codex/Characters/`+`Codex/Locations/` 和顶层的 `Characters/`+`Locations/`（内容重复，是旧版布局的遗留）。HELP.md 第 1971 行说 StoryLine 会自动识别旧的顶层布局，**若发现角色/地点重复出现，删掉顶层的 `Characters/` 和 `Locations/` 即可**。

### 第 1 步：创建自己的项目

1. 左侧边栏点 StoryLine 的 ribbon 图标（或 `Ctrl+P`）
2. 命令面板 → **StoryLine: Create New Project** → 输入标题
3. 自动生成结构：
   ```
   StoryLine/
     My Novel.md          ← 项目文件
     My Novel/
       Scenes/
       Codex/Characters/
       Codex/Locations/
   ```

### 第 2 步：中文创作者必改的设置（关键）

默认设置是按英文小说设计的，**不改的话字数统计会严重失真**：

| 设置 | 改成 | 原因 |
| --- | --- | --- |
| **Settings → Default project language** | `zh`（或 `auto`） | 改字数分词口径：中文走 `Intl.Segmenter` 而非空格分词；阅读时长改用「每分钟 300 字」而非「250 词」；对白占比识别中文引号；PDF 导出不在汉字间插空格。**注意：这只影响统计口径，不影响界面语言** |
| **Settings → Scene Cards → Count unit for scene lengths** | `Characters` | v1.10.31+ 新增，HELP 原文点名 "Handy for prose writers who track length in characters (e.g. Russian, **Chinese**, Japanese)"。默认 Words 对中文无意义 |
| **Default Target Word Count** | 按中文场景实际长度调 | 默认 `800` 是英文场景的量级，中文单场景常在 2000–3000 字 |
| **Daily / Weekly / Monthly Word Goal** | 按自己的实际产能调 | 默认 `1000 / 7000 / 30000` 是英文口径 |
| **Exclude `%%comments%%` from wordcount** | 保持 On（默认） | 排除 Obsidian 注释块，作者备注不会算进正文 |
| **Flesch 可读性** | 预期会显示 N/A | 官方明确只为英文调校，中文仍会给出句长和词长均值 |

**按项目单独设置语言**：打开项目文件 `My Novel.md`，frontmatter 加一行
```yaml
language: zh
```

### 第 3 步：推荐的前期搭建顺序

官方 Tips & Workflow（第 1977–1995 行）的顺序：

1. **先从 Board 视图起步** —— 把想法建成场景卡片，再逐步列大纲、写正文
2. **先定幕和章** —— 用 Board 工具栏添加空的 act/chapter 列，「空列本身就是结构漏洞的提示」
3. **套用 beat sheet 模板** —— Save the Cat / 三幕 / 英雄之旅 instantly 搭出骨架，模板名写进场景的 `beatsheet` 字段
4. **用 tags 当情节线** —— 打 `romance`、`mystery`、`character-arc` 这类标签，Plotlines 视图会按标签聚合；给标签分配颜色后一眼可辨
5. **尽早设 POV 和角色** —— Characters 视图和关系图在有元数据后才有用
6. **用 intensity 字段（-10 ~ +10）** 规划情绪曲线，Stats 会画成张力曲线
7. **非线性故事用 timeline_mode** —— 标 flashback / dream / parallel 等，能压掉误报的剧情漏洞警告并加视觉徽章
8. **定期看 Stats** —— 剧情漏洞检测和节奏分析能在结构成型期就发现问题
9. **存过滤预设** —— 如「Act 1 only」「未完成场景」「Emma 的 POV」
10. **大改之前存快照** —— View Snapshots（时钟图标）存的是布局，Scene Snapshots 存的是场景内容

### 第 4 步：已有笔记/设定如何迁入

- **单个 md → 场景**：命令面板 **Convert note to scene**，或文件管理器右键 → **StoryLine: Convert to scene**。会自动补 frontmatter（`type: scene`、`status: idea`、`created`）、分配下一个 sequence 序号、移入 `Scenes/`（若笔记已声明幕则移入 `Scenes/Act N/`）、刷新所有视图。已是场景的文件会被跳过，可安全对任意文件运行
- **已有角色/地点/世界观设定批量转换**：仓库根目录提供 **[`StoryLine-Conversion-Template.md`](https://raw.githubusercontent.com/PixeroJan/obsidian-storyline/main/StoryLine-Conversion-Template.md)** 和 `StoryLine-Scene-Conversion-Template.md`。这是给 AI 用的「AI 转换模板」——把模板 + 你现有的设定资料一起喂给 AI，让它按 StoryLine 的确切 YAML 字段名（camelCase）批量产出 `.md` 文件。模板里含角色/地点/世界三套完整字段表 + 关系（relations）的 8 个 category 和全部 type 枚举
- **Scrivener 用户**：Settings → Import 或命令面板，导入 `.scriv`（Scrivener 2 & 3）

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

- **别手动删项目文件夹**：StoryLine 是靠扫描 vault 里 `type: storyline` 的 md 文件发现项目的。直接在文件管理器里删文件夹，md 文件可能残留在 `.trash/` 或被同步插件还原，导致项目「复活」。必须用命令面板的 **Delete Current StoryLine Project**（会走 Obsidian API 移入回收站并重新扫描）
- **系列模式有硬前置条件**：创建/加入系列前必须打开 `Settings → Files & Links → Automatically update internal links`，否则文件搬迁会打断 `[[wikilink]]`，StoryLine 会直接阻止操作
- **README 版本号过期**（写 1.8.4，实际 1.10.78），功能清单以 README + `HELP.md` 为准，版本以 releases 为准
- **PDF 导出仅桌面端**；DOCX 和 HTML 导出移动端可用
- **Scrivener 导入结果不保证完整**，官方明确提示 "Results may vary — review imported data carefully"
- **`Scenes/` 与 `Notes/` 分离**：软木板便利贴放 `Notes/`，只有转成场景才移入 `Scenes/`，避免草稿污染场景目录
- **重命名场景会级联更新** setup/payoff 引用，但与其他插件的联动需自行验证
- **软木板位置、Plot Grid 状态等布局按项目存于 `System/`**，跨设备同步依赖 vault 同步工具
- **v1.9.6 起场景引用默认写成 `[[wikilink]]`**（`pov` / `location` / `characters` / `setup_scenes` / `payoff_scenes`），改名角色/场景会自动跟随；纯文本值仍兼容。可在 `Settings → Write scene references as wikilinks` 关闭

## 联动关系

- **[Advanced Rename and Delete Handler](./Advanced%20Rename%20and%20Delete%20Handler.md)** — StoryLine 内部自带 `CascadeRenameService` 处理场景重命名和 setup/payoff 引用更新，与该插件的 vault 级重命名链路职责重叠；若两者同时开启，需实测是否会重复触发链接更新
- **[obsidian-translations](./仓库研究/obsidian-translations%20研究.md)** — 仅覆盖 Obsidian 官方 UI 字符串，**不覆盖** StoryLine 自身文案，是「菜单没有中文」问题的常见误解来源
- **[Backlink Cache](./Backlink%20Cache.md)** — StoryLine 的 Story Graph / Link Scanner / Referenced By 依赖 `[[wikilink]]` 与标签解析，大 vault 下该插件的 `getBacklinksForFile()` 缓存理论上可加速，但 StoryLine 是否走官方 API 需实测（本次未验证）

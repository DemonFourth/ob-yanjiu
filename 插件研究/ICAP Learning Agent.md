# ICAP Learning Agent（`icap-agent`）

> 插件 ID：`icap-agent`　仓库：[EdwinZhanCN/obsidian-icap-agent](https://github.com/EdwinZhanCN/obsidian-icap-agent)（MIT）
> 名称来源：ICAP 学习框架（Chi & Wylie, 2014）——从 **P**assive → **A**ctive → **C**onstructive → **I**nteractive，投入越深学得越扎实
> 版本：**1.2.2**（2026-11-11 发布，main.js 12,664,919 B）；`minAppVersion: 1.11.4`，`isDesktopOnly: false`（桌面 + iPhone/iPad/Android）
> 作者：manifest 写 `zhanzihao`；社区目录作者栏写 `parapple`；GitHub 账号 `EdwinZhanCN`（同一人，名字三处不一致）
> 状态（2026-11-19 查询）：**2026-11-04 建仓**，15 天 12 个 release、76 stars / 4 forks / 1 open issue；main 分支 2026-11-19 仍在推送（有未发布提交）
> 社区市场：**已在册**（`community-plugins.json` 有 `icap-agent`），但条目描述自动带「This plugin has not been manually reviewed by Obsidian staff.」（2026 年该标记已在 7988/10570 条中普遍存在，非本插件特有）；下载统计 **1105 次**，其中 1.2.2 占 768
> 本机状态：**未安装**（法库 `.obsidian/plugins` 只有 `realclaudian`）
> 定位：**没有聊天面板**的学习型 agent——解释、提问、反馈、请求全部出现在你正在读的那篇笔记正文里，留下来的都是普通 Markdown

> 取证方式：GitHub 直连可取。全文依据 `README.md` / `README.zh-CN.md` / `DESIGN.md` / `FORMAT.md` / `AGENTS.md`（仓库内开发文档）、`manifest.json`、`package.json`、`src/settings/settings.ts`、`src/main.ts`、**作者官方中文文档站 `icap-site` 的 `start/` `learn/` `settings/` `reference/` 全部页面**、GitHub Releases API、Issues API、Obsidian 官方 `community-plugins.json` 与 `community-plugin-stats.json`（均 2026-11-19）。下文路径均指仓库相对路径。

---

## 一、核心主张：把 AI 放进笔记，而不是放进侧边栏

DESIGN.md 开篇给的两条链路，是理解这个插件的钥匙：

- 主流 AI 笔记工具：`学习者 → 聊天面板 → 生成的答案 → 复制进笔记`
- ICAP：`学习者 ↔ Markdown 笔记 ↔ agent 运行时`

笔记同时是 agent 的工作区、输出物和界面。设计文档明确否掉了三个替代方案：

| 方案 | 否掉的理由 |
| --- | --- |
| 边注（margin notes） | 窄栏里没有稳定空间，在窄列里写答案会惩罚「建构」这件事 |
| 评论线程（comment threads） | 实质是伪装的聊天面板，学到的东西留在线程里 |
| 独立学习模式 | 回忆更诚实，但把人带离了文档 |

代价是「插入内容会把正文往下推」。ICAP 的解法：解释默认短且**临时**（不 keep 不入文件）、按需展开、用动效让页面平滑让位。

对 ICAP 四个模态，界面「该让什么变便宜 / 绝不能让什么变便宜」写成了硬约束：

| 模态 | 学习者在做 | 界面让什么变便宜 | 界面**绝不能**让什么变便宜 |
| --- | --- | --- | --- |
| Passive 被动 | 阅读 | 跨过一个卡住的概念而不离开本段 | 用 AI 文字替代阅读 |
| Active 主动 | 选择、保留、重排 | 决定**什么**留在笔记里 | 自动保存一切 |
| Constructive 建构 | 凭记忆产出解释 | 用自己的话写，且不许偷看 | 让 agent 替你改写答案 |
| Interactive 互动 | 来回推理 | 回答追问并修订 | 滑向开放式闲聊 |

由此推出两条贯穿全插件的表现规则：**「两个声音同页」**（agent 文字与学习者文字明显可辨但共用一栏，这是 Constructive 与 Passive 的区别所在），以及 **「keep 本身是学习行为」**（agent 产出在保留前全是临时态）。

---

## 二、五种入口 → 笔记里写成什么

| 入口 | 触发 | agent 产出位置 | 保留（keep）后写进文件的内容 |
| --- | --- | --- | --- |
| **释义 Explain** | 选中词/段后停顿出现墨点；或命令、右键菜单、快捷键 | 段落下方打开 `gloss · 术语`，流式写入 | `<!-- icap gloss … -->` + `> [!gloss] 术语` callout |
| **回忆 Recall** | 按节「凭记忆复述」 | 原位插入问题 + **整篇笔记模糊（veil）**，一键揭开 | 学习者的最终原文段落 + `<!-- icap recall … -->` + `> [!feedback]` callout |
| **检验 Check** | 对已写好的段落「检查我写的内容」 | 该段**正下方**给反馈 | 只有 callout（被检查的段落本来就在文件里） |
| **出题 Quiz** | 对一节 / 整篇「检验我的理解」 | 一次一题：单选/多选/自由文本/确认 | `<!-- icap quiz … -->` + `> [!practice]` callout，逐题带判定 |
| **请求块 Request** | 笔记任意位置「在这里向 Agent 提问」 | 块内显示阶段、回复、触碰的文件 | `> [!request] topic` 记录（请求、回复、文件链接） |

固定入口之外还有三条「让 agent 写笔记」的命令：新建概念笔记、收集本篇关键概念、写对比笔记——**新建直接建并列入活动；改已有笔记必须以 diff 形式提议，你采纳后才写**。

解释之后的追问按钮：`keep in note` / *deeper* / *example* / *plainer* / *compare…* / *dismiss*。`deeper`、`plainer` 会作为**弱隐式反馈**被读回来校准讲解深度（写在 callout 里的 `**Plainly.**` / `**Deeper.**` 小节 + `depth=` 字段）。

### 请求块里的小语言

- `[[` 或 `@` 指向文件：插入的是普通 wikilink；agent 拿到的是**解析后的路径而非内容**，自己用工具去读。keep 之后这些链接成为真实出链，图谱里能看出某份学习计划参考了哪些资料。
- `/` 调命令：你自己的 Pi skills、prompt 模板、扩展命令，加上 ICAP 运行时命令 `/model`、`/thinking`（只作用于本块）、`/compact`。**斜杠只在请求块里有效**——在回忆/检验/出题里，你打的字是答案，开头的 `/` 就是普通字符。
- 你的 Pi 扩展弹的对话框（确认、选择）会变成块里的问题，在文档里回答。

---

## 三、写进笔记的格式（FORMAT.md，**格式版本 6，2026-11-11**）

这一节是全篇最值得记住的部分：它是 ICAP 与「任何读这个库的工具」之间的契约，且**不依赖插件 data.json**。

### 3.1 来源标记（谁写的）

| 标记 | 含义 |
| --- | --- |
| 笔记属性 `generated-by: icap-agent`（旧 `icpa-agent`） | 该笔记由 agent 创建（`create_note`）。**它的文字不算学习者会什么的证据**；可在设置里关掉此标记 |
| `> [!gloss] 术语` | agent 给出、被学习者保留的解释。属于 agent 文字，不是理解证据 |
| `> [!request] 主题` | 请求记录。`**Request:**` 行是学习者的话，回复是 agent 的 |
| 其他一切 | 学习者的写作（除非在以上 callout 内） |

### 3.2 活动块（live block）

进行中的回忆/检验/出题/提问/请求，是一个 `icap-ask` 围栏（旧 `icpa-ask` 仍读、不再写）：

```icap-ask
id: q7f3a2
kind: recall
---
用自己的话解释 RAII。
```

- 头部是 `key: value` 行，`id` 与 `kind` 必填；`kind` ∈ `recall | check | quiz | agent | request`
- `authored: yes` 表示**人手写**的块（指南里就用这个），正文是第一道题，选项写成 `- [ ] 选项`，多选加 `choose: many`
- **活动状态不在文件里**（在插件数据里）。第三方工具应把 live block 当作「进行中」并**什么都不读**

### 3.3 保留后的三种证据记录

```markdown
RAII 把资源的生命周期绑到对象生命周期上，因此析构函数负责释放。

<!-- icap recall id=q7f3a2 date=2026-11-06 verdict=holds topic="RAII" -->
> [!feedback] RAII · 2026-11-06 · ✓
> 对了。一个缺口：……
```

- **recall**：学习者的最终原文段落紧挨在注释上方；多段时注释里带 `paragraphs=N`
- **check**：「被检查的段落」上方已在文件里，记录只是紧跟其后的 callout（靠**相邻**配对）
- **quiz**：整场只有一个 `> [!practice]` callout，注释里带 `holds=N partly=N reconsider=N`
- 判定用字形而非红绿：`✓ holds` / `≈ partly` / `? reconsider`（`?` 存为 `reconsider`），错误被框成「再看一眼」

注释语法：

```
<!-- icap <kind> id=<块 id> date=YYYY-MM-DD [verdict=…] [holds=… partly=… reconsider=…] [depth=…] [paragraphs=N] [topic="…"] -->
```

| 键 | 出现于 | 含义 |
| --- | --- | --- |
| `id` / `date` | 全部 | 块 id；保留当天的本地日期 |
| `verdict` | recall、check | `holds` / `partly` / `reconsider`，agent 没给就缺席 |
| `holds` / `partly` / `reconsider` | quiz | 各判定题数 |
| `topic` | 全部（格式 2 起） | 记录讲的是什么：选中的文字 → 所在小节标题 → 笔记名；gloss 是完整术语。**由插件写，绝不由 LLM 写** |
| `paragraphs` | recall 多段时 | 上方几段属于学习者答案 |
| `depth` | gloss | 逗号分隔的追问：`plainer`（Plainly.）、`deeper`（Deeper.） |

标题里重复 `date` 与判定字形，**标题与注释冲突时以注释为准**（标题是给人看的，可随手改）。写入方转义所有 `>`，避免出现提前闭合的 `-->`；值都在一行内。`<!-- icap … -->` 这行在阅读视图与实时预览里默认隐藏（1.1.2 起，光标/选区碰到那行时除外）。

### 3.4 任务笔记（格式 4 起，默认关闭）

打开「把任务记录成笔记」后，**真正干了活**的请求块与造笔记任务会各得一篇任务笔记，放在 `ICAP/Tasks/`（文件夹可设），并生成一次 `ICAP/Activity.base`：

```yaml
---
icap: task
icap-id: bq9ze7nt9zr
icap-status: done
icap-source: ["[[Contracts/Acme MSA]]"]
icap-changed: ["[[Learning/Renewal terms]]"]
icap-started: 2026-11-10T14:02:10
icap-ended: 2026-11-10T14:06:48
icap-cost: 0.0421
icap-tokens: 18452
icap-cache: 83
icap-model: anthropic/claude-sonnet-4-5
---
```

- 靠 `icap: task` 属性识别（不是靠位置），移动/改名后仍能找回
- 状态：`running` / `needs-you` / `review` / `done` / `failed` / `cancelled`（`draft`、`queued` 预留未用）
- **什么算「一个任务」**：agent 用过工具、碰过文件、反问过你，或对话超过一轮 → 记任务笔记；「这是什么意思」一问一答**不记**；解释、回忆、检验、出题**永不记**
- 费用：订阅登录不按 token 计费，数字是「同样的用量按列表价要多少」；算不出就写 `icap-cost: unknown`，**绝不写 0 假装是价格**。汇总按每条 assistant 消息累加，不读会话总数（避免恢复会话时重复计）
- Base 表达式里带连字符的属性要写 `note["icap-status"]`（裸写 `icap-status` 会被当成减法）；作为列/分组/显示名键时写 `note.icap-status`
- `Activity.base` 只生成一次，之后归你；**唯一例外**：格式 4 生成的旧 base 会被补上 `icap-activity` 视图作为第一个视图
- 没装 Bases 核心插件时，状态栏标记展开成插件自己的台账（每条任务一行过去式 + 状态 + 每个被创建/修改/删除/改名的文件链接）

### 3.5 其它两种载体

- **交互式图示**：` ```icap-ui ` 围栏内是 HTML 片段（内联 CSS/JS）。iframe 只给 `sandbox="allow-scripts"`（**无** `allow-same-origin`），CSP `default-src 'none'`——碰不到笔记、Obsidian、Node、存储，也不能联网。**只有两个动作**：`icap.ask(text)`、`icap.open("Note")`，且必须学习者先点过图示才会生效（图示不可能在加载或定时器里偷花 token）
- **文档缓存**（不在任何笔记里，位于插件自己的文件夹 `docs/`）：`index.json` + `<sha256>/tree.json` + `<sha256>/text.json.gz`。unit 是页（PDF）或节（EPUB/Word），结构来源 `bookmarks | nav | headings | detected | pages | unreadable`。按**文件字节哈希**做键，改名/复制会复用条目；删掉只是要重新解析

### 3.6 给第三方读者的接口

`src/dsl/records.ts` 的 `readRecords` 是**参考实现**，`test/fixtures/format/` 里有「每种格式的示例笔记 + 必须读出的 JSON」成对夹具，别的工具可以拿同一套夹具测自己。**未知的 callout 类型、未知键、未知 `kind:` 一律忽略**；新增键/类型算加性变更，删/改/换义才升版本号。

---

## 四、设置项（源码 `DEFAULT_SETTINGS`，25 个键）

| 键 | 默认 | 设置页文案（中文） | 备注 |
| --- | --- | --- | --- |
| `agentConfig` | `mine` | Agent 配置：你的 Pi 配置 + ICAP / 仅 ICAP（隔离） | `mine` = 带你的 skills/扩展/MCP/shell；`isolated` = 只读工具 + 库与授权文件夹 |
| `model` | `""` | 模型 | 桌面端；「Pi 默认」跟随 Pi 设置 |
| `thinking` | `low` | 思考 | 文案：更高更慢，解释很少需要超过 low |
| `background` | `""` | 你的背景 | 讲解只基于这里 + 笔记里的东西 |
| `preferences` | `""` | 你希望怎么学 | 语言、风格、深度，每个任务都遵守 |
| `notesFolder` | `""`（=agent 自己选） | 新笔记文件夹 | 留空时 agent 依 `AGENTS.md` 与相关笔记位置决定 |
| `markGenerated` | `true` | 标记 agent 创建的笔记 | 写 `generated-by: icap-agent` |
| `externalFolders` | `[]` | 库以外的文件夹 | 允许 agent 额外读的绝对路径，一行一个 |
| `selectionMark` | `true` | 选区标记 | 选中文本旁显示「解释 · 检查」 |
| `style` | `icap` | ICAP 样式 | 关闭后墨色改用主题强调色、保留的 callout 用主题自带外观 |
| `veilByDefault` | `true` | 回忆时模糊笔记 | |
| `maxConcurrent` | `3` | 并行任务 | |
| `rememberContext` | `true` | 记住请求的上下文 | 追问沿用 agent 会话而不是从块重放 |
| `visuals` | `auto` | 交互式图示 | `auto`=When it helps / 仅我要求时 / 从不 |
| `prepareDocuments` | `true` | 提前准备文档 | 本机后台索引库里的 PDF/EPUB/Word |
| `documentSummaries` | `false` | 分节摘要 | 唯一要花模型钱的文档处理，默认关 |
| `guideCreated` | `false` | — | 首次安装建「用 ICAP 学习」指南笔记 |
| `mobileModel` | `""` | 手机上的模型 | 与桌面各自独立（各设备密钥不同） |
| `mobileSecrets` | `{}` | — | 手机端只存密钥引用，真密钥在设备钥匙串 |
| `mobileEndpoints` | `[]` | 添加端点… | 手机端自定义端点定义 |
| `homeFolder` | `ICAP` | ICAP 文件夹 | 放 `Activity.base` 与 `Tasks/` |
| `taskNotes` | `off` | 把任务记录成笔记 | 默认关；「已经在用 `Activity.base` 的库」保持开 |
| `activityBaseMade` / `activityViewAdded` / `taskNotesMigrated` | `false` | — | 一次性生成/迁移标记 |

设置页按 Obsidian 自己的标签页风格分组，最后一组是「高级」；**某个后端做不到的能力直接不显示**（不是灰掉、不是假装）。本机法库的 Obsidian 是 1.15.0，满足 `minAppVersion 1.11.4`。

---

## 五、命令（`src/main.ts` 注册 12 条，全部带图标以便上移动工具栏）

| 命令 | 中文 |
| --- | --- |
| Ask the agent here | 在这里向 Agent 提问 |
| Explain selection in context | 在上下文中解释选中内容 |
| Recall from memory (this section) | 凭记忆复述（本节） |
| Check what I wrote (selection or paragraph) | 检查我写的内容（选中内容或段落） |
| Check my understanding of this section | 检验我对本节的理解 |
| Check my understanding of this note | 检验我对整篇笔记的理解 |
| Create a concept note from selection | 用选中内容新建概念笔记 |
| Collect key concepts of this note into notes | 把本笔记的关键概念整理成笔记 |
| Write a comparison note… | 写一篇对比笔记… |
| Move into the nearest explanation or question | 进入最近的解释或问题 |
| Show activity | 显示活动 |
| Rebuild task notes from recent activity | 从最近的活动重建任务笔记 |
| Open the guide | 打开指南 |
| This vault's conventions (AGENTS.md) | 这个库的约定（AGENTS.md） |

指南笔记（首次安装自动创建并打开）的 2–4 步是 `authored: yes` 的 `icap-ask` 块，谁都能手写进自己的笔记；「重新开始」原地重置块，「keep」把它变成学习者的普通 Markdown。

> **没有默认快捷键**。所有入口都在命令面板里（搜「ICAP」），可以在 设置 → 快捷键 自己绑。块内提交/发送统一是 **Mod+Enter**（macOS 是 ⌘↵，其他地方 Ctrl↵）。编辑器命令**只在实时预览/源码模式可用**，阅读视图不可用；手机要把这些命令加进移动工具栏。

---

## 六、怎么用：从安装到日常（作者文档 + 源码核对）

### 6.1 安装

1. 设置 → 第三方插件 → 关掉安全模式 → **浏览** → 搜 **ICAP Learning Agent** → 安装 → **启用**
2. 启用后插件**自动创建并打开**引导笔记《用 ICAP 学习》
3. 手动装（用不了市场时）：把 `main.js` / `manifest.json` / `styles.css` 放进 `<库>/.obsidian/plugins/icap-agent/` 再启用
4. 从旧 ICPA（`icpa-agent`）升上来：首次启动自动复制旧设置，之后删掉旧插件

### 6.2 接模型（**唯一必须做的配置**）

| 路线 | 步骤 | 凭证落在哪 |
| --- | --- | --- |
| 桌面 · 订阅登录 | 设置 → ICAP Learning Agent → **模型服务商 → 登录…** → 选服务商 → 账号登录（Claude Pro/Max、ChatGPT、GitHub Copilot…） | Pi 的 `~/.pi/agent/auth.json`（与 Pi CLI 共用；ICAP 不另存副本） |
| 桌面 · API Key | 同上，登录对话框里直接粘 Key | 同上 |
| 桌面 · shell 里已 export 的 Key | 重启 Obsidian 让它读到（Dock 启动的 Obsidian 缺这些变量，ICAP 会跑一次登录 shell 补齐）→ 点设置顶部那行的 **↻** | 环境变量 |
| 桌面 · 自定义端点 | **模型服务商 → 自定义端点…**：名称 / Base URL / Key / 模型 ID（Ollama、LM Studio、vLLM、中转站、任何 OpenAI 兼容） | Pi 的 `~/.pi/agent/models.json`（**Key 明文**；写 `$NAME` 则改为读环境变量） |
| 手机/平板 · API Key | 设置 → **API Key** → 找到服务商（Anthropic / OpenAI / Gemini / OpenRouter / DeepSeek / Mistral / Groq / xAI）→ 填 Key（没 Key 可点 **获取 Key**） | 本机 Obsidian 钥匙串 `icap-<provider>`，**不进库、不同步** |
| 手机/平板 · 自定义端点 | **添加端点 → 添加…**：名称 / Base URL（到版本号为止，如 `http://192.168.1.20:11434/v1`）/ API（OpenAI Chat Completions / Responses / Anthropic Messages）/ 模型 ID / 是否需要 Key | 端点定义在插件数据，Key 在钥匙串 |

然后在 **模型** 里选一个（列表**只显示有凭据的模型**；桌面的「Pi 默认」跟随你 Pi 设置）。**思考强度** 默认 `low`，作者文案：解释很少需要更高。检查模型列表**不发提示词、不花钱**。

### 6.3 首次必做：走一遍引导笔记（约 10 分钟）

《用 ICAP 学习》不是欢迎页，是一篇关于 ICAP 本身的短文，每一步都让你把那种交互在它身上做一遍：

| 步 | 你要做的 | 学到什么 |
| --- | --- | --- |
| 1 | 在「四种投入方式」一节里双击 *scaffolding* → 选区旁点 **解释** → 试 **更深入 / 举个例子 / 说浅一点** → **留在笔记里** | 解释、追问、keep |
| 2 | 在提问块里选一个答案 → **提交** | 答错时它不给答案，而是问一个能引你找到答案的问题 |
| 3 | 在回忆块里凭记忆作答（笔记其余部分模糊，Esc 揭开）→ 提交 → **整理成文** | 回忆 + 反馈 + 落盘 |
| 4 | 在「为 ICAP 框架写一篇独立的概念笔记」块里点 **开始** → 读差异（它会给引导笔记提一处加链接的修改）→ **应用修改** | 建笔记 + diff 审核 + 活动 |
| 5 | 空行上运行 **在这里向 Agent 提问** → 写请求 → Mod+Enter → **保留记录** | 请求块 |

指南删了也能重来：命令 **打开指南** 会重建。走完它，你就有了第一篇自己的学习笔记。

### 6.4 最小可用配置清单

| 级别 | 项 | 为什么 |
| --- | --- | --- |
| **必须** | 一个能用的模型（6.2 任一路线） | 没凭证时设置里直接显示「还没有模型配置了凭证」 |
| 强烈建议 | **关于你 → 你的背景** | 讲解只依据它 + 你笔记里的东西；留空时讲解会更泛 |
| 强烈建议 | **关于你 → 你喜欢怎样学** | 语言/风格/深浅，每个任务都遵守（例：「用中文解释，术语保留英文，多给小段代码」） |
| 强烈建议 | **关于你 → 这个库的约定（AGENTS.md）** | 向导生成一篇普通笔记到**库根**，告诉 agent 你学什么、笔记怎么组织、哪些文件夹不许改；**从不覆盖已有文件** |
| 建议 | **Agent 配置** | 默认 `你的 Pi 配置 + ICAP`（能 shell、能直接改文件）；求可预测就选 **仅 ICAP（隔离）** |
| 按需 | **文件 → 把任务记录成笔记** | 默认**关**；开了才会在库里出现 `ICAP/` 与 `Activity.base` |
| 按需 | **资料 → 提前准备资料** | 默认开，后台建 PDF/EPUB/DOCX 索引，**不花模型钱** |
| 按需 | **资料 → 章节摘要** | 默认关，唯一要花 token 的文档处理（≈文档字数） |
| 按需 | **笔记中 → 选区标记 / 回忆时模糊笔记 / ICAP 样式 / 交互式图示** | 都是体验开关，见第四节 |

可以什么都不填就开跑，只是讲解会更泛、新笔记位置由 agent 自己判断。

### 6.5 五条日常动线（具体到点哪儿）

**① 解释一个词**

1. 选中一个词或一段话 → 选区旁出现墨点 → 点 **解释**（或命令 **在上下文中解释选中内容**）
2. 段落下方长出页边笔迹线，解释流式写入
3. `更深入` / `举个例子` / `说浅一点` / `对比…`（对比会让你输入另一个概念）
4. `留在笔记里` = 写成 `> [!gloss]`；`丢弃` = **文件一个字节都没变**
5. ⚠ 不 keep 的解释在插件重载时**直接消失**

**② 凭记忆复述一节**

1. 光标放进这一节 → 命令 **凭记忆复述（本节）**
2. 开始打字时笔记其余部分**整体模糊**（`Esc` 或点「已模糊」揭开，点「模糊笔记」再盖上）
3. Mod+Enter 提交 → 它在你原话下面给反馈 + 追问一个问题（**不替你改写**）
4. 答完追问 → `整理成文`（输入框预填你第一次的答案，可改；也可 `保留我的第一次回答`）
5. 落盘结果：你的原文段落 + `> [!feedback] 主题 · 日期 · ✓`

**③ 检查我已经写的东西**

1. 选中那段文字，或光标放段内 → 命令 **检查我写的内容（选中内容或段落）**
2. 它读你的话并**提问**（不成立的地方才问），答完给总结：哪些成立、哪些要改
3. 二选一：`修改我的说法`（**用它替换你原来那段**，反馈留在下面）/ `保留反馈`（原话不动）

**④ 出题 / 检验**

1. 光标在节内 → **检验我对本节的理解**；或任意位置 → **检验我对整篇笔记的理解**
2. 一次一题：单选 / 多选 / 自由文本 / 确认；答完看反馈，再下一题
3. 最后一段总结 + 下一步建议 → **留在笔记里** → 整场变成**一个** `> [!practice]` callout，逐题带 ✓ / ≈ / ?

**⑤ 让 agent 干活（请求块）**

1. 光标放空行 → **在这里向 Agent 提问**（右键菜单也有）；先选中文字再运行，则选中内容一并交给它
2. 写请求（它收到的是**你的原话** + 笔记名 + 块上方标题 + 选中内容）
3. `[[` 或 `@` 插文件链接（它拿到路径，自己读）；`/` 出命令（`/model`、`/thinking`、`/compact` 或你自己的 Pi 命令）
4. Mod+Enter 发送；块里显示 `思考中…` / `书写中…`；可 **停止** / **继续** / 失败后 **重试**
5. 对已有笔记的修改以 **diff** 出现（− / + 行，两行上下文）：`应用修改` 或 `保持笔记原样`；决定后折成一行 *已采纳 · +2 −0*
6. 回复下一行是花费：`7.7k tokens · 缓存 42% · ≈$0.012`（≈ = 按公开价目估算；算不出就写「花费未知」）
7. `继续追问…` 在同一块继续（前面的轮次折成一行）；结束 `保留记录`（变成 `> [!request]`，链接成为真实出链）或 `清除`

### 6.6 让 agent 写笔记

| 想干什么 | 怎么触发 | 结果 |
| --- | --- | --- |
| 给某个概念建笔记 | 选中概念 → **用选中内容新建概念笔记**（右键「新建概念笔记」也行） | 按**你笔记里的用法**解释这个概念的新笔记 |
| 把整篇的关键概念都建出来 | **把本笔记的关键概念整理成笔记** → 它列概念 → 你勾选 → 提交 | 你勾了几篇就建几篇；一个都不选就**不建** |
| 对比两个概念 | **写一篇对比笔记…** → 填 **这个** / **和** → 写对比笔记 | 用途、关键区别、共同点、何时用哪个 |
| 把刚做完的回忆/检验/出题变成笔记 | 块里选 **写成笔记** | 你的最终说法 + 纠正过的误解 + 最重要的反馈；**不改你的原话** |

新笔记放哪儿：**文件 → 新笔记的位置** 留空时由 agent 按 `AGENTS.md` 与相关笔记位置决定；填了就全放那个文件夹；**请求里明说的位置优先于设置**。开了「标记 Agent 新建的笔记」会给新笔记写 `generated-by: icap-agent`（**建议保持开启**，否则它会把自写笔记当成你理解的证据）。agent 还会画 Mermaid 图、建 `.canvas`、建 `.base`——写盘前会自检，打不开的文件会被拒绝并说明原因。

### 6.7 活动：它在干什么、花了多少

- 桌面**状态栏右侧**一个小标记，提示文字「学习活动」；手机在**侧边功能区**按钮（图标 `activity`）
- 状态：实心闪动 = 干活中；空心圈 = **等你回应**；灰 = 完成；红 = 失败
- 有任务等你时：状态栏显示「轮到你了」，笔记没开着会发通知，点通知直达
- 点标记 = **显示活动**：开了「把任务记录成笔记」就打开 `ICAP/Activity.base`（首视图是插件自己的 `icap-activity`，后面三个表视图不装插件也能用）；没开或关了 Bases 核心插件，就打开插件自己的台账
- 任务名点开 = 回到**你提问的位置**（请求块 → 若已保留则 `[!request]` 记录 → 否则该笔记）；按住 Ctrl/⌘ 点 = 打开任务笔记
- 误删任务笔记：命令 **从最近的活动重建任务笔记**（按插件数据里最近 60 个任务补写）

### 6.8 让 agent 读 PDF / EPUB / Word

1. 开一个请求块 → 输入 `@` 或 `[[` → 选文件 → 写完请求发送（不链接也行，它自己会找）
2. 它先看目录，再只读需要的章节；引用写成 `[[机翼.pdf#page=41]]`，**点链接直接跳到那页**
3. 第一次读某份资料时插件先解析（大文件要等一会儿），结果缓存在插件自己的 `docs/` 里，**库里不会多出文件夹**
4. ⚠ 没有文字层的扫描版 PDF **读不了**（无 OCR）

### 6.9 排错速查（作者文档的官方说法）

| 提示 | 原因 | 处理 |
| --- | --- | --- |
| 「Obsidian 的安装程序太旧，无法运行 Pi…」 | 安装包带的 Node 20，Pi 要 Node 22；应用内更新**不换安装包** | 去 obsidian.md/download 下最新安装包覆盖安装（库和设置都保留） |
| 「还没有模型配置了凭证」/「还没有可用的模型」 | 没凭证 | 桌面：登录；Key 在 shell 里则重启 Obsidian 后点 ↻。手机：加 API Key |
| 「这台设备上没有 *服务商* 的 API Key」 | Key 不同步，这台设备没有 | 在本机加 Key |
| 「“*模型*”在手机上不可用」/「没有“*模型*”这个模型」 | 模型不属于该服务商/端点 | 设置里换一个模型 |
| 「模型服务商拒绝了请求——请检查凭证」 | 401/403 | 重新登录或重输 Key |
| 「连接模型时出现网络问题」 | 连不上服务商（含代理） | 查网络/代理，块里点 **重试** |
| 「模型服务商出错，正在重试…」 | 服务商报错，ICAP 在重试 | 等；持续出现就查服务商状态页 |
| 「已暂停——连接中断了」/「Obsidian 关闭时已暂停」 | 切后台 / 关应用 | 回到笔记点 **继续** |
| 「无法继续」 | 任务失败，块里有原因 | 排除后 **重试** |

### 6.10 常见误解：需要另外安装 Pi 吗？

**不需要。** 源码 `src/agent/desktop/pi-host.ts` 的注释写得很直白：

> Pi runs inside Obsidian: its SDK is bundled into main.js … Configuration is Pi's own — `~/.pi/agent` … — **shared with the Pi CLI, which need not be installed.**

| 你以为需要的 | 实际需要的 |
| --- | --- |
| 装 Pi CLI | ❌ 不用。Pi 的 SDK 打包在 `main.js` 里，第一个任务时才惰性加载 |
| 单独装 Node | ❌ 不用。Node 来自 Obsidian 自己的安装包，但**安装包要 1.9.10+**（Node 22.18+） |
| 用 `pi login` 登录 | ❌ 不用。插件内置登录对话框（`pi-login.ts`），自己走 OAuth / API Key，写进 `~/.pi/agent/auth.json`，注释原话是「Pi CLI 若存在，能看到同一份凭证」 |
| — | ✅ 真正必须的只有**模型凭证**：订阅登录 / API Key / 自定义端点，三者任选 |

会产生「像在用 Pi」的错觉，是因为它**共用 Pi 的配置目录**：有 Pi CLI 的人，`mine` 模式会自动带上你的 skills、扩展、MCP、`~/.pi/agent/AGENTS.md`；没有 Pi CLI 的人，那几项就是空的，等价于只有 ICAP 自己的工具——**功能不会因此缺失**。

手机上更彻底：Pi 需要 Node，Obsidian 移动版没有，所以手机跑的是 ICAP 自己的 agent loop（模型库仍来自 Pi 的 `pi-ai`），根本不碰 `~/.pi/agent`，凭证只在本机钥匙串。

⚠ 反过来要注意：**桌面端会写你的主目录**（`~/.pi/agent/auth.json`、`models.json`），这在库外；首次加载还会跑一次你的登录 shell 去补环境变量。想连这些都省掉，就用「仅 ICAP（隔离）」——但凭证仍从 `~/.pi/agent/` 取，只是不加载技能/扩展/MCP，也不读全局 `AGENTS.md`。

---

## 七、架构：一个插件、两个后端

| | 桌面 | 手机/平板 |
| --- | --- | --- |
| 运行时 | **Pi** 的 agent SDK 打包进插件，进程内跑（`@earendil-works/pi-coding-agent` 1.5.0） | ICAP 自己的 agent loop（`pi-agent-core`）跑在 Pi 的 provider 适配层（`pi-ai`）上 |
| 能力 | 全部开：你的 skills、扩展、MCP、shell、`~/.pi/agent`、库外文件夹 | **只有隔离模式** + 只有 ICAP 自己的工具；无文件/shell 工具、无 skills/扩展/MCP/`/compact` |
| 凭证 | Pi 的 `~/.pi/agent/auth.json`（OAuth 订阅登录：Claude Pro/Max、ChatGPT、GitHub Copilot 等，或 API Key），与 Pi CLI 共用 | 每设备一把 API Key，存 Obsidian 钥匙串（`app.secretStorage`，id `icap-<provider>` / `icap-endpoint-<slug>`），**不进库、不同步** |
| 端点 | 自定义端点写 Pi 的 `~/.pi/agent/models.json` | 「添加端点…」定义存在插件数据，密钥按引用 |
| 会话 | 请求块的 Pi 会话存在插件文件夹 `sessions/` 里当**缓存**，指纹匹配才复用 | 无会话缓存，每轮把块里的对话重放给模型 |
| 模型选择 | 独立 | 独立（桌面选的模型手机可能没有） |

要点：

- 运行时**不区分后端**，只认 `AgentBackend` 的接口与能力标志；某种后端做不到的功能就按能力标志门控，绝不假冒
- **桌面需要 Node 22.18+**：Node 跟着 Obsidian 安装包走，不跟应用内更新走。安装包 1.9.10+（Electron 37+）才行；1.8.9 及更早（Electron 34 / Node 20）会在设置里提示「请重新安装 Obsidian」（issue #1 的修复）
- **`main.js` 约 13 MB**（1.2.2 = 12.66 MB）：桌面 Pi（含 Bedrock 的 AWS SDK、跑你 TS 扩展的 jiti、photon）+ 手机用的 5 个 pi-ai 适配器；Pi 与适配器在包里各出现一遍、未压缩。手机只加载后者
- 构建链：TypeScript + **Svelte 5** + CodeMirror 6 + Tailwind v4（`tw:` 前缀），Vite+ / VoidZero + pnpm；`vp pack`（tsdown）先把 Pi 打成 `build/pi-sdk.cjs`，再惰性 import 进 `main.js`。用 `piPatches` 定点打补丁上游文件（Pi config、photon wasm、undici `install()`、jiti 等），**上游一变就 throw**——升级 Pi 版本必然要改这里
- `pi-node.ts` 把 Node 的 fetch（undici，认 `HTTP(S)_PROXY`、无 CORS）、定时器、web streams、Blob/File、performance **注入给 Pi 的代码**，不动 Obsidian 自己的全局；1.2.2 起你的 Pi 扩展也拿到 Node 版（修了 issue #3 的 `Illegal invocation` 与流式卡住）

### 知识从库里来，按需取

没有导入步骤、没有独立资料库、没有向量数据库、没有全库扫描。ICAP 只补 agent 自己搞不对的那部分 **Obsidian 语义**：

- 只读 `obsidian` 工具：用 Obsidian 的运算符搜索、读、链接与反链、大纲、属性、别名、标签、文件列表
- `read_document`：PDF/EPUB/Word 变成编号节点树（仿 PageIndex）——先看目录，只读需要的章节，页码引用成 `[[book.pdf#page=12]]`。结构来自书签 / EPUB 目录 / Word 标题样式；没有书签的 PDF 用版式推断（正文尺寸是最常见的那个，标题更大、或加粗且独立、或带编号；按字号、字重、大小写、编号定级）。**这一步不用模型，所以零成本**；分节摘要才要模型，默认关
- `documents`：列出 agent 可读的文档与章节（开了摘要才有摘要），并跨文档搜文本

### 校准：证据在笔记里，不在隐藏的用户模型里

同一个解释对新手有用、对专家是负担（专长反转效应），所以协议给 agent 一张证据强度表：

| 证据 | 说明 | 强度 |
| --- | --- | --- |
| 库里相关材料 | 学习者接触过该主题 | 弱 |
| 设置里自述的背景 | 学习者**认为**自己会什么 | 弱 |
| 隐式反馈（要 deeper / plainer） | 深度是否合适 | 弱，但会累积 |
| 学习者写的笔记 | 可能理解了部分 | 中 |
| 已完成的回忆与检验（原话、判定、日期） | 实际理解了什么 | **强** |

要让它成立，就得能区分「你写的」和「它写的」，所以要标记来源（`generated-by`、`gloss`、`feedback`、`practice`）。**没有隐藏的学习者模型**：证据就是你能读、能改、能删的 Markdown。校准只到概念/单篇笔记级别，没有全局等级，也没有长期知识追踪。

---

## 八、隐私、网络与边界

- **没有服务器、没有遥测、没有统计**。请求只发给你自己选的模型服务商，附带 agent 为此读到的笔记/文档片段
- 交互式图示的 iframe 无网络（CSP `default-src 'none'`）
- 但**默认 `mine` 模式下**：你自己的 Pi 扩展和 MCP 可能各自连各自的网；且 agent 能用 shell、能直接改文件（**不经过 `propose_edit`**）。DESIGN 对此的态度写得很直白——「这与直接在库里跑 Pi 是同一立场，是学习者的选择」，插件只做**记录**（每处改动都归因到正在跑工具的那个任务），不做**拦截**
- 库外文件：ICAP 读 `~/.pi/agent/`（设置、凭证、扩展、skills），登录/加端点/换模型/信任项目时会写那里；首次使用会跑一次你的登录 shell 补上缺的环境变量（`~/.zshrc` 里导出的密钥，Dock 启动的 Obsidian 拿不到）；`isolated` 模式只读你授权的库外文件夹
- 手机上什么都不读库外
- 书里明确写「块里的对话就是 agent 所知道的一切，**笔记是事实源，Pi 会话是缓存**」：指纹不匹配就重放可见轮次进新会话；「keep」是人的压缩，`/compact` 是机器的压缩且不改笔记
- 非目标（明确不做）：常驻聊天面板、独立资料库/全库扫描/向量库/自动知识图谱、隐藏学习者模型、自动间隔重复排程、跨库自动生成学习任务、可见的多 agent 编排、课程管理/LMS、替代 Obsidian 编辑器

---

## 九、版本演进（15 天 12 个 release，节奏极快）

| 版本 | 日期 | 关键变化 | main.js |
| --- | --- | --- | --- |
| 0.1.0 | 11-04 | 首版（仅 348 KB，无内置 Pi） | 0.35 MB |
| 1.0.0 | 11-05 | 内置 Pi，体积跳一个量级 | 11.4 MB |
| 1.0.2 | 11-07 | — | 11.4 MB |
| 1.1.0–1.1.4 | 11-07 ~ 11-10 | 保留记录注释在实时预览隐藏；块内折叠；**设置里加自定义模型端点**；README 改为从社区市场安装 | 11.4–11.5 MB |
| 1.2.0 | 11-11 | **移动端**；活动成为 Base；Mermaid/Canvas/Base 生成；新笔记位置由 agent 判断；文档缓存移出库 | 12.66 MB |
| 1.2.1 | 11-11 | 插件审核规范修复；文档站独立成 [icap-site](https://github.com/EdwinZhanCN/icap-site)（Astro Starlight，英/简中） | 12.66 MB |
| 1.2.2 | 11-11 | 等待状态的措辞；显示 Pi 扩展报错；扩展拿到 Node 全局（修 #3） | 12.66 MB |

版本号的跳跃（0.1.0 → 1.0.0 → 1.2.x）发生在 7 天内，且 main 分支在 11-19 还有推送——**功能面在剧烈变动，格式契约（FORMAT.md）也在 6 天内升到 v6**。

---

## 十、坑与限制（README + AGENTS.md + Issues 汇总）

| 问题 | 细节 / 规避 |
| --- | --- |
| **体积** | `main.js` ≈13 MB，同步盘（OneDrive/iCloud）每次升级都传一遍；手机端也不小 |
| **Node 版本** | 桌面需 Node 22.18+（安装包 1.9.10+）；应用内更新不会替换 Node。低于门槛时设置页提示重装 |
| **扫描版 PDF** | 没有文字层就读不出来，**没有 OCR** |
| **未 keep 的解释会消失** | gloss 只活在 CodeMirror 装饰里，不写文件；插件重载即失。回忆/检验/出题块会持久化并可续接 |
| **手机限制** | 只能隔离模式 + API Key/自定义端点；无订阅登录、无 Bedrock/Vertex；无会话缓存与 `/compact`；每轮重放对话。iOS 挂起 Obsidian 会中断，回来按「继续」；**没有保活** |
| **自定义端点无 CORS** | 保存时探测一次：能流式就流式；否则走 `requestUrl`（整段到达、不能中止）。此时界面显示「等待完整回复…」，**停止只停止等待，服务商照样计费** |
| **`mine` 模式的风险面** | 扩展/MCP 可联网、agent 可越权直接改文件（`propose_edit` 只是「偏好」，不是强制）；隔离模式才是只读 + 白名单 |
| **Pi 扩展兼容** | issue #3：`pi-subagents` 用浏览器定时器 → `Illegal invocation`；`pi-proxy-router` 的 undici 混用浏览器/Node 流 → SSE 卡住。1.2.2 起注入 Node 全局缓解；但通过 `globalThis.`/`window.` 或原生 ES 模块拿到的仍是浏览器版；Pi 的 codemode（QuickJS in worker）**没有打包** |
| **正文被推下去** | 插入内容会顶开原文，靠动效和「默认短 + 临时」缓解；设计上接受这个代价 |
| **选区标记覆盖面** | 只在实时预览与源码模式有；阅读视图没有 |
| **中断后的续接** | 靠把可见对话重放进新会话，所以**下一个问题措辞可能变** |
| **图示状态不保存** | 刷新/重载后图示回初始态；阅读视图里没有请求块时，图示要提问得新建一个块（需要笔记可编辑） |
| **慢** | issue #4 有用户实测：DeepSeek v4-pro 单次请求 9–13 s，其中 ttft 7–12 s，作者接受但未纳入追踪视图（issue 已关）；另一个抱怨是模型容易写出扫盘式 bash 卡住，当前 UI 分不清「在干活」和「卡住」 |
| **命名迁移** | 曾叫 ICPA（`icpa-agent`）：旧围栏 `icpa-ask`、旧属性 `icpa-agent`、旧插件文件夹与会话文件仍被读；首次启动会导入旧设置 |
| **成本语义** | 订阅登录不按 token 计费，`icap-cost` 是「按列表价的等值」；自定义端点无价格 → `unknown`，不要当成 0 |

### 使用层面的注意事项（容易被忽略的行为）

- **不 keep 就等于没发生**：解释、追问都是内存态；只有 `留在笔记里` / `整理成文` / `保留记录` 才落盘。反过来说，`丢弃` / `清除` 是真的一个字节都不写（agent 已新建的文件除外）。
- **`清除` 不回收已经建出来的文件**：它只移除块，agent 创建/修改过的笔记照旧留在库里。
- **活动默认不落库**：`把任务记录成笔记` 关着时，`ICAP/` 根本不会出现；关了 Bases 核心插件，`Activity.base` 也打不开（退回插件台账）。
- **`/compact` 有两个前提**：桌面端 + `记住请求的上下文` 打开；否则回一句「没有可压缩的内容」。
- **斜杠只在请求块里是命令**：回忆/检验/出题里开头的 `/` 是普通文字。
- **题目的判定不是分数**：`✓ / ≈ / ?` 对应 `holds / partly / reconsider`，没有总分，也不排复习；ICAP **明确不做间隔重复调度**。
- **AI 自写笔记不算证据**：关掉 `标记 Agent 新建的笔记` 会破坏这个区分，agent 可能把自己的产出当成「你已经会了」。
- **手机更贵**：每轮把整段对话重发，token 消耗高于桌面（桌面有会话缓存）。
- **结论只到概念/单篇**：没有全局水平、没有长期知识追踪；换一篇笔记，它不记得你在别处学到哪。
- **不要指望它做全库整理**：非目标里写死了「不做全库扫描、不做向量库、不做自动知识图谱、不主动跨库生成学习任务」。

---

## 十一、与本机已有插件/体系的关系

| 关联 | 说明 |
| --- | --- |
| **Claudian Plus**（本机已装 `realclaudian`） | 同属「Pi 生态」：Claudian Plus 有 Pi provider 且是**聊天工作区**；ICAP 把 Pi 内嵌成**无面板的正文 agent**。两者都会读写 `~/.pi/agent/`（凭证、`models.json`）——**共用一份 Pi 配置**，但 ICAP 的模型/思考档位是它自己的设置。功能不重叠，可共存；同时开会话时注意两者都可能跑 shell/改文件 |
| **Bases（核心）** | `ICAP/Activity.base` 依赖核心 Bases 插件；不装则退回插件自己的台账。任务笔记的 `icap-*` 属性需要按 FORMAT 里的写法引用 |
| **Dataview / Bases 通用** | 任务笔记是**真 frontmatter**（`icap-*` 可查可筛）；但 `<!-- icap … -->` 注释里的 `verdict`、`topic` 等**不是属性**，Dataview/Bases 读不到——想按判定统计得自己写内联字段或另建属性 |
| **Obsidian 原生 callout** | `gloss` / `feedback` / `request` / `practice` 是自定义 callout 类型，**不装插件也能正常阅读**（这正是设计目标）；但在没有对应 CSS 的主题里就是普通 callout 外观 |
| **Linter（本机已装，`created`/`modified` 规则）** | ICAP 新建的笔记带自己的 frontmatter，Linter 在保存时可能会补 `created`/`modified`——**属推断，未实测**；若在意，把 `ICAP/` 加进 Linter 的排除或确认规则不冲突 |
| **AGENTS.md 生态（本仓 + 库根）** | 「这个库的约定」向导**会在库根创建一篇真的 `AGENTS.md`**（普通笔记，**从不覆盖已有文件**；已有则按钮变「打开」）；它读库内所有 `AGENTS.md`，`mine` 模式另读 Pi 全局的 `~/.pi/agent/AGENTS.md`，**但从不读库的上级目录**（作者理由：父目录的规则是给别的工作写的）。`mine` 模式下库里有 `.pi/` 且已在 Pi CLI 里信任过时还会加载它 |
| **Knowledge 类插件（K-Plex / ExcaliBrain）** | 无任何交集：ICAP 明确不做知识图谱 |

---

## 十二、判断：值不值得用

**适合**

- 读书/上课/学语言/学编程的**学习型库**：正文里就要解释、就要自测、就要反馈，且不愿开第二个窗口
- 在意「AI 写的不是我写的」这件事：两个声音可辨、未 keep 不落盘、回忆时有模糊遮罩、反馈不替你改写
- 想复用已有的 Pi 配置（订阅登录、skills、MCP），或反过来想要一个**只读、只在库内**的隔离 agent
- 需要「中文界面 + 英文标记」的双语环境（本插件界面跟随 Obsidian 语言，写进笔记的标记固定英文，切语言不会弄坏已有记录）

**不适合 / 先别急**

- 纯写作、项目管理型库：它几乎不提供这方面能力，还要背 13 MB 体积
- 重度定制 Pi 扩展的用户：`mine` 模式下的扩展兼容性仍在被逐个踩（issue #3），且插件对上游打了会 throw 的补丁
- 追求稳定契约的自动化管线：**建仓 15 天、格式 6 天升到 v6**，`icap-*` 与注释语法都还在动
- 手机为主：只能隔离模式、无会话缓存、无订阅登录，且每轮重放对话

**上手前检查**

1. Obsidian 安装包是否 1.9.10+（Node ≥22.18），否则桌面端直接不可用
2. 社区市场搜 **ICAP Learning Agent**（条目带「未经人工审核」标记，属当前普遍现象，但仍建议自己看一眼源码/权限）
3. 先选 **仅 ICAP（隔离）** 跑一遍指南，确认工具面符合预期，再切 `mine`
4. `taskNotes` 默认**关**——想让活动进 Base 才打开；一旦打开，`ICAP/` 会出现在库里
5. 同步盘库注意：`main.js` 与 `docs/` 缓存都在库内/插件目录，升级会产生同步流量

---

## 参考

- 仓库：https://github.com/EdwinZhanCN/obsidian-icap-agent
- 文档站：https://icap.edwinzhan.space （源码 [icap-site](https://github.com/EdwinZhanCN/icap-site)，Astro Starlight，英/简中）
- 仓库内文档：`README.md` / `README.zh-CN.md`（用户视角）、`DESIGN.md`（行为与原因，改交互前必读）、`FORMAT.md`（写进笔记的契约）、`AGENTS.md`（代码地图与「必须成立的规则」）、`CONTRIBUTING.md`
- Pi：https://pi.dev
- 理论来源：Chi, M. T. H., & Wylie, R. (2014). The ICAP framework: Linking cognitive engagement to active learning outcomes.

# Tideline（潮线）

> 插件 ID：`tideline`　作者：潮线（GitHub `Qua-Drant`）
> 仓库：[Qua-Drant/Tideline](https://github.com/Qua-Drant/Tideline)（MIT，2026-11-12 建仓；2026-11-16 查询时 20 stars / 1 fork）
> 版本：0.9.7（2026-11-12 发布，GitHub 标 `prerelease`）；`minAppVersion: 1.15.0`，`isDesktopOnly: true`；**尚未上架社区插件市场**（README 明写「在上架 Obsidian 社区插件目录之前，可以手动安装」）
> 本机状态：已手动装入法库 `.obsidian/plugins/tideline/`（2026-11-15，main.js 2,532,692 字节与 v0.9.7 release 资产一致）；本机 Obsidian 1.15.0 满足版本要求；尚未跑完首次起航（法库根目录暂无 `日记/ 任务/ 潮线/` 等目录）
> 定位：手绘航海风的全页工作台——今日、思索（规划）、任务、项目、复盘、知识库、大脑、AI 指引共八页；数据全部是仓库里的普通 Markdown 笔记

> 取证方式：GitHub 直连不可达，经 `ghproxy.net` 取 README 与 `docs/笔记格式.md`，经 jsDelivr 取全部 121 个文本源文件（`main` 分支，2026-11-16）；下文 `src/…` 均指仓库相对路径。

## 功能描述（README + 源码实测）

| 页 | 代号 | 内容 |
| --- | --- | --- |
| 今日 | 海平线 | 日程是浮标、小船是「现在」；今日重点（`focus: 1–3`）、完成任务（完成后沉到海平线下成航迹）、习惯三态、每日自问打分、随手记（追加到日记 `## 随手记`）、投入 |
| 思索 | 灯塔 | 按周展开目标（每周计划投入 `planned`、截止 `due`）；任务可拖到某天改 `scheduled`；想法/灵感；手写日程 + iCal 订阅日程 |
| 任务 | 货舱 | 每张清单一只货箱；优先级、日期与重复、子任务（`parent`）、检查项、拖放、批量操作、置顶、标签、时刻与提醒；「要和谁当面说」的待沟通件装进人物邮包 |
| 项目 | 海图 | 每个项目一艘船，里程碑连成航线；按状态分港内待出发 / 开阔海推进 / 海湾暂歇；拖到别的水域即改 `status` |
| 复盘 | 航海日志 | 日/周/季视图；12 周完成趋势（按任务 `completed` 数）；季度对照目标与「生活之轮」 |
| 知识库 | 深海 | 文献与书籍按阅读阶段排开（`stage`），进度环、要点、摘录；可接 Zotero Integration |
| 大脑 | 一棵树 | 目标、想法、项目、任务、文献、人长成关系树，选中一个邻居亮起 |
| 指引 | 桅顶 | 提示词库（`潮线/指引/*.md`，带 `risk`、`scope`）；可选接外部 ACP AI 代理（默认关闭） |

其他入口：左侧栏 `waves` 图标、命令「打开潮线」；视图类型 `tideline`，**在主区域新开整页标签**（`workspace.getLeaf('tab')`，`src/main.ts:136-141`），不是侧边栏面板。界面配色三档（跟随 Obsidian / 纸 / 夜航），字号四档，换页有纸面滑动过场（可关；系统「减少动态效果」时自动关）。

## 数据模型（`docs/笔记格式.md` v0.2，硬编码约定）

**文件夹写死在 `src/data/index.ts:12` 的 `FOLDERS`**（源码注释：「以后放进设置」，当前没有任何设置项可改）：

| 类 | 位置 | 关键 frontmatter |
| --- | --- | --- |
| 设置 | `潮线/配置.md` | `habits`、`questions`、`areas`（生活之轮）、`lists`、`views`、`ideaTags`、`ai`（三张保护名单）、`effortScaleHours` |
| 日程 | `潮线/日程.md` | `events: [{date,time,title,description}]` |
| 日记 | `日记/YYYY-MM-DD.md` | `habits`、`scores`、`effort`、`highlight`、`quote`；正文 `## 随手记` / `## 完成` / `## 成就` / `## 感恩` |
| 任务 | `任务/标题.md` | `status`(open/in_progress/done/cancelled)、`scheduled`、`project`、`list`、`people`、`priority`、`discuss`、`repeat`、`focus`、`completed`、`order`、`parent`、`pinned`、`tags`、`time`、`remind`、`comments`、`mode`；正文是说明，检查项是 `- [ ]` |
| 项目 | `项目/标题.md` | `status`(active/planned/paused/completed/archived)、`due`、`resume`、`goals`、`people`、`ideas`、`literature`、`milestones` |
| 人物 | `人物/姓名.md` | `initial`、`cadence`（联系频率天数）；正文 `## 记录` 下 `- YYYY-MM-DD 内容` |
| 目标 | `目标/标题.md` | `planned`（每周小时）、`status`(paused/done)、`resume`、`due`、`completed` |
| 想法 | `想法/标题.md` | `stage`(seed/growing/ready/adopted/parked)、`review`、`tags`、`source`、`created` |
| 文献 / 书籍 | `文献/`、`书籍/` | `stage`、`authors`、`year`、`type`、`favorite`、`progress`；正文 `## 摘要`/`## 要点`/`## 摘录`/`## 笔记` |
| 指引 | `潮线/指引/标题.md` | `subtitle`、`category`、`risk`、`scope`、`order` |
| 季度 | `潮线/季度/YYYY-Qn.md` | `wheel`、`harvest`、`directions`、`experiments`、`metrics`、`tasks`、`hours`、`time` |

**识别规则**（`kindOf`，`src/data/index.ts:47-56`）：按路径前缀 + 文件名正则。日记必须是**文件名恰为 `YYYY-MM-DD`** 的 `日记/` 下笔记；季度必须是 `YYYY-Qn`。**引用一律写 `[[标题]]`，按文件名匹配、不看文件夹**；类别不靠标签，只靠所在文件夹。

**写回规则**（`src/data/persist.ts`、`src/data/source-obsidian.ts`）：
- 只用 `fileManager.processFrontMatter` 改属性、`vault.process` 改正文；插件只动自己管的属性和小节，其余原样保留
- 下方各页改内存模型 `d` 后，逐条与快照比较（JSON 字符串比较），**只把变了的那条属性写回对应笔记**；新条目建新笔记（文件名=标题，重名加序号）；改名走 Obsidian 重命名（顺带更新链接）
- CRLF 笔记写回仍是 CRLF（`frontmatter.ts` 的 `keepEol`）
- 删除只处理**显式登记**的（`d.trash`，`src/data/trash.ts`）：条目只是从页面数据里消失不会删笔记；进 Obsidian 回收站；人物/目标的删除在变更记录里写「5 秒内可撤销」
- 完成重复任务（`src/data/complete.ts`）：另建一篇完成记录（同标题加序号、`status: done`、`completed`、原 `scheduled`、不带 `repeat`），原任务 `scheduled` 顺延到今天之后的下一次，正文 `- [x]` 清成 `- [ ]`；非重复任务直接 `status: done` + `completed`，未完成子任务一并完成；`completed` 只在完成那一下写，不回补
- 写入中继续操作按后续修订再写一轮；部分失败保留待写状态，下次操作重试，不重复建已建成的笔记

**本机存储 vs 仓库**：`data.json` 只存 `{clock}`（测试固定时钟用）；设备偏好、AI 设置、对话列表、日历订阅、已装示例、是否起航过、上次所在页全部在 **Obsidian 本机存储**（`app.loadLocalStorage/saveLocalStorage`，键 `tideline-local`），不同步、不进仓库。日历展开结果存 IndexedDB（打不开或 4 秒无响应退回本机存储）。

## 设置

**Obsidian 原生「设置 → 第三方插件 → 潮线」只有三样**（`src/settings.ts`）：版本 + 「打开潮线设置」按钮、配色（跟随 Obsidian/纸/夜航）、过场（滑动/关闭）。完整设置在自己页面里：

| 分页 | 主要项 |
| --- | --- |
| 设备 | 字号（小/标准/大/特大）、配色、过场、打开时停在（上次所在页/今日）、习惯旁最近 7 天、悬停功能提示 |
| 指引 | 启用 AI 助手；供应商（ACP）；权限与保护（只读/改前确认/自动接受改动 + 三张名单）；上下文（自动附带当前页、CLAUDE.md/AGENTS.md、技能与命令、MCP 列表）；对话（发送方式、自动归档 7/30/90 天/不归档、清除列表、存成笔记的文件夹，默认 `收件箱/`） |
| 笔记 | 习惯、每日问题、生命之轮领域三张清单；任务清单；Zotero 文献（开关 + 导入文件夹覆盖）；日程笔记入口 |
| 日历 | iCal 订阅（地址、刷新间隔、立即刷新、上次状态/用时）；日程笔记入口 |
| 数据 | 索引计数与重建、一致性检查（只读）、同步冲突副本查找、示例航程清除 |
| 关于 | 版本、重新起航、自愿赞赏（微信赞赏码） |

改动即时生效（无保存按钮），写进笔记的改动旁淡入「已写入」；每行标了归属（本机/同步/终端/私密）。

## AI 助手：ACP 客户端，不内置模型

- README 明说指引页**不含任何模型或 SDK**，是 [ACP（Agent Client Protocol）](https://agentclientprotocol.com) 客户端：`child_process.spawn` 启动你自己装的代理，走 stdin/stdout 的 JSON-RPC（`src/ai/acp.ts`）。**这是 `isDesktopOnly: true` 的直接原因**（还用了 `fs`/`path`/`os`）
- 预设：Claude Agent（`claude-agent-acp`）、Codex（`codex-acp`）、Gemini CLI（`gemini --experimental-acp`）、CodeBuddy（`codebuddy --acp`）、DeepSeek Harness（`dsh --profile acp`，安装命令与密钥变量名官方未给，插件标「未验证」）、自定义命令
- 找命令：写了路径就用；否则 `where/which`，再看 Windows `%APPDATA%\npm` 与 macOS/Linux 常见 bin 目录（Obsidian 的 PATH 常不含 npm 全局目录）
- API 密钥：存 Obsidian **密钥库**（`secretStorage`），设置里只存名字，启动代理时按供应商的 `keyEnv`（如 `ANTHROPIC_API_KEY`）作为环境变量传入
- 权限模型（`src/ai/policy.ts`）：三档 `read`/`confirm`/`auto`，**明确不提供「全部放行」**；三张名单写在 `潮线/配置.md` 的 `ai` 属性——`askRead`（默认 `日记/`、`人物/`）、`noWrite`（默认当前仓库配置目录 + `潮线/配置.md`）、`autoWrite`（只在 `auto` 档生效）；`mcp__*` 工具一律先问；`Bash/PowerShell` 一律先问，命令里提到受保护位置会点名；仓库外路径读要问、写直接拒
- 边界（设置页原文）：经 ACP 接入时，**代理改过的文件不能由潮线还原**；保护名单是否生效取决于代理自身（设置页有一栏「由谁来拦」区分潮线拦 vs 代理自己拦）
- 对话列表只存本机；代理/服务商可能另存会话

## 日历订阅（iCal）

`src/data/calendar.ts`：添加地址后按设定间隔（1/3/6/12/24 小时）用 `requestUrl` 拉取（`webcal` 自动换 `https`），解析后**只存在这台设备**；打开潮线只用缓存，启动后每 10 分钟检查一次是否到刷新间隔。
- 带 `ETag`/`Last-Modified`，304 不重下；一次只取一个、相邻两次间隔 1.5 秒
- 每次联网上限 60 秒（0.9.2 加，防「正在刷新…」卡死）；429/503 按 `Retry-After` 退避，没给则 15 分钟起步、每次翻倍、最多 6 小时；其他失败 10 分钟起步
- 「立即刷新」是手动动作，不受退避限制
- 只保留「有重复规则」或「35 天内结束」的日程；展开范围是本周前 4 周 ~ 后 8 周

## 与 Zotero Integration 的联动

`src/data/zotero.ts`：不直连 Zotero，只读社区插件 `obsidian-zotero-desktop-connector` 的设置——把各导入格式 `outputPathTemplate` 里 `{{` 之前的文件夹、以及 `noteImportFolder` 当作文献目录（设置 › 笔记 › Zotero 文献可另填覆盖）；「Zotero」按钮调它的导入命令。字段按常见模板名依次找：`title`、`authors/author/creators`、`year/date`、`itemType`、`tags`、`citekey`；摘要取 `Abstract/摘要` 标题下文字或 `abstract` 属性；标注取 `Annotations/Highlights/Notes/摘录/标注` 标题下的列表/引用/段落。`zotero://open-pdf` 链接在仓库里找不到 PDF 时用来在 Zotero 打开；**不改这类笔记的文件名**（按 citekey 找回）。
坑（文档明写）：Zotero Integration 重新导入会按它的模板重写笔记，模板里没保留的 `stage` 等属性会被覆盖——要保留得用它的 `{% persist %}` 块。

## 隐私与联网面

- 无账号、无遥测、无广告；本地功能免费（README「本地工作流」与「支持潮线」两节）
- 源码里联网调用只有两处：iCal 订阅（`requestUrl`）、外部 ACP 代理（由代理自己发请求）；没有版检、没有远程配置
- 会在系统 PATH、npm 全局目录、常见安装目录查找并**启动外部程序**（README 明示）；外部进程的文件访问由代理权限与操作系统决定

## 技术结构（便于后续排查）

- TypeScript 为主，页面渲染大量复用「原型」JS 模块（`src/draw/proto/paper-*.js`，由 `tools/sync-proto.mjs` 把 `document.…` 改写成 `HOST.…`，见 `src/host.ts`）
- 构建：esbuild（`tools/build.mjs`）；发布产物 `main.js` 2.53MB、`styles.css` 348KB（v0.9.7 release 资产）
- 索引 `src/data/index.ts`：启动全量解析 → `metadataCache 'resolved'` 再全量一次 → 之后按文件变更增量；页面订阅 `index.version`
- 渲染：签名比对（数据版本/时刻/尺寸/当前页）决定是否重画；`requestAnimationFrame` 合并；输入法组字期间整页不重画（0.6.1 修中文输入）
- 变更日志 `src/changes.ts` 显示迭代极快：0.9.0→0.9.7 集中在 2026-10~11，含人物联系频率、目标详情、Zotero、日历退避、CRLF 修复等

## 与本 vault（法库，PARA 体系）的适配评估

| 项 | 结论 |
| --- | --- |
| 版本门槛 | manifest 要求 **Obsidian ≥ 1.15.0**（用了 `loadLocalStorage/saveLocalStorage` 等新 API）；**本机实测为 1.15.0**（`Obsidian.exe` 的 ProductVersion `1.15.0.0`），已满足。本仓库多处「本机 1.14.4」为旧记录，已过期 |
| 日记路径 | 插件只认 `日记/YYYY-MM-DD.md`；法库是 `2-Areas/Journal/YYYY/MM/YYYYMMDD_dddd.md`（核心日记统一后的格式）→ **文件名正则对不上，不会被识别**，装它等于另起一套平行日记目录 |
| 文件夹 | `日记/ 任务/ 项目/ 人物/ 目标/ 想法/ 文献/ 书籍/ 潮线/` 写死，无设置；与 PARA 的 `0-Inbox / 1-Projects / 2-Areas / 3-Resources / 4-Archives` 不重合 |
| 任务模型 | 任务是**独立笔记 + frontmatter `status`**，不是 Markdown 复选框，也不是 Obsidian Tasks 的 `- [ ] 📅` 语法 → 与 Tasks 插件、日记勾选框、Hearth 等待办入口**不互通** |
| 链接 | `[[标题]]` 按文件名解析，不看目录；法库同名笔记（如多个「索引」）会撞 |
| 新人门槛 | 首次打开「首次起航」，可一键装「示例航程」（仅当仓库无任务/日记；示例带 `example` 标签、不计统计，可在设置 › 数据清除） |
| 试用建议 | 已装在法库，可直接跑「首次起航」观察产物；索引只解析固定前缀路径（`kindOf`），不会读/改 PARA 笔记，但会在库根新起 `潮线/` 与对应目录。若只想评估效果，建议另开测试库或装示例航程，确认后再决定是否把真实笔记搬进去 |

## 注意事项 / 风险

- **0.9.x 试用版**：建仓 4 天、Windows 实测、macOS/Linux 未测；GitHub 全部 release 标 `prerelease`；无社区市场签名流程
- 界面**简体中文硬编码**，没有 i18n 基建（换语言无门）
- 文件夹与「`YYYY-MM-DD` 日记名」是硬约定，改文件夹名/改日记文件名会让笔记掉出索引
- 索引用文件名 `kindOf`，把笔记**移出固定目录即视为不存在**；同名跨目录会互相覆盖
- AI 权限只保护「代理愿意遵守」的部分；ACP 代理改过的文件**插件无法回退**
- 提醒是 `Notice` 弹窗（`ui/task-plus.js:699`），需要 Obsidian 开着才响
- 日历订阅与设备偏好不进仓库，多设备要各自添加
- 卸载插件后笔记仍在；本机存储里的偏好/对话/订阅残留不会被清理
- 文档引用的 `docs/AI接入.md` 在仓库中不存在（只有 `docs/笔记格式.md` 与媒体），相关内容以 README 与设置为准

## 关联

- Zotero Integration（`obsidian-zotero-desktop-connector`）：可选硬联动，只读它的设置与导入命令
- Obsidian 密钥库（`secretStorage`）：AI 密钥只存引用
- Dataview / Bases：笔记是标准 frontmatter，**可被索引**；但任务状态是属性而非复选框，不能当 Tasks 数据用
- 核心日记 / Periodic Notes：**无联动**，潮线用自己的 `日记/` 目录与文件名规则
- [Journal Partner](./Journal%20Partner.md)：同为「日记段落式记录」，但 Journal Partner 走核心日记路径与 `## Journal` 时间戳，潮线自建 `日记/` 与 `## 随手记`

## 待验证

- 首次起航后的实际产物：v0.9.7 已于 2026-11-15 手动装入法库 `.obsidian/plugins/tideline/`（`data.json` 仅 `{"clock":null}`），但法库根目录尚无 `日记/ 任务/ 潮线/` 等文件夹，说明**尚未跑完首次起航**；起航后会建哪些目录、是否装示例航程待实测
- 在 PARA 库改造成 `日记/YYYY-MM-DD` 后的实际体验（需用户授权另建测试库）
- 与 Obsidian Tasks / QuickAdd / Hearth 待办入口共存时是否产生重复笔记
- 1000/5000 篇沙盒性能（仓库自带测试脚本，未在本机跑）
- 中文标题含空格/特殊字符时 `[[标题]]` 链接的解析边界（`linkName` 只取文件名、去 `|` 与 `#` 之后，未见转义处理）

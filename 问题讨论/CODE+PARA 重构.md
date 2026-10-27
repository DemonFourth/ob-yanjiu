# CODE + PARA 重构：个人记录方法诊断与新方案

- **日期：** 2026-10-27
- **问题：** vault 内用 PARA 记录，插件类笔记打了 `#Obsidian` `#插件` 标签仍觉散落；记录后不再维护，需要时翻半天找不到；怀疑是否不适合 PARA
- **结论：** **不换方法。** 现有 PARA 骨架（`1-Projects` 80/80 篇活跃）保留不动，问题出在 CODE 的 **D（Distill 提炼）环节完全缺失**，导致 O（Organize）无法执行。方案是补全 CODE 并把 D 拆小到 2 分钟/篇
- **证据来源：** 本 vault 全库实测（1423+ 篇）、Forte 原版文章（fortelabs.com/blog/para）、本仓库 [Bases](../插件研究/Bases.md)、[Dataview](../插件研究/Dataview.md)

---

## 一、原始需求复述

> 我每次新建一个文档肯定是记录一些东西，无论记录什么那肯定是觉得对我现在或以后有帮助的东西，后续可以用起来。但实际情况，我记录后就扔在那了，后续不会再管，后续想起来再找半天。

这段话拆出四个事实，**新方案必须逐条接住**：

| 事实 | 含义 | 旧方法怎么处理 | 结果 |
| --- | --- | --- | --- |
| 「记录后就扔在那了，后续不会再管」 | **不会做维护性动作** | 两份手册都要求周日清空、周末搬文件、补 YAML | 全部落空 |
| 「后续想起来再找半天」 | 找回靠**临时的具体需求**驱动 | PARA 按「放哪」分，不提供「按需求找」 | 88% 堆在 Archives |
| 「肯定是有帮助的，后续可以用起来」 | 每条笔记都该有**兑现路径** | 存进去就算数，没有兑现机制 | 299/301 插件笔记无 description |

**核心矛盾：旧方法假设「你会持续整理」，而实际行为是「只做一次性判断」。**

---

## 二、vault 实测数据

### 2.1 全库分布（1423+ 篇）

| 目录 | 数量 | 占比 | 2026 年动过 |
| --- | --- | --- | --- |
| `4-Archives` | 1254 | **88%** | 190（其中 149 在 `01临时笔记`） |
| `1-Projects` | 80 | 5.6% | 80（**100%**） |
| `0-Inbox` | 28 | 2.0% | 28 |
| `3-Resources` | **18** | **1.3%** | 18 |
| `2-Areas` | **7** | **0.5%** | 7 |
| `88-Quartz` | 8 | 0.6% | 8 |

**读法：**
- `1-Projects` 80/80 篇全活跃 → **这是最健康的部分，不要动**
- `3-Resources`（本应是最多沉淀的地方）只有 18 篇 → 沉淀环节从未运行
- `4-Archives` 里 149 篇 `01临时笔记` 在 2026 年仍被翻阅 → **旧知识仍在被回查，不是死库**

### 2.2 内部构成

| `4-Archives` 子目录 | 篇数 | | `1-Projects` 子目录 | 篇数 |
| --- | --- | --- | --- | --- |
| `01临时笔记` | 771 | | `VibeCoding` | 39 |
| `00Obsidian使用` | 144 | | `Obsidian` | 26 |
| `03工具` | 139 | | `Cloudflare` | 8 |
| `04读书笔记` | 112 | | `Token API网关` | 5 |
| `05网页剪藏` | 38 | | `Windows 使用` | 2 |

### 2.3 元数据与连接质量

| 指标 | 数值 | 说明 |
| --- | --- | --- |
| `插件` 标签 | 138 篇，占比最高 | **大小写零混杂**（146 `Obsidian` + 138 `插件`，`grep -oP` 计数确认）→ 标签规范度极好，不是问题所在 |
| `description` 填写率 | 全库 122 篇 | **插件笔记里仅 2 篇有内容**（299 篇为空） |
| `3-Resources` 的 `description` | 18 篇里 **3 篇** | 沉淀质量也不高 |
| `status` 字段 | **全库仅 5 篇** | 且 3 篇是手册自身 → `00-Home.md` 三个面板全空的原因 |
| 插件笔记零链接 | **85 / 138（62%）** | 笔记之间没有连接，靠 tag 也无法「连起来」 |
| `2-Areas` 子目录 | 只有 `Journal`（7 篇）在用 | `Memos` 建了但空；`Trading`/`Decision-Logs` 从未建立；Thino 插件未安装 |

### 2.4 插件笔记散落在 7 个位置

| 位置 | 篇数 | 按设计该不该在这 |
| --- | --- | --- |
| `4-Archives/00Obsidian使用/插件/` | 101 | 旧系统遗留，`001` 指南明说「已经在那里了，不动」 |
| `1-Projects/Obsidian/插件/` | 17 | 指南第 425 行要求搬 `3-Resources/01-Tools/`，未搬 |
| `0-Inbox/` | 13 | 指南第 339 行要求「每次处理完是空的」，实际囤 27 个 md |
| `1-Projects/VibeCoding/` | 3 | 合理 |
| `3-Resources/01-Tools/` | 1 | 应是主仓库却只有 1 篇插件笔记 |
| `4-Archives/03工具/` + `.trash/` | 3 | 无所谓 |

**注意：`3-Resources` 是按「资料类型」（Tools/Tech/SOP）分的，而 Forte 原版的 Resources 是按「主题」分的** —— 138 篇插件笔记本该在「Obsidian 插件」这一个主题下。

---

## 三、PARA 原版定义（Forte 一手来源）

来源：[The PARA Method — Forte Labs](https://fortelabs.com/blog/para/)；[全文转载](https://tool.lu/vi_VN/article/4Fh/preview)

### 3.1 四个字母

| 字母 | 原词 | Forte 原话 | 关键属性 |
| --- | --- | --- | --- |
| **P** | Projects | "short-term efforts... with a certain goal in mind" | 有目标、有终点、有截止日期 |
| **A** | Areas | "responsibility... require ongoing attention" | 需长期维持的**标准**，无终点 |
| **R** | Resources | "topics you're interested in" | 按**主题**组织的素材 |
| **A** | Archives | "no longer active" | 前三者的不活跃项，**是状态不是终点** |

### 3.2 两个容易被误读的点

**① PARA 是光谱，不是流水线**

Forte 原话：

> "Actionability is not black or white. It is instead a gradient, a spectrum that should be hidden or revealed depending on the context."

四个位置的排序 = 离行动的距离：**Projects 最近 → Areas 次之 → Resources 再远 → Archives 最远**。笔记会随你的行动变化在四层间移动。

**② P 与 A 的区分是原版最强调处**

Forte 在原文中专门写道：

> "After much trial and error, and seeing many people struggle to differentiate between them, I've come to believe that even the smallest confusion between these two categories is a deeply rooted cause of many personal productivity problems."

原版层级是**归属关系**而非时间顺序：

> Blog post（任务）→ 属于 Project「product X launch」→ 属于 Area「Product Development」

判定法：Project = 有开始有结束；Area = 持续的运营职责，无结束日期。

**③ Resources 按主题，Projects/Areas 按责任** —— 只有 Resources 是主题维度，所以「把同类聚在一起」在 PARA 里只能靠 Resources 实现。

### 3.3 PARA 只是 CODE 的一步

| CODE | 环节 | PARA 的角色 |
| --- | --- | --- |
| **C**apture | 捕获（暂不分类，零摩擦） | —— |
| **O**rganize | 组织 | **PARA 就是这一步的实现** |
| **D**istill | 提炼（渐进式总结） | —— |
| **E**xpress | 表达 | —— |

业界已有共识表述：「**PARA 仅仅是 CODE 中 Organize 这一步**」。

---

## 四、诊断：病根是 D 缺失，不是 O 出错

| CODE 环节 | 本 vault 状态 | 实测证据 |
| --- | --- | --- |
| **C** 捕获 | ✅ **已达标** | 1423 篇零摩擦入 Inbox，正是原版要求的「暂不分类」 |
| **O** 组织 | ⚠️ **卡住** | Inbox 28 篇堆积；`3-Resources` 仅 18 篇 |
| **D** 提炼 | ❌ **完全缺失** | 插件笔记 299/301 无 `description`；`3-Resources` 18 篇仅 3 篇有 |
| **E** 表达 | ⚠️ 弱 | `88-Quartz` 8 篇（但 2026 年回查旧笔记 190 篇也算 E） |

**因果链：**

```
D 缺失（一篇都没加工过）
   ↓
O 无法执行（没读懂一篇笔记，就不知道它属于哪个领域）
   ↓
全堆在 Inbox / Archives
   ↓
1423 篇里 88% 在 Archives
   ↓
需要时搜不到（笔记里没有你自己的话）
```

**「散落」是症状，「不提炼」是病根。**

### 4.1 为什么两份手册会导致这个局面

| | `000-系统运转操作手册.md` | `001-精简工作流与执行指南.md` |
| --- | --- | --- |
| 体量 | 209 行 | 464 行 |
| 定位 | 设计蓝图 + **封板令**（「未来 90 天内严禁修改目录结构」） | 可执行精简版（自称「今天就能上手的 3 步流水线」） |
| 要求 | 预建 17 个子目录、5 个模板、4 个 Prompt、status 生命周期 | 预建 5 个子目录、周日清空、1 小时搬完 Projects |
| 目录结构 | `3-Resources` 下 Raw/Failures/Notes/SOP/Evergreen/Reference | `3-Resources` 下 01-Tools/02-Tech/03-Learning/04-SOP/05-Clippings |

**两份互相冲突**（000 要 status，001 第 289 行写「❌ 不需要区分 warm/cold/dead/archived」），且 `00-Home.md` 仍按 000 的 status 口径查询 → **三个面板全空**（全库仅 5 篇有 `status:`，3 篇还是手册自身）。

**两份都假设「你会持续整理」**：000 要求「0-Inbox 每周日强制清空」，001 要求「周日处理 30 分钟」+「把 1-Projects 一次性搬完（1 小时）」。实测 Inbox 常年 28 篇、17 篇插件笔记从未搬过 —— **流程是按「理想执行者」写的，没针对实际使用习惯设计**。

---

## 五、新方案：CODE 补全 + PARA 微调

### 5.1 原则

> **方法从实际行为反推，不要求用户适应方法。**

三处关键改动：

| | 原做法 | 新做法 |
| --- | --- | --- |
| 分流时机 | 记录时立刻分 | **读完一篇分一篇**（刚读过，判断最准） |
| 分流粒度 | 138 篇逐篇找 PARA 位 | **一次 10 篇**，一月清 40 篇 |
| 提炼 | 无 | **两行**（不是完整模板） |

### 5.2 完整流程

```
看到有用的东西
   │
   ▼
C 捕获：Ctrl+N → 0-Inbox
   零摩擦。贴链接 + 第一反应。
   ★ 不分类、不打 tag、不写 description
   │
 ……攒到约 10 篇，或某天突然需要某类东西 ……
   │
   ▼
D 提炼（一次只处理一篇！关键改动）：
   读 30 秒 → 正文最上面加两行：

   > 这玩意是干嘛的：一句话
   > 我什么时候会想用它：当我 ___ 时

   ★ 就这两行。不需要模板、不重写全文、不打 tag
   │
   ▼
O 分流（刚读完，判断最准）：
   ├─ 正在做这件事 → 1-Projects/<事名>/
   ├─ 以后会查、感兴趣的主题 → 3-Resources/<主题>.md
   ├─ 关于你自己的 → 2-Areas/Journal
   └─ 没价值 → 删
   │
   ▼
E 表达：88-Quartz 发布，或解决问题时调用
```

**两行是双倍回报：**
- 「这玩意是干嘛的」→ 3 个月后搜得到
- 「我什么时候会想用它」→ **直接就是未来的检索词**

### 5.3 渐进式总结（Distill 的原版形态）

Forte 的 Distill 不是一次写完，而是**每次回访加一层**：

| 层 | 动作 | 成本 |
| --- | --- | --- |
| Layer 1 | 保存原文 | 0 |
| Layer 2 | 加粗关键句 | 10 秒 |
| Layer 3 | 高亮核心观点 | 30 秒 |
| Layer 4 | **用自己写一段执行摘要**（置笔记开头） | 2 分钟 |

**`description` 就是 Layer 4。** 本 vault 只在 `Learning Note Template` 里定义了它，而该模板实际使用极少 → 138 篇插件笔记全停在 Layer 1。

**这解释了「记完就扔」：Layer 4 是个需要 2 分钟的仪式，一次性对 138 篇做不可能，于是永远停在 Layer 1。** 拆成一次一篇 10 篇即可执行。

### 5.4 PARA 各目录的处理

| 目录 | 处理 | 理由 |
| --- | --- | --- |
| `1-Projects` | **完全保留** | 80/80 篇 2026 年活跃，最健康的部分 |
| `2-Areas` | 保留 `Journal`；**不建** `Trading`/`Decision-Logs`/`Memos` | 001 的四子目录是通用模板预设，非原版定义；Thino 未装，Memos 功能已被 Journal Partner 覆盖 |
| `3-Resources` | 保留；**改为按主题组织**（原版 Resources 即主题制） | 现按资料类型分（01-Tools/02-Tech），与原版主题制不符；18 篇时不分子目录 |
| `4-Archives` | **不动** | 001 第 44 行明说旧系统遗留「已经在那里了，不动」；149 篇旧知识 2026 年仍被回查，是活资产 |
| `0-Inbox` | 保留；**取消「周日清空」任务** | 改为「读到哪篇提炼哪篇」的工作面 |
| `00-Home.md` | 三个面板按 `status` 查 → 实际全空 | **次要问题**：先把 D 做起来，首页自然有内容可显示，否则修好查询也是空的 |

### 5.5 A / R 的判据（针对本 vault 落地）

| | 原版判据 | 本 vault 落地 |
| --- | --- | --- |
| **P** | 有没有交付物 | 有终点 → `1-Projects/<事名>/` |
| **A** | 要不要维持标准（"a standard, maintained indefinitely"） | 「个人成长」→ `2-Areas/Journal`（唯一在用的 Area） |
| **R** | 会不会持续往这个主题加东西（"a topic or theme of ongoing interest"） | 「Obsidian 插件」「思维导图」等主题 → `3-Resources/<主题>.md` |

**Inbox 归位决策树：**

```
一篇笔记进 Inbox
   │
   ├─ 我现在正在做这件事？且有交付物？→ 1-Projects/<事名>/
   ├─ 我对它「负责」吗（要维持标准）？ → 2-Areas/<那个责任>/
   ├─ 我以后会因这个主题想起它？        → 3-Resources/<主题>.md
   └─ 现在完全看不出来 → 留在 Inbox
         ★ 这是原版的合法状态，不是失败
```

### 5.6 「主题文件」形式（待验证）

原版 Resources 是主题制。本 vault 提案：**一个主题 = 一个 `.md` 文件，不是文件夹**。

```
3-Resources/
  ├── Obsidian插件.md      ← 一个主题一个文件，标题分层
  ├── 思维导图.md
  └── 画图工具.md
```

好处：找东西 = 打开一个文件（比翻文件夹快）；同类可横向对比；不维护目录结构。
前提：每条笔记必须有「这玩意是干嘛的」一句，否则文件内 138 条仍是剪藏。

---

## 六、明确的「不做」清单

| 不做 | 理由 |
| --- | --- |
| 换 Zettelkasten | 原版要求原子化 + 持续链接；本 vault 85/138 零链接、62% 孤岛 → 不具备维护链接的习惯 |
| 换 Johnny.Decimal | 缺的不是「定位」，是「沉淀」；再加编号层是加复杂度 |
| 预建子目录 | `3-Resources` 才 18 篇，分类成本 > 收益 |
| `status` 生命周期 | 全库仅 5 篇有该字段，`00-Home.md` 三面板因此全空 |
| 批量给 138 篇补 frontmatter | 不给自己派批量维护的活 |
| 周日清空 Inbox | 清不动就别清；Inbox 不是犯罪现场 |
| 每篇都写完整摘要 | 只在**要沉淀它**时才写 |
| 动 `4-Archives` 的 101 篇插件笔记 | 旧系统遗留，且 149 篇旧知识 2026 年仍被回查 |

---

## 七、待验证事项

| 事项 | 说明 |
| --- | --- |
| 主题文件形式 | 138 篇插件笔记迁入 `3-Resources/Obsidian插件.md` 单文件，验证「打开一个文件能否快速定位」是否成立 |
| `00-Home.md` 三面板 | 改为按内容（`1-Projects`/`0-Inbox`/`3-Resources` + mtime 排序）查询后，是否仍有必要引入 status |
| 两份手册归档 | `000`（设计蓝图 + 封板令）与 `001`（可执行指南）冲突，建议归档到 `4-Archives/` 只留一份短的新方法文档 |
| `3-Resources` 是否平铺 | 现 5 子目录 vs 主题平铺，待主题文件验证后再定 |
| 提炼节奏 | 一次 10 篇 / 30 分钟是否可持续，需实跑 2 周后回看 |

---

## 八、结论

1. **不换方法。** PARA 骨架保留（`1-Projects` 80/80 篇活跃是最强证据）。
2. **用 CODE 补全流程。** PARA = CODE 的 O 步；C 已达标、O 卡住、D 缺失、E 弱。
3. **把 D 拆到 2 分钟、一次一篇。** 只写两行（是什么 / 什么时候想用它）。
4. **不做批量整理。** 整理挂在「提炼完这一篇」上，不挂日程上。
5. **「散落」靠看见解决，不靠搬家。** 后续可考虑一个跨目录的主题视图（`.base`），把同主题笔记聚起来看。

---

*研究时间：2026-10-27*
*数据来源：本 vault 全库实测（find/grep 计数）、Forte 原版文章、Obsidian Bases 官方 Functions 文档*

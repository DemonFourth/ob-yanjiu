# kepano-obsidian 研究

- **仓库**：https://github.com/kepano/kepano-obsidian （作者 Steph Ango / kepano，Obsidian CEO）
- **取证方式**：本机 `git clone --depth 1` 到临时目录后逐文件实读（`C:\Users\28050050\AppData\Local\Temp\kepano-vault`），非二手摘要
- **研究日期**：2026-11-02
- **仓库元数据**（GitHub 仓库页实测）：4.7k stars、375 forks、默认分支 `main`、**MIT**、topics `markdown`/`obsidian`；最后一次提交 `2026-01-08 16:01 -0800 "Update attachments"`（仍在维护）

## 一、它是什么

README 全文只有两句定位 + 三步上手（逐字）：

> My personal [Obsidian](https://obsidian.md/) vault template. A bottom-up approach to note-taking and organizing things I am interested in. It is in no way dogmatic, just one example of how you can use Obsidian. Take the parts you like and tailor them to your needs.
> See the article [How I use Obsidian](https://stephango.com/vault) on my site for a detailed explanation of this vault structure.

上手：下载 zip → 解压 → 在 Obsidian 里把该文件夹作为**新 vault** 打开。即「一个可直接打开的样例库」，不是插件、不是脚手架。

## 二、规模与结构（实测计数）

```
kepano-obsidian/
├── .obsidian/          6 个 json（无 plugins/、无社区插件、无主题）
├── Attachments/        1 个文件
├── Categories/        21 个 .md   ← 分类索引页
├── Clippings/          3 个 .md   ← 网页剪藏
├── Daily/              2 个 .md   ← 日记
├── Notes/              5 个 .md   ← 长期笔记/项目
├── References/        19 个 .md   ← 人物/作品/地点等对象
├── Templates/         52 个 *Template.md + Bases/30 个 .base
├── Readme.md  LICENSE  .gitignore
```

- 全库 **103 个 `.md` + 30 个 `.base`**，是一份**演示库**（内容极少，结构极完整）。
- `.obsidian/core-plugins.json` 只开核心插件：`bases: true`、`templates: true`、`daily-notes: true`、`zk-prefixer: true`、`workspaces`、`bookmarks`、`tag-pane`、`page-preview`、`backlink`；**关闭** `outgoing-link`、`word-count`、`slash-command`、`properties`、`footnotes`、`publish`、`sync`、`webviewer`。
- 其余配置逐项照抄即可用：
  - `app.json`：只有 `attachmentFolderPath: "Attachments"` + `alwaysUpdateLinks: true`
  - `daily-notes.json`：`folder: Daily`，`template: Templates/Daily Note Template`
  - `templates.json`：`folder: Templates`
  - `zk-prefixer.json`：`format: "YYYY-MM-DD HHmm"`、`template: Templates/Journal Template`（→ 流水记录按「日期+时刻」命名，这是他的 Journal 入口）
  - **`types.json`（关键）**：44 个 frontmatter 属性的类型登记表，其中 `created/last/date/published/birthday/acquired/start/end/purchased: date`、`rating/year/pages/shares/price/sqft...: number`、`categories/genre/author/director/topics/tags...: multitext`。**这就是「Bases 把 frontmatter 值当日期还是字符串」的决定处**——回答了 [Bases 嵌入模板与日期标签筛选](../问题讨论/Bases%20嵌入模板与日期标签筛选.md) 里我标的「YAML 日期值类型未核验」：类型由这份登记表钉死（UI 侧对应「文件属性」里给属性设类型）。

## 三、三层骨架（本仓库最值得抄的地方）

| 层 | 载体 | 机制 |
| --- | --- | --- |
| ① 分类层 | `References/`、`Notes/`、`Clippings/` 每篇的 frontmatter `categories: ["[[Movies]]"]` | **用「指向分类笔记的链接」做分类，而不是用 tag** |
| ② 模板层 | `Templates/*Template.md`（52 个） | 核心模板插件 `{{date}}` 在插入时把日期**烘焙进 frontmatter**（`created: {{date}}`、`last: {{date}}`、`date: {{date}}`、`acquired: {{date}}`） |
| ③ 查询层 | `Templates/Bases/*.base`（30 个） | 每个分类一张表，顶层 `filters` 收窄 + 多视图；分类页只做一件事：嵌 base |

`Categories/Movies.md` 的全文（这就是他全部「主题索引页」的样子）：

```markdown
---
tags:
  - categories
---
## Favorites

![[Movies.base#Favorites]]


## Last seen

![[Movies.base#Last seen]]
```

- 46 处 `![[X.base]]` 嵌入引用，其中 **25 处带 `#视图名`** —— 官方 `Views.md` 说的「不带 `#` 时用视图列表第一个、带 `#` 指定视图」在实战里被大量使用。
- **零个 ` ```base ` 代码块**（`grep '^```base'` 全库 0 命中）。作者选了「独立 `.base` 文件 + 嵌入」而非「笔记内 base 代码块」：一处维护、多处复用。这与上一轮我给的方案是两条并行路线，不是对错。

## 四、六种可复用范式（逐条带出处）

### A. 分类索引（基础型，18 个 base 同一套路）

```yaml
filters:
  and:
    - categories.contains(link("Movies"))   # 或裸写 categories / note.categories，两种等价
    - '!file.name.contains("Template")'     # 排除模板本身（模板也带 categories）
```
出处：`Templates/Bases/Movies.base:1-4`、`Books.base:1-4`、`Albums.base:1-4` 等。
注意 YAML 里以 `!` 开头的表达式**必须整体加引号**（否则被当 YAML 标签），全库写法都是 `'!file.name.contains("Template")'`。

### B. 宿主驱动视图（一个 base 服务 N 篇笔记）——本仓库的核心技巧

同一张 base 里再开一个视图，用 `this` 反向筛选，然后把**这个视图**嵌到别的笔记里：

```yaml
views:
  - type: table
    name: Author
    filters:
      and:
        - list(author).contains(this)     # this = 嵌入该视图的那篇笔记
```

- 实测 **44 处** `list(x).contains(this)` / `containsAny(this…)` / `hasLink(this)`，覆盖 `Albums/Books/Clippings/Events/Games/Meetings/Movies/Places/Podcast episodes/Products/Shows/Trips/Map/Genre`。
- 使用效果见 `References/Steph Ango.md` 正文：

```markdown
## Clippings
![[Clippings.base#Author]]
## Meetings
![[Meetings.base#Person]]
```
  `References/Kevin Kelly.md` 更狠：`![[Books.base#Author]]` + `![[Clippings.base#Author]]` + `![[Podcast episodes.base#Guest]]` 三段拼出一个「人物主页」。
- **配套有 18 个「嵌 base 的模板」**（实测：`grep -l "\.base" Templates/*.md` = 18，形态=frontmatter + 一行嵌入，最短的 `Meetings List Template.md` 连 frontmatter 都没有）。按驱动方式分三组：
  - **类型/标签宿主**（frontmatter 只有自我标记的 `tags:`）：`Genre`→`![[Genre.base]]`、`Movie Genre`→`![[Movies.base#Genre]]`、`Music Genre`→`![[Albums.base#Genre]]`、`Video Game Genre`→`![[Games.base#Genre]]`、`Place Type`→`![[Map.base#Type]]`+`![[Places.base#Type]]`、`Meeting Type`→`![[Meetings.base#Type]]`、`Product Type`→`![[Products.base#Type]]`、`Meetings List`→`![[Meetings.base#Person]]`
  - **对象宿主**（`categories:` + `type:` 属性，被查询侧当关系值引用）：`Author`→`![[Books.base#Author]]`、`Actor`→`![[Movies.base#Actor]]`、`Director`→`![[Movies.base#Director]]`、`Musician`→`![[Albums.base#Artist]]`、`People`→`![[Meetings.base#Person]]`、`Game Studio`→`![[Games.base#Studio]]`、`Podcast`→`![[Podcast episodes.base#Show]]`、`City`→一次拼三张表 `![[Trips.base#Location]]`+`![[Map.base#Location]]`+`![[Places.base#Location]]`
  - **时间宿主**：`Daily Note`→`![[Daily.base]]`、`Monthly Note`→`![[Daily.base#Monthly]]`（月记复用同一个 Daily.base 的另一视图，另带 `aliases`/`previous`/`next` 三个属性做月份翻页）
  ⚠ 第一组模板 frontmatter 里的 `tags: genres` / `movies/genres` / `places/types` 是**宿主页的自我标记**（"本页是类型页"），不是被查文档的标签——别误读成查询条件。

- 另注意 `categories` 在模板里有**两种写法并存**：`Author Template.md` 是标量 `categories: "[[People]]"`，`City`/`Director`/`Actor` 是列表 `- "[[People]]"`；查询侧 `categories.contains(link("People"))` 在标量上走 String 子串实现、在列表上走元素比较实现（本机 asar 两套 `contains`），两种是否都能命中未实测。
- `Genre.base` 直接把这种宿主驱动写成整个 base 的顶层 filter（`Templates/Bases/Genre.base:3` `list(genre).contains(this)`），于是 `References/Sci-fi.md`、`References/Jazz.md` 这类类型笔记只要 `![[Genre.base]]` 就自动生成自己的清单——**驱动量是被引用的笔记对象，不是字符串**，所以标题不受限。

### C. 日期索引（回答上一轮那个问题的实战版）

`Daily/2023-09-12.md` 正文就一行 `![[Daily.base]]`，而 `Templates/Bases/Daily.base:1-7` 是：

```yaml
filters:
  or:
    - file.name.contains(this.file.name)
    - created.toString().contains(this.file.name)
    - start.toString().contains(this.file.name)
    - end.toString().contains(this.file.name)
    - file.links.contains(this.file)
```

即「**文件名/创建日/起止日含本篇笔记名（日期），或出链指向本篇**」的全部文件。三个收获：

1. **零烘焙**：一份 base 服务所有日记，靠 `this.file.name` 动态取日期，不需要模板把日期写死（比我上轮推荐的「模板烘焙 `{{date}}`」更省维护）。
2. **`created.toString().contains(...)`** 是规避日期类型比较的通用招法：把日期属性转成字符串再子串匹配，`YYYY-MM-DD HH:mm` 里天然含 `2023-09-12`。
3. 每个视图再补 `file.name != this.file.name` 把自己排除掉，并用 `'!file.tags.contains("daily")'` + `'!file.tags.contains("monthly")'` 把日记/月记本身踢出结果集（`Daily.base:22-24`）。

另有独立的时间轴入口：`Journal.base:1-6` = `tags.contains("journal")` + 排除 Template，配 zk-prefixer 的「日期+时刻」命名；`Daily.base#Monthly` 视图被单独嵌进月度笔记。

### D. 反向链接 / 相关性

| 需求 | 出处 | 写法 |
| --- | --- | --- |
| 谁链向我 | `Backlinks.base:3` | `file.hasLink(this)`（正是官方对 `file.backlinks` 性能建议的落地） |
| 最近 20 条 | `Backlinks.base:26-28` | 第二个视图 + `limit: 20` |
| 谁和我「话题相近」 | `Related.base:6` | `list(this.file.links).filter(list(file.links).containsAny(value)).unique()` 求出链交集，再按 `formula.LinksOverlap > 2` 或双向 `hasLink` 收窄 |
| 附件是否被用过 | `Attachments.base:11,30` | `formula.links: file.backlinks` + 视图筛 `formula.links.isEmpty()`（未用附件清单） |
| 某地点/场所相关旅行 | `Map.base:45` | `list(loc).containsAny(this.related)` —— ⚠ `this.related` 未见于官方 Functions 文档，**未核验**（同类还有 `Places.base:103` 的 `this.topics`） |

### E. 属性计算（formulas 段做「派生列」）

```yaml
formulas:
  Age: (now() - birthday).years.floor()                    # People.base:6
  Owned: ((now() - acquired).months).round()               # Products.base:6
  totalUses: monthlyUses * formula.Owned.round()           # Products.base:7
  perUse: (price / formula.totalUses).toFixed(2)           # Products.base:8
  Embeds: if(file.embeds[0].containsAny("jpg","gif",...), file.embeds[0])   # Everything.base:2
  Date: if(created, created, if(start, start))             # 取值兜底/合并两列
```

- 「单价 / 使用次数」这套就是 README 那篇 [Buy wisely](file:///C:/Users/28050050/AppData/Local/Temp/kepano-vault/Clippings/Buy%20wisely.md) 剪藏的可执行版：`Products.base#Cost per use` 视图 + 剪藏页里 `![[Products.base#Type]]`、`![[Products.base#Cost per use]]` 双向引用。
- **相对日期确实能用**：`Ratings.base:30` 的视图筛 `last > now() - "60d"` —— duration 字面量写成带引号的 `"60d"`，日期之间可用 `>` 比较。这条**修正**上一轮我标注的「日期对象比较是否被接受=未核验」。
- 全库 **0 处 `today()`**（`now()` 3 处）。作者没走「今天」这种相对锚点，而是走 `this.file.name` + 日期属性字符串。

### F. 卡片视图与地图视图

```yaml
views:
  - type: cards
    name: Images
    filters: { and: [ this.file.hasLink(file) ] }   # 本篇嵌入的图片
    order: []
    image: file.file          # File 对象直接作图源
    imageFit: ""              # 另一视图用
    cardSize: 70
  - type: map
    coordinates: note.coordinates     # 经纬度来自 frontmatter（types.json 里是 multitext）
    defaultZoom: 2
    markerIcon: formula.Icon          # 图标从「类型笔记」的属性里取
    markerColor: formula.Color
```
`Map.base:1-4` 的 `Icon/Color` 公式是 `list(type)[0].asFile().properties.icon` —— 先用 `asFile()` 把链接属性解析成 File，再点它的 `properties`，对应 [Bases](../插件研究/Bases.md) 记的 1.9.7+ `link.asFile()` 链路（注意 `file.properties` 不自动刷新）。
视图类型统计（30 个 base 共 75 个视图）：**table 68 / cards 4 / map 3**；无 kanban、无 `groupBy`、无 `summaries`（聚合靠 formulas + 表列，而不是官方 summaries 语法）。

## 五、语法层面的实测收获（可直接补进 Bases 研究）

1. `sort` 项的键**两种写法都有效且混用**：`- property: x` / `- column: x`（`Movies.base` 用 property，`Ratings.base:18`、`Projects.base:29`、`Evergreen.base:17`、`Posts.base` 用 column）。
2. 顶层还有 `display:`（`Genre.base:11-15`，属性名→显示名的简写表）与更常见的 `properties: {note.x: {displayName: …}}` 并存。
3. `order: []` 是合法的「不要列」（cards 视图只要图）。
4. 视图级可用键（实测出现）：`filters` / `order` / `sort` / `limit` / `columnSize` / `groupBy`(未出现) / `image` / `imageFit` / `cardSize` / `type` / `name`，map 专属 `coordinates` / `defaultZoom` / `markerIcon` / `markerColor`。
5. 属性引用可省 `note.` 前缀（`categories.contains(...)` 与 `note.categories.contains(...)` 同库并存），但 `file.` 前缀不可省。
6. `list(...)` 显式包装属性后再 `contains(this)`，是处理「多值链接属性」的固定句式。
7. 表达式里出现 `value` 作为 `filter()` 的隐式元素变量（`Related.base`）。

### 5.1 tag 的真实边界（2026-11-02 对下载副本实测）

- 103 篇 `.md` 中 **45 篇**有 frontmatter `tags`，**正文 0 个 `#tag`**；双链数量 frontmatter **134** / 正文 **75**——边主要写在属性里，不在正文。
- 21 个 `Categories/*.md` 全部只有 `tags: [categories]`；**该 tag 不被任何 base 消费**，只服务于核心标签面板的聚合浏览（导航标记，不是分类条件）。
- 类型/宿主页另有自我标记 tag（`genres`、`movies/genres`、`music/genres`、`places/types`、`products/types`、`meetings/type`、`events`、`conferences`、`journal`、`0🌲`…），同样不参与按对象的分类查询。
- **真正参与查询的 tag 只有 4 处**：`Journal.base:3` 的 `tags.contains("journal")`、`Evergreen.base:3` 的 `tags.contains("0🌲")`（两条扁平状态轴，都没有对应节点页）；`Daily.base:22-23/47-48/63-64` 的 `!file.tags.contains("daily"/"monthly")` 与 `Places.base:77` 的 `!tags.containsAny("cities","countries")`（排除法）；`Related.base:8` 的 `TagsOverlap`（相关性辅助公式）。
- 结论：**分类轴全部走链接**（20+ 张 base 无一例外写 `categories.contains(link("X"))`），tag 只承担 **状态标记、排除条件、相关性辅助** 三类用途。准确说法是「分类零 tag」，不是「零 tag」。

### 5.2 属性名是约定不是 schema（缺失属性的行为）

- `types.json` **不强制任何属性存在**：它只做两件事——① 当某属性出现时声明它的类型（`genre: multitext`），② 让 UI「文件属性」面板认识它。它不规定「每篇笔记必须有 `genre`」。
- 所以「某个文件没有 `genre`」是完全合法的状态。在 `list(genre).contains(this)` 中，缺失属性求值为空，`contains` 不命中，**该行不进结果**——不是报错、不是坏文件，只是「这篇笔记与宿主没有这条关系」。
- 推论：**一篇文件「有没有用」取决于它声明了几条边，而不是它符不符合某张表结构**。无 `genre` 的笔记进不了 Genre 视图，但若它带 `categories: ["[[Movies]]"]` 就进 Movies 视图；同篇笔记可同时出现在多个视图。
- **真正的坑是属性名必须逐字一致**：查询写 `genre`、笔记写 `genres`，视图会静默空掉——无校验、无报错，全靠约定。`types.json` 只定类型、不查存在性，帮不上这个忙。验证方法：给一篇无 `genre` 的笔记临时加 `genre: ["[[Sci-fi]]"]`，Genre 表立刻出现该行。

### 5.3 边数分布实证（2026-11-02 对下载副本）

- 51 篇非模板 `.md` 中，`categories` 有 23 / `genre` 有 6 / `rating` 有 12 / `created` 有 13 / `type` 有 10。
- 缺边集中在两类文件：**分类页/宿主页**（`Categories/*.md`、`Sci-fi.md`、`Jazz.md`、`Parks.md`、日记页——本就是「被查询的节点」而非「被查询的对象」）与**明确无该关系的对象**（`Catan.md` 无 `genre` 因为它是桌游不是影视）。
- 数据对象（References/Notes/Clippings/Daily 共 31 篇）边数分布：`Blade Runner` 5、`Out of Control` 6、`Kyoto` 5、`Futurama` 4；也有 `Well Made.md` 只有 `categories`+`rating` 的薄对象。
- 结论：**「查得到/查不到」是按边分桶的，不是二元的**。缺一条边 = 少进一个视图，不是「找不到」；只有零边且无任何视图匹配才真正不可见。**数据完整性靠「模板让约定落地」而非手动逐篇补齐**；且**边 = 真实关系**，缺边不硬补（`Catan` 无 `genre` 是合法的，硬塞 `genre: [[Sci-fi]]` 反而让它进错表）。

## 六、对法库可迁移什么（仅方案，未改动用户 vault）

> 本节是**应用建议**，不是仓库自身的逻辑；要理解这套库为什么这么转，看第八节「内在逻辑」。迁移与否取决于个人取舍，与本文结论无关。

| 可迁移项 | 落到本库的做法 | 依据 |
| --- | --- | --- |
| **日期索引页** | 抄 `Daily.base` 的 or 五条（把 base 建成独立文件、日记/日期笔记里 `![[Daily.base]]`），比烘焙方案少维护 | 范式 C |
| **主题页自动清单** | 抄 `Genre.base`：整张 base 顶层 `list(<分类属性>).contains(this)`，主题笔记（`obsidian.md`）只嵌 `![[X.base]]` | 范式 B |
| **分类改成链接式** | 现库用 tag 分类；kepano 用 `categories: ["[[Obsidian]]"]` 链接 + 属性类型 `multitext`。这与 [CODE+PARA 重构](CODE%2BPARA%20重构.md) 记的病根（85/138 零链接）正面对上：**他的整套可检索性建立在「链接」上**，tag 只用于 `journal`/`daily`/`0🌲` 这类状态 | 三层骨架 + `types.json` |
| **属性类型登记** | 若把 `created` 交给 Bases 排序/筛选，需在「文件属性」里把它设成日期类型（会写进 `.obsidian/types.json`），否则类型解释不一致 | 第二节 |
| **模板烘焙日期** | 他用 `{{date}}` 写进 frontmatter（`created: {{date}}`），本机由 Linter 写 `created`——两套口径别叠用，选一个 | ② 模板层 |
| **人物/地点主页** | 多视图嵌同一笔记（`Books.base#Author` + `Clippings.base#Author`）；本库插件研究可用 `![[插件汇总.base#…]]` 改造 | 范式 B |

## 七、边界（不要误当成方法论）

- README 自陈 "in no way dogmatic, just one example"；库内 103 篇是演示数据，**不代表可规模化的数据量**（他本人真库更大，公开的是模板）。
- 零社区插件：所有能力来自核心 Bases + Templates + Daily notes + zk-prefixer，因此**没有** Dataview/Templater 相关机制可参考。
- 无脚本、无自动化、无 git 工作流文件（`.gitignore` 只忽略 Obsidian 缓存类）。
- 未见 ` ```base ` 代码块用法，故「代码块形态是否支持 `formulas:`/`groupBy:`」在本仓库**仍无证据**（沿用上一轮的待实测项）。

## 八、内在逻辑（原理层，与任何具体 vault 无关）

把前面所有取证压成一句话：**在这套库里 `base` 是函数、`this` 是入参、宿主页是调用点、模板是宿主页的构造器。** 支撑这句话的五个机制：

1. **分类是图里的节点，不是目录**。一篇电影笔记不靠所在文件夹表达身份，而是声明 `categories: ["[[Movies]]"]`——`Movies` 本身也是一篇笔记。于是「类」有身份、有页面、可被链接、可被反查。
2. **查询比较的是对象，不是字符串**。`list(genre).contains(this)` 里 `this` 是一个 File 对象，链接属性存的也是解析后的 File。所以类页改标题自动跟随、可挂 aliases，且**类页叫什么与查询逻辑无关**——这是它比「按标签名匹配字符串」强的根因。
3. **一个 base 不是报表，是一组视角**。`Movies.base` 九个视图（All/To-watch/Favorites/Last seen/Actor/Genre/Director/Soundtrack/Theater）共用同一份顶层 filter，每个视图只换「从哪个对象的立场看」。**数据一份，入口多个**，加一类视角不新增任何文件。
4. **模板只负责两件事：钉住关系 + 指一个视角**。18 个嵌 base 的模板里没有一个含数据：`Author Template.md` 写 `categories: "[[People]]"` + `type: ["[[Authors]]"]`（钉关系），再 `![[Books.base#Author]]`（选视角）。插完改名，这篇就自动成为一张活的主页。
5. **写入侧钉一次，读取侧永不维护**。日期在创建时用 `{{date}}` 烘焙进 frontmatter、属性类型由 `types.json` 钉死；此后所有清单都是查询结果。全库**没有任何一张手工维护的目录页**——`Categories/*.md` 看起来像目录，实际只有一行嵌入。README 说的 "bottom-up" 就是这个意思：不先设计分类树，先让对象声明归属，视图自然长出来。

由此得到三条可检验的设计性质：① 删掉任何一篇类页，只丢视角，不丢数据；② 新增一类归属，只改文档的一个属性，不改任何查询；③ 同一篇笔记可以同时出现在任意多个视图里，无需复制。

代价也清楚：Bases 公式无跨行 join（`Related.base` 只能用 `list(this.file.links).filter(list(file.links).containsAny(value))` 近似求交集）；`this` 只在嵌入态有意义，直接打开 base 时锚点会漂；`filters` 每次扫全库（无 `from` 收窄）；`file.backlinks`/`file.properties` 不自动刷新。

## 九、一条链路讲透（教学版，逐文件可核对）

### 第 0 步：这个库里没有「清单」这种东西

大量笔记正文是空的：`References/Blade Runner.md`、`References/Obsidian.md`、`Notes/2023 Japan Trip.md` 都只有 frontmatter。这不是没写完，是设计——**清单不落盘**。

### 第 1 步：frontmatter 写的不是标签，是「边」

`Blade Runner.md` 的属性值全是 `[[双链]]`：`categories: ["[[Movies]]"]`、`genre: ["[[Sci-fi]]"]`、`director: ["[[Ridley Scott]]"]`、`cast: ["[[Harrison Ford]]"]`。这四个目标各自都是一篇真实笔记。所以这几行不是在打标签，是**从这部电影往外画四条边**，整库=节点+存在 frontmatter 里的边（`file.links` 明确含 frontmatter 链接，所以图谱视图能看见）。

### 第 2 步：节点页是一个「问题」，不是一份答案

`References/Sci-fi.md` 全文 5 行：`tags: genres` + `![[Genre.base]]`。它不列科幻片，只挂一张表，而这张表问的是「**谁的 genre 边指向我**」，答案就是 `Genre.base:3` 的 `list(genre).contains(this)`。`this` 是**对象**不是字符串，所以同一份 base 挂在不同宿主上出不同清单 —— **base 是问题，宿主笔记是参数**。

### 第 3 步：模板 = 把新节点接进图里的动作

`Templates/Genre Template.md` 与 `References/Sci-fi.md` **逐字相同**。模板的职责不是给笔记套格式，是「建一个节点页」：插模板 → 命名 Sci-fi → 此后任何电影只要写 `genre: ["[[Sci-fi]]"]` 就自动出现在这页上。18 个嵌 base 的模板 = 18 类节点。

### 第 4 步：三种表，差别只在 filter 里写不写 `this`

| 表 | filter | 语义 | 挂在哪 |
| --- | --- | --- | --- |
| `Movies.base` 顶层 | `categories.contains(link("Movies"))` | 全集（类名写死） | `Categories/Movies.md` |
| `Movies.base#Genre` | `list(genre).contains(this)` | 节点（指向我的） | `References/Sci-fi.md` |
| `Movies.base#Favorites` | 顶层 + `note.rating > 6` | 镜头（同批数据另一切法） | 主页/任意页 |

所以「报表」不是文件，是 base 里的一个 view；`Movies.base` 九个 view = 看同一批电影的九种立场。

### 第 5 步：日期只是同一模式的另一份实现

`Daily/2023-09-12.md` 正文只有 `## Notes` + `![[Daily.base]]`。Daily.base 问「谁和我同一天」，五条 `or` 是五种命中方式（名字含我 / `created` 含我 / `start` 含我 / `end` 含我 / 边指向我）。**类型页与日期页不是两套系统**，都是「宿主驱动查询」；区别只在类型靠边匹配、日期靠字符串包含——因为日期没有独立节点，日记页自己就是那个节点。

### 第 6 步：节点还能携带渲染参数，被别人的查询读走

`References/Parks.md`（地点类型节点）带 `icon: trees`、`color: green`；`Map.base` 的 formula `list(type)[0].asFile().properties.icon` 先把某地点的 `type` 链接解析成 File，再读那篇类型笔记的属性当**地图标记的图标与颜色**。即类型节点不只分类事物，还定义这类事物在视图里长什么样——改 `Parks.md` 的 color，地图上所有公园标记一起变。

### 第 7 步：两个隐形前提

1. **写入时把值做成可比较的形状**：模板里 `created: {{date}}` 在插入瞬间被替换成真实日期；`.obsidian/types.json` 把 `created` 钉成 date、`rating` 钉成 number。缺了这两步，`last > now() - "60d"`、按 `created` 排序、`(now()-birthday).years.floor()` 都不成立。
2. **零社区插件**：`.obsidian` 只有 6 个 json、无 `plugins/`，整套只用核心 Bases + Templates + Daily notes + zk-prefixer。

### 压缩成一句

**不维护清单，只维护关系；清单永远是关系的投影。** 文件夹=写入位置（Daily/References/Notes/Clippings 不表达归属）；frontmatter 的链接=图的边；base=投影方式；view=镜头；模板=把新节点接进图里的动作。

### 自检三问

1. 为什么 `Blade Runner.md` 正文是空的？
2. 新增一个「导演页」要动几篇电影笔记？（零——插 `Director Template`、命名，完事）
3. 把 `Sci-fi` 改名「科幻」会丢东西吗？（不丢——边是引用，改名自动跟随；这正是它强于「按标签名匹配字符串」的地方）

## 十、文件分层与最小阅读路径（依赖图）

判断一个文件是不是「底层」，只有一个标准：**它是否被别的文件依赖/消费**。只被「插入/手动使用」的是构造器或工具，不参与依赖图。

```
.obsidian/types.json          语义登记：属性是 date / number / multitext
        │  决定所有查询怎么解释值
        ▼
References/*.md  ───────►  Categories/*.md
（19 篇对象，其中 9 篇正文全空）   （21 篇，也是节点：被 categories: [[X]] 指向）
        │  被查询
        ▼
Templates/Bases/*.base        查询函数（30 个；24 个被嵌入，6 个工具型未被嵌入）
        │  被嵌入
        ▼
宿主页：Categories / 类型节点页 / 日记页 / 对象主页
        ▲  由
Templates/*.md                构造器（52 个，其中 18 个嵌 base）
        ▲  由
写入入口：daily-notes / zk-prefixer / 新建笔记
```

| 层 | 文件 | 为什么在这层 | 实测依据 |
| --- | --- | --- | --- |
| 0 语义 | `.obsidian/types.json` | 51 个属性类型的登记表；`created: date` 决定 Daily.base 的字符串匹配能否成立 | `types.json` 51 条 |
| 1 原子 | `References/Blade Runner.md` 等 19 篇 | 唯一的「数据」：正文可空、边全在 frontmatter | 9/19 正文全空 |
| 1b 节点 | `References/Sci-fi.md`、`Parks.md` | 既是节点（被引用）又是宿主（嵌 base）；`Parks` 还携带 `icon/color` 渲染参数 | `Sci-fi.md` 全文 5 行 |
| 2 函数 | `Templates/Bases/Genre.base`、`Daily.base`、`Backlinks.base` | 纯查询、零数据；`Genre.base` 唯一一条过滤表达式，未写死任何类名 | `Genre.base:3` |
| 3 宿主 | `Categories/Movies.md`、`References/Kevin Kelly.md` | 只做「嵌入视图」；`Kevin Kelly` 用三张表拼出人物主页 | 46 处嵌入、25 处带视图名 |
| 4 构造器 | `Templates/Genre Template.md`、`Author Template.md` | 插入即建节点/主页；`Genre Template` 与 `Sci-fi.md` **逐字相同**（`diff` 无输出） | 52 模板 / 18 嵌 base |
| 5 写入 | `.obsidian/daily-notes.json`、`zk-prefixer.json`、`.obsidian/templates.json` | 决定新笔记落在哪、用哪个模板 | 配置 4 个 json |

**派生件（不必逐读，全是机械重复）**：其余 19 个分类 `.base`、34 个对象模板、21 个 `Categories/*.md`。

**6 个未被任何笔记嵌入的工具型 base**：`Attachments` / `Backlinks` / `Everything` / `Ratings` / `Related` / `Templates`——它们是留给你按需挂到任意笔记上的，不出现在演示数据里，但属于范式 D/E/F 的入口。

### 最小理解集（8 个文件，按序读）

1. `.obsidian/types.json` — 只看 `categories` / `created` / `rating` 三行
2. `References/Blade Runner.md` — 一篇笔记的最小单位：正文空、4 条边
3. `References/Sci-fi.md` — 节点页可以只有一行嵌入
4. `Templates/Bases/Genre.base` — 最纯的「函数」
5. `Templates/Genre Template.md` — 与第 3 步逐字相同 → 悟到「模板=接节点动作」
6. `Templates/Author Template.md` — 构造器两张边 + 一个视角
7. `Templates/Bases/Daily.base` + `Daily/2023-09-12.md` — 同一模式的时间版
8. `References/Parks.md` + `Templates/Bases/Map.base` — 节点携带渲染参数

读完这 8 个，其余 200+ 文件都能用同一套语法反推。

### 读表达式的顺序（以 `list(genre).contains(this)` 为例）

表达式是**逐行求值**：base 每扫到一个文件，就把该文件当「行变量」代入。读法分三段：

1. `genre` — **行变量**：当前这一行文件的 `genre` 属性；`types.json` 把它登记成 `multitext`，解析后是 Link 对象列表。
2. `list(...)` — 显式包一层，让单值/多值都能用 `contains`（多值链接属性的固定句式，[语法实测第 6 条](#五语法层面的实测收获可直接补进-bases-研究)）。
3. `.contains(this)` — 问「这个列表里有没有 `this`」；`this` 是**固定参数**，嵌入时 = 宿主文件（[Bases.md:75-81](../插件研究/Bases.md)），直接打开 base 时 = base 自身（故锚点会"漂移"）。`contains` 比的是**对象全等**（looseEquals），不是字符串。

一句话：**对每一行，判断它的 `genre` 列表是否包含「当前嵌入本表的那个文件」**——嵌入在 `Sci-fi.md` 里，就列出所有 `genre` 含 Sci-fi 的影片。

## 联动

- [Bases](../插件研究/Bases.md) — file 属性表、`this` 三种指向、`file.backlinks` 性能建议（本仓库的 `hasLink(this)` 正是其落地）
- [Bases 嵌入模板与日期标签筛选](../问题讨论/Bases%20嵌入模板与日期标签筛选.md) — 本仓库把该文 3 项「待实测」中的 2 项坐实（日期比较可用、frontmatter 日期类型由 `types.json` 决定）
- [文件创建与修改时间展示](../使用经验/文件创建与修改时间展示.md) — kepano 不用 `file.ctime`，而是用 frontmatter `created`（可控、跨设备稳定），正好规避 OneDrive 落地重置问题
- [Linter](../插件研究/Linter.md) — 本机 `created` 的写入方，与 kepano 的 `{{date}}` 烘焙是同一目的的两条路
- [Dataview](../插件研究/Dataview.md) — 本仓库全未使用，可作「纯核心插件能否替代 Dataview」的样本
- 参考文章：https://stephango.com/vault（作者本人对这套结构的讲解，README 指向它）

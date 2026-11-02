# Bases 放进模板：按日期 / 按 tag 自动列清单

- **研究日期**：2026-11-02
- **适用版本**：Obsidian 1.14.4（本机，`Obsidian.exe` ProductVersion `1.14.4.0`），Bases 为核心插件
- **来源**：本机 `obsidian.asar` 源码取证（`C:\Users\28050050\AppData\Local\Programs\Obsidian\resources\obsidian.asar`）、obsidian-help 仓库 `en/Bases/Create a base.md`、`en/Bases/Views.md`、`en/Bases/Functions.md`（GitHub blob 原文）、本机 vault 现有 `.base` 文件、[Bases](../插件研究/Bases.md)、[文件创建与修改时间展示](../使用经验/文件创建与修改时间展示.md)

## 结论（两个需求都可行）

| 需求 | 结论 | 关键写法 |
| --- | --- | --- |
| 日期命名的笔记里放一个 base，列出「这个日期创建的文件」，并做成模板复用 | ✅ 可行，有两种做法（烘焙日期 / 动态相对） | 笔记内 ` ```base ` 代码块 + `file.ctime` 筛选 |
| 一个叫 obsidian 的笔记里列出所有带 `#obsidian` 的文档 | ✅ 可行，且本机已有等价 base | `file.hasTag("obsidian")` |

## 一、base 能放进普通笔记（视频里看到的形态）

官方 `Create a base.md` 原文（两节，逐字）：

> ### Embed a base file
> You can embed base files in any other file using the `![File.base]` syntax. To specify the default view use `![File.base#View]`.
>
> ### Embed a base as a code block
> Bases can also embedded directly into a note using a `base` code block and the bases syntax.

官方示例（代码块里只写 `filters` + `views`）：

```base
filters:
  and:
    - file.hasTag("example")
views:
  - type: table
    name: Table
```

`Views.md` 补充：`![[File.base]]` 嵌入时用**视图列表里的第一个视图**；要指定视图用 `![[File.base#View名]]`。

**本机 1.14.4 源码坐实**（不是只存在于新版文档）：bases 内部插件里 `J7="base"`，随后 `Lj.createCodeBlockPostProcessor(J7,i)` + `Lj.registerCodeBlockPostProcessor(J7,i)` —— 即「`base` 代码块处理器」在本机版本已注册；同一处还注册了 `viewRegistry`/`embedRegistry` 对 `.base` 扩展名的处理，嵌入时按 `i.startsWith("#") ? i.substring(1) : ""` 解析视图名（对应 `#View`）。核心命令：`bases:new-file`（新建并打开 `.base`）、`bases:insert`（在编辑器里就地插入/嵌入 base）。

两种形态怎么选：

| 形态 | 数据落在哪 | 适合 |
| --- | --- | --- |
| ` ```base ` 代码块 | 就在这篇 `.md` 正文里（纯文本，跟着笔记一起同步/版本化） | **要做模板复用时选它**：模板插入时可以直接替换块里的文字 |
| 独立 `.base` 文件 + `![[X.base#视图]]` | 单独的 `.base` 文件 | 同一张表要在多篇笔记里复用、只维护一处 |

⚠ 嵌入位置会影响 `this` 指向（见 [Bases](../插件研究/Bases.md) 的 `this` 表）：代码块/嵌入在笔记里 → `this` = **这篇笔记**；侧边栏 → `this` = 主内容区活动文件。下面的「跟着笔记走」的写法全靠这条。

## 二、日期：三种写法

`file.ctime` 是 Date 类型（`插件研究/Bases.md` 的 file 属性表）。Functions.md 逐字取证的日期函数/字段：

- `date(date: string): date` —— 「The `date` string should be in the format `YYYY-MM-DD HH:mm:ss`」
- `now(): date`、`today(): date`
- `date.date(): date`（截到日期）、`date.format(format: string): string`（例：`date.format("YYYY-MM-DD")` → `"2025-05-27"`）、`date.relative(): string`（例：`file.mtime.relative()` → `3 days ago`）、`date.isEmpty(): boolean`
- `duration(value: string): duration`，可与日期做加减

本机 asar 里 `today` 的实现是 `new wK(new Date).dateOnly()` —— **返回当天 00:00 的日期对象**，不含时分秒。

### A. 烘焙日期（模板方案，推荐做「日期索引页」用）

模板笔记 `模板/日期索引.md` 正文放：

````markdown
```base
filters:
  and:
    - file.ctime.format("YYYY-MM-DD") == "{{date:YYYY-MM-DD}}"
views:
  - type: table
    name: 当日新建
    order:
      - file.name
      - file.folder
      - file.ctime
    sort:
      - property: file.ctime
        direction: ASC
```
````

原理：base 代码块是普通文本，核心「模板」插件插入时 `{{date:YYYY-MM-DD}}` 被替换成**插入当天**；用 Templater 则是 `<% tp.date.now("YYYY-MM-DD") %>`。替换后是个字符串比较（两边都是 `format()` 出来的 `YYYY-MM-DD` 文本），不依赖日期对象的相等语义，最稳。

- 优点：回填历史日期的笔记也对（把字符串手改成 `2026-11-02` 即可）。
- 代价：日期是死的，不会自己变。

### B. 动态「今天」（当日仪表盘）

把筛选换成 `file.ctime.format("YYYY-MM-DD") == today().format("YYYY-MM-DD")`。适合只当天用的首页；**注意它永远指向真实今天**——昨天那篇笔记里它也会变成今天的新文件，所以历史笔记不适用。

### C. 跟着笔记名走（免烘焙、免维护，条件较窄）

若笔记文件名**正好就是** `2026-11-02`：

```base
filters:
  and:
    - file.ctime.format("YYYY-MM-DD") == this.file.name
```

`this.file.name` 是 String（Bases file 属性表），`.format()` 也返回同格式字符串，直接字符串比。局限：**文件名必须正好等于**日期串。

**更宽的变体（已被 kepano 实战坐实，优于上面这条）**——改用 `contains` 而非 `==`，就不要求文件名是纯日期：

```base
filters:
  and:
    - created.toString().contains(this.file.name)
```

`Daily.base` 的原型是五条 `or`（见 [kepano-obsidian 研究](../仓库研究/kepano-obsidian%20研究.md) 范式 C）：`file.name.contains(this.file.name)` / `created|start|end.toString().contains(this.file.name)` / `file.links.contains(this.file)`。好处是**文件名不必是纯日期**：宿主笔记叫 `2026-11-02` 时，`002-如何记笔记-2026-11-02.md` 这种「标题里含日期」的文件也能被 `file.name.contains()` 捞到。
另一条同思路写法 `== date(this.file.name).format("YYYY-MM-DD")` 因 `date()` 文档只声明了 `YYYY-MM-DD HH:mm:ss`，纯日期串能否解析**未核验**，且既然 `toString().contains()` 可用就没必要走它。

## 三、tag：直接函数，别用字符串 contains

Functions.md 逐字：

> `file.hasTag(...values: string): boolean` — Example: `file.hasTag("tag1", "tag2")` returns `true` if the file has tag `#tag1` or `#tag2`. **It also includes any nested tags**, such as `#tag1/a` or `#tag2/b`.

本机 asar 的 `tagMatches` 实现进一步证明两点：`hasTag` **不填 `#`**、且两边都 `toLowerCase()` 后按 `前缀 + 边界是 "/"` 判断 —— **大小写不敏感、含嵌套子标签**（`#Obsidian/plugin` 命中 `hasTag("obsidian")`）。

所以：

```base
filters:
  and:
    - file.hasTag("obsidian")
views:
  - type: table
    name: Obsidian 相关
    order:
      - file.name
      - file.tags
      - file.ctime
    sort:
      - property: file.ctime
        direction: DESC
```

对比本机已有的 `4-Archives/00Obsidian使用/插件汇总.base`（可直接读到的真实 YAML）：它用的是 `file.tags.contains("Obsidian")` + `contains("插件")`。`file.tags` 是 List 字段、元素已去掉 `#`，所以那种写法能用，但它是**列表元素全等**且大小写敏感，拿不到嵌套标签；要做 tag 索引页请换成 `file.hasTag()`。

### 通用「标签笔记」模板（一个模板吃所有 tag）

让 base 读自己所在笔记的标题当标签：

```base
filters:
  and:
    - file.hasTag(this.file.name)
```

标题写成 `obsidian` 的笔记就列 `#obsidian`，标题改成 `日记` 就列 `#日记` —— 一份模板不用改内容。前提是**笔记标题 = 标签名**（`hasTag` 大小写不敏感，所以 `Obsidian` 标题也能匹 `#obsidian`）。

## 四、坑（按严重度）

1. **`ctime` 在你的库里≠撰写日期**：本库在 OneDrive，全库 999 个文件的 `ctime` 落在 2025-08-19 同一天（批量导入/落地，见 [文件创建与修改时间展示](../使用经验/文件创建与修改时间展示.md)）。所以「按 ctime 筛某天」对**新建的笔记**准，对同步进来/复制进来的文件会归到落地那天。想让口径变成「笔记自己声明的创建日」，改筛 frontmatter 的 `created`（本机 Linter 已写入，格式 `YYYY-MM-DD HH:mm`），但 YAML 值被 Bases 判成 Date 还是 String **未核验**，稳妥做法是用点选筛选看一眼该属性的运算符有哪些。
2. **`file.backlinks` / `file.properties` 改库后不自动刷新**，需要重开视图（[Bases](../插件研究/Bases.md)）；`file.ctime/mtime` 是实时的，不受此影响。
3. **性能**：base 默认扫全库，只靠 `filters` 收窄（没有 Dataview 的 `from` 来源子句）。日期/tag 筛选是逐行判断，几千篇无感；几万篇以上再考虑 Dataview 或一次性插件。
4. **`.base` 键名以本机现有文件为准**：`views` / `order` / `sort`（`- property: ... direction: DESC`）/ `groupBy` / `summaries` / `filters` / `formulas` 这些键在本机 asar 与 `插件汇总.base`、`0-Inbox/查询孤立文件.base` 里都实测出现过；视图级 `filters` 也能写（见 `查询孤立文件.base`）。

## 五、待实测（更新自 2026-11-02 的 [kepano-obsidian 研究](../仓库研究/kepano-obsidian%20研究.md)）

| # | 要验什么 | 状态 |
| --- | --- | --- |
| 1 | 本机 ` ```base ` 块是否支持 `formulas:` / `groupBy:` / `summaries:`（文档示例只给了 `filters`+`views`） | ⏳ 仍未验。kepano 全库 **0 处 ` ```base ` 代码块**（一律用独立 `.base` + `![[X.base#视图]]`），故该形态无第三方实战证据 |
| 2 | 核心模板插入时 `{{date:YYYY-MM-DD}}` 是否被替换进代码块内部 | ⏳ 仍未验。旁证：kepano 把 `{{date}}` 写在**模板的 frontmatter** 里（`created: {{date}}`、`last: {{date}}`），再由 base 去读该属性，等于绕开了「替换进 base 块」这件事 |
| 3 | `file.ctime` 能否直接用 `>= today()` 这类日期对象比较 | ✅ **可用**。`Ratings.base:30` 实战写法 `last > now() - "60d"`（duration 字面量带引号），日期比较成立；因此 C 方案不必退回字符串比 |
| 4 | YAML `created` 被 Bases 判成 Date 还是 String | ✅ **由 `.obsidian/types.json` 决定**（属性类型登记表，kepano 库里 `created/last/date/acquired… = date`）。UI 侧在「文件属性」里给属性设类型即写入该文件；本机该表存在与否需自查 |
| 5 | 不比较日期类型时，还有什么稳妥写法 | ✅ 新增第四种写法：`created.toString().contains(this.file.name)` —— kepano 的 `Daily.base` 用它把「日期属性」当字符串子串匹配日记文件名，零烘焙、跨格式（`YYYY-MM-DD HH:mm` 天然含 `YYYY-MM-DD`） |

**推荐口径改判**：日期索引页首选 kepano 的 **`![[Daily.base]]` + `this.file.name` 动态锚定**（写法见上 C/D 之间的第 5 项），而不是上文的 A（模板烘焙）。烘焙只在「需要固定历史日期且笔记名不含日期」时才用。


## 联动

- [Bases](../插件研究/Bases.md) — file 属性表、`this` 三种指向、高级筛选编辑器、与 Dataview 字段名不通用
- [文件创建与修改时间展示](../使用经验/文件创建与修改时间展示.md) — `ctime`/`mtime` 的本质与 OneDrive 落地重置
- [Linter](../插件研究/Linter.md) — frontmatter `created`/`modified` 的写入方（想换成「声明日期」口径时用）
- [Dataview](../插件研究/Dataview.md) — 大库下日期/tag 汇总的替代路径

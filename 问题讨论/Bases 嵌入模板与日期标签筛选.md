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

**改判（2026-11-02 二次取证，撤回本文早先的错误结论）**：本机 `obsidian.asar` 源码显示，标签列表类（`icon="lucide-tags"`，继承通用 List 类）**重写了 `includes`**，逐元素调用 `tagMatches`：

```js
t.prototype.includes=function(e){for(var t=0,n=this.data;t<n.length;t++){if(n[t].tagMatches(e))return!0}return!1}   // TagsList
// tagMatches：查询串先 vK() 补 "#"、两边 toLowerCase()，再按「前缀 + 边界是 "/"」判定
```

所以 `file.tags.contains("Obsidian")` 与 `file.hasTag("Obsidian")` **语义基本等价**——都免写 `#`、都大小写不敏感、都能命中嵌套标签 `#Obsidian/plugin`。本文先前那句「contains 是列表元素全等且大小写敏感、拿不到嵌套标签，必须换成 hasTag」**是错的，予以撤回**：本机已有的 `4-Archives/00Obsidian使用/插件汇总.base` 用 `file.tags.contains("Obsidian")` 没有质量问题。

两者**真实**差别只剩值控件与写法：

| 运算符 | 左值 | 值控件 | 等价原始语法 |
| --- | --- | --- | --- |
| `has tag` | **文件**（file） | 标签选择器（chip，带 ×，可从库内已有标签里选） | `file.hasTag("Obsidian")` |
| `contains` | **文件标签**（file.tags） | 自由文本框（拼错无提示） | `file.tags.contains("Obsidian")` |

推荐仍用 `文件 + has tag`，**理由是防拼错、且能选到库内既有标签**，不是防语义错。

> UI 运算符按**左值类型**给候选：选「文件标签」时只出列表类运算符（`is not exactly` / `is empty` / `contains` / `contains any of` / `contains all of` / `is not empty` / `does not contain…`），选「文件」时才出文件类（`links to` / `in folder` / `has tag` / `has property` / `does not link to` / `is not in folder` / `does not have tag` / `does not have property`）。运算符下拉**顶部是搜索框**（「输入并开始搜索…」），输入只是在过滤候选，不等于要手写表达式；手写原始表达式是行尾的 `</>` 代码按钮。


### 通用「标签笔记」模板（一个模板吃所有 tag）

让 base 读自己所在笔记的标题当标签：

```base
filters:
  and:
    - file.hasTag(this.file.name)
```

标题写成 `obsidian` 的笔记就列 `#obsidian`，标题改成 `日记` 就列 `#日记` —— 一份模板不用改内容。前提是**笔记标题 = 标签名**（`hasTag` 大小写不敏感，所以 `Obsidian` 标题也能匹 `#obsidian`）。

## 四、坑（按严重度）

1. **`ctime` 在你的库里≠撰写日期**：本库在 OneDrive，全库 999 个文件的 `ctime` 落在 2025-08-19 同一天（批量导入/落地，见 [文件创建与修改时间展示](../使用经验/文件创建与修改时间展示.md)）。所以「按 ctime 筛某天」对**新建的笔记**准，对同步进来/复制进来的文件会归到落地那天。想让口径变成「笔记自己声明的创建日」，就得改筛 frontmatter 的 `created`（本机 Linter 已写入，格式 `YYYY-MM-DD HH:mm`）——但见下一条的类型推断规则，这个格式**不会**被自动当日期。
1b. **frontmatter 值是不是「日期」由源码里两个正则决定**（`obsidian.asar` 属性类型推断函数，逐字）：`KR=/^\d{4}-[01]\d-[0-3]\d$/` → `date`；`YR=/^\d{4}-[01]\d-[0-3]\dT[0-2]\d:[0-5]\d$/` → `datetime`（**要 `T` 分隔**）；其余字符串一律 `text`。所以 Linter 写的 `created: 2026-11-02 10:30`（空格分隔）在自动推断下是**文本**，按它排序/筛选会退化成字符串序。解法=在「文件属性」里把 `created` 显式设成日期类型（写入 `.obsidian/types.json`，即 kepano 库那张 44 项登记表）。同段代码另有解析格式白名单 `["YYYY-MM-DD[T]HH:mm:ss","YYYY-MM-DD[T]HH:mm","YYYY-MM-DD HH:mm:ss","YYYY-MM-DD HH:mm"]`，说明显式声明类型后带空格的形态可解析；但**该白名单的调用点未定位成功**（压缩产物里同名标识符在别的分包重复），此半条算未核验。
2. **`file.backlinks` / `file.properties` 改库后不自动刷新**，需要重开视图（[Bases](../插件研究/Bases.md)）；`file.ctime/mtime` 是实时的，不受此影响。
3. **性能**：base 默认扫全库，只靠 `filters` 收窄（没有 Dataview 的 `from` 来源子句）。日期/tag 筛选是逐行判断，几千篇无感；几万篇以上再考虑 Dataview 或一次性插件。
4. **`.base` 键名以本机现有文件为准**：`views` / `order` / `sort`（`- property: ... direction: DESC`）/ `groupBy` / `summaries` / `filters` / `formulas` 这些键在本机 asar 与 `插件汇总.base`、`0-Inbox/查询孤立文件.base` 里都实测出现过；视图级 `filters` 也能写（见 `查询孤立文件.base`）。

## 五、待实测（更新自 2026-11-02 的 [kepano-obsidian 研究](../仓库研究/kepano-obsidian%20研究.md)）

| # | 要验什么 | 状态 |
| --- | --- | --- |
| 1 | 本机 ` ```base ` 块是否支持 `formulas:` / `groupBy:` / `summaries:`（文档示例只给了 `filters`+`views`） | ⏳ 仍未验。kepano 全库 **0 处 ` ```base ` 代码块**（一律用独立 `.base` + `![[X.base#视图]]`），故该形态无第三方实战证据 |
| 2 | 核心模板插入时 `{{date:YYYY-MM-DD}}` 是否被替换进代码块内部 | ⏳ 仍未验。旁证：kepano 把 `{{date}}` 写在**模板的 frontmatter** 里（`created: {{date}}`、`last: {{date}}`），再由 base 去读该属性，等于绕开了「替换进 base 块」这件事 |
| 3 | `file.ctime` 能否直接用 `>= today()` 这类日期对象比较 | ✅ **可用**。`Ratings.base:30` 实战写法 `last > now() - "60d"`（duration 字面量带引号），日期比较成立；因此 C 方案不必退回字符串比 |
| 4 | YAML `created` 被 Bases 判成 Date 还是 String | ✅ **自动推断只认两个正则**：`YYYY-MM-DD`→date、`YYYY-MM-DDTHH:mm`→datetime，其余=文本；要改判得在「文件属性」里设类型（写进 `.obsidian/types.json`，kepano 库里 `created/last/date/acquired… = date`）。详见第四节坑 1b。**本机法库是否已有这张登记表待查** |
| 5 | 不比较日期类型时，还有什么稳妥写法 | ✅ 新增第四种写法：`created.toString().contains(this.file.name)` —— kepano 的 `Daily.base` 用它把「日期属性」当字符串子串匹配日记文件名，零烘焙、跨格式（`YYYY-MM-DD HH:mm` 天然含 `YYYY-MM-DD`） |

**推荐口径改判**：日期索引页首选 kepano 的 **`![[Daily.base]]` + `this.file.name` 动态锚定**（写法见上 C/D 之间的第 5 项），而不是上文的 A（模板烘焙）。烘焙只在「需要固定历史日期且笔记名不含日期」时才用。


## 六、法库适配版试验包（2026-11-02 交付，按本机实况定制）

**本机实况取证**（决定下面写法的前提）：核心「模板」插件 `templates: false`（关闭）、**Templater 已启用**且模板文件夹 = `4-Archives/00Template`、`trigger_on_file_creation_mode: "folder"` 且 `folder_templates: []`（不会自动套模板）；`.obsidian/types.json` 已登记 **`created: datetime`、`modified: datetime`、`date: date`** → Linter 写的 `YYYY-MM-DD HH:mm` 在 Bases 里**按日期处理**，可用 `.year/.month/.day/.format()`；日记实际落点 `2-Areas/Journal/YYYY/MM/YYYYMMDD_星期.md`（宿主名含 `20261102` 这种**无连字符**日期串，所以匹配串必须是 `YYYYMMDD`）。粗匹配全库带 Obsidian 标签的文件约 152 篇（grep 口径偏松，Bases 结果应在同量级）。

### T1 · tag 索引（先跑这个，验证嵌入形态 + hasTag 语义）

新建 `0-Inbox/试验-标签.base`：

```yaml
filters:
  and:
    - file.hasTag("obsidian")
views:
  - type: table
    name: 带 obsidian 标签
    order:
      - file.name
      - file.tags
      - file.ctime
    sort:
      - property: file.ctime
        direction: DESC
```

再在任意一篇笔记里写一行 `![[试验-标签.base]]`。

**验收**：① 出现插件笔记清单（十几到百级）；② 把 `"obsidian"` 改成 `"Obsidian"` 结果**不变**（大小写不敏感）；③ 只有 `#Obsidian/插件` 这类子标签的文件也**应出现**（嵌套命中）；④ 与 `插件汇总.base` 的 `file.tags.contains()` 结果对比应基本一致（本文第三节的改判）。

### T2 · 日期索引（动态锚定，零烘焙）

新建 `0-Inbox/试验-日期.base`，然后在**今天的日记**（`2-Areas/Journal/2026/11/20261102_星期一.md`，未创建就先按 `Ctrl+P` → 打开/创建今日日记）正文写 `![[试验-日期.base]]`：

```yaml
filters:
  or:
    - 'this.file.name.contains(file.ctime.format("YYYYMMDD"))'
    - '!created.isEmpty() && this.file.name.contains(created.format("YYYYMMDD"))'
    - file.links.contains(this.file)
views:
  - type: table
    name: 当天相关
    filters:
      and:
        - file.path != this.file.path
    order:
      - file.name
      - file.ctime
      - created
    sort:
      - property: file.ctime
        direction: ASC
```

三条分支各管一件事：文件系统创建日 = 日记当天 / frontmatter `created` = 当天（**带 `!created.isEmpty()` 护栏**，否则大量无 `created` 的文件会让该行报错）/ 出链指向这篇日记。视图级 `filters` 把日记自己排除（这个形状在本机 `0-Inbox/查询孤立文件.base` 已在用）。

**验收**：① 表里应出现今天新建的笔记（近 3 天库内 mtime 变化的文件 8 个，今天新建的应在其中）；② 把日记文件名改一个数字（或换到 `20261029_星期四.md` 里嵌同一个 base）→ 结果集应**换成那天的**文件，证明是动态锚定而非写死；③ 若整表空白且无报错，多半是 `YYYYMMDD` 令牌不被认（见 T2b）。

**T2b · 令牌保险版**（若上面 ② 失败，多半是 `YYYYMMDD` 这个 `format` 令牌不被认；用这版替换整个文件内容）：

```yaml
filters:
  and:
    - file.ctime.year == this.file.ctime.year
    - file.ctime.month == this.file.ctime.month
    - file.ctime.day == this.file.ctime.day
views:
  - type: table
    name: 当天相关
    filters:
      and:
        - file.path != this.file.path
    order:
      - file.name
      - file.ctime
    sort:
      - property: file.ctime
        direction: ASC
```

它锚的是**宿主笔记自己的 `file.ctime`**（文件系统时间，恒为 Date 类型），既不依赖文件名格式，也不依赖 `format` 令牌，是三条路里最不容易踩空的一条；代价是丢掉 frontmatter `created` 那条分支（口径退回「文件落盘时间」）。

### T3 · Templater 模板复用（烘焙路线，验证「模板里放 base」）

在 Templater 模板文件夹建 `4-Archives/00Template/Bases 日期索引模板.md`：

````markdown
---
created: <% tp.date.now("YYYY-MM-DD HH:mm") %>
---
## 当天新建

```base
filters:
  and:
    - file.ctime.format("YYYY-MM-DD") == "<% tp.date.now("YYYY-MM-DD") %>"
views:
  - type: table
    name: 当天新建
    order:
      - file.name
      - file.ctime
    sort:
      - property: file.ctime
        direction: ASC
```
````

用 `Ctrl+P` → Templater: Insert template（或你惯用的调用方式）插入到一篇新笔记。

**验收**：① 代码块里应出现真实日期串（如 `== "2026-11-02"`），**证明 `<% %>` 在 ` ```base ` 围栏内部同样被替换**（本文待实测 #2）；② 表格只列当天创建的文件；③ 隔天再打开该笔记，日期**不变**（烘焙语义），与 T2 的动态语义形成对照。
注意：Linter 会在创建时重写 frontmatter `created`，与模板里那行 `<% tp.date.now %>` 是同一口径、不会打架，但**别**再叠核心「模板」插件的 `{{date}}`（该插件现为关闭状态，若临时开启，`{{date:YYYY-MM-DD}}` 与 Templater 标签二选一）。

### T4 · ` ```base ` 代码块的能力边界（回答待实测 #1）

在临时笔记里整段贴入，看三件事：

````markdown
```base
filters:
  and:
    - file.hasTag("obsidian")
formulas:
  年份: file.ctime.year
properties:
  formula.年份:
    displayName: 创建年份
views:
  - type: table
    name: 块内公式
    order:
      - file.name
      - formula.年份
    limit: 10
```
````

**验收三问**：① 块是否渲染成表（不渲染=本机代码块形态只吃 `filters`+`views`）；② `formulas` 是否生效（列里有没有年份数字）；③ `properties.displayName` 是否生效（表头显示「创建年份」还是 `formula.年份`）；④ 顺手试 `groupBy:` 与 `summaries:`。
**若报错，把提示原文抄回来**（含报错指向的键名），这是判定「块形态与 `.base` 文件是否同一解析器」的最直接证据。

### 建议顺序与产出

T1（2 分钟，验形态）→ T4（验块能力，决定 T3 能否用代码块）→ T2（验动态日期锚定，含 T2b 兜底）→ T3（验模板复用）。
四项跑完，本文第五节 5 个待实测项可全部结案；把结果（尤其失败项的报错原文）回来说一声，我据此把结论从「文档证明」升级成「本机实测证明」，并决定要不要把 T2 的 base 正式搬进法库。

## 七、名称驱动的通用模板（一个 base 吃所有主题页）

第六节 T1 那份是**写死** `"obsidian"` 的，换个标签就得再建一个 base——那不是模板。本节给名称驱动版。

**出处先说清（对上一轮的归因纠错）**：仓库原型是**链接式** `list(x).contains(this)`；而我上一轮当作「主方案」给的 `file.hasTag(this.file.name)` **是我的外推，kepano 全库 0 处使用 `hasTag`、也没有任何把 `this.file.name` 当标签值的写法**（普查证据见 [kepano-obsidian 研究](../仓库研究/kepano-obsidian%20研究.md)）。结构（模板=frontmatter+一行嵌入）照抄了仓库，机制没照搬。下面按仓库原型在前、外推变体在后重排。

### 仓库原型：宿主页模板 + `list(x).contains(this)`

kepano 有 **18 个「嵌 base 的模板」**（实测 `grep -l "\.base" Templates/*.md` = 18），形态统一是 frontmatter + 一行 base 嵌入。逐字（节选 4 个）：

```markdown
# Templates/Genre Template.md
---
tags:
  - genres
---
![[Genre.base]]

# Templates/Movie Genre Template.md
---
tags:
  - movies/genres
---
![[Movies.base#Genre]]

# Templates/Meetings List Template.md
![[Meetings.base#Person]]          ← 连 frontmatter 都没有，正文就一行

# Templates/City Template.md（一次拼三张表）
---
categories:
  - "[[Places]]"
type:
  - "[[Cities]]"
loc:
coordinates:
  - "35.021041"
  - "135.7556075"
---
## Trips

![[Trips.base#Location]]

## Places

![[Map.base#Location]]

![[Places.base#Location]]
```

其余 14 个同构（完整三组分类见 [kepano-obsidian 研究](../仓库研究/kepano-obsidian%20研究.md) 范式 B）：`Place Type`→`Map.base#Type`+`Places.base#Type`、`Meeting Type`→`Meetings.base#Type`、`Product Type`→`Products.base#Type`、`Music Genre`→`Albums.base#Genre`、`Video Game Genre`→`Games.base#Genre`、`Author`/`Actor`/`Director`/`Musician`/`People`→`Books.base#Author`/`Movies.base#Actor`/`Movies.base#Director`/`Albums.base#Artist`/`Meetings.base#Person`、`Game Studio`→`Games.base#Studio`、`Podcast`→`Podcast episodes.base#Show`，外加时间组 `Daily Note`→`Daily.base`、`Monthly Note`→`Daily.base#Monthly`。

base 侧对应的 filter（逐字）：`Genre.base:3` `list(genre).contains(this)`、`Movies.base:160` `list(director).contains(this)`、`Books.base:41` `list(author).contains(this)`、`Meetings.base:31` `list(people).contains(this)`。

机制三条要点：

1. **驱动量是被引用的笔记对象**，不是字符串：文档写 `genre: ["[[Sci-fi]]"]`，宿主页 `References/Sci-fi.md` 嵌 `![[Genre.base]]` 就自动列出 Sci-fi 影片。标题随便起、改名自动跟随，**不受「标题必须等于标签名」约束**——这是它比 tag 版强的地方。
2. **一个 base 服务多类宿主**：`Movies.base` 里 Actor/Genre/Director/Soundtrack/Theater 五个视图对应五类宿主模板，全部复用同一份顶层 filter。
3. **宿主页自己的 `tags:` 是自我标记**（`genres`、`movies/genres`、`places/types`、`products/types`），意思是「本页是一个类型页」，**不是被查文档的标签**。我上一轮把这条读成「嵌套标签要写全」的坑，属误读，已撤回。

### 变体一（本库适配，仓库无先例）：标签名驱动

```yaml
filters:
  and:
    - file.hasTag(this.file.name)
views:
  - type: table
    name: 同名标签
    filters:
      and:
        - file.path != this.file.path
    order:
      - file.name
      - file.tags
      - file.ctime
    sort:
      - property: file.ctime
        direction: DESC
```

模板 `4-Archives/00Template/标签笔记模板.md`：

```markdown
---
tags:
  - 标签索引
---
![[标签索引.base]]
```

用法：新建笔记命名 `obsidian` → 插模板 → 列 `#obsidian`；再建一篇命名 `插件` 插同一模板 → 列 `#插件`。

成立性只有**间接证据**：本机 asar 里 `hasTag` 的入参声明为 `variadic` + 类型 `hK`（String），实现 `t.map(function(e){return new gK(e.data)})` 把传入字符串经 `vK()` 补 `#` 再小写比对，因此传 `this.file.name` 与传字面量走同一条路径。但「`this.file.name` 在嵌入态能否被解析成宿主文件名」这一环**仓库无先例、文档未单列，必须实测**（第六节 T2 已用过 `this.file.name`，可顺带交叉验证）。

### 变体二：模板自带 ` ```base ` 块（每篇独立）

把变体一的查询直接写进模板的 ` ```base ` 围栏里即可。仓库 **0 处** ` ```base ` 代码块，此形态完全属外推，依赖两件事都要实测：块能否渲染（T4）、块内 `this` 是否指向所在笔记。好处是单篇可微调、删笔记即删查询；代价是改逻辑要逐篇改。

### 选型建议（本库实况）

| 现状 | 建议 |
| --- | --- |
| 已有 `#obsidian`/`#插件` 标签体系、88% 文档零链接（见 [CODE+PARA 重构](./CODE%2BPARA%20重构.md)） | 先跑**变体一**（零改造、当天可见结果），验证「名称驱动」这件事本身成立 |
| 要长期可检索、要治零链接 | 迁到**仓库原型**（`categories`/`genre` 链接属性 + `contains(this)`），但它要求给存量文档补属性=改用户数据，**需单独授权** |
| 拿不准 | 同一篇宿主笔记里两个 base 各嵌一份，对比一周再看留哪个 |

### 边界与坑

1. 变体一要求**宿主名正好是标签名**（大小写不敏感）：`Obsidian` 能匹 `#obsidian`，`Obsidian 插件` 匹不到；文件只有 `#Obsidian/插件` 时宿主名得写全 `Obsidian/插件`（`tagMatches` 前缀方向性）。
2. **别直接打开 `.base` 看结果**：不嵌进笔记时 `this`=base 自己，结果集会变成「带 `#标签索引` 的那批宿主页」——这反而是个有用的自检。
3. 仓库模板里 `categories` 有**两种写法并存**：`Author Template.md` 写成标量 `categories: "[[People]]"`，`City/Director/Actor` 写成列表 `- "[[People]]"`。而查询侧 `categories.contains(link("People"))` 在标量上走的是 String 子串实现、在列表上走元素比较实现（本机 asar 两套 `contains` 不同函数），**是否两种都能命中未实测**，照抄前先测，别当成等价写法。

## 联动

- [Bases](../插件研究/Bases.md) — file 属性表、`this` 三种指向、高级筛选编辑器、与 Dataview 字段名不通用
- [文件创建与修改时间展示](../使用经验/文件创建与修改时间展示.md) — `ctime`/`mtime` 的本质与 OneDrive 落地重置
- [Linter](../插件研究/Linter.md) — frontmatter `created`/`modified` 的写入方（想换成「声明日期」口径时用）
- [Dataview](../插件研究/Dataview.md) — 大库下日期/tag 汇总的替代路径

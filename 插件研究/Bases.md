# Bases

- **插件名称**: Bases（核心插件）
- **类型**: Obsidian **核心插件**（非社区插件），产出 `.base` 文件（YAML 格式），可嵌入笔记为代码块
- **研究日期**: 2026-10-08
- **资料来源**: obsidian-help 仓库 `en/Bases/Bases syntax.md`、`en/Bases/Functions.md`（GitHub API 拉取原文）、https://obsidian.md/help/bases/syntax

## 功能描述

数据表式笔记视图：把 vault 中的文件按视图（table / kanban / map 等）展示，支持 `filters`、`formulas`、`sortBy`/`order`、`groupBy`、`summaries` 聚合。默认包含全部文件，**没有 SQL/Dataview 式的 `from` 来源子句**，靠 `filters` 收窄数据集。

## 属性体系（三类，与 Dataview 完全不同的命名空间）

| 类型 | 访问方式 | 示例 |
| --- | --- | --- |
| Note properties | `note.x` 或裸写 `x`（默认按 note 属性解析），仅 Markdown 文件 | `note.price`、`price` |
| **File properties** | 必须 `file.` 前缀，所有文件类型可用 | `file.ext`、`file.links` |
| Formula properties | `formula.<名>`，在 `.base` 的 `formulas` 段定义 | `formula.ppu` |

### file 属性表（官方 Bases syntax 页原文）

| 属性 | 类型 | 说明 |
| --- | --- | --- |
| `file.backlinks` | List | **入链**文件列表。官方注明：性能开销大，能反查时优先用 `file.links`；**vault 变化后不自动刷新** |
| `file.links` | List | **出链**：笔记内所有内部链接，**含 frontmatter 中的链接** |
| `file.embeds` | List | 所有嵌入（`![[...]]`） |
| `file.ctime` / `file.mtime` | Date | 创建/修改时间 |
| `file.ext` | String | 扩展名 |
| `file.file` | File | File 对象，仅特定函数可用 |
| `file.folder` / `file.path` / `file.name` | String | 路径信息 |
| `file.properties` | Object | 文件上全部属性；**不自动刷新** |
| `file.size` | Number | 字节数 |
| `file.tags` | List | 正文 + frontmatter 标签（含行内标签） |

## 标签匹配与属性类型（2026-11-02 本机 asar 源码补证）

- **`file.tags.contains(x)` 与 `file.hasTag(x)` 语义等价**：标签列表类（`icon="lucide-tags"`）重写了 `includes`，逐元素走 `tagMatches`；`tagMatches` 给查询串自动补 `#`、两边 `toLowerCase()`，再按「前缀 + 边界必须是 `/`」判定 → **免写 `#`、大小写不敏感、命中嵌套子标签**（`#Obsidian/plugin` 命中 `obsidian`）。通用 List 的 `contains` 才用 `looseEquals` 做元素全等，标签列表是例外。
- **筛选 UI 的运算符按左值类型给候选**：左值选「文件标签」→ 只出列表类（`contains` / `contains any of` / `contains all of` / `is empty` / `is not exactly` …）；左值选「文件」→ 才出 `has tag` / `has property` / `links to` / `in folder` 及其 `does not …` 取反项。下拉顶部是**搜索框**，输入只是过滤候选；要手写表达式得点行尾 `</>`（高级筛选编辑器）。
- **frontmatter 值的类型自动推断只看两个正则**：`/^\d{4}-[01]\d-[0-3]\d$/` → date、`/^\d{4}-[01]\d-[0-3]\dT[0-2]\d:[0-5]\d$/` → datetime（**要 `T` 分隔**），其余字符串= text。故 `created: 2026-11-02 10:30`（Linter 的空格格式）会被当文本，需在「文件属性」里显式设类型——该设置写进 **`.obsidian/types.json`**（kepano 库里有这张 44 项登记表，见 [kepano-obsidian 研究](../仓库研究/kepano-obsidian%20研究.md)）。同段代码另有含空格形态的解析白名单（`YYYY-MM-DD HH:mm` 等），但其调用点未定位成功（压缩产物同名标识符跨分包重复），**未核验**。

## 出链 / 入链 / 孤立文件（本次问题）

> **踩坑**：Dataview 的隐式字段名 `file.outlinks` / `file.inlinks` 在 Bases 中**不存在**，公式栏会报「无法在类型 File 上找到 outlinks」。两套字段命名空间互不通用。

| 需求 | Bases 写法 |
| --- | --- |
| 列出本文出链 | 列直接加 `file.links` |
| 出链数量 | 公式 `file.links.length`（`length` 是**字段**不是函数，无括号） |
| 入链数量 | 公式 `file.backlinks.length` |
| 判断孤立（无入链） | 筛选 `file.backlinks.isEmpty()` 或 `file.backlinks.length == 0` |
| 完全孤立（无入链且无出链） | `file.backlinks.isEmpty() && file.links.isEmpty()` |
| 笔记 A 是否链接到 B | `file.hasLink(otherFile)`——例：`file.hasLink(this.file)` 复刻反向链接面板 |

### 筛选入口（点选界面放不下时）

Filter 菜单里的点选筛选只能选常规属性/运算符（如「文件链接为空」）；**点代码按钮 `</>` 可切换到「高级筛选编辑器」**，直接写原始语法，可放点选界面无法表达的复杂函数（官方 Views 页 "Advanced filter editor" 一节）。例：

```
file.backlinks.isEmpty() && file.links.isEmpty()
```

等价 YAML（直接编辑 `.base`）：

```yaml
filters:
  and:
    - file.links.isEmpty()
    - file.backlinks.isEmpty()
```

**孤立文件判定为何绕不开 `file.backlinks`**：反查（`file.hasLink(this.file)`）的前提是有一个固定目标文件；"全局是否有别人链向我"必须逐行核对全库，Bases 公式无跨行 join 能力，故全局孤立检测只能用 `file.backlinks`——官方"能反查就反查"的建议不适用于此场景。量级参考：几千条笔记无感，数万条以上建议改用 Dataview 或一次性插件。

官方对 `file.backlinks` 性能的建议：**反向查询**——把 base 放侧边栏时用 `file.hasLink(this.file)`（逐行判断"该行文件是否链向活动文件"），避免逐行算 backlinks。

## `this` 的语义（决定 `this.file` 指谁）

| base 位置 | `this` 指向 |
| --- | --- |
| 主内容区打开 | base 文件自身 |
| 嵌入在笔记/Canvas 中 | 嵌入它的文件 |
| 侧边栏 | 主内容区当前活动文件（可做"活动笔记相关"查询） |

## 链接相关常用函数（Functions.md）

- `file.hasLink(other: file|string): boolean` — `file` 是否链接到 `other`
- `link(path, display?)` — 构造 Link 对象；`file.asLink(display?)` — File 转可点击链接
- `file(path|link|string)` — 转 File 对象；`link.asFile()` — Link 转 File（1.9.7+，配合 `File.properties` 可读链接目标的属性，有性能开销且不自动刷新）
- List 字段/函数：`list.length`（字段）、`isEmpty()`、`contains()`、`filter()`、`map()`、`reduce()`、`unique()`、`join()`
- `if(cond, a, b)`、`file()`、`link()` 为全局函数

## 注意事项

- **字段名与 Dataview 不通用**：`file.outlinks`/`file.inlinks` 是 Dataview 的（见 [Dataview](./Dataview.md)），Bases 用 `file.links`/`file.backlinks`
- `file.backlinks` 与 `file.properties` **vault 变更后不自动刷新**，需重开 base/视图
- `![[嵌入]]` 是否计入 `file.links` / `file.backlinks`，官方文档未说明——判断附件是否孤立时需实测（未核验）
- `file.backlinks` 性能开销大，官方建议能反查就反查
- `::` 内联字段（Dataview 语法）Bases 不识别，只认 frontmatter（见 [Dataview](./Dataview.md) 注意事项）
- 公式结果类型由底层数据与函数返回值决定；YAML 中含引号的公式需嵌套引号写法

## 联动参考

- **[Dataview](./Dataview.md)**：同为"查链接/查属性"场景，但字段命名空间独立（`file.inlinks` vs `file.backlinks`），不可混用。**全库孤立扫描**（本机已装）：

  ```dataview
  LIST WITHOUT ID file.link
  WHERE length(file.inlinks) = 0 AND length(file.outlinks) = 0
  ```

- **Find orphaned files and broken links**：一次性命令生成孤立文件/坏链/空文件结果文件，可忽略目录与标签（本机未装，见对话研究 2026-10-08）
- **[obsidian-maps](../仓库研究/obsidian-maps%20研究.md)**：Bases 的地图视图配套插件，依赖 Bases 框架
- **Backlink Cache**：本记录未核验其补丁是否影响 Bases 的 `file.backlinks`（官方 Bases 文档未提及，不作断言）

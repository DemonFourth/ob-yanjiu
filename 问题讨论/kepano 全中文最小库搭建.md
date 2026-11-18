# kepano 全中文最小库搭建

- **目的**：从零搭一个「全中文版」的最小 kepano 式 vault，理解「节点/边/base/视图」机制
- **来源**：kepano-obsidian 示例库（[kepano-obsidian 研究](../仓库研究/kepano-obsidian%20研究.md)），本文件为**全中文适配版**，非逐字照抄
- **命名约定**：保留文件后缀（`.md`/`.base`）与查询函数名（`contains`/`link`/`list`/`this`/`toString`）为英文，其余全部中文化
- **研究日期**：2026-11-02

## 命名规范（贯穿全程）

| 元素 | 写法 | 是否参与查询 |
| --- | --- | --- |
| 属性名 | `分类` `流派` `评分` `上次` `导演` | 是——跨文件约定，全库逐字一致 |
| 分类靶子 | `电影.md` `桌游.md` | 是——被 `link("电影")` 硬编码 |
| base 文件 | `流派.base` `电影.base` | 是——被 `![[流派.base]]` 嵌入 |
| 宿主/类型页 | `科幻.md` | 否——`this` 对象匹配，随便改 |
| 对象笔记 | `银翼杀手.md` `未来世界.md` `卡坦岛.md` | 否——只被 `[[ ]]` 链接 |
| 模板 | `图书模板.md` | 部分——被排除规则 `!file.name.contains("模板")` 依赖 |

**两处同构替换（结构不变，只换关键词）：**
- 排除规则 `'!file.name.contains("Template")'` → `'!file.name.contains("模板")'`
- 属性名全量替换，对照表见下。

### ⚠ 中文属性名是「重命名」，不是「自动生效」

本文件的中文属性名，只对**你自己的中文版笔记**成立。示例库（kepano-obsidian）里的真实属性是英文，**把本文的 base 抄进示例库必然全空**——因为没有任何笔记的 frontmatter 叫 `流派`/`创建`。

| kepano 原名 | 本文中文名 | 类型 | 用途 |
| --- | --- | --- | --- |
| `categories` | `分类` | multitext | 分类链接 |
| `genre` | `流派` | multitext | 流派链接 |
| `director` | `导演` | multitext | 导演链接 |
| `cast` | `演员` | multitext | 演员链接 |
| `author` | `作者` | multitext | 作者链接 |
| `rating` | `评分` | number | 评分（数字比较/排序必须登记） |
| `last` | `上次` | date | 上次观看/使用（日期必须登记） |
| `created` | `创建` | date | 创建日（日期必须登记） |
| `start` | `开始` | date | **事件型笔记**的开始（非日记必备） |
| `end` | `结束` | date | **事件型笔记**的结束（非日记必备） |

**三条铁律**（缺一条就静默空表）：
1. base 里出现的每个属性名，必须在**至少一篇笔记的 frontmatter 里真实存在**；
2. 日期/数字类型的属性，必须在 `types.json` 登记，否则比较/排序不成立；
3. 查询、写入、模板三处**逐字一致**（`流派` ≠ `流派s` ≠ `流派名`）。

> 缺失属性的行为：该行求值为空、不命中，**不报错**（示例库绝大多数文件没有 `start`/`end`，`Daily.base` 仍正常工作，即间接证据）。所以「属性不存在」的后果是表少几行，不是崩溃。

---

## 阶段 0：准备

| 步骤 | 做什么 |
| --- | --- |
| 0.1 | Obsidian 新建**空 vault**（独立目录，隔离实验） |
| 0.2 | 设置 → 核心插件，只开 **Bases**（其他阶段用到再开） |
| 0.3 | 建目录：`分类/` `对象/` `模板/Bases/` |

> 目录名不参与查询，用中文随便。此阶段不碰 `types.json`/`app.json`/`templates.json`。

---

## 阶段 1：让一条边转起来

**顺序：边（对象）→ 查询（base）→ 靶子（宿主）。**

### 1.1 `分类/电影.md`

```markdown
---
tags:
  - 分类
---
```

### 1.2 `对象/银翼杀手.md`

```markdown
---
分类:
  - "[[电影]]"
流派:
  - "[[科幻]]"
评分: 7
上次: 2026-11-02
---
```

### 1.3 `模板/Bases/流派.base`

```yaml
filters:
  and:
    - list(流派).contains(this)
properties:
  file.name:
    displayName: 名称
  note.评分:
    displayName: 评分
  note.上次:
    displayName: 上次
views:
  - type: table
    name: 清单
    order:
      - file.name
      - 评分
      - 上次
    sort:
      - property: 评分
        direction: DESC
```

> 此处用到 `评分` 排序 → **先建 `.obsidian/types.json` 登记类型**（见 1.5）。

### 1.4 `对象/科幻.md`

```markdown
---
tags:
  - 流派
---
![[流派.base]]
```

### 1.5 `.obsidian/types.json`

```json
{
  "types": {
    "分类": "multitext",
    "流派": "multitext",
    "导演": "multitext",
    "评分": "number",
    "上次": "date"
  }
}
```

**验证（阶段 1 完成标志）**：打开 `对象/科幻.md` 切阅读模式 → 表里出现「银翼杀手」，评分 7 正常排序。

> 1.5 应放在 1.3 之前做（base 里用到 `评分` 排序就先得登记类型）。后续阶段新增 `作者`/`创建`/`开始`/`结束` 时，按阶段 5.3 的完整表追加，**不要漏登记**。

---

## 阶段 2：按边分桶

| 步骤 | 建什么 | 内容 |
| --- | --- | --- |
| 2.1 | `对象/未来世界.md` | `分类: ["[[电影]]"]` + `流派: ["[[科幻]]"]` + `评分: 6` |
| 2.2 | `对象/卡坦岛.md` | `分类: ["[[桌游]]"]`（**无流派、无评分**） |
| 2.3 | `分类/桌游.md` | `tags: [分类]`，正文空 |
| 2.4 | `模板/Bases/电影.base` | 见下 |

### 2.4 `模板/Bases/电影.base`

```yaml
filters:
  and:
    - 分类.contains(link("电影"))
    - '!file.name.contains("模板")'
properties:
  file.name:
    displayName: 名称
  note.评分:
    displayName: 评分
  note.上次:
    displayName: 上次
views:
  - type: table
    name: 全部
    order:
      - file.name
      - 评分
```

**验证**：`分类/电影.md` 正文加 `![[电影.base]]` → 列出银翼杀手、未来世界（**不含卡坦岛**——它没有 `分类` 指向电影）。

---

## 阶段 3：一个 base 多个视图

给 `电影.base` 的 `views:` 追加（公共 filter 写一次，视图各自切）：

```yaml
  - type: table
    name: 高分
    filters:
      and:
        - note.评分 > 6
    order:
      - file.name
      - 评分
```

**验证**：`分类/电影.md` 里 `![[电影.base#高分]]` → 只出评分 > 6 的（银翼杀手）。

---

## 阶段 4：模板让边成为默认动作

### 4.1 开核心插件 **Templates**

### 4.2 `模板/图书模板.md`

```markdown
---
分类: []
流派: []
评分:
作者: []
创建: {{date}}
---
```

### 4.3 设置 → 模板文件夹 = `模板`

**验证**：新建笔记 → 插入图书模板 → 填空 → 命名。新节点自动长「边」字段，且名字含「模板」的文件被所有 base 排除，不会混进结果。

---

## 阶段 5：日期版（可选）

### 5.0 先分清两个「创建时间」——`file.ctime` ≠ `创建`

| | `file.ctime` | `创建`（frontmatter 属性） |
| --- | --- | --- |
| 来源 | 文件系统 | 笔记属性，模板写入 |
| 谁给值 | Obsidian 自动 | `{{date}}` 或手写 |
| 会变吗 | 复制/导入/OneDrive 落地会重置 | 不变，可回填历史 |
| Bases 写法 | `file.ctime`（内置 Date） | `创建`（登记 date 后也是 Date） |
| 典型格式 | `file.ctime.format("YYYY-MM-DD")` | `创建.toString().contains(...)` |

**`created` / `创建` 不是内置字段。** kepano 的 `created` 是他自己在模板里写的 frontmatter 属性（`created: {{date}}`），`types.json` 登记为 `date`；所以 `created.toString()` 是「把这条 frontmatter 日期转成字符串再子串匹配」，跟文件系统创建时间无关。`toString()` 是 Bases 里任意类型都有的方法（含 Date），语法本身没问题。

**两种写法二选一，别混用：**

| 方案 | 写入侧 | 查询侧 | 取舍 |
| --- | --- | --- | --- |
| **A. 自建属性（kepano 原样）** | 模板写 `创建: {{date}}` | `创建.toString().contains(this.file.name)` | 可回填、跨设备稳定；但模板没写它就没有 |
| **B. 文件系统时间** | 不用属性 | `file.ctime.format("YYYY-MM-DD") == this.file.name` | 零属性；但复制/同步会重置，且文件名必须正好是日期 |

> OneDrive 库里 `file.ctime` 会被同步重置（见 [文件创建与修改时间展示](../使用经验/文件创建与修改时间展示.md)），所以「写作日」优先 A。

### 步骤

| 步骤 | 做什么 |
| --- | --- |
| 5.1 | 开核心插件 Daily notes，日记文件夹 `日记/` |
| 5.2 | 建 `模板/Bases/日记.base`（见下；**先建被嵌入的 base**） |
| 5.3 | `types.json` 追加 `创建: date`（完整版见下） |
| 5.4 | 建 `模板/日记模板.md`（见下），Daily notes 设置里「模板」指向它、日期格式保持 `YYYY-MM-DD` |
| 5.5 | 让 Daily notes 新建当天日记，或手建 `日记/2026-11-02.md` |

**前提**：`5.4` 必须真的把 `创建` 写进笔记 frontmatter——只写 base 不写属性，表永远是空的。

### 5.2 `模板/Bases/日记.base`（最小版，只查 3 条）

```yaml
filters:
  or:
    - file.name.contains(this.file.name)
    - 创建.toString().contains(this.file.name)
    - file.links.contains(this.file)
properties:
  file.name:
    displayName: 名称
  note.创建:
    displayName: 创建
views:
  - type: table
    name: 当天
    order:
      - file.name
      - 创建
```

**完整版（与原版 5 条对齐）**——仅当你的库里有「事件型笔记」带 `开始`/`结束` 时才加这两条，否则它们恒为空、白占两行：

```yaml
filters:
  or:
    - file.name.contains(this.file.name)
    - 创建.toString().contains(this.file.name)
    - 开始.toString().contains(this.file.name)
    - 结束.toString().contains(this.file.name)
    - file.links.contains(this.file)
```

> 原版 `start`/`end` 是**会议/旅行/事件**笔记的起止日，不是日记本身的字段；`Daily.base` 把它们并进同一个 `or`，是为了「这一天发生了什么」。没有事件笔记时删掉不影响功能。
>
> 只有带 `创建` 的笔记才会命中第二条；不带该属性的笔记靠 `file.links`（链向当天日记）关联。所以「当天列表」的完整度，取决于你有没有把相关笔记链到日记上。

### 5.4 `模板/日记模板.md`

```markdown
---
tags:
  - 日记
创建: {{date}}
---
![[日记.base]]
```

> 核心 Templates 的 `{{date}}` 默认输出 `YYYY-MM-DD`，与 Daily notes 默认文件名一致；若你改过日期格式，两边要保持同一种写法。

### 5.3 `types.json`（阶段 1 基础上完整追加）

```json
{
  "types": {
    "分类": "multitext",
    "流派": "multitext",
    "导演": "multitext",
    "演员": "multitext",
    "作者": "multitext",
    "评分": "number",
    "上次": "date",
    "创建": "date",
    "开始": "date",
    "结束": "date"
  }
}
```

> 日期版与类型版**是同一套机制**：都用 `this` 宿主驱动，区别只在类型靠边匹配、日期靠字符串包含。

### 5.6 本文件 base 语法的自检（依据 obsidian-bases skill）

| 规则 | 本文件是否符合 |
| --- | --- |
| `properties:` 里 note 属性必须带 `note.` 前缀，否则 `displayName` 被忽略 | ✔ 全用 `note.评分`/`note.上次`/`note.创建` |
| `order`/`filters`/`sort` 里可裸写属性名 | ✔ 用裸名 |
| `sort.direction` 必须大写 `ASC`/`DESC` | ✔ 用 `DESC` |
| 表达式以 `!` 开头必须整体加引号 | ✔ 排除规则已用单引号 |
| 顶层 `filters` 对象只能有一个键（`and`/`or`/`not`） | ✔ 未嵌套多层非受控结构 |
| `file.ctime` 是内置 Date；`创建` 是自定义属性 | ✔ 阶段 5.0 已分开说明 |
| `file.name` vs `file.basename` | ⚠ skill 表把两者分开（`basename` 去扩展名），`file.name.contains(this.file.name)` 直接沿用示例库写法；若发现同名日期文件漏匹配，可试 `file.basename.contains(this.file.basename)`（未单独核验） |
| `file.links.contains(this.file)` | ⚠ 沿用示例库实战写法；官方函数表只写 `list.contains(value)`，元素类型未明示，未单独核验 |

---

## 贯穿全程的规则

1. **每步做完都验证**（切阅读模式看表），别攒到最后。最难的其实是「拼写一致」，攒到最后找不到哪步错。
2. **两类引用规则**：
   - frontmatter 链接（边）→ 可先声明、靶子后补（`[[导演]]` 指向不存在的文件也合法）
   - 正文 `![[X.base]]` 嵌入 → **X 必须先建**，否则空占位
3. **中文属性名若在表达式里报解析错**，给整个表达式加引号（如 `- 'list(流派).contains(this)'`）——YAML 引号规则，kepano 英文名裸写没问题。
4. **模板名必须含「模板」字样**：所有 base 的排除规则 `!file.name.contains("模板")` 依赖它；若模板名改成不含「模板」，会混进查询结果。
5. **base 里的属性名必须「真实存在 + 已登记 + 逐字一致」**：查询写 `创建`，但笔记里没有 `创建` → 表少行不报错（静默）；日期/数字没在 `types.json` 登记 → 比较/排序不生效。**写 base 前先问：这个属性，哪篇笔记会写它？模板负责写它吗？**
6. **中文版不能直接抄进示例库**：kepano 示例库属性是英文（`created`/`start`/`end`），本文的中文 base 在示例库里必然全空。两套名字不要混用。

---

## 相对示例库的差异（诚实说明）

| 部分 | 示例库 | 本中文版 | 关系 |
| --- | --- | --- | --- |
| `list(genre).contains(this)` | `list(流派).contains(this)` | 同构，属性名中文化 |
| `categories.contains(link("Movies"))` | `分类.contains(link("电影"))` | 同构，属性名+分类名中文化 |
| `'!file.name.contains("Template")'` | `'!file.name.contains("模板")'` | 同构，关键词中文化 |
| `properties` 4 列 + `sort` | 3 列 + `sort` | 精简（最小闭环够用） |
| 无 | 模板排除规则改用「模板」 | 唯一适配，无功能损失 |

**没有增加任何结构，只有同构替换 + 精简。**

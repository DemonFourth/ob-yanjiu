# kepano 全中文最小库搭建（从零版）

- **目的**：在空 vault 里从零搭一个「全中文版」最小 kepano 式库，理解「节点 / 边 / base / 视图」机制。
- **依据**：kepano-obsidian 示例库（见 [kepano-obsidian 研究](../仓库研究/kepano-obsidian%20研究.md)）+ obsidian-bases / obsidian-markdown skill 规范校验。
- **命名约定**：文件后缀（`.md`/`.base`）与查询函数名（`contains`/`link`/`list`/`this`/`toString`/`format`）保留英文，其余中文化。
- **适用**：Obsidian 1.14+，只需核心插件 Bases / Templates / Daily notes，零社区插件。

---

## 一、先读懂机制（一页）

```
对象笔记（点） ──genre──► 类型笔记（点）
      │                        │
      └──categories──► 分类笔记（点）
                               │
                        ![[流派.base]]
                               │
                     filters: 谁的流派边指向 this？
                               │
                            表格
```

| 概念 | 定义 |
| --- | --- |
| **点** | 一篇笔记。对象、类型、分类、人物、地点都是点。 |
| **边** | frontmatter 属性里的**一个链接**：`流派: ["[[科幻]]"]` = 一条指向「科幻」的边。属性名是边的**类型**，链接是边的**终点**。 |
| **base** | 一段查询：`filters` 圈范围，`views` 定怎么显示。它是「问题」。 |
| **this** | 嵌入 base 的那篇笔记（代码块形态=本篇；`.base` 文件形态=嵌入它的笔记；侧边栏=主区活动文件）。它是「参数」。 |
| **list(x)** | 把 x 包成列表（已是列表则不变），让单值/多值都能安全 `.contains()`。 |
| **视图** | 一个 base 里的一份「切法」（`views` 下一项）。公共 `filters` 写一次，视图各自再加条件。 |

一句话：**不维护清单，只维护关系；清单是关系的投影。**

---

## 二、命名与属性约定

### 属性对照表

| kepano 原名 | 本中文版 | 类型 | 用途 |
| --- | --- | --- | --- |
| `categories` | `分类` | multitext | 分类链接 |
| `genre` | `流派` | multitext | 流派链接 |
| `director` | `导演` | multitext | 导演链接 |
| `cast` | `演员` | multitext | 演员链接 |
| `author` | `作者` | multitext | 作者链接 |
| `rating` | `评分` | number | 评分（比较/排序必须登记） |
| `last` | `上次` | date | 上次观看/使用（日期必须登记） |
| `created` | `创建` | date | 写作日（frontmatter 属性） |
| `start` | `开始` | date | 事件型笔记的起止（可选） |
| `end` | `结束` | date | 事件型笔记的起止（可选） |

### 三条铁律

1. **真实存在**：base 查询的属性，必须至少在一篇笔记的 frontmatter 里真的写过。没写 = 求值为空 = 不命中（**不报错**，只是表少行）。
2. **类型登记**：日期/数字属性必须在 `.obsidian/types.json` 登记，否则 `>`、排序、日期函数不生效。
3. **逐字一致**：查询、frontmatter、模板三处同名（`流派` ≠ `流派s` ≠ `流派名`），漏一处就静默空表。

### 中文名是重命名，不是内置

- 这些中文属性只对**你自己的中文版笔记**成立。
- kepano 示例库的属性是英文（`genre`/`created`/`start`…），**本文的 base 抄进示例库必然全空**。
- `创建` ≠ `file.ctime`：前者是你写入的 frontmatter 日期，后者是文件系统时间（复制/同步会重置）。

### 哪些名字能随便改

| 名字 | 是否参与查询 | 改动代价 |
| --- | --- | --- |
| 属性名（`流派`/`分类`） | 是（跨文件约定） | 高：全库三处同步 |
| 分类靶子名（`电影`） | 是（被 `link("电影")` 写死） | 中：改文件名 + 所有 `link()` |
| base 文件名（`流派.base`） | 是（被 `![[流派.base]]` 嵌入） | 中：改文件名 + 所有嵌入 |
| 对象名（`银翼杀手`） | 否 | 零，随便改 |
| 宿主/类型页名（`科幻`） | 否（`this` 是对象匹配） | 零，随便改 |
| 目录名（`对象/`） | 否 | 零 |

---

## 三、阶段 0：准备

| 步骤 | 操作 |
| --- | --- |
| 0.1 | Obsidian 新建**空 vault**（独立目录，隔离实验） |
| 0.2 | 设置 → 核心插件：开 **Bases**；Templates / Daily notes 到对应阶段再开 |
| 0.3 | 建目录：`分类/`、`对象/`、`模板/Bases/` |

---

## 四、阶段 1：让一条边转起来

**依赖顺序：类型登记 → 靶子 → 对象（写边）→ base → 宿主（嵌 base）。**
正文里的 `![[X]]`，X 必须先存在；frontmatter 的 `[[Y]]` 可以先悬空（靶子后补也合法）。

### 1.1 `.obsidian/types.json`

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

> 先用最小集；后续新增属性时整份补全（阶段 7 给完整版）。

### 1.2 `分类/电影.md`

```markdown
---
tags:
  - 分类
---
```

### 1.3 `对象/银翼杀手.md`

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

### 1.4 `模板/Bases/流派.base`

```yaml
filters:
  and:
    - 'list(流派).contains(this)'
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

### 1.5 `对象/科幻.md`

```markdown
---
tags:
  - 流派
---
![[流派.base]]
```

### 1.6 验证

打开 `对象/科幻.md` → 切阅读模式 → 表里出现「银翼杀手」，评分 7，按评分降序。

> 没有表：先查 `流派` 拼写、`科幻.md` 是否真的写了 `![[流派.base]]`、base 文件是否在 `模板/Bases/`。
> 有表但空：查 `银翼杀手.md` 的 `流派` 是否写了 `"[[科幻]]"`；再查嵌入时 `this` 是否指向 `科幻`。

---

## 五、阶段 2：按边分桶

| 步骤 | 建什么 | 内容 |
| --- | --- | --- |
| 2.1 | `对象/未来世界.md` | `分类: ["[[电影]]"]` + `流派: ["[[科幻]]"]` + `评分: 6` |
| 2.2 | `对象/卡坦岛.md` | `分类: ["[[桌游]]"]`（**无流派、无评分**） |
| 2.3 | `分类/桌游.md` | `tags: [分类]` |
| 2.4 | `模板/Bases/电影.base` | 见下 |
| 2.5 | `分类/电影.md` 正文追加 | `![[电影.base]]` |

### 2.4 `模板/Bases/电影.base`

```yaml
filters:
  and:
    - '分类.contains(link("电影"))'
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
      - 上次
```

**两种 base 的区别：**

| base | 过滤 | 语义 |
| --- | --- | --- |
| `流派.base` | `list(流派).contains(this)` | 宿主驱动：嵌在哪篇就列「指向它」的 |
| `电影.base` | `分类.contains(link("电影"))` | 分类表：范围写死，和宿主无关 |

### 2.6 验证

- `分类/电影.md` → 出银翼杀手、未来世界，**不出卡坦岛**。
- 把 `卡坦岛` 绑到 `![[电影.base]]` 也不会进（它没有指向「电影」的边）。
- 打开 `科幻.md` → 仍只有银翼杀手、未来世界（卡坦岛无流派）。

---

## 六、阶段 3：一个 base 多个视图

在 `电影.base` 的 `views:` 下追加第二项（公共 `filters` 不重复写）：

```yaml
  - type: table
    name: 高分
    filters:
      and:
        - '评分 > 6'
    order:
      - file.name
      - 评分
    sort:
      - property: 评分
        direction: DESC
```

`分类/电影.md` 里改用指定视图：

```markdown
![[电影.base]]
![[电影.base#高分]]
```

**验证**：第二张表只剩银翼杀手（评分 7；未来世界 6 不满足 `> 6`）。

---

## 七、阶段 4：模板让边成为默认动作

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

### 4.3 设置 → 模板 → 模板文件夹 = `模板`

### 4.4 `types.json`（整份替换，含 `作者`）

```json
{
  "types": {
    "分类": "multitext",
    "流派": "multitext",
    "导演": "multitext",
    "评分": "number",
    "上次": "date",
    "作者": "multitext"
  }
}
```

**验证**：新建笔记 → 插入「图书模板」→ 填 `分类: ["[[电影]]"]`、`流派: ["[[科幻]]"]` → 命名 → 它自动出现在两张表里。

> 模板名必须含「模板」二字：所有 base 用 `'!file.name.contains("模板")'` 排除模板自身。改名就要同步改这条规则。

---

## 八、阶段 5：日期版（可选）

### 5.0 先分清 `file.ctime` 与 `创建`

| | `file.ctime` | `创建`（frontmatter） |
| --- | --- | --- |
| 来源 | 文件系统 | 模板写入 `创建: {{date}}` |
| 会变吗 | 复制/导入/OneDrive 落地会重置 | 不变，可回填历史 |
| 写法 | `file.ctime.format("YYYY-MM-DD")` | `创建.toString().contains(...)` |

`创建` 不是内置字段；`toString()` 是 Bases 任意类型（含 Date）都有的方法。

**二选一：**

| 方案 | 写入侧 | 查询侧 | 取舍 |
| --- | --- | --- | --- |
| A. 自建属性（kepano 原样） | 模板写 `创建: {{date}}` | `创建.toString().contains(this.file.name)` | 写作日稳定；模板没写就没有 |
| B. 文件系统时间 | 不用属性 | `file.ctime.format("YYYY-MM-DD") == this.file.name` | 零属性；会随同步重置，文件名须正好是日期 |

### 5.1 `模板/Bases/日记.base`（最小版）

```yaml
filters:
  or:
    - 'file.name.contains(this.file.name)'
    - '创建.toString().contains(this.file.name)'
    - 'file.links.contains(this.file)'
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

**完整版**（有「事件型笔记」带 `开始`/`结束` 时才加后两条）：

```yaml
filters:
  or:
    - 'file.name.contains(this.file.name)'
    - '创建.toString().contains(this.file.name)'
    - '开始.toString().contains(this.file.name)'
    - '结束.toString().contains(this.file.name)'
    - 'file.links.contains(this.file)'
```

> `开始`/`结束` 是会议/旅行等事件笔记的起止日，不是日记本身的字段。没有事件笔记时删掉不影响。

### 5.2 `types.json`（整份替换，终版）

```json
{
  "types": {
    "分类": "multitext",
    "流派": "multitext",
    "导演": "multitext",
    "评分": "number",
    "上次": "date",
    "作者": "multitext",
    "创建": "date",
    "开始": "date",
    "结束": "date"
  }
}
```

### 5.3 `模板/日记模板.md`

```markdown
---
tags:
  - 日记
创建: {{date}}
---
![[日记.base]]
```

### 5.4 Daily notes 设置

- 文件夹：`日记/`
- 模板：`模板/日记模板`
- 日期格式：`YYYY-MM-DD`（与 `{{date}}` 输出一致）

### 5.5 验证

让 Daily notes 建今天的日记 → 表里出现它自己（以及所有链向它、或 `创建` 含今天的笔记）。

> 只有带 `创建` 的笔记会命中第二条；其余靠 `file.links`。**想让某篇笔记出现在当天，就把它链接到当天日记**，或给它写 `创建`。

---

## 九、验收清单

- [ ] `科幻.md` 出现银翼杀手、未来世界
- [ ] `电影.md` 出现银翼杀手、未来世界，不出现卡坦岛
- [ ] `电影.base#高分` 只剩银翼杀手
- [ ] 卡坦岛在 `桌游` 相关视图里出现，在流派视图里消失
- [ ] 用图书模板新建一篇并填边，自动进表
- [ ] 模板自身不出现在任何表里
- [ ] 日记页只列当天相关笔记
- [ ] 按评分排序正确（说明 `评分` 已登记 number）

---

## 十、故障排查

| 现象 | 最可能原因 | 处理 |
| --- | --- | --- |
| 代码块不渲染 | 只写了表达式，缺 `filters:`/`views:` 结构 | 补完整三段；或改 `![[X.base]]` |
| 有表但空 | 属性名拼写不一致 / 笔记没写这条边 / 宿主 `this` 不对 | 逐字核对三处；临时加一条边验证 |
| 排序/比较不生效 | 属性未在 `types.json` 登记 | 登记 `number`/`date` 后重开 base |
| 模板混进结果 | 模板名不含「模板」或排除规则写的是 `Template` | 统一成 `"模板"` |
| 日期列全空 | 模板没写 `创建`，或写成了 `file.ctime` 却查 `创建` | 二选一并统一 |
| 中文属性名解析异常 | 表达式未加引号 | 整条表达式用单引号包住 |

---

## 十一、与示例库的差异与未核验项

| 项 | 示例库 | 本版 | 性质 |
| --- | --- | --- | --- |
| 排除规则 | `!file.name.contains("Template")` | `!file.name.contains("模板")` | 同构替换 |
| 属性名 | `genre`/`categories`… | `流派`/`分类`… | 同构替换 |
| 列与排序 | 更多列 | 精简到最小闭环 | 简化 |
| `file.name` vs `file.basename` | 用 `file.name` | 同 | ⚠ skill 表把两者分开；若同日期文件漏匹配，试 `file.basename.contains(this.file.basename)` |
| `file.links.contains(this.file)` | 用 | 同 | ⚠ 官方 `list.contains(value)` 未明示元素类型，沿用示例库实战写法 |

---

## 十二、不要做的事

1. **不要把本文的中文 base 抄进 kepano 示例库**：属性名不同，必然全空。
2. **不要给缺边的笔记硬补属性**：边 = 真实关系；`卡坦岛` 没有流派是合法的。
3. **不要在写了几十篇后改属性名/分类名**：成本最高的两类改名。
4. **不要混用 `file.ctime` 与 `创建`**：一个查文件系统，一个查 frontmatter。
5. **不要用 tag 做分类又同时用链接做分类**：选定一套；本版选链接。

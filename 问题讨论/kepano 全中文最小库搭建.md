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
- 属性名 `categories`/`genre` → `分类`/`流派`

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

| 步骤 | 做什么 |
| --- | --- |
| 5.1 | 开核心插件 Daily notes，日记文件夹 `日记/` |
| 5.2 | `模板/Bases/日记.base`（见下） |
| 5.3 | `日记/2026-11-02.md`，正文 `![[日记.base]]` |
| 5.4 | `types.json` 登记 `创建: date` |

### 5.2 `模板/Bases/日记.base`

```yaml
filters:
  or:
    - file.name.contains(this.file.name)
    - 创建.toString().contains(this.file.name)
    - 开始.toString().contains(this.file.name)
    - 结束.toString().contains(this.file.name)
    - file.links.contains(this.file)
properties:
  file.name:
    displayName: 名称
views:
  - type: table
    name: 当天
    order:
      - file.name
```

> 日期版与类型版**是同一套机制**：都用 `this` 宿主驱动，区别只在类型靠边匹配、日期靠字符串包含。

---

## 贯穿全程的规则

1. **每步做完都验证**（切阅读模式看表），别攒到最后。最难的其实是「拼写一致」，攒到最后找不到哪步错。
2. **两类引用规则**：
   - frontmatter 链接（边）→ 可先声明、靶子后补（`[[导演]]` 指向不存在的文件也合法）
   - 正文 `![[X.base]]` 嵌入 → **X 必须先建**，否则空占位
3. **中文属性名若在表达式里报解析错**，给整个表达式加引号（如 `- 'list(流派).contains(this)'`）——YAML 引号规则，kepano 英文名裸写没问题。
4. **模板名必须含「模板」字样**：所有 base 的排除规则 `!file.name.contains("模板")` 依赖它；若模板名改成不含「模板」，会混进查询结果。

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

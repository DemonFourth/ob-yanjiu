# jsoncanvas 研究

> 仓库：https://github.com/obsidianmd/jsoncanvas
> Star: 3676 · Fork: 164 · 许可：MIT
> 分支：main

---

## 一、定位

Obsidian Canvas 文件的开放 JSON schema。`.canvas` 格式就是这个 schema 的实例，任何工具按此格式读写，就能与 Obsidian Canvas 互操作。

这是 Obsidian 生态中格局最大的开放举措之一——把自己的私有文件格式拆出来做成公共标准。

---

## 二、仓库结构

```
jsoncanvas/
├── .layouts/                   # GitHub Pages 文档站模板
│   ├── canvas.html             # 示例 Canvas 渲染页
│   ├── docs.html
│   └── nav.html
├── docs/
│   └── apps.md                 # 已支持的工具列表（核心内容）
└── 404.md                      # 自定义 404
```

仓库本身不存 schema 源码（schema 内嵌在 Obsidian 桌面端二进制中），而是以文档形式展示**格式规范**和**生态兼容列表**。

---

## 三、生态兼容列表（docs/apps.md）

### 应用

| 名称 | 存储 | 导入 | 导出 |
|------|:----:|:----:|:----:|
| [Obsidian](https://obsidian.md/) | ✓ | ✓ | ✓ |
| [Charkoal](https://charkoal.dev/) | ✓ | ✓ | ✓ |
| [Kinopio](https://kinopio.club/) | — | ✓ | ✓ |
| [Flowchart Fun](https://flowchart.fun/) | — | ✓ | ✓ |
| [hi-canvas](https://hi-canvas.marknoteapp.com/) | — | ✓ | ✓ |
| [OrgPad](https://orgpad.info/) | — | ✓ | ✓ |
| [Ideaflip](https://ideaflip.com/) | — | ✓ | ✓ |

### 转换工具

| 工具 | 方向 | 说明 |
|------|------|------|
| Heptabase to JSONCanvas | Heptabase → Canvas | GitHub 开源工具 |
| jsoncanvas-to-mermaid | Canvas → Mermaid | 在线演示 |
| pgraphs (npm) | Canvas → Property Graph | 图数据库转换 |

### 各语言 SDK

| 语言 | 包 |
|------|-----|
| Dart | `json_canvas` (pub.dev) |
| Go | `go-jsoncanvas` (GitHub) |
| Python | `PyJSONCanvas` (PyPI) |
| React | `react-jsoncanvas` (GitHub) |
| Ruby | `json_canvas` (crates.io 类) |
| Rust | `jsoncanvas` (crates.io) |
| TypeScript | `@trbn/jsoncanvas` (npm) |
| Vue | `vue-json-canvas` (GitHub) |
| Rehype | `rehype-jsoncanvas` (GitHub) |

---

## 四、对插件开发的意义

### Canvas 类插件必须遵守的约束

所有 Canvas 增强插件（Canvas Enhance / Advanced Canvas / Enhanced Canvas / Canvas MindMap）底层都读写 `.canvas` 文件，**必须尊重 jsoncanvas schema**：

1. **不要修改节点/边的基础字段**：schema 定义了节点（Node）、边（Edge）、画布（Canvas）的核心结构，随意扩展会导致其他工具无法读取
2. **扩展用 `data` 字段**：如果需要存自定义元数据，放在节点的 `data` 属性里，不要新增顶层字段
3. **读兼容、写严格**：读取时容忍未知字段（forward compatible），写入时严格遵守 schema

### Enhanced Canvas 的案例

`Enhanced Canvas` 插件通过自动为节点/边添加 frontmatter 属性实现双向链接，这正是 jsoncanvas 设计的"扩展机制"的典范——不破坏 schema，只是在节点数据中附加额外信息。

---

## 五、与已有研究的联动

| 已研究插件/仓库 | 联动点 |
|----------------|--------|
| Canvas Enhance | 在其上构建视觉增强，须遵守 jsoncanvas schema |
| Advanced Canvas | 同上，流程图形状等扩展不影响底层格式 |
| Enhanced Canvas | 双向链接同步的实现方式正是 jsoncanvas 设计的正确用法 |
| Canvas MindMap | 专注导图的子集，不触碰 schema 核心 |
| Obsidian 官方仓库分析 | jsoncanvas 是"数据与格式层"的核心，Star 3676 反映社区对开放格式的强烈需求 |

---

*研究时间：2026年*
*数据来源：https://github.com/obsidianmd/jsoncanvas*

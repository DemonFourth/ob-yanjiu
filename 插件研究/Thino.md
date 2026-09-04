# Thino（原 Obsidian Memos）

## 基本信息

- **插件名称**：Thino（原 Obsidian Memos）
- **仓库地址**：https://github.com/quorafind/obsidian-thino/
- **文档地址**：https://thino.pkmer.net/
- **版本状态**：v2.0.0+ 不再开源（核心功能免费，高级功能需付费 Pro 授权）
- **核心定位**：快速捕获灵感/想法/memo 的 Obsidian 插件

## 核心功能

- 所有 Thino 内容均来源于你的笔记（即 Thino 不另建独立数据库，而是读写你的 `.md` 文件）
- 免费版仅支持**日记模式**（Daily Notes），Pro 版支持多源（多文件、单文件、Canvas 等）
- 输入格式：`- 22:15 {你的内容}`，写入日记文件指定标题下
- 支持任务标记：`- [ ] 19:00 待办事项`

## 四种保存类型详解

**入口**：Thino 插件设置 → **高级设置** → **多源设置（Multi-source Settings）**

| 模式 | 适用版本 | 数据存储方式 | 默认路径 |
|------|---------|-------------|----------|
| **日记模式（Diary）** | 免费 / Pro | 写入**日记文件**中指定标题下 | 由日记插件路径决定 |
| **单文件模式（Single File）** | Pro | 全部写入一个 `.md` 文件 | 根目录 `basic.thino.md`，可自定义 |
| **多文件模式（Multi-file）** | Pro | 每个 Thino 一个独立 `.md` 文件 | Thino 文件夹，可自定义 |
| **Canvas 模式** | Pro | 保存到 Canvas 白板文件 | `basic.thino.canvas`，可自定义 |

### 日记模式（Diary Mode）

- 免费版唯一可用的模式，依赖 Obsidian 核心「日记」插件
- 需要配置两个字段：
  1. **解析指定标题后的内容**（如 `# Journal`）—— 只有该标题下方的行才被解析为 Thino
  2. **在指定标题后插入 Thino** —— 新 Thino 插入到该标题下方，标题不存在则追加到文末
- 日记文件中的存储格式：`- 22:15 {内容}`

### 单文件模式（Single File Mode）

- 所有 Thino 集中写入一个 `.md` 文件
- 按标题和 Callout 区块组织，每个 Thino 是一个 Callout，内含 id、createdAt 等元数据
- 注意：不要将两个 Callout 紧贴在一起，Obsidian 的解析可能导致数据混乱

### 多文件模式（Multi-file Mode）

- 每个 Thino 生成一个独立的 `.md` 文件
- 文件内容为用户输入的文本，元数据存储在 YAML Frontmatter 中

### Canvas 模式

- 保存到 Obsidian Canvas 白板文件（`.canvas`）
- 默认在 `basic.thino.canvas` 中，也会索引其他以 `thino.canvas` 命名的文件
- 新卡片自动创建在当前最后一张卡片下方 200px 处

### 关于你提到的 "Journal"

"Journal" **不是**一种独立的保存类型。它是**日记模式下的配置项**——默认的标题名称。在日记模式的多源设置中，你可以配置「解析指定标题后的内容」和「在指定标题后插入 Thino」，默认值都是 `# Journal`。你可以改成任意标题，如 `# 日记`、`# 随笔` 等。

## 基本使用流程

1. 启用 Obsidian 核心「日记」插件并设置好日记路径
2. 进入 Thino 设置 → 高级设置 → 多源设置，配置标题字段
3. 点击左侧功能区 Thino 图标打开 Thino 界面
4. 在输入框写内容，点击 `noteit` 按钮
5. 内容自动写入对应位置，格式为 `- HH:mm {内容}`

## 注意事项

- 切换文件模式后建议重启 Obsidian 确保配置正确加载
- 频繁修改单文件的文件名或路径不建议，如需修改，先移动文件，再改设置，然后重启
- 文件名不要使用非法字符：`? , / \ * < > |`
- 高级设置中的「默认 Thino 组成」在 v2.2.2+ 已锁定，不建议修改
- 非日记模式下，id 和 createdAt 是重要元数据，不要随意修改
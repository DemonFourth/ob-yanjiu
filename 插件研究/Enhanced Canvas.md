# Enhanced Canvas (robertttbs/obsidian-enhanced-canvas)

## 基本信息

- **作者：** RobertttBS
- **GitHub：** https://github.com/robertttbs/obsidian-enhanced-canvas
- **许可证：** MIT
- **Stars：** 47

## 核心功能

### 双向链接同步（核心特色）

**节点添加时：**
- 自动为添加的笔记节点生成 `canvas` 属性，值为对应 `.canvas` 文件的链接
- 实现笔记 → Canvas 的回链

**边添加时：**
- 自动在被链接笔记的 frontmatter 中生成属性，属性名以画布文件名命名（去除 `.canvas` 后缀）
- 例如画布文件名为 `Canvas 1.canvas`，则在目标笔记中添加 `Canvas 1` 属性
- 实现 Canvas 边 → 笔记的反向链接

**节点聚焦：**
- 从笔记中点击 `.canvas` 文件链接时，自动在画布中定位并缩放至对应节点

**文件操作：**
- 删除或重命名 `.canvas` / Markdown 文件时，自动更新所有相关属性

### 按标题拆分节点
右键文件（文本）节点 → "Split by headings"，将单个节点按标题层级拆分为树状结构。

### 发送笔记到画布
- **"Send to Canvas"**：将当前笔记推送到指定画布，自动添加 `canvas` 属性
- **"Send to Selected Canvas"**：将笔记添加到上次使用的画布，无需再次选择

### 自动调整节点大小
- 双击底部边缘触发自动调整
- 拖拽右侧边调整宽度时，高度自动适应文本内容
- 拖拽底部边缘手动调整高度会禁用自动调整

### 边优化命令
- **Adjust edges with shortest path：** 用最短路径优化选中节点间的边
- **Delete edges between selected nodes：** 删除选中节点间的所有边
- **Add edges according to the links in notes：** 根据笔记内现有链接自动创建边（同时应用最短路径优化，支持所有节点类型）
- **Remove the property of all nodes in current Canvas：** 清除当前画布所有节点属性

### 隐藏 Frontmatter
默认隐藏画布节点内的 frontmatter（属性），v1.0.12 起生效。如需显示，在 `style.css` 中注释掉相应规则。

## 设置项

无明显分组设置，主要通过命令和自动行为驱动。

## 安装

社区插件市场搜索 **Enhanced Canvas**，安装启用后自动处理现有 `.canvas` 文件。

## 注意事项

- 所有属性在插件启用时自动生成，禁用时自动删除
- 与 obsidian-canvas-enhance 可能产生 frontmatter 属性写入冲突，同时使用时需注意
- 项目包含 `Canvas.d.ts` 类型定义和 `CLAUDE.md`/`AGENTS.md`，有完善开发文档

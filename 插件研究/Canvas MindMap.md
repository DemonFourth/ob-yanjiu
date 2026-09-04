# Canvas MindMap (quorafind/Obsidian-Canvas-MindMap)

## 基本信息

- **作者：** Quorafind
- **GitHub：** https://github.com/quorafind/Obsidian-Canvas-MindMap
- **许可证：** 未注明（MIT 常见）
- **Stars：** 374
- **定位：** 纯思维导图插件，专一解决 Canvas 思维导图工作流

## 核心功能

### 思维导图操作

**快捷键：**
- `Tab` — 创建子节点（需先按 Escape 退出编辑模式）
- `Enter` — 创建同级节点（可在设置中更改）
- `Alt + 方向键` — 在节点间导航
- `Cmd/Ctrl + 方向键` — 创建浮动节点（无边连接）
- `Cmd/Ctrl + Shift + 方向键` — 创建子节点（快捷方式）

**命令：**
- Create child node
- Create sibling node
- Create floating node
- Enter/exit edit mode

### 自动布局
支持按特定方向自动排列节点树。

### 树形选择
可选中某节点的整棵子树。

### 边颜色自定义
可为节点间的边更改颜色。

## 安装

- 社区插件市场搜索 **Canvas MindMap**
- 或通过 BRAT 添加 `quorafind/canvas-mindmap`
- 手动：将 `main.js`、`manifest.json`、`styles.css` 放入 `.obsidian/plugins/obsidian-canvas-mindmap/`

## 注意事项

- 功能聚焦于思维导图，无样式/演示/元数据等扩展功能
- 与 Canvas Enhance 的思维导图功能有重叠，但实现方式独立
- 代码库结构简洁（仅 src/ 目录 + 配置文件），约 74 次提交
- 与 Enhanced Canvas（robertttbs）可同时使用，功能不冲突

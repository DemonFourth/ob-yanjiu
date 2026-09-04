# Advanced Canvas (Developer-Mike/obsidian-advanced-canvas)

## 基本信息

- **作者：** Developer-Mike
- **GitHub：** https://github.com/Developer-Mike/obsidian-advanced-canvas
- **许可证：** GPL-3.0
- **Stars：** 1.5k（社区原版，影响力最大）
- **关系：** Canvas Enhance 的 fork 源头，两者同源

## 核心功能

### 标准化格式
基于 JSON Canvas 格式，引入 **Advanced JSON Canvas** 格式，增加更多功能和灵活性。

### 完整元数据缓存支持
- `.canvas` 文件接入 Obsidian 关系图谱、出链、反向链接
- `app.metadataCache.fileCache[<filepath>]` 包含完整的 hash 和 nodes 信息
- 支持 `getCache` / `getFileCache` 获取节点级元数据

### Frontmatter 支持
- 在画布视图右上角点击 "info" 图标直接编辑 frontmatter
- 支持标签、别名、CSS 类、自定义属性
- 可通过全局搜索搜索这些属性

### 自动文件节点边
- 根据 `canvas-edges` frontmatter 属性自动创建文件节点间的边

### 单节点链接与嵌入
- `[[canvas-file-name#node-id]]` 链接单个节点
- `![[canvas-file-name#node-id]]` 嵌入单个节点内容

### 更好的默认设置
- 新节点强制网格对齐
- 自定义文本/文件节点默认尺寸和最小尺寸
- 可禁用字体缩放随缩放级别变化

### 原生风格文件搜索
- `Ctrl+F` 在画布内搜索文本

### 节点样式
- **流程图形状：** Terminal、Process、Decision、Input/Output、On-page Reference、Predefined Process、Document、Database
- **边框样式：** 实线、虚线、点线、无边框
- **文本对齐：** 左/中/右
- **自动调整大小：** 节点高度自适应内容（逐个节点开关）
- **变量断点：** CSS 变量控制不同缩放级别下的内容渲染阈值
- **替代文本渲染：** 修复编辑模式/阅读模式切换时内容跳动问题
- **Z 轴图层顺序：** 右键菜单调整节点前后叠放
- **自定义颜色：** CSS 变量扩展调色板（`--canvas-color-X`）

### 节点模板
- 保存当前节点样式为模板，快速应用到新节点
- 在底部卡片菜单中选用，右键删除

### 边样式
- **路径样式：** 实线、点线、短虚线、长虚线
- **箭头样式：** 三角轮廓、半三角、细三角、菱形、菱形轮廓、圆形、圆形轮廓、钝角
- **寻路算法：** 默认、直线、直角、A*

### 浮动边
- 边自动调整连接侧到最合适位置
- 拖到节点内部 drop zone 可创建浮动边

### 翻转边
- 一键反转边方向

### 边高亮
- 选中节点时高亮与其相连的边

### 边选择
- 选中节点时选择其连接的所有边
- 可选按方向筛选入边/出边

### 聚焦模式
- 模糊其他节点，突出当前选中节点
- 配合边高亮，相连边不受模糊影响

### 自定义 CSS 样式
通过 CSS snippet + YAML 注释定义自定义节点/边属性：
```css
/* @advanced-canvas-node-style
key: validation-state
label: Validation State
options:
  - label: Stateless
    value: null
    icon: circle-help
*/
```
通过 `.canvas-node[data-validation-state="approved"]` 等选择器样式化。

### 演示模式
- 用箭头连接的节点构成幻灯片流
- 方向键/PageUp/PageDown 导航，ESC 退出
- 支持编号多出口定义导航顺序
- 画布自动进入只读模式

### PDF 注释
- `pinned=true` 参数锁定单页嵌入
- 命令"Insert PDF for annotation"为每页创建独立节点
- 命令"Pin PDF page"固定当前页

### 传送门
- 在画布中嵌入另一个画布视图
- 可创建边连接到嵌入的画布

### 可折叠组
- 分组节点可折叠/展开

### 封装选区
- 将选中节点移动到新画布，在当前画布创建链接

### 图片导出
- 导出为 PNG/SVG，支持透明度
- 支持 Obsidian 原生隐私模式和 Logo 选项

### Canvas 命令（20+）
- Toggle readonly、Create text/file node、Group selected
- Toggle collapse group、Select all edges、Zoom to selection/fit
- Navigate up/down/left/right
- Clone node up/down/left/right
- Expand node up/down/left/right
- Flip selection horizontally/vertically
- Swap nodes
- Copy wikilink to node
- Pull outgoing links to canvas
- Pull backlinks to canvas

### 原生文件搜索
`Ctrl+F` 在画布中搜索文本。

### Canvas Events
所有自定义事件以 `advanced-canvas:` 前缀暴露，供其他插件监听。

## 设置项

所有功能可在设置中独立开关/配置，无固定标签页分组。

## 安装

- 社区插件市场搜索 **Advanced Canvas**
- 或通过 BRAT 安装开发版
- 手动：创建 `.obsidian/plugins/advanced-canvas/`，从 Releases 下载

## 注意事项

- 是 Canvas Enhance 的**原始项目**，Canvas Enhance 在此基础上重命名、重构并增加思维导图等功能
- Stars 1.5k，是最成熟的 Canvas 增强插件
- 与 Enhanced Canvas（robertttbs）同时使用时，frontmatter 属性写入可能冲突
- Advanced JSON Canvas 格式为向后兼容的自定义扩展格式

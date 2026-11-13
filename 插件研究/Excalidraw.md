# Excalidraw 脚本功能研究

## 概述

Excalidraw 是 Obsidian 中强大的手绘风格图表插件，支持通过脚本扩展功能。本文档记录用户安装的所有 Excalidraw 脚本的功能、使用场景和注意事项。

## 脚本列表

### 1. Auto Layout（自动布局）

**功能描述：**
- 使用 ELK（Eclipse Layout Kernel）引擎对选中的顶层分组对象进行自动布局
- 支持多种布局算法：分层（Layered）、树形（Mr. Tree）、径向（Radial）、盒式（Box）、力导向（Force）等
- 需要互联网连接加载 ELK 库

**使用场景：**
- 流程图、组织结构图、思维导图的自动排列
- 复杂图表的快速整理
- 需要专业布局算法的场景

**注意事项：**
- 每次运行都会弹出算法选择窗口（脚本设计如此）
- 需要联网加载 ELK 库
- 支持自定义布局参数（通过 "Layout Options JSON" 配置）

---

### 2. Mindmap Builder（思维导图构建器）

**功能描述：**
- 将 Excalidraw 画布转换为快速头脑风暴环境
- 主要通过键盘快捷键构建复杂、结构化的思维导图
- 支持自动布局、递归分组和对比度感知着色
- 提供节点固定和重定向逻辑
- 使用 Excalidraw Sidepanel API 提供持久控制界面

**使用场景：**
- 快速构建思维导图
- 需要键盘快捷操作的场景
- 复杂思维导图的组织和管理

**注意事项：**
- 功能强大，学习曲线较陡
- 支持浮动模态窗口
- 有官方课程可供学习

---

### 3. Mindmap format（思维导图格式化）

**功能描述：**
- 格式化左到右的思维导图
- 自动识别根节点（最左侧元素）
- 按箭头创建时间排序子节点
- 提供样式调整选项

**使用场景：**
- 格式化已有的思维导图
- 调整思维导图的视觉样式
- 修复断开的连接

**注意事项：**
- 节点不能是箭头、线条、自由绘制或分组
- 连接必须是正确方向的箭头（父节点 -> 子节点）
- 箭头绑定容易断开，需要检查连接

---

### 4. Mindmap connector（思维导图连接线）

**功能描述：**
- 创建思维导图样式的连接线
- 仅支持向右和向下方向
- 根据元素创建时间确定连接顺序

**使用场景：**
- 快速创建思维导图连接线
- 简单思维导图的连接

**注意事项：**
- 需要先创建头部元素
- 方向有限制（仅向右和向下）

---

### 5. FrameListMindmapLayoutTool（Frame 导图布局工具）

**功能描述：**
- Frame 导图布局 + 手动层级编号 + 自由视窗
- 自动生成原生 Elbow 拐角连线
- 支持节点同步删除
- 双击大纲聚焦当前节点及其子树
- 手动层级编号（1, 1.1, 1.2.1）
- 支持拖拽调整面板位置和大小
- Frame Marker 开关功能

**使用场景：**
- Frame 内容的思维导图式组织
- 需要层级编号的复杂结构
- 需要悬浮大纲导航的场景

**注意事项：**
- 配置存储在 ea 脚本配置接口
- 支持边界和最小宽高限制

---

### 6. FrameFloatingOutline（悬浮 Frame 大纲）

**功能描述：**
- 悬浮 Frame 大纲显示
- 与画布实时同步（新增、删除、重命名）
- 单击条目高亮，双击标题编辑
- 支持拖拽排序和顺序保存
- 可调整面板宽高并持久保存

**使用场景：**
- Frame 内容的导航和管理
- 需要快速定位特定 Frame
- Frame 排序和重命名

**注意事项：**
- 再次运行可关闭悬浮大纲
- 顺序按钮会真正修改文件名

---

### 7. Capture Note（捕获笔记）

**功能描述：**
- 统一的"捕获笔记"工作流
- 支持选择或搜索笔记标题
- 自动解析模板和文件夹规则
- 上下文反向嵌入视觉框架或 markdown 部分
- 支持多种笔记类型配置

**使用场景：**
- 在 Excalidraw 中快速捕获和链接笔记
- 创建视觉日记和 TODO 系统
- 需要模板和文件夹自动化的场景

**注意事项：**
- 功能复杂，需要配置笔记类型
- 与 Templater、Dataview 等插件集成

---

### 8. Comic Strip Director（漫画分镜导演）

**功能描述：**
- 将 Excalidraw 画布转换为漫画工作室
- 提供 30 种布局模板（网格、漫画分层、动态角度等）
- 支持角色选择、姿势交换、FX 音效
- 页面小地图和导出功能
- 支持 `.strippack` 文件导入

**使用场景：**
- 漫画创作和分镜设计
- 角色扮演场景
- 需要快速布局漫画页面

**注意事项：**
- 需要导入角色和 FX 包
- 有专门的网站提供资源：comicstripdirector.com
- 与 Comicbook Callout Editor 配合使用

---

### 9. Comicbook Callout Editor（漫画气泡编辑器）

**功能描述：**
- 创建漫画风格的对话气泡、思考云、尖叫声等
- 侧边栏 UX，保留用户输入和滚动状态
- 实时 SVG 预览
- 上下文感知编辑
- 丰富的基础形状和高级光晕生成器
- 支持自定义预设管理

**使用场景：**
- 漫画对话气泡创建
- 思考云和尖叫声效果
- 需要自定义漫画风格的场景

**注意事项：**
- 需要 Excalidraw 2.25.0 或更高版本
- 支持多种字体和颜色同步
- 可保存和加载自定义预设

---

## 脚本分类

### 布局类脚本
1. **Auto Layout** - ELK 引擎自动布局
2. **Mindmap Builder** - 键盘快捷思维导图构建
3. **Mindmap format** - 思维导图格式化
4. **Mindmap connector** - 思维导图连接线
5. **FrameListMindmapLayoutTool** - Frame 导图布局工具
6. **FrameFloatingOutline** - 悬浮 Frame 大纲

### 内容创建类脚本
1. **Capture Note** - 笔记捕获和链接
2. **Comic Strip Director** - 漫画分镜创作
3. **Comicbook Callout Editor** - 漫画气泡编辑

## 使用建议

1. **快速思维导图**：使用 Mindmap Builder，支持键盘快捷操作
2. **格式化现有思维导图**：使用 Mindmap format
3. **Frame 内容管理**：使用 FrameListMindmapLayoutTool 或 FrameFloatingOutline
4. **专业自动布局**：使用 Auto Layout，选择合适的算法
5. **漫画创作**：结合使用 Comic Strip Director 和 Comicbook Callout Editor

## 配置位置

- 脚本文件：`Excalidraw/Scripts/Downloaded/`
- 脚本设置：在 Excalidraw 插件设置底部
- 配置存储：使用 ea 脚本配置接口

## 脚本仓库（Community scripts）与联网依赖

**入口**：插件设置中的「社区脚本 / Community scripts」（bundle 内文案 `SCRIPT_STORE_TITLE`，实现类 `ScriptInstallPrompt`，加载方法 `loadStore()`）。

**数据来源（本机 2.29.0 从 `main.js` 取证）**

| 用途 | 地址 | 可配置性 |
|------|------|----------|
| 脚本商店目录 | `https://raw.githubusercontent.com/zsviczian/obsidian-excalidraw-plugin/master/ea-scripts/script-store.json` | 硬编码常量 `CATALOG_URL`，**无设置项可改** |
| 脚本正文 / 图标 | 同目录下 `raw.githubusercontent.com` | 同上（`getScriptInstallUrl` / `getScriptIconUrl`） |
| 插件更新检查 | `https://api.github.com/repos/zsviczian/obsidian-excalidraw-plugin/releases` | 硬编码 |
| 字体包 | `github.com/zsviczian/.../raw/refs/heads/master/assets/excalidraw-fonts.zip` | 硬编码，会 302 到 raw |

**失败表现**：`loadStore()` 捕获异常后 `errorlog({where:"ScriptInstallPrompt.loadStore"})` → 弹 Notice → **直接关闭窗口**，不提供重试入口；控制台仅留 `Request failed, status 502`。

**2026-10-28 本机 502 排查结论**

- 不是 GitHub 宕机，也不是插件损坏。本机 `hosts`（`C:\Windows\System32\drivers\etc\hosts` 第 155–185 行等）把 `github.com`、`api.github.com`、`raw.githubusercontent.com`、`objects.githubusercontent.com` 等全部指向 `127.0.0.1`；80/443 由 `Steam++.Accelerator.exe`（Watt Toolkit 加速器）本地 TLS 反代接管。
- 该反代对 GitHub 的**部分**域名正常、对 raw 系不通，实测：

| 目标 | 结果 |
|------|------|
| `api.github.com/.../releases` | 200（0.8s） |
| `github.com/.../raw/refs/heads/master/...` | 302（0.9s），Location 指向 `raw.githubusercontent.com` |
| `raw.githubusercontent.com/.../script-store.json` | **60s 后 502** |
| `objects.githubusercontent.com` | 挂起超时 |

- 推论：脚本商店必然失败；同一原因下**字体下载**也会失败，而**插件更新检查**（走 api.github.com）正常。

**修复方向（按优先级）**

1. 在 Watt Toolkit / Steam++ 里关闭再重开「网络加速」（或重启应用），让它重新下发 hosts 与节点；若 raw 仍 502，说明当前节点/模式不支持该域名，需换节点或换加速方式。
2. 改用系统代理：退出 Steam++ 加速 → 注释掉 hosts 里这批 `127.0.0.1` 行 → 启动代理客户端并开启系统代理。注意 Steam++ 开启加速时会回写 hosts，两者不要同时开；本机另存有 `127.0.0.1:10808` 的代理配置但当前未启用、无监听。
3. 离线兜底：脚本本身是纯 `.md` 文件，手动放入 `Excalidraw/Scripts/Downloaded/` 即可生效；已安装的脚本全部在本机，不联网照常运行。

## 脚本文件中的 `#` 被识别为标签（2026-11-13 取证）

**现象**：`Excalidraw/Scripts/Downloaded/*.md` 里的颜色字面量（`#1e1e1e`、`#ffffff`、`#64748b`…）出现在标签面板。本机实测：`Excalidraw/` 下 28 个 `.md` 中 11 个含 `#hex` 形态，可构成合法标签的有 `#1e1e1e`、`#94a3b8`、`#C9C9C9FF` 等（`#000000`、`#666666` 这种纯数字不构成标签）。

**根因**

1. 脚本 `.md` 的正文就是裸 JS，没有代码块围栏；Obsidian 按 Markdown 正文解析 `#tag`，于是 `"#1e1e1e"` 被当作标签（代码块内不计标签，这是它和普通代码笔记的区别）。
2. **不能靠给脚本加代码块围栏规避**：Excalidraw 2.29.2 的 `main.js` 中 `compileScript(e){const t=gc(e); return t ? new AsyncFunction("ea","utils",t) : null}`，而 `gc(e)` 只剥文件顶部 YAML frontmatter（正则 `/^---\s*\r?\n[\s\S]*?\r?\n---\s*\r?\n?/`），围栏会原样进 JS 导致语法错误。
3. 不建议手改脚本里的 `#`：下载/更新会覆盖；虽然 JS 字符串里 `"\#"` 与 `"#"` 等价、CSS 回退值也能解析，但不可维护。

**解法：按路径排除（原生）**

设置 → 文件与链接 → **忽略文件**（英文界面为 Excluded files；1.15.x 中文包译作「忽略文件」，与 Sync 的「排除的文件夹」不是一回事）→ 添加 `Excalidraw/Scripts/`（只想排除下载脚本就填更窄的 `Excalidraw/Scripts/Downloaded/`）。

**入口识别（1.15.0 中文包原文）**：设置项名「忽略文件」，说明「符合以下条件的文件将被忽略。忽略是指文件将出现在快速切换、链接补全中队列的末尾，以及不在关系图谱和搜索结果中出现。」按钮为「添加排除项…」，输入提示「输入路径或正则表达式，例如 /daily-.*/」。落盘键为 `vault.userIgnoreFilters`（本机 `app.json` 已含 `Excalidraw/Scripts/Downloaded/`）。

**为什么有效（Obsidian 1.15.0 `resources/obsidian.asar` 取证）**

- 排除项在 `metadataCache.updateUserIgnoreFilters()` 里编译成 `new RegExp("^" + escape(条目), "i")` —— **前缀匹配、不区分大小写**；条目写成 `/正则/` 时按正则处理。
- 标签面板 `updateTags()` 的数据源是 `metadataCache.getTags()`；`getTags()` 通过 `iterateFileCache()` 遍历，后者对每个路径执行 `if (!Object.hasOwn(fileCache,n) || this.isUserIgnored(n)) continue;` —— 被排除路径整体不参与标签统计。
- 原生标签面板没有「按标签名排除」的设置，按路径排除是唯一原生闸门。

**副作用与注意点**

- 这些脚本同时退出搜索、关系图、未链接提及与链接建议；脚本本身不受影响——Excalidraw 用 `vault.read()` 直接读文件，不走元数据缓存。
- 排除后标签面板可能不立即刷新（配置变更只重建过滤缓存，没有主动广播 `finished`）；重启 Obsidian 或等一次索引刷新后消失。
- **Notebook Navigator 不读这条设置**（其 main.js 无 `userIgnoreFilters`）；若 NN 的「标签」面板仍显示 `#hex`，须在 NN 自己的 vault profile → **Hide folders** 加入 `Downloaded` 或 `/Excalidraw/Scripts/Downloaded`，其标签树由可见文件列表汇总，隐藏目录即消失。

## 注意事项

1. 部分脚本需要联网（如 Auto Layout）
2. 脚本之间可能有版本依赖
3. 复杂脚本需要学习时间
4. 定期检查脚本更新
5. 备份重要配置和预设

---

## 快捷键参考（Windows 版）

### 基础操作

| 快捷键 | 功能 |
|--------|------|
| `Ctrl+C` | 复制 |
| `Ctrl+V` | 粘贴 |
| `Ctrl+X` | 剪切 |
| `Ctrl+Z` | 撤销 |
| `Ctrl+Shift+Z` | 重做 |
| `Ctrl+A` | 全选 |
| `Delete` | 删除选中元素 |
| `Ctrl+D` | 复制选中元素 |
| `Alt+拖动` | 复制选中元素 |

### 工具切换（数字键）

| 快捷键 | 工具 |
|--------|------|
| `1` | 选择工具 |
| `2` | 矩形 |
| `3` | 菱形 |
| `4` | 圆形 |
| `5` | 箭头 |
| `6` | 直线 |
| `7` | 自由绘制 |
| `8` | 文字 |
| `9` | 橡皮擦 |
| `0` | 图片 |

### 缩放与视图

| 快捷键 | 功能 |
|--------|------|
| `Shift+1` | 缩放至适合所有元素 |
| `Shift+2` | 缩放至适合选中元素（视口内） |
| `Shift+3` | 缩放至适合选中元素 |
| `Ctrl+0` | 重置缩放 |
| `Ctrl+-` | 缩小 |
| `Ctrl++` | 放大 |
| `Ctrl+滚轮` | 缩放 |
| `空格+拖动` | 平移画布 |

### 排列与层级

| 快捷键 | 功能 |
|--------|------|
| `Ctrl+[` | 下移一层 |
| `Ctrl+]` | 上移一层 |
| `Ctrl+Shift+[` | 置于底层 |
| `Ctrl+Shift+]` | 置于顶层 |

### 分组与样式

| 快捷键 | 功能 |
|--------|------|
| `Ctrl+G` | 分组 |
| `Ctrl+Shift+G` | 取消分组 |
| `Ctrl+Alt+C` | 复制样式 |
| `Ctrl+Alt+V` | 粘贴样式 |
| `Shift+H` | 水平翻转 |
| `Shift+V` | 垂直翻转 |

### 文件操作

| 快捷键 | 功能 |
|--------|------|
| `Ctrl+S` | 保存 |
| `Ctrl+O` | 打开 |
| `Ctrl+Shift+E` | 导出图片 |
| `Ctrl+K` | 添加超链接 |

### 视图模式

| 快捷键 | 功能 |
|--------|------|
| `Alt+Z` | 禅模式 |
| `Alt+R` | 只读模式 |
| `Ctrl+'` | 网格模式 |
| `Alt+S` | 吸附模式 |
| `Alt+/` | 统计信息 |
| `?` | 显示/隐藏快捷键 |

### 其他

| 快捷键 | 功能 |
|--------|------|
| `Ctrl+/` 或 `Ctrl+Shift+P` | 命令面板 |
| `Ctrl+F` | 搜索 |
| `Q` | 工具锁定 |
| `Ctrl+Shift+L` | 锁定/解锁元素 |
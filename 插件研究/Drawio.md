# Drawio（obsidian-drawio）

- **插件名称**：Drawio（仓库 `doge-liang/obsidian-drawio`，社区 id `drawio-editor`）
- **作者**：doge-liang（[authorUrl](https://github.com/doge-liang)）
- **版本**：本机 0.7.1（manifest 与最新 release 一致，2026 年内 8 月发布）
- **Star**：23（较小众但功能完整）
- **要求**：minAppVersion ≥ 1.4.0；`isDesktopOnly: false`
- **核心定位**：在 Obsidian 中**嵌入、预览、编辑 draw.io 图表，且完全离线**。「图片式 + 可编辑」框图首选（见参考记忆 reference-obsidian-note-diagram）。

## 功能描述

三种使用形态 + 双格式文件，静态预览全部离线（桌面与移动端均可）：

| 表面形式 | 创建方式 | 编辑方式 |
|---|---|---|
| **代码块** ` ```drawio ` | 任意笔记加空代码块或粘贴 drawio XML | 点预览（受 Preview click action 控制，默认全屏编辑器） |
| **`.drawio` 文件** | 功能区按钮 / "Create new diagram" 命令 / 文件夹右键菜单 | 编辑器直接嵌在文件标签页内 |
| **嵌入** `![[your-diagram.drawio]]` | 笔记中直接写 | 点预览（受点击行为控制，默认快速编辑模态框） |
| **双格式文件** `.drawio.svg` / `.drawio.png` | 设置 New diagram format 后同入口 | 点嵌入、图片标签页 Edit 按钮、或右键 → Edit drawio diagram |

关键机制：
- 代码块和 `.drawio` 嵌入在编辑/阅读视图均渲染为 SVG 预览；双格式文件以原生图片显示（自身就是标准图片，随处可看、此处可编辑）
- 预览由**内置 drawio 官方 viewer** 生成，**无 iframe、无网络请求**
- 每次编辑自动保存回源（代码块 XML 或图表文件）；文件型嵌入在底层文件变化时自动重新渲染
- 图表保存为**未压缩、美化打印的 XML**，利于 git 差异与同步
- 跟随 Obsidian 亮/暗主题，支持弹窗窗口，SVG 插入前做安全过滤

## 编辑器来源（离线 / 在线）

- **离线模式**（默认）：本地服务器 + 内置 webapp，**完全无网络请求**；需在设置中一次性手动安装（下载约 **53 MB**，商店版不含 ~145 MB 离线 webapp）；可通过手动下载 `offline.zip` 替代安装
- **在线模式**：diagrams.net，仅加载编辑器资源，图表内容不上传
- **Custom URL**：自定义如 `https://embed.diagrams.net/`
- 0.5.0 起离线不再静默回退在线版

## 核心配置项（桌面端；移动端仅显示 Preview alignment 与 Follow Obsidian theme）

| 配置项 | 含义 |
|---|---|
| Editor source | Offline / Online / Custom URL，离线模式需一次性安装，无自动回退 |
| Custom drawio URL | 编辑器源为 Custom URL 时使用 |
| New diagram location | 命令/功能区按钮创建位置：库根目录（默认）/ 当前笔记文件夹 / 固定文件夹；文件夹右键菜单始终建在点击的文件夹 |
| New diagram format | `.drawio`（纯 XML，默认）/ `.drawio.svg` / `.drawio.png` |
| Open diagram files read-only | 桌面打开 `.drawio` 文件显示静态预览而非编辑器（适用 drawio-desktop 工作流，仅新标签页） |
| Preview click action | Open built-in editor（默认）/ Open in system default app / Interactive viewer / Do nothing |
| Edit button action | 仅 Preview click action 为 Interactive viewer 时出现；决定 Edit 按钮对文件型图表行为 |
| Preview alignment | 居中（默认）/ 左对齐 |
| Follow Obsidian theme | 编辑器匹配浅/深主题 |
| Show shape libraries | 切换形状面板 |
| Server idle timeout | 空闲该时长停止本地服务器（最低 5 秒），仅离线模式 |
| Migrate from the old Diagrams plugin | Scan vault… 列出含 drawio 数据的普通 `.svg`，确认后重命名 `.drawio.svg` |

## 多页支持

- 多页图表预览下方显示紧凑页码切换器（‹ N / M ›，页数 > 1 时出现）
- 语法 `![[file.drawio#Page-2]]` 按名称选初始页（无匹配回退第一页）
- 打开编辑器时始终显示所有页面标签页

## 使用示例

- 创建：功能区按钮 / 命令面板 "Create new diagram" / 文件夹右键
- 导出："Export diagram as SVG/PNG"（桌面端）在源文件旁写纯 `.svg`/`.png`（不含嵌入数据），重名编号 2、3…
- 互转命令："Extract diagram code block to file"（代码块移入新文件替换为嵌入）、"Convert diagram embed to code block"（嵌入替换为含 XML 的代码块，丢弃 `#Page-…`/`\|alias`）
- Interactive viewer：滚轮缩放、拖拽平移、Fit、全屏、Edit 按钮；代码块/嵌入预览下方手柄设高度，经 `<!-- drawio-viewer: height=N -->` 注释按插入位置记忆

## 与旧 Diagrams 插件迁移（v0.7.0+）

1. 旧插件图表存为普通 `.svg`，drawio XML 在 SVG `content` 属性中
2. 运行命令 "Migrate diagrams from the old Diagrams plugin"（或 Settings → Scan vault…），预览匹配结果（仅含 drawio XML 的 `.svg`；纯图片、`.drawio.svg`、`.drawio` 跳过）
3. 确认后重命名为 `.drawio.svg`
4. Obsidian 询问是否更新内部链接——选 **Just once / Always update** 使 `![[diagram.svg]]` → `![[diagram.drawio.svg]]`；"Do not update" 留旧路径
5. 迁移后可禁用旧插件（否则它仍接管每个 `.svg`）

## 注意事项 / 限制

- 编辑与创建**仅桌面端**；手机/平板仅预览
- `main.js` 约 **2.5 MB**（因内联 viewer）
- SVG 安全清理：剥离脚本/外部引用，保留 `foreignObject` 文本
- 常见故障：编辑器打不开（查控制台）、迁移无结果、移动端限制

## 版本简史

- 0.7.1（8-15）README 演示与文档更新
- 0.7.0（8-14）新增旧 Diagrams 迁移；`.drawio.svg/.png` 嵌入点击编辑 + 图片页签 Edit 按钮
- 0.6.1（8-14）修复预览悬停居中编辑徽标
- 0.6.0（8-12）交互式查看器（缩放/平移/全屏）、可调预览高度、双格式嵌入点击编辑、下载校验和；修 CRLF 代码块编辑
- 0.5.3（7-15）导出 SVG/PNG 命令
- 0.5.2（7-15）内置 drawio 升至 30.3.11；双格式文件；代码块↔文件互转命令
- 0.5.1（7-12）离线安装包；修缓存旧版加载、最小化中断安装、下载死连接
- 0.5.0（7-12）离线不再静默回退在线；一键安装/更新、多页预览 Pin、只读模式、点击操作设置；HTTP 缓存头优化
- 0.4.x（7 月初）早期版本

## 关联插件 / 联动

- **Excalidraw**：同为「图片式 + 可编辑」框图方案，但 Excalidraw 是手绘风格、不支持 Publish；drawio 输出 `.drawio.svg` 双格式是标准图片且可直接点编辑（参考记忆 reference-obsidian-note-diagram 的选型结论）
- **自带 Canvas 白板 / mermaid**：均为非「图片式可编辑」替代，drawio 是首选
- **旧 Diagrams 插件**：v0.7.0 起的迁移来源，可共存过渡

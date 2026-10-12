# Section Reader

> 来源：GitHub 仓库 `SeraphinaGlacia/obsidian-section-reader`、README、manifest.json、main.ts、settings-tab.ts、release notes（访问日期 2026-10-12）

## 基本信息

| 项目 | 内容 |
| --- | --- |
| 插件名 | Section Reader |
| 插件 ID | `section-reader` |
| 当前版本 | 0.3.1（2026-10-08 发布） |
| 最低 Obsidian 版本 | 1.8.7（桌面 + 移动端均支持） |
| 作者 | SeraphinaGlacia（Xinlei Zhou），MIT 许可 |
| 仓库 | https://github.com/SeraphinaGlacia/obsidian-section-reader |
| 社区目录 | https://community.obsidian.md/plugins/section-reader |
| 语言 | 内置中文（`zh`/`zh-CN`/`zh-TW` 等 → 中文，其他 → 英文），跟随 Obsidian 界面语言，切换语言后需重载插件 |

## 核心功能

**一句话：让长笔记按「卡片」逐段阅读，无需拆文件。**

Obsidian 原生 Markdown 笔记默认从上到下连续展示，长笔记容易失焦。Section Reader 在原生 Markdown 视图上加一层「段落聚焦」：

- 用**根级 `---` 水平线**把一篇笔记切成若干卡片，每次只显示一张；
- 原生双链、嵌入、脚注、任务勾选、阅读进度全部保留；
- 编辑时（开启原生切换后）可用原生 CodeMirror 编辑器就地批注、跑 Templater，然后回到阅读视图仍停在同一段；
- 文件本身不变、不拆分，只是「显示层」过滤。

### 进入 / 退出

- 点击 ribbon 图标「Toggle Section Reader」或执行命令 `toggle-card-view`（再次触发 = 显示全文）；
- 阅读视图中按 `Esc` 退出聚焦；编辑视图中 `Esc` 保持原生行为；
- **无默认快捷键**，需在「设置 → 快捷键」自行绑定。

### 翻页

- 桌面阅读视图：点一下笔记获取焦点后用 `←` / `→` 前后翻卡片；
- 桌面编辑视图：方向键归属编辑器，需自行给「上一段/下一段」绑快捷键；
- 移动端：双击屏幕左/右边缘翻页（阅读、编辑两种模式都可用）；
- 每次进入卡片、翻卡片、切换阅读/编辑模式，都从卡片顶部开始（0.3.1 行为，不恢复卡内滚动位置）。

### 跳转 / 恢复

- 大纲面板仍可用，点击目录跳到对应卡片；
- 同笔记内的标题/块级/脚注链接在当前卡片视图中跳转；跨笔记链接在普通 Markdown 视图中新开标签页打开（当前标签保持聚焦模式）；
- 从编辑视图进入聚焦 → 选中标光所在卡片；从阅读视图进入 → 恢复上次保存的卡片；
- 关闭标签页结束聚焦会话，但保存的卡片位置保留；文件重命名后进度自动跟随；文件删除后进度清理。

### 分割规则（重要）

只有同时满足两个条件的行才切卡片：
1. 原文恰好是 `---`（无空格、无其他字符）；
2. 是 Markdown **根级**水平线。

因此以下**不切分**：YAML frontmatter 里的 `---`、代码块/引用/列表/HTML 块/Setext 标题中的 `---`、`***` 或 `___`、连续/开头/结尾分隔线产生的空卡片（空卡片被忽略）。

### 设置项

只有**一个开关**：

- **Allow native reading/editing mode switching**（`allowNativeModes`）：
  - 关：Section Reader 保持只读浏览；
  - 开：聚焦状态下可用原生阅读/编辑切换，编辑走原生 CodeMirror，支持就地批注和 Templater；
  - 设置变更在**下次进入 Section Reader 时生效**（改完要退出再进）。

### 命令

| 命令 | ID |
| --- | --- |
| 切换段落聚焦 | `toggle-card-view` |
| 下一段 | `next-card` |
| 上一段 | `previous-card` |

### 当前版本不含（README 明确声明）

全屏演示、自动播放、导出、主题系统、自定义分隔符、可见翻页按钮。

## 技术要点（源码）

- `main.ts`：0.3.0 后聚焦直接挂在原生 Markdown 视图上（不再自建视图），通过 `registerMarkdownPostProcessor` 过滤阅读视图内容块、`registerEditorExtension` 隐藏编辑视图聚焦范围外内容；
- `LegacyFocusView`：0.3.0 之前保存的 `focus-cards` 标签页会在重载时自动迁移回原生 Markdown 标签页并恢复段落；
- `ProgressStore`：保存每篇笔记的当前段落，文件重命名/删除时自动迁移/清理；
- 版本 0.2.x 是旧实现（自研视图），0.3.0 起改为原生视图叠加方案，命令 ID 不变、已配置的快捷键不受影响。

## 版本线

| 版本 | 日期 | 要点 |
| --- | --- | --- |
| 0.2.0 | 2026-09-30 | 首个社区版 |
| 0.2.1–0.2.5 | 2026-09-30 ~ 10-03 | 迭代 |
| 0.3.0 | 2026-10-08 | 原生编辑模式、Templater 兼容、旧视图迁移 |
| 0.3.1 | 2026-10-08 | 卡片始终从顶部开始、移除编辑受限提示 |

## 与其他插件的关系

- **Templater**：聚焦编辑模式下可用编辑器型 Templater 命令（先选中文本再跑），已做 2.25.1 兼容验证；
- **Hover Editor**：桌面端 hover 预览走 Obsidian 原生 Page Preview 事件；启用 Hover Editor 时卡片模式也可用其交互式预览弹层；
- 无对其他插件的硬依赖，不修改 Markdown 内容本身。

## 注意事项

1. 要求 Obsidian ≥ 1.8.7；
2. 改「Allow native reading/editing mode switching」后要退出再进入 Section Reader 才生效；
3. 编辑视图中方向键给编辑器用，翻页要另绑快捷键；
4. 阅读视图的选中文本不会自动转成编辑器选中文本（0.3.0 release note 明确说明）；
5. 无默认快捷键；
6. 仓库很小（0 Star、0 Fork），单人项目，发布节奏快（0.3.0 与 0.3.1 同日发布）。

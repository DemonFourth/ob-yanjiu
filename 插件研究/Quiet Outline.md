# Quiet Outline

| 项 | 值 |
|---|---|
| 插件 id | `obsidian-quiet-outline` |
| 版本（本机） | 0.5.21 |
| 作者 | the_tree |
| minAppVersion | 1.7.2 |
| 平台 | 桌面 + 移动 |
| 社区 id | 与 id 同名 |

## 它解决什么问题

Obsidian 核心「大纲」只能显示当前笔记的标题树，且长文档里会自动展开、视觉噪、没有搜索。Quiet Outline 把大纲变成「安静且可检索」的侧栏：不自动展开、标题可搜索、可按 Markdown 渲染、可拖拽改文档结构，并记住每篇笔记的滚动/光标/展开状态。

## 功能清单（按本机 0.5.21 设置项取证）

**显示**
- 大纲面板（右侧边栏视图 `quiet-outline`），只渲染标题
- 「关闭自动展开」：切换笔记时不自动展开全部标题
- 打开新笔记时的默认展开层级（`expand_level`）、层级切换器（`level_switch`）
- 标题按 Markdown 渲染（`markdown`）、标题前缀（`markdown_heading_prefix`）、超长省略（`ellipsis` + `heading_truncate_length`，默认 20）
- 彩虹大纲线（`rainbow_line` + 5 色）、按级别自定义字体颜色（`patch_color` / `h1~h6_color`）、字体/行高/行距自定义

**检索**
- 顶部搜索框（`search_support`）、正则搜索（`regex_search`）
- 搜索时隐藏未命中标题（`hide_unsearched`）、切换笔记保留搜索输入（`keep_search_input`）
- 搜索命中项的展开策略（`auto_expand_ext`：`only-expand` / 递归展开等）

**编辑文档**
- **拖拽标题调整文档结构**（`drag_modify`，默认关；⚠ 会改写文档内容）
- 展开/折叠同级、递归展开/折叠、仅展开当前标题、切换层级等一组大纲命令
- 复制：标题、标题+子标题、标题链接、标题和内容
- 导出格式模板（`export_format`，默认 `{title}`）

**定位与跟随**
- 点击标题跳转（源码模式定位光标、阅读模式滚动）
- 按住功能键（默认 Ctrl）在光标处显示跳转气泡（`show_popover_key`）
- 按光标定位（`locate_by_cursor`）、滚动/光标变化时自动滚动到对应标题（`auto_scroll_into_view`）、滚动时自动跟踪并展开

**状态记忆（⚠ 本条的副作用见「注意事项」）**
- `persist_md_states` 总开关，细分为：
  - `persist_md_scroll` 保存/恢复每篇笔记的**滚动位置**
  - `persist_md_cursor` 保存/恢复每篇笔记的**光标位置**
  - `persist_md_expanded_keys` 保存标题展开/折叠状态
  - `md_states_save_delay` 保存延迟
- 数据落在插件目录的 `markdown-states.json`（按文件路径建键，本机 871 条）

**其它**
- Canvas 大纲（`vimlize_canvas`、`canvas_sort_by`、`shown_node_types`：file/group/text/link）
- 嵌入的 Markdown 文件/文本块大纲（`embed-markdown-file` / `embed-markdown-text`）
- Bases 视图大纲（`bases_display_property`）
- CLI：`obsidian outline`（可按 tree/md/json 输出）

## 注意事项

1. **会抢新建笔记的标题焦点（已取证）**：插件改写 `WorkspaceLeaf.prototype.setViewState`，打开 markdown 文件时把 `markdown-states.json` 里该路径的 `scroll`/`cursor` 合并进 eState；Obsidian 编辑模式只要 eState 带 `cursor` 就强制 `focus()` 编辑器，覆盖掉核心新建笔记时给内联标题的焦点。表现：新建的笔记若文件名命中历史条目（如 `未命名.md`），光标落在正文第一行；新文件名（`未命名 1.md`）正常。修法：关「保存光标位置」，或清掉死条目。详见 `问题讨论/新建笔记光标落在正文.md`。
2. 拖拽改文档结构默认关闭，开启后误拖会直接改文件内容。
3. `markdown-states.json` 按**路径**建键：删掉笔记后再用同名新建，会命中旧状态（滚动/光标跳位、抢焦点）。
4. 移动端可用，但拖拽、功能键气泡这类桌面交互在移动端不可用。

## 与其它插件的覆盖关系（本机实测）

| 能力 | Quiet Outline | 核心「大纲」 | floating toc 2.7.1 |
|---|---|---|---|
| 当前笔记标题树 | ✅ | ✅ | ✅ |
| 点击跳转 | ✅ | ✅ | ✅ |
| 拖拽重排标题 | ✅（默认关） | ✅ | ✅（`enableDragReorder`） |
| 层级折叠/展开 | ✅ 多命令 | ✅ 全部折叠切换 | ✅ 默认折叠层级 |
| 跟随光标 / 高亮当前标题 | ✅ | ✅（`labelFollowCursor` / `highlightLine`） | 部分（随笔记滚动定位） |
| 搜索（含正则、隐藏未命中） | ✅ | ❌ | ❌ |
| 标题按 Markdown 渲染 / 截断 / 彩虹线 | ✅ | ❌ | ❌ |
| 每篇笔记 滚动/光标/展开 记忆 | ✅ | ❌ | ❌ |
| Canvas 大纲、嵌入 md 大纲、Bases 大纲 | ✅ | ❌ | ❌ |
| 复制/导出标题族 | ✅ | ❌ | ❌ |

结论：**本机没有可完全替代它的插件**。核心大纲 + floating toc 能覆盖「看标题、跳转、折叠、拖拽重排」这部分日常；搜索/正则、Markdown 渲染、状态记忆、Canvas 大纲是它独有的。

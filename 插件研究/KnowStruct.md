# KnowStruct（生成卡片按钮与使用指南）

- **插件名称**：KnowStruct（内部类名 `SimpleColorCardPlugin`，id `knowstruct`）
- **GitHub**：https://github.com/Jackyun6/knowstruct（本机安装版本 2.9.1，与仓库 `main` 分支一致）
- **版本**：2.9.1；**minAppVersion（minObsidian）**：1.7.2；`isDesktopOnly: false`
- **许可证**：PolyForm Noncommercial 1.0.0（2.9.1 由 MIT 更换，禁止商业使用）
- **本地安装路径**（只读参考）：`D:\OneDrive\Obsidian\法\.obsidian\plugins\knowstruct\`（main.js 为 esbuild 单文件打包产物，data.json 当前未配置任何 MinerU/OCR 字段，`projects`/`pdfHighlights` 为空）

## 一、核心功能（基于 README 与源码实证）

以「知识项目」为顶层的知识管理插件，每个项目对应 vault 中的真实文件夹（默认 `KnowStruct/<项目名>`），内含「文档 / 卡片 / 白板」三个可切换标签：

1. **卡片**：极简彩色卡片（标题 + 分割线 + Markdown 正文），支持 8 个预设色 + 十六进制自定义；独立 `.sccard` 文件用 Obsidian 原生编辑器/Live Preview 打开，保留 KnowStruct 卡片外壳（`src/main.ts` 的 codeblock processor + `src/live-editor.ts`）。
2. **Canvas**：使用原生 JSON Canvas 文本节点承载卡片，可连线、折叠/展开；支持多级子白板（白板层级面板、`src/canvas-hierarchy.ts`）、导图布局（`src/canvas-link.ts`：右/左/上/下、放射、组织、时间轴、鱼骨、框架容器）。
3. **选区/截图生成卡片**：在 Markdown、阅读视图或 PDF 中选中文本后，选区旁浮出「生成卡片」按钮，点击把内容写入最近使用的 Canvas（无标题卡片，标题可后补）；PDF 还支持框选截图（`pdf-capture.ts`），截图与 `page+rect` 深链写入卡片。
4. **文档荧光笔**：Markdown 原生 `==高亮==`（命令/右键菜单）；PDF 文字拖选、扫描件矩形框选，5 色 + 透明度，标记持久化不改写 PDF 二进制（`document-highlight.ts`，数据存 `data.json` 的 `pdfHighlights`）。
5. **知识项目**：项目根目录可配，三个标签窗口支持任意层级文件夹、批量选择/移动/删除、封面网格/列表；项目文档选中文字生成的卡片自动存入该项目「卡片」目录。
6. **OCR（MinerU）**：PDF/图片 → Markdown，三种入口（MinerU 精准解析 / Agent 轻量 / 本地 mineru-api），输出默认 `KnowStruct/OCR/<项目>/<名称>.md` 并写入 frontmatter。

## 二、正确使用流程（README 实证）

1. 点击左侧 ribbon 图标（`brain-circuit`，「打开 KnowStruct」）或命令「打开卡片管理」→ 默认在右侧栏打开项目首页。
2. 首页「新建」创建知识项目 → 自动建立 `KnowStruct/<项目>/（文档|卡片|白板）` 目录结构。
3. 在「卡片」标签新建 `.sccard`，或用命令「插入卡片」在笔记内插入卡片代码块；新建时可勾「同时导入白板」。
4. 想要「卡片进白板」：新建时选白板，或选中已有卡片用「导入白板…」选择器；Canvas 内拖卡片到另一张卡片上 → 自动建立父子箭头。
5. 资料捕获：在 PDF 中拖选文字 / 框选截图 → 浮出按钮生成卡片（正文即所选内容，标题留空，可后续补标题）；项目文档内的捕获自动落入该项目「卡片」目录。
6. 荧光：`==文字==`（Markdown）或 PDF 工具栏 KnowStruct 按钮（文字拖选 / 框选，Shift 强制框选）。
7. OCR：命令面板「使用 MinerU OCR 转换 PDF 或图片」，或 PDF/图片文件右键「KnowStruct：使用 MinerU OCR」（需在设置里配好接口，未配置时按钮不可用）。
8. 全部命令清单见命令面板前缀 `KnowStruct`（源码 `main.ts:466-628` 注册了 13 个命令 + 2 个 ribbon + 编辑器/PDF/文件右键菜单项）。

## 三、Settings 设置项完整列表（源码 `src/settings.ts:33-49` 默认值 + `src/main.ts:6825-7077` 设置页实证）

| 设置项 | 字段（data.json 键） | 默认值 | 作用 |
|---|---|---|---|
| 默认颜色 / 自定义默认颜色 | `defaultColor` | `sky` | 新卡片默认颜色；可 8 预设色或十六进制自定义（单卡 color 字段优先） |
| 圆角 | `radius` | `round` | 卡片外轮廓柔和度（compact/soft/round） |
| 柔和阴影 | `shadow` | `true` | 卡片悬浮阴影 |
| 卡片内显示调色按钮 | `showColorControl` | `true` | 关闭后仍可用命令改色 |
| 标题栏默认标题级别 | `headingLevel` | `1` | 新建独立卡片默认标题级别（1–6） |
| 卡片彩色外框宽度 | `borderWidth` | `3` | 1–8 px 滑块 |
| KnowStruct 默认打开位置 | `homeOpenLocation` | `sidebar` | 右侧栏 / 主窗口标签页（首页右上角按钮可随时切换） |
| 新项目根目录 | `projectRootFolder` | `KnowStruct` | 新建项目的根文件夹（已有项目不受影响） |
| 默认荧光笔颜色 | `highlightColor` | `yellow` | 5 色之一，PDF 工具栏按钮右键可临时切换 |
| PDF 标记透明度 | `highlightOpacity` | `0.42` | 0.15–0.8 滑块 |
| 接口预设 | `mineruEndpoint` | `""`（空） | 三个预设按钮：精准解析 / Agent 轻量 / 本地接口；未配置时 OCR 入口保留但不可用 |
| 访问令牌 | `mineruToken` | `""` | MinerU 官方接口 Token（本地接口留空） |
| 上传文件字段 | `mineruFileField` | `file` | 自定义 multipart 接口的字段名 |
| 附加参数 | `mineruExtraBody` | `{}` | 发给 MinerU 的 JSON 参数 |
| OCR 输出文件夹 | `ocrOutputFolder` | `KnowStruct/OCR` | OCR 结果存放目录（按项目名分目录） |
| 恢复默认外观 | （按钮） | — | 重置为 `DEFAULT_SETTINGS` |

**结论：没有任何设置项能关闭/隐藏「生成卡片」按钮** —— 上面 15 项全部与卡片外观、打开位置、项目目录、OCR 相关，设置页（`CardSettingTab`）里不存在任何与选区按钮相关的开关。

## 四、「生成卡片」按钮取证（问题 1 的结论）

### 触发逻辑（`src/main.ts`，v2.9.1）

1. **监听注册**：`main.ts:2782` `this.registerDomEvent(doc, "mouseup", ...)` → `handleSelectionMouseUp`；`main.ts:424` 插件加载时注册主 document，`main.ts:2843/2852` 对每个 PDF 视图的 iframe document 也各注册一次。
2. **判断条件**（`main.ts:3576-3596`）：鼠标在 `.markdown-preview-view` / `.markdown-source-view` / PDF 容器内弹起，且 DOM `selection` 非空、非折叠 → 无条件调用 `showSelectionCaptureButton`（3590 行）。**唯一的分支**是 3586-3589：若 PDF 荧光笔已激活且选在 PDF 内则走荧光逻辑、不弹按钮；排除条件 3582：`.simple-card__title-editor / .simple-card__line-editor` 内不弹。
3. **按钮本体**（`main.ts:3672-3691`）：创建 `<button class="knowstruct-selection-capture">`，文字硬编码 `"生成卡片"`（3677 行），加到 `document.body`，位置 = 鼠标坐标偏移 10px（CSS `styles.css:567-581`，`z-index:10000`）；点击 → `createCanvasCardFromCapture` 写入最近使用的 Canvas；点按钮以外任何处（`handleGlobalMouseDown`，3693-3699）即消失。
4. **等价入口（不受按钮开关影响）**：命令「将所选文本生成 Canvas 卡片」（`main.ts:548-563`）和编辑器右键菜单「KnowStruct：所选文本生成 Canvas 卡片」（`main.ts:418-422`）做同一操作。

### 能否关闭？

- **不能通过设置关闭**：全源码检索（`showSelectionCaptureButton` 仅 1 处调用，`main.ts:3590`），该调用不在任何设置项条件分支内；`settings.ts` 的 `CardPluginSettings` 接口（13 个字段）与 `data.json` 均无相关键。
- **原因**：该按钮是 2.6.0 引入的功能（CHANGELOG：「新增『将所选文本生成 Canvas 卡片』命令、编辑器右键菜单和**选区浮动按钮**」，2.6.0 条目即此版本；当前 2.9.1 未再增加开关），属于硬编码行为。
- 本机安装的 `main.js` 已验证含同逻辑（bundle 中 `handleSelectionMouseUp` → `showSelectionCaptureButton` 路径一致，按钮文字为 Unicode 转义 `\u751F\u6210\u5361\u7247`）。

### 替代办法（均为 workaround，非官方功能）

1. **CSS 隐藏（推荐）**：vault 的 `.obsidian/snippets` 新建 CSS snippet（或直接追加到用户 CSS），启用 snippet：

   ```css
   .knowstruct-selection-capture { display: none !important; }
   ```

   按钮元素仍在 DOM 中但不显示；等价入口（命令面板「将所选文本生成 Canvas 卡片」、编辑器右键菜单）仍可正常生成卡片。注意：这无法在**选中瞬间**生成卡片（点选自动消失），需改用命令/右键菜单。
2. **改本地 main.js（不推荐）**：在本机 `main.js` 的 `handleSelectionMouseUp` 中删除 `showSelectionCaptureButton(...)` 调用（或在其入口加 `if(false)`）。缺点：每次插件升级都会被覆盖，且破坏 PolyForm 许可下「修改需保留 LICENSE/NOTICE」的完整性要求（分发时才严格适用，本地自用一般无碍，但升级即失效）。
3. **向作者提 issue 加开关**（如 `showSelectionCaptureButton` 设置项）：作者在 CHANGELOG 中迭代活跃（2.7.5 → 2.9.1 高频更新），可提 feature request。

## 五、其它事实性备注

- **社区市场状态**：README 称「After marketplace approval, install from Settings → Community plugins. Until then, download from GitHub release」。未在本机 Obsidian 官方 community-plugins 数据源（无法访问 GitHub raw）中确认其是否已通过审批上架，**无法确认**；README 措辞暗示仍在等待审批期间走 GitHub release 手动安装（即本机这种装法）。
- `isDesktopOnly: false`：移动端亦可安装，但 PDF 框选、Canvas 卡片拖拽等功能主要面向桌面端交互设计。
- 与本机其它插件的潜在联动：`.sccard` 即普通 Markdown 文件（隐藏 frontmatter），可被 Dataview/Bases 索引；Canvas 卡片使用原生 `.canvas` 节点（`simpleColorCardFrameworkFor` 等自定义数据字段），与 Advanced Canvas / Canvas Enhance 系插件的节点数据共存，但专属数据互不识别。

## 来源

- 仓库 `Jackyun6/knowstruct`（2.9.1）：`README.md`、`manifest.json`、`versions.json`、`CHANGELOG.md`（2.6.0/2.7.x/2.9.x 条目）、`src/main.ts`（466-631 命令、2779-2787 监听、3576-3699 选区按钮、6825-7077 设置页）、`src/settings.ts:13-49`、`styles.css:567-581`
- 本机安装目录：`D:\OneDrive\Obsidian\法\.obsidian\plugins\knowstruct\`（manifest.json、data.json、main.js 验证）

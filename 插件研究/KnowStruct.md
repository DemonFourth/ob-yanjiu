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
5. **知识项目**：项目根目录可配，三个标签窗口支持任意层级文件夹、批量选择/移动/删除、封面网格/列表；项目文档选中文字生成的卡片自动存入该项目「卡片」目录（`src/main.ts` 首页/项目窗口 + `src/projects.ts`）。
6. **OCR（MinerU）**：PDF/图片 → Markdown，三种入口（MinerU 精准解析 / Agent 轻量 / 本地 mineru-api），输出默认 `KnowStruct/OCR/<项目>/<名称>.md` 并写入 frontmatter。

## 二、三个标签的分工（关键：文档 ≠ 卡片 ≠ 白板）

`KnowStruct/<项目>/` 自动建同级三目录（`src/projects.ts` 把 `.sccard` 归 `cards`、其余归 `docs`；白板式 `.canvas`）：

| 标签 | 放什么 | 角色 |
|---|---|---|
| **文档**（`docs/`） | 原始 Markdown / PDF / 图片等"读过的资料"，含 OCR 转出的 `.md`、导入文件 | **输入 / 资料库**（被"读/抠"的对象，本身不进白板连线） |
| **卡片**（`cards/`） | `.sccard`（frontmatter `knowstruct-card: true`，`src/editor-guard.ts:19`；正文为原生 Markdown，支持公式/列表/链接/图片/代码） | **提炼出的知识点**，可导入白板 |
| **白板**（`boards/`） | 原生 `.canvas`（卡片 + 连线 + 导图布局 + 多级子白板） | **组织 / 关系图** |

**联动**（README 113 行实证）：从项目"文档"选中文本或框选项目 PDF 生成 Canvas 卡片时，对应 `.sccard` **自动存回该项目"卡片"目录**；PDF 框选截图存到项目根 `Captures`。所以"文档"的意义 = **捕获源/资料层**：资料进文档 → 选区/框选提炼成卡片 → 卡片进白板组织。

## 三、推荐主流程顺序（举例：考研数学）

1. **新建项目**「考研数学」→ 自动建 `KnowStruct/考研数学/（文档|卡片|白板）` 三目录（`main.ts:5700-5705`）。
2. **白板先建**：在「白板」标签新建**主白板**（`main.ts:6319`），之后按需挂子白板。
3. **资料进文档**：把讲义 `.pdf`、错题 `.png` 放进「文档」（或走 OCR 转 `.md` 进文档）。
4. **生成卡片**（任选入口，**不需要手动把卡片拖进白板**）：
   - 在 PDF/文档里**选中文本 → 点选区旁「生成卡片」按钮 / 右键 / 命令「将所选文本生成 Canvas 卡片」** → 直接写进最近白板，无标题 `.sccard` 自动存入「卡片」目录；
   - 或在「卡片」标签「新建卡片」并**勾"同时导入白板"**（`main.ts:2594-2601`）。
5. **组织**：白板上把一张卡拖到另一张上出"成为子卡片"自动连线；或父卡标题栏**导图按钮**排成组织/时间轴/鱼骨/**框架**（可折叠、隐子级箭头）；子白板挂主白板，左上「白板层级」面板任意层级互跳。

> 修正：第 29 行原写"13 个命令"——实为 **17 个面板命令**（`main.ts:468-628`：打开/侧栏/主窗口卡片管理、MinerU OCR、插入卡片、改色 ×2、向 Canvas 添加卡片、将所选文本生成 Canvas 卡片、荧光笔标记所选文字、切换 PDF 荧光笔、框选 PDF 截图生成卡片、向 Canvas 导入独立卡片、折叠/展开全部卡片、新建独立卡片文件）。

## 四、Settings 设置项完整列表（源码 `src/settings.ts:33-49` 默认值 + `src/main.ts:6825-7077` 设置页实证）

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

## 五、与 Zettelkasten（卡片盒笔记法）的关系

**结构上部分等价，但缺卡片盒的灵魂。**

- **像的地方**：`.sccard` 本质是"一条独立、可自由编号、互相链接的原子笔记"，用原生 Markdown + 隐藏 frontmatter 保存；Canvas 把卡片连成网状关系图——这正是卡片盒"原子笔记 + 永久编号 + 链接"的外在形态，且它比朴素卡片盒多了"白板/导图（组织/时间轴/鱼骨/框架）"这一可视化维度。
- **不像的地方**：经典卡片盒（卢曼）的核心是**编号序列（19980102…）+ 严格"一张卡只说一件事"的写作纪律 + 双链/回链（backlink）**。KnowStruct 的卡片**没有内置卡片盒编号体系**（编号只能手写在标题里），卡片间连接靠**拖进 Canvas 建箭头**（单向的白板边），**不是** Obsidian 的双链/反向链接——也就是说卡片之间的"引用回链"在这套白板里并没有像原生 `[[wikilink]]` 那样自动生成。所以它更适合当"知识组织/白板工具"，而非完整复刻卢曼卡片盒；若要卡片盒的双链回链纪律，仍需靠原生 Markdown 双链，而不是 KnowStruct。

## 六、与"原生 Canvas + 双链文档"的能力对比（该不该用）

原生 Canvas 把双链文档节点拖上白板也能连线，**但 KnowStruct 的立身之本不在"连线"，而在以下原生 Canvas 做不到的点**（源码实证）：

| 能力 | 原生 Canvas + 双链文档 | KnowStruct |
|---|---|---|
| 摆几个文档、手动连几条线 | ✅ 够 | 可做但非必需 |
| 白板节点内**直接渲染卡片正文**（Live Preview），并和独立 `.sccard` **双向同步** | ❌ 双链节点是纯链接，点开才看全文 | ✅ `addCardToCanvas`（`main.ts:2704`）把标题+正文写进节点并叠加自定义 data（`canvas-link.ts:47-56`） |
| 卡片节点**折叠/展开**（折叠固定紧凑高度、展开按真实正文/图片/PDF 截图自动增高） | ❌ | ✅ `main.ts:1322-1376` |
| 一键**导图布局**（组织/时间轴/鱼骨/放射/框架） | ❌ 只能手拖节点 | ✅ 父卡标题栏导图按钮 |
| **多级子白板** + 可折叠框架容器 + 层级互跳/记忆视口 | ❌ 仅能放 Canvas-in-Canvas 节点 | ✅ `simpleColorCardChildCanvasPath`、`canvas-hierarchy.ts` |
| **资料捕获流水线**：选区→卡片、PDF 框选截图（`page+rect` 深链可跳回/重截）、荧光笔（持久化不改 PDF）、MinerU OCR | ❌ 全无 | ✅ |
| **知识项目容器**（文档/卡片/白板三分工 + 批量管理） | ❌ 单文件 | ✅ |

**结论 / 适用判断**：若只把白板当"关系图摆文档"，原生 Canvas 就够，KnowStruct 多余；它的价值在"原子卡片 + 可视化导图 + 资料捕获"三件套——把散资料变可组织、可回溯、可自动布局的知识结构。

## 七、其它事实性备注

- **社区市场状态**：README 称「After marketplace approval, install from Settings → Community plugins. Until then, download from GitHub release」。未在本机 Obsidian 官方 community-plugins 数据源（无法访问 GitHub raw）中确认其是否已通过审批上架，**无法确认**；README 措辞暗示仍在等待审批期间走 GitHub release 手动安装（即本机这种装法）。
- `isDesktopOnly: false`：移动端亦可安装，但 PDF 框选、Canvas 卡片拖拽等功能主要面向桌面端交互设计。
- 与本机其它插件的潜在联动：`.sccard` 即普通 Markdown 文件（隐藏 frontmatter），可被 Dataview/Bases 索引；Canvas 卡片使用原生 `.canvas` 节点（`simpleColorCardFrameworkFor` 等自定义数据字段），与 Advanced Canvas / Canvas Enhance 系插件的节点数据共存，但专属数据互不识别。

## 来源

- 仓库 `Jackyun6/knowstruct`（2.9.1）：`README.md`、`manifest.json`、`versions.json`、`CHANGELOG.md`（2.6.0/2.7.x/2.9.x 条目）、`src/main.ts`（468-628 命令、160-170/265-267 节点 data 与 linkedCards、698-760 卡片渲染、2704-2760 卡片进 Canvas、3576-3699 选区按钮、6825-7077 设置页）、`src/canvas-link.ts:34-56`（节点接口 + 导图/框架字段）、`src/canvas-hierarchy.ts`（多级子白板）、`src/settings.ts:33-49`、`src/editor-guard.ts:19`（`knowstruct-card: true` frontmatter）、`styles.css:567-581`、`assets/knowstruct-home.png`（作者示意图）
- 本机安装目录：`D:\OneDrive\Obsidian\法\.obsidian\plugins\knowstruct\`（manifest.json、data.json、main.js 验证）

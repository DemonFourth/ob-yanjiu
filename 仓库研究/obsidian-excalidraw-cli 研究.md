---
名称: obsidian-excalidraw-cli 研究
仓库: https://github.com/zsviczian/obsidian-excalidraw-cli
版本: 配套 Excalidraw 插件 ≥ 2.29.1（本机 test 库实测 2.29.1，ready）
用途: 通过 Obsidian 原生 CLI 控制运行中的 Excalidraw 插件，创建/编辑/导出可编辑矢量绘图
日期: 2026-11-04
---

# obsidian-excalidraw-cli 研究

## 一、它是什么

**不是** SVG 导入器、渲染器或场景序列化器。它是一个 **agent kit**：通过 Obsidian CLI 驱动**已安装的 Excalidraw 插件**，逐个创建元素来绘图。数据流：

```
Agent → 本地终端 → Obsidian CLI → Excalidraw 插件 → 可编辑的 vault 绘图
```

绘图构建、版本检查、持久化、导出**全由插件负责**；仓库只提供"发现+控制"。

**关键结论（已修正）**：CLI 命令集本身没有 `import-svg`，**但官方 skill 有 SVG 导入路由**——`docs/svg-import.md` 规定走 **trusted script 调 `ea.importSVG(svgString)`**，把 SVG 交给**插件内置的 svgToExcalidraw 转换器**（PR #3018，2.29.1 起）。我最初只抓 README 正文、没展开到 `docs/svg-import.md`，误判成"只能手写解析器"——这是真遗漏。两条路对比见第七节。
- **官方路由**：trusted script 调 `importSVG` → 插件转换器 → 可编辑矢量（保真更高）。
- **手写解析器**：自己解析 SVG 翻译成 `create` 骨架（对齐/曲线/复合填充都要自己扛）。

## 二、前提与环境

- 必须在**运行 Obsidian 的那台机器**的终端调用；开启 `Settings → General → Command line interface`，并启用 Excalidraw 插件。
- 插件 **≥ 2.29.1**；用 `:status` 的 `data.version` 校验（`doctor` 的 ready 标志**不**校验版本）。
- Node 20+ 仅用于仓库 helper，无 npm 依赖。
- 本机实测：`vault=test`，`obsidian-excalidraw-plugin:status` → `ready:true, nativeCLI:true, version:2.29.1`。

## 三、命令集（实测）

| 命令 | 作用 | 写入 |
|---|---|---|
| `help` / `status` | 发现/就绪 | 否 |
| `schema action=<cmd>` | 某命令字段与副作用 | 否 |
| `api surface=ea|lib` | EA 方法签名 / 库参考 | 否 |
| `list` / `read` | 列出/读取绘图 | 否 |
| `open` | 显式打开视图（可能跑绘图脚本） | 否 |
| `create` | 用骨架建**新**图，从不覆盖 | 是 |
| `apply` | 对 live revision 做一次有界编辑 | 是 |
| `export` | 导出 .png/.svg 到指定 vault 路径 | 是 |
| `script` / `icons` / `skill` / `result` | 跑可信脚本 / Lucide 图标 / 离线指令 / 找回回执 | 视情况 |

`input="<vault相对json文件>"` 走大请求（**必须带 `apiVersion:1`**）；`json='<小json>'` 走内联。每次写都要唯一 `requestId`（同效请求 15 分钟内重放取回执）。

## 四、Windows 本机踩坑（重要）

1. **输出捕获必须用 console launcher `Obsidian.com`**（README 也点名 Windows 用它）。`obsidian.exe` 在 Git Bash 里跑 `create`/`schema` 会 exit 127、无输出，读命令（help/status/list/api）却正常。
   ```bash
   CLI="/c/Users/28050050/AppData/Local/Programs/Obsidian/Obsidian.com"
   "$CLI" vault="test" obsidian-excalidraw-plugin:create input="Excalidraw/x.json"
   ```
2. `schema action=create` 在本机 shell 里返回空（exit 0），`api` 反而有完整 EA 签名 → 元素骨架字段靠**实测**而非 schema。
3. `rm` 删掉绘图 md 后，插件内存可能仍缓存 → `create` 报 `ALREADY_EXISTS`。换新 `requestId` 重试（文件确实已不在盘上时）。
4. `read` 的 `limit` 上限 200（400 报 "outside permitted range"）；默认每页 50，读全量要翻页或调高到 200。
5. `create` **从不覆盖**已有路径。反复迭代时即使 `rm` 掉了 md，插件内存可能仍缓存旧引用 → 仍报 `ALREADY_EXISTS`（盘上确已无此文件）。解法：直接换全新文件名（如 `-v2` 后缀）绕开缓存，别反复重启 Obsidian。

## 五、元素骨架：create 接受 / 拒绝的字段（实测）

**接受**（rectangle / text / arrow / line）：
- 通用：`id`（本地标签，返回 `idMap` 映射到真实 ID）、`x`、`y`、`width`、`height`、`type`
- 颜色/描边：`strokeColor`、`backgroundColor`、`strokeWidth`、`strokeStyle`（`dashed` 等）、`fillStyle`（`solid`）
- 箭头/线：`points`（相对 x/y 的 [[dx,dy],...]）、`startArrowhead`/`endArrowhead`（取值 `arrow`，无箭头用 **`null`**，不是 `"none"`）
- 文本：`text`、`fontSize`、`fontFamily`；rectangle 的 `label: { text }` 会自动创建一个绑定文本

**拒绝**（会报 `Unsupported field; use a trusted EA script for advanced relationships or metadata`）：
- `label.strokeColor` 等嵌套标签样式 → 走 `apply`
- 文本 `fontWeight` → create 不接受，删掉
- 文本 `textAlign` → create **会收下但渲染时不套用**（见第六节，别依赖）

`create` 从不覆盖已有路径；`apply` 才能改。高级样式/关系/元数据一律 `apply` 或 `:script`。

## 六、SVG→Excalidraw 文本对齐陷阱（本次核心）

**现象**：居中长中文标题（如"Windows 应用（用户态 · Ring 3）"）整块**向左偏移约半个宽度**（送入中心 550 → 实际中心 433）；**左侧说明列**（应右对齐、落在方块外的灰色小字）反而**向右伸进层级方块被遮挡**。

**根因**（两次实测，一次误判一次坐实）：
- Excalidraw 文本锚点语义：`textAlign=left` 时 x=**左边缘**，`center` 时 x=**中心**，`right` 时 x=**右边缘**。create **会**套用 textAlign 并按实测字宽重排文本框（用三条 `left/center/right` 探针 + 回读坐标坐实，见下）。
- SVG 的 `text-anchor=middle`（x=中心）与 Excalidraw `textAlign=center` 语义一致；`end` ↔ `right`、`start` ↔ `left`。**把 anchor 原样映射到 textAlign、x 原样送入**即可，任何"预转左边缘"都是画蛇添足（我第一版就因此双重偏移）。
- **左侧说明列的真坑**：这些文字的 `text-anchor="end"` 写在**父 `<g>` 上**（`<g ... text-anchor="end">`），子 `<text>` 自身不带该属性。转换器只读 text 自身属性 → 整组回退成左对齐，从 x=138 向右伸进方块被遮。**必须让 walk 向下继承** `fill` / `text-anchor` / `font-size` / `font-weight`。

**textAlign 三探针实测**（create 后回读）：

| 送入 | 回读 | 语义 |
|---|---|---|
| left, x=100 | x=100 | x=左边缘 |
| center, x=300 | x=274.8, w=50.3 | 中心=300 |
| right, x=500 | x=441.1, w=58.9 | 右边缘=500 |

**正解**：
1. 所有文本 `textAlign` = `{middle→center, end→right, start→left}`，**x 原样送入**，让 Excalidraw 自己排。
2. walk 向下传递继承属性（尤其父 `<g>` 的 `text-anchor`），否则成组文字对齐会丢。

**字宽校准**（`read` 回读实测 width 反推，fontFamily=2 / Helvetica，仅用于 width/height 占位与 bbox 算术）：
- CJK 每字 ≈ **1.0×fs**（fs=26 的 16 字 = 416px，完全吻合）
- 拉丁 ≈ 0.52×fs；空格 ≈ 0.25×fs
- lh ≈ 1.45×fs；baseline→top 需 `y −= fs`

**复核方法**：不要只信"导出成功"。用 `read detail=elements limit=200` 回读**实际落盘坐标**：居中文本算 `x+width/2` 对比方块中心；右对齐文本算 `x+width` 是否落到目标边界（如 138）、且文字区间落在预期区域（方块外而非压在方块里）。vision 可作辅助但会幻觉（把"外存"读成"显存"）、限流 429，**不可当精确判据**。

## 七、实测结果

- 解析 `system-layers.svg`：58 rect / 160 text / 33 线条（含两个嵌套 `<svg>` 各带 viewBox 缩放、若干 `<path>` 折线 M/L/V/H、marker 箭头、写在父 `<g>` 上的继承 `text-anchor`）。
- 转换器 `svg2excalidraw.py`（纯标准库，含仿射 tfstack 处理嵌套 svg 的 viewBox 平移缩放 + 继承属性向下传递）产出 **259 元素**（42 arrow / 160 text / 57 rect）。
- `create` 一次落盘 259 元素 → `export` 1690×1547 PNG。
- 回读复核：8 层标题与内核 5 子块（进程/内存/IO/网络/安全）居中 OK；**左侧 8 条说明列 `textAlign=right`、右边缘精确锚在 138、文字落在 x=25~72 方块外**，不再被遮挡。

## 七之二、官方 SVG 路由实测（trusted script + importSVG）

**契约链**（均实测）：`ea.importSVG(svgString):boolean` 只把可编辑元素**暂存到 EA 工作台**（不插入/不保存，false=解析失败），随后必须 `await ea.addElementsToView(repositionToCursor?, save?, newElementsOnTop?)` 才落进目标视图。

**执行方式**：把整个请求写成 vault 内 JSON 用 `script input=<file>` 传入（SVG 作 `utils.input.svg` 数据，**绝不内插代码**；命令行内联会超 WinError 206 长度上限）：
```json
{"apiVersion":1,"command":"script","requestId":"...","script":"Scripts/import-svg.md",
 "trusted":true,"path":"Excalidraw/<目标>.excalidraw.md","view":"<open 返回的 viewId>",
 "args":{"svg":"<整段SVG>"}}
```
trusted script **是纯 JS 体**，不能包在 markdown ```js 代码块里（否则一律 `SCRIPT_FAILED`，连 `return 1;` 那样的最小脚本都能过、一包代码块就挂）。

**本机踩坑**：
1. `view` 是会话态，重载后失效 → 报 `NOT_FOUND view no longer available`，须重新 `open` 取当前 viewId。
2. 一个绘图被 open 多次会残留多个 view → `export` 报 `AMBIGUOUS_TARGET`，用 `source=disk` 绕开（磁盘态不依赖视图）。
3. trusted script 非事务：报错/超时不回滚已产生的副作用，须自行 read-back 取证。

**官方 vs 手写 量化对比**（同一 `system-layers.svg`，PIL 归一化到 1690×1547 算 MSE）：

| 版本 | 元素构成 | 与原图相似度 | 备注 |
|---|---|---|---|
| 官方 importSVG | 302（rect 2 / **text 160 / line 140**） | **98.48%** | 彩块被转换器转成带填充色的 `line`(路径)元素，非原生 rect |
| 手写解析器 | 259（rect 57 / text 160 / arrow 42） | 97.71% | 彩块是原生 rect，更"语义化" |

- 两版 text 都是 160 个、且官方版 `textAlign` 分布（center 77 / right 10 / left 12）与手写版（center 84 / right 10 / left 30）接近——**SVG 的 text-anchor 语义都被正确继承**。
- 官方版赢在：曲线/复合填充/仿射变换等由插件转换器处理，保真略高；但彩块成了 `line` 路径、不是原生可拖拽矩形，且官方文档明说仍是"近似"（字体/复杂布局有差）。
- 结论：要**最高保真**用官方 importSVG 路由；要**语义化原生图元**（矩形/箭头可直接拖拽编辑）用手写解析器。

## 七之三、箭头（arrowhead）专章：为何"箭头异常放大"与自绘实心三角（v8 定稿）

现象：底层「硬件 5 部件」区域 17 条带 marker 的连线，`create` 画出的箭头头**又宽又空、异常放大**，且彩色 marker（橙/紫/棕/青）一度整组缺失或跑位。

根因链（逐条实测）：
1. **原生箭头头 = 空心宽菱形**：Excalidraw `startArrowhead/endArrowhead` 只支持 `"arrow"` / `"bar"` / `null` 三值（schema 如此，无 `"triangle"` / `"dot"` / `"sharp"`）。原生 `"arrow"` 渲染成**空心宽菱形**，与 SVG `<marker>` 的**固定尺寸实心三角**形状、尺寸都不同。
2. **箭头头大小正比 strokeWidth**：SVG `<marker>` 头是固定尺寸、不随线粗变；而 Excalidraw 原生头会随 `strokeWidth` 放大。底部继承父 `<g>` 粗线宽（2.1/2.4/2.6）→ 带箭头线的头被异常放大。单纯把带箭头线锁 `strokeWidth=1.0`（v4/v6 试过）**只能缩小、不能改变形状**，仍是空心菱形，治标不治本。
3. **彩色 marker 缺失**：marker 颜色（`mO/mD/mP/mI/mX`）常写在父 `<g stroke=...>` 上，`walk` 不向下继承 stroke 就整组回退默认深色；`<defs>/<marker>` 里的 `M0,0 L9,4.5 L0,9` 是**箭头形状定义**、非真实连线，`walk` 若不跳过会把它们当线画在 (0,0) 附近 → 出现"又大又突兀的假箭头"。

**v8 定稿解法 = 自己画实心三角，弃用原生箭头头**：
- 连线本体 `startArrowhead/endArrowhead = null`，只画线。
- 另发一个独立图元模拟 marker：闭合 3 点多边形 `[b1, b2, tip, b1]`（首尾重复点**必须闭合才填充**，开放折线 `fillStyle` 不生效）+ `strokeWidth=0` + `backgroundColor=color` + `fillStyle="solid"`。
- 三角尺寸按 SVG marker 语义固定 `L=W=9×scale`（scale 为 tfstack 累乘），不随线宽放大——这才对齐 `<marker>` 的"固定头"。
- `marker_tris(P1,P2,head_s,head_e,...)` 按线段单位向量 `u` 与法向 `p` 求底边两点 `base±p·W/2`，`tip=端点`；`endArrowhead` 朝 `+u`、`startArrowhead` 朝 `-u`。

**可复用经验**：SVG `<marker>` → Excalidraw 一律**自绘实心闭合三角**，别指望原生 arrowhead；同时 `walk` 必须 ①跳过 `defs/marker` ②向下继承 `stroke/stroke-width/stroke-dasharray/fill/text-anchor/font-size/font-weight`（后五项写在父 `<g>` 上极常见）。

v8 成品：274 元素（160 text / 57 rect / 30 arrow / **27 triangle marker**），相似度 97.71%，箭头形状/尺寸/颜色与源 SVG 对齐（用户确认"效果可以了"）。

## 八、成果文件

- 官方路由脚本：`test/Scripts/import-svg.md`（纯 JS 体，读 `utils.input.svg` → importSVG → addElementsToView）
- 官方版成品：`test/Excalidraw/system-layers-official.excalidraw.md` + 同名 `.png`（302 元素，相似度 98.48%）
- **手写定稿版**：`test/Excalidraw/system-layers-v8.excalidraw.md` + 同名 `.png`（274 元素，相似度 97.71%，箭头已对齐）
- 转换器：[excalidraw/svg2excalidraw.py](./excalidraw/svg2excalidraw.py)（含 `marker_tris` 自绘三角、`defs/marker` 跳过、继承属性下传）
  - 注：反复重建遇"create 不覆盖 + 插件内存缓存"报 `ALREADY_EXISTS` 时换新路径名，勿反复删建；`view` 会话态失效报 `NOT_FOUND` / 多开报 `AMBIGUOUS_TARGET`（用 `source=disk` 绕）。

## 九、相关

- ExcaliBrain（同作者前代）→ [插件研究/ExcaliBrain.md](../插件研究/ExcaliBrain.md)
- Excalidraw 插件 → [插件研究/Excalidraw.md](../插件研究/Excalidraw.md)
- 本仓库为 agent kit，与上游 `github.com/excalidraw/cli`（Excalidraw+ 客户端/本地渲染器）**无关**。

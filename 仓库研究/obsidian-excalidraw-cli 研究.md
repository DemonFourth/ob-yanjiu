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

**关键结论**：CLI **没有 SVG 导入命令**。EA 运行时有 `importSVG()`，但那是脚本通道（`:script` + trusted），CLI 里用不了。要"在 Excalidraw 里画出某个 SVG"，两条路：
- **原生重建**（本次采用）：解析 SVG 的 rect/text/line，翻译成 Excalidraw 元素骨架，经 `create` 建图 → 得到**可编辑矢量**。
- 图片嵌入：把 SVG/PNG 作为 image 元素插入 → 保真但不可编辑。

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

## 八、成果文件

- 转换器：[excalidraw/svg2excalidraw.py](./excalidraw/svg2excalidraw.py)
- test 库成品：`Excalidraw/system-layers-v2.excalidraw.md`（可编辑矢量）+ `Excalidraw/system-layers.png`（预览）
  - 注：中途多次重建因"create 不覆盖 + 插件内存缓存"不得不换 `-v2` 后缀路径，见下节坑 3。

## 九、相关

- ExcaliBrain（同作者前代）→ [插件研究/ExcaliBrain.md](../插件研究/ExcaliBrain.md)
- Excalidraw 插件 → [插件研究/Excalidraw.md](../插件研究/Excalidraw.md)
- 本仓库为 agent kit，与上游 `github.com/excalidraw/cli`（Excalidraw+ 客户端/本地渲染器）**无关**。

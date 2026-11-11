# Custom Attachment Location

- **插件名称**: Custom Attachment Location
- **仓库地址**: https://github.com/mnaoumov/obsidian-custom-attachment-location
- **当前版本**: v17.0.0（本机实测，`manifest.json` + `data.json` 的 `version: 17.0.0`；minApp 1.14.5）
- **功能描述**: 使用变量（`{{noteFileName}}`、`{{date:format}}` 等）自定义附件存放位置和文件名，类似 Typora 的行为。
- **依赖插件**: [Advanced Rename and Delete Handler](./Advanced%20Rename%20and%20Delete%20Handler.md)（v12.0.0+ 必须安装，负责笔记重命名/删除联动）

## ⚠️ 本机实际配置（v17.0.0，2026-11-05 实测）

| 设置项 | 本机值 | 说明 |
|--------|--------|------|
| `attachmentFolderPath` | `5-Assets/00Attachment` | 自定义路径模板 |
| `shouldFollowObsidianAttachmentLocation` | **`true`** | 跟随 Obsidian「文件与链接」里的附件位置设置，覆盖 `attachmentFolderPath`。**路径模板生效的前提是此项关闭**；本机为 true，故路径由 Obsidian 的 `attachmentFolderPath`（同为 `5-Assets/00Attachment`）决定 |
| `generatedAttachmentFileName` | `image-{{noteFileName}}-{{date:{momentJsFormat:'YYYY-MM-DD_HHmmssSSS'}}}` | 粘贴/拖入时的文件名模板（**v17 用 `{{}}` 双花括号，非旧版 `${}`**） |
| `attachmentRenameMode` | `Only pasted images` | 仅重命名「识别为刚粘贴的图片」，**这是漏改名问题的根源，见踩坑一** |
| `collectedAttachmentFileName` | **空** | 收集附件时的文件名模板，**空值回退 `{{originalAttachmentFileName}}` = 保留原名，收集不会改名** |
| `renamedAttachmentFileName` | 空 | 笔记改名后附件重命名模板 |
| `shouldRenameCollectedAttachments` | `true` | 收集时允许重命名（但需 `collectedAttachmentFileName` 非空才真改） |
| `shouldKeepNamesOfPastedNonScreenshotFiles` | `false` | 非截图类粘贴文件是否保留原名 |
| `screenshotFilePaths` | 6 条正则 | 识别截图路径：PixPin / Snipaste / Screenshot / ScreenClip / Temp / tmp 等 |

> ⚠️ **v12.0.0+ 重命名/删除功能已拆分至 Advanced Rename and Delete Handler**，CAL 本体不再包含。本机 ARDH `data.json`：`shouldHandleRenames: true`、`shouldRenameAttachmentFiles: true`、`shouldRenameAttachmentFolder: true` 均已开启。

## ⚠️ 重大变更（v12.0.0+）

从 v12.0.0 开始，**重命名和删除功能被拆分到独立的 Advanced Rename and Delete Handler 插件**。原因：多个插件各自带重命名处理器会互相冲突导致链接损坏，因此统一收归单一插件管理。

- 安装 CAL 时会自动提示安装 ARDH
- ARDH 会通过设置迁移对话框（"Settings proposed by Custom Attachment Location"）接管你原有的重命名/删除设置
- **点击 OK** 保持现有行为；**点击 Cancel** 需手动在 ARDH 设置中开启

## ⚠️ 踩坑一：粘贴的图片没按模板重命名（2026-11-05）

**现象**：新建文档 → 粘贴多张图片 → 后续把文档改名，图片仍是 Obsidian 原生命名 `Pasted image 20261105....png`，没变成 `image-<笔记名>-<时间戳>.png`。

**取证链**（源码 `main.js`）：粘贴保存时，`attachmentRenameMode: "Only pasted images"` 下是否改名由 `isPastedImage()` 决定：

```js
function isPastedImage(t){                      // rR
  return isImageExt(t.extension)
    ? t.filePath
      ? !(t.gesture === "Drop")                                    // 排除拖拽
        && (!t.shouldKeepNamesOfPastedNonScreenshotFiles           // 本机 false，恒过
            || isScreenshotFilePath(t.filePath, screenshotFilePaths) // 或匹配截图正则
            || isFreshFile(t.fileStats, t.now))                     // 或 mtime 在 60 秒内
      : true
    : false
}
// isFreshFile: fileStats.mtime 距 now < 60000ms (mX = 6e4) 才算"新鲜"
```

只有 `isPastedImage` 为 true 才会调 `getGeneratedAttachmentFileBaseName` 生成模板名。

**根因**：`Only pasted images` 模式要求「此刻判定这张图是刚粘贴/刚截图的」，命中靠三条件之一——**截图路径正则 / 文件 mtime 在 60 秒内 / 非拖拽**。当操作节奏是「截图 → 隔一会儿才粘贴」或「粘贴后隔段时间才整理」，mtime 超出 60 秒新鲜窗口、路径又不匹配截图正则，三者皆不命中 → `isPastedImage = false` → 保留原名。

**佐证**：CAL 的 `original-attachment-names.json`（原名↔新名映射）里这批图的映射是 `原名 → 原名`（登记了但没改名），而成功案例是 `原名 → image-XXX笔记-时间戳.png`。

**结论**：不是 ARDH 的问题（ARDH 管的是「笔记改名后联动」，与「粘贴时首次命名」是两件事）。是 `Only pasted images` 模式依赖「刚粘贴」的时效判定，操作节奏一慢就漏。

**修法**：Attachment rename mode 改为 **`All`**（所有附件一律按模板改名，不再依赖时效判定）。若坚持 `Only pasted images`，则需保证「截图后尽快粘贴」或路径命中截图正则。

## ⚠️ 踩坑二：如何重命名已贴好/已落盘的图片（收集附件）

对**已经贴好、已经落盘**（过了粘贴新鲜窗口）的图片，靠「粘贴判定」无效，要走 **收集附件（Collect attachments）**。

**关键坑**：直接跑收集命令**不会改名**。因为 `collectedAttachmentFileName` 当前为空，源码回退逻辑：

```js
case "collectAttachments":
  template = settings.collectedAttachmentFileName || Mz;
var Mz = "{{originalAttachmentFileName}}"   // 空值回退 = 保留原文件名
```

**正确操作步骤**：

1. **先填收集重命名模板**：设置 → `Collected attachment file name`，填成（与粘贴模板同风格）：
   ```
   image-{{noteFileName}}-{{date:{momentJsFormat:'YYYY-MM-DD_HHmmssSSS'}}}
   ```
2. **对当前笔记跑收集命令**：命令面板 → `Collect attachments in current note`（收集当前笔记中的附件），把该笔记引用的图片就地按模板重命名并更新 `![[...]]` 链接。
3. **位置不动**：`Collected attachment folder path` 保持空，即只重命名不移动文件夹。

**收集命令清单**（`main.js` 注册）：

| 命令 ID | 作用 |
|---------|------|
| `collect-attachments-in-file` | 收集当前笔记的附件（推荐先验证） |
| `collect-attachments-in-current-folder` | 收集当前文件夹 |
| `collect-attachments-entire-vault` | 收集整个 vault（首次勿用，先单笔记验证） |

**注意**：收集改名会连带更新笔记里的 `![[链接]]`（ARDH 已开 `shouldHandleRenames`/`shouldUpdateFileNameAliases`），改完扫一眼文档确认链接未断。

## ⚠️ 踩坑三：笔记改名后图片名被改回 Obsidian 默认名（2026-11-11）

**现象**：图片本来叫 `image-<笔记名>-<时间戳>.png`，把笔记改名后，图片名变回 `Pasted image 2026....png`（即 Obsidian 默认命名）。链接没断，但名字「退化」。

**取证链**（本机 v17.0.0 + ARDH）：

1. ARDH `shouldRenameAttachmentFiles: true` → 笔记改名时逐个附件调用 CAL 的跨插件 API `getAvailablePathForAttachments({ context: "RenameNote", notePathOrFile: 新路径, oldAttachmentPathOrFile: 旧附件, attachmentFileStats: 旧附件.stat, ... })`（ARDH bundle 内 `Ic()`）。
2. CAL 的 `getGeneratedAttachmentFileBaseName(e)` 按 `actionContext` 选模板：

```js
switch (e.actionContext) {
  case "CollectAttachments": n = collectedAttachmentFileName || "{{originalAttachmentFileName}}"; break;
  case "RenameNote":         n = renamedAttachmentFileName   || "{{originalAttachmentFileName}}"; break;
  default:                   n = generatedAttachmentFileName;
}
```

3. 本机 `renamedAttachmentFileName: ""` → 回退 `{{originalAttachmentFileName}}`。
4. 关键：`originalAttachmentFileName` **不是「当前名」**，而是 `original-attachment-names.json` 里登记的**原始名**（`Pasted image ...` 或外部截图名）。源码 `resolveOriginalAttachmentFileName()`：`originalAttachmentFileNameParams = getOriginalAttachmentFileNameParams(旧附件文件, ...)`，即从旧文件反查登记表。
5. 结果：`image-笔记名-时间戳.png` → 改回 `Pasted image 20261102092653.png`；ARDH 同步更新 `![[...]]` 引用，所以不会断链，只是名字被重置。

**已排除的假设**：ARDH 的 `apiVersionRange: "^1.3.0"` 校验的是跨插件 API 版本（CAL 注册时 `apiVersion: "1.3.0"`），不是插件版本，v17.0.0 校验通过，不会 fallback 到 Obsidian 默认命名。

**修法**：填 `renamedAttachmentFileName`，三种可选模板：

| 模板 | 效果 | 适用 |
|------|------|------|
| `{{attachmentFileName}}` | 改名时保持当前文件名不动 | 最稳；不追求「名字带笔记名」 |
| `image-{{noteFileName}}-{{attachmentFileModificationDate:{momentJsFormat:'YYYY-MM-DD_HHmmssSSS',valueWhenUnknown:'now'}}}` | 跟随新笔记名，时间戳沿用原图真实 mtime | 想保留「文件名带笔记名」的现有习惯（推荐） |
| `image-{{noteFileName}}-{{date:{momentJsFormat:'YYYY-MM-DD_HHmmssSSS'}}}` | 跟随新笔记名，但时间戳被刷新为「改名时刻」 | **不推荐**：同一笔记所有图会被刷成同一时刻，丢失原始时间与排序 |

> 改名上下文能取到旧附件 stat（ARDH 传 `attachmentFileStats: u?.stat`），故 `attachmentFileCreationDate` / `attachmentFileModificationDate` 可用；取不到时默认返回空字符串，必须加 `valueWhenUnknown:'now'` 兜底。

**v17 完整 token 表**（`main.js` 逐个 `super("...")` 实测）：
`attachmentFileName`、`attachmentFileExtension`、`attachmentFileHash`、`attachmentFileSize`、`attachmentFileCreationDate`、`attachmentFileModificationDate`、`originalAttachmentFileName`、`originalAttachmentFileExtension`、`originalAttachmentFileCreationDate`、`originalAttachmentFileModificationDate`、`noteFileName`、`noteFilePath`、`noteFolderName`、`noteFolderPath`、`noteFileCreationDate`、`noteFileModificationDate`、`date`、`random`、`uuid`、`sequenceNumber`、`prompt`、`frontmatter`、`heading`、`copy`、`generatedAttachmentFileName`、`generatedAttachmentFilePath`。

## 核心功能

1. **自定义附件路径** — 通过 `{{noteFileName}}` 等 Token 指定附件文件夹路径（需 `shouldFollowObsidianAttachmentLocation` 关闭才生效）
2. **自定义附件文件名** — 粘贴/拖入文件时按 Token 模板重命名，受 `attachmentRenameMode` 控制
3. **收集附件** — 将笔记中的附件移动/重命名到对应配置（受 `collectedAttachmentFileName` 控制，空则只移动不改名）
4. **重命名联动** — 笔记重命名时，ARDH 调 CAL 生成新附件路径；**附件新名由 `renamedAttachmentFileName` 决定，留空则回退到原始名**（见踩坑三）

## v17 设置界面导航（2026-11-11 实测 bundle）

插件**无简体中文语言包**（bundle 里 `"zh"` 只出现在俄文/波斯文/格鲁吉亚文的音译对照表，无 UI 文案），界面为英文。v17 设置页是**二级页面**结构，`collectedAttachmentFileName` / `renamedAttachmentFileName` 不在主页面，这是「找不到设置项」的原因。

主设置页面上的分组入口：

| 主页分组（英文） | 内容 |
|---|---|
| Core | `Should follow Obsidian attachment location`、`Location for new attachments`（跟随开启时隐藏）、**`Generated attachment file name`**、`Sidecar extensions`、`Attachment rename mode` 等 |
| Move/renames | 移动/改名相关 |
| **Templates by operation** | 7 个操作子页（见下表） |
| Special characters | 文件名非法字符替换 |
| Collected attachments | 网络图片下载、超时等（**不含** collected 文件名模板） |
| Images | JPEG 转换、尺寸等 |
| Advanced | 高级项 |

`Templates by operation` 子页与设置字段的对应（源码 `$u` 映射表）：

| 子页（英文） | 文件名模板字段 | 文件夹路径字段 |
|---|---|---|
| `Pasted screenshot` | `pastedImageAttachmentFileName` | `pastedImageAttachmentFolderPath` |
| `Pasted file` | `pastedFileAttachmentFileName` | `pastedFileAttachmentFolderPath` |
| `Dropped file` | `droppedFileAttachmentFileName` | `droppedFileAttachmentFolderPath` |
| `Other new attachment` | `otherNewAttachmentFileName` | `otherNewAttachmentFolderPath` |
| **`Collect attachments`** | **`collectedAttachmentFileName`** | `collectedAttachmentFolderPath` |
| **`Note renamed or moved`** | **`renamedAttachmentFileName`** | 无 |
| `Rename attachments command` | `manuallyRenamedAttachmentFileName` | 无 |

> 操作子页的文件名模板**留空则回退**：新建附件类（Pasted screenshot / Pasted file / Dropped file / Other）回退全局 `generatedAttachmentFileName`；`Collect attachments` 回退 `{{originalAttachmentFileName}}`（保留原名）；`Note renamed or moved` 同样回退 `{{originalAttachmentFileName}}`（见踩坑三）。

## 关键设置项

### CAL 保留的设置项（v17）

| 设置项 | 本机值 | 说明 |
|--------|--------|------|
| Attachment rename mode | `Only pasted images` | `All` / `None` / `Only pasted images`，控制粘贴时是否改名 |
| Generated attachment file name | 见头部表 | 粘贴/拖入文件名模板（v17 用 `{{}}` 语法） |
| Collected attachment file name | 空 | 收集附件文件名模板，**空 = 保留原名**（见踩坑二） |
| Renamed attachment file name | 空 | 笔记改名后附件重命名模板 |
| Should follow Obsidian attachment location | `true` | 跟随 Obsidian 附件位置设置，覆盖路径模板 |
| Should rename collected attachments | `true` | 收集时允许重命名 |
| Screenshot file paths | 6 条正则 | 识别截图路径（影响 isPastedImage 判定） |
| Should keep names of pasted non-screenshot files | `false` | 非截图粘贴文件是否保留原名 |
| Markdown URL format | 空 | 链接格式，默认 Wiki 链接 |

### 迁移到 ARDH 的设置项（本机实测值）

| 设置项 | 本机值 | 说明 |
|--------|--------|------|
| Should handle renames | `true` | 重命名笔记时更新链接和移动附件 |
| Should rename attachment files | `true` | 重命名笔记时同步重命名附件文件 |
| Should rename attachment folder | `true` | 重命名笔记时同步重命名附件文件夹 |
| Should update file name aliases | `true` | 更新文件名别名 |
| Should handle deletions | `false` | 删除笔记时清理附件（本机关闭） |
| Empty folder behavior | `DeleteWithEmptyParents` | 删除后空文件夹处理 |

## ARDH 新增能力

| 功能 | 说明 |
|------|------|
| **共享附件保护** | 两个笔记共享的附件不会因删除其中一个笔记而被误删 |
| **自动转移附件** | 笔记被删后，共享附件自动转移到仍在引用它的笔记文件夹 |
| **路径范围限制** | include/exclude 路径列表，限定插件作用区域 |
| **笔记优先级** | `notePriorities` 决定共享附件归属哪个笔记 |
| **冲突附件保护** | `shouldDeleteConflictingAttachments` |
| **文件名别名更新** | `shouldUpdateFileNameAliases` |
| **单一所有权** | 避免多个处理器同时运行导致链接损坏 |

## 可用 Token（v17，`{{}}` 语法）

文件名/路径模板可用（摘自 `main.js`）：`{{noteFileName}}`（笔记名）、`{{noteFilePath}}`/`{{notePath}}`（笔记路径）、`{{originalAttachmentFileName}}`（附件原名，收集回退值）、`{{attachmentFileName}}`/`{{attachmentFilePath}}`、`{{extension}}`、`{{date:{momentJsFormat:'...'}}}`（Moment.js 格式）等。

> v17 模板用 **`{{token}}`** 双花括号；旧版（v11 及更早）的 `${token}` 写法已过时。

## 使用示例

- `generatedAttachmentFileName` 设为 `image-{{noteFileName}}-{{date:{momentJsFormat:'YYYY-MM-DD_HHmmssSSS'}}}`，则笔记 `MyNote.md` 粘贴图片会命名为 `image-MyNote-2026-11-05_162522123.png`
- 收集附件时想按笔记名重命名，`collectedAttachmentFileName` 必须填含 `{{noteFileName}}` 的模板，留空则保留原名

## 注意事项

1. **必须安装 ARDH**：从 v12.0.0 起，CAL 不加载任何重命名/删除逻辑，必须安装 ARDH 才能使用笔记重命名/删除联动功能。
2. **`Only pasted images` 模式有时效判定**：依赖「刚粘贴」（60 秒新鲜度）或「截图路径」，操作节奏慢会漏改名（见踩坑一），需改名用 `All` 模式或事后走收集。
3. **收集附件前必填模板**：`collectedAttachmentFileName` 为空时收集只是移动不改名（回退 `{{originalAttachmentFileName}}`，见踩坑二）。
4. **路径模板生效前提**：`shouldFollowObsidianAttachmentLocation` 关闭才用 `attachmentFolderPath`；本机开启，路径由 Obsidian 设置决定。
5. **物理文件重命名与引用更新分离**：ARDH 的 `shouldRenameAttachmentFiles`（物理改名）和 `shouldHandleRenames`（引用更新）是两个独立开关，本机均已开。
5.1 **笔记改名会重算附件名**：`renamedAttachmentFileName` 留空时回退到 `{{originalAttachmentFileName}}`（登记表里的原始名），会把 `image-笔记名-…` 改回 `Pasted image …`（见踩坑三）。要「改名时不动附件名」填 `{{attachmentFileName}}`。
6. 其他插件可能拦截附件插入，导致该插件设置失效（需排查冲突插件）。建议安装 [Backlink Cache](https://obsidian.md/plugins?id=backlink-cache) 提升反链查找可靠性。
7. 设置迁移弹窗出现时，**直接点 OK** 保持现有行为，不会丢失设置。

## 源码结构

- `src/plugin.ts` — 插件入口，注册 `RenameDeleteHandlerComponent` 等核心组件
- `src/custom-attachment-location-component.ts` — 处理文件打开/粘贴事件
- `src/plugin-settings.ts` — 设置项定义
- 重命名逻辑已迁移至 ARDH，CAL 通过 `obsidian-dev-utils` 跨插件注册表与 ARDH 通信

## 关联插件

| 插件 | 仓库 | 关系 |
|------|------|------|
| Advanced Rename and Delete Handler | https://github.com/mnaoumov/obsidian-advanced-rename-and-delete-handler | 必须安装，接管重命名/删除功能 |
| Backlink Cache | https://obsidian.md/plugins?id=backlink-cache | 推荐安装，提升反链查找可靠性 |

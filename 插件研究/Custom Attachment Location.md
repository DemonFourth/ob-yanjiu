# Custom Attachment Location

- **插件名称**: Custom Attachment Location
- **仓库地址**: https://github.com/mnaoumov/obsidian-custom-attachment-location
- **当前版本**: v11.6.5（2026-09-08）
- **功能描述**: 使用变量（`${noteFileName}`、`${date}` 等）自定义附件存放位置和文件名，类似 Typora 的行为。
- **依赖插件**: [Advanced Rename and Delete Handler](https://obsidian.md/plugins?id=advanced-rename-and-delete-handler)（v12.0.0+ 必须安装，否则重命名/删除功能不生效）

## ⚠️ 重大变更（v12.0.0+）

从 v12.0.0 开始，**重命名和删除功能被拆分到独立的 Advanced Rename and Delete Handler 插件**。原因：多个插件各自带重命名处理器会互相冲突导致链接损坏，因此统一收归单一插件管理。

- 安装 CAL 时会自动提示安装 ARDH
- ARDH 会通过设置迁移对话框（"Settings proposed by Custom Attachment Location"）接管你原有的重命名/删除设置
- **点击 OK** 保持现有行为；**点击 Cancel** 需手动在 ARDH 设置中开启

## 核心功能

1. **自定义附件路径** — 通过 `${noteFileName}` 等 Token 指定附件文件夹路径
2. **自定义附件文件名** — 粘贴/拖入文件时按 Token 模板重命名
3. **收集附件** — 将笔记中的附件移动到对应配置的文件夹
4. **删除未使用附件** — 移动不再被引用的附件到回收站，带确认对话框
5. **重命名联动** — 笔记重命名时，自动更新附件文件夹/文件名及 Markdown 引用（由 ARDH 承担）

## 关键设置项

### CAL 保留的设置项

| 设置项 | 默认值 | 说明 |
|--------|--------|------|
| Location for new attachments | `./assets/${noteFileName}` | 新附件存放路径，支持 Token 变量 |
| Generated attachment file name | `file-${date:{momentJsFormat:'YYYYMMDDHHmmssSSS'}}` | 新附件文件名模板 |
| Markdown URL format | 空 | 链接格式，默认 Wiki 链接 |
| Rename attachments on collecting | `false` | 收集附件时是否按模板重命名 |
| Rename only images | `false` | 仅重命名图片文件 |
| Rename pasted files with known names | `false` | 重命名已知名称的粘贴文件 |
| Rename attachments on drag&drop | `false` | 拖拽时重命名附件 |
| Should skip collecting attachments referenced by raw path | `false` | 原始路径安全扫描 |
| Treat as attachment extensions | `.excalidraw.md` | 额外视为附件的扩展名 |

### 迁移到 ARDH 的设置项

| 设置项 | 说明 |
|--------|------|
| Should handle renames | 重命名笔记时更新链接 |
| Should rename attachment folder | 重命名笔记时同步重命名附件文件夹 |
| Should rename attachment files | 重命名笔记时同步重命名附件文件 |
| Should delete orphan attachments | 删除笔记时清理附件 |
| Empty folder behavior | 删除后空文件夹处理方式 |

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

## 使用示例

- `Location for new attachments` 设为 `./assets/${noteFileName}`，则笔记 `MyNote.md` 的附件会放入 `assets/MyNote/` 目录
- `Generated attachment file name` 设为 `${noteFileName}-img-${date:{momentJsFormat:'YYYYMMDD'}}`，则粘贴图片会命名为 `MyNote-img-20260722.png`

## 注意事项

1. **必须安装 ARDH**：从 v12.0.0 起，CAL 不加载任何重命名/删除逻辑，必须安装 ARDH 才能使用相关功能。
2. **物理文件重命名与引用更新分离**：`shouldRenameAttachmentFiles`（物理文件重命名）和 `shouldHandleRenames`（引用链接更新）是两个独立开关。
3. 其他插件可能拦截附件插入，导致该插件设置失效（需排查冲突插件）。
4. 建议安装 [Backlink Cache](https://obsidian.md/plugins?id=backlink-cache) 插件以提升反链查找可靠性。
5. `Markdown URL format` 设置为空即可，除非有特殊需求强制使用 Markdown 链接而非 Wiki 链接。
6. 设置迁移弹窗出现时，**直接点 OK** 保持现有行为，不会丢失设置。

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

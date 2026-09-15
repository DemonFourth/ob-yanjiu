# Advanced Rename and Delete Handler

- **插件名称**: Advanced Rename and Delete Handler
- **仓库地址**: https://github.com/mnaoumov/obsidian-advanced-rename-and-delete-handler
- **当前版本**: v1.1.0（2026-08-30）
- **作者**: Michael Naumov（mnaoumov）
- **功能描述**: 统一接管整个 vault 的重命名和删除操作：链接跟随笔记移动、附件随笔记迁移、删除后清理残留。

## 核心问题

Obsidian 原生只在重命名时更新指向该笔记的链接，但不会移动附件文件。删除笔记后，其附件成为孤立文件。多个插件各自实现重命名处理器会互相冲突导致链接损坏。

**ARDH 作为单一所有者**，统一管理所有重命名/删除行为。

## 核心功能

### 1. 重命名处理

| 功能 | 说明 |
|------|------|
| **链接跟随重命名** | 所有指向被重命名笔记的链接自动更新，包括显示文本（手动修改过的链接文字不会被覆盖） |
| **附件随笔记移动** | 笔记的附件文件夹及其内容在笔记重命名/移动时自动迁移 |
| **文件名别名更新** | 可选：更新文件名别名（`shouldUpdateFileNameAliases`） |

### 2. 删除处理

| 功能 | 说明 |
|------|------|
| **删除笔记时清理附件** | 可选：删除笔记时同时删除其专属附件 |
| **空文件夹处理** | 删除后可选：保留/删除/仅删除笔记留下的空文件夹 |
| **共享附件保护** | 两个笔记共享的附件不会因删除其中一个笔记而被误删 |
| **自动转移共享附件** | 笔记被删后，其共享附件可自动转移到仍在引用它的笔记文件夹 |
| **冲突附件保护** | 可选：不删除可能与其他笔记冲突的附件 |

### 3. 作用范围控制

| 功能 | 说明 |
|------|------|
| **路径包含/排除** | 用 include/exclude 路径列表限定插件作用区域 |
| **笔记类型自定义** | 指定 `.excalidraw.md` 等扩展名算作附件而非笔记 |
| **笔记优先级** | 共享附件归属哪个笔记，由优先级决定 |

## 关键设置项

| 设置项 | 默认值 | 说明 |
|--------|--------|------|
| Should handle renames | `false` | 重命名笔记时更新链接和移动附件 |
| Should handle deletions | `false` | 删除笔记时清理相关文件 |
| Should rename attachment folder | `false` | 重命名笔记时同步重命名附件文件夹 |
| Should rename attachment files | `false` | 重命名笔记时同步重命名附件文件 |
| Should delete orphan attachments | `false` | 删除笔记时删除其专属附件 |
| Should rescue shared attachments | `false` | 共享附件自动转移到仍在使用的笔记 |
| Should update file name aliases | `false` | 更新文件名别名 |
| Should delete conflicting attachments | `false` | 不删除可能冲突的附件 |
| Empty folder behavior | Keep | 删除后空文件夹处理方式 |
| Include paths | 空 | 只处理这些路径下的文件 |
| Exclude paths | 空 | 不处理这些路径下的文件 |
| Note priorities | 空 | 笔记优先级（决定共享附件归属） |
| Treat as attachment extensions | 空 | 额外视为附件的扩展名 |

## 跨插件设置迁移 API

其他插件可通过 `obsidian-dev-utils` 跨插件注册表调用 `migrateSettings()` 方法，将设置迁移到 ARDH：

```typescript
const result = await api.migrateSettings({
  proposedSettings: {
    shouldHandleRenames: true,
    treatAsAttachmentExtensions: ['.excalidraw.md']
  },
  sourcePluginId: this.manifest.id
});
```

- 用户会在弹窗中逐行确认/编辑/拒绝
- 匹配现有值的设置不会弹出（无需确认）
- `result.isApplied` 为 `true` 时表示用户点击了 OK（或无需变更）

## 使用示例

1. **安装后开启重命名**：设置 → Advanced Rename and Delete Handler → 开启 "Should handle renames"
2. **设置路径排除**：在 "Exclude paths" 中添加 `templates/`，则该目录下的文件不受影响
3. **处理 Excalidraw**：在 "Treat as attachment extensions" 中添加 `.excalidraw.md`

## 注意事项

1. **必须作为唯一处理器**：插件启动时会检测是否有其他插件自带重命名处理器，如有则拒绝运行并提示用户更新冲突插件
2. **默认全部关闭**：安装后所有功能默认关闭，需手动开启
3. **与 Custom Attachment Location 的关系**：CAL v12.0.0+ 依赖此插件处理重命名/删除
4. **设置迁移弹窗**：首次安装时 CAL 会弹出迁移对话框，建议点击 OK 保持现有行为
5. **当前为 Beta 版本**：尚未正式上架官方插件市场，需通过 BRAT 安装

## 依赖关系

- 基于 `obsidian-dev-utils` 的 `RenameDeleteHandlerComponent`
- 通过 `obsidian-dev-utils` 跨插件注册表与其他插件通信
- Custom Attachment Location v12.0.0+ 必须安装此插件

## 关联插件

| 插件 | 关系 |
|------|------|
| [Custom Attachment Location](./Custom%20Attachment%20Location.md) | 依赖 ARDH 处理重命名/删除，v12.0.0+ 必须安装 |
| obsidian-dev-utils | 底层库，提供 RenameDeleteHandlerComponent 和跨插件注册表 |

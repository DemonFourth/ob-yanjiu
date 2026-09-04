# Custom Attachment Location

- **插件名称**: Custom Attachment Location
- **仓库地址**: https://github.com/mnaoumov/obsidian-custom-attachment-location
- **当前版本**: v11.2.4（2026-07-22）
- **功能描述**: 使用变量（`${noteFileName}`、`${date}` 等）自定义附件存放位置和文件名，类似 Typora 的行为。

## 核心功能

1. **自定义附件路径** — 通过 `${noteFileName}` 等 Token 指定附件文件夹路径
2. **自定义附件文件名** — 粘贴/拖入文件时按 Token 模板重命名
3. **收集附件** — 将笔记中的附件移动到对应配置的文件夹
4. **重命名联动** — 笔记重命名时，自动更新附件文件夹/文件名及 Markdown 引用

## 关键设置项

| 设置项 | 默认值 | 说明 |
|--------|--------|------|
| Location for new attachments | `./assets/${noteFileName}` | 新附件存放路径，支持 Token 变量 |
| Generated attachment file name | `file-${date:{momentJsFormat:'YYYYMMDDHHmmssSSS'}}` | 新附件文件名模板 |
| Should handle renames | `true` | 重命名笔记时是否更新文件内的引用链接 |
| Should rename attachment folder | `true` | 重命名笔记时是否同步重命名附件文件夹 |
| Should rename attachment files | `false` | 重命名笔记时是否同步重命名附件文件本身 |
| Should delete orphan attachments | `false` | 删除笔记时是否同时删除其附件 |

## 使用示例

- `Location for new attachments` 设为 `./assets/${noteFileName}`，则笔记 `MyNote.md` 的附件会放入 `assets/MyNote/` 目录
- `Generated attachment file name` 设为 `${noteFileName}-img-${date:{momentJsFormat:'YYYYMMDD'}}`，则粘贴图片会命名为 `MyNote-img-20260722.png`

## 注意事项

1. **物理文件重命名与引用更新分离**：`shouldRenameAttachmentFiles`（物理文件重命名）和 `shouldHandleRenames`（引用链接更新）是两个独立开关。如果附件文件被重命名了但文档内的 `![[...]]` 引用未更新，请检查 `shouldHandleRenames` 是否开启。
2. 其他插件可能拦截附件插入，导致该插件设置失效（需排查冲突插件）。
3. 建议安装 [Backlink Cache](https://obsidian.md/plugins?id=backlink-cache) 插件以提升反链查找可靠性。
4. `Markdown URL format` 设置为空即可，除非有特殊需求强制使用 Markdown 链接而非 Wiki 链接。

## 源码结构

- `src/plugin.ts` — 插件入口，注册 `RenameDeleteHandlerComponent` 等核心组件
- `src/custom-attachment-location-component.ts` — 处理文件打开/重命名/粘贴事件
- `src/plugin-settings.ts` — 设置项定义
- 重命名逻辑依赖 `obsidian-dev-utils` 的 `RenameDeleteHandlerComponent`（`rename-delete-handler-component.ts`），其中文件重命名与引用更新解耦，由 `shouldHandleRenames` 开关控制
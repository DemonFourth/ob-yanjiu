# app.json 研究

> 来源：`D:\OneDrive\Obsidian\法\.obsidian\app.json`（用户 vault 全局配置）
> 研究时间：2026年

---

## 一、文件定位

`.obsidian/app.json` 是 Obsidian vault 的全局配置文件，存储用户在 UI 中的所有设置项。修改后实时生效，无需重启。

---

## 二、与附件存放相关的关键字段

| `app.json` 字段 | UI 路径 | 说明 | 当前值 |
|-----------------|---------|------|--------|
| `attachmentFolderPath` | Settings → Files & Links → Default location for new attachments | 附件默认存放路径（相对 vault 根目录） | `5-Assets/00Attachment` |
| `newFileLocation` | Settings → Files & Links → Where to place new notes | 新建笔记的位置策略（`folder` / `same-folder`） | `folder` |
| `newFileFolderPath` | Settings → Files & Links → Default location for new notes | 新建笔记的默认文件夹 | `0-Inbox` |
| `useTab` | Settings → Editor → Tab completion | 是否用 Tab 键补全链接 | `true` |
| `livePreview` | Settings → Editor → Live Preview | 是否启用实时预览模式 | `true` |
| `userIgnoreFilters` | Settings → Files & Links → Folders to ignore | 搜索/图谱中忽略的文件夹 | `4-Archives/00Template/`, `5-Assets/00Attachment` |

---

## 三、附件路径配置详解

### 配置方式
- **UI**：`Settings → Files & Links → Default location for new attachments`
- **配置文件**：`"attachmentFolderPath": "5-Assets/00Attachment"`
- 路径相对于 vault 根目录
- 留空则附件放在与笔记同级目录

### 与 Custom Attachment Location 插件的关系
- 原生 `attachmentFolderPath` 仅支持**固定路径**
- Custom Attachment Location 插件在此基础上提供按笔记名自动分文件夹、文件名模板等更细粒度控制

---

## 四、当前 Vault 关键配置汇总

```json
{
  "attachmentFolderPath": "5-Assets/00Attachment",
  "newFileLocation": "folder",
  "newFileFolderPath": "0-Inbox",
  "userIgnoreFilters": [
    "4-Archives/00Template/",
    "5-Assets/00Attachment"
  ]
}
```

- 新建笔记 → `0-Inbox/`
- 新建附件 → `5-Assets/00Attachment/`
- 图谱/搜索忽略模板目录和附件目录

---

*研究时间：2026年*
*数据来源：用户 vault `.obsidian/app.json`*

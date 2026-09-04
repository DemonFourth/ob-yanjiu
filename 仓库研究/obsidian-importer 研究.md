# obsidian-importer 研究

> 仓库：https://github.com/obsidianmd/obsidian-importer
> Star: 1635 · Fork: 253 · TypeScript · MIT
> 分支：master
> 许可：MIT（代码）+ CC-BY-SA 4.0（文档）

---

## 一、定位

官方搬家工具，支持 **15+ 种数据源**一次性迁移到 Obsidian。与 `obsidian-clipper` 互补：importer 处理历史包袱，clipper 处理日常增量。

仓库由社区主导开发，Obsidian 团队不主动贡献代码但接受 PR（README 明确标注：`This project is community-led`）。

---

## 二、技术栈

```json
{
  "packageManager": "pnpm@10.20.0",   ← 使用 pnpm，非 npm
  "dependencies": {
    "turndown": "7.2.4",              ← HTML → Markdown 核心转换器
    "@notionhq/client": "5.20.0",     ← Notion API SDK
    "sql.js": "1.14.2",               ← Evernote SQLite 解析
    "protobufjs": "7.6.5",            ← Google Keep protobuf 解析
    "airtable": "^0.12.2",            ← Airtable API
    "knap": "^0.2.2",                 ← Obsidian 模板语言（已在生产使用！）
    "@zip.js/zip.js": "2.7.60"        ← Textbundle 解压
  }
}
```

**关键洞察**：`knap`（28 Star 的新仓库）已经在 importer 里上线使用，说明 knap 不是实验性玩具，而是有实际生产落地。

---

## 三、支持的导入源

| 源 | 格式 | 说明 |
|----|------|------|
| Apple Notes | `.apple-notes` | JSON 格式 |
| Apple Journal | `.apple-journal` | 日记格式 |
| Bear | `.bear` | Bear 笔记格式 |
| CSV | `.csv` | 表格转笔记 |
| Evernote | `.enex` / SQLite | ENEX 导出或本地数据库 |
| Google Keep | `.keep` | Protobuf 解析 |
| HTML | `.html` | 单页或多页 |
| Microsoft OneNote | `.onenum` | OneNote 笔记本格式 |
| Notion | `.notion` | 通过 Notion API 导出 |
| Roam Research | `.roam` | JSON 导出格式 |
| Logseq | `.logseq` | Logseq 原生格式 |
| Textbundle | `.textbundle` | macOS 标准笔记包格式 |
| Tomboy / Gnote | `.xml` | GNOME 笔记格式 |
| Markdown | `.md` | 本地 Markdown 文件夹 |

---

## 四、模板系统（Knap）

importer 使用 Knap 模板语言处理导入时的内容格式化：

```
// 示例：Notion 块渲染模板
{{#each block}}
{{#if block.type == "paragraph"}}
{{block.text}}
{{/if}}
{{/each}}
```

模板变量来源：`import/templates` 帮助文档有完整说明。

---

## 五、CI/CD 流程

```yaml
ci.yml           # 构建 + TypeScript 类型检查
localize.yml     # 翻译文件自动同步（与 obsidian-translations 联动）
release.yml      # 打 tag → 创建 GitHub Release
```

发布时生成两个产物：
- `obsidian-importer-plugin.zip` — 可安装的插件包
- `obsidian-importer-cli` — CLI 版本（供脚本调用）

---

## 六、与已有研究的联动

| 已研究仓库/插件 | 联动点 |
|----------------|--------|
| obsidian-clipper | 互补：importer 搬家，clipper 日常采集 |
| Custom Attachment Location | 搬家后附件路径可能需重新规划 |
| obsidian-translations | importer 的 UI 文案在此仓库翻译 |
| obsidian-help | importer 功能文档写在这里（`/help/import/*`） |
| knap | 模板语言已在 importer 生产使用 |
| obsidian-headless | 搬家完成后可用 headless 定时同步回云端 |

---

*研究时间：2026年*
*数据来源：https://github.com/obsidianmd/obsidian-importer*

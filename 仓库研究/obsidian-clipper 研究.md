# obsidian-clipper 研究

> 仓库：https://github.com/obsidianmd/obsidian-clipper
> Star: 5121 · Fork: 701 · TypeScript · MIT
> 开源时间：2024年8月

---

## 一、定位

官方网页剪藏浏览器扩展，将网页内容一键存入 Obsidian Vault。

是官方仓库里**涨得最快**的一个，反映"从浏览器灌内容进 Obsidian"是高频刚需。

---

## 二、核心功能

- 浏览器右键菜单一键剪藏
- 支持自定义模板，决定存成什么格式（Markdown 片段、完整笔记、带引用元数据等）
- 可指定目标 Vault 和保存路径
- 自动提取正文，过滤广告和导航

---

## 三、模板系统

剪藏内容通过模板决定最终形态，模板变量包括：

| 变量 | 说明 |
|------|------|
| `{{title}}` | 网页标题 |
| `{{url}}` | 原文链接 |
| `{{date}}` | 当前日期 |
| `{{content}}` | 提取的正文（Markdown） |
| `{{author}}` | 作者（如可识别） |
| `{{tags}}` | 标签 |

模板示例：
```markdown
---
title: {{title}}
date: {{date}}
source: {{url}}
---

{{content}}

> 来源：[{{title}}]({{url}})
```

---

## 四、与 importer 的关系

| | obsidian-clipper | obsidian-importer |
|---|---|---|
| 时机 | 日常增量采集 | 一次性搬家 |
| 来源 | 浏览器网页 | 竞品笔记软件 |
| 维护 | Obsidian 官方活跃开发 | 社区维护模式 |
| Star | 5121 | 1635 |

两者互补，构成完整的内容摄入链路：importer 处理历史包袱，clipper 处理日常增量。

---

## 五、与已有研究的联动

| 已研究仓库/插件 | 联动点 |
|----------------|--------|
| obsidian-importer | 互补：clipper 日常采集，importer 历史搬家 |
| Thino | clipper 存的内容可通过 Thino 的日记模式自动解析插入 |
| Custom Attachment Location | 剪藏内容中的图片附件路径可自定义 |
| knap（新仓库）| 若 knap 成熟，clipper 的模板系统可能迁移到 knap |

---

## 六、注意事项

- 需在 Obsidian 中开启"允许来自未验证插件的命令"才能使用剪藏回调
- 模板语法简单，暂不支持条件逻辑（if/else）
- 剪藏结果写入 Vault 的路径由用户自行在扩展设置中配置

---

*研究时间：2026年*
*数据来源：https://github.com/obsidianmd/obsidian-clipper*

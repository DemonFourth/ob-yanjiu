# obsidian-help 研究

> 仓库：https://github.com/obsidianmd/obsidian-help
> Star: 1897 · Fork: 539
> 分支：master

---

## 一、定位

Obsidian 官方帮助文档的 Markdown 源文件，构建 `obsidian.md/help` 网站。

这是了解 Obsidian **产品设计意图**的第一手资料——想确认某个功能到底怎么设计的，直接搜源码比翻网页快。

---

## 二、仓库结构

```
obsidian-help/
├── .claude/skills/           # AI 辅助写作技能（较新特征）
│   ├── obsidian-de-style/    # 德语写作风格指南
│   ├── obsidian-ko-style/    # 韩语写作风格指南
│   └── obsidian-localize-new/ # 新增本地化写作技能
└── docs/                     # 帮助中心全文 Markdown 源文件
    └── ...（数百个页面）
```

---

## 三、关键发现：Claude Skills 配置

这是 Obsidian 官方仓库中**首次出现 `.claude/skills/` 目录**，说明：

1. Obsidian 团队正在用 AI 辅助文档写作
2. 为不同语言配备了专用风格指南（德语、韩语），不是简单翻译，而是按语言习惯调整写法
3. `obsidian-localize-new` 技能用于指导新增本地化内容的规范

**对研究者的意义**：这是一个信号——Obsidian 官方已经在使用 AI 工具链，后续仓库如果出现类似配置值得留意。

---

## 四、文档覆盖范围

根据 importer README 交叉引用，帮助文档覆盖以下模块：

| 路径 | 内容 |
|------|------|
| `/help/import/*` | 各类迁移工具的详细说明（Apple Notes / Notion / Evernote 等） |
| `/help/bases/views/map` | Maps 插件的使用文档 |
| `/help/import/templates` | Import 模板变量语法说明 |
| `/help/commands/*` | 所有内置命令列表 |
| `/help/settings/*` | 各设置项说明 |

---

## 五、与已有研究的联动

| 已研究仓库/插件 | 联动点 |
|----------------|--------|
| obsidian-translations | 翻译目标就是这里的内容，中文贡献走 translations 仓库 |
| obsidian-importer | importer 的功能说明写在这里（`.claude/skills/` 里的 localize 技能指导翻译流程） |
| obsidian-maps | Maps 插件文档在 `/help/bases/views/map` |
| obsidian-sample-plugin | 用户文档参考 help，开发者文档参考 developer-docs |

---

*研究时间：2026年*
*数据来源：https://github.com/obsidianmd/obsidian-help*

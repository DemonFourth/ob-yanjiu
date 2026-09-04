# obsidian-translations 研究

> 仓库：https://github.com/obsidianmd/obsidian-translations
> Star: 464 · Fork: 752
> 分支：master

---

## 一、定位

Obsidian 界面文案的翻译仓库，社区国际化（i18n）的核心协调点。

752 个 Fork 远超 Star（464），说明大量志愿者参与了翻译工作，这是一个高度去中心化的社区项目。

---

## 二、仓库结构

```
obsidian-translations/
├── translations/             # 各语言文案文件
│   ├── en.txt                # 英文原稿（~25万+字符）
│   ├── zh.txt                # 中文（已贡献，已合并）
│   ├── de.txt                # 德语
│   ├── ko.txt                # 韩语
│   └── ...（数十种语言）
├── scripts/                  # 翻译工具脚本
└── .github/workflows/main.yml
```

---

## 三、翻译文件格式

```ini
[section.name]
original=English Text
translation=翻译文本

[setting.options]
original=Options
translation=选项

[setting.plugin]
original=Plugin
translation=插件
```

**规则**：
- `original=` 不可修改（保持英文原文）
- `translation=` 填入目标语言译文
- 节名（section.name）是层级标识符，不同语言必须一致

---

## 四、参与翻译的流程

1. Fork 仓库
2. 复制 `en.txt`，创建 `[language_code].txt`（如 `zh.txt`）
3. 翻译 `translation=` 值
4. 提 PR，PR 描述中注明语言的 **endonym**（本地名称，如"中文（简体）"而非"Chinese"）
5. 每次翻译前先拉取 master 最新，避免与并发翻译冲突

---

## 五、与已有研究的联动

| 已研究仓库 | 联动点 |
|-----------|--------|
| obsidian-help | help 文档的翻译也走这个仓库（`.claude/skills/obsidian-localize-new` 指导此流程） |
| obsidian-importer | importer 的 UI 文案在此仓库翻译 |
| obsidian-sample-plugin | 主题/插件发布时，翻译文件作为 Asset 打包进 Release |
| Claude Skills | `.claude/skills/obsidian-localize-new` 技能专门指导新增本地化内容 |

---

## 六、中文贡献现状

`zh.txt` 已存在于仓库中，说明中文翻译已初步完成。但翻译是持续过程——Obsidian 每次大版本更新都会新增文案，需要持续跟进。

---

*研究时间：2026年*
*数据来源：https://github.com/obsidianmd/obsidian-translations*

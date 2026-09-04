# knap 研究

> 仓库：https://github.com/obsidianmd/knap
> Star: 28 · TypeScript · MIT
> 建仓时间：2026年8月

---

## 一、定位

Markdown 的模板语言，类似 Jinja2 之于 Python、Mustache 之于 JavaScript。

2026年8月才新建，非常早期，目前 Star 仅 28，但已在生产环境中使用。

---

## 二、已落地场景

**obsidian-importer** 已在使用 knap 处理导入模板：

```json
// obsidian-importer package.json
"dependencies": {
  "knap": "^0.2.2"
}
```

这说明 knap 不是纯实验项目，而是 Obsidian 官方有意推动的模板标准化方案。

---

## 三、设计意图

解决的核心问题：Obsidian 中"模板"的概念分散且缺乏统一标准。

| 现有模板机制 | 问题 |
|------------|------|
| 内置 Templates 插件 | 只支持静态替换，无逻辑 |
| Templater 插件 | 强大但依赖社区，非官方 |
| clipper 自定义模板 | 语法简单，无条件分支 |
| importer 导入模板 | 各来源格式不统一 |

knap 的目标是提供一个**官方的、跨场景的** Markdown 模板语言。

---

## 四、潜在应用方向

| 场景 | 可能性 |
|------|--------|
| clipper 剪藏模板 | 高优先级，当前语法最需升级 |
| importer 导入模板 | 已落地（v0.2.x） |
| Thino 日记模板 | 可能，若 Thino 改用官方模板语言 |
| 插件开发中的内容生成 | 中等，取决于 API 设计 |
| headless 自动化脚本 | 低，CLI 脚本更适合用其他模板工具 |

---

## 五、与已有研究的联动

| 已研究仓库/插件 | 联动点 |
|----------------|--------|
| obsidian-importer | 已在生产中直接使用 knap ^0.2.2 |
| obsidian-clipper | 剪藏模板系统是最可能的下一个落地场景 |
| Thino | 日记插入模板可能迁移到 knap |
| obsidian-headless | 自动化脚本中的内容生成可用 knap |

---

## 六、风险评估

- ⚠️ 版本极早期（0.2.x），API 可能变动
- ⚠️ Star 数低，社区生态尚未形成
- ✅ 官方仓库，长期维护有保障
- ✅ 已在 importer 中落地，有生产验证

**建议**：持续关注，但不宜在关键插件中过早依赖。

---

*研究时间：2026年*
*数据来源：https://github.com/obsidianmd/knap*

# obsidian-plugin-docs 研究

> 仓库：https://github.com/obsidianmd/obsidian-plugin-docs
> Star: 90 · Fork: 21 · Apache-2.0
> 作者：marcusolsson（社区维护）
> 托管地址：https://marcus.se.net/obsidian-plugin-docs

---

## 一、定位

社区维护的插件开发文档，仓库明确标注"非官方"。

与 `obsidian-developer-docs` 形成互补：官方文档定基调，社区文档举例子。

---

## 二、技术栈

- **Docusaurus**（React 文档框架）
- **Apache-2.0 许可**（允许商用，社区贡献意愿强）
- GitHub Pages 托管

---

## 三、内容侧重

| 类型 | obsidian-developer-docs（官方） | obsidian-plugin-docs（社区） |
|------|-------------------------------|----------------------------|
| API 参考 | ✅ JSDoc 自动生成，权威 | ❌ 不重复 |
| 开发入门 | ✅ 官方流程 | ✅ 更详细的手工步骤 |
| 深入案例 | ❌ 较少 | ✅ 多场景完整示例 |
| 最佳实践 | ⬜ 有提及 | ✅ 重点章节 |
| 社区讨论 | ❌ 无 | ✅ 含 issue/讨论 |

---

## 四、为什么存在

官方文档（developer-docs）受限于自动生成机制，内容偏"引用手册"风格，读者需要自己串联概念。社区文档填补了这个空白——用叙述性文字解释"为什么这么设计"，并给出完整可运行的代码示例。

**适合人群**：
- 新手：按社区文档跟着做一遍，比直接读官方 API 更容易上手
- 有经验的开发者：查社区文档找灵感，再看官方文档确认细节

---

## 五、与已有研究的联动

| 已研究仓库 | 联动点 |
|-----------|--------|
| obsidian-developer-docs | 两者对照阅读，一主一次 |
| obsidian-sample-plugin | 社区文档中有基于 sample-plugin 的扩展教程 |
| obsidian-api | 社区文档用通俗语言解释 API 设计意图 |
| eslint-plugin | 社区文档会介绍 lint 规则的意义，官方文档只列规则名 |

---

## 六、使用建议

1. **入门阶段**：先看 obsidian-plugin-docs 理解整体流程
2. **开发阶段**：查 obsidian-developer-docs 确认 API 签名
3. **遇到问题**：两个文档都搜一遍，社区文档可能有踩坑记录
4. **贡献内容**：Apache-2.0 许可，可以 fork 后补充自己遇到的场景

---

*研究时间：2026年*
*数据来源：https://github.com/obsidianmd/obsidian-plugin-docs*

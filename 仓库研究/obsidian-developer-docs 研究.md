# obsidian-developer-docs 研究

> 仓库：https://github.com/obsidianmd/obsidian-developer-docs
> Star: 519 · Fork: 173
> 分支：main

---

## 一、定位

官方插件开发者文档源文件，构建 `docs.obsidian.md` 网站。

与 `obsidian-plugin-docs`（社区维护）形成对照：前者是官方一手资料，后者是社区补充教程。

---

## 二、CI 流程：JSDoc 自动生成 API 文档

这是该仓库最核心的设计——**API 文档不是手写的，而是从 `obsidian-api` 的 `.d.ts` 文件中自动提取的**。

```yaml
# .github/workflows/build-typescript-docs.yml
- uses: actions/setup-node@v6
- run: npm ci
- run: npm run build  # 生成 docs/api 目录
- run: npm run deploy  # 合并到 docs/ 并部署
```

** implications **：
- `obsidian-api` 仓库的 TSDoc 注释是文档的唯一真相来源
- 修改 API 文档 = 修改 `.d.ts` 里的注释 + 重新构建
- 用户无法直接 PR 修改 API 文档（只能改 `docs/` 里的非 API 页面）

---

## 三、文档结构

```
obsidian-developer-docs/
├── docs/                        # 手动维护的文档页面（Docusaurus 结构）
│   ├── concepts/                # 核心概念
│   │   ├── plugins/            # 插件生命周期
│   │   ├── commands/           # 命令系统
│   │   ├── modals/             # 弹窗
│   │   ├── settings/           # 设置面板
│   │   └── events/             # 事件系统
│   ├── snippets/                # CSS/JS 片段参考
│   ├── reference/              # API 参考（自动生成）
│   │   └── obsidian/           # 从 obsidian.d.ts 生成
│   └── index.md                # 首页
└── src/                         # Docusaurus 主题定制
```

---

## 四、核心概念覆盖

| 章节 | 内容 |
|------|------|
| 插件生命周期 | `onload()` / `onunload()` / `loadSettings()` / `saveSettings()` |
| 命令系统 | `addCommand()` / `editorCallback()` / `checkCallback()` |
| 设置面板 | `PluginSettingTab` 子类 + `Setting` API |
| 模态弹窗 | `Modal` 子类 + `open()` |
| 事件系统 | `workspace.on()` / `vault.on()` + `registerEvent()` |
| 快捷键 | `addCommand()` 的 `hotkey` 字段 |
| 右键菜单 | `Menu` / `MenuButton` 类 |
| Suggesters | `SuggestCache` / `SuggestModal`（搜索建议） |
| Webviews | `HtmlPagePlugin`（嵌入 HTML 页面） |
| Bases | `BaseView`（数据表视图） |

---

## 五、与 obsidian-plugin-docs 的对比

| 维度 | obsidian-developer-docs（官方） | obsidian-plugin-docs（社区） |
|------|-------------------------------|----------------------------|
| 性质 | 一手权威 | 补充教程 |
| 内容 | API 参考 + 官方指南 | 深入案例 + 最佳实践 |
| 更新机制 | JSDoc 自动生成 | 手动维护 Docusaurus |
| 适合场景 | 查方法签名、官方规范 | 学开发流程、找灵感 |
| 地址 | docs.obsidian.md | marcus.se.net/obsidian-plugin-docs |

**建议用法**：开发时两者对照——官方定基调，社区举例子。

---

## 六、与已有研究的联动

| 已研究仓库 | 联动点 |
|-----------|--------|
| obsidian-api | TSDoc 注释来源，两者紧密耦合 |
| obsidian-sample-plugin | sample-plugin 的代码模式在 developer-docs 中有对应讲解 |
| obsidian-plugin-docs | 社区补充版，内容不冲突但互补 |
| obsidian-importer | importer 开发参考官方文档的 CLI/SDK 部分 |

---

*研究时间：2026年*
*数据来源：https://github.com/obsidianmd/obsidian-developer-docs*

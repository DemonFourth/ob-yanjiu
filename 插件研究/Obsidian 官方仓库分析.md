# Obsidian 官方仓库分析

> 来源：https://github.com/obsidianmd（按 Star 排序）
> 研究时间：2026年

---

## 索引（单文件研究）

| # | 仓库 | Star | 单文件 | 一句话 |
|---|------|:----:|--------|--------|
| 1 | [jsoncanvas](./jsoncanvas%20研究.md) | 3676 | ✅ | `.canvas` 开放格式，Canvas 生态的底层协议 |
| 2 | [obsidian-api](./obsidian-api%20研究.md) | 2319 | ✅ | TypeScript 类型声明，所有插件的隐性依赖 |
| 3 | [obsidian-help](./obsidian-help%20研究.md) | 1897 | ✅ | 官方帮助文档源码，首次出现 Claude Skills 配置 |
| 4 | [obsidian-importer](./obsidian-importer%20研究.md) | 1635 | ✅ | 15+ 数据源搬家工具，knap 模板语言已生产落地 |
| 5 | [obsidian-developer-docs](./obsidian-developer-docs%20研究.md) | 519 | ✅ | API 文档从 JSDoc 自动生成，与 obsidian-api 强绑定 |
| 6 | [obsidian-maps](./obsidian-maps%20研究.md) | 516 | ✅ | Bases 地图视图，位置感知笔记的新方向 |
| 7 | [obsidian-translations](./obsidian-translations%20研究.md) | 464 | ✅ | 界面文案翻译仓库，752 Fork 反映社区参与度 |
| 8 | [obsidian-sample-theme](./obsidian-sample-theme%20研究.md) | 257 | ✅ | 主题开发模板，与 sample-plugin 完全对称 |
| 9 | [obsidian-headless](./obsidian-headless%20研究.md) | 225 | ✅ | 无头 CLI 同步客户端，Dynalist 贡献，服务器场景 |
| 10 | [eslint-plugin](./eslint-plugin-obsidianmd%20研究.md) | 110 | ✅ | 插件质量门禁，上架前必跑 |
| 11 | [obsidian-plugin-docs](./obsidian-plugin-docs%20研究.md) | 90 | ✅ | 社区维护的补充教程，Apache-2.0 许可 |

---

## 分层架构

```
                    ┌──────────────────────┐
                    │   obsidian-releases   │  ← 生态注册表（7700 fork）
                    └──────────┬───────────┘
                               │ PR 上架
        ┌──────────────────────┼──────────────────────┐
        ▼                      ▼                      ▼
┌───────────────┐    ┌───────────────┐    ┌───────────────┐
│  内容协作层    │    │  数据格式层    │    │  开发者工具层  │
│               │    │               │    │               │
│ importer      │    │ jsoncanvas    │    │ obsidian-api  │
│ (搬家工具)    │    │ (Canvas格式)  │    │ (类型定义)    │
│               │    │               │    │               │
│ clipper*      │    │               │    │ sample-       │
│ (剪藏扩展)    │    │               │    │  plugin       │
│               │    │               │    │ (脚手架)      │
│ maps          │    │               │    │               │
│ (地图视图)    │    │               │    │ eslint-       │
│               │    │               │    │  plugin       │
│               │    │               │    │ (质量门禁)    │
│               │    │               │    │               │
│ headless      │    │               │    │               │
│ (无头同步)    │    │               │    │               │
└───────────────┘    └───────────────┘    └───────────────┘
                                                         │
                                                         ▼
                                                ┌───────────────────────┐
                                                │      文档与本地化       │
                                                │                       │
                                                │  developer-docs ←JSDoc→ api
                                                │  help（用户文档）      │
                                                │  plugin-docs（社区补充）│
                                                │  translations（翻译）  │
                                                └───────────────────────┘
                                                         │
                                                         ▼
                                                ┌───────────────────────┐
                                                │       视觉定制层        │
                                                │                       │
                                                │  sample-theme         │
                                                │  （主题模板）          │
                                                └───────────────────────┘
```

> `clipper`（5121 Star）未在单文件中单独研究，其功能在 importer 研究文件中已有覆盖。

---

## 横向对比

### 模板类（sample-plugin vs sample-theme）

| 维度 | obsidian-sample-plugin | obsidian-sample-theme |
|------|----------------------|---------------------|
| Star | 4503 | 257 |
| 入口 | `src/main.ts` → `main.js` | `theme.css`（单文件） |
| 构建 | esbuild 打包 | 无构建，直接上传 |
| 检查 | ESLint | Stylelint |
| manifest 字段 | 多（含 id/desc/desktopOnly） | 少（仅 name/version/author） |
| 许可 | 0BSD | 0BSD |

### 文档类（developer-docs vs help vs plugin-docs）

| 维度 | developer-docs | help | plugin-docs |
|------|---------------|------|-------------|
| 性质 | 官方 | 官方 | 社区 |
| 目标读者 | 插件开发者 | 终端用户 | 插件开发者 |
| 更新机制 | JSDoc 自动生成 | 手动维护 | 手动维护 |
| 关联仓库 | obsidian-api | translations | — |

### 工具类（importer vs clipper vs headless）

| 维度 | importer | clipper | headless |
|------|----------|---------|----------|
| 场景 | 一次性搬家 | 日常增量采集 | 服务器自动化 |
| 技术栈 | pnpm+turndown+knap | TypeScript+MIT | Node.js+better-sqlite3 |
| 数据源 | 15+ 竞品平台 | 浏览器网页 | Obsidian Sync |
| 是否需要付费 | 否 | 否 | Sync 需付费 |

---

## 关键信号

1. **knap 已落地生产**：`obsidian-importer` 已在用 knap 模板语言，说明那个 28 Star 的新仓库不是实验品
2. **Claude Skills 进入官方仓库**：`obsidian-help` 出现 `.claude/skills/` 目录，Obsidian 团队正在用 AI 辅助文档写作
3. **Dynalist 贡献两个仓库**：`headless` 和 `eslint-plugin` 均由 Dynalist Inc. 开发，说明 Obsidian 生态已吸引专业笔记软件公司的投入
4. **headless 是新增方向**：2026年2月新建，填补了"无桌面端同步"的空白，服务器/CI 用户终于有官方方案
5. **maps 是较新方向**：2025年9月新建，Bases 的地图视图，空间知识组织在扩展

---

## 对插件开发的实际指导（汇总版）

### 起步 Checklist
1. `Use this Template` → obsidian-sample-plugin
2. `devDependencies` 加 `"obsidian": "latest"`（隐式依赖，但编辑器需要它）
3. `npm run lint` 过审再提交（eslint-plugin-obsidianmd 预装）
4. `manifest.json` 的 `id` 一经发布不可更改
5. 所有 `on()` 事件和 `setInterval` 必须用 `register*` 包装

### Canvas 类插件
- 直接引用 jsoncanvas schema，不要 reverse-engineer `.canvas` 格式
- 扩展元数据放节点 `data` 字段，不新增顶层字段

### 数据迁移类插件
- HTML→Markdown 用 `turndown`（importer 已验证）
- 模板变量用 `knap`（importer 已生产使用）
- 大文件批量操作注意内存，用流式处理

### 主题开发
- 只用 CSS 变量（`var(--radius-s)`），不用 `!important`
- 资源全部本地化，不引用 CDN
- 用 `stylelint-config-obsidianmd` 自动检查

### 贡献翻译
- 编辑 `obsidian-translations` 中对应语言的 `.txt` 文件
- PR 描述注明语言 endonym（本地名称）
- 每次先拉取 master 最新避免冲突

---

*数据来源：https://github.com/obsidianmd（按 Star 排序）*
*更新时间：2026年*

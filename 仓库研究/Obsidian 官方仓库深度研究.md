# Obsidian 官方仓库深度研究

> 覆盖仓库：11 个官方仓库逐一研究 + 横向对比
> 研究时间：2026年

---

## 各仓库独立研究文件

| 仓库 | Star | 研究文件 |
|------|------|---------|
| [jsoncanvas](./jsoncanvas%20研究.md) | 3676 | `.canvas` 开放 schema，Canvas 类插件的底层协议 |
| [obsidian-api](./obsidian-api%20研究.md) | 2319 | TypeScript 类型声明，所有插件的隐性依赖 |
| [obsidian-help](./obsidian-help%20研究.md) | 1897 | 官方帮助文档源码，含 Claude Skills AI 辅助配置 |
| [obsidian-importer](./obsidian-importer%20研究.md) | 1635 | 15+ 数据源搬家工具，社区主导，pnpm 管理 |
| [obsidian-developer-docs](./obsidian-developer-docs%20研究.md) | 519 | API 文档源文件，JSDoc 自动生成 |
| [obsidian-maps](./obsidian-maps%20研究.md) | 516 | Bases 地图视图，2025年9月新建 |
| [obsidian-translations](./obsidian-translations%20研究.md) | 464 | 国际化翻译仓库，752 Fork 说明参与量大 |
| [obsidian-sample-theme](./obsidian-sample-theme%20研究.md) | 257 | 主题开发模板，与 sample-plugin 完全对称 |
| [obsidian-headless](./obsidian-headless%20研究.md) | 225 | 无头同步客户端，Dynalist 贡献，2026年2月新建 |
| [eslint-plugin](./eslint-plugin-obsidianmd%20研究.md) | 110 | 插件质量检查规则，内置 obsidian 类型 |
| [obsidian-plugin-docs](./obsidian-plugin-docs%20研究.md) | 90 | 社区维护开发文档，Docusaurus 框架 |

---

## 横向对比：关键维度

### 许可分布

| 许可 | 仓库 |
|------|------|
| MIT | jsoncanvas · obsidian-api · obsidian-importer · obsidian-maps · eslint-plugin |
| 0BSD | obsidian-sample-theme |
| Apache-2.0 | obsidian-plugin-docs |
| 未标注 | obsidian-help · obsidian-developer-docs · obsidian-translations · obsidian-headless |

**规律**：核心工具链（api、importer、maps、eslint）全部 MIT，最宽松；主题模板用 0BSD（近乎无限制）；社区文档用 Apache-2.0（允许商用）。

---

### 技术栈分布

| 技术 | 仓库 |
|------|------|
| TypeScript | obsidian-api · obsidian-importer · obsidian-maps · eslint-plugin |
| Node.js | obsidian-headless |
| 纯文档（无代码） | obsidian-help · obsidian-developer-docs · obsidian-translations · jsoncanvas |
| Docusaurus | obsidian-developer-docs · obsidian-plugin-docs |
| esbuild | obsidian-importer（构建） |
| pnpm | obsidian-importer（包管理） |

---

### 发布时间线（已知）

| 时间 | 仓库 | 意义 |
|------|------|------|
| 早期 | obsidian-api · jsoncanvas · obsidian-importer · obsidian-translations | 生态基础期 |
| 2025年9月 | obsidian-maps | Bases 地图功能配套 |
| 2026年2月 | obsidian-headless | 自动化/无头场景补齐 |
| 持续迭代 | obsidian-developer-docs · obsidian-help · eslint-plugin | 开发体验持续优化 |

**信号**：2025-2026 年 Obsidian 在补强"专业用户场景"（地图、无头同步），而非仅仅面向个人笔记用户。

---

### 贡献模式

| 模式 | 仓库 | 说明 |
|------|------|------|
| 官方直接维护 | obsidian-api · obsidian-help · obsidian-developer-docs · obsidian-sample-theme · obsidian-headless | 核心团队直接写代码 |
| 社区主导，官方接纳 | obsidian-importer · obsidian-translations · obsidian-plugin-docs | 社区 PR 是主要贡献来源 |
| 开放标准，生态共建 | jsoncanvas | 官方出 schema，外部写 SDK |
| 合作伙伴贡献 | obsidian-headless · eslint-plugin | Dynalist Inc. 维护 |

---

## 对插件开发的实际指导（整合版）

### 起步 Checklist（来自 sample-plugin + eslint-plugin + obsidian-api）
1. `Use this Template` → 生成仓库
2. `devDependencies` 加 `"obsidian": "latest"`（从 obsidian-api 获取类型）
3. 预装 `eslint-plugin-obsidianmd`，开发时实时报错
4. 所有 `on()` / `setInterval` 必须用 `register*` 包装（防内存泄漏）
5. `manifest.json` 的 `id` 一旦发布不可改

### Canvas 类插件（来自 jsoncanvas）
- 直接引用 jsoncanvas schema，不要 reverse-engineer
- 扩展字段放节点 `data` 属性，不新增顶层字段
- Enhanced Canvas 的双向链接实现是正确扩展方式的范例

### 数据迁移类插件（来自 obsidian-importer）
- HTML→Markdown 用 `turndown`
- 模板变量用 `knap`（已在生产使用）
- 大文件批量操作注意内存

### 主题开发（来自 obsidian-sample-theme）
- 只用 CSS 变量，不用 `!important`
- 资源本地化，不引用 CDN
- 双主题测试（Light/Dark）

### 国际化（来自 obsidian-translations + obsidian-help）
- UI 文案走 translations 仓库（`original=... translation=...` 格式）
- 中文 `zh.txt` 已合并，后续大版本更新需跟进
- 新内容翻译参考 `.claude/skills/obsidian-localize-new`

### 自动化/服务器场景（来自 obsidian-headless）
- 用 `ob sync --continuous` 做实时同步
- `--json` 标志使命令可脚本调用
- 需付费 Sync 账户

---

## 与其他已有研究的关联

| 已研究插件 | 关联官方仓库 |
|-----------|------------|
| Custom Attachment Location | obsidian-api（vault 操作）、obsidian-translations（UI 文案） |
| Backlink Cache | obsidian-api（MetadataCache）、obsidian-developer-docs（API 文档） |
| Sidebar Highlights | obsidian-api（Workspace/View）、obsidian-translations |
| Thino | obsidian-api（vault.append/MarkdownView）、obsidian-help（import 模板） |
| Canvas Enhance / Advanced Canvas / Enhanced Canvas / Canvas MindMap | jsoncanvas（底层格式）、obsidian-api（CanvasView） |
| Claudian Plus | obsidian-api、obsidian-developer-docs |
| obsidian-sample-plugin（已单独研究） | 见 [obsidian-sample-plugin 研究](./obsidian-sample-plugin%20研究.md) |

---

*数据来源：https://github.com/obsidianmd（各仓库 README + API + 源码）*

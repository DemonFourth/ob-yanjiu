---
tags:
  - obsidian-plugin
  - backlink-cache
  - performance
  - cache
---

# Backlink Cache

- **插件名称**: Backlink Cache
- **作者**: Michael Naumov (mnaoumov)
- **仓库**: https://github.com/mnaoumov/obsidian-backlink-cache
- **最新版本**: v2.14.5 (2026-07-21)
- **Stars**: 52
- **许可证**: MIT

## 功能描述

缓存反向链接（backlink）数据，加速 `app.metadataCache.getBacklinksForFile()` 方法。核心思路是将反向链接的计算结果持久化缓存，避免每次调用时重新扫描全库。

主要受益场景：
- **大 Vault 用户** — 小库差异不明显，大库提速显著
- **Backlinks Pane** — 加速 Obsidian 自带的反向链接面板渲染
- **其他插件开发者** — 如果插件依赖反向链接，可以直接使用本插件提供的加速版 API

## 核心特性

### 1. 加速版 API
重写了 `app.metadataCache.getBacklinksForFile()`，新增支持传入 `path` 字符串（原版只接受 `TFile`）：

```ts
const backlinks1 = app.metadataCache.getBacklinksForFile(file);
const backlinks2 = app.metadataCache.getBacklinksForFile(path);
```

### 2. 安全版 API（确保 100% 准确）
确保所有最近的笔记变更已处理完毕后再返回反向链接：

```ts
const backlinks1 = await app.metadataCache.getBacklinksForFile.safe(file);
const backlinks2 = await app.metadataCache.getBacklinksForFile.safe(path);
```

### 3. 原版 API 访问
可通过 `.originalFn` 访问内置原始版本：

```ts
const backlinks = app.metadataCache.getBacklinksForFile.originalFn(file);
```

### 4. Canvas 支持
将 Canvas 文件/文本卡片中的链接纳入反向链接计算（需启用 Canvas 核心插件）。

### 5. Frontmatter Markdown Links 支持
如果安装了 [Frontmatter Markdown Links](https://obsidian.md/plugins?id=frontmatter-markdown-links) 社区插件，会将 frontmatter 中的 Markdown 链接也纳入反向链接：

```yaml
---
key: "[title](path/to/link.md)"
---
```

### 6. TypeScript 类型声明
提供 `types.d.ts`，其他插件开发者可复制到自己的项目中获得类型提示。

## 安装方式

- **社区插件市场**: 搜索 "Backlink Cache" 即可安装
- **Beta 版**: 通过 BRAT 插件安装，点击 `obsidian://brat?plugin=https://github.com/mnaoumov/obsidian-backlink-cache`

## 调试

```ts
window.DEBUG.enable('backlink-cache');
```

## 核心配置项

插件提供两个开关选项（设置面板中可配置）：

| 配置项 | 默认值 | 说明 |
|--------|--------|------|
| `Should automatically refresh backlink panels` | `false` | 笔记保存时是否自动刷新反向链接面板 |
| `Should show progress bar on load` | `true` | 加载时是否显示进度条 |

## 注意事项

- 安装即用，无需额外配置（默认值即可工作）
- 对大 Vault 的提升明显，小库效果有限
- 不改变 Obsidian 原有行为，仅替换内部实现以加速
- 插件作者可能不够活跃，建议关注仓库更新

## 联动参考

- 与 [Custom Attachment Location](./Custom%20Attachment%20Location.md) 无直接依赖关系
- 其他插件如果依赖 `getBacklinksForFile()`，安装本插件后可自动受益
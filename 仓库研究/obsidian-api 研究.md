# obsidian-api 研究

> 仓库：https://github.com/obsidianmd/obsidian-api
> Star: 2319 · Fork: 271 · 许可：MIT
> 分支：master

---

## 一、定位

Obsidian Plugin API 的 TypeScript 类型声明文件（`.d.ts`），发布为 npm 包 `obsidian`。

这是所有插件开发的**隐性基础设施**——不装在运行时代码里，但每个插件作者的 `devDependencies` 里都有它，编辑器才提供完整的类型补全和错误提示。

---

## 二、核心模块

### 2.1 App（应用入口）

```typescript
interface App {
  vault: Vault;                    // 文件系统
  workspace: Workspace;            // 标签页/面板管理
  metadataCache: MetadataCache;    // 反向链接、frontmatter 缓存
  pluginManager: PluginManager;    // 插件生命周期
  commandRegistry: CommandRegistry; // 命令注册
  setting: SettingManager;         // 设置管理
  normalizePath(path: string): string;
  getAvailableThemes(): ThemeInfo[];
  // ...
}
```

### 2.2 Vault（文件系统）

```typescript
interface Vault {
  getAbstractFileByPath(path: string): TAbstractFile;
  getFiles(): TFile[];
  read(file: TFile): Promise<string>;
  write(file: TFile, data: string): Promise<void>;
  create(folder: TFolder, name: string, data?: string): Promise<TFile>;
  delete(file: TAbstractFile, force?: boolean): Promise<void>;
  rename(file: TAbstractFile, newName: string): Promise<void>;
  adapter: FileSystemAdapter;        // 底层文件系统适配器
}
```

### 2.3 Workspace（工作区）

```typescript
interface Workspace {
  activeLeaf: WorkspaceLeaf;
  getActiveViewOfType<T>(clazz: new(app) => T): T;
  on(name: string, callback: (data: any) => void): EventRef;
  requestSave(): void;
  // 布局：左右分栏、顶部标签页、底部状态栏
}
```

### 2.4 常用 UI 组件

```typescript
// 通知气泡（短暂提示，自动消失）
new Notice('操作成功', 3000);

// 模态弹窗（阻塞式对话框）
class MyModal extends Modal {
  open() { /* 覆盖 display() 构建内容 */ }
}

// 编辑器回调中的操作
editor.replaceSelection('text');
editor.setCursor({ line: 0, ch: 0 });
editor.getSelection();
```

---

## 三、关键设计特征

### 3.1 自动生成，不手写

README 明确标注：`Please do not modify or send pull requests to this file.`

API 文档是**从 `.d.ts` 的 TSDoc 注释自动生成的**，存放在 `obsidian-developer-docs` 仓库。这意味着：

- **类型定义即文档**：修改 API 只需改 `.d.ts` 里的注释，docs.obsidian.md 自动更新
- **不允许直接 PR**：想改 API 文档只能去 `obsidian-developer-docs` 或等官方更新 `.d.ts`

### 3.2 深度依赖 CodeMirror

`obsidian.d.ts` 直接引用了 `@codemirror/*` 和 `@lezer/*` 的类型：

```typescript
import { EditorState, Extension } from '@codemirror/state';
import { EditorView } from '@codemirror/view';
import { LLMarkdown } from '@lezer/markdown';
```

这说明 Obsidian 的编辑器能力（代码块高亮、语法树查询、智能补全）都建立在 CodeMirror 6 之上，插件可以通过 `editor.cm` 访问底层编辑器实例。

### 3.3 依赖 moment.js

日期处理统一使用 `moment`，插件中操作日期也应遵循此约定。

---

## 四、在插件中的用法

```json
// package.json
{
  "devDependencies": {
    "obsidian": "latest"
  }
}
```

```typescript
// main.ts
import { Plugin, Notice, Modal, Editor, MarkdownView, TFile } from 'obsidian';

export default class MyPlugin extends Plugin {
  async onload() {
    // 使用类型化的 API，IDE 完整补全
    const files = this.app.vault.getFiles();
    const mdView = this.app.workspace.getActiveViewOfType(MarkdownView);
    if (mdView) {
      const editor = mdView.editor;
      editor.replaceSelection('Hello');
    }
  }
}
```

---

## 五、与已有研究的联动

| 已研究仓库/插件 | 联动点 |
|----------------|--------|
| obsidian-sample-plugin | 所有源码 import 来自此包：`import { Plugin, Notice } from 'obsidian'` |
| eslint-plugin | 内置 `obsidian: 1.12.3` 类型，规则依赖此包的类型定义做静态检查 |
| Backlink Cache | 调用 `app.metadataCache.getBacklinksForFile()`，类型在此定义 |
| Custom Attachment Location | 使用 `app.vault.read()` / `app.vault.rename()`，类型在此定义 |
| Thino | 使用 `app.vault.append()` 写入日记，类型在此定义 |
| obsidian-developer-docs | API 文档从此包的 TSDoc 注释自动生成 |

---

*研究时间：2026年*
*数据来源：https://github.com/obsidianmd/obsidian-api*

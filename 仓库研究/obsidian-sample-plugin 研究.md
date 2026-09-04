# obsidian-sample-plugin 深度研究

> 仓库：https://github.com/obsidianmd/obsidian-sample-plugin
> Star: 4503 · Fork: 1768 · 许可：0BSD
> 分支：master（非 main）

---

## 一、仓库概览

这是 Obsidian 官方维护的**插件开发模板仓库**，核心价值在于"开箱即用"：clone 后改几行就能跑，构建、测试、发布流程全部配好。

仓库带 GitHub `template` 标记，可直接点「Use this template」一键生成新仓库，无需手动 fork。

---

## 二、目录结构

```
obsidian-sample-plugin/
├── .editorconfig           # 编辑器统一配置（缩进、换行）
├── .gitignore              # 排除 node_modules、main.js、data.json 等
├── .github/workflows/
│   ├── lint.yml            # PR/push 时跑 TypeScript 检查
│   └── release.yml         # 打 tag 后自动构建并创建 GitHub Release
├── manifest.json           # 插件元数据（必交文件）
├── versions.json           # 版本-最小 App 版本映射表
├── package.json            # 依赖与脚本定义
├── tsconfig.json           # TypeScript 编译配置
├── esbuild.config.mjs      # 打包配置（esbuild）
├── version-bump.mjs        # npm run version 时自动更新 manifest/versions
└── src/
    ├── main.ts             # 插件主入口（Plugin 基类）
    └── settings.ts         # 设置界面 + 默认配置
```

---

## 三、核心文件详解

### 3.1 `package.json`

```json
{
  "type": "module",
  "devDependencies": {
    "obsidian": "latest",
    "typescript": "^5.8.3",
    "esbuild": "0.25.5",
    "eslint": "^9.39.4",
    "eslint-plugin-obsidianmd": "^0.4.0",
    "@types/node": "^22.15.17"
  },
  "scripts": {
    "dev": "node esbuild.config.mjs",
    "build": "tsc -noEmit -skipLibCheck && node esbuild.config.mjs production",
    "version": "node version-bump.mjs && git add manifest.json versions.json",
    "lint": "eslint ."
  }
}
```

**关键设计**：
- `"type": "module"`：使用 ES Module，import 语法天然支持
- `obsidian: latest`：从 npm 拉取最新类型定义（需定期 `npm update`）
- `eslint-plugin-obsidianmd`：官方 ESLint 规则，上架前必跑
- `"version"` 脚本是发布流程的核心钩子

---

### 3.2 `esbuild.config.mjs`

```js
external: [
  'obsidian',                          // Obsidian 内置 API，不打包
  'electron',                          // Electron 模块
  '@codemirror/*', '@lezer/*',         // CodeMirror / Lezer（编辑器和语法树）
  ...builtinModules,                   // Node.js 内置模块
],
format: 'cjs',                         // 输出 CommonJS（Obsidian 运行时加载）
sourcemap: prod ? false : 'inline',   // 开发时内联 sourcemap 便于调试
treeShaking: true,
```

**要点**：
- `external` 列表极关键——所有 Obsidian/Electron 模块都不打包，否则体积爆炸且运行时报错
- 输出格式是 `cjs`（不是 mjs），因为 Obsidian 的加载器用 `require()` 加载 `main.js`

---

### 3.3 `manifest.json`

```json
{
  "id": "sample-plugin",
  "name": "Sample Plugin",
  "version": "1.0.0",
  "minAppVersion": "1.0.0",
  "description": "Demonstrates some of the capabilities of the Obsidian API.",
  "author": "Obsidian",
  "authorUrl": "https://obsidian.md",
  "fundingUrl": "https://obsidian.md/pricing",
  "isDesktopOnly": false
}
```

**字段说明**：
| 字段 | 必填 | 说明 |
|------|------|------|
| `id` | ✅ | 插件唯一标识，发布后不可改 |
| `name` | ✅ | 商店显示名称 |
| `version` | ✅ | 语义化版本 |
| `minAppVersion` | ✅ | 最低支持的 Obsidian 版本 |
| `description` | ✅ | 商店摘要（≤80字为佳） |
| `author` / `authorUrl` | ✅ | 作者信息 |
| `isDesktopOnly` | ⬜ | 仅桌面端=false（移动端也支持） |
| `fundingUrl` | ⬜ | 赞助链接 |

**发布时必须同步三处**：`manifest.json` → `versions.json` → Git tag

---

### 3.4 `versions.json`

```json
{
  "1.0.0": "1.0.0"
}
```

格式：`"<插件版本>": "<最小Obsidian版本>"`。作用是让低版本 Obsidian 用户下载兼容的老版本插件，而非收到"版本不兼容"报错。

---

### 3.5 `version-bump.mjs`

发布时执行 `npm version <版本号>` 触发此脚本，自动完成：
1. 读取当前 `package.json` 的版本号
2. 写入 `manifest.json` 的 `version` 字段
3. 追加条目到 `versions.json`
4. `git add` 这两个文件（但暂不 commit）

---

### 3.6 `src/main.ts`（插件入口）

展示四种核心 API 用法：

```typescript
export default class MyPlugin extends Plugin {
  settings!: MyPluginSettings;

  async onload() {
    await this.loadSettings();

    // 1. 侧边栏图标
    this.addRibbonIcon('dice', 'Sample', () => new Notice('This is a notice!'));

    // 2. 状态栏
    const statusBarItemEl = this.addStatusBarItem();
    statusBarItemEl.setText('Status bar text');

    // 3. 全局命令（任意场景可用）
    this.addCommand({ id: 'open-modal-simple', name: 'Open modal', callback: () => {} });

    // 4. 编辑器命令（仅在编辑器焦点下可用）
    this.addCommand({
      id: 'replace-selected',
      name: 'Replace selected content',
      editorCallback: (editor, ctx) => editor.replaceSelection('Sample editor command'),
    });

    // 5. 条件命令（checkCallback）
    this.addCommand({
      id: 'open-modal-complex',
      name: 'Open modal (complex)',
      checkCallback: (checking) => {
        const markdownView = this.app.workspace.getActiveViewOfType(MarkdownView);
        if (markdownView) {
          if (!checking) new SampleModal(this.app).open();
          return true;  // 条件满足时命令才出现在命令面板
        }
        return false;
      },
    });

    // 6. 设置页
    this.addSettingTab(new SampleSettingTab(this.app, this));

    // 7. 全局事件监听
    this.registerEvent(this.app.workspace.on('css-change', () => {}));

    // 8. 周期性任务
    this.registerInterval(setInterval(() => console.log('setInterval'), 5000));
  }

  onunload() { /* 清理逻辑 */ }
}
```

**重要模式**：
- `registerEvent()` / `registerInterval()` — **必须注册**，否则插件卸载后定时器/事件不会自动清理，导致内存泄漏
- `checkCallback` 的两个参数：`checking=true` 只是试探是否可用，`checking=false` 才是真正执行
- `this.app.workspace.getActiveViewOfType(MarkdownView)` — 判断当前视图类型是条件命令的惯用写法

---

### 3.7 `.github/workflows/release.yml`

```yaml
on:
  push:
    tags: ['*']   # 打 tag 才触发

jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v6
      - uses: actions/setup-node@v6
        with:
          node-version: 24
          cache: 'npm'
      - run: npm ci && npm run build
      - name: Check for styles.css
        id: styles
        run: |
          [ -f styles.css ] && echo "exists=true" >> $GITHUB_OUTPUT || echo "exists=false" >> $GITHUB_OUTPUT
      - name: Attest build provenance   # 构建可溯源证明（Supply Chain Security）
        uses: actions/attest@v4
      - name: Create GitHub Release
        run: |
          gh release create "$tag" \
            --draft \
            main.js manifest.json styles.css   # 产物打包为 Release Asset
```

**发布流程**：
1. `git tag v1.0.1 && git push origin v1.0.1`
2. CI 自动构建，生成 `main.js` + `manifest.json`
3. 创建 Draft Release，产物作为 Asset 上传
4. 人工 Review Draft Release → Publish

---

## 四、完整开发工作流

```
1. Use this Template → 生成自己的仓库
2. git clone → cd 到 .obsidian/plugins/<插件名>/
3. npm i
4. npm run dev   （持续监听，修改 src/*.ts 自动重新打包）
5. Obsidian → 开发者模式开启 → 加载本地插件 → 选择本目录
6. 开发调试中：反复 4→5
7. npm run lint  确认无 ESLint 报错
8. npm version 1.0.1   （自动更新 manifest.json + versions.json）
9. git add . && git commit
10. git tag v1.0.1 && git push --tags   （触发 Release workflow）
11. 去 GitHub Release 里 publish draft
12. 向 obsidianmd/obsidian-releases 提 PR 上架社区插件商店
```

---

## 五、与已有研究插件的关联

| 已有插件 | 关联点 |
|---------|--------|
| **Custom Attachment Location** | 用 Token 动态构建路径，需了解 `this.app.vault` 的 `getFiles()`/`getAbstractFileByPath()` API |
| **Thino** | 日记插入逻辑涉及 `app.vault.append()`、`MarkdownView` 操作，对应 sample-plugin 的 editorCallback 模式 |
| **Canvas 类插件** | Canvas 操作涉及 `app.workspace.getActiveViewOfType(CanvasView)`，sample-plugin 有类似的条件命令写法可参考 |
| **Backlink Cache** | 实现缓存需理解 Obsidian 的 `CachedMetadata` 和 `getBacklinksForFile()`，属于进阶 API |
| **Claudian Plus** | 多 provider 架构可参考 sample-plugin 的设置 tab 扩展模式 |

---

## 六、注意事项与常见坑

1. **`main.js` 不要提交到 Git**：`.gitignore` 已排除，产物只应存在于 GitHub Release Asset
2. **`isDesktopOnly` 默认 false**：如果你的插件用了 Electron 专属 API（如 `require('child_process')`），必须设为 `true`
3. **`pluginId` 一旦发布不可改**：`manifest.json` 里的 `id` 字段是插件的永久身份证
4. **`minAppVersion` 设置过低会导致审核被拒**：建议与实际支持的最低版本一致
5. **`registerEvent` 忘注册 = 内存泄漏**：所有 `on()` 事件和 `setInterval` 都必须用 `register*` 包装
6. **ESLint 规则来自 `eslint-plugin-obsidianmd`**：上架前跑 `npm run lint` 是硬性要求，能避开大部分审核问题

---

## 七、官方参考文档

- 插件开发入门：https://docs.obsidian.md/Plugins/Getting+started/Develop+community+plugins
- 发布流程：https://docs.obsidian.md/Plugins/Releasing+plugins
- API 参考（TypeScript 类型）：`obsidian` npm 包（在 devDependencies 中）
- 开发者文档源码：https://github.com/obsidianmd/obsidian-developer-docs
- 插件上架 PR：https://github.com/obsidianmd/obsidian-releases

---

*研究时间：2026年*
*最后更新：2026年*

# eslint-plugin (obsidianmd) 研究

> 仓库：https://github.com/obsidianmd/eslint-plugin
> Star: 110 · Fork: 25 · TypeScript · MIT
> 包名：`eslint-plugin-obsidianmd`
> 版本：0.4.2
> 作者：Dynalist Inc.

---

## 一、定位

用 ESLint 规则检查插件代码是否符合 Obsidian 官方开发者规范。

**核心价值**：上架审核前跑一遍，能避开大部分返工。110 Star 不高，但用途专一，是插件发布的"质量门禁"。

---

## 二、安装与配置

```bash
npm install eslint eslint-plugin-obsidianmd --save-dev
```

```js
// eslint.config.mjs
import { defineConfig } from "eslint/config";
import obsidianmd from "eslint-plugin-obsidianmd";

export default defineConfig([
  ...obsidianmd.configs.recommended,
  {
    languageOptions: {
      parserOptions: {
        projectService: {
          allowDefaultProject: ["eslint.config.*"],
        },
      },
    },
  },
]);
```

```json
// package.json
{
  "scripts": { "lint": "eslint ." }
}
```

---

## 三、规则概览

规则列表由 README 自动生成，涵盖以下类别：

### 3.1 命名规范
- `obsidianmd/sample-names` — 强制 sample plugin 使用特定类名/文件名（如 `MyPlugin`、`SampleSettingTab`）

### 3.2 安全规则
- 继承自 `eslint-plugin-security`：禁止 `eval()`、动态 `require()` 等
- 继承自 `eslint-plugin-no-unsanitized`：防止 XSS

### 3.3 API 使用规范
- 内置 `obsidian: 1.12.3` 类型定义，规则直接引用 API 类型做静态检查
- 检查事件注册方式、Modal 用法等是否符合官方最佳实践

---

## 四、关键设计

### 4.1 typescript-eslint ProjectService
使用 `projectService`（v8 新特性）做类型感知检查，比传统 `parserOptions.project` 更快更准确。

### 4.2 内置 obsidian 类型
```json
"obsidian": "1.12.3"
```
插件作者不需要在 devDependencies 中重复声明 `obsidian`，eslint-plugin 已内置。

### 4.3 与 sample-plugin 的集成
`obsidian-sample-plugin` 模板已预装此插件，`npm run lint` 一键完成全部检查。

---

## 五、与已有研究的联动

| 已研究仓库 | 联动点 |
|-----------|--------|
| obsidian-sample-plugin | sample-plugin 预装此插件，`npm run lint` 直接可用 |
| obsidian-api | 规则依赖 `obsidian: 1.12.3` 类型定义做静态分析 |
| obsidian-developer-docs | 文档中会引用 lint 规则说明规范依据 |
| obsidian-importer | importer 自身也用此插件做代码检查（从其 package.json 可见） |

---

## 六、开发建议

1. **开发阶段**：配合编辑器 ESLint 插件实时报错，边写边检查
2. **提交前**：必跑 `npm run lint`，零 warning 才能提 PR 上架
3. **忽略误报**：用 `// eslint-disable-next-line obsidianmd/some-rule` 单行豁免，不要整个关闭规则
4. **自定义配置**：在 `eslint.config.mjs` 中 override 特定规则，不要 fork 此仓库修改规则本身

---

*研究时间：2026年*
*数据来源：https://github.com/obsidianmd/eslint-plugin*

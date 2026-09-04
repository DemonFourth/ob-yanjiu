# eslint-plugin（eslint-plugin-obsidianmd）研究

> 仓库：https://github.com/obsidianmd/eslint-plugin
> 正式名称：eslint-plugin-obsidianmd
> Star: 110 · Fork: 25 · TypeScript · MIT
> 版本：0.4.2
> 作者：Dynalist Inc.

---

## 一、定位

用 ESLint 规则检查插件代码是否符合 Obsidian 官方开发者规范。

上架审核前跑一遍，能避开大部分格式/安全/规范问题，省去多轮来回。

---

## 二、安装与配置

```bash
npm i eslint --save-dev
npm install eslint-plugin-obsidianmd --save-dev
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

```bash
npm run lint
```

---

## 三、技术特点

### 类型感知检查

使用 `typescript-eslint` 的 `projectService`（v8 新特性），在做 lint 时同时加载 TypeScript 类型信息，可以检查：
- 是否调用了不存在的 API 方法
- 是否正确使用了 `Plugin` 基类的方法
- `registerEvent()` 是否正确包装了事件

### 内置安全规则

同时启用了：
- `eslint-plugin-security` — 防止 `eval()`、`require()` 不安全路径
- `eslint-plugin-no-unsanitized` — 防止 XSS（DOM 注入）

### 内置 Obsidian 类型

规则直接引用 `obsidian: 1.12.3` 的类型定义，不需要额外安装。

---

## 四、已知规则（部分）

| 规则名 | 说明 |
|--------|------|
| `obsidianmd/sample-names` | 强制 sample plugin 的类名/文件命名规范 |
| （安全类） | 禁止 `eval()`、不安全的 `require()` 调用 |
| （类型类） | 类型感知检查，如正确调用 Plugin API |

完整规则列表在 README 自动生成部分（随版本更新）。

---

## 五、与已有研究的联动

| 已研究仓库 | 联动点 |
|-----------|--------|
| obsidian-sample-plugin | sample-plugin 的 `package.json` 已预装此插件，`npm run lint` 一键检查 |
| obsidian-api | 内置 `obsidian: 1.12.3` 类型，规则依赖此包做类型检查 |
| obsidian-importer | 由 Dynalist 贡献，与 headless 同源 |
| obsidian-headless | 同作者（Dynalist），技术风格一致 |

---

## 六、上架前的 Checklist

```bash
# 1. 类型检查
npm run build        # tsc -noEmit -skipLibCheck

# 2. 规范检查
npm run lint         # eslint-plugin-obsidianmd

# 3. 两者都通过后，再 npm version + git tag
```

---

*研究时间：2026年*
*数据来源：https://github.com/obsidianmd/eslint-plugin*

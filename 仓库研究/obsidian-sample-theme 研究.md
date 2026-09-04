# obsidian-sample-theme 研究

> 仓库：https://github.com/obsidianmd/obsidian-sample-theme
> Star: 257 · Fork: 94 · JavaScript · 0BSD
> 分支：master

---

## 一、定位

主题开发模板，与 `obsidian-sample-plugin` 完全对称。

主题比插件简单得多——没有业务逻辑，只有一个 CSS 文件和一个 manifest.json。

---

## 二、仓库结构

```
obsidian-sample-theme/
├── manifest.json                     # 主题元数据
├── theme.css                         # 全部样式（单文件）
├── stylelint.config.js               # CSS 规范检查
├── .github/workflows/release.yml     # 打 tag → Draft Release
└── README.md                         # 开发规范说明
```

---

## 三、manifest.json 字段（对比插件）

```json
{
  "name": "Sample Theme",
  "version": "1.0.0",
  "minAppVersion": "1.10.6",
  "author": "Obsidian",
  "authorUrl": "https://obsidian.md"
}
```

**与插件 manifest.json 的差异**：

| 字段 | 插件 | 主题 |
|------|------|------|
| `id` | ✅ 必填，唯一标识 | ❌ 不存在 |
| `description` | ✅ 必填 | ❌ 不存在 |
| `authorUrl` | ⬜ 可选 | ✅ 存在 |
| `fundingUrl` | ⬜ 可选 | ❌ 不存在 |
| `isDesktopOnly` | ⬜ 可选 | ❌ 不存在（主题全平台） |
| `minAppVersion` | ✅ 必填 | ✅ 必填 |

主题不需要 `id`，因为 Obsidian 主题商店按文件名+作者名识别，不靠唯一 ID。

---

## 四、CSS 编写规范（来自 README）

### 允许
- 使用 CSS 变量：`var(--radius-s)`、`var(--font-interface)`、`var(--text-normal)`
- 自定义变量：`:root { --my-custom: #fff; }`
- `:root` 和 `[data-theme="dark"]` 双主题支持

### 禁止
- `!important`（破坏主题系统层叠）
- CDN 链接引用外部资源（必须本地化）
- 覆盖 Obsidian 核心变量（除非有意为之）

### 推荐使用官方 CSS 变量

Obsidian 内置了大量语义化变量，直接复用而非硬编码颜色：

```css
/* ✅ 正确 */
.card {
  background: var(--background-secondary);
  border-radius: var(--radius-s);
  color: var(--text-muted);
}

/* ❌ 错误 */
.card {
  background: #1a1a1a;
  border-radius: 4px;
  color: #888;
}
```

---

## 五、发布流程

```bash
git tag v1.0.0
git push origin v1.0.0
# CI 自动创建 Draft Release，上传：
#   - manifest.json
#   - theme.css
```

人工去 GitHub Release 页面 publish draft 即可上架主题商店。

---

## 六、与已有研究的联动

| 已研究仓库/插件 | 联动点 |
|----------------|--------|
| obsidian-sample-plugin | 完全对称的模板结构，一个管插件一个管主题 |
| obsidian-translations | 主题命名/描述可贡献翻译 |
| obsidian-help | 主题开发指南写在这里 |
| obsidian-releases | 主题上架同样走 PR 到 releases 仓库 |

---

## 七、开发建议

1. 用 `Use this Template` 生成自己的主题仓库，不要 fork（避免带上样本内容）
2. 先用 `stylelint-config-obsidianmd` 检查一遍再提交
3. 双主题测试：分别切换 Light/Dark 模式，确保所有变量都有对应值
4. `minAppVersion` 设为你实际测试通过的最低版本，不要设太低

---

*研究时间：2026年*
*数据来源：https://github.com/obsidianmd/obsidian-sample-theme*

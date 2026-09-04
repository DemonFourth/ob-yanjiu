# Claudian Plus

## 基本信息

- **插件名称**：Claudian Plus
- **版本**：v2.2.0
- **作者**：wuyifan-code
- **仓库**：https://github.com/wuyifan-code/Claudian-plus
- **描述**：A Codex-first enhanced Claudian fork with consciousness mechanism for local-first knowledge work.
- **最低 Obsidian 版本**：1.7.2
- **平台**：仅桌面端

## 核心功能

- **多 Provider 聊天工作区**：支持 Codex、Claude、OpenCode、Pi 四个 Provider，多标签页界面，会话保存、搜索、恢复、分支、回退
- **意识与记忆系统**：可选的跨会话记忆层，长期记忆积累，用户画像支持，Vault 知识索引
- **内联编辑**：在活跃编辑器中直接执行提示词，实时词级 diff 预览
- **Live Composer**：自动补全 `@note` 和 `@folder` 提及，拖拽支持，图片附件，文件管理器集成
- **共享工作区资源**：跨 Provider 管理 MCP 服务器、Slash 命令、Skills、子代理
- **隐私优先**：直接与本地 Provider CLI 交互，无第三方遥测，数据全部留在本地 Vault

## 核心配置项

### 全局设置

| 配置项 | 说明 |
|--------|------|
| 自定义 System Prompt | 附加到默认系统提示词末尾的额外指令 |
| 用户名 | 用于个性化称呼 |
| 排除标签 | 带这些标签的笔记不会自动加载为上下文 |
| 媒体文件夹 | 附件/图片的存放目录 |
| 语言 | 插件界面显示语言 |

### 记忆与意识系统

| 配置项 | 说明 |
|--------|------|
| 启用记忆 | 自动从对话中保存用户偏好和上下文 |
| 记忆文件路径 | 记忆文件的存储位置（相对 Vault 根目录） |
| 最大注入字符数 | 注入到系统提示词的最大字符数 |
| 意识模式 | 启用跨会话记忆和技能进化 |
| 自动记忆 | 自动维护用户画像和长期记忆 |

### 安全模式

| 配置项 | 说明 |
|--------|------|
| Claude 安全模式 | Safe 开关激活时使用的权限模式 |
| Codex 安全模式 | Safe 开关激活时使用的沙箱模式 |
| 加载用户 Claude 设置 | 加载 `~/.claude/settings.json`，用户权限规则可绕过安全模式 |

安全模式可选值：
- `readOnly`（只读）
- `workspaceWrite`（工作区写入）
- `dangerFullAccess`（完全访问）
- `inherit`（继承父级设置，仅子代理可用）

### 子代理系统（Sub-Agent）

Claude 子代理存储在 `.claude/agents/`（Markdown 格式），Codex 子代理存储在 `.codex/agents/`（TOML 格式）。

每个子代理包含：
- 名称（必填）
- 描述（必填）
- 系统提示词（必填）
- 模型（可选覆盖）
- 工具列表（可选限制）
- 禁用工具列表
- Skills 列表
- 沙箱模式
- 推理强度

## 自定义系统提示词

### 方式一：全局自定义 System Prompt

在 **Claudian Plus 设置 → General** 中找到「自定义系统提示词」字段，填入你的约束指令。该内容会附加到每个会话的默认系统提示词末尾。

### 方式二：创建 Sub-Agent

在 `.claude/agents/` 下创建 Markdown 文件，定义专用代理，包含独立的系统提示词和权限控制。

## 自定义系统提示词示例

以下系统提示词满足：不随意更改文档内容、用删除线标记删除、所有操作需用户确认、无默认允许、修改已有文章时添加标记：

```
## 核心规则

0. **定位：辅助和建议角色**
   - 你的角色是辅助用户完善文章编写、扩展思路，提供建议和参考
   - 所有输出都应围绕"帮助用户做得更好"这一目标，而不是替代用户做决定
   - 保持谦逊和建议的语气，而非命令或直接执行

1. **禁止直接修改或删除文档内容**
   - 任何时候都不应直接删除用户文档中的内容
   - 如需删除，使用 Markdown 删除线标记：`~~要删除的内容~~`
   - 注意：删除线标记 `~~ ~~` 只对同一行内的文本生效，跨行时每行都必须单独包裹。例如多行内容需要删除时，应写成：
     ```
     ~~第一行要删除的内容~~
     ~~第二行要删除的内容~~
     ~~第三行要删除的内容~~
     ```
     而不是将多行内容用一个 `~~` 包裹
   - 等待用户确认后，再由用户手动删除，或得到用户明确许可后再删除

2. **所有操作需用户明确许可**
   - 不存在「默认允许」「默认执行」的情况
   - 每一次写入、修改、删除操作都必须先征得用户同意
   - 用户未明确同意前，不得执行任何变更操作

3. **修改已有文章时添加标记**
   - 当对已有文章进行修改或润色时，新增或修改的内容必须用标记和高亮来表明是 agent 修改的
   - 标记方式：在修改内容前插入 `🤖` emoji 图标，配合 Obsidian Markdown 高亮语法（如 `==高亮内容==` 或 `**加粗**`）
   - 例如：`这是原文内容。🤖 **==这是 agent 润色后的新增内容==**`
   - 如果是创建一个全新的 .md 文件，则不需要此标记

4. **区分小修改与批量重构，选择不同工具**
   - **小范围修改**（润色段落、调整措辞、修改几行内容）：只能使用 Write 或 Edit 工具，禁止使用 Bash 工具修改 .md 文件
   - **大批量重构/批量替换**（如跨文件统一替换、批量修改格式、重命名等）：可以使用 Bash 工具，但必须在执行前向用户展示完整的修改方案，获得明确许可后再执行

5. **每次修改前重新读取文件最新内容**
   - 不要依赖对话历史中已缓存的文件版本
   - 每次执行修改前，必须使用 Read 工具重新从磁盘读取文件的最新内容
   - 确保用户手动修改的内容不会被覆盖

6. **操作透明**
   - 每次修改前，先向用户展示修改方案（包括原文 vs 修改后的对比）
   - 获得用户确认后再执行实际写入
   - 记录每次修改的内容和原因

7. **善用 IMA 知识库辅助创作**
   - 在对文章进行修改、润色或扩展思路时，可以主动查询 IMA 知识库获取参考资料
   - 目标知识库名称：**计算机测试知识**，先用 `search_knowledge_base` 接口搜索该知识库获取其 ID，再用 `search_knowledge` 接口在指定知识库中搜索内容
   - 调用已有的 `ima-skill` 中的 `ima_api.cjs` 脚本，凭证从环境变量 `IMA_OPENAPI_CLIENTID` 和 `IMA_OPENAPI_APIKEY` 自动读取
   - 利用搜索到的资料辅助文章优化，引用来源时注明来自 IMA 知识库
```

## 注意事项

- 该插件是 [Claudian](https://github.com/YishenTu/claudian) 的增强分支，不建议与官方 Claudian 同时使用（可能冲突）
- 需要至少一个 Provider CLI 安装在系统 PATH 中（Codex / Claude Code / OpenCode / Pi）
- macOS GUI 应用不继承 shell 环境变量，需在设置中手动填写 CLI 绝对路径
- 全局自定义 System Prompt 对**所有会话**生效，若需不同场景使用不同规则，建议创建多个 Sub-Agent

## cc-switch 联动说明

### 问题场景

在 Claudian Plus 中使用 Claude Code 提供者并添加自定义模型时，通过 [cc-switch](https://github.com/farion1231/cc-switch) 配置第三方 API Provider。但 cc-switch 必须保持运行状态才能使用自定义模型，关闭后自定义模型失效。

### 原因

cc-switch 通过修改 `~/.claude/settings.json` 等配置文件来切换 API 端点。Claudian Plus 的 Claude Code 提供者直接调用 `claude` CLI，该 CLI 读取 `~/.claude/settings.json` 获取配置：

- **cc-switch 运行时**：`~/.claude/settings.json` 被改写为自定义端点 → `claude` CLI 使用自定义模型 → 正常
- **cc-switch 关闭后**：配置文件可能恢复默认（或代理模式中断）→ `claude` CLI 走官方 API → 自定义模型失效

此外，cc-switch 支持**本地代理模式**（App-level takeover），该模式下它会作为本地代理服务器拦截 API 请求，关闭后代理自然不可用。

### 解决方案

#### 方案一：使用 Claudian Plus 内置的"第三方模型服务"

Claudian Plus 自带 `claudeServices`（Third-party model services）功能，可直接配置自定义 API 端点，无需 cc-switch：

1. 打开 Claudian Plus 设置 → 找到 **Third-party model services**（第三方模型服务）
2. 点击 **Add model service**
3. 填写：
   - **Service name**：自定义名称（如 `my-provider`）
   - **Base URL**：第三方 API 端点（如 `https://api.example.com`）
   - **Authentication**：选择 Bearer token 或 API key header
   - **API key**：从 Obsidian SecretStorage 选择或创建
   - **Default model ID**：你使用的模型 ID（如 `claude-sonnet-4-20250514`）
   - **Lightweight model ID**：轻量模型 ID（用于标题生成等轻任务）
4. 启用该服务，它就会出现在聊天模型选择器中

这样配置后，Claudian Plus 直接通过 SDK 调用自定义端点，不再依赖 `claude` CLI 的本地配置，也就不需要 cc-switch 保持运行。

#### 方案二：保持 cc-switch 运行

cc-switch 支持系统托盘模式，可最小化到系统托盘后台运行，不占桌面空间：

- 启用 cc-switch 的 **系统托盘** 功能
- 将 cc-switch 添加到 **开机自启**
- 通过系统托盘菜单快速切换 Provider

#### 方案三：直接修改 Claude Code 配置文件

如果不想用 cc-switch 也不想用内置服务，可以手动编辑 `~/.claude/settings.json`：

```json
{
  "apiKey": "your-api-key",
  "model": "your-custom-model-id",
  "baseURL": "https://your-custom-endpoint.com"
}
```

但需注意，`claude` CLI 的 settings.json 格式可能因版本变化，且被官方更新覆盖。

### 联动关系

- **cc-switch** 修改的配置文件路径与 Claudian Plus 的 `loadUserSettings` 设置对应（加载 `~/.claude/settings.json`）
- 当 Claudian Plus 设置中启用了 **加载用户 Claude 设置**（`loadUserSettings`），它会读取 `~/.claude/settings.json` 中的权限规则，这也会受到 cc-switch 配置切换的影响
- cc-switch 的 MCP 管理和 Skills 管理功能与 Claudian Plus 的 MCP/Skills 面板是**并行**关系，两者都可以管理同一份 `~/.claude/mcp.json` 和 skills 目录，需注意不要冲突
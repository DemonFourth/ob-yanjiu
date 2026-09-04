# obsidian-headless 研究

> 仓库：https://github.com/obsidianmd/obsidian-headless
> Star: 225 · Fork: 24 · Node.js ≥22
> 创建时间：2026年2月
> 作者：Dynalist Inc.（合作伙伴贡献，非 Obsidian 官方直接开发）

---

## 一、定位

Obsidian Sync 和 Obsidian Publish 的**命令行无头客户端**。不装 Obsidian 桌面端，直接用命令行同步整个 Vault。

填补了自动化/服务器/CI 场景的空白——之前这些场景只能用第三方工具（如 obsidian-sync-cli）绕路实现。

---

## 二、包结构

```json
{
  "main": "cli.js",
  "bin": { "ob": "cli.js" },
  "dependencies": {
    "better-sqlite3": "12.11.1",   ← 本地 SQLite 存储 token/状态
    "commander": "14.0.3"           ← CLI 参数解析
  }
}
```

**设计特点**：
- 纯 Node.js，不依赖 Electron（所以体积小、可部署到服务器）
- `better-sqlite3` 本地存储认证信息和同步状态，无需每次登录
- `ob` 是二进制命令名，可用 `ob sync` 等方式调用

---

## 三、命令清单

```bash
ob login                      # 交互式登录（支持 2FA）
ob logout                     # 清除本地 token
ob sync-list-remote [--json]  # 列出云端所有 vault
ob sync-list-local [--json]   # 列出本地已配置的 vault
ob sync-setup --vault "Name"  # 配置本地 vault 与云端的绑定
ob sync                       # 执行一次双向同步
ob sync --continuous          # 持续监听文件变更并实时同步
ob publish                    # 发布到 Obsidian Publish
ob publish --watch            # 持续监听变更并实时发布
```

**关键标志**：
- `--json`：所有列出命令都支持 JSON 输出，方便脚本调用
- `--continuous` / `--watch`：文件 watcher 模式，类似 `tail -f`

---

## 四、典型使用场景

### 4.1 服务器定时备份
```bash
# crontab 每小时同步一次
0 * * * * ob sync --vault "my-vault" --json > /var/log/obsidian-sync.log
```

### 4.2 CI/CD 环境
```yaml
# GitHub Actions 示例
- run: ob login --token ${{ secrets.OBSIDIAN_TOKEN }}
- run: ob sync-setup --vault "wiki"
- run: ob sync
```

### 4.3 持续同步守护进程
```bash
# 后台运行，文件变更自动同步
nohup ob sync --continuous --vault "wiki" &
```

---

## 五、与已有研究的联动

| 已研究仓库/插件 | 联动点 |
|----------------|--------|
| obsidian-importer | 搬家完成后，用 headless 定时同步回云端 |
| Custom Attachment Location | 服务器端路径可能与本地不同，需规划附件同步策略 |
| obsidian-releases | headless 不经过 releases，是直接访问 Sync API |
| obsidian-sample-plugin | 插件开发时不涉及 headless，但发布后可用于自动化测试 |
| knap | 无直接关联，但 headless 的脚本化能力可与 knap 模板结合实现自动化笔记生成 |

---

## 六、注意事项

1. **仅支持 Sync 和 Publish**，不支持社区插件市场或本地文件操作
2. **需要 Obsidian Sync 付费账户**才能使用
3. **首次使用需手动 `ob login`**，之后 token 存在本地 SQLite
4. **`--continuous` 模式不是持久守护进程**，终端关闭即停止；服务器部署建议用 systemd 或 PM2 包装
5. **多 vault 管理**：用 `sync-setup --vault "Name"` 注册多个 vault，每个独立同步

---

## 七、信号解读

- 作者 Dynalist（笔记软件）贡献给 Obsidian 生态，说明 Obsidian Sync 的 API 已足够稳定，值得第三方投入
- 2026年2月新建，是官方较新的基础设施，后续可能增加更多命令（如导出、搜索等）
- 与 `obsidian-maps`（2025年9月）一样，是 Obsidian 扩展专业用户场景的信号

---

*研究时间：2026年*
*数据来源：https://github.com/obsidianmd/obsidian-headless*

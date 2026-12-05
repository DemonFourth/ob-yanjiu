# Obsidian Git（Git 同步/备份插件）

- **插件名称**: Git（社区市场显示名；常称 Obsidian Git）
- **插件 ID**: `obsidian-git`
- **作者**: Vinzent03（manifest 作者字段为 `Vinzent`；原作者 denolehov，2021-03 起由 Vinzent03 维护）
- **仓库**: https://github.com/Vinzent03/obsidian-git
- **许可证**: MIT
- **版本**: **2.44.0**（GitHub Releases 显示 11-23 发布，按当前时间应为 2026-11-23；最新 release）
- **最低 Obsidian**: **1.13.0**；`isDesktopOnly: false`（桌面 + 移动）
- **社区市场**: 已收录，约 3.5M 下载、156 个 release；健康度 **Excellent**，Review **Caution**（社区 scorecard 对 shell 执行、直接文件系统访问报警）
- **研究日期**: 2026-12-05
- **本机环境**: Obsidian 1.15.0；Git 2.53.0.windows.1；Git Credential Manager 2.7.0；git-lfs 3.7.1；全局 `credential.helper = wincred`（文档建议 `manager`）
- **本机安装**: 未安装；本文基于官方仓库、官方文档站、社区市场页与本机只读命令实测

## 一句话结论

它把整个 vault 变成 Git 仓库，按设定定时执行 **commit → pull → push**，把笔记备份到 GitHub/GitLab 等远程仓库，并提供提交历史、差异、冲突解决界面。

适合：**Windows 桌面为主、想用 Git 做版本历史和异地备份、能接受偶尔手工处理冲突**。

不适合：**完全不想碰 Git、手机多端高频写作、需要端到端加密**。这些场景官方 Obsidian Sync 更省心。

## 工作原理

| 平台 | 实现 | 说明 |
|---|---|---|
| 桌面 | 本机 `git` 二进制 + `simple-git` | 需要系统安装 Git，官方要求 **Git ≥ 2.29**；默认 Windows 路径 `C:\Program Files\Git\cmd\git.exe` |
| 移动 | `isomorphic-git`（纯 JS） | 不依赖系统 Git；限制较多：无 SSH、无 rebase、无 submodule、无 symlink、无文件权限位 |

- 自动流程的默认动作是 **commit-and-sync**：暂存全部改动 → commit → pull → push。是否 push、是否 pull 可在设置里单独关。
- 自动触发有三种：固定间隔、停止编辑后触发、以最后一次 commit 为计时基准。
- 间隔跨 Obsidian 会话累计：设 15 分钟，关掉 Obsidian 再开，会在启动后补跑一次。
- 入口：状态栏、Source Control 视图、History 视图、Diff 视图、编辑器内 hunk/冲突按钮、命令面板。

## 安装（Windows）

1. Obsidian → 设置 → 社区插件 → 浏览 → 搜索 **`Git`**（不是 “Obsidian Git”）→ 安装 → 关闭受限模式 → 启用。
2. 安装 Git for Windows 官方版（全默认即可）；**只装 GitHub Desktop 不够**。
3. 确认 Git Credential Manager 生效：

```bash
git --version
git config --global credential.helper
```

文档要求输出 **`manager`**。本机当前是 **`wincred`**，按文档建议改为：

```bash
git config --global credential.helper manager
```

> `wincred` 也能用，但首次 push 可能不弹浏览器授权，只能手工输 PAT；`manager` 的体验更稳。

4. 插件找不到 Git 时，在 **Advanced → Custom Git binary path** 填 `C:\Program Files\Git\cmd\git.exe`，或用 `Additional PATH environment variable paths` 补路径。

## 首次配置的两条路径

### A. 已有本地 Git 仓库（你的知识库属于这种）

不要执行 `Initialize a new repo`，也不要把远程删掉重建。直接：

1. 确认仓库状态：

```bash
git -C "C:/Users/28050050/Desktop/1/知识库" remote -v
git -C "C:/Users/28050050/Desktop/1/知识库" status -sb
```

2. 安装并启用插件。
3. 在插件设置里确认仓库根目录是 vault 根（`Repository folder within the vault` 留空）。
4. 先手动执行一次 `Commit-and-sync`，触发 GCM 登录；或先在终端 `git push` 验证凭据。
5. 验证成功后再开自动间隔。

### B. 从零新建或从远程克隆

- **新建**：`Initialize a new repo` → 写 `.gitignore` → `Commit all changes with specific message` → `Edit remotes` 设 `origin` → `Push`。**远程必须是空仓库**，否则改走 clone。
- **克隆**：`Clone an existing remote repo` 只能 clone 到新文件夹。可把含 `.git` 的内容移到 vault 根，或直接把 clone 出来的文件夹当 vault 打开；也可在终端 `git clone` 后用 Obsidian 打开该目录。
- 如果 vault 放在 iCloud 等同步盘，`.git` 会被一起同步，可能拖慢手机启动；可把仓库放在 vault 上层，或用 `gitDir` 把 `.git` 外置。

## 认证与 token 放哪

| 场景 | 推荐 | token 位置 |
|---|---|---|
| Windows 桌面 | HTTPS + Git Credential Manager | Windows 凭据管理器，**不进 vault** |
| 移动端 | HTTPS + GitHub PAT | Obsidian Secret Storage；设置里只存 secret id |

- 私有仓库不必把 token 写进任何文件；桌面交给 GCM。
- 移动端 PAT 最小权限：`Read access to metadata` + `Read and Write access to contents and commit status`。
- **不要把 token 写进 `Additional environment variables`**；那是明文。
- 真正的间接泄露风险是 `.obsidian/plugins/*/data.json`：其它插件的 API key 会跟着仓库走。私有库 + 首次提交前写好 `.gitignore`。

## 日常命令

| 命令（命令面板原文） | 用途 |
|---|---|
| `Commit-and-sync` | 暂存全部 → commit → pull → push；日常主力 |
| `Commit` | 有暂存就只提交暂存；没暂存时受 `Stage all changes when nothing is staged` 影响 |
| `Commit all changes` | 暂存并提交全部 |
| `Commit with specific message` | 指定提交信息 |
| `Push` / `Pull` / `Fetch` | 手动远程操作 |
| `Open source control view` | 暂存、丢弃单文件、diff、提交、push/pull |
| `Open history view` | 类似 `git log`，可展开看文件与 diff |
| `Open diff view` | 并排/统一 diff，可逐 hunk stage/reset |
| `Pause/Resume automatic routines` | 临时暂停自动流程 |
| `Edit .gitignore` | 在 Obsidian 内编辑忽略规则 |
| `Initialize a new repo` | 仅新仓库使用；已有仓库不要点 |
| `Edit remotes` | 增改远程地址 |

> README 与源码有两处命令名不一致：README 写 `Commit-and-sync and close` / `Discard all changes`，源码实际是 `Commit-and-sync and then close Obsidian` / `CAUTION: Discard all changes`。以命令面板实际显示为准。

## 关键设置与推荐值

设置页分为 **Automatic / Commit / Sync / Editor / Views / Interface / Identity / Advanced**。默认几乎全部“不自动”，必须自己开。

| 设置（界面原文） | 默认 | 推荐（Windows 单人多设备私有库） |
|---|---|---|
| `Auto commit-and-sync interval (minutes)` | `0`（禁用） | `10` 或 `15` |
| `Auto commit-and-sync after stopping file edits` | 关 | 可选；开了更不易打断输入 |
| `Start the automatic commit-and-sync timer from the latest commit` | 关 | 可不开；手动提交后想重置计时再开 |
| `Auto push interval (minutes)` | `0` | `0`，交给 commit-and-sync |
| `Auto pull interval (minutes)` | `0` | `0`，有 `Pull on startup` 已够 |
| `Pull on startup` | **关** | **开** |
| `Push on commit-and-sync` | **开** | 保持开 |
| `Pull on commit-and-sync` | **开** | 保持开 |
| `Merge strategy` | `Merge` | 保持 `Merge`，多设备最稳 |
| `Auto-stash changes when rebasing` | `Enabled` | 用 Rebase 时保持开 |
| `Merge strategy on conflicts` | `None (Git default)` | 先保持默认，手工处理冲突 |
| `Commit message on auto commit-and-sync` | `vault backup: {{date}}` | 可改 `vault backup: {{date}} ({{hostname}})` 区分设备 |
| `Stage all changes when nothing is staged` | 开 | 保持开 |
| `Limit file operations to the vault` | 关 | 可保持关；仓库只在 vault 内时开也无妨 |
| `Update submodules` | 关 | 不用 submodule 就关 |
| `Git inactivity timeout (seconds)` | `120` | 保持默认 |
| `Disable on this device` | 关 | 只读/不参与备份的第二台设备可开；**该项不同步** |

> `Auto commit-and-sync interval` 这个名称是默认模式下的界面文案；勾选 `Use separate commit and push intervals` 后会变成 `Auto commit interval`。`Auto commit-and-sync after stopping file edits`、`Start the automatic ... timer` 同理。

推荐组合：

```text
Automatic:
  Auto commit-and-sync interval (minutes) = 15
  Auto commit-and-sync after stopping file edits = 开
  Auto push interval = 0
  Auto pull interval = 0

Sync:
  Pull on startup = 开
  Push on commit-and-sync = 开
  Pull on commit-and-sync = 开
  Merge strategy = Merge

Interface:
  Show notifications when nothing changed = 关
```

## 验证配置是否成功

1. 状态栏显示 `Last Commit: … ago` 和未推送数量；没有显示 `Git is not ready`。
2. `Open source control view` 能看到刚改的文件。
3. 执行一次 `Commit-and-sync`，GitHub 网页出现新 commit；终端 `git log --oneline -3` 一致。
4. 把间隔临时设为 `1` 分钟，改一个字，等 1–2 分钟看是否自动产生 commit；**验证完改回 15**。
5. 第二台设备 clone 后打开 Obsidian，应自动执行 `Pull`。

## 冲突与失败

- pull/merge 冲突时，插件抛 `GitConflictError`，push 被挡；状态栏出现冲突图标，Source Control 列出冲突文件及剩余冲突块数。
- 编辑器内可选择 **Keep ours / Keep theirs / Keep both**；解决完在 Source Control 点 `+` 标记 resolved，再 commit 完成 merge。
- rebase 冲突插件不做完整收尾，需要到终端继续或中止。
- 自动流程遇到 `merge in progress` 会跳过，不会自动丢改动，但会停住，直到手工处理。
- 多设备不要同时改同一篇；离开一台设备前先 `Commit-and-sync`，另一台开机先 Pull。

### 应排除的文件

```gitignore
.obsidian/workspace.json
.obsidian/workspace-mobile.json
.obsidian/cache
.trash/
.DS_Store
```

如果不想同步插件配置，再加 `.obsidian/plugins` 或 `.obsidian/plugins/*/data.json`。已经提交过的文件再加 ignore 无效，需要：

```bash
git rm --cached <file>
git commit -m "stop tracking <file>"
```

### 大文件、附件与 LFS

- 插件没有独立的 LFS 开关；依赖系统 `git-lfs`。Windows 随 Git 自带，通常无需配置。
- vault 里尽量只放 Markdown 和小图；视频、大 PDF、超大绘图走 LFS 或直接忽略。
- Git 历史一旦提交大文件，普通删除不会缩小仓库；需要 `git filter-repo` 重写历史。

### 移动端限制

无 SSH；仓库大小受内存限制；无 rebase；无 submodule；无 symlink；无文件权限/可执行位。作者明确不建议把移动端作为主力，推荐 Android/iOS 用 GitSync 或 iOS 用 Working Copy。

## 与 Obsidian Sync 的关系

| 维度 | Obsidian Git | Obsidian Sync |
|---|---|---|
| 加密 | 仓库内容明文，安全边界是私有仓库权限 | 端到端加密 |
| 历史 | 每次提交、可回滚、可分支 | 无 Git 历史 |
| 冲突 | 手工解决，冲突标记会进 `.md` | 自动生成冲突副本 |
| 多端 | 桌面稳，移动端限制多 | 桌面/移动都省心 |
| 费用 | 免费（GitHub 私有库免费） | 付费 |

两者可以共存：只在**一台设备**跑 Git（其它设备开 `Disable on this device`），或让 Git 只做提交/推送、不参与文件同步（`Merge strategy = Other sync service`）。

## 风险清单

| 风险 | 机制 | 对策 |
|---|---|---|
| token 泄露 | 桌面 token 进 GCM；移动端进 Secret Storage | 用 HTTPS + GCM；不要写进 env vars |
| 间接泄露 | `.obsidian/plugins/*/data.json` 含其它插件 API key | 首次提交前 `.gitignore`；私有库 |
| 自动提交噪音 | 每 15 分钟一条 `vault backup` | 间隔 10–15 分钟；可开 `Squash commits before push` |
| 多设备冲突 | 冲突标记 `<<<<<<<` 写进 `.md` | 离开前同步；开机 Pull；避免同时改同一篇 |
| 误提交敏感文件 | 进历史后 ignore 无效 | `git rm --cached`；必要时重写历史 |
| 插件权限 | 桌面端要执行本机 Git、直接访问文件系统，社区 scorecard 标 Caution | 用官方 Git for Windows；Obsidian 用完整安装版，不用 Snap |
| 网络 | 本机 `curl` 到 GitHub 可能失败，但 `git` 可通 | 先 `git ls-remote <url>` 验证；必要时给 git 配代理 |

## 放到你的知识库：建议步骤

你的知识库现状（2026-12-05 核对）：

- 已是 Git 仓库，远程 `origin = https://github.com/DemonFourth/zhishiku.git`，分支 `main`。
- 本地领先 `origin/main` 2 个提交（v1.6 编码规则、v1.7 当前进展），**尚未推送**。
- `.gitignore` 已忽略 `.obsidian/workspace.json`、`workspace-mobile.json`、`.obsidian/cache`、`.obsidian/plugins/*/data.json`、`.trash/` 和秘密文件。
- 本机 Obsidian 1.15.0，满足插件 1.13.0 门槛；Git 2.53、GCM 2.7 已装；全局 helper 是 `wincred`。

建议顺序：

1. **先手动推送现有 2 个提交**，确认远程与本地一致：

```bash
cd "C:/Users/28050050/Desktop/1/知识库"
git push
```

2. 把凭据助手改为 GCM（可选但推荐）：

```bash
git config --global credential.helper manager
```

3. 安装并启用插件 **Git**。
4. 设置：`Auto commit-and-sync interval` = 15；`Pull on startup` 开；`Push on commit-and-sync` 开；`Pull on commit-and-sync` 开；`Merge strategy` = Merge。
5. 手动执行一次 `Commit-and-sync`，完成 GCM 登录。
6. 到 GitHub 确认 commit；再观察状态栏与自动提交。
7. 第二台设备 clone 后，按同一套设置；只读设备可开 `Disable on this device`。

> 不要在你的知识库上点 `Initialize a new repo`，也不要在 GitHub 上删远程重建。现有历史和工作区都要保留。

## 未能核实 / 注意

- 官方文档站的 `Conflict resolution` 页面当前 404；冲突流程以 README 的 Conflict Resolution 段 + 源码 `ConflictResolutionMode` / `GitConflictError` 为准。
- README 与源码有两处命令名不一致（见“日常命令”注）。
- 自动提交的 `files-too-large` 具体阈值没有暴露为设置项，本文未核实数值。
- 2.44.0 的 release 页面只显示“23 Nov”不显示年份；按当前日期推定为 2026-11-23。
- 仓库 star 数约 12.4k 为抓取时快照，仅作参考。
- 本文没有实际安装插件做运行时测试；桌面/移动行为基于官方文档与源码，落地时以实际界面为准。

## 来源

- 仓库与 README：https://github.com/Vinzent03/obsidian-git
- manifest：https://raw.githubusercontent.com/Vinzent03/obsidian-git/master/manifest.json
- package.json：https://raw.githubusercontent.com/Vinzent03/obsidian-git/master/package.json
- Releases：https://github.com/Vinzent03/obsidian-git/releases
- 默认设置：https://raw.githubusercontent.com/Vinzent03/obsidian-git/master/src/constants.ts
- 设置界面：https://raw.githubusercontent.com/Vinzent03/obsidian-git/master/src/setting/settings.ts
- 官方文档 Features：https://publish.obsidian.md/git-doc/Features
- 官方文档 Getting Started：https://publish.obsidian.md/git-doc/Getting+Started
- 官方文档 Installation：https://publish.obsidian.md/git-doc/Installation
- 官方文档 Authentication：https://publish.obsidian.md/git-doc/Authentication
- 官方文档 Tips and Tricks：https://publish.obsidian.md/git-doc/Tips+and+Tricks
- 官方文档 Common issues：https://publish.obsidian.md/git-doc/Common+issues
- 社区市场页：https://community.obsidian.md/plugins/obsidian-git
- 本机只读实测（2026-12-05）：`git --version`、`git config --global credential.helper`、`git lfs version`、`git-credential-manager --version`、`git ls-remote`

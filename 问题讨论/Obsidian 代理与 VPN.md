# Obsidian 代理与 VPN

> 研究时间：2026-10-29
> 本机环境：Windows 10.0.26200，Obsidian **1.14.4**（`C:\Users\28050050\AppData\Local\Programs\Obsidian\Obsidian.exe`），库 `D:\OneDrive\Obsidian\法`
> 问题：能否直接在 Obsidian 里设置代理/VPN，只让 Obsidian 访问外网，而不开系统代理？

---

## 一、结论（先看这里）

| 问题 | 结论 |
|------|------|
| Obsidian 有内置代理设置吗？ | **没有**。1.14.4 中文界面文案中「代理 / proxy / VPN」零命中，`.obsidian/app.json` 也没有任何代理键 |
| 插件能实现 VPN 吗？ | **不能**。插件最多调用 Electron 的 `session.setProxy()`，只能算「会话级代理」，不会建立 VPN 隧道 |
| 最接近「只让 Obsidian 走代理」的做法？ | **给 Obsidian 进程加 Chromium 启动参数 `--proxy-server`**（改快捷方式），只影响 Obsidian 自身，不影响其他程序 |
| 现成插件有哪些？ | Global Proxy（会话代理，覆盖有限、版本旧）、Market Proxy（只重写插件市场 GitHub 地址，不是通用代理） |
| 关键前提 | 外链必须在 **Obsidian 内打开**（Web viewer）。若链接跳到系统浏览器，Obsidian 的代理参数对它无效 |

一句话：**没有「Obsidian 内置代理」这回事，也没有代理插件能替代 VPN；要按应用隔离，`--proxy-server` 是唯一干净的进程级方案，插件只适合补市场访问。**

---

## 二、本机取证

### 2.1 版本与安装形态

- `Obsidian.exe` FileVersion / ProductVersion：**1.14.4**
- Electron 应用，`resources\app.asar` + `resources\obsidian.asar`
- 用 Chromium 网络栈（进程列表中存在 `--type=utility --utility-sub-type=network.mojom.NetworkService`）

### 2.2 官方界面确实没有代理项

从 `obsidian.asar/i18n/zh.txt`（29,421 字符）中检索：

| 关键词 | 命中数 |
|--------|--------|
| `代理` | 0 |
| `proxy` / `Proxy` | 0 |
| `VPN` | 0 |

vault 的 `.obsidian/app.json` 同样没有 `proxy`、`httpProxy` 之类字段。

> 也就是说，不用再找「设置 → 网络」里的隐藏开关，它不存在。

### 2.3 网页是在 Obsidian 内打开的吗？

本库已启用核心插件 **网页浏览器（Web Viewer）**：

- `core-plugins.json` → `"webviewer": true`
- `webviewer.json` → `"openExternalURLs": true`（「在 Obsidian 内打开网页的外部链接」已开）

官方帮助说明：Web Viewer 是核心插件，外部链接以标签页形式在桌面端 Obsidian 内打开，并且「基于与白板中嵌入网页相同的 Chromium 功能」。**只有走这条路径，Obsidian 进程的代理参数才会作用于网页。**

### 2.4 当前启动方式（重要）

本机正在运行的实例命令行是：

```
"C:\Users\28050050\AppData\Local\Programs\Obsidian\Obsidian.exe" "obsidian://open/?vault=375a31e38c984412"
```

即通过 **`obsidian://` 协议**启动。**这种启动方式不会继承快捷方式里的 `--proxy-server` 参数**。改完快捷方式后，必须完全退出，再从改过的快捷方式启动。

### 2.5 本机代理端口现状

`netstat` 未发现 `7890 / 7897 / 10808 / 10809 / 1080` 等常见本地代理端口在监听，环境变量里也没有 `HTTP_PROXY / HTTPS_PROXY`。说明当前代理客户端未开，或使用了其他端口——配置前需先启动客户端并确认端口。

---

## 三、方案对比

| 方案 | 层级 / 机制 | 能覆盖什么 | 影响其他程序 | 现状与风险 |
|------|-------------|------------|--------------|------------|
| **A. `--proxy-server` 启动参数** | Obsidian 进程内的 Chromium 网络栈 | Web Viewer / 内嵌网页 / 社区插件市场 / 插件通过 `requestUrl` 的请求 | 否 | Chromium 标准参数，Electron 官方文档明确支持；社区实测可用于 Obsidian |
| **B. Global Proxy 插件** | Electron `session.setProxy()`（默认 session + 指定 partition） | 插件流量；源码也对 `defaultSession` 设置 | 否 | v1.0.4、17k 下载、最后提交 2025-06；依赖旧 `electron.remote`；在 1.14.4 上是否生效未实测 |
| **C. Market Proxy 插件** | 把 GitHub URL 重写到镜像站 | **仅**插件市场/主题市场 | 否 | v2.0.2；不是真代理，不能用于 YouTube/GitHub 网页 |
| **D. 系统代理 / 系统 VPN** | 操作系统全局 | 所有程序 | 是 | 最省事，但正是你不想要的「全局」 |
| **E. Clash 进程规则 / Proxifier** | 系统层按进程分流（TUN 或驱动） | 指定进程的全部流量 | 仅规则内进程 | 能实现「只让 obsidian.exe 走」，但需要客户端支持或额外软件；不是 Obsidian 内设置 |

---

## 四、方案 A：快捷方式加 `--proxy-server`（推荐）

### 4.1 原理

Obsidian 是 Electron 应用，Electron 官方支持 Chromium 的代理开关：

- `--proxy-server=address:port`
- `--proxy-bypass-list=hosts`
- `--proxy-pac-url=url`

参数只作用于这个 Obsidian 实例，**不会改 Windows 系统代理，也不会影响浏览器和其他软件**。这是最贴近「只让 Obsidian 翻墙」的做法。

### 4.2 Windows 操作步骤

1. **先启动代理客户端**，确认本地端口。常见：
   - Clash / Clash Verge：混合端口 `7890`（部分版本 `7897`）
   - v2rayN：HTTP `10809`，SOCKS `10808`
2. **完全退出 Obsidian**（托盘里也要退；当前实例是 `obsidian://` 启动的，改快捷方式不会热生效）。
3. 右键你实际用来启动 Obsidian 的快捷方式 → **属性** → **目标**，在末尾追加（注意前面留一个空格）：

   ```
   --proxy-server="http://127.0.0.1:7890"
   ```

   若客户端提供的是 SOCKS5：

   ```
   --proxy-server="socks5://127.0.0.1:10808"
   ```

   如需让本地服务不经过代理：

   ```
   --proxy-bypass-list="<local>"
   ```

   完整示例：

   ```
   "C:\Users\28050050\AppData\Local\Programs\Obsidian\Obsidian.exe" --proxy-server="http://127.0.0.1:7890" --proxy-bypass-list="<local>"
   ```

4. **只从这个快捷方式启动**。桌面、开始菜单、任务栏固定项是**不同的 .lnk**，要分别改，或者改好后重新固定。
5. 打开 Web Viewer（或新标签页 → 打开网页浏览器）访问 `https://ipinfo.io`，查看出口 IP；同时看代理客户端日志里是否出现 `Obsidian.exe`。

### 4.3 必须知道的边界

| 边界 | 说明 |
|------|------|
| `obsidian://` 启动 | 不继承参数。别人发来的 `obsidian://open?...` 链接若在 Obsidian 未运行时点开，会以无参数方式启动。**先开 Obsidian（带参数），再点链接** |
| 外链跳系统浏览器 | Obsidian 的代理只管自己。链接若在外部浏览器打开，走的是浏览器/系统网络，与 `--proxy-server` 无关。本库已开启「在 Obsidian 内打开网页的外部链接」，默认不会跳出去 |
| 代理未启动 | 没有自动回退，Obsidian 会直接连不上；不想每次手动开代理可用 PAC（`--proxy-pac-url`），属进阶项，未在本机验证 |
| 代理认证 | Chromium 的 `--proxy-server` 不支持在 URL 里写用户名密码；本地客户端端口应免认证 |
| 插件用 Node 原生请求 | 少数插件用 Node 的 `https`/`ws` 或子进程下载，不走 Chromium，因此不吃这个参数；Obsidian 官方同步走主进程 WebSocket，社区也有「代理环境下同步异常」的报告（未在本机验证） |
| 移动端 | `--proxy-server` 仅桌面端；手机端只能靠系统代理/VPN |

---

## 五、方案 B：Global Proxy 插件

### 5.1 基本信息

| 项 | 值 |
|----|----|
| 插件 id | `global-proxy` |
| 名称 | Global Proxy |
| 作者 | windingblack |
| 版本 | 1.0.4 |
| 市场状态 | 已上架，约 17k 下载，页面标注「Last year」更新 |
| 仓库 | https://github.com/windingblack/obsidian-global-proxy（137★，最后提交 2025-06-17） |
| 平台 | 仅桌面端（`isDesktopOnly: true`） |
| 最低版本 | minAppVersion 0.15.0 |

### 5.2 它到底做了什么（源码取证）

插件 `main.js` 中：

- `this.sessionMap.default = electron.remote.session.defaultSession`
- `let session = await electron.remote.session.fromPartition(token)`
- `await sessions[i].setProxy({ proxyRules, proxyBypassRules });`

配置项：

- socks / http / https 三个代理地址，按 socks → http/https → 直连 回退
- **Bypass List**：域名、后缀、IP、CIDR、`<local>`
- **Plugin Token**：给使用独立 session 的插件单独设置代理，README 给出的示例：
  - `Obsidian-Surfing` → `persist:surfing-vault-${appId}`
  - `media-extended` → `persist:mx-player-${appId}`

### 5.3 为什么不能把它当主方案

1. 它是**会话代理**，不是 VPN，也不能接管 Node 原生请求。
2. 虽然源码对 `defaultSession` 也调用了 `setProxy`，但社区问答中有用户反馈「填了端口，核心的社区插件市场仍加载不了」，只对插件流量生效——可能与 Obsidian 核心请求路径或旧 API 有关。
3. 依赖旧式 `electron.remote`（1.14.4 仍通过 `@electron/remote` 提供兼容，但插件本身 1.0.4 较旧），**在 1.14.4 上是否可用需要实机验证**。
4. 装它本身也需要先能访问插件市场（或 BRAT/手动安装），存在「先有鸡还是先有蛋」的问题。

**定位：可以作为「给 Surfing / Media Extended 等特定插件单独走代理」的补丁，不适合作为 Obsidian 全局出网方案。**

---

## 六、方案 C：Market Proxy 插件（只解决插件市场）

- 仓库：https://github.com/haierkeys/obsidian-market-proxy（v2.0.2）
- 机制：把发往 GitHub 的请求**重写到镜像地址**（`gh.llkk.cc`、`ghproxy.com` 等），带健康检查与备用镜像
- 支持桌面端和移动端
- **不是代理服务器**：只对插件/主题市场有效，不能给 Web Viewer 里的 YouTube、GitHub 网页加速，也不能给其他插件用

适合「只想装插件」的场景；不满足你「打开 YouTube / GitHub 参考」的需求。

---

## 七、还有哪些插件沾边，但本身不提供代理

| 插件/核心功能 | 与代理的关系 |
|---------------|--------------|
| **Web Viewer（核心插件）** | 在 Obsidian 内打开网页，本身无代理设置；走 Obsidian 进程的 Chromium，因此吃 `--proxy-server` |
| **Surfing** | 内置浏览器；README 无代理设置，需在 Global Proxy 里加 `persist:surfing-vault-${appId}` Token |
| **Custom Frames** | 用 iframe 嵌网页，本身无代理设置；继承进程代理 |
| **Media Extended** | README 无代理设置；Global Proxy 给出 `persist:mx-player-${appId}` Token |
| **obsidian-proxy-github（juqkai）** | 2021 年的 GitHub 镜像补丁，停更多年，不建议再用 |

---

## 八、哪些 Obsidian 网络请求会走代理

官方「团队使用中的安全问题」列出了 Obsidian 的连接目标：

- `releases.obsidian.md`：内部版本更新
- `api.obsidian.md`：账户与许可证
- `sync-xx.obsidian.md`：Obsidian 同步
- `publish-main.obsidian.md` / `publish-xx.obsidian.md`：发布服务
- GitHub：公开版本检查、第三方主题/插件、每 12 小时的废弃插件清单
- 笔记中插入的在线内容（如外链图片）
- DNS / DoH

对应到实际体验：

| 场景 | 是否吃 `--proxy-server` |
|------|--------------------------|
| 社区插件市场浏览、安装、更新 | 是（Chromium 网络栈） |
| Web Viewer 打开 YouTube / GitHub | 是 |
| Canvas 网页卡片、iframe 嵌页 | 是 |
| 插件用 `requestUrl` 发请求 | 是（走 Electron 网络） |
| 插件用 Node `https` / `ws` / 子进程下载 | 否（需插件自身支持代理） |
| Obsidian Sync | 不保证（主进程 WebSocket，社区有代理环境异常报告） |
| 点击链接跳到系统浏览器 | 否（与 Obsidian 无关） |

---

## 九、建议的落地顺序（针对本机）

1. 先启动代理客户端，确认端口（当前没有 7890/7897/10808/10809 在监听）。
2. 完全退出 Obsidian（当前实例由 `obsidian://` 启动，参数不会继承）。
3. 给常用快捷方式加 `--proxy-server="http://127.0.0.1:<端口>" --proxy-bypass-list="<local>"`，重新固定到任务栏。
4. 从该快捷方式启动 → Web Viewer 打开 `https://ipinfo.io` 验证出口 IP → 设置 → 第三方插件 → 浏览，验证市场。
5. 如果只想装插件、不想开全局代理，再加装 Market Proxy 作为备选；不要指望它代理 YouTube。
6. 如果希望「不给快捷方式加参数、也不开系统代理」，只能走方案 E（Clash 进程规则/Proxifier），代价是多一层系统工具。

---

## 十、未验证与待实测项

- `--proxy-server` 在本机 1.14.4 上的实际效果：**未实测**（需重启 Obsidian；当前无代理端口监听）。依据是 Electron 官方文档 + 社区实践，不是本机实测。
- Global Proxy 1.0.4 在 1.14.4 上是否生效：**未实测**（安装插件会改动 vault，未获授权）。
- Obsidian Sync 在 `--proxy-server` 下是否正常：**未验证**。
- Web Viewer 内 YouTube 播放能力（含 DRM/登录）：**未验证**；官方明确 Web Viewer 不替代主浏览器，敏感/需要密码的站点建议用主浏览器。

---

## 十一、来源

- 本机 `Obsidian.exe` 版本信息、`resources\obsidian.asar` 的 `i18n/zh.txt`、`app.json`、`core-plugins.json`、`webviewer.json`、进程命令行、`netstat`（2026-10-29 取证）
- [Obsidian 官方帮助：网页查看器](https://obsidian.md/zh/help/plugins/web-viewer)
- [Obsidian 中文帮助：团队使用中的安全问题（网络连接清单）](https://publish.obsidian.md/help-zh/%E5%9B%A2%E9%98%9F%E4%B8%8E%E5%8D%8F%E4%BD%9C/%E5%9B%A2%E9%98%9F%E4%BD%BF%E7%94%A8%E4%B8%AD%E7%9A%84%E5%AE%89%E5%85%A8%E9%97%AE%E9%A2%98)
- [Electron Docs: Command Line Switches（--proxy-server / --proxy-bypass-list / --proxy-pac-url）](https://www.electronjs.org/docs/latest/api/command-line-switches)
- [Global Proxy 社区插件页](https://community.obsidian.md/plugins/global-proxy)
- [Global Proxy 源码仓库](https://github.com/windingblack/obsidian-global-proxy)
- [Market Proxy 源码仓库](https://github.com/haierkeys/obsidian-market-proxy)
- [社区问答：Global Proxy 只代理插件流量、核心请求仍需进程级代理](https://chat01.ai/zh/chat/01JSZMJPEY0P52H6ZVM1RRYPS9)
- [百度知道：Obsidian 设置代理服务器（系统代理 / 快捷方式参数 / Global Proxy 三种做法）](https://zhidao.baidu.com/question/1745736881620553707.html)

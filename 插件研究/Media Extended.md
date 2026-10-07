# Media Extended（media-extended）

> 来源：https://github.com/aidenlx/media-extended · 官网 https://mx.aidenlx.site
> 调研日期：2026-10-07

## 基本信息

| 项目 | 内容 |
| --- | --- |
| 插件名称 | Media Extended（社区插件市场名：Media Extended） |
| 作者 | AidenLx（aidenlx） |
| 仓库 | aidenlx/media-extended，955 Stars / 81 Forks / 121 commits |
| 最新版本 | **v4.2.7**（2026-06-07 发布），配套 main-daemon 1.0.3 |
| 维护状态 | **活跃**：2026 年内已发 4.2.4 → 4.2.7 多个版本 |
| 许可证 | ⚠️ **v4 起闭源**；v3 及之前版本为 MIT 开源（`v3` 分支） |
| 安装方式 | Obsidian 社区插件市场直接安装；Web Viewer 功能需额外安装 **main daemon** |

## 核心功能

| 功能 | 说明 |
| --- | --- |
| 广泛媒体支持 | 本地文件、远程 URL（WebDAV 等）、YouTube / Vimeo 直接在 Obsidian 内播放 |
| 高级播放控制 | 全局快捷键控制播放、固定（Pin）播放器标签页 |
| 时间戳笔记 | 一键插入可点击的时间点链接，点击跳转到视频对应时刻；模板可自定义格式 |
| 截图捕获 | 从视频截图（可裁剪），嵌入笔记并带回到源视频的时间链接 |
| 字幕/文字稿 | 关联 `.srt` / `.vtt` / `.ssa` / `.ass` 字幕，点击跳转、全文搜索、复制带时间戳引用；可下载 YouTube/Bilibili 字幕 |
| 录音时间戳 | 使用 Obsidian 录音时在笔记中打时间标记，录音保存后自动变成可点击链接 |
| 链接片段控制 | `#t=...` 等 hash 属性控制开始/结束、循环、自动播放、嵌入尺寸 |
| 媒体库 & Media Note | v4 新增：把笔记与媒体文件关联，用 Obsidian Bases 浏览管理（类似数据库视图） |
| Web Viewer 集成 | v4.2 新增：Obsidian 内置浏览器标签页看视频网站，叠加播放控制/时间戳/截图/字幕功能 |
| 支持格式 | mp4/webm/mkv/mov/ogv；音频 mp3/m4a/wav/flac/ogg/opus/3gp。H.265/AV1 需较新 Obsidian 安装器 |

## 关于 Bilibili：不需要额外安装插件（v4.2+）

**结论：现在不需要装 bilibili 搭配插件了。**

- 旧方案：曾有一个配套插件 **mx-bili-plugin**（Media Extended BiliBili Plugin），通过本地 2233 端口反向代理提供高级 B 站支持（时间戳、高清、倍速、画中画等），要求 Media Extended v2.9.0+。
- 该仓库（aidenlx/mx-bili-plugin）README 已明确标注：**「此插件已不再维护，前往 Media Extended v4.2 新增的 obsidian 内置浏览器集成查看最新的 b 站支持」**。
- **v4.2+ 的 B 站支持已内置于 Web Viewer**，能力包括：
  - 在 Obsidian 内直接浏览/播放 B 站，支持登录（会话跨重启保留）
  - 播放控制、时间戳捕获、截图
  - 弹幕渲染（可在设置中关闭）
  - 下载 B 站 CC / AI 生成字幕（需登录）
- 注意限制：
  - B 站**只有 Web Viewer 模式**，没有本地播放器（iframe）模式
  - Web Viewer **仅桌面端**可用，且依赖 **main daemon**（随插件单独发布的守护进程模块）+ 较新的 Obsidian 安装器
  - Bilibili、Coursera、百度网盘都走 Web Viewer；YouTube/Vimeo 可选本地播放器或 Web Viewer

## 注意事项

1. **闭源**：v4 之后的发布不再开源，只能用编译产物（main.js）；介意闭源的用户可留在 v3（MIT）分支版本。
2. **YouTube 各类问题**：官方文档提供专门排障页——Error 153、「Sign in to confirm you're not a bot」、「Playback on other websites has been disabled」、画质偏低等，多与嵌入播放器的反爬限制有关，可切换 Web Viewer 模式绕过。
3. **main daemon**：Web Viewer 的播放控制/字幕提取/截图都靠 daemon 注入页面，不装 daemon 时 Web Viewer 只是普通浏览器；仅桌面端。
4. **文件系统/网络访问声明**：可访问 vault 外文件（外置盘/OneDrive 等媒体），网络仅连你显式配置或链接的服务。
5. 45 个 open issues，问题反馈走 GitHub Discussions 的 Q&A 分类。

## 配置与使用（v4.2）

> 要点：**时间戳/截图/片段等功能不是设置项，而是命令 + 播放器工具栏按钮**，在命令面板（Ctrl+P）搜 `Media Extended` 使用，建议在 `设置 > 快捷键` 中绑键。

1. **入门**：命令面板运行 `Media Extended: Show welcome guide` 有内置向导；打开媒体的方式是粘贴 URL / 拖入文件 / 打开 vault 内文件（`Load Media` 文档）。
2. **插入时间戳**：
   - 播放器操作栏的星形按钮（"Take timestamp in last active note"）
   - 命令 `Insert timestamp snippet to note`（按模板插入整行）或 `Add timestamp link to note`（在光标处插入裸链接）
   - 编辑器右键 > **Media** 子菜单同样可用
   - 输出形如 `[[lecture.mp4#t=95]]` 或 `- [01:35](url#t=95)`，点击即跳转
   - 插入格式在 **设置 > Media Extended > 模板系统（Template system）** 自定义；插入位置在 **Insert location** 设置
3. **播放片段嵌入（clip）**：
   - 命令 `Insert media clip embed starting from current timestamp to note`
   - 手写：`![[lecture.mp4#t=1:10,1:52]]`（`#t=起,止`，加 `&loop` 循环）
   - 图形化：右键嵌入 > **Edit hash properties**，在 Media Clip 区填 Start/End
4. **字幕/文字稿**：
   - 本地字幕最简单：同目录同名文件即自动识别（`lecture.mp4` + `lecture.srt`，可用 `lecture.en.srt` 标语言）
   - 或播放器右上角菜单 > Add subtitle from local file / remote URL（导入进 vault 并写入 frontmatter）
   - 在 Transcript 视图点击跳转、搜索、复制带时间戳引用
   - 在线视频：命令 `Download YouTube subtitles`；B 站 CC/AI 字幕需先在 Web Viewer 登录
5. **截图**：命令 `Insert timestamped screenshot to note` / `Clip and ...`（先裁剪）等 10 个截图命令
6. **B 站/Web Viewer 必做设置**：命令 `Open main daemon setup wizard` 安装守护进程 + `Open web viewer integration setup wizard` 配置集成；仅桌面端。登录用命令 `Login to media hosting services (YouTube, Bilibili, etc.)`
7. **录音时间戳**：先开 Obsidian 核心插件 Audio Recorder 录音，再用命令 `Take timestamp on current recording`（无 UI 按钮，必须绑快捷键），停止录音后占位符自动变成真实链接

## v3 与 v4 的区别

> 依据：v4.0 发布博客（2025-09-17）及后续 changelog

| 维度 | v3（MIT 开源，`v3` 分支） | v4（闭源，当前 4.2.7） |
| --- | --- | --- |
| 许可证 | 开源 | **闭源**（数据仍是开放格式 Markdown/WebVTT，离线优先） |
| 播放器 | 旧架构 | 重新设计，更稳定，新增**音量增益、变调保持** |
| 截图 | 基础截图 | 新增**区域裁剪**（Clip）工具 |
| 字幕/文字稿 | 关联字幕 | 新增**交互式 Transcript 视图**（点击跳转、选段复制引用） |
| B 站/Coursera | 通过 mx-bili-plugin 等**直接嵌入**播放 | v4.0 因技术限制**暂时移除直接嵌入**；v4.2 起改由**内置 Web Viewer** 支持（桌面端 + main daemon），功能面反而更全（弹幕、登录、下字幕） |
| YouTube | 直接嵌入 | iframe 播放器 + 可选 Web Viewer（嵌入受反爬限制，官方提供多个排障页） |
| 媒体库 | 无 | **Media Library + Media Note**（`mx-uid`，用 Obsidian Bases 管理） |
| 属性系统 | 旧格式 | frontmatter/hash 属性系统重构；**旧媒体笔记需运行 `Migrate media notes from old format` 迁移（先备份）** |
| 其他新增 | — | 密码保护 WebDAV、录音时间戳、Web Viewer 集成、转录任务视图、URI 协议（`obsidian://mx-open`） |

**选型建议**：追求开源/可审计或需要旧版直接嵌入 B 站 → 留 v3；要媒体库、Web Viewer 看 B 站、裁剪截图等新功能 → 用 v4（接受闭源）。

## 使用示例

```markdown
<!-- 插入时间戳链接（由命令生成，格式可模板化） -->
![[my-video.mp4#t=1m30s]]

<!-- 直接粘贴 YouTube 链接，或用 URI 协议唤起 -->
obsidian://mx-open?url=https%3A%2F%2Fwww.youtube.com%2Fwatch%3Fv%3DUF8uR6Z6KLc
```

## 关联

- 已废弃配套插件：`aidenlx/mx-bili-plugin`（B 站高级支持，v4.2 起被内置 Web Viewer 取代）
- 依赖组件：main daemon（`main-daemon-1.0.3.asar`，同仓库 Releases 发布）
- 与本仓库其他记录无直接联动

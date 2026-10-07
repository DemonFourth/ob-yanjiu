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

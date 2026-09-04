# obsidian-maps 研究

> 仓库：https://github.com/obsidianmd/obsidian-maps
> Star: 516 · Fork: 44 · TypeScript · MIT
> 分支：master
> 创建时间：2025年9月

---

## 一、定位

Bases（Obsidian 的数据表功能）的配套地图视图插件。将带坐标的笔记铺在地图上，为知识管理增加**空间维度**。

2025年9月才建的新仓库，说明"位置感知笔记"是 Obsidian 生态中较新的方向。

---

## 二、核心功能

### 数据格式

读取笔记 frontmatter 中的 `location` 属性：

```yaml
---
location: 34.13956, -118.38710
---

# 我的地点笔记
```

也支持数组格式：
```yaml
location: [34.13956, -118.38710]
```

### 渲染能力

- 地图标记颜色可由属性驱动（如 `markerColor: red`）
- 标记图标可自定义
- 默认使用 OpenFreeMap 瓦片（开源，无 API key 要求）
- 支持暗色模式瓦片

### 使用方式

1. Community Plugins → 搜索 "Maps" → Install/Enable
2. 在笔记 frontmatter 中添加 `location` 字段
3. 在 Bases 视图中切换到地图视图

---

## 三、技术特点

- 依赖 Bases 框架，非独立视图
- 使用 Leaflet 或类似地图库（推测，因 OpenFreeMap 瓦片需要）
- TypeScript 开发，代码量小（44 Fork 说明社区参与度有限）

---

## 四、与已有研究的联动

| 已研究仓库/插件 | 联动点 |
|----------------|--------|
| Thino | 日记捕获时可附加 `location` 属性，maps 自动渲染 |
| Canvas Enhance / Advanced Canvas | Canvas 节点可关联地理位置，与地图视图形成二维+空间的双重视图 |
| Custom Attachment Location | 地图截图等附件路径可规划 |
| obsidian-importer | 从 Apple Maps Notes 或带地理位置的笔记导入时，location 字段可保留 |
| obsidian-help | 文档路径：`/help/bases/views/map` |
| jsoncanvas | Canvas 节点若存储位置信息，可与 maps 数据互通 |

---

## 五、开发启示

对于想开发地图/位置相关插件的作者：

1. **直接用 `location` frontmatter 字段名**，不要发明新字段——与其他工具（Apple Notes、Google Keep）兼容
2. **坐标格式用 `lat,lon` 字符串或数组**，这是地理信息的通用表示
3. **瓦片源优先 OpenFreeMap**（免费无 key），其次 OpenStreetMap
4. **支持暗色模式**——Obsidian 用户的默认偏好

---

*研究时间：2026年*
*数据来源：https://github.com/obsidianmd/obsidian-maps*

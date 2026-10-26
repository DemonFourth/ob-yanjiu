# Journal Partner

> 插件 ID：`journal-partner`　作者：hankzhao（GitHub zhaohongxuan）
> 本机版本：2.20.1（minAppVersion 1.7.2，`isDesktopOnly: false`，manifest.json 实测）
> 定位：日记（Journal 段落）时间戳记录工具——在日记文件的指定标题下以「时间戳 + 内容」列表项形式逐条记录，配套侧栏快速捕获、语音转写、年度热力图回顾

## 功能描述（manifest 描述 + dist 实测）

- **Journal 段时间戳**：向日记文件的目标标题（本机 `## Journal`）下插入 `- HH:mm 内容` 格式列表项，时间戳按 `timestampPattern` 正则识别并高亮着色
- **侧栏快速捕获**：从侧栏提交文字/图片/音频到当前（或今日）日记，快捷键 `shift+enter`
- **语音转写（STT）**：实时 + 录音转写，走 SiliconFlow API（本机已配 `FunAudioLLM/SenseVoiceSmall`，语言 zh；data.json 内含 API key，此处不展开）
- **年度热力图**：按年份统计字数/条目数/写作天数/连续天数/最常写作小时
- **TODO 支持**：条目兼容 `- [ ]` 任务格式（解析器单独识别任务行）

## 核心配置项（本机 data.json 实测）

```json
"targetHeading": "Journal",        // 条目插入的目标标题文字
"headingLevel": 2,                 // 即 ## Journal
"timestampPattern": "\\d{2}:\\d{2}",
"autoTimestamp": true,             // 新条目自动加时间戳
"readonlyTimestamps": true,        // 时间戳只读保护
"sortOrder": "desc",               // 侧栏时间线按天倒序
"submitShortcut": "shift+enter"
```

## 落盘格式（真实日记文件实测）

以 `2-Areas/Journal/2026/10/20261012_星期一.md` 为例：

```markdown

## Journal
- 16:30 功能验证和可靠性验证，功能测试和可靠性测试 https://...
```

- **无 frontmatter**（Linter 时间戳未落到日记文件上）
- 条目 = 列表项 `- HH:mm 内容`；源码解析正则 `^[-*+]\s+(\d{2}:\d{2})\s+(.*)$`，条目下方缩进续行并入上一条；无标准格式的列表项按 00:00 宽松解析
- 日记文件按 `YYYY/YYYY/MM/YYYYMMDD_星期X.md` 目录组织，**日期信息在文件名里**

## readonlyTimestamps 的实现（dist 源码）

编辑器事务过滤器：遍历变更区间，与 `getTimestampRanges()` 算出的时间戳区间求交，命中则 Notice「⏰ 时间戳不可修改」并返回空事务（整个变更被取消）。只保护 `HH:mm` 文本本身，条目其余文字可正常编辑。

## 与 Dataview 的关系（本次问题结论）

- **时间戳是纯文本**：既非 frontmatter，也非 `key:: value` 内联字段 → **Dataview 不把它索引为日期元数据**，`记录::` 这类字段插件不会替你生成
- 但列表项本身被 Dataview 索引（`file.lists`），文件名含日期可直接展示；**补关联/字段须手写**：
  - 关联补充：条目里写 `[[日记文件名]]` 或块引用 `[[文件#^块id]]`
  - 加字段：列表项内必须用括号语法 `[key:: value]`（Dataview 规范，行首裸写不生效），如 `补充:: xxx` 应写成 `看 [[20261012_星期一]] [补充:: 出处说明]`
- 汇总示例（汇总页）：

```dataview
TABLE WITHOUT ID file.link AS "日期", item.text AS "记录"
FROM "2-Areas/Journal"
FLATTEN file.lists AS item
SORT file.name DESC, item.text ASC
```

## 注意事项

- data.json 含 STT API key 明文，同步/截图排查时注意脱敏
- `## Journal` 标题文字与层级是定位锚点，改动会让插件找不到插入点
- 时间戳只读保护会取消整个事务：误选时间戳与正文一起粘贴/删除时会连带失败，需避开 `HH:mm` 区间编辑

## 关联

- [Dataview](./Dataview.md)：`[key:: value]` 列表项括号字段语法的出处；`file.lists` 索引列表项
- [Linter](./Linter.md)：本机日记文件无 frontmatter，`yaml-timestamp` 未生效于日记
- [Hearth](./Hearth.md)：其「创建今天的笔记」硬编码委托核心日记插件，落点同为本 vault Journal 体系（`2-Areas/Journal/YYYYMMDD_dddd`）

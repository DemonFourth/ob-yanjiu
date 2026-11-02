import {
  Callout,
  CollapsibleSection,
  Divider,
  H1,
  H2,
  Row,
  Stack,
  Table,
  Tag,
  Text,
  useCanvasState,
  useHostTheme,
  ZoomableViewport,
} from 'qoder/canvas';

type Key = 'scifi' | 'jazz' | 'kk' | 'daily' | 'loose';

interface Obj {
  name: string;
  sub: string;
  edge: string;
  dim?: boolean;
}
interface Scenario {
  key: Key;
  label: string;
  objects: Obj[];
  host: { title: string; lines: string[] };
  base: { title: string; lines: string[] };
  result: { title: string; lines: string[] };
  embed: string;
  thisLabel: string;
  thisBroken?: boolean;
  caption: [string, string];
}

const SCENARIOS: Scenario[] = [
  {
    key: 'scifi',
    label: 'Sci-fi（类型页）',
    objects: [
      { name: 'Blade Runner.md', sub: 'categories: Movies · 1982', edge: 'genre: [[Sci-fi]]' },
      { name: 'Futurama.md', sub: 'categories: Shows · rating 7', edge: 'genre: [[Sci-fi]]' },
      { name: 'The Machine Stops.md', sub: 'categories: Books · 1909', edge: 'genre: [[Sci-fi]]' },
    ],
    host: { title: 'References/Sci-fi.md', lines: ['tags: genres', '', '![[Genre.base]]'] },
    base: { title: 'Genre.base', lines: ['filters:', '  and:', '    - list(genre)', '        .contains(this)'] },
    result: { title: '3 行', lines: ['Blade Runner', 'Futurama', 'The Machine Stops', '', '跨 电影 / 剧集 / 书'] },
    embed: '![[Genre.base]]',
    thisLabel: 'this = Sci-fi 这个文件对象',
    caption:
      ['三篇不同类的笔记各自画了一条 genre 边指向 Sci-fi；Sci-fi 只嵌了一行 base；','base 再用 this 把这些边筛回来。三处互不认识——这就是「不维护清单，只维护关系」。'],
  },
  {
    key: 'jazz',
    label: 'Jazz（另一张类型页）',
    objects: [{ name: 'Bass on Top.md', sub: 'categories: Albums · 1957', edge: 'genre: [[Jazz]]' }],
    host: { title: 'References/Jazz.md', lines: ['tags: music/genres', '', '![[Albums.base#Genre]]'] },
    base: { title: 'Albums.base → 视图 Genre', lines: ['views:', '  - name: Genre', '      filters:', '        - list(genre)', '            .contains(this)'] },
    result: { title: '1 行', lines: ['Bass on Top', '', 'artist: [[Paul Chambers]]'] },
    embed: '![[Albums.base#Genre]]',
    thisLabel: 'this = Jazz',
    caption: ['同一个句式 contains(this)：换宿主、换 base、换视图，','回路形状一模一样，答案换一批。'],
  },
  {
    key: 'kk',
    label: 'Kevin Kelly（对象主页）',
    objects: [
      { name: 'Out of Control.md', sub: 'categories: Books · 1992', edge: 'author: [[Kevin Kelly]]' },
      { name: '68 Bits of Unsolicited Advice.md', sub: 'categories: Clippings', edge: 'author: [[Kevin Kelly]]' },
      { name: 'Well Made 145 Kevin Kelly.md', sub: 'categories: Podcast episodes', edge: 'guests: [[Kevin Kelly]]' },
    ],
    host: {
      title: 'References/Kevin Kelly.md',
      lines: ['categories: [[People]]', 'type: [[Authors]]', '', '![[Books.base#Author]]', '![[Clippings.base#Author]]', '![[Podcast episodes.base', '#Guest]]'],
    },
    base: { title: '三份 base 的三个视图', lines: ['Books.base#Author', 'Clippings.base#Author', 'Podcast episodes.base#Guest', '', '全是 list(x).contains(this)'] },
    result: { title: '三张表', lines: ['Out of Control', '68 Bits', 'Well Made 145'] },
    embed: '三行嵌入',
    thisLabel: 'this = Kevin Kelly',
    caption: ['所谓「人物主页」= 三张表的拼接。','Kevin Kelly 这篇笔记一个字的内容都没写，内容全在别人那三篇里。'],
  },
  {
    key: 'daily',
    label: '2023-09-12（日记页）',
    objects: [
      { name: '11 篇 created: 2023-09-12', sub: 'Bass on Top · Kyoto · …', edge: 'created:' },
      { name: '2023 Japan Trip.md', sub: 'start: 2023-09-12 · end: 09-30', edge: 'start:' },
      { name: '2023-09-12 Meeting with Steph.md', sub: '文件名含该日期', edge: 'file.name:' },
      { name: '（无）', sub: '没有笔记出链指向这篇日记', edge: 'file.links:', dim: true },
    ],
    host: { title: 'Daily/2023-09-12.md', lines: ['## Notes', '', '![[Daily.base]]'] },
    base: { title: 'Daily.base', lines: ['filters:', '  or:', '    - file.name.contains(', '        this.file.name)', '    - created.toString()', '        .contains(…)', '    - start / end / links'] },
    result: { title: '13 行', lines: ['11 + 1 + 1', '', '视图再排除自己：', 'file.name !=', '  this.file.name'] },
    embed: '![[Daily.base]]',
    thisLabel: 'this.file.name = "2023-09-12"',
    caption: ['日期页与类型页是同一个回路，只是这里比的是字符串而不是边——','因为日期没有独立节点，日记页自己就是那个参数。'],
  },
  {
    key: 'loose',
    label: '不嵌入：直接打开 base',
    objects: [],
    host: { title: '（无宿主）', lines: ['双击 Genre.base', '在主内容区打开'] },
    base: { title: 'Genre.base', lines: ['list(genre).contains(this)'] },
    result: { title: '空表 · 0 行', lines: ['没有任何笔记的 genre', '指向一个 .base 文件'] },
    embed: '—',
    thisLabel: 'this = Genre.base 自己（回路断了）',
    thisBroken: true,
    caption: ['回路断在这里：this 只在嵌入态指向宿主。','看到莫名空表，第一件事是确认这张表此刻挂在谁身上。'],
  },
];

const L = {
  objX: 20,
  objW: 250,
  hostX: 372,
  hostW: 236,
  baseX: 712,
  baseW: 252,
  resX: 1052,
  resW: 176,
  midY: 250,
};

function boxH(lines: string[]) {
  return 44 + lines.length * 15;
}

export default function KepanoLoop() {
  const { tokens } = useHostTheme();
  const [k, setK] = useCanvasState<Key>('scenario', 'scifi');
  const s = SCENARIOS.find((x) => x.key === k) || SCENARIOS[0];

  const line = tokens.stroke.secondary;
  const soft = tokens.stroke.tertiary;
  const fillBox = tokens.bg.panel;
  const fillSoft = tokens.bg.elevated;
  const tMain = tokens.text.primary;
  const tSub = tokens.text.secondary;
  const tDim = tokens.text.tertiary;
  const acc = tokens.accent.primary;
  const bad = tokens.status.danger;

  const hostH = boxH(s.host.lines);
  const baseH = boxH(s.base.lines);
  const resH = boxH(s.result.lines);
  const hostY = L.midY - hostH / 2;
  const baseY = L.midY - baseH / 2;
  const resY = L.midY - resH / 2;

  const objY = (i: number) => 74 + i * 96;

  const Box = (p: { x: number; y: number; w: number; h: number; title: string; lines: string[]; tone?: string; dashed?: boolean }) => (
    <g opacity={p.tone === 'dim' ? 0.45 : 1}>
      <rect
        x={p.x}
        y={p.y}
        width={p.w}
        height={p.h}
        rx={7}
        fill={p.tone === 'bad' ? tokens.status.dangerBg : fillBox}
        stroke={p.tone === 'bad' ? bad : p.tone === 'accent' ? acc : line}
        strokeWidth={p.tone === 'accent' ? 1.8 : 1}
        strokeDasharray={p.dashed ? '5 4' : undefined}
      />
      <text x={p.x + 12} y={p.y + 20} fill={tMain} fontSize={12.5} fontWeight={600}>
        {p.title}
      </text>
      {p.lines.map((ln, i) => (
        <text key={i} x={p.x + 12} y={p.y + 38 + i * 15} fill={ln.startsWith('!') || ln.includes('contains') ? acc : tSub} fontSize={11}>
          {ln}
        </text>
      ))}
    </g>
  );

  return (
    <Stack gap={16}>
      <Stack gap={4}>
        <H1>kepano 库的回路：对象 → 边 → 宿主 → base → 表</H1>
        <Text tone="secondary" size="small">
          实线 = 数据在走（边、嵌入）；虚线 = 参数在回传（this）。点下面任一宿主，整张图换成那条回路。
        </Text>
      </Stack>

      <Row gap={8} wrap>
        {SCENARIOS.map((x) => (
          <Tag key={x.key} active={x.key === k} tone={x.key === k ? 'primary' : 'neutral'} onClick={() => setK(x.key)}>
            {x.label}
          </Tag>
        ))}
      </Row>

      <ZoomableViewport initialZoom={1} minZoom={0.6} maxZoom={2.4}>
        <svg viewBox="0 0 1248 560" width="100%" style={{ display: 'block' }}>
          <defs>
            <marker id="aAcc" markerWidth="9" markerHeight="9" refX="7" refY="3" orient="auto">
              <path d="M0,0 L7,3 L0,6 z" fill={acc} />
            </marker>
            <marker id="aSoft" markerWidth="9" markerHeight="9" refX="7" refY="3" orient="auto">
              <path d="M0,0 L7,3 L0,6 z" fill={tDim} />
            </marker>
            <marker id="aBad" markerWidth="9" markerHeight="9" refX="7" refY="3" orient="auto">
              <path d="M0,0 L7,3 L0,6 z" fill={bad} />
            </marker>
          </defs>

          {/* 四列标题 */}
          <text x={L.objX} y={30} fill={tDim} fontSize={11.5} fontWeight={600}>
            ① 对象层 · 数据
          </text>
          <text x={L.hostX} y={30} fill={tDim} fontSize={11.5} fontWeight={600}>
            ② 宿主节点 · 提供参数
          </text>
          <text x={L.baseX} y={30} fill={tDim} fontSize={11.5} fontWeight={600}>
            ③ base · 查询（不认识宿主）
          </text>
          <text x={L.resX} y={30} fill={tDim} fontSize={11.5} fontWeight={600}>
            ④ 渲染结果
          </text>

          {/* 对象 → 宿主 */}
          {s.objects.map((o, i) => {
            const y = objY(i);
            const x1 = L.objX + L.objW;
            const y1 = y + 34;
            const x2 = L.hostX - 4;
            const y2 = L.midY + (i - (s.objects.length - 1) / 2) * 12;
            return (
              <g key={o.name} opacity={o.dim ? 0.4 : 1}>
                <Box x={L.objX} y={y} w={L.objW} h={80} title={o.name} lines={[o.sub, o.edge]} tone={o.dim ? 'dim' : undefined} />
                <path
                  d={`M ${x1} ${y1} C ${x1 + 58} ${y1}, ${x2 - 66} ${y2}, ${x2} ${y2}`}
                  fill="none"
                  stroke={o.dim ? soft : acc}
                  strokeWidth={o.dim ? 1 : 1.6}
                  strokeDasharray={o.dim ? '4 4' : undefined}
                  markerEnd={o.dim ? 'url(#aSoft)' : 'url(#aAcc)'}
                />
              </g>
            );
          })}
          {s.objects.length === 0 && (
            <Box x={L.objX} y={140} w={L.objW} h={70} title='（这一格空着）' lines={['没有任何对象命中', '因为回路里没有宿主']} tone="dim" />
          )}

          {/* 宿主 → base */}
          <Box x={L.hostX} y={hostY} w={L.hostW} h={hostH} title={s.host.title} lines={s.host.lines} tone={s.thisBroken ? 'dim' : 'accent'} />
          <path
            d={`M ${L.hostX + L.hostW} ${L.midY} L ${L.baseX - 4} ${L.midY}`}
            fill="none"
            stroke={acc}
            strokeWidth={1.8}
            markerEnd="url(#aAcc)"
          />
          <text x={(L.hostX + L.hostW + L.baseX) / 2} y={L.midY - 10} fill={tSub} fontSize={10.5} textAnchor="middle">
            {s.embed}
          </text>

          {/* base → 结果 */}
          <Box x={L.baseX} y={baseY} w={L.baseW} h={baseH} title={s.base.title} lines={s.base.lines} />
          <path d={`M ${L.baseX + L.baseW} ${L.midY} L ${L.resX - 4} ${L.midY}`} fill="none" stroke={acc} strokeWidth={1.8} markerEnd="url(#aAcc)" />
          <Box x={L.resX} y={resY} w={L.resW} h={resH} title={s.result.title} lines={s.result.lines} tone="accent" />

          {/* base ⇢ 宿主：this 回传 */}
          <path
            d={`M ${L.baseX + 40} ${baseY + baseH} C ${L.baseX - 30} ${baseY + baseH + 74}, ${L.hostX + L.hostW + 40} ${hostY + hostH + 74}, ${L.hostX + 60} ${hostY + hostH + 2}`}
            fill="none"
            stroke={s.thisBroken ? bad : tDim}
            strokeWidth={1.5}
            strokeDasharray="6 5"
            markerEnd={s.thisBroken ? 'url(#aBad)' : 'url(#aSoft)'}
          />
          <text x={(L.hostX + L.hostW + L.baseX) / 2} y={Math.max(hostY + hostH, baseY + baseH) + 76} fill={s.thisBroken ? bad : tSub} fontSize={11} textAnchor="middle">
            {s.thisBroken ? '✗ ' : '↺ '}
            {s.thisLabel}
          </text>

          {/* 图注 */}
          <text x={L.objX} y={516} fill={tSub} fontSize={11.5}>
            {s.caption[0]}
          </text>
          <text x={L.objX} y={534} fill={tSub} fontSize={11.5}>
            {s.caption[1]}
          </text>
        </svg>
      </ZoomableViewport>

      <Callout tone="info" title="读这张图的唯一要点">
        箭头是单向的：对象不认识 base，base 也不认识对象。把它们连起来的是宿主节点这一格——它既被对象的边指过来，又把自身当作 this 交给 base。所以新增一张清单永远不用改数据，新增一篇笔记也永远不用改清单。
      </Callout>

      <Divider />

      <Stack gap={8}>
        <H2>同一个回路，三种写法（差别只在 filter 里写不写 this）</H2>
        <Table
          headers={['种类', 'filter 写法', '语义', '挂在哪', '仓库实例']}
          rows={[
            ['全集', 'categories.contains(link("Movies"))', '所有电影，类名写死', 'Categories/Movies.md', 'Movies.base 顶层'],
            ['节点', 'list(genre).contains(this)', '指向「我」的那些', 'References/Sci-fi.md', 'Genre.base、Movies.base#Genre'],
            ['镜头', '上面任一种 + 额外条件', '同批数据的另一切法', '任意页', 'Movies.base#Favorites（rating > 6）、#Last seen（last 非空 + limit 20）'],
          ]}
          density="compact"
        />
        <Text size="small" tone="secondary">
          所以「报表」不是一个文件，是同一个 base 里的一个 view。Movies.base 九个 view = 看同一批电影的九种立场。
        </Text>
      </Stack>

      <CollapsibleSection title="模板与它生成的节点页：逐字相同" defaultOpen={false}>
        <svg viewBox="0 0 1248 190" width="100%" style={{ display: 'block' }}>
          <rect x={20} y={16} width={430} height={120} rx={7} fill={fillSoft} stroke={line} />
          <text x={34} y={38} fill={tMain} fontSize={12.5} fontWeight={600}>
            Templates/Genre Template.md
          </text>
          {['---', 'tags:', '  - genres', '---', '![[Genre.base]]'].map((l, i) => (
            <text key={i} x={34} y={58 + i * 15} fill={i === 4 ? acc : tSub} fontSize={11}>
              {l}
            </text>
          ))}
          <path d="M 460 76 L 560 76" fill="none" stroke={acc} strokeWidth={1.8} markerEnd="url(#aAcc)" />
          <text x={510} y={64} fill={tSub} fontSize={10.5} textAnchor="middle">
            插入 + 改名
          </text>
          <rect x={570} y={16} width={430} height={120} rx={7} fill={fillBox} stroke={acc} strokeWidth={1.8} />
          <text x={584} y={38} fill={tMain} fontSize={12.5} fontWeight={600}>
            References/Sci-fi.md（生成后）
          </text>
          {['---', 'tags:', '  - genres', '---', '![[Genre.base]]'].map((l, i) => (
            <text key={i} x={584} y={58 + i * 15} fill={i === 4 ? acc : tSub} fontSize={11}>
              {l}
            </text>
          ))}
          <text x={20} y={168} fill={tSub} fontSize={11.5}>
            模板里没有任何数据——它只是「把一个新节点接进图里」这个动作。此后任何笔记写了 genre: [[Sci-fi]]，自动出现在这页上，而那边不需要知道这页存在。
          </text>
        </svg>
      </CollapsibleSection>

      <CollapsibleSection title="代价与边界（这个回路必然带来的四件事）" defaultOpen={false}>
        <Table
          headers={['限制', '后果', '仓库里怎么绕']}
          rows={[
            ['Bases 公式无跨行 join', '不能直接问「谁和我说的是同一批东西」', 'Related.base 用 list(this.file.links).filter(list(file.links).containsAny(value)) 求边交集近似'],
            ['this 只在嵌入态有意义', '单独打开 base 会静默出空表（见上面第 5 个宿主）', '无解，靠使用习惯'],
            ['没有 from 来源子句', 'filters 每次扫全库', '靠 filter 收窄，库大了性能会掉'],
            ['file.backlinks / file.properties 不自动刷新', '改库后视图不更新', '重开视图；能反查就用 file.hasLink(this)'],
          ]}
          density="compact"
        />
      </CollapsibleSection>

      <CollapsibleSection title="自检三问（先自己想，再展开）" defaultOpen={false}>
        <Stack gap={8}>
          <Text weight="medium">1. 为什么 Blade Runner.md 正文是空的？</Text>
          <Text size="small" tone="secondary">
            它只需要画出自己的边；它出现在哪些清单里是查询算出来的，不是写出来的。
          </Text>
          <Text weight="medium">2. 新增一个「导演页」要动几篇电影笔记？</Text>
          <Text size="small" tone="secondary">
            零。插 Director Template、命名 Ridley Scott，此后写了 director: [[Ridley Scott]] 的电影自动进表。
          </Text>
          <Text weight="medium">3. 把 Sci-fi 改名成「科幻」会丢东西吗？</Text>
          <Text size="small" tone="secondary">
            不丢。边是引用不是文字，改名自动跟随所有指向它的链接——这正是它强于「按标签名匹配字符串」的地方。
          </Text>
        </Stack>
      </CollapsibleSection>

      <Text size="small" style={{ color: tokens.text.tertiary }}>
        数据全部来自 kepano-obsidian 真实文件（本机 clone，main@2026-01-08）：Sci-fi 三条边、Kevin Kelly 三条边、Daily 命中 13 篇（created 11 + start 1 + 文件名 1）。统计：30 个 .base / 75 个 view / 18 个嵌 base 的模板 / 44 处 contains(this) 类筛选 / 0 处 ```base 代码块 / 0 个社区插件。
      </Text>
    </Stack>
  );
}

import {
  Callout,
  Card,
  CardBody,
  CardHeader,
  Code,
  CollapsibleSection,
  Divider,
  Grid,
  H1,
  H2,
  H3,
  Pill,
  Row,
  Stack,
  Table,
  Tag,
  Text,
  useCanvasState,
  useHostTheme,
} from 'qoder/canvas';

type HostKey = 'scifi' | 'jazz' | 'kk' | 'daily' | 'loose';

interface HostCase {
  key: HostKey;
  label: string;
  noteFile: string;
  noteBody: string;
  baseFile: string;
  filterLine: string;
  resolvedLine: string;
  headers: string[];
  rows: string[][];
  point: string;
}

const HOSTS: HostCase[] = [
  {
    key: 'scifi',
    label: 'Sci-fi（类型页）',
    noteFile: 'References/Sci-fi.md',
    noteBody: '---\ntags:\n  - genres\n---\n![[Genre.base]]',
    baseFile: 'Templates/Bases/Genre.base（整表顶层 filter）',
    filterLine: 'list(genre).contains(this)',
    resolvedLine: 'list(genre).contains([[Sci-fi]])',
    headers: ['命中的文件', '它自己的 categories', '它画的边'],
    rows: [
      ['References/Blade Runner.md', 'Movies', 'genre: [[Sci-fi]] · year 1982'],
      ['References/Futurama.md', 'Shows', 'genre: [[Sci-fi]] · rating 7'],
      ['References/The Machine Stops.md', 'Books', 'genre: [[Sci-fi]] · year 1909'],
    ],
    point: '一张表横跨电影 / 剧集 / 书籍三个类——因为筛的是边，不是类。这就是它比「按文件夹列清单」强的地方：Sci-fi 页不需要知道有「电影」这个概念存在。',
  },
  {
    key: 'jazz',
    label: 'Jazz（另一张类型页）',
    noteFile: 'References/Jazz.md',
    noteBody: '---\ntags:\n  - music/genres\n---\n![[Albums.base#Genre]]',
    baseFile: 'Templates/Bases/Albums.base → 视图 Genre',
    filterLine: 'list(genre).contains(this)',
    resolvedLine: 'list(genre).contains([[Jazz]])',
    headers: ['命中的文件', '它自己的 categories', '它画的边'],
    rows: [
      ['References/Bass on Top.md', 'Albums', 'genre: [[Jazz]] · artist: [[Paul Chambers]] · 1957'],
    ],
    point: '同一个句式 contains(this)，换一篇宿主、换一份 base，答案就换一批。base 是函数，宿主是入参。',
  },
  {
    key: 'kk',
    label: 'Kevin Kelly（对象主页）',
    noteFile: 'References/Kevin Kelly.md',
    noteBody: '---\ncategories: ["[[People]]"]\ntype: ["[[Authors]]"]\ncreated: 2023-09-12\n---\n![[Books.base#Author]]\n![[Clippings.base#Author]]\n![[Podcast episodes.base#Guest]]',
    baseFile: '三份 base 的三个视图，拼成一页',
    filterLine: 'list(author).contains(this) ／ list(guests).contains(this)',
    resolvedLine: '三条边各查一次，各自成表',
    headers: ['表', '视图', '命中'],
    rows: [
      ['Books.base', 'Author', 'References/Out of Control.md（author: [[Kevin Kelly]]，1992）'],
      ['Clippings.base', 'Author', 'Clippings/68 Bits of Unsolicited Advice.md（author: [[Kevin Kelly]]）'],
      ['Podcast episodes.base', 'Guest', 'References/Well Made 145 Kevin Kelly.md（guests: [[Kevin Kelly]]，#145）'],
    ],
    point: '所谓「人物主页」不是一篇写出来的文章，是三张表的拼接：他写的、别人剪的、他上过的节目。他本人那篇笔记一个字都不用写。',
  },
  {
    key: 'daily',
    label: '2023-09-12（日记页）',
    noteFile: 'Daily/2023-09-12.md',
    noteBody: '## Notes\n\n![[Daily.base]]',
    baseFile: 'Templates/Bases/Daily.base',
    filterLine: 'or: 文件名含 this ／ created 含 this ／ start 含 this ／ end 含 this ／ 出链含 this',
    resolvedLine: 'this.file.name = "2023-09-12"',
    headers: ['命中方式', '文件数', '例子'],
    rows: [
      ['created 属性含该日期', '11', 'Bass on Top.md · Kyoto.md · Out of Control.md · Fushimi Inari.md …'],
      ['start / end 含该日期', '1', 'Notes/2023 Japan Trip.md（start: 2023-09-12）'],
      ['文件名含该日期', '1', 'Notes/2023-09-12 Meeting with Steph.md'],
      ['出链指向这篇日记', '0', '（示例库里没有这种边）'],
      ['视图再排除自己', '−1', 'Daily/2023-09-12.md 不出现在自己的结果里'],
    ],
    point: '日期页与类型页是同一个模式的两个实例：宿主给参数、base 出结果。区别只在类型靠边匹配、日期靠字符串包含——因为日期没有独立节点，日记页自己就是那个节点。',
  },
  {
    key: 'loose',
    label: '不嵌入：直接在主区打开 base',
    noteFile: '（无宿主）',
    noteBody: '双击 Templates/Bases/Genre.base 打开',
    baseFile: 'Templates/Bases/Genre.base',
    filterLine: 'list(genre).contains(this)',
    resolvedLine: 'this = Genre.base 这个文件本身',
    headers: ['结果', '原因'],
    rows: [
      ['空表', '没有任何笔记的 genre 指向一个 .base 文件'],
    ],
    point: 'this 只在嵌入态指向宿主。看到莫名空表或怪结果，第一件事是确认这张表此刻挂在谁身上——这是这套机制唯一反直觉的地方。',
  },
];

function Pre(props: { text: string; dim?: boolean }) {
  const { tokens } = useHostTheme();
  return (
    <Code
      style={{
        display: 'block',
        whiteSpace: 'pre',
        padding: '10px 12px',
        borderRadius: 6,
        background: tokens.bg.panel,
        color: props.dim ? tokens.text.secondary : tokens.text.primary,
        fontSize: 12,
        lineHeight: 1.6,
      }}
    >
      {props.text}
    </Code>
  );
}

function RolePill(props: { role: string; what: string }) {
  return (
    <Row gap={6} align="center">
      <Pill tone="primary">{props.role}</Pill>
      <Text size="small" tone="secondary">{props.what}</Text>
    </Row>
  );
}

export default function KepanoVaultLogic() {
  const { tokens } = useHostTheme();
  const [host, setHost] = useCanvasState<HostKey>('host', 'scifi');
  const active = HOSTS.find((h) => h.key === host) || HOSTS[0];

  return (
    <Stack gap={20}>
      <Stack gap={6}>
        <H1>kepano 库的内在逻辑</H1>
        <Text tone="secondary">
          数据全部取自 kepano-obsidian 仓库真实文件（本机 clone，main@2026-01-08），不是示意图。
        </Text>
      </Stack>

      <Callout tone="info" title="一句话">
        不维护清单，只维护关系；清单永远是关系的投影。
      </Callout>

      <Card>
        <CardHeader title="五个角色，各管一件事" />
        <CardBody>
          <Grid columns={2} gap={12}>
            <RolePill role="文件夹" what="只决定写到哪：Daily / References / Notes / Clippings，不表达归属" />
            <RolePill role="frontmatter 链接" what="图的边：categories、genre、director、author、loc、type…" />
            <RolePill role=".base" what="投影方式：一份 filter + 若干视图，30 个文件" />
            <RolePill role="view" what="镜头：同一批数据的另一种切法，全库 75 个" />
            <RolePill role="模板" what="把一个新节点接进图里的动作，18 个嵌 base" />
            <RolePill role="this" what="入参：这张表此刻挂在谁身上" />
          </Grid>
        </CardBody>
      </Card>

      <Stack gap={10}>
        <H2>① 同一份 base，换宿主就换答案</H2>
        <Text tone="secondary" size="small">
          点下面任意一个宿主笔记，看 base 收到的 this 与命中结果。
        </Text>
        <Row gap={8} wrap>
          {HOSTS.map((h) => (
            <Tag
              key={h.key}
              active={h.key === host}
              tone={h.key === host ? 'primary' : 'neutral'}
              onClick={() => setHost(h.key)}
            >
              {h.label}
            </Tag>
          ))}
        </Row>

        <Card>
          <CardHeader
            title={<Text weight="semibold">{active.noteFile}</Text>}
            trailing={<Pill tone="neutral">{active.baseFile}</Pill>}
          />
          <CardBody>
            <Grid columns="1fr 1.25fr" gap={16}>
              <Stack gap={10}>
                <H3>这篇笔记的全部内容</H3>
                <Pre text={active.noteBody} />
                <H3>base 收到的查询</H3>
                <Pre text={active.filterLine} />
                <H3>this 代入后</H3>
                <Pre text={active.resolvedLine} dim />
              </Stack>
              <Stack gap={10}>
                <H3>渲染出来的表</H3>
                <Table headers={active.headers} rows={active.rows} density="compact" />
                <Callout tone="success" title="这一格说明什么">
                  {active.point}
                </Callout>
              </Stack>
            </Grid>
          </CardBody>
        </Card>
      </Stack>

      <Divider />

      <Stack gap={10}>
        <H2>② 三层分离：数据、关系、视图</H2>
        <Grid columns={3} gap={12}>
          <Card>
            <CardHeader title="数据层 = 对象" />
            <CardBody>
              <Stack gap={6}>
                <Text size="small">Blade Runner.md、Kyoto.md、Bass on Top.md…</Text>
                <Text size="small" tone="secondary">
                  正文大多空白，只声明「我是什么、我和谁有关」。库里大量笔记正文是空的，这不是没写完。
                </Text>
              </Stack>
            </CardBody>
          </Card>
          <Card>
            <CardHeader title="关系层 = 边" />
            <CardBody>
              <Stack gap={6}>
                <Pre text={'genre:\n  - "[[Sci-fi]]"\ndirector:\n  - "[[Ridley Scott]]"'} />
                <Text size="small" tone="secondary">
                  值写成双链，指向真实存在的另一篇笔记。所以属性不是标签，是从这个对象往外画的边。
                </Text>
              </Stack>
            </CardBody>
          </Card>
          <Card>
            <CardHeader title="视图层 = 投影" />
            <CardBody>
              <Stack gap={6}>
                <Text size="small">30 个 .base / 75 个 view / 46 处嵌入</Text>
                <Text size="small" tone="secondary">
                  视图里不写内容，只写怎么筛。删掉任何一张表都不丢数据，因为数据在对象那边。
                </Text>
              </Stack>
            </CardBody>
          </Card>
        </Grid>
      </Stack>

      <Stack gap={10}>
        <H2>③ 三种表，差别只在 filter 里写不写 this</H2>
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
          所以「报表」不是一个文件，是一个 base 里的一个 view。Movies.base 九个 view = 看同一批电影的九种立场（演员 / 导演 / 类型 / 原声 / 影院 / 待看 / 最爱 / 最近看过 / 全部）。
        </Text>
      </Stack>

      <Callout tone="warning" title="两个隐形前提（缺了整套就不成立）">
        <Stack gap={4}>
          <Text size="small">1. 写入时把值做成可比较的形状：模板里 created: {'{{date}}'} 在插入瞬间被替换成真实日期；.obsidian/types.json 把 created 钉成 date、rating 钉成 number。</Text>
          <Text size="small">2. 于是 last &gt; now() - "60d"、按 created 排序、(now()-birthday).years.floor() 这类表达式才有意义——查询侧的聪明，全靠写入侧先老实。</Text>
        </Stack>
      </Callout>

      <Stack gap={10}>
        <H2>④ 模板不是「套格式」，是「接一个新节点进图」</H2>
        <Grid columns="1fr 1fr" gap={12}>
          <Card>
            <CardHeader title="Templates/Genre Template.md" />
            <CardBody>
              <Pre text={'---\ntags:\n  - genres\n---\n![[Genre.base]]'} />
            </CardBody>
          </Card>
          <Card>
            <CardHeader title="References/Sci-fi.md（插完改名后）" />
            <CardBody>
              <Pre text={'---\ntags:\n  - genres\n---\n![[Genre.base]]'} />
            </CardBody>
          </Card>
        </Grid>
        <Text size="small" tone="secondary">
          两份文件逐字相同——模板里没有任何数据，它只是「新建一个类型页」这个动作。插模板 → 命名 Sci-fi → 节点存在了；此后任何电影只要写 genre: [[Sci-fi]]，自动出现在这页上，而电影那边不需要知道这页存在。
        </Text>
      </Stack>

      <CollapsibleSection title="⑤ 代价与边界（这套逻辑必然带来的四件事）" defaultOpen={false}>
        <Table
          headers={['限制', '后果', '仓库里怎么绕']}
          rows={[
            ['Bases 公式无跨行 join', '不能直接问「谁和我说的是同一批东西」', 'Related.base 用 list(this.file.links).filter(list(file.links).containsAny(value)) 求边交集近似'],
            ['this 只在嵌入态有意义', '单独打开 base 会静默出空表', '无解，靠使用习惯（见 ① 最后一格）'],
            ['没有 from 来源子句', 'filters 每次扫全库', '靠 filter 收窄；库大了性能会掉'],
            ['file.backlinks / file.properties 不自动刷新', '改库后视图不更新', '重开视图；能反查就用 file.hasLink(this) 而非 backlinks'],
          ]}
          density="compact"
        />
      </CollapsibleSection>

      <CollapsibleSection title="⑥ 自检三问（先自己想，再展开）" defaultOpen={false}>
        <Stack gap={10}>
          <Stack gap={4}>
            <Text weight="medium">1. 为什么 Blade Runner.md 正文是空的？</Text>
            <Text size="small" tone="secondary">
              因为它只需要声明自己的边；它出现在哪些清单里是查询算出来的，不是写出来的。
            </Text>
          </Stack>
          <Stack gap={4}>
            <Text weight="medium">2. 新增一个「导演页」要动几篇电影笔记？</Text>
            <Text size="small" tone="secondary">
              零。插 Director Template、命名 Ridley Scott，此后写了 director: [[Ridley Scott]] 的电影自动进表。
            </Text>
          </Stack>
          <Stack gap={4}>
            <Text weight="medium">3. 把 Sci-fi 改名成「科幻」会丢东西吗？</Text>
            <Text size="small" tone="secondary">
              不丢。边是引用不是文字，Obsidian 改名自动跟随所有指向它的链接——这正是它强于「按标签名匹配字符串」的地方。
            </Text>
          </Stack>
        </Stack>
      </CollapsibleSection>

      <Divider />
      <Text size="small" style={{ color: tokens.text.tertiary }}>
        取证：本机 git clone kepano-obsidian（4.7k stars / MIT / main@2026-01-08）逐文件实读；统计口径 30 个 .base、75 个 view、18 个嵌 base 的模板、21 个 Categories 页、44 处 contains(this) 类筛选、0 处 ```base 代码块、0 个社区插件。
      </Text>
    </Stack>
  );
}

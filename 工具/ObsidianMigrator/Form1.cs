using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ObsidianMigrator
{
    public partial class Form1 : Form
    {
        // ─── Win32 API：设置 TreeView 复选框状态（含半选） ──────────────────
        private const int TV_FIRST = 0x1100;
        private const int TVM_SETITEMA = TV_FIRST + 13;
        private const int TVIF_HANDLE = 0x0010;
        private const int TVIF_STATE = 0x0008;
        private const int TVIS_STATEIMAGEMASK = 0xF000;

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        private struct TVITEM
        {
            public int mask;
            public IntPtr hItem;
            public int state;
            public int stateMask;
            [MarshalAs(UnmanagedType.LPTStr)]
            public string pszText;
            public int cchTextMax;
            public int iImage;
            public int iSelectedImage;
            public int cChildren;
            public IntPtr lParam;
        }

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, ref TVITEM lParam);

        private static void SetNodeCheckState(TreeNode node, int stateImageIndex)
        {
            TVITEM tvi = new TVITEM();
            tvi.mask = TVIF_HANDLE | TVIF_STATE;
            tvi.hItem = node.Handle;
            tvi.stateMask = TVIS_STATEIMAGEMASK;
            tvi.state = stateImageIndex << 12;
            SendMessage(node.TreeView.Handle, TVM_SETITEMA, IntPtr.Zero, ref tvi);
        }

        // ─── 字段 ──────────────────────────────────────────────────────────
        private string _srcPath = "";
        private string _dstPath = "";
        private string _srcAttPath = "";
        private string _dstAttPath = "";
        private string _selectedDstFolder = "";

        public Form1()
        {
            InitializeComponent();
            srcTreeView.AfterCheck += srcTreeView_AfterCheck;
            dstTreeView.AfterSelect += dstTreeView_AfterSelect;
            UpdateSelectedCount();
        }

        // ─── 复选框联动：子节点跟着父节点走，父节点根据子节点更新状态 ──────

        private void srcTreeView_AfterCheck(object sender, TreeViewEventArgs e)
        {
            // 防止递归触发
            if (e.Action == TreeViewAction.Unknown) return;

            srcTreeView.BeginUpdate();

            TreeNode node = e.Node;

            if (node.Nodes.Count > 0)
            {
                // 文件夹：勾选/取消 → 所有子节点跟着变
                SetSubtreeCheckState(node, node.Checked);
            }

            // 向上更新父节点状态
            UpdateParentCheckState(node);

            srcTreeView.EndUpdate();
            UpdateSelectedCount();
        }

        private void SetSubtreeCheckState(TreeNode parent, bool isChecked)
        {
            foreach (TreeNode child in parent.Nodes)
            {
                child.Checked = isChecked;
                if (child.Nodes.Count > 0)
                    SetSubtreeCheckState(child, isChecked);
            }
        }

        private void UpdateParentCheckState(TreeNode child)
        {
            TreeNode parent = child.Parent;
            if (parent == null) return;

            int checkedCount = 0;
            int totalCount = parent.Nodes.Count;
            foreach (TreeNode cn in parent.Nodes)
            {
                if (cn.Checked) checkedCount++;
            }

            if (checkedCount == 0)
            {
                parent.Checked = false;
                SetNodeCheckState(parent, 1); // unchecked
            }
            else if (checkedCount == totalCount)
            {
                parent.Checked = true;
                SetNodeCheckState(parent, 2); // checked
            }
            else
            {
                parent.Checked = false;
                SetNodeCheckState(parent, 3); // indeterminate (half-checked)
            }

            if (parent.Parent != null)
                UpdateParentCheckState(parent);
        }

        // ─── 获取所有勾选的文件节点 ─────────────────────────────────────────

        private List<TreeNode> GetCheckedFiles()
        {
            var result = new List<TreeNode>();
            foreach (TreeNode node in srcTreeView.Nodes)
                CollectCheckedFiles(node, result);
            return result;
        }

        private void CollectCheckedFiles(TreeNode node, List<TreeNode> result)
        {
            if (node.Checked && node.Nodes.Count == 0)
                result.Add(node);
            foreach (TreeNode child in node.Nodes)
                CollectCheckedFiles(child, result);
        }

        private void UpdateSelectedCount()
        {
            lblSelectedCount.Text = GetCheckedFiles().Count + " 个已选";
        }

        // ─── 目标树：点击文件夹选中目标位置 ──────────────────────────────────

        private void dstTreeView_AfterSelect(object sender, TreeViewEventArgs e)
        {
            TreeNode node = e.Node;
            // 只有文件夹节点（有子节点）才算有效目标
            if (node.Nodes.Count > 0)
            {
                string folderPath = node.Tag != null ? node.Tag.ToString() : "";
                _selectedDstFolder = folderPath;

                // 显示相对路径（相对于目标 Vault 根目录）
                string displayPath = folderPath;
                if (!string.IsNullOrEmpty(_dstPath) && folderPath.StartsWith(_dstPath))
                    displayPath = folderPath.Substring(_dstPath.Length + 1).Replace('\\', '/');

                if (string.IsNullOrEmpty(displayPath))
                    displayPath = "(Vault 根目录)";

                lblTargetFolder.Text = "目标位置: " + displayPath;
                lblTargetFolder.ForeColor = Color.FromArgb(30, 136, 229);
            }
            else
            {
                // 选中的是文件节点，提示用户选文件夹
                _selectedDstFolder = "";
                lblTargetFolder.Text = "目标位置: （请在下方选择文件夹）";
                lblTargetFolder.ForeColor = Color.FromArgb(80, 80, 80);
            }
        }

        // ─── 配置文件读取 ──────────────────────────────────────────────────

        private void AutoReadAppJson(string vaultPath, out string attachmentFolder, out string newFileLocation)
        {
            attachmentFolder = "";
            newFileLocation = "";
            try
            {
                string appJsonPath = Path.Combine(vaultPath, ".obsidian", "app.json");
                if (File.Exists(appJsonPath))
                {
                    string content = File.ReadAllText(appJsonPath, Encoding.UTF8);
                    string attMatch = Regex.Match(content, @"""attachmentFolderPath""\s*:\s*""([^""]*)""").Groups[1].Value;
                    string locMatch = Regex.Match(content, @"""newFileLocation""\s*:\s*""([^""]*)""").Groups[1].Value;
                    if (!string.IsNullOrEmpty(attMatch))
                        attachmentFolder = attMatch;
                    if (!string.IsNullOrEmpty(locMatch))
                        newFileLocation = locMatch;
                }
            }
            catch (Exception ex)
            {
                AppendLog("解析 app.json 失败: " + ex.Message, LogColor.Warning);
            }
        }

        // ─── 源 Vault ──────────────────────────────────────────────────────

        private void btnSelectSrc_Click(object sender, EventArgs e)
        {
            using (var fbd = new FolderBrowserDialog())
            {
                fbd.Description = "选择源 Vault 根目录";
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    _srcPath = fbd.SelectedPath;
                    tbSrcPath.Text = _srcPath;
                    lblSrcInfo.Text = "✓ 已选择";
                    lblSrcInfo.ForeColor = Color.Green;

                    AutoReadAppJson(_srcPath, out _srcAttPath, out _);
                    tbSrcAttPath.Text = _srcAttPath;

                    LoadSrcTree();
                }
            }
        }

        // ─── 目标 Vault ────────────────────────────────────────────────────

        private void btnSelectDst_Click(object sender, EventArgs e)
        {
            using (var fbd = new FolderBrowserDialog())
            {
                fbd.Description = "选择目标 Vault 根目录";
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    _dstPath = fbd.SelectedPath;
                    tbDstPath.Text = _dstPath;
                    lblDstInfo.Text = "✓ 已选择";
                    lblDstInfo.ForeColor = Color.Green;

                    AutoReadAppJson(_dstPath, out _dstAttPath, out _);
                    tbDstAttPath.Text = _dstAttPath;

                    LoadDstTree();
                }
            }
        }

        // ─── 树加载 ─────────────────────────────────────────────────────────

        private void LoadSrcTree()
        {
            srcTreeView.BeginUpdate();
            srcTreeView.Nodes.Clear();

            TreeNode rootNode = new TreeNode(Path.GetFileName(_srcPath));
            rootNode.Tag = _srcPath;
            srcTreeView.Nodes.Add(rootNode);

            BuildTreeNodes(rootNode, _srcPath, _srcPath);
            rootNode.Expand();
            srcTreeView.EndUpdate();
            UpdateSelectedCount();
        }

        private void LoadDstTree()
        {
            dstTreeView.BeginUpdate();
            dstTreeView.Nodes.Clear();

            TreeNode rootNode = new TreeNode(Path.GetFileName(_dstPath));
            rootNode.Tag = _dstPath;
            dstTreeView.Nodes.Add(rootNode);

            BuildTreeNodes(rootNode, _dstPath, _dstPath);
            rootNode.Expand();
            dstTreeView.EndUpdate();
        }

        // ─── 图片文件扩展名（用于过滤，不显示在文件树中） ────────────────────
        private static readonly HashSet<string> ImageExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".png", ".jpg", ".jpeg", ".gif", ".bmp", ".svg", ".ico", ".webp", ".tiff", ".tif"
        };

        /// <summary>
        /// 递归构建文件树节点
        /// 过滤规则：跳过以 . 开头的文件夹（如 .obsidian）、跳过图片文件
        /// </summary>
        private void BuildTreeNodes(TreeNode parent, string dir, string rootPath)
        {
            try
            {
                // 添加文件夹节点（过滤隐藏文件夹）
                foreach (string d in Directory.GetDirectories(dir).OrderBy(x => x))
                {
                    string name = Path.GetFileName(d);
                    if (name.StartsWith(".")) continue; // 跳过 .obsidian、.trash 等
                    TreeNode node = new TreeNode(name);
                    node.Tag = Path.Combine(dir, name);
                    parent.Nodes.Add(node);
                    BuildTreeNodes(node, d, rootPath); // 递归子目录
                }

                // 添加文件节点（过滤图片文件，附件由文档引用自动处理）
                foreach (string f in Directory.GetFiles(dir).OrderBy(x => x))
                {
                    string ext = Path.GetExtension(f);
                    if (ImageExtensions.Contains(ext)) continue; // 跳过图片，不显示

                    string name = Path.GetFileName(f);
                    string relPath = f.Substring(rootPath.Length + 1).Replace('\\', '/');
                    TreeNode node = new TreeNode(name);
                    node.Tag = f;
                    node.ToolTipText = relPath;
                    parent.Nodes.Add(node);
                }
            }
            catch (Exception) { }
        }

        // ─── 附件处理 ───────────────────────────────────────────────────────

        private string FindAttachment(string srcFilePath, string refPath)
        {
            if (string.IsNullOrEmpty(refPath)) return null;

            string fileName = Path.GetFileName(refPath);
            if (string.IsNullOrEmpty(fileName)) return null;

            // 策略1：相对于源文件所在目录解析
            string srcDir = Path.GetDirectoryName(srcFilePath);
            string relativeResolved = Path.GetFullPath(Path.Combine(srcDir, refPath));
            if (File.Exists(relativeResolved))
                return relativeResolved;

            // 策略2：相对于源 Vault 根目录解析
            string vaultResolved = Path.Combine(_srcPath, refPath);
            if (File.Exists(vaultResolved))
                return vaultResolved;

            // 策略3：源 Vault + 附件目录 + 文件名
            if (!string.IsNullOrEmpty(_srcAttPath))
            {
                string candidate = Path.Combine(_srcPath, _srcAttPath, fileName);
                if (File.Exists(candidate))
                    return candidate;
            }

            return null;
        }

        // ─── 冲突处理 ───────────────────────────────────────────────────────

        private enum ConflictAction { Skip, Rename, Overwrite }

        private ConflictAction ResolveConflict(string dstFilePath)
        {
            if (!File.Exists(dstFilePath))
                return ConflictAction.Overwrite;

            DialogResult dr = MessageBox.Show(this,
                "目标文件已存在，是否覆盖？\n\n" + dstFilePath,
                "文件冲突", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);

            if (dr == DialogResult.Yes) return ConflictAction.Overwrite;
            if (dr == DialogResult.Cancel) return ConflictAction.Skip;
            return ConflictAction.Rename;
        }

        // ─── 复制执行 ───────────────────────────────────────────────────────

        private async void btnExecute_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_srcPath) || string.IsNullOrEmpty(_dstPath))
            {
                MessageBox.Show(this, "请先选择源 Vault 和目标 Vault", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (string.IsNullOrEmpty(_selectedDstFolder))
            {
                MessageBox.Show(this, "请在右侧目标树中点击选择一个目标文件夹", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            List<TreeNode> checkedFiles = GetCheckedFiles();
            if (checkedFiles.Count == 0)
            {
                MessageBox.Show(this, "请先勾选要复制的文件", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            progressBar.Visible = true;
            progressBar.Value = 0;
            progressBar.Maximum = checkedFiles.Count;
            btnExecute.Enabled = false;
            lblStatus.Text = "正在复制...";

            await Task.Run(() => ExecuteMigration(checkedFiles));

            btnExecute.Enabled = true;
            progressBar.Visible = false;
            lblStatus.Text = "✓ 复制完成";
        }

        private void ExecuteMigration(List<TreeNode> files)
        {
            int completed = 0;
            foreach (TreeNode node in files)
            {
                string srcFile = node.Tag.ToString();
                string fileName = Path.GetFileName(srcFile);
                string dstFile = Path.Combine(_selectedDstFolder, fileName);

                try
                {
                    string dstDir = Path.GetDirectoryName(dstFile);
                    if (!string.IsNullOrEmpty(dstDir) && !Directory.Exists(dstDir))
                        Directory.CreateDirectory(dstDir);

                    ConflictAction action = ResolveConflict(dstFile);
                    if (action == ConflictAction.Skip)
                    {
                        AppendLog("跳过: " + fileName, LogColor.Warning);
                        completed++;
                        UpdateProgress(completed, files.Count);
                        continue;
                    }

                    if (action == ConflictAction.Rename)
                    {
                        int i = 1;
                        while (File.Exists(dstFile))
                        {
                            string ext = Path.GetExtension(dstFile);
                            string baseName = Path.GetFileNameWithoutExtension(dstFile);
                            dstFile = Path.Combine(dstDir, baseName + "_" + i + ext);
                            i++;
                        }
                    }

                    File.Copy(srcFile, dstFile, action == ConflictAction.Overwrite);
                    AppendLog("✓ " + srcFile, LogColor.Success);
                    AppendLog("  → " + dstFile, LogColor.Success);

                    HandleFileAttachments(srcFile, dstFile);
                }
                catch (Exception ex)
                {
                    AppendLog("✗ " + fileName + " — " + ex.Message, LogColor.Error);
                }

                completed++;
                UpdateProgress(completed, files.Count);
            }
        }

        /// <summary>
        /// 处理文件中的附件引用：查找、复制附件到目标 Vault 附件目录
        /// 支持三种文件格式：
        ///   1. .md 文件 —— 匹配 ![](path)、![[path]]、[[path]]
        ///   2. .excalidraw.md 文件 —— 匹配 ## Embedded Files 下的 [[filename]]
        ///   3. .canvas 文件 —— 解析 JSON，提取 nodes 中 text 字段的 ![[path]] 引用
        /// </summary>
        private void HandleFileAttachments(string srcFile, string dstFile)
        {
            try
            {
                string content = File.ReadAllText(dstFile, Encoding.UTF8);
                string newContent = content;
                bool changed = false;

                // 根据文件类型提取附件引用路径
                var refPaths = ExtractAttachmentRefs(srcFile, content);

                // 遍历所有引用，查找并复制附件
                foreach (string refPath in refPaths)
                {
                    string attachedFile = FindAttachment(srcFile, refPath);
                    if (attachedFile == null) continue;

                    string attFileName = Path.GetFileName(attachedFile);

                    // 附件放到目标 Vault 的附件目录
                    string dstAttDir = Path.Combine(_dstPath, _dstAttPath);
                    string dstAttFile = Path.Combine(dstAttDir, attFileName);

                    if (!Directory.Exists(dstAttDir))
                        Directory.CreateDirectory(dstAttDir);

                    // 复制附件（已存在则跳过）
                    if (!File.Exists(dstAttFile))
                    {
                        File.Copy(attachedFile, dstAttFile);
                        AppendLog("  📎 " + attachedFile, LogColor.Success);
                        AppendLog("  → " + dstAttFile, LogColor.Success);
                    }

                    // 只更新 .md 文件中的 ![](path) 格式链接
                    // .excalidraw.md 和 .canvas 使用 Wiki 格式，不需要更新
                    string ext = Path.GetExtension(srcFile).ToLower();
                    bool isMdFile = ext == ".md";
                    bool isExcalidrawMd = srcFile.EndsWith(".excalidraw.md", StringComparison.OrdinalIgnoreCase);

                    if (isMdFile && !isExcalidrawMd)
                    {
                        string mdPattern = @"!\[.*?\]\(" + Regex.Escape(refPath) + @"\)";
                        if (Regex.IsMatch(newContent, mdPattern))
                        {
                            string newRelPath = _dstAttPath + "/" + attFileName;
                            string oldMd = Regex.Match(newContent, mdPattern).Value;
                            string newMd = "![" + Path.GetFileNameWithoutExtension(attFileName) + "](" + newRelPath + ")";
                            newContent = newContent.Replace(oldMd, newMd);
                            changed = true;
                        }
                    }
                }

                if (changed)
                {
                    File.WriteAllText(dstFile, newContent, Encoding.UTF8);
                    AppendLog("  → 更新了 " + Path.GetFileName(dstFile) + " 中的图片链接", LogColor.Success);
                }
            }
            catch (Exception ex)
            {
                AppendLog("处理附件失败: " + ex.Message, LogColor.Warning);
            }
        }

        /// <summary>
        /// 根据文件类型提取所有附件引用路径（去重）
        /// </summary>
        private List<string> ExtractAttachmentRefs(string srcFile, string content)
        {
            var refPaths = new List<string>();

            string fileName = Path.GetFileName(srcFile);

            // ── .excalidraw.md 文件：匹配 ## Embedded Files 下的 [[filename]] ──
            if (fileName.EndsWith(".excalidraw.md", StringComparison.OrdinalIgnoreCase))
            {
                // Embedded Files 区块格式：hash: [[文件名.png]]
                foreach (Match m in Regex.Matches(content, @"\[\[([^\]]+\.\w+)\]\]"))
                {
                    string refPath = m.Groups[1].Value.Trim();
                    if (!string.IsNullOrEmpty(refPath) && !refPaths.Contains(refPath))
                        refPaths.Add(refPath);
                }
                return refPaths;
            }

            // ── .canvas 文件：解析 JSON，提取 text 字段中的 Wiki 引用 ──
            if (fileName.EndsWith(".canvas", StringComparison.OrdinalIgnoreCase))
            {
                ExtractCanvasRefs(content, refPaths);
                return refPaths;
            }

            // ── 普通 .md 文件：匹配 ![](path)、![[path]]、[[path]] ──

            // 匹配 ![](path) —— Markdown 图片格式
            foreach (Match m in Regex.Matches(content, @"!\[.*?\]\(([^)]+)\)"))
            {
                string refPath = m.Groups[1].Value.Trim();
                if (!string.IsNullOrEmpty(refPath) && !refPaths.Contains(refPath))
                    refPaths.Add(refPath);
            }

            // 匹配 ![[path]] —— Wiki 嵌入格式
            foreach (Match m in Regex.Matches(content, @"!\[\[([^\]]+)\]\]"))
            {
                string refPath = m.Groups[1].Value.Trim();
                if (!string.IsNullOrEmpty(refPath) && !refPaths.Contains(refPath))
                    refPaths.Add(refPath);
            }

            // 匹配 [[path]]（非 ![[） —— Wiki 链接格式
            foreach (Match m in Regex.Matches(content, @"(?<!!)\[\[([^\]]+)\]\]"))
            {
                string refPath = m.Groups[1].Value.Trim();
                if (!string.IsNullOrEmpty(refPath) && !refPaths.Contains(refPath))
                    refPaths.Add(refPath);
            }

            return refPaths;
        }

        /// <summary>
        /// 解析 .canvas JSON 文件，从 nodes 数组的 text 字段中提取 Wiki 引用
        /// 格式示例：![[Pasted image 20240722162149.png]]
        /// </summary>
        private void ExtractCanvasRefs(string content, List<string> refPaths)
        {
            // 简单解析 JSON：提取 "text":"..." 字段中的内容
            // 避免引入 Newtonsoft.Json，用正则逐个提取 text 字段
            foreach (Match textMatch in Regex.Matches(content, @"""text""\s*:\s*""((?:[^""\\]|\\.)*)"""))
            {
                string textValue = textMatch.Groups[1].Value;
                // 还原转义字符
                textValue = textValue.Replace("\\n", "\n").Replace("\\\"", "\"").Replace("\\\\", "\\");

                // 从 text 内容中提取 ![[path]] 引用
                foreach (Match m in Regex.Matches(textValue, @"!\[\[([^\]]+)\]\]"))
                {
                    string refPath = m.Groups[1].Value.Trim();
                    if (!string.IsNullOrEmpty(refPath) && !refPaths.Contains(refPath))
                        refPaths.Add(refPath);
                }

                // 也匹配 [[path]]（非 ![[） 引用
                foreach (Match m in Regex.Matches(textValue, @"(?<!!)\[\[([^\]]+)\]\]"))
                {
                    string refPath = m.Groups[1].Value.Trim();
                    if (!string.IsNullOrEmpty(refPath) && !refPaths.Contains(refPath))
                        refPaths.Add(refPath);
                }
            }
        }

        private void UpdateProgress(int value, int maximum)
        {
            if (this.InvokeRequired)
                this.Invoke(new Action<int, int>(UpdateProgress), value, maximum);
            else
            {
                progressBar.Value = Math.Min(value, maximum);
                Application.DoEvents();
            }
        }

        // ─── 日志 ───────────────────────────────────────────────────────────

        private enum LogColor { Title, Info, Success, Warning, Error }

        private void AppendLog(string message, LogColor color)
        {
            if (rtbLog.InvokeRequired)
            {
                rtbLog.Invoke(new Action<string, LogColor>(AppendLog), message, color);
            }
            else
            {
                string prefix = "[" + DateTime.Now.ToString("HH:mm:ss") + "] ";

                switch (color)
                {
                    case LogColor.Title:    rtbLog.SelectionColor = Color.Blue; break;
                    case LogColor.Info:     rtbLog.SelectionColor = Color.Gray; break;
                    case LogColor.Success:  rtbLog.SelectionColor = Color.Green; break;
                    case LogColor.Warning:  rtbLog.SelectionColor = Color.DarkOrange; break;
                    case LogColor.Error:    rtbLog.SelectionColor = Color.Red; break;
                }

                rtbLog.AppendText(prefix + message + Environment.NewLine);
                rtbLog.ScrollToCaret();
            }
        }
    }
}

using System;
using System.Drawing;
using System.Windows.Forms;

namespace ObsidianMigrator
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        // ─── 控件声明 ─────────────────────────────────────────────────────────
        private Panel panelTitle;
        private Label lblTitle;
        private Panel panelTop;
        private Panel panelSrc;
        private Label lblStep1;
        private Label lblSrcPathLabel;
        private TextBox tbSrcPath;
        private Button btnSelectSrc;
        private Label lblSrcInfo;
        private Label lblSrcAttLabel;
        private TextBox tbSrcAttPath;
        private Panel panelDst;
        private Label lblStep2;
        private Label lblDstPathLabel;
        private TextBox tbDstPath;
        private Button btnSelectDst;
        private Label lblDstInfo;
        private Label lblDstAttLabel;
        private TextBox tbDstAttPath;
        private SplitContainer splitContainer;
        private Panel panelSrcTree;
        private Label lblSrcTree;
        private TreeView srcTreeView;
        private Panel panelDstTree;
        private Label lblDstTree;
        private TreeView dstTreeView;
        private Label lblTargetFolder;
        private Panel panelLog;
        private Label lblLog;
        private RichTextBox rtbLog;
        private Panel panelProgress;
        private ProgressBar progressBar;
        private Panel panelBottom;
        private Label lblSelectedCount;
        private Label lblStatus;
        private Button btnExecute;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelTitle = new Panel();
            this.lblTitle = new Label();
            this.panelTop = new Panel();
            this.panelSrc = new Panel();
            this.lblStep1 = new Label();
            this.lblSrcPathLabel = new Label();
            this.tbSrcPath = new TextBox();
            this.btnSelectSrc = new Button();
            this.lblSrcInfo = new Label();
            this.lblSrcAttLabel = new Label();
            this.tbSrcAttPath = new TextBox();
            this.panelDst = new Panel();
            this.lblStep2 = new Label();
            this.lblDstPathLabel = new Label();
            this.tbDstPath = new TextBox();
            this.btnSelectDst = new Button();
            this.lblDstInfo = new Label();
            this.lblDstAttLabel = new Label();
            this.tbDstAttPath = new TextBox();
            this.splitContainer = new SplitContainer();
            this.panelSrcTree = new Panel();
            this.lblSrcTree = new Label();
            this.srcTreeView = new TreeView();
            this.panelDstTree = new Panel();
            this.lblDstTree = new Label();
            this.lblTargetFolder = new Label();
            this.dstTreeView = new TreeView();
            this.panelLog = new Panel();
            this.lblLog = new Label();
            this.rtbLog = new RichTextBox();
            this.panelProgress = new Panel();
            this.progressBar = new ProgressBar();
            this.panelBottom = new Panel();
            this.lblSelectedCount = new Label();
            this.lblStatus = new Label();
            this.btnExecute = new Button();

            this.panelTitle.SuspendLayout();
            this.panelTop.SuspendLayout();
            this.panelSrc.SuspendLayout();
            this.panelDst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).BeginInit();
            this.splitContainer.Panel1.SuspendLayout();
            this.splitContainer.Panel2.SuspendLayout();
            this.splitContainer.SuspendLayout();
            this.panelSrcTree.SuspendLayout();
            this.panelDstTree.SuspendLayout();
            this.panelLog.SuspendLayout();
            this.panelProgress.SuspendLayout();
            this.panelBottom.SuspendLayout();
            this.SuspendLayout();

            // ═══════════════════════════════════════════════════════════════
            // panelTitle — 蓝色标题栏
            // ═══════════════════════════════════════════════════════════════
            this.panelTitle.BackColor = Color.FromArgb(30, 136, 229);
            this.panelTitle.Controls.Add(this.lblTitle);
            this.panelTitle.Dock = DockStyle.Top;
            this.panelTitle.Size = new Size(1100, 45);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Microsoft YaHei UI", 14f, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.White;
            this.lblTitle.Location = new Point(20, 12);
            this.lblTitle.Text = "Obsidian 文档复制工具";

            // ═══════════════════════════════════════════════════════════════
            // panelSrc — 源 Vault 选择区（左侧 50%）
            // ═══════════════════════════════════════════════════════════════
            this.panelSrc.BackColor = Color.FromArgb(245, 248, 255);
            this.panelSrc.Controls.Add(this.lblStep1);
            this.panelSrc.Controls.Add(this.lblSrcPathLabel);
            this.panelSrc.Controls.Add(this.tbSrcPath);
            this.panelSrc.Controls.Add(this.btnSelectSrc);
            this.panelSrc.Controls.Add(this.lblSrcInfo);
            this.panelSrc.Controls.Add(this.lblSrcAttLabel);
            this.panelSrc.Controls.Add(this.tbSrcAttPath);
            this.panelSrc.Dock = DockStyle.Left;
            this.panelSrc.Size = new Size(550, 100);

            this.lblStep1.AutoSize = true;
            this.lblStep1.Font = new Font("Microsoft YaHei UI", 9.5f, FontStyle.Bold);
            this.lblStep1.ForeColor = Color.FromArgb(30, 136, 229);
            this.lblStep1.Location = new Point(15, 10);
            this.lblStep1.Text = "① 源 Vault";

            this.lblSrcPathLabel.AutoSize = true;
            this.lblSrcPathLabel.Font = new Font("Microsoft YaHei UI", 8.5f);
            this.lblSrcPathLabel.ForeColor = Color.Gray;
            this.lblSrcPathLabel.Location = new Point(15, 35);
            this.lblSrcPathLabel.Text = "Vault 路径:";

            this.tbSrcPath.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.tbSrcPath.Font = new Font("Microsoft YaHei UI", 9f);
            this.tbSrcPath.Location = new Point(80, 32);
            this.tbSrcPath.ReadOnly = true;
            this.tbSrcPath.Size = new Size(380, 23);

            this.btnSelectSrc.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnSelectSrc.Font = new Font("Microsoft YaHei UI", 9f);
            this.btnSelectSrc.Location = new Point(470, 31);
            this.btnSelectSrc.Size = new Size(65, 25);
            this.btnSelectSrc.Text = "浏览...";
            this.btnSelectSrc.UseVisualStyleBackColor = true;
            this.btnSelectSrc.Click += new EventHandler(this.btnSelectSrc_Click);

            this.lblSrcInfo.AutoSize = true;
            this.lblSrcInfo.Font = new Font("Microsoft YaHei UI", 8f);
            this.lblSrcInfo.ForeColor = Color.Gray;
            this.lblSrcInfo.Location = new Point(15, 60);

            this.lblSrcAttLabel.AutoSize = true;
            this.lblSrcAttLabel.Font = new Font("Microsoft YaHei UI", 8f);
            this.lblSrcAttLabel.ForeColor = Color.Gray;
            this.lblSrcAttLabel.Location = new Point(15, 78);
            this.lblSrcAttLabel.Text = "附件路径:";

            this.tbSrcAttPath.Font = new Font("Microsoft YaHei UI", 8f);
            this.tbSrcAttPath.ForeColor = Color.Gray;
            this.tbSrcAttPath.Location = new Point(80, 75);
            this.tbSrcAttPath.ReadOnly = true;
            this.tbSrcAttPath.Size = new Size(200, 20);

            // ═══════════════════════════════════════════════════════════════
            // panelDst — 目标 Vault 选择区（右侧 50%）
            // ═══════════════════════════════════════════════════════════════
            this.panelDst.BackColor = Color.FromArgb(245, 248, 255);
            this.panelDst.Controls.Add(this.lblStep2);
            this.panelDst.Controls.Add(this.lblDstPathLabel);
            this.panelDst.Controls.Add(this.tbDstPath);
            this.panelDst.Controls.Add(this.btnSelectDst);
            this.panelDst.Controls.Add(this.lblDstInfo);
            this.panelDst.Controls.Add(this.lblDstAttLabel);
            this.panelDst.Controls.Add(this.tbDstAttPath);
            this.panelDst.Dock = DockStyle.Fill;
            this.panelDst.Size = new Size(550, 100);

            this.lblStep2.AutoSize = true;
            this.lblStep2.Font = new Font("Microsoft YaHei UI", 9.5f, FontStyle.Bold);
            this.lblStep2.ForeColor = Color.FromArgb(30, 136, 229);
            this.lblStep2.Location = new Point(15, 10);
            this.lblStep2.Text = "② 目标 Vault";

            this.lblDstPathLabel.AutoSize = true;
            this.lblDstPathLabel.Font = new Font("Microsoft YaHei UI", 8.5f);
            this.lblDstPathLabel.ForeColor = Color.Gray;
            this.lblDstPathLabel.Location = new Point(15, 35);
            this.lblDstPathLabel.Text = "Vault 路径:";

            this.tbDstPath.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.tbDstPath.Font = new Font("Microsoft YaHei UI", 9f);
            this.tbDstPath.Location = new Point(80, 32);
            this.tbDstPath.ReadOnly = true;
            this.tbDstPath.Size = new Size(380, 23);

            this.btnSelectDst.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnSelectDst.Font = new Font("Microsoft YaHei UI", 9f);
            this.btnSelectDst.Location = new Point(470, 31);
            this.btnSelectDst.Size = new Size(65, 25);
            this.btnSelectDst.Text = "浏览...";
            this.btnSelectDst.UseVisualStyleBackColor = true;
            this.btnSelectDst.Click += new EventHandler(this.btnSelectDst_Click);

            this.lblDstInfo.AutoSize = true;
            this.lblDstInfo.Font = new Font("Microsoft YaHei UI", 8f);
            this.lblDstInfo.ForeColor = Color.Gray;
            this.lblDstInfo.Location = new Point(15, 60);

            this.lblDstAttLabel.AutoSize = true;
            this.lblDstAttLabel.Font = new Font("Microsoft YaHei UI", 8f);
            this.lblDstAttLabel.ForeColor = Color.Gray;
            this.lblDstAttLabel.Location = new Point(15, 78);
            this.lblDstAttLabel.Text = "附件路径:";

            this.tbDstAttPath.Font = new Font("Microsoft YaHei UI", 8f);
            this.tbDstAttPath.ForeColor = Color.Gray;
            this.tbDstAttPath.Location = new Point(80, 75);
            this.tbDstAttPath.ReadOnly = true;
            this.tbDstAttPath.Size = new Size(200, 20);

            // ═══════════════════════════════════════════════════════════════
            // panelTop — 包含 src + dst（左右并排）
            // ═══════════════════════════════════════════════════════════════
            this.panelTop.Controls.Add(this.panelDst);
            this.panelTop.Controls.Add(this.panelSrc);
            this.panelTop.Dock = DockStyle.Top;
            this.panelTop.Size = new Size(1100, 100);

            // ═══════════════════════════════════════════════════════════════
            // splitContainer — 左右两个 TreeView
            // ═══════════════════════════════════════════════════════════════
            this.splitContainer.Dock = DockStyle.Fill;
            this.splitContainer.FixedPanel = FixedPanel.Panel1;
            this.splitContainer.Size = new Size(1100, 400);
            this.splitContainer.SplitterDistance = 550;
            this.splitContainer.SplitterWidth = 4;

            // ─── panelSrcTree（左侧：源 Vault，可勾选） ───────────────────
            this.splitContainer.Panel1.Controls.Add(this.panelSrcTree);
            this.splitContainer.Panel1MinSize = 200;

            this.panelSrcTree.Controls.Add(this.lblSrcTree);
            this.panelSrcTree.Controls.Add(this.srcTreeView);
            this.panelSrcTree.Dock = DockStyle.Fill;

            this.lblSrcTree.AutoSize = true;
            this.lblSrcTree.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold);
            this.lblSrcTree.ForeColor = Color.FromArgb(30, 136, 229);
            this.lblSrcTree.Location = new Point(10, 5);
            this.lblSrcTree.Text = "③ 源 Vault 文件树（可勾选）";

            this.srcTreeView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.srcTreeView.Font = new Font("Microsoft YaHei UI", 9f);
            this.srcTreeView.Location = new Point(5, 25);
            this.srcTreeView.Size = new Size(540, 370);
            this.srcTreeView.ShowLines = true;
            this.srcTreeView.ShowPlusMinus = true;
            this.srcTreeView.HideSelection = false;
            this.srcTreeView.FullRowSelect = true;
            this.srcTreeView.CheckBoxes = true;

            // ─── panelDstTree（右侧：目标 Vault，只读参考） ───────────────
            this.splitContainer.Panel2.Controls.Add(this.panelDstTree);
            this.splitContainer.Panel2MinSize = 200;

            this.panelDstTree.Controls.Add(this.lblDstTree);
            this.panelDstTree.Controls.Add(this.lblTargetFolder);
            this.panelDstTree.Controls.Add(this.dstTreeView);
            this.panelDstTree.Dock = DockStyle.Fill;

            this.lblDstTree.AutoSize = true;
            this.lblDstTree.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold);
            this.lblDstTree.ForeColor = Color.FromArgb(30, 136, 229);
            this.lblDstTree.Location = new Point(10, 5);
            this.lblDstTree.Text = "④ 目标 Vault 文件树（点击文件夹选择目标位置）";

            this.lblTargetFolder.AutoSize = true;
            this.lblTargetFolder.Font = new Font("Microsoft YaHei UI", 8.5f);
            this.lblTargetFolder.ForeColor = Color.FromArgb(80, 80, 80);
            this.lblTargetFolder.Location = new Point(10, 25);
            this.lblTargetFolder.Text = "目标位置: （请在下方选择文件夹）";

            this.dstTreeView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dstTreeView.Font = new Font("Microsoft YaHei UI", 9f);
            this.dstTreeView.Location = new Point(5, 45);
            this.dstTreeView.Size = new Size(536, 350);
            this.dstTreeView.ShowLines = true;
            this.dstTreeView.ShowPlusMinus = true;
            this.dstTreeView.HideSelection = false;
            this.dstTreeView.FullRowSelect = true;

            // ═══════════════════════════════════════════════════════════════
            // panelLog — 迁移日志
            // ═══════════════════════════════════════════════════════════════
            this.panelLog.Controls.Add(this.lblLog);
            this.panelLog.Controls.Add(this.rtbLog);
            this.panelLog.Dock = DockStyle.Bottom;
            this.panelLog.Size = new Size(1100, 180);

            this.lblLog.AutoSize = true;
            this.lblLog.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold);
            this.lblLog.ForeColor = Color.FromArgb(30, 136, 229);
            this.lblLog.Location = new Point(10, 5);
            this.lblLog.Text = "复制日志";

            this.rtbLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.rtbLog.Font = new Font("Consolas", 9f);
            this.rtbLog.Location = new Point(5, 25);
            this.rtbLog.ReadOnly = true;
            this.rtbLog.Size = new Size(1090, 150);

            // ═══════════════════════════════════════════════════════════════
            // panelProgress — 进度条
            // ═══════════════════════════════════════════════════════════════
            this.panelProgress.Controls.Add(this.progressBar);
            this.panelProgress.Dock = DockStyle.Bottom;
            this.panelProgress.Size = new Size(1100, 25);

            this.progressBar.Dock = DockStyle.Fill;
            this.progressBar.ForeColor = Color.FromArgb(30, 136, 229);
            this.progressBar.Style = ProgressBarStyle.Continuous;
            this.progressBar.Visible = false;

            // ═══════════════════════════════════════════════════════════════
            // panelBottom — 底部状态栏 + 执行按钮
            // ═══════════════════════════════════════════════════════════════
            this.panelBottom.BackColor = Color.FromArgb(240, 244, 250);
            this.panelBottom.Controls.Add(this.lblSelectedCount);
            this.panelBottom.Controls.Add(this.lblStatus);
            this.panelBottom.Controls.Add(this.btnExecute);
            this.panelBottom.Dock = DockStyle.Bottom;
            this.panelBottom.Size = new Size(1100, 45);

            this.lblSelectedCount.AutoSize = true;
            this.lblSelectedCount.Font = new Font("Microsoft YaHei UI", 9.5f, FontStyle.Bold);
            this.lblSelectedCount.Location = new Point(20, 14);
            this.lblSelectedCount.Text = "0 个已选";

            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new Font("Microsoft YaHei UI", 9f);
            this.lblStatus.ForeColor = Color.Gray;
            this.lblStatus.Location = new Point(150, 14);

            this.btnExecute.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnExecute.BackColor = Color.FromArgb(30, 136, 229);
            this.btnExecute.FlatStyle = FlatStyle.Flat;
            this.btnExecute.Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold);
            this.btnExecute.ForeColor = Color.White;
            this.btnExecute.Location = new Point(930, 7);
            this.btnExecute.Size = new Size(150, 32);
            this.btnExecute.Text = "执行复制";
            this.btnExecute.UseVisualStyleBackColor = false;
            this.btnExecute.Click += new EventHandler(this.btnExecute_Click);

            // ═══════════════════════════════════════════════════════════════
            // Form1 — 主窗体
            // ═══════════════════════════════════════════════════════════════
            this.AutoScaleDimensions = new SizeF(6f, 12f);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1100, 750);
            this.MinimumSize = new Size(900, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Obsidian 文档复制工具";

            // ═══════════════════════════════════════════════════════════════
            // Controls.Add 顺序 — 决定 Dock 布局的 z-order
            //
            // Bottom 面板：先加的在最底，后加的往上堆
            //   panelLog (最底) → panelProgress → panelBottom (最靠近 tree)
            //
            // Top 面板：先加的在最顶，后加的往下堆
            //   panelTitle (最顶) → panelTop
            //
            // Fill：最后加，占据所有剩余空间
            //   splitContainer
            // ═══════════════════════════════════════════════════════════════
            this.Controls.Add(this.splitContainer);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.panelTitle);
            this.Controls.Add(this.panelLog);
            this.Controls.Add(this.panelProgress);
            this.Controls.Add(this.panelBottom);

            this.panelTitle.ResumeLayout(false);
            this.panelTitle.PerformLayout();
            this.panelTop.ResumeLayout(false);
            this.panelSrc.ResumeLayout(false);
            this.panelSrc.PerformLayout();
            this.panelDst.ResumeLayout(false);
            this.panelDst.PerformLayout();
            this.splitContainer.Panel1.ResumeLayout(false);
            this.splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).EndInit();
            this.splitContainer.ResumeLayout(false);
            this.panelSrcTree.ResumeLayout(false);
            this.panelSrcTree.PerformLayout();
            this.panelDstTree.ResumeLayout(false);
            this.panelDstTree.PerformLayout();
            this.panelLog.ResumeLayout(false);
            this.panelLog.PerformLayout();
            this.panelProgress.ResumeLayout(false);
            this.panelBottom.ResumeLayout(false);
            this.panelBottom.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}

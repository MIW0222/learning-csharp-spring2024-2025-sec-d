namespace TeamFlow
{
    partial class PostCard
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PostCard));
            this.guna2ShadowPanel1 = new Guna.UI2.WinForms.Guna2ShadowPanel();
            this.viewAllLabel = new System.Windows.Forms.Label();
            this.rightMenuBtn = new Guna.UI2.WinForms.Guna2PictureBox();
            this.postMessageLabel = new System.Windows.Forms.Label();
            this.guna2Separator4 = new Guna.UI2.WinForms.Guna2Separator();
            this.postTitleLabel = new System.Windows.Forms.Label();
            this.guna2Separator6 = new Guna.UI2.WinForms.Guna2Separator();
            this.postByRankLabel = new System.Windows.Forms.Label();
            this.guna2CirclePictureBox2 = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.postByLabel = new System.Windows.Forms.Label();
            this.comments = new System.Windows.Forms.FlowLayoutPanel();
            this.rightMenu = new Guna.UI2.WinForms.Guna2ContextMenuStrip();
            this.reportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.editPostMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deletePostMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.guna2ShadowPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.rightMenuBtn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2CirclePictureBox2)).BeginInit();
            this.rightMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2ShadowPanel1
            // 
            this.guna2ShadowPanel1.AutoSize = true;
            this.guna2ShadowPanel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2ShadowPanel1.Controls.Add(this.viewAllLabel);
            this.guna2ShadowPanel1.Controls.Add(this.rightMenuBtn);
            this.guna2ShadowPanel1.Controls.Add(this.postMessageLabel);
            this.guna2ShadowPanel1.Controls.Add(this.guna2Separator4);
            this.guna2ShadowPanel1.Controls.Add(this.postTitleLabel);
            this.guna2ShadowPanel1.Controls.Add(this.guna2Separator6);
            this.guna2ShadowPanel1.Controls.Add(this.postByRankLabel);
            this.guna2ShadowPanel1.Controls.Add(this.guna2CirclePictureBox2);
            this.guna2ShadowPanel1.Controls.Add(this.postByLabel);
            this.guna2ShadowPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2ShadowPanel1.FillColor = System.Drawing.Color.White;
            this.guna2ShadowPanel1.Location = new System.Drawing.Point(0, 0);
            this.guna2ShadowPanel1.Name = "guna2ShadowPanel1";
            this.guna2ShadowPanel1.Radius = 6;
            this.guna2ShadowPanel1.ShadowColor = System.Drawing.Color.Black;
            this.guna2ShadowPanel1.Size = new System.Drawing.Size(642, 265);
            this.guna2ShadowPanel1.TabIndex = 0;
            this.guna2ShadowPanel1.Paint += new System.Windows.Forms.PaintEventHandler(this.guna2ShadowPanel1_Paint);
            // 
            // viewAllLabel
            // 
            this.viewAllLabel.AutoSize = true;
            this.viewAllLabel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.viewAllLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.viewAllLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(98)))), ((int)(((byte)(146)))), ((int)(((byte)(234)))));
            this.viewAllLabel.Location = new System.Drawing.Point(499, 220);
            this.viewAllLabel.Name = "viewAllLabel";
            this.viewAllLabel.Size = new System.Drawing.Size(120, 15);
            this.viewAllLabel.TabIndex = 54;
            this.viewAllLabel.Text = "View all 6 comments";
            this.viewAllLabel.Visible = false;
            this.viewAllLabel.Click += new System.EventHandler(this.viewAllLabel_Click);
            // 
            // rightMenuBtn
            // 
            this.rightMenuBtn.Image = global::TeamFlow.Properties.Resources.image_removebg_preview__2_;
            this.rightMenuBtn.ImageRotate = 0F;
            this.rightMenuBtn.Location = new System.Drawing.Point(595, 16);
            this.rightMenuBtn.Name = "rightMenuBtn";
            this.rightMenuBtn.Size = new System.Drawing.Size(24, 20);
            this.rightMenuBtn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.rightMenuBtn.TabIndex = 55;
            this.rightMenuBtn.TabStop = false;
            this.rightMenuBtn.Click += new System.EventHandler(this.showRightMenu);
            // 
            // postMessageLabel
            // 
            this.postMessageLabel.BackColor = System.Drawing.Color.Transparent;
            this.postMessageLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.postMessageLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.postMessageLabel.Location = new System.Drawing.Point(16, 96);
            this.postMessageLabel.MaximumSize = new System.Drawing.Size(618, 132);
            this.postMessageLabel.MinimumSize = new System.Drawing.Size(618, 10);
            this.postMessageLabel.Name = "postMessageLabel";
            this.postMessageLabel.Size = new System.Drawing.Size(618, 132);
            this.postMessageLabel.TabIndex = 52;
            this.postMessageLabel.Text = resources.GetString("postMessageLabel.Text");
            // 
            // guna2Separator4
            // 
            this.guna2Separator4.Location = new System.Drawing.Point(13, 224);
            this.guna2Separator4.Name = "guna2Separator4";
            this.guna2Separator4.Size = new System.Drawing.Size(616, 10);
            this.guna2Separator4.TabIndex = 50;
            // 
            // postTitleLabel
            // 
            this.postTitleLabel.BackColor = System.Drawing.Color.Transparent;
            this.postTitleLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.postTitleLabel.Location = new System.Drawing.Point(14, 64);
            this.postTitleLabel.Name = "postTitleLabel";
            this.postTitleLabel.Size = new System.Drawing.Size(625, 26);
            this.postTitleLabel.TabIndex = 51;
            this.postTitleLabel.Text = "Post Header";
            // 
            // guna2Separator6
            // 
            this.guna2Separator6.Location = new System.Drawing.Point(15, 51);
            this.guna2Separator6.Name = "guna2Separator6";
            this.guna2Separator6.Size = new System.Drawing.Size(616, 10);
            this.guna2Separator6.TabIndex = 49;
            // 
            // postByRankLabel
            // 
            this.postByRankLabel.AutoSize = true;
            this.postByRankLabel.BackColor = System.Drawing.Color.Transparent;
            this.postByRankLabel.Font = new System.Drawing.Font("Microsoft JhengHei", 8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.postByRankLabel.ForeColor = System.Drawing.Color.Gray;
            this.postByRankLabel.Location = new System.Drawing.Point(57, 30);
            this.postByRankLabel.Name = "postByRankLabel";
            this.postByRankLabel.Size = new System.Drawing.Size(78, 15);
            this.postByRankLabel.TabIndex = 48;
            this.postByRankLabel.Text = "Group Leader";
            // 
            // guna2CirclePictureBox2
            // 
            this.guna2CirclePictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.guna2CirclePictureBox2.Image = global::TeamFlow.Properties.Resources._34;
            this.guna2CirclePictureBox2.ImageRotate = 0F;
            this.guna2CirclePictureBox2.Location = new System.Drawing.Point(17, 9);
            this.guna2CirclePictureBox2.Name = "guna2CirclePictureBox2";
            this.guna2CirclePictureBox2.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.guna2CirclePictureBox2.Size = new System.Drawing.Size(38, 41);
            this.guna2CirclePictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.guna2CirclePictureBox2.TabIndex = 46;
            this.guna2CirclePictureBox2.TabStop = false;
            // 
            // postByLabel
            // 
            this.postByLabel.AutoSize = true;
            this.postByLabel.BackColor = System.Drawing.Color.Transparent;
            this.postByLabel.Font = new System.Drawing.Font("Microsoft JhengHei", 10F, System.Drawing.FontStyle.Bold);
            this.postByLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.postByLabel.Location = new System.Drawing.Point(57, 12);
            this.postByLabel.Name = "postByLabel";
            this.postByLabel.Size = new System.Drawing.Size(92, 18);
            this.postByLabel.TabIndex = 47;
            this.postByLabel.Text = "Adnan Khan";
            // 
            // comments
            // 
            this.comments.AutoSize = true;
            this.comments.BackColor = System.Drawing.Color.White;
            this.comments.Location = new System.Drawing.Point(13, 236);
            this.comments.MaximumSize = new System.Drawing.Size(627, 772);
            this.comments.Name = "comments";
            this.comments.Size = new System.Drawing.Size(619, 10);
            this.comments.TabIndex = 53;
            // 
            // rightMenu
            // 
            this.rightMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.reportToolStripMenuItem,
            this.toolStripSeparator1,
            this.editPostMenuItem,
            this.deletePostMenuItem});
            this.rightMenu.Name = "rightMenu";
            this.rightMenu.RenderStyle.ArrowColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.rightMenu.RenderStyle.BorderColor = System.Drawing.Color.Gainsboro;
            this.rightMenu.RenderStyle.ColorTable = null;
            this.rightMenu.RenderStyle.RoundedEdges = true;
            this.rightMenu.RenderStyle.SelectionArrowColor = System.Drawing.Color.White;
            this.rightMenu.RenderStyle.SelectionBackColor = System.Drawing.Color.Gainsboro;
            this.rightMenu.RenderStyle.SelectionForeColor = System.Drawing.Color.Black;
            this.rightMenu.RenderStyle.SeparatorColor = System.Drawing.Color.Gainsboro;
            this.rightMenu.RenderStyle.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            this.rightMenu.Size = new System.Drawing.Size(181, 112);
            // 
            // reportToolStripMenuItem
            // 
            this.reportToolStripMenuItem.Font = new System.Drawing.Font("Microsoft YaHei", 10F);
            this.reportToolStripMenuItem.Image = global::TeamFlow.Properties.Resources.image_removebg_preview__3_;
            this.reportToolStripMenuItem.Name = "reportToolStripMenuItem";
            this.reportToolStripMenuItem.Padding = new System.Windows.Forms.Padding(10, 5, 5, 5);
            this.reportToolStripMenuItem.Size = new System.Drawing.Size(195, 32);
            this.reportToolStripMenuItem.Text = "Report";
            this.reportToolStripMenuItem.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.reportToolStripMenuItem.Click += new System.EventHandler(this.reportToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(177, 6);
            // 
            // editPostMenuItem
            // 
            this.editPostMenuItem.Name = "editPostMenuItem";
            this.editPostMenuItem.Size = new System.Drawing.Size(180, 24);
            this.editPostMenuItem.Text = "Edit Post";
            this.editPostMenuItem.Click += new System.EventHandler(this.editPostMenuItem_Click);
            // 
            // deletePostMenuItem
            // 
            this.deletePostMenuItem.Name = "deletePostMenuItem";
            this.deletePostMenuItem.Size = new System.Drawing.Size(180, 24);
            this.deletePostMenuItem.Text = "Delete Post";
            this.deletePostMenuItem.Click += new System.EventHandler(this.deletePostMenuItem_Click);
            // 
            // timer1
            // 
            this.timer1.Interval = 3000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // timer2
            // 
            this.timer2.Interval = 3000;
            this.timer2.Tick += new System.EventHandler(this.timer2_Tick);
            // 
            // PostCard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.Controls.Add(this.comments);
            this.Controls.Add(this.guna2ShadowPanel1);
            this.Name = "PostCard";
            this.Size = new System.Drawing.Size(642, 265);
            this.Load += new System.EventHandler(this.PostCard_Load);
            this.guna2ShadowPanel1.ResumeLayout(false);
            this.guna2ShadowPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.rightMenuBtn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2CirclePictureBox2)).EndInit();
            this.rightMenu.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2ShadowPanel guna2ShadowPanel1;
        private System.Windows.Forms.FlowLayoutPanel comments;
        private System.Windows.Forms.Label postMessageLabel;
        private System.Windows.Forms.Label postTitleLabel;
        private Guna.UI2.WinForms.Guna2Separator guna2Separator4;
        private Guna.UI2.WinForms.Guna2Separator guna2Separator6;
        private System.Windows.Forms.Label viewAllLabel;
        private Guna.UI2.WinForms.Guna2ContextMenuStrip rightMenu;
        private System.Windows.Forms.ToolStripMenuItem reportToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem editPostMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deletePostMenuItem;
        private System.Windows.Forms.Timer timer1;
        private Guna.UI2.WinForms.Guna2PictureBox rightMenuBtn;
        private System.Windows.Forms.Label postByRankLabel;
        private Guna.UI2.WinForms.Guna2CirclePictureBox guna2CirclePictureBox2;
        private System.Windows.Forms.Label postByLabel;
        private System.Windows.Forms.Timer timer2;
    }
}

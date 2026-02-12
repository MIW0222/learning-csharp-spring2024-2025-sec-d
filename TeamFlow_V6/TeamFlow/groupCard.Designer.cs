namespace TeamFlow
{
    partial class groupCard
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
            this.guna2ShadowPanel1 = new Guna.UI2.WinForms.Guna2ShadowPanel();
            this.menuIcon = new Guna.UI2.WinForms.Guna2PictureBox();
            this.groupCreatorLabel = new System.Windows.Forms.Label();
            this.requestBtn = new Guna.UI2.WinForms.Guna2Button();
            this.groupDescriptionLabel = new System.Windows.Forms.Label();
            this.groupNameLabel = new System.Windows.Forms.Label();
            this.gunaMessageDialog = new Guna.UI2.WinForms.Guna2MessageDialog();
            this.rightMenu = new Guna.UI2.WinForms.Guna2ContextMenuStrip();
            this.reportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.guna2ShadowPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.menuIcon)).BeginInit();
            this.rightMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2ShadowPanel1
            // 
            this.guna2ShadowPanel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2ShadowPanel1.Controls.Add(this.menuIcon);
            this.guna2ShadowPanel1.Controls.Add(this.groupCreatorLabel);
            this.guna2ShadowPanel1.Controls.Add(this.requestBtn);
            this.guna2ShadowPanel1.Controls.Add(this.groupDescriptionLabel);
            this.guna2ShadowPanel1.Controls.Add(this.groupNameLabel);
            this.guna2ShadowPanel1.FillColor = System.Drawing.Color.White;
            this.guna2ShadowPanel1.Location = new System.Drawing.Point(6, 10);
            this.guna2ShadowPanel1.Name = "guna2ShadowPanel1";
            this.guna2ShadowPanel1.Radius = 6;
            this.guna2ShadowPanel1.ShadowColor = System.Drawing.Color.Black;
            this.guna2ShadowPanel1.ShadowDepth = 20;
            this.guna2ShadowPanel1.Size = new System.Drawing.Size(396, 223);
            this.guna2ShadowPanel1.TabIndex = 0;
            // 
            // menuIcon
            // 
            this.menuIcon.Image = global::TeamFlow.Properties.Resources.image_removebg_preview__2_;
            this.menuIcon.ImageRotate = 0F;
            this.menuIcon.Location = new System.Drawing.Point(354, 12);
            this.menuIcon.Name = "menuIcon";
            this.menuIcon.Size = new System.Drawing.Size(24, 20);
            this.menuIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.menuIcon.TabIndex = 8;
            this.menuIcon.TabStop = false;
            this.menuIcon.Click += new System.EventHandler(this.menuIcon_Click);
            // 
            // groupCreatorLabel
            // 
            this.groupCreatorLabel.AutoSize = true;
            this.groupCreatorLabel.Font = new System.Drawing.Font("Microsoft JhengHei", 8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupCreatorLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.groupCreatorLabel.Location = new System.Drawing.Point(17, 39);
            this.groupCreatorLabel.Name = "groupCreatorLabel";
            this.groupCreatorLabel.Size = new System.Drawing.Size(96, 15);
            this.groupCreatorLabel.TabIndex = 8;
            this.groupCreatorLabel.Text = "- By Adnan Khan";
            // 
            // requestBtn
            // 
            this.requestBtn.Animated = true;
            this.requestBtn.AutoRoundedCorners = true;
            this.requestBtn.BorderRadius = 18;
            this.requestBtn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.requestBtn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.requestBtn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.requestBtn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.requestBtn.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.requestBtn.ForeColor = System.Drawing.Color.White;
            this.requestBtn.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.requestBtn.Location = new System.Drawing.Point(243, 173);
            this.requestBtn.Name = "requestBtn";
            this.requestBtn.Size = new System.Drawing.Size(135, 38);
            this.requestBtn.TabIndex = 7;
            this.requestBtn.Text = "Request to join";
            this.requestBtn.Click += new System.EventHandler(this.guna2Button1_Click);
            // 
            // groupDescriptionLabel
            // 
            this.groupDescriptionLabel.Font = new System.Drawing.Font("Microsoft JhengHei", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupDescriptionLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.groupDescriptionLabel.Location = new System.Drawing.Point(17, 63);
            this.groupDescriptionLabel.Name = "groupDescriptionLabel";
            this.groupDescriptionLabel.Size = new System.Drawing.Size(361, 103);
            this.groupDescriptionLabel.TabIndex = 2;
            this.groupDescriptionLabel.Text = "340 char limit";
            // 
            // groupNameLabel
            // 
            this.groupNameLabel.Font = new System.Drawing.Font("Microsoft JhengHei", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupNameLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.groupNameLabel.Location = new System.Drawing.Point(13, 15);
            this.groupNameLabel.Name = "groupNameLabel";
            this.groupNameLabel.Size = new System.Drawing.Size(391, 25);
            this.groupNameLabel.TabIndex = 1;
            this.groupNameLabel.Text = "char limit 36";
            // 
            // gunaMessageDialog
            // 
            this.gunaMessageDialog.Buttons = Guna.UI2.WinForms.MessageDialogButtons.OK;
            this.gunaMessageDialog.Caption = null;
            this.gunaMessageDialog.Icon = Guna.UI2.WinForms.MessageDialogIcon.None;
            this.gunaMessageDialog.Parent = null;
            this.gunaMessageDialog.Style = Guna.UI2.WinForms.MessageDialogStyle.Default;
            this.gunaMessageDialog.Text = null;
            // 
            // rightMenu
            // 
            this.rightMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.reportToolStripMenuItem});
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
            this.rightMenu.Size = new System.Drawing.Size(181, 58);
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
            // groupCard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.guna2ShadowPanel1);
            this.Name = "groupCard";
            this.Size = new System.Drawing.Size(406, 236);
            this.Load += new System.EventHandler(this.groupCard_Load);
            this.guna2ShadowPanel1.ResumeLayout(false);
            this.guna2ShadowPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.menuIcon)).EndInit();
            this.rightMenu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2ShadowPanel guna2ShadowPanel1;
        private System.Windows.Forms.Label groupNameLabel;
        private System.Windows.Forms.Label groupDescriptionLabel;
        private Guna.UI2.WinForms.Guna2Button requestBtn;
        private System.Windows.Forms.Label groupCreatorLabel;
        private Guna.UI2.WinForms.Guna2MessageDialog gunaMessageDialog;
        private Guna.UI2.WinForms.Guna2PictureBox menuIcon;
        private Guna.UI2.WinForms.Guna2ContextMenuStrip rightMenu;
        private System.Windows.Forms.ToolStripMenuItem reportToolStripMenuItem;
    }
}

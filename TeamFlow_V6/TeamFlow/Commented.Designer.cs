namespace TeamFlow
{
    partial class Commented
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
            this.infoString = new System.Windows.Forms.Label();
            this.commentTextLabel = new System.Windows.Forms.Label();
            this.rightMenu = new Guna.UI2.WinForms.Guna2ContextMenuStrip();
            this.editCommentRightMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteCommentRightMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.reportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuIcon = new Guna.UI2.WinForms.Guna2PictureBox();
            this.guna2CirclePictureBox1 = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.rightMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.menuIcon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2CirclePictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // infoString
            // 
            this.infoString.AutoSize = true;
            this.infoString.BackColor = System.Drawing.Color.Transparent;
            this.infoString.Font = new System.Drawing.Font("Microsoft JhengHei", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.infoString.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.infoString.Location = new System.Drawing.Point(54, 8);
            this.infoString.Name = "infoString";
            this.infoString.Size = new System.Drawing.Size(281, 16);
            this.infoString.TabIndex = 30;
            this.infoString.Text = "Adnan Khan Commented on 5/7/2025 2:04 PM";
            // 
            // commentTextLabel
            // 
            this.commentTextLabel.BackColor = System.Drawing.Color.Transparent;
            this.commentTextLabel.Font = new System.Drawing.Font("Microsoft JhengHei", 9F, System.Drawing.FontStyle.Bold);
            this.commentTextLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.commentTextLabel.Location = new System.Drawing.Point(54, 28);
            this.commentTextLabel.Name = "commentTextLabel";
            this.commentTextLabel.Size = new System.Drawing.Size(475, 24);
            this.commentTextLabel.TabIndex = 31;
            this.commentTextLabel.Text = "shundor hoise";
            // 
            // rightMenu
            // 
            this.rightMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.editCommentRightMenu,
            this.deleteCommentRightMenu,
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
            this.rightMenu.Size = new System.Drawing.Size(181, 106);
            // 
            // editCommentRightMenu
            // 
            this.editCommentRightMenu.Font = new System.Drawing.Font("Microsoft YaHei", 10F);
            this.editCommentRightMenu.Name = "editCommentRightMenu";
            this.editCommentRightMenu.Padding = new System.Windows.Forms.Padding(10, 5, 5, 5);
            this.editCommentRightMenu.Size = new System.Drawing.Size(195, 32);
            this.editCommentRightMenu.Text = "Edit";
            this.editCommentRightMenu.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.editCommentRightMenu.Click += new System.EventHandler(this.editCommentRightMenu_Click);
            // 
            // deleteCommentRightMenu
            // 
            this.deleteCommentRightMenu.Name = "deleteCommentRightMenu";
            this.deleteCommentRightMenu.Size = new System.Drawing.Size(180, 24);
            this.deleteCommentRightMenu.Text = "Delete";
            this.deleteCommentRightMenu.Click += new System.EventHandler(this.deleteCommentRightMenu_Click);
            // 
            // reportToolStripMenuItem
            // 
            this.reportToolStripMenuItem.Name = "reportToolStripMenuItem";
            this.reportToolStripMenuItem.Size = new System.Drawing.Size(180, 24);
            this.reportToolStripMenuItem.Text = "Report";
            this.reportToolStripMenuItem.Click += new System.EventHandler(this.reportToolStripMenuItem_Click);
            // 
            // menuIcon
            // 
            this.menuIcon.Image = global::TeamFlow.Properties.Resources.image_removebg_preview__2_;
            this.menuIcon.ImageRotate = 0F;
            this.menuIcon.Location = new System.Drawing.Point(526, 3);
            this.menuIcon.Name = "menuIcon";
            this.menuIcon.Size = new System.Drawing.Size(24, 20);
            this.menuIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.menuIcon.TabIndex = 33;
            this.menuIcon.TabStop = false;
            this.menuIcon.Click += new System.EventHandler(this.guna2PictureBox3_Click);
            // 
            // guna2CirclePictureBox1
            // 
            this.guna2CirclePictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.guna2CirclePictureBox1.Image = global::TeamFlow.Properties.Resources._34;
            this.guna2CirclePictureBox1.ImageRotate = 0F;
            this.guna2CirclePictureBox1.Location = new System.Drawing.Point(11, 7);
            this.guna2CirclePictureBox1.Name = "guna2CirclePictureBox1";
            this.guna2CirclePictureBox1.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.guna2CirclePictureBox1.Size = new System.Drawing.Size(37, 37);
            this.guna2CirclePictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.guna2CirclePictureBox1.TabIndex = 0;
            this.guna2CirclePictureBox1.TabStop = false;
            // 
            // Commented
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.menuIcon);
            this.Controls.Add(this.commentTextLabel);
            this.Controls.Add(this.infoString);
            this.Controls.Add(this.guna2CirclePictureBox1);
            this.Name = "Commented";
            this.Size = new System.Drawing.Size(556, 49);
            this.rightMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.menuIcon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2CirclePictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2CirclePictureBox guna2CirclePictureBox1;
        private System.Windows.Forms.Label infoString;
        private System.Windows.Forms.Label commentTextLabel;
        private Guna.UI2.WinForms.Guna2ContextMenuStrip rightMenu;
        private System.Windows.Forms.ToolStripMenuItem editCommentRightMenu;
        private System.Windows.Forms.ToolStripMenuItem deleteCommentRightMenu;
        private Guna.UI2.WinForms.Guna2PictureBox menuIcon;
        private System.Windows.Forms.ToolStripMenuItem reportToolStripMenuItem;
    }
}

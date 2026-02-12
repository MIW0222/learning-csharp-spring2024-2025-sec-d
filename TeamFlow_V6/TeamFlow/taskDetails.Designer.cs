namespace TeamFlow
{
    partial class taskDetails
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(taskDetails));
            this.guna2BorderlessForm1 = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.reportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.taskHeader = new System.Windows.Forms.Label();
            this.taskStatusIndicator = new Guna.UI2.WinForms.Guna2ShadowPanel();
            this.taskStatusIndicatorLabel = new System.Windows.Forms.Label();
            this.taskDesc = new System.Windows.Forms.Label();
            this.threeDotsMenu = new Guna.UI2.WinForms.Guna2PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.deadlineText = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.priorityIndicator = new Guna.UI2.WinForms.Guna2ShadowPanel();
            this.priorityText = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.guna2PictureBox2 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.rightMenu = new Guna.UI2.WinForms.Guna2ContextMenuStrip();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lastUpdateTime = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lastUpdateBy = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.guna2ShadowPanel1 = new Guna.UI2.WinForms.Guna2ShadowPanel();
            this.guna2Button1 = new Guna.UI2.WinForms.Guna2Button();
            this.deleteTaskButton = new Guna.UI2.WinForms.Guna2Button();
            this.taskStatusIndicator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.threeDotsMenu)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.priorityIndicator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
            this.rightMenu.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.guna2ShadowPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2BorderlessForm1
            // 
            this.guna2BorderlessForm1.ContainerControl = this;
            this.guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6D;
            this.guna2BorderlessForm1.TransparentWhileDrag = true;
            // 
            // reportToolStripMenuItem
            // 
            this.reportToolStripMenuItem.Font = new System.Drawing.Font("Microsoft YaHei", 10F);
            this.reportToolStripMenuItem.Image = global::TeamFlow.Properties.Resources.image_removebg_preview__3_;
            this.reportToolStripMenuItem.Name = "reportToolStripMenuItem";
            this.reportToolStripMenuItem.Padding = new System.Windows.Forms.Padding(10, 5, 5, 5);
            this.reportToolStripMenuItem.Size = new System.Drawing.Size(136, 32);
            this.reportToolStripMenuItem.Text = "Report";
            this.reportToolStripMenuItem.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // taskHeader
            // 
            this.taskHeader.AutoSize = true;
            this.taskHeader.Font = new System.Drawing.Font("Microsoft JhengHei", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.taskHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.taskHeader.Location = new System.Drawing.Point(26, 25);
            this.taskHeader.Name = "taskHeader";
            this.taskHeader.Size = new System.Drawing.Size(122, 31);
            this.taskHeader.TabIndex = 0;
            this.taskHeader.Text = "Task Title";
            // 
            // taskStatusIndicator
            // 
            this.taskStatusIndicator.BackColor = System.Drawing.Color.Transparent;
            this.taskStatusIndicator.Controls.Add(this.taskStatusIndicatorLabel);
            this.taskStatusIndicator.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.taskStatusIndicator.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.taskStatusIndicator.Location = new System.Drawing.Point(217, 41);
            this.taskStatusIndicator.Name = "taskStatusIndicator";
            this.taskStatusIndicator.Radius = 5;
            this.taskStatusIndicator.ShadowColor = System.Drawing.Color.Black;
            this.taskStatusIndicator.ShadowDepth = 0;
            this.taskStatusIndicator.Size = new System.Drawing.Size(116, 33);
            this.taskStatusIndicator.TabIndex = 7;
            // 
            // taskStatusIndicatorLabel
            // 
            this.taskStatusIndicatorLabel.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.taskStatusIndicatorLabel.Location = new System.Drawing.Point(7, 6);
            this.taskStatusIndicatorLabel.Name = "taskStatusIndicatorLabel";
            this.taskStatusIndicatorLabel.Size = new System.Drawing.Size(103, 19);
            this.taskStatusIndicatorLabel.TabIndex = 0;
            this.taskStatusIndicatorLabel.Text = "Initial";
            this.taskStatusIndicatorLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // taskDesc
            // 
            this.taskDesc.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.taskDesc.ForeColor = System.Drawing.Color.Gray;
            this.taskDesc.Location = new System.Drawing.Point(7, 12);
            this.taskDesc.Name = "taskDesc";
            this.taskDesc.Size = new System.Drawing.Size(335, 82);
            this.taskDesc.TabIndex = 1;
            this.taskDesc.Text = resources.GetString("taskDesc.Text");
            // 
            // threeDotsMenu
            // 
            this.threeDotsMenu.Image = global::TeamFlow.Properties.Resources.image_removebg_preview__4_;
            this.threeDotsMenu.ImageRotate = 0F;
            this.threeDotsMenu.Location = new System.Drawing.Point(241, 19);
            this.threeDotsMenu.Name = "threeDotsMenu";
            this.threeDotsMenu.Size = new System.Drawing.Size(19, 23);
            this.threeDotsMenu.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.threeDotsMenu.TabIndex = 10;
            this.threeDotsMenu.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Gray;
            this.label1.Location = new System.Drawing.Point(259, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(51, 16);
            this.label1.TabIndex = 9;
            this.label1.Text = "Status";
            // 
            // deadlineText
            // 
            this.deadlineText.AutoSize = true;
            this.deadlineText.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.deadlineText.ForeColor = System.Drawing.Color.DimGray;
            this.deadlineText.Location = new System.Drawing.Point(105, 47);
            this.deadlineText.Name = "deadlineText";
            this.deadlineText.Size = new System.Drawing.Size(85, 19);
            this.deadlineText.TabIndex = 1;
            this.deadlineText.Text = "26/06/2025";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Gray;
            this.label4.Location = new System.Drawing.Point(32, 22);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(65, 16);
            this.label4.TabIndex = 6;
            this.label4.Text = "Priority: ";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.taskDesc);
            this.groupBox1.Location = new System.Drawing.Point(20, 60);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(350, 101);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            // 
            // priorityIndicator
            // 
            this.priorityIndicator.BackColor = System.Drawing.Color.Transparent;
            this.priorityIndicator.Controls.Add(this.priorityText);
            this.priorityIndicator.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.priorityIndicator.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.priorityIndicator.Location = new System.Drawing.Point(93, 14);
            this.priorityIndicator.Name = "priorityIndicator";
            this.priorityIndicator.Radius = 5;
            this.priorityIndicator.ShadowColor = System.Drawing.Color.Black;
            this.priorityIndicator.ShadowDepth = 0;
            this.priorityIndicator.Size = new System.Drawing.Size(70, 33);
            this.priorityIndicator.TabIndex = 6;
            // 
            // priorityText
            // 
            this.priorityText.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.priorityText.Location = new System.Drawing.Point(3, 6);
            this.priorityText.Name = "priorityText";
            this.priorityText.Size = new System.Drawing.Size(64, 19);
            this.priorityText.TabIndex = 0;
            this.priorityText.Text = "High";
            this.priorityText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Gray;
            this.label5.Location = new System.Drawing.Point(32, 48);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(77, 16);
            this.label5.TabIndex = 8;
            this.label5.Text = "Deadline: ";
            // 
            // guna2PictureBox2
            // 
            this.guna2PictureBox2.Image = global::TeamFlow.Properties.Resources.image_removebg_preview__1_;
            this.guna2PictureBox2.ImageRotate = 0F;
            this.guna2PictureBox2.Location = new System.Drawing.Point(13, 45);
            this.guna2PictureBox2.Name = "guna2PictureBox2";
            this.guna2PictureBox2.Size = new System.Drawing.Size(19, 23);
            this.guna2PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.guna2PictureBox2.TabIndex = 7;
            this.guna2PictureBox2.TabStop = false;
            // 
            // guna2PictureBox1
            // 
            this.guna2PictureBox1.Image = global::TeamFlow.Properties.Resources.image_removebg_preview;
            this.guna2PictureBox1.ImageRotate = 0F;
            this.guna2PictureBox1.Location = new System.Drawing.Point(13, 19);
            this.guna2PictureBox1.Name = "guna2PictureBox1";
            this.guna2PictureBox1.Size = new System.Drawing.Size(19, 23);
            this.guna2PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.guna2PictureBox1.TabIndex = 0;
            this.guna2PictureBox1.TabStop = false;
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
            this.rightMenu.Size = new System.Drawing.Size(122, 36);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lastUpdateTime);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.lastUpdateBy);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.taskStatusIndicator);
            this.groupBox2.Controls.Add(this.threeDotsMenu);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.deadlineText);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.priorityIndicator);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.guna2PictureBox2);
            this.groupBox2.Controls.Add(this.guna2PictureBox1);
            this.groupBox2.Location = new System.Drawing.Point(20, 170);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(350, 139);
            this.groupBox2.TabIndex = 5;
            this.groupBox2.TabStop = false;
            // 
            // lastUpdateTime
            // 
            this.lastUpdateTime.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lastUpdateTime.ForeColor = System.Drawing.Color.DimGray;
            this.lastUpdateTime.Location = new System.Drawing.Point(181, 102);
            this.lastUpdateTime.Name = "lastUpdateTime";
            this.lastUpdateTime.Size = new System.Drawing.Size(152, 19);
            this.lastUpdateTime.TabIndex = 14;
            this.lastUpdateTime.Text = "26/06/2025";
            this.lastUpdateTime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Gray;
            this.label7.Location = new System.Drawing.Point(178, 86);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(161, 16);
            this.label7.TabIndex = 13;
            this.label7.Text = "Task Last Update Date";
            // 
            // lastUpdateBy
            // 
            this.lastUpdateBy.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lastUpdateBy.ForeColor = System.Drawing.Color.DimGray;
            this.lastUpdateBy.Location = new System.Drawing.Point(13, 102);
            this.lastUpdateBy.Name = "lastUpdateBy";
            this.lastUpdateBy.Size = new System.Drawing.Size(147, 19);
            this.lastUpdateBy.TabIndex = 12;
            this.lastUpdateBy.Text = "26/06/2025";
            this.lastUpdateBy.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Gray;
            this.label2.Location = new System.Drawing.Point(10, 86);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(155, 16);
            this.label2.TabIndex = 11;
            this.label2.Text = "Task Last Updated By";
            // 
            // guna2ShadowPanel1
            // 
            this.guna2ShadowPanel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2ShadowPanel1.Controls.Add(this.deleteTaskButton);
            this.guna2ShadowPanel1.Controls.Add(this.guna2Button1);
            this.guna2ShadowPanel1.Controls.Add(this.groupBox2);
            this.guna2ShadowPanel1.Controls.Add(this.groupBox1);
            this.guna2ShadowPanel1.Controls.Add(this.taskHeader);
            this.guna2ShadowPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2ShadowPanel1.FillColor = System.Drawing.Color.White;
            this.guna2ShadowPanel1.Location = new System.Drawing.Point(0, 0);
            this.guna2ShadowPanel1.Name = "guna2ShadowPanel1";
            this.guna2ShadowPanel1.Radius = 3;
            this.guna2ShadowPanel1.ShadowColor = System.Drawing.Color.Black;
            this.guna2ShadowPanel1.ShadowDepth = 50;
            this.guna2ShadowPanel1.Size = new System.Drawing.Size(393, 380);
            this.guna2ShadowPanel1.TabIndex = 1;
            // 
            // guna2Button1
            // 
            this.guna2Button1.BorderRadius = 10;
            this.guna2Button1.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button1.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.guna2Button1.ForeColor = System.Drawing.Color.White;
            this.guna2Button1.Location = new System.Drawing.Point(205, 315);
            this.guna2Button1.Name = "guna2Button1";
            this.guna2Button1.Size = new System.Drawing.Size(165, 45);
            this.guna2Button1.TabIndex = 6;
            this.guna2Button1.Text = "Close";
            this.guna2Button1.Click += new System.EventHandler(this.guna2Button1_Click);
            // 
            // deleteTaskButton
            // 
            this.deleteTaskButton.BorderRadius = 10;
            this.deleteTaskButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.deleteTaskButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.deleteTaskButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.deleteTaskButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.deleteTaskButton.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.deleteTaskButton.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.deleteTaskButton.ForeColor = System.Drawing.Color.White;
            this.deleteTaskButton.Location = new System.Drawing.Point(20, 315);
            this.deleteTaskButton.Name = "deleteTaskButton";
            this.deleteTaskButton.Size = new System.Drawing.Size(165, 45);
            this.deleteTaskButton.TabIndex = 7;
            this.deleteTaskButton.Text = "Delete";
            this.deleteTaskButton.Click += new System.EventHandler(this.deleteTaskButton_Click);
            // 
            // taskDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(393, 380);
            this.Controls.Add(this.guna2ShadowPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "taskDetails";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "taskDetails";
            this.taskStatusIndicator.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.threeDotsMenu)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.priorityIndicator.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
            this.rightMenu.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.guna2ShadowPanel1.ResumeLayout(false);
            this.guna2ShadowPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;
        private Guna.UI2.WinForms.Guna2ShadowPanel guna2ShadowPanel1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label lastUpdateTime;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lastUpdateBy;
        private System.Windows.Forms.Label label2;
        private Guna.UI2.WinForms.Guna2ShadowPanel taskStatusIndicator;
        private System.Windows.Forms.Label taskStatusIndicatorLabel;
        private Guna.UI2.WinForms.Guna2PictureBox threeDotsMenu;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label deadlineText;
        private System.Windows.Forms.Label label4;
        private Guna.UI2.WinForms.Guna2ShadowPanel priorityIndicator;
        private System.Windows.Forms.Label priorityText;
        private System.Windows.Forms.Label label5;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox2;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label taskDesc;
        private System.Windows.Forms.Label taskHeader;
        private System.Windows.Forms.ToolStripMenuItem reportToolStripMenuItem;
        private Guna.UI2.WinForms.Guna2ContextMenuStrip rightMenu;
        private Guna.UI2.WinForms.Guna2Button guna2Button1;
        private Guna.UI2.WinForms.Guna2Button deleteTaskButton;
    }
}
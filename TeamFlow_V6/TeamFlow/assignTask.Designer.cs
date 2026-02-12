namespace TeamFlow
{
    partial class assignTask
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
            this.guna2BorderlessForm1 = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.guna2PictureBox3 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.taskDeclareLabel = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.taskDeadlineBox = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.charLimitIndicator = new System.Windows.Forms.Label();
            this.taskDescField = new Guna.UI2.WinForms.Guna2TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.taskPushBtn = new Guna.UI2.WinForms.Guna2GradientButton();
            this.taskTitleField = new Guna.UI2.WinForms.Guna2TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.taskPriorityBox = new Guna.UI2.WinForms.Guna2ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.guna2ControlBox1 = new Guna.UI2.WinForms.Guna2ControlBox();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox3)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2BorderlessForm1
            // 
            this.guna2BorderlessForm1.BorderRadius = 6;
            this.guna2BorderlessForm1.ContainerControl = this;
            this.guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6D;
            this.guna2BorderlessForm1.TransparentWhileDrag = true;
            // 
            // guna2PictureBox3
            // 
            this.guna2PictureBox3.Image = global::TeamFlow.Properties.Resources.teamflow2_removebg_preview;
            this.guna2PictureBox3.ImageRotate = 0F;
            this.guna2PictureBox3.Location = new System.Drawing.Point(44, 12);
            this.guna2PictureBox3.Name = "guna2PictureBox3";
            this.guna2PictureBox3.Size = new System.Drawing.Size(310, 107);
            this.guna2PictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.guna2PictureBox3.TabIndex = 15;
            this.guna2PictureBox3.TabStop = false;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.taskDeclareLabel);
            this.groupBox3.Controls.Add(this.taskDeadlineBox);
            this.groupBox3.Controls.Add(this.label3);
            this.groupBox3.Controls.Add(this.label1);
            this.groupBox3.Controls.Add(this.charLimitIndicator);
            this.groupBox3.Controls.Add(this.taskDescField);
            this.groupBox3.Controls.Add(this.label2);
            this.groupBox3.Controls.Add(this.taskPushBtn);
            this.groupBox3.Controls.Add(this.taskTitleField);
            this.groupBox3.Controls.Add(this.label6);
            this.groupBox3.Controls.Add(this.taskPriorityBox);
            this.groupBox3.Location = new System.Drawing.Point(12, 114);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(374, 492);
            this.groupBox3.TabIndex = 16;
            this.groupBox3.TabStop = false;
            // 
            // taskDeclareLabel
            // 
            this.taskDeclareLabel.AutoSize = false;
            this.taskDeclareLabel.BackColor = System.Drawing.Color.Transparent;
            this.taskDeclareLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.taskDeclareLabel.ForeColor = System.Drawing.Color.Gray;
            this.taskDeclareLabel.Location = new System.Drawing.Point(14, 375);
            this.taskDeclareLabel.Name = "taskDeclareLabel";
            this.taskDeclareLabel.Size = new System.Drawing.Size(347, 38);
            this.taskDeclareLabel.TabIndex = 29;
            this.taskDeclareLabel.Text = "This task will be assigned to <i>Adnan Khan</i>";
            // 
            // taskDeadlineBox
            // 
            this.taskDeadlineBox.Animated = true;
            this.taskDeadlineBox.BackColor = System.Drawing.Color.Transparent;
            this.taskDeadlineBox.BorderRadius = 6;
            this.taskDeadlineBox.Checked = true;
            this.taskDeadlineBox.FillColor = System.Drawing.Color.White;
            this.taskDeadlineBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.taskDeadlineBox.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.taskDeadlineBox.Location = new System.Drawing.Point(162, 316);
            this.taskDeadlineBox.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.taskDeadlineBox.MinDate = new System.DateTime(2025, 6, 1, 0, 0, 0, 0);
            this.taskDeadlineBox.Name = "taskDeadlineBox";
            this.taskDeadlineBox.Size = new System.Drawing.Size(200, 36);
            this.taskDeadlineBox.TabIndex = 28;
            this.taskDeadlineBox.Value = new System.DateTime(2025, 6, 29, 17, 1, 32, 593);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.label3.Location = new System.Drawing.Point(158, 293);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(70, 20);
            this.label3.TabIndex = 27;
            this.label3.Text = "Deadline";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.label1.Location = new System.Drawing.Point(9, 293);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(60, 20);
            this.label1.TabIndex = 26;
            this.label1.Text = "Priority";
            // 
            // charLimitIndicator
            // 
            this.charLimitIndicator.AutoSize = true;
            this.charLimitIndicator.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.charLimitIndicator.Location = new System.Drawing.Point(11, 266);
            this.charLimitIndicator.Name = "charLimitIndicator";
            this.charLimitIndicator.Size = new System.Drawing.Size(142, 15);
            this.charLimitIndicator.TabIndex = 25;
            this.charLimitIndicator.Text = "350 characters remaining";
            // 
            // taskDescField
            // 
            this.taskDescField.BorderRadius = 6;
            this.taskDescField.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.taskDescField.DefaultText = "";
            this.taskDescField.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.taskDescField.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.taskDescField.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.taskDescField.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.taskDescField.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.taskDescField.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.taskDescField.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.taskDescField.Location = new System.Drawing.Point(12, 125);
            this.taskDescField.Multiline = true;
            this.taskDescField.Name = "taskDescField";
            this.taskDescField.PasswordChar = '\0';
            this.taskDescField.PlaceholderText = "Enter task title";
            this.taskDescField.SelectedText = "";
            this.taskDescField.Size = new System.Drawing.Size(350, 140);
            this.taskDescField.TabIndex = 24;
            this.taskDescField.TextChanged += new System.EventHandler(this.updateCharLimit);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.label2.Location = new System.Drawing.Point(10, 102);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(120, 20);
            this.label2.TabIndex = 23;
            this.label2.Text = "Task Description";
            // 
            // taskPushBtn
            // 
            this.taskPushBtn.Animated = true;
            this.taskPushBtn.BorderRadius = 18;
            this.taskPushBtn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.taskPushBtn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.taskPushBtn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.taskPushBtn.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.taskPushBtn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.taskPushBtn.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(98)))), ((int)(((byte)(64)))), ((int)(((byte)(200)))));
            this.taskPushBtn.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(107)))), ((int)(((byte)(215)))));
            this.taskPushBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold);
            this.taskPushBtn.ForeColor = System.Drawing.Color.White;
            this.taskPushBtn.Location = new System.Drawing.Point(42, 425);
            this.taskPushBtn.Name = "taskPushBtn";
            this.taskPushBtn.Size = new System.Drawing.Size(274, 45);
            this.taskPushBtn.TabIndex = 16;
            this.taskPushBtn.Text = "Assign";
            this.taskPushBtn.Click += new System.EventHandler(this.taskPushBtn_Click);
            // 
            // taskTitleField
            // 
            this.taskTitleField.BorderRadius = 6;
            this.taskTitleField.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.taskTitleField.DefaultText = "";
            this.taskTitleField.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.taskTitleField.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.taskTitleField.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.taskTitleField.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.taskTitleField.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.taskTitleField.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.taskTitleField.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.taskTitleField.Location = new System.Drawing.Point(11, 55);
            this.taskTitleField.Name = "taskTitleField";
            this.taskTitleField.PasswordChar = '\0';
            this.taskTitleField.PlaceholderText = "Enter task title";
            this.taskTitleField.SelectedText = "";
            this.taskTitleField.Size = new System.Drawing.Size(350, 36);
            this.taskTitleField.TabIndex = 22;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.label6.Location = new System.Drawing.Point(9, 32);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(71, 20);
            this.label6.TabIndex = 15;
            this.label6.Text = "Task Title";
            // 
            // taskPriorityBox
            // 
            this.taskPriorityBox.BackColor = System.Drawing.Color.Transparent;
            this.taskPriorityBox.BorderRadius = 5;
            this.taskPriorityBox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.taskPriorityBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.taskPriorityBox.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.taskPriorityBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.taskPriorityBox.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.taskPriorityBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.taskPriorityBox.ItemHeight = 30;
            this.taskPriorityBox.Items.AddRange(new object[] {
            "Low",
            "Medium",
            "High"});
            this.taskPriorityBox.Location = new System.Drawing.Point(13, 316);
            this.taskPriorityBox.Name = "taskPriorityBox";
            this.taskPriorityBox.Size = new System.Drawing.Size(117, 36);
            this.taskPriorityBox.StartIndex = 0;
            this.taskPriorityBox.TabIndex = 17;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Italic);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label4.Location = new System.Drawing.Point(137, 103);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(128, 30);
            this.label4.TabIndex = 30;
            this.label4.Text = "Assign Task";
            // 
            // guna2ControlBox1
            // 
            this.guna2ControlBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.guna2ControlBox1.FillColor = System.Drawing.Color.White;
            this.guna2ControlBox1.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.guna2ControlBox1.Location = new System.Drawing.Point(346, 5);
            this.guna2ControlBox1.Name = "guna2ControlBox1";
            this.guna2ControlBox1.Size = new System.Drawing.Size(45, 29);
            this.guna2ControlBox1.TabIndex = 31;
            // 
            // assignTask
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(398, 619);
            this.Controls.Add(this.guna2ControlBox1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.guna2PictureBox3);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "assignTask";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "assignTask";
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox3)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;
        private System.Windows.Forms.GroupBox groupBox3;
        private Guna.UI2.WinForms.Guna2GradientButton taskPushBtn;
        private Guna.UI2.WinForms.Guna2TextBox taskTitleField;
        private System.Windows.Forms.Label label6;
        private Guna.UI2.WinForms.Guna2ComboBox taskPriorityBox;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox3;
        private Guna.UI2.WinForms.Guna2TextBox taskDescField;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label charLimitIndicator;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2DateTimePicker taskDeadlineBox;
        private Guna.UI2.WinForms.Guna2HtmlLabel taskDeclareLabel;
        private System.Windows.Forms.Label label4;
        private Guna.UI2.WinForms.Guna2ControlBox guna2ControlBox1;
    }
}
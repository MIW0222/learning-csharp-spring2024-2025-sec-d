using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TeamFlow
{
    public partial class taskCard : UserControl
    {
        private int _taskID;
        public int taskID
        {
            get { return _taskID; }
            set { _taskID = value; }
        }

        public int Priority
        {
            set
            {
                switch (value)
                {
                    case 0:
                        priorityIndicator.FillColor = Color.FromArgb(192, 255, 192);
                        priorityText.ForeColor = Color.FromArgb(0, 192, 0);
                        priorityText.Text = "Low";
                        break;
                    case 1:
                        priorityIndicator.FillColor = Color.FromArgb(255, 192, 128);
                        priorityText.ForeColor = Color.FromArgb(255, 128, 0);
                        priorityText.Text = "Medium";
                        break;
                    case 2:
                        priorityIndicator.FillColor = Color.FromArgb(255, 128, 128);
                        priorityText.ForeColor = Color.FromArgb(192, 0, 0);
                        priorityText.Text = "High";
                        break;
                    default:
                        priorityIndicator.FillColor = Color.FromArgb(192, 255, 192);
                        priorityText.ForeColor = Color.FromArgb(0, 192, 0);
                        priorityText.Text = "Low";
                        break;
                }
            }
        }
        public int taskStatus
        {
            set
            {
                int a = value;
                if (a > 2) a = 0;
                taskStatusBox.SelectedIndex = a;

                if (a == 0)
                {
                    taskStatusIndicator.FillColor = Color.FromArgb(255, 128, 128);
                    taskStatusIndicator.ForeColor = Color.FromArgb(192, 0, 0);
                    taskStatusIndicatorLabel.Text = "Initial";
                }
                else if (a == 1)
                {
                    taskStatusIndicator.FillColor = Color.FromArgb(255, 192, 128);
                    taskStatusIndicator.ForeColor = Color.FromArgb(255, 128, 0);
                    taskStatusIndicatorLabel.Text = "In Progress";
                }
                else if (a == 2)
                {
                    taskStatusIndicator.FillColor = Color.FromArgb(192, 255, 192);
                    taskStatusIndicator.ForeColor = Color.FromArgb(0, 192, 0);
                    taskStatusIndicatorLabel.Text = "Completed";
                }
            }
        }
        public string taskTitle
        {
            get { return taskHeader.Text; }
            set { taskHeader.Text = value; }
        }

        public string Deadline
        {
            get { return deadlineText.Text; }
            set { deadlineText.Text = value; }
        }

        public string taskMessage
        {
            get { return taskDesc.Text; }
            set {
                string a = value;
                if(a.Length > 332)
                {
                    a = a.Substring(0, 332);
                }
                taskDesc.Text = a; 
            }
        }
        public taskCard()
        {
            InitializeComponent();
        }

        private void guna2PictureBox3_Click(object sender, EventArgs e)
        {
            rightMenu.Show(menuIcon,-115,0);
        }

        private void guna2ShadowPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void updateTask(object sender, EventArgs e)
        {
            taskStatus = this.taskStatusBox.SelectedIndex;
            DataAccess.executeQuery($"UPDATE tasks SET status='{taskStatusBox.SelectedIndex}', lastUpdateBy='{DataAccess.loggedUID}', lastUpdateTime='{DateTime.Now.ToString("dd/MM/yyyy")}' WHERE id='{taskID}'");
            //MessageBox.Show("Update Task: " + taskID.ToString());
        }

        private void detailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            taskDetails td = new taskDetails(taskID);
            td.ShowDialog();
        }

        private void reportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DataAccess.executeQuery($"INSERT INTO reports (type,reportedID, reportedBy, timestamp) VALUES (0,{taskID},{DataAccess.loggedUID},'{DateTime.Now.ToString("dd/MM/yyyy")}')");
            MessageBox.Show("Task has been reported successfully!");
        }
    }
}

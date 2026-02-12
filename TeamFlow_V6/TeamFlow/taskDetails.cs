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
    
    public partial class taskDetails : Form
    {
        private int taskID;
        public taskDetails(int id, bool showDelete = false)
        {
            InitializeComponent();
            taskID = id;
            DataRow x = DataAccess.getData($"SELECT * FROM tasks WHERE id={id}").Rows[0];
            taskHeader.Text = x["taskName"].ToString();
            taskDesc.Text = x["des"].ToString();
            int a = Convert.ToInt32(x["status"]);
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

            int p = Convert.ToInt32(x["priority"]);
            if (p == 0) {
                priorityIndicator.FillColor = Color.FromArgb(192, 255, 192);
                priorityText.ForeColor = Color.FromArgb(0, 192, 0);
                priorityText.Text = "Low";
            } else if (p == 1) {
                priorityIndicator.FillColor = Color.FromArgb(255, 192, 128);
                priorityText.ForeColor = Color.FromArgb(255, 128, 0);
                priorityText.Text = "Medium";
            }else if (p == 2) {
                priorityIndicator.FillColor = Color.FromArgb(255, 128, 128);
                priorityText.ForeColor = Color.FromArgb(192, 0, 0);
                priorityText.Text = "High";
            }

            lastUpdateBy.Text = DataAccess.getData($"SELECT name FROM users WHERE id='{x["lastUpdateBy"].ToString()}'").Rows[0]["name"].ToString();
            lastUpdateTime.Text = x["lastUpdateTime"].ToString();

            if (showDelete)
            {
                deleteTaskButton.Visible = true;

            }
            else
            {
                deleteTaskButton.Visible = false;
            }

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void deleteTaskButton_Click(object sender, EventArgs e)
        {
            DataAccess.executeQuery($"DELETE FROM tasks WHERE id='{taskID}'");
            this.Close();
        }
    }
}

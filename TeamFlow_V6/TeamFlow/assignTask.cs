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
    public partial class assignTask : Form
    {
        private int id;
        public assignTask(int idx,string name)
        {
            InitializeComponent();
            
            taskDeclareLabel.Text = $"This task will be assigned to <i>{name}</i>";
            taskDeadlineBox.MinDate = DateTime.Today;

            id = idx;
        }

        private void taskPushBtn_Click(object sender, EventArgs e)
        {
            DataAccess.executeQuery($"INSERT INTO notifications (nto,message,timestamp) VALUES ('{id.ToString()}','{DataAccess.name} has assigned you a task','{DateTime.Now.ToString("dd/MM/yyyy")}')");
            DataAccess.executeQuery($"INSERT INTO tasks (taskName, des, assignedTo, initDate, deadline, tid, status, priority, lastUpdateBy, lastUpdateTime) VALUES ('{taskTitleField.Text}','{taskDescField.Text}',{id},'{DateTime.Now.ToString("dd/MM/yyyy")}','{taskDeadlineBox.Value.ToString("dd/MM/yyyy")}','{DataAccess.gid}',0,{taskPriorityBox.SelectedIndex},'{DataAccess.loggedUID}','{DateTime.Now.ToString("dd/MM/yyyy")}')");
            MessageBox.Show("Task assigned!");
            this.Close();
        }

        private void updateCharLimit(object sender, EventArgs e)
        {
            int l = taskDescField.Text.Length;
            if (l >= 340)
            {
                charLimitIndicator.Text = "0 characters remaining";
                return;
            }
            else
            {
                charLimitIndicator.Text = $"{340 - l} characters remaining";
            }
        }
    }
}

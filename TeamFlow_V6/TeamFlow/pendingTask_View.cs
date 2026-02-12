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
    public partial class pendingTask_View : UserControl
    {
        private int _userID;
        public int userID
        {
            get { return _userID; }
            set { this._userID = value; }
        }
        public pendingTask_View()
        {
            InitializeComponent();
        }

        private void pendingTask_View_Load(object sender, EventArgs e)
        {
            
        }
        public void execute()
        {
            DataTable td = DataAccess.getData($"SELECT * FROM tasks WHERE assignedTo='{DataAccess.loggedUID}' AND status<2 ORDER BY priority");
            if (td.Rows.Count > 0)
            {
                foreach(DataRow x in td.Rows)
                {
                    if(DataAccess.getCount($"SELECT COUNT(*) FROM teamConn WHERE uid='{DataAccess.loggedUID}' AND tid='{x["tid"].ToString()}' AND position>0") == 0)
                    {
                        continue;
                    }
                    if (noTaskImage.Visible == true)
                    {
                        noTaskImage.Visible = false;
                        noTaskLabel.Visible = false;
                    }
                    taskCard u = new taskCard();
                    u.taskID = Convert.ToInt32(x["id"]);
                    u.taskTitle = x["taskName"].ToString();
                    u.taskMessage = x["des"].ToString();
                    u.Priority = Convert.ToInt32(x["priority"]);
                    u.Deadline = x["deadline"].ToString();
                    u.taskStatus = Convert.ToInt32(x["status"]);
                    flowLayoutPanel1.Controls.Add(u);
                }
            }
            

            //for (int i = 0; i < 10; i++)
            //{
            //    taskCard u = new taskCard();
            //    u.taskID = i;
            //    u.taskTitle = "Test title " + i;
            //    u.taskMessage = "This is a test task " + i;
            //    u.Priority = "low";
            //    u.Deadline = "1/07/2025";
            //    u.taskStatus = i % 3;
            //    flowLayoutPanel1.Controls.Add(u);
            //}
            //MessageBox.Show(userID.ToString());
        }

        private void pendingTask_View_Load_1(object sender, EventArgs e)
        {

        }
    }
}

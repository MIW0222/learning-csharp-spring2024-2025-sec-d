using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Media;
using System.Xml.Linq;

namespace TeamFlow
{
    public partial class dashboard : Form
    {
        private int loggedUID = 5;
        private string name;
        private string username;
        private int isSupervisor = 0;
        private double rating = 0.0;
        private int c = 0;
        private int ttp = 0;
        private int tjg = 0;
        public dashboard(int userID, string Uname, string usern, int s, double r, int tg,int tp)
        {
            InitializeComponent();
            loggedUID = userID;
            name = Uname;
            isSupervisor = s;
            rating = r;
            username = usern;
            tjg = tg;
            ttp = tp;

        }
        public dashboard()
        {
            InitializeComponent();
            loggedUID = DataAccess.loggedUID;
            name = DataAccess.name;
            isSupervisor = DataAccess.isSupervisor;
            rating = DataAccess.rating;
            username = DataAccess.username;
            tjg = DataAccess.tjg;
            ttp = DataAccess.ttp;

        }
        private void guna2Button1_Click(object sender, EventArgs e)
        {
            //noTaskImage.Visible = false; 
            //noTaskLabel.Visible = false;

            //taskCard u = new taskCard();

            //u.taskTitle = "Test title";
            //u.taskMessage = "This is a test task";
            //u.Priority = "low";
            //u.Deadline = "1/07/2025";
            //u.taskStatus = 1;

            //flowLayoutPanel1.Controls.Add(u);
            //c++;

        }

        private void dashboard_Load(object sender, EventArgs e)
        {
            Dashboard_View dash = new Dashboard_View(rating,ttp,tjg);
            dash.userID = 5;
            dash.execute();
            displayPanel.Controls.Add(dash);
            usernameLabel.Text = name;
            if (DataAccess.isSupervisor == 1)
            {
                superAdminBtn.Visible = true;
            }
            else
            {
                superAdminBtn.Visible = false;
            }

        }

        private void createGroupForm(object sender, EventArgs e)
        {
            newGroup x = new newGroup();
            x.ShowDialog();
        }

        private void loadDashboard(object sender, EventArgs e)
        {
            displayPanel.Controls.Clear();
            Dashboard_View dash = new Dashboard_View(rating, ttp, tjg);
            dash.userID = 5;
            dash.execute();
            displayPanel.Controls.Add(dash);
        }

        private void browseGroupShow(object sender, EventArgs e)
        {
            displayPanel.Controls.Clear();
            browseGroup_View dash = new browseGroup_View();
            dash.execute();
            displayPanel.Controls.Add(dash);
        }

        private void myGroupsShow(object sender, EventArgs e)
        {
            displayPanel.Controls.Clear();
            myGroup_View dash = new myGroup_View();
            dash.userID = 5;
            dash.execute();
            displayPanel.Controls.Add(dash);
        }

        private void myTaskShow(object sender, EventArgs e)
        {
            displayPanel.Controls.Clear();
            pendingTask_View taskView = new pendingTask_View();
            taskView.userID = 5;
            taskView.execute();
            displayPanel.Controls.Add(taskView);
        }

        private void guna2Button6_Click(object sender, EventArgs e)
        {
            DataAccess.loggedUID = -1;
            DataAccess.name = "";
            DataAccess.username = "";
            DataAccess.gid = -1;

            login x = new login();
            x.Show(); // Corrected: Use the instance 'x' to call the Show() method
            this.Close();
        }

        private void userSettings_Click(object sender, EventArgs e)
        {
            settingsView sv = new settingsView();
            this.Hide();
            sv.Show();
                 
        }

        private void superAdminBtn_Click(object sender, EventArgs e)
        {
            superadmin sa = new superadmin();
            sa.ShowDialog();
        }
    }
}

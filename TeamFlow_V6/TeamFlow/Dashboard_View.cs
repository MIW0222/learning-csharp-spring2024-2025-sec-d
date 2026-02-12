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
    public partial class Dashboard_View : UserControl
    {
        private int _userID;
        public int userID
        {
            get { return _userID; }
            set { this._userID = value; }
        }
        public Dashboard_View(double r,double ttp,int tjg)
        {
            InitializeComponent();
            ptaskCount.Text = DataAccess.getCount($"SELECT COUNT(*) FROM tasks WHERE assignedTo='{DataAccess.loggedUID}' AND status<2").ToString();
            gCount.Text = DataAccess.getCount($"SELECT COUNT(*) FROM teamConn WHERE position>0 AND uid='{DataAccess.loggedUID}'").ToString();
            uRating.Text = r.ToString();
        }
        public void execute()
        {
            
            //uRating.Text = 5.5.ToString();

        }
        private void loadNotifications()
        {
            DataTable nt = DataAccess.getData($"SELECT TOP 10 * FROM notifications WHERE nto='{DataAccess.loggedUID}' ORDER BY id DESC");
            if (nt.Rows.Count > 0)
            {
                foreach (DataRow noti in nt.Rows)
                {
                    notificationTable.Rows.Add(Convert.ToInt32(noti["id"]), noti["timestamp"].ToString(), noti["message"].ToString());
                }
            }
        }
        private void Dashboard_View_Load(object sender, EventArgs e)
        {
            loadNotifications();
            //notificationTable.Rows.Add("1", "Task 1");
            //notificationTable.Rows.Add("1", "Task 1");
            //notificationTable.Rows.Add("1", "Task 1");
            //notificationTable.Rows.Add("1", "Task 1");
            //notificationTable.Rows.Add("1", "Task 1");
            //notificationTable.Rows.Add("1", "Task 1");
            //notificationTable.Rows.Add("1", "Task 1");
            //notificationTable.Rows.Add("1", "Task 1");
            //notificationTable.Rows.Add("1", "Task 1");
            //notificationTable.Rows.Add("1", "Task 1");
        }

        private void listBox1_Click(object sender, EventArgs e)
        {
            //MessageBox.Show(listBox1.SelectedItem.ToString());
        }

        private void Dashboard_View_Click(object sender, EventArgs e)
        {
            //listBox1.ClearSelected();
            notificationTable.ClearSelection();
        }

        private void notificationTable_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
            DialogResult x = MessageBox.Show("Do you want to delete this notification?","Confirmation",MessageBoxButtons.YesNo);
            if (x == DialogResult.Yes)
            {
                DataAccess.executeQuery($"DELETE FROM notifications WHERE id='{Convert.ToInt32(notificationTable.SelectedRows[0].Cells["dbHeader"].Value)}'");
            }
            notificationTable.Rows.Clear();
            loadNotifications();
        }

        private void clearNotifications(object sender, EventArgs e)
        {
            DataAccess.executeQuery($"DELETE FROM notifications WHERE nto='{DataAccess.loggedUID}'");
            notificationTable.Rows.Clear();
        }
    }
}

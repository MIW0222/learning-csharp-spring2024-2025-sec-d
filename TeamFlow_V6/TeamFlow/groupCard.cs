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

namespace TeamFlow
{
    
    public partial class groupCard : UserControl
    {
        private int _groupID;
        private bool _isOwned = false;
        private bool _requested = false;
        private int _pendingaskCount = 0;
        public int groupID
        {
            get { return _groupID; }
            set { _groupID = value; }
        }
        public string groupName
        {
            set { groupNameLabel.Text = value; }
            get { return groupNameLabel.Text; }
        }
        public string desc
        {
            set { 
                string a = value;
                if(a.Length > 340)
                {
                    a = a.Substring(0, 337) + "...";
                }
                groupDescriptionLabel.Text = a; 
            }
            get { return groupDescriptionLabel.Text; }
        }
        public string creator
        {
            set { groupCreatorLabel.Text ="- By " +value; }
            get { return groupCreatorLabel.Text; }
        }

        public bool requested
        {
            set { _requested = value; }
            get { return _requested; }
        }
        
        public groupCard()
        {
            InitializeComponent();
            
        }

        private void groupCard_Load(object sender, EventArgs e)
        {
            if (requested)
            {
                requestBtn.FillColor = Color.FromArgb(255, 128, 0);
                requestBtn.Text = "Requested";
                requestBtn.Enabled = false;
                requestBtn.ForeColor = Color.White;
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            DataTable allLeaders = DataAccess.getData($"SELECT * FROM teamConn WHERE tid='{groupID}' AND position>1");
            foreach (DataRow leader in allLeaders.Rows)
            {
                DataAccess.executeQuery($"INSERT INTO notifications (nto,message,timestamp) VALUES ('{leader["uid"].ToString()}','{DataAccess.name} wants to join {groupName}','{DateTime.Now.ToString("dd/MM/yyyy")}')");
            }
            DataAccess.executeQuery($"INSERT INTO teamConn (uid,tid,position) VALUES ('{DataAccess.loggedUID}','{groupID}',0)");
            MessageBox.Show("Your join request has been sent to the group leaders.", "Join Request",MessageBoxButtons.OK);
            Guna2Button b = (Guna2Button)sender;
            b.FillColor = Color.FromArgb(255, 128, 0);
            b.Text = "Requested";
            b.Enabled = false;
            b.ForeColor = Color.White;
        }

        private void reportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DataAccess.executeQuery($"INSERT INTO reports (type,reportedID, reportedBy, timestamp) VALUES (3,{groupID},{DataAccess.loggedUID},'{DateTime.Now.ToString("dd/MM/yyyy")}')");
            MessageBox.Show("Group has been reported successfully!");
        }

        private void menuIcon_Click(object sender, EventArgs e)
        {
            rightMenu.Show(menuIcon, -125, 0);
        }
    }
}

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
    public partial class myGroupCard : UserControl
    {
        private int _groupID;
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
        public string creator
        {
            set { groupCreatorLabel.Text = "- By " + value; }
            get { return groupCreatorLabel.Text; }
        }
        public int taskCount
        {
            set { pendingTaskLabel.Text = value.ToString(); }
            get { return int.Parse(pendingTaskLabel.Text); }
        }
        public int totalMembers
        {
            set { totalGroupMemberCount.Text = value.ToString(); }
            get { return int.Parse(totalGroupMemberCount.Text); }
        }
        public myGroupCard()
        {
            InitializeComponent();
        }

        private void guna2PictureBox3_Click(object sender, EventArgs e)
        {
            rightMenu.Show(menuIcon, -160, 0);
        }

        private void myGroupCard_Load(object sender, EventArgs e)
        {

        }

        private void showDiscussion_Click(object sender, EventArgs e)
        {
            DataAccess.gid = this.groupID;
            group_View gv = new group_View(groupName);
            gv.ShowDialog();
        }

        private void reportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DataAccess.executeQuery($"DELETE FROM teamConn WHERE uid='{DataAccess.loggedUID}' AND tid='{groupID}'");
        }
    }
}

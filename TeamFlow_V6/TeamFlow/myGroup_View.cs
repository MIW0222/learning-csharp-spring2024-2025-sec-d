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
    public partial class myGroup_View : UserControl
    {
        private int _userID;
        public int userID
        {
            get { return _userID; }
            set { this._userID = value; }
        }
        public myGroup_View()
        {
            InitializeComponent();
        }
        public void execute()
        {


            DataTable dt = DataAccess.getData($"SELECT * FROM teamConn WHERE uid='{DataAccess.loggedUID}' AND position>0");
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow gRow in dt.Rows)
                {
                    DataRow gInfo = DataAccess.getData($"SELECT * FROM groups WHERE id='{gRow["tid"].ToString()}'").Rows[0];
                    noGroupsLabel.Visible = false;
                    //MessageBox.Show(gRow["id"].ToString());
                    myGroupCard u = new myGroupCard();
                    u.groupID = Convert.ToInt32(gRow["tid"]);
                    u.groupName = gInfo["name"].ToString();
                    //MessageBox.Show($"SELECT name FROM users WHERE id=(SELECT uid FROM teamConn WHERE id='{gRow["id"].ToString()}' AND position=3)");
                    u.creator = DataAccess.getData($"SELECT name FROM users WHERE id=(SELECT uid FROM teamConn WHERE tid='{gRow["tid"].ToString()}' AND position=3)").Rows[0]["name"].ToString();
                    u.taskCount = DataAccess.getCount($"SELECT COUNT(*) FROM tasks WHERE assignedTo='{DataAccess.loggedUID}' AND tid='{u.groupID}' AND status<2"); 
                    u.totalMembers = DataAccess.getCount($"SELECT COUNT(*) FROM teamConn WHERE tid='{gRow["tid"].ToString()}'");
                    groupDisplayFlow.Controls.Add(u);
                }

            }else
            {
                noGroupsLabel.Visible = true;
            }
           
            //MessageBox.Show(userID.ToString());
        }
        private void keepGroupsUpdated_Tick(object sender, EventArgs e)
        {
            foreach (Control x in groupDisplayFlow.Controls)
            {
                if (x is myGroupCard mgc)
                {
                    int isExist = DataAccess.getCount($"SELECT COUNT(*) FROM teamConn WHERE tid='{mgc.groupID}' AND uid='{DataAccess.loggedUID}'");
                    if (isExist == 0)
                    {
                        groupDisplayFlow.Controls.Remove(x);
                        if (groupDisplayFlow.Controls.Count == 0)
                        {
                            noGroupsLabel.Visible = true;
                        }
                    }
                }
            }
        }
    }
}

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
    public partial class browseGroup_View : UserControl
    {
        private int userID = DataAccess.loggedUID;
        public browseGroup_View()
        {
            InitializeComponent();
        }
        public void execute()
        {
            DataTable dt = DataAccess.getData($"SELECT * FROM groups");
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow gRow in dt.Rows)
                {
                    if (DataAccess.getCount($"SELECT COUNT(*) FROM teamConn WHERE tid='{gRow["id"].ToString()}' AND uid='{DataAccess.loggedUID}' AND position>0")>0)
                    {
                        continue;
                    }

                    groupCard u = new groupCard();
                    u.groupID = Convert.ToInt32(gRow["id"]);
                    u.groupName = gRow["name"].ToString();
                    u.desc = gRow["descri"].ToString();
                    if(DataAccess.getCount($"SELECT COUNT(*) FROM teamConn WHERE tid='{gRow["id"].ToString()}' AND position=0 AND uid='{DataAccess.loggedUID}'") >0)
                    {
                        u.requested = true;
                    }
                    //DataTable ci = DataAccess.getData($"SELECT name FROM users WHERE id=(SELECT uid FROM teamConn WHERE id='{gRow["id"].ToString()}' AND position=3)");
                    //MessageBox.Show($"SELECT name FROM users WHERE id=(SELECT uid FROM teamConn WHERE tid='{gRow["id"].ToString()}' AND position=3)");
                    //DataRow cr = ci.Rows[0];

                    //MessageBox.Show(cr["name"].ToString());
                    u.creator = DataAccess.getData($"SELECT name FROM users WHERE id=(SELECT uid FROM teamConn WHERE tid='{gRow["id"].ToString()}' AND position=3)").Rows[0]["name"].ToString();
                    flowLayoutPanel1.Controls.Add(u);

                    noTaskLabel.Visible = false;
                }
                
            }
            else
            {
                noTaskLabel.Visible = true;
            }

            //MessageBox.Show(userID.ToString());
        }


        private void browseGroup_View_Load(object sender, EventArgs e)
        {

        }
    }
}

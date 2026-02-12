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
    public partial class viewAllComments : Form
    {
        public viewAllComments(int postID)
        {
            InitializeComponent();
            DataRow dt = DataAccess.getData($"SELECT * FROM posts WHERE id='{postID}'").Rows[0];
            PostCard p = new PostCard();
            p.postID = postID;
            p.postTitle = dt["subj"].ToString();
            p.postMessage = dt["text"].ToString(); 
            p.postAuthor = DataAccess.getData($"SELECT name FROM users WHERE id='{dt["pby"].ToString()}'").Rows[0]["name"].ToString();
            p.loadAllComments = true;
            
            if (p.postTitle.Length > 16)
            {
                postTitleLbl.Text = p.postTitle.ToString().Substring(0, 15)+"...";
            }
            else
            {
                postTitleLbl.Text = p.postTitle.ToString();
            }
            if (Convert.ToInt32(dt["pby"].ToString()) == DataAccess.loggedUID)
            {
                p.execute(true);
            }
            else
            {
                p.execute();
            }
            flowLayoutPanel1.Controls.Add(p);
        }

        private void viewAllComments_Load(object sender, EventArgs e)
        {

        }
    }

}

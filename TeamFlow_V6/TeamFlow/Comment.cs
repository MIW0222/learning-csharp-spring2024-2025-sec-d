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
    
    public partial class Comment : UserControl
    {
        private int _postID;
        public int postID
        {
            get { return this._postID; }
            set { _postID = value; }
        }
        public Comment()
        {
            InitializeComponent();
        }

        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {
            try
            {
                int postAuthor = Convert.ToInt32(DataAccess.getData($"SELECT pby FROM posts WHERE id='{postID}'").Rows[0]["pby"]);
                if (postAuthor != DataAccess.loggedUID)
                {
                    DataAccess.executeQuery($"INSERT INTO notifications (nto,message,timestamp) VALUES ('{postAuthor.ToString()}','{DataAccess.name} has commented on your post','{DateTime.Now.ToString("dd/MM/yyyy")}')");
                }
                DataAccess.executeQuery($"INSERT INTO comments (cby,pid,text,timestamp) VALUES ('{DataAccess.loggedUID}','{this.postID}','{commentField.Text}','{DateTime.Now.ToString("dd/MM/yyyy hh:mm tt")}')");
                MessageBox.Show("Comment posted!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                MessageBox.Show("Unexpected error occured.");
            }
        }
    }
}

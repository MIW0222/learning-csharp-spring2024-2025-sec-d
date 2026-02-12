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
    public partial class Commented : UserControl
    {
        //c.commentID = 1;
        //    c.commentText = "This is a test comment";
        //    c.commentDate = DateTime.Now.ToString("dd/MM/yyyy");
        //    c.commentUser = "User1";
        private int _commentID;
        private string _commentDate;
        private string _commentUser;
        private int _postID;
        private int _authorID;
        public int authorID
        {
            get { return _authorID; }
            set { _authorID = value; }
        }
        public int commentID
        {
            get { return _commentID; }
            set { _commentID = value; }
        }
        public string commentText
        {
            set { commentTextLabel.Text = value; }
            get { return commentTextLabel.Text; }
        }
        public string commentDate
        {
            set { _commentDate = value;}
            get { return _commentDate; }
        }
        public string commentUser
        {
            set { _commentUser = value; }
            get { return _commentUser; }
        }
        public int postID
        {
            get { return _postID; }
            set { _postID = value; }
        }
        public void execute()
        {
            if (authorID == DataAccess.loggedUID)
            {
                deleteCommentRightMenu.Visible = true;
                editCommentRightMenu.Visible = true;
                reportToolStripMenuItem.Visible = false;
            }
            else
            {
                reportToolStripMenuItem.Visible = true;
                deleteCommentRightMenu.Visible = false;
                editCommentRightMenu.Visible = false;
            }
            if(DataAccess.getCount($"SELECT * FROM posts WHERE id='{this.postID}' AND pby='{DataAccess.loggedUID}'")>0)
            {
                deleteCommentRightMenu.Visible = true;
            }
            infoString.Text = $"{commentUser} commented on {commentDate}";
        }

        public Commented()
        {
            InitializeComponent();
        }

        private void guna2PictureBox3_Click(object sender, EventArgs e)
        {
            rightMenu.Show(menuIcon,-125,0);
        }

        private void editCommentRightMenu_Click(object sender, EventArgs e)
        {
            editComment ed = new editComment(commentID);
            ed.ShowDialog();
        }

        private void deleteCommentRightMenu_Click(object sender, EventArgs e)
        {
            DataAccess.executeQuery($"DELETE FROM comments WHERE id='{commentID}'");
        }

        private void reportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DataAccess.executeQuery($"INSERT INTO reports (type,reportedID, reportedBy, timestamp) VALUES (2,{commentID},{DataAccess.loggedUID},'{DateTime.Now.ToString("dd/MM/yyyy")}')");
            MessageBox.Show("Comment has been reported successfully!");
        }
    }
}

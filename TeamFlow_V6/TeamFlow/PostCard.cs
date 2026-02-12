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
    public partial class PostCard : UserControl
    {
        private int _postID;
        private bool _loadAllComments = false;
        public bool loadAllComments
        {
            get { return _loadAllComments; }
            set { _loadAllComments = value; }
        }
        public int postID
        {
            get { return _postID; }
            set { _postID = value; }
        }
        public string postTitle
        {
            set { postTitleLabel.Text = value; }
            get { return postTitleLabel.Text; }
        }
        public string postMessage
        {
            set { postMessageLabel.Text = value; }
            get { return postMessageLabel.Text; }
        }
        public string postAuthor
        {
            set { postByLabel.Text = value; }
            get { return postByLabel.Text; }
        }
        public string authorTitle
        {
            set { postByRankLabel.Text = value; }
            get { return postByRankLabel.Text; }
        }

        public PostCard()
        {
            InitializeComponent();
        }

        private void PostCard_Load(object sender, EventArgs e)
        {

        }
        public void editable(bool p)
        {
            if (p == true)
            {
                editPostMenuItem.Visible = true;
                deletePostMenuItem.Visible = true;
            }
            else
            {
                editPostMenuItem.Visible = false;
                deletePostMenuItem.Visible = false;
            }
        }
        public void execute(bool editable = false)
        {
            if (!editable)
            {
                editPostMenuItem.Visible = false;
                deletePostMenuItem.Visible = false;
            }
            else
            {
                editPostMenuItem.Visible = true;
                deletePostMenuItem.Visible = true;
            }

            DataTable dt = DataAccess.getData($"SELECT TOP 1 * FROM comments WHERE pid='{this.postID}' ORDER BY id DESC");
            if (this.loadAllComments)
            {
                dt = DataAccess.getData($"SELECT * FROM comments WHERE pid='{this.postID}' ORDER BY id DESC");
            }

            int cCount = DataAccess.getCount($"SELECT count(*) FROM comments WHERE pid='{this.postID}'");
            if (cCount > 1)
            {
                viewAllLabel.Text = $"View all {cCount} comments";
                viewAllLabel.Visible = true;
            }
            else
            {
                viewAllLabel.Text = "";
                viewAllLabel.Visible = false;
            }
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow cInfo in dt.Rows)
                {
                    int author = Convert.ToInt32(cInfo["cby"].ToString());
                    Commented c = new Commented();
                    c.commentID = Convert.ToInt32(cInfo["id"].ToString());
                    c.commentText = cInfo["text"].ToString();
                    c.commentDate = cInfo["timestamp"].ToString();
                    c.commentUser = DataAccess.getData($"SELECT name FROM users WHERE id='{author}'").Rows[0]["name"].ToString();
                    c.postID = this.postID;
                    c.authorID = author;
                    c.execute();
                    comments.Controls.Add(c);
                }
            }
            // add last two comments
            //for (int i = 0; i < 1; i++)
            //{
            //    Commented c = new Commented();
            //    c.commentID = 1;
            //    c.commentText = "This is a test comment";
            //    c.commentDate = DateTime.Now.ToString("dd/MM/yyyy hh:mm tt");
            //    c.commentUser = "User1";
            //    //c.commentUserImage = Properties.Resources.userImage; // Assuming you have a user image in resources
            //    flowLayoutPanel1.Controls.Add(c);
            //}
            Comment e = new Comment();
            e.postID = this.postID;

            comments.Controls.Add(e);

            if (loadAllComments)
            {
                timer2.Start();
                
               
                
                Visible = false;
            }
            else
            {
                timer1.Start();
                viewAllLabel.Visible = true;
            }

        }

        private void hideBox_Click(object sender, EventArgs e)
        {

        }

        private void showRightMenu(object sender, EventArgs e)
        {
            rightMenu.Show(rightMenuBtn, -130, 0);
        }

        private bool checkComment(int id, string text)
        {
            foreach (Control a in comments.Controls)
            {
                if (a is Commented c)
                {
                    if (c.commentID == id && c.commentText == text)
                    {
                        return true;
                    }
                    else
                    {
                        comments.Controls.Remove(c);
                    }
                }
            }
            return false;
        }

        private bool isCommentExists(int id)
        {
            foreach (Control a in comments.Controls)
            {
                if (a is Commented c)
                {
                    if (c.commentID == id)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            int isChanged = 0;
            DataTable dt = DataAccess.getData($"SELECT TOP 1 * FROM comments WHERE pid='{this.postID}' ORDER BY id DESC");
            int cCount = DataAccess.getCount($"SELECT count(*) FROM comments WHERE pid='{this.postID}'");
            if (cCount > 1)
            {
                viewAllLabel.Text = $"View all {cCount} comments";
                viewAllLabel.Visible = true;
            }
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow cInfo in dt.Rows)
                {
                    if (!checkComment(Convert.ToInt32(cInfo["id"].ToString()), cInfo["text"].ToString()))
                    {
                        int author = Convert.ToInt32(cInfo["cby"].ToString());
                        Commented c = new Commented();
                        c.commentID = Convert.ToInt32(cInfo["id"].ToString());
                        c.commentText = cInfo["text"].ToString();
                        c.commentDate = cInfo["timestamp"].ToString();
                        c.commentUser = DataAccess.getData($"SELECT name FROM users WHERE id='{author}'").Rows[0]["name"].ToString();
                        c.postID = this.postID;
                        c.authorID = author;
                        c.execute();
                        comments.Controls.Add(c);
                        isChanged++;
                    }
                }
            }
            if (isChanged > 0)
            {
                foreach (Control c in comments.Controls)
                {
                    if (c is Comment)
                    {
                        comments.Controls.Remove(c);
                        Comment newComment = new Comment();
                        newComment.postID = this.postID;
                        comments.Controls.Add(newComment);
                        comments.Refresh();
                        return;
                    }
                }

            }

        }

        private void guna2ShadowPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void viewAllLabel_Click(object sender, EventArgs e)
        {
            viewAllComments x = new viewAllComments(this.postID);
            x.ShowDialog();
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            try
            {
                foreach (Control c in comments.Controls)
                {
                    if (c is Commented)
                    {
                        Commented comment = (Commented)c;
                        int isExists = DataAccess.getCount($"SELECT COUNT(*) FROM comments WHERE id='{comment.commentID}' AND pid='{this.postID}'");
                        if (isExists == 0)
                        {
                            comments.Controls.Remove(c);
                            comments.Refresh();
                        }
                        else
                        {
                            DataRow dbc = DataAccess.getData($"SELECT * FROM comments WHERE id='{comment.commentID}'").Rows[0];
                            if (comment.commentText != dbc["text"].ToString())
                            {
                                comment.commentText = dbc["text"].ToString();
                            }
                        }
                    }
                }
                DataTable allComments = DataAccess.getData($"SELECT * FROM comments WHERE pid='{this.postID}' ORDER BY id DESC");
                foreach (DataRow x in allComments.Rows)
                {
                    if (!isCommentExists(Convert.ToInt32(x["id"])))
                    {
                        Commented com = new Commented();
                        int author = Convert.ToInt32(x["cby"]);

                        com.commentID = Convert.ToInt32(x["id"]);
                        com.commentText = x["text"].ToString();
                        com.commentUser = DataAccess.getData($"SELECT name FROM users WHERE id='{author}'").Rows[0]["name"].ToString();
                        com.authorID = author;
                        com.postID = this.postID;
                        com.commentDate = x["timestamp"].ToString();
                        com.execute();
                        comments.Controls.Add(com);
                        comments.Controls.SetChildIndex(com,0);
                    }
                }
            }
            catch (Exception ex)
            {
                return;
            }
        }

        private void editPostMenuItem_Click(object sender, EventArgs e)
        {
            editPostView editpost = new editPostView(postID,postTitle,postMessage);
            editpost.ShowDialog();
        }

        private void deletePostMenuItem_Click(object sender, EventArgs e)
        {
            DataAccess.executeQuery($"DELETE FROM comments WHERE pid='{postID}'");
            DataAccess.executeQuery($"DELETE FROM posts WHERE id='{postID}'");
        }

        private void reportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DataAccess.executeQuery($"INSERT INTO reports (type,reportedID, reportedBy, timestamp) VALUES (1,{postID},{DataAccess.loggedUID},'{DateTime.Now.ToString("dd/MM/yyyy")}')");
            MessageBox.Show("Post has been reported successfully!");
        }
    }
}
